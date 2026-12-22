using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using SandBox.Missions.MissionLogics;
using SandBox.Missions.MissionLogics.Towns;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using Path = System.IO.Path;

namespace FantasyCalradia.BattaniaScenes;

#if FC_STANDALONE
public sealed class SubModule : MBSubModuleBase
{
    private Dictionary<string, CourtyardLayout> _layouts;

    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        try
        {
            string bin = Path.GetDirectoryName(typeof(SubModule).Assembly.Location);
            string path = Path.GetFullPath(Path.Combine(bin, "..", "..", "ModuleData", "battania_courtyards.xml"));
            using (var stream = File.OpenRead(path))
                _layouts = CourtyardCatalog.Load(stream);
        }
        catch (Exception exception)
        {
            Debug.Print("[Fantasy Calradia - Battania Scenes] Layouts unavailable: " + exception.Message);
        }
    }

    public override void OnMissionBehaviorInitialize(Mission mission)
    {
        base.OnMissionBehaviorInitialize(mission);
        CourtyardCatalog.Attach(_layouts, mission);
    }
}
#endif

internal static class CourtyardCatalog
{
    internal static Dictionary<string, CourtyardLayout> Load(Stream stream)
    {
        return XDocument.Load(stream).Root.Elements("Layout").ToDictionary(
            node => (string)node.Attribute("settlement"), node => new CourtyardLayout(node), StringComparer.Ordinal);
    }

    internal static void Attach(Dictionary<string, CourtyardLayout> layouts, Mission mission)
    {
        if (layouts == null || Campaign.Current == null || GameNetwork.IsMultiplayerOrReplay ||
            mission.HasMissionBehavior<CourtyardDecoration>())
            return;

        Settlement settlement = PlayerEncounter.LocationEncounter?.Settlement ?? Settlement.CurrentSettlement;
        if (settlement != null && layouts.TryGetValue(settlement.StringId, out var layout) &&
            layout.SceneName == mission.SceneName)
            mission.AddMissionBehavior(new CourtyardDecoration(layout, settlement.StringId));
    }
}

internal sealed class CourtyardLayout
{
    internal readonly string SceneName;
    internal readonly Decoration[] Props;

    internal CourtyardLayout(XElement node)
    {
        SceneName = (string)node.Attribute("scene");
        Props = node.Elements("Prop").Select(prop => new Decoration(prop)).ToArray();
    }
}

internal readonly struct Decoration
{
    internal readonly string Mesh;
    internal readonly Vec3 Position;
    internal readonly float Yaw;
    internal readonly float Scale;
    internal readonly float Lift;
    internal readonly uint Color;
    internal readonly bool GreenLight;

    internal Decoration(XElement node)
    {
        Mesh = (string)node.Attribute("mesh");
        Position = new Vec3((float)node.Attribute("x"), (float)node.Attribute("y"), (float)node.Attribute("z"));
        Yaw = (float)node.Attribute("yaw");
        Scale = (float)node.Attribute("scale");
        Lift = (float?)node.Attribute("lift") ?? 0;
        string color = (string)node.Attribute("color");
        Color = color == null ? 0 : 0xff000000 | uint.Parse(color, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
        GreenLight = (bool?)node.Attribute("green_light") ?? false;
    }
}

internal sealed class CourtyardDecoration : MissionLogic
{
#if !FC_STANDALONE
    private Tival _tival;
#endif
    private readonly CourtyardLayout _layout;
    private readonly string _settlement;
    private readonly List<Light> _lights = new List<Light>(2);

    internal CourtyardDecoration(CourtyardLayout layout, string settlement)
    {
        _layout = layout;
        _settlement = settlement;
    }

    public override void AfterStart()
    {
        base.AfterStart();
        // Village raids and sieges may reference the same scene, but use different controllers.
        if (Mission.Mode != MissionMode.StartUp ||
            (!Mission.HasMissionBehavior<TownCenterMissionController>() && !Mission.HasMissionBehavior<VillageMissionController>()))
            return;

        int placed = 0;
        foreach (Decoration prop in _layout.Props)
        {
            try
            {
                if (Place(prop))
                    placed++;
            }
            catch (Exception exception)
            {
                Debug.Print($"[Fantasy Calradia - Battania Scenes] {_settlement} {prop.Mesh}: {exception.Message}");
            }
        }
        Debug.Print($"[Fantasy Calradia - Battania Scenes] {_settlement} {_layout.SceneName}: {placed}/{_layout.Props.Length} props placed, {_lights.Count} green lights.");
    }

    private bool Place(Decoration prop)
    {
        Scene scene = Mission.Scene;
        Vec3 origin = prop.Position;
        float ground = scene.GetGroundHeightAtPosition(origin + new Vec3(0f, 0f, 3f));
        if (float.IsNaN(ground) || Math.Abs(ground - origin.z) > 2.75f)
            return false;

        origin.z = ground + 0.02f + prop.Lift;
        MatrixFrame frame = MatrixFrame.Identity;
        frame.origin = origin;
        frame.rotation.RotateAboutUp(prop.Yaw);
        frame.rotation.ApplyScaleLocal(prop.Scale);
        Mesh custom = null;
        MetaMesh mesh = null;
        float lightHeight = .18f;
#if !FC_STANDALONE
        if (prop.Mesh == Tival.Gate || prop.Mesh == Tival.Lamp)
        {
            bool gate = prop.Mesh == Tival.Gate;
            _tival ??= new Tival();
            custom = _tival.Make(scene, gate, ref frame, prop.Scale);
            Debug.Print($"[Fantasy Calradia] Tival {_settlement} {prop.Mesh} at {origin}: {(custom == null ? "skipped" : "built")}");
            if (custom == null)
                return false;
            lightHeight = gate ? 3.12f : 2.4f;
        }
        else
#endif
        {
            mesh = MetaMesh.GetCopy(prop.Mesh, showErrors: false, mayReturnNull: true);
            if (mesh == null)
                return false;
            if (prop.Color != 0)
                mesh.SetFactor1(prop.Color);
        }
        GameEntity entity = GameEntity.CreateEmpty(scene, isModifiableFromEditor: false,
            createPhysics: false, callScriptCallbacks: false);
        entity.SetFrame(ref frame);
        if (custom == null)
            entity.AddMultiMesh(mesh);
        else
            entity.AddMesh(custom, true);
        if (prop.GreenLight)
        {
            Light light = Light.CreatePointLight(3.5f);
            if (light == null || !light.IsValid)
                return true;
            light.LightColor = new Vec3(0.25f, 0.75f, 0.38f);
            light.Intensity = 2.4f;
            light.ShadowEnabled = false;
            MatrixFrame lightFrame = MatrixFrame.Identity;
            lightFrame.origin.z = lightHeight;
            light.Frame = lightFrame;
            if (entity.AddLight(light))
                _lights.Add(light);
            else
                light.Dispose();
        }
        return true;
    }
}
