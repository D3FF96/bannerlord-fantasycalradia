using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Xml.Linq;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using Log = TaleWorlds.Library.Debug;

namespace FantasyCalradia.Battania;

internal static class VisualPerformance
{
    private static readonly Dictionary<string, (string Source, string Normal, string Slim)> Fits =
        new Dictionary<string, (string, string, string)>(StringComparer.Ordinal);
    private static readonly List<(string Mesh, bool Tableau, bool Team)> Queue =
        new List<(string, bool, bool)>();
    private static bool _prepared;

    internal static void Read(XElement root)
    {
        Fits.Clear();
        Queue.Clear();
        XElement data = root.Element("Visuals");
        if (data == null)
            return;
        foreach (var node in data.Elements("Fit"))
            Fits.Add((string)node.Attribute("item"), ((string)node.Attribute("base"),
                (string)node.Attribute("normal"), (string)node.Attribute("slim")));
        foreach (var node in data.Elements("Warm"))
            Queue.Add(((string)node.Attribute("mesh"), (bool)node.Attribute("tableau"), (bool)node.Attribute("team")));
    }

    internal static void Install(Harmony harmony)
    {
        try
        {
            var type = AccessTools.TypeByName("TaleWorlds.MountAndBlade.View.ItemCollectionElementViewExtensions");
            var target = type == null ? null : AccessTools.DeclaredMethod(type, "GetMultiMesh",
                new[] { typeof(ItemObject), typeof(bool), typeof(bool), typeof(bool) });
            if (target?.ReturnType != typeof(MetaMesh))
                throw new MissingMethodException("GetMultiMesh(ItemObject)");
            harmony.Patch(target, prefix: new HarmonyMethod(typeof(VisualPerformance), nameof(FittedCopy)));
            Log.Print("[Fantasy Calradia] Optional female mesh routes: " + Fits.Count);
        }
        catch (Exception ex)
        {
            Log.Print("[Fantasy Calradia] Armor fit disabled: " + ex.Message);
        }
    }

    internal static string Select(string id, string source, bool female, bool slim)
    {
        if (!female || id == null || !Fits.TryGetValue(id, out var fit) || fit.Source != source)
            return null;
        return slim ? fit.Slim : fit.Normal;
    }

    // Only alter the returned visual copy. The item, its modifiers, stats and inventory ID stay unchanged.
    private static bool FittedCopy(ItemObject __0, bool __1, bool __2, ref MetaMesh __result)
    {
        if (!__1 || __0 == null || GameNetwork.IsMultiplayerOrReplay)
            return true;
        string name = Select(__0.StringId, __0.MultiMeshName, true, __2);
        if (string.IsNullOrEmpty(name))
            return true;
        var mesh = MetaMesh.GetCopy(name, showErrors: false, mayReturnNull: true);
        if (mesh == null || mesh.MeshCount == 0)
            return true;
        __result = mesh;
        return false;
    }

    // Like Native PreloadHelper, issue requests on the engine thread. Never wait for GPU completion.
    internal static void Prepare()
    {
        if (_prepared)
            return;
        _prepared = true;
        var clock = Stopwatch.StartNew();
        int submitted = 0, missing = 0;
        try
        {
            foreach (var request in Queue)
            {
                if (clock.ElapsedMilliseconds >= 650)
                    break;
                var mesh = MetaMesh.GetCopy(request.Mesh, showErrors: false, mayReturnNull: true);
                if (mesh == null || mesh.MeshCount == 0)
                {
                    missing++;
                    continue;
                }
                mesh.PreloadForRendering();
                mesh.PreloadShaders(request.Tableau, request.Team);
                submitted++;
            }
        }
        catch (Exception ex)
        {
            Log.Print("[Fantasy Calradia] Stopped shader preload: " + ex.Message);
        }
        Log.Print($"[Fantasy Calradia] Shader preload: {submitted}/{Queue.Count}, absent {missing}, submission {clock.ElapsedMilliseconds} ms");
    }
}

// CPU-side intervals, including transitions. No per-frame allocations and no files in the Vortex tree.
internal sealed class FrameIntervals
{
    private long _last, _window, _worst;
    private int _count, _collections;
    private string _state;

    internal void Sample()
    {
        long now = Stopwatch.GetTimestamp();
        long elapsed = now - _last;
        _last = now;
        if (_window == 0)
        {
            _window = now;
            _collections = GC.CollectionCount(2);
            return;
        }
        if (elapsed >= Stopwatch.Frequency / 10)
        {
            _count++;
            if (elapsed > _worst)
            {
                _worst = elapsed;
                _state = Mission.Current?.SceneName ?? Game.Current?.GameStateManager?.ActiveState?.GetType().Name ?? "menu/load";
            }
        }
        if (now - _window < 15 * Stopwatch.Frequency)
            return;
        int gc = GC.CollectionCount(2);
        if (_count != 0)
            Log.Print($"[Fantasy Calradia] Frame gaps >=100ms: {_count}, peak {_worst * 1000 / Stopwatch.Frequency} ms in {_state}, gen2 collections in window {gc - _collections}");
        _window = now;
        _count = 0;
        _worst = 0;
        _collections = gc;
    }
}
