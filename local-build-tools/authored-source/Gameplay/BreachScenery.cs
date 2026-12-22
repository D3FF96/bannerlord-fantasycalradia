using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TaleWorlds.Localization;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using FantasyCalradia.BattaniaScenes;
using HarmonyLib;
using SandBox.View.Map.Visuals;
using SandBox.Missions.MissionLogics;
using SandBox.Missions.MissionLogics.Towns;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace FantasyCalradia.Battania;

internal sealed class BreachScenery
{
    private const int Size = 512;

    internal sealed class Buffers
    {
        internal readonly byte[] Pixels;
        internal readonly Tival.Shape[] Models = new Tival.Shape[6];
        internal Buffers()
        {
            using var stream = typeof(BreachScenery).Assembly.GetManifestResourceStream("FantasyCalradia.Breaches.gz");
            using var r = new System.IO.BinaryReader(new BufferedStream(new GZipStream(stream, CompressionMode.Decompress), 65536));
            Pixels = r.ReadBytes(Size * Size * 4);
            for (int i = 0; i < Models.Length; i++) Models[i] = new Tival.Shape(r);
            if (r.BaseStream.ReadByte() != -1) throw new InvalidDataException("Breach mesh trailer");
        }
    }

    internal static Tival.Shape[] ReadArena()
    {
        using var stream = typeof(BreachScenery).Assembly.GetManifestResourceStream("FantasyCalradia.Arenas.gz");
        using var r = new System.IO.BinaryReader(new BufferedStream(new GZipStream(stream, CompressionMode.Decompress), 65536));
        var result = new Tival.Shape[4];
        for (int i = 0; i < result.Length; i++) result[i] = new Tival.Shape(r);
        if (r.BaseStream.ReadByte() != -1) throw new InvalidDataException("Arena mesh trailer");
        return result;
    }

    private static readonly Lazy<Tival.Shape[]> Arenas = new Lazy<Tival.Shape[]>(ReadArena);
    private static readonly Lazy<Buffers> Data = new Lazy<Buffers>(() => new Buffers());
    private Texture _texture;
    private Material _material;
    private Mesh Make(int index)
    {
        if (_material == null)
        {
            _texture = Texture.CreateFromByteArray(Data.Value.Pixels, Size, Size);
            var original = Material.GetDefaultMaterial();
            if (_texture == null || original == null) return null;
            _material = original.CreateCopy();
            _material.SetTexture(Material.MBTextureType.DiffuseMap, _texture);
            _material.UsingSunLight = true;
            _material.UsingDynamicLight = true;
            _material.IsSunShadowReceiver = true;
        }
        var mesh = (index < 6 ? Data.Value.Models[index] : Arenas.Value[index - 6]).Build(0).Finalize();
        if (mesh == null) return null;
        mesh.SetMaterial(_material);
        mesh.UpdateBoundingBox();
        return mesh;
    }

    private static readonly ConditionalWeakTable<SettlementVisual, BreachScenery> Markers =
        new ConditionalWeakTable<SettlementVisual, BreachScenery>();
    private Mesh _marker;
    private int _kind;

    internal static void Install(Harmony harmony)
    {
        var scene = AccessTools.Method(typeof(DefaultSceneModel), "GetBattleSceneForMapPatch");
        if (scene != null) harmony.Patch(scene, postfix: new HarmonyMethod(typeof(BreachScenery), nameof(ArenaScene)));
        var refresh = AccessTools.Method(typeof(SettlementVisual), "RefreshPartyIcon");
        var reset = AccessTools.Method(typeof(SettlementVisual), "ResetPartyIcon");
        if (refresh == null || reset == null) return;
        harmony.Patch(reset, postfix: new HarmonyMethod(typeof(BreachScenery), nameof(Reset)));
        harmony.Patch(refresh, prefix: new HarmonyMethod(typeof(BreachScenery), nameof(Dirty)), postfix: new HarmonyMethod(typeof(BreachScenery), nameof(Refresh)));
    }

    internal static string ArenaBase(int kind, bool naval) =>
        naval ? null : kind == 1 ? "battle_terrain_biome_067" : kind == 2 ? "battle_terrain_biome_006" : null;

    private static void ArenaScene(bool __1, ref string __result)
    {
        if (__1 || Campaign.Current == null) return;
        string name = ArenaBase(Invasions.BattleKind(), __1);
        if (name != null && GameSceneDataManager.Instance?.SingleplayerBattleScenes?.Any(s => s.SceneID == name && !s.IsNaval) == true)
            __result = name;
    }

    internal static float SealTime(float previous, float elapsed, float distanceSquared) =>
        distanceSquared <= 36f ? previous + elapsed : 0f;

    private static void Reset(SettlementVisual __instance) => Markers.Remove(__instance);

    private static void Dirty(SettlementVisual __instance, out bool __state) =>
        __state = __instance.MapEntity?.IsVisualDirty == true;

    private static void Refresh(SettlementVisual __instance, bool __state)
    {
        if (!__state) return;
        try
        {
            var site = __instance.MapEntity?.Settlement;
            if (site == null || (!site.IsHideout && !site.IsVillage && !site.IsFortification)) return;
            int kind = Invasions.MarkerKind(site);
            if (Markers.TryGetValue(__instance, out var previous))
            {
                if (previous._kind == kind) return;
                Markers.Remove(__instance);
                __instance.StrategicEntity?.RemoveComponentWithMesh(previous._marker);
            }
            if ((kind != 1 && kind != 2) || __instance.StrategicEntity == null) return;
            var marker = new BreachScenery { _kind = kind };
            marker._marker = marker.Make((site.IsHideout ? 0 : 4) + kind - 1);
            if (marker._marker == null) return;
            var frame = MatrixFrame.Identity;
            frame.rotation.ApplyScaleLocal(site.IsHideout ? .22f : site.IsVillage ? .30f : .52f);
            frame.origin.z = site.IsHideout ? .22f : site.IsVillage ? .45f : 1.15f;
            marker._marker.SetLocalFrame(frame);
            __instance.StrategicEntity.AddMesh(marker._marker, true);
            Markers.Add(__instance, marker);
            Debug.Print($"[Fantasy Calradia] Invasion marker {kind} at {site.StringId}");
        }
        catch (Exception ex) { Debug.Print("[Fantasy Calradia] Invasion marker skipped: " + ex.Message); }
    }

    internal static void Attach(Mission mission)
    {
        if (GameNetwork.IsMultiplayerOrReplay) return;
        int kind = Invasions.BattleKind();
        if (kind == 1 || kind == 2)
        {
            mission.AddMissionBehavior(new Battlefield(kind));
            return;
        }
        var site = PlayerEncounter.LocationEncounter?.Settlement ?? Settlement.CurrentSettlement;
        if (site == null) return;
        int blight = Invasions.Blight(site);
        if (blight != 0) mission.AddMissionBehavior(new CursedStreets(blight, Invasions.StreetStage(site)));
    }

    // Only walking scenes in actually occupied settlements. No modifications to scene files.
    private sealed class CursedStreets : MissionLogic
    {
        private readonly int _kind, _stage;
        private readonly BreachScenery _art = new BreachScenery();
        private bool _finished;
        private float _elapsed;
        internal CursedStreets(int kind, int stage) { _kind = kind; _stage = stage; }

        public override void OnMissionTick(float dt)
        {
            if (_finished) return;
            _elapsed += dt;
            if (_elapsed < .45f) return;
            if (_elapsed > 15) { _finished = true; return; }
            var player = Mission.MainAgent;
            if (player == null || !player.IsActive() || Mission.Mode != MissionMode.StartUp) return;
            _finished = true;
            if (!Mission.HasMissionBehavior<TownCenterMissionController>() &&
                !Mission.HasMissionBehavior<VillageMissionController>()) return;
            try
            {
                Vec3 facing = player.LookDirection;
                facing.z = 0;
                if (facing.LengthSquared < .01f) return;
                facing.Normalize();
                var right = new Vec3(facing.y, -facing.x, 0);
                int count = 0;
                for (int j = 0; j < _stage; j++)
                foreach (int d in new[] { -1, 1 })
                {
                    var p = player.Position + facing * (6 + j * 7) + right * (d * (3.4f + .5f * j));
                    if (!Mission.IsPositionInsideBoundaries(p.AsVec2)) continue;
                    float z = Mission.Scene.GetGroundHeightAtPosition(p + new Vec3(0,0,2.4f));
                    if (!(Math.Abs(z - p.z) < 1.65f && z > Mission.GetWaterLevelAtPosition(p.AsVec2, false))) continue;
                    var mesh = _art.Make(4 + _kind - 1);
                    if (mesh == null) break;
                    var frame = MatrixFrame.Identity;
                    frame.rotation.s = right;
                    frame.rotation.f = facing;
                    frame.rotation.ApplyScaleLocal(.47f);
                    frame.origin = new Vec3(p.x,p.y,z);
                    var entity = GameEntity.CreateEmpty(Mission.Scene, false, false, false);
                    entity.SetFrame(ref frame);
                    entity.AddMesh(mesh, true);
                    count++;
                }
                Debug.Print($"[Fantasy Calradia] Blight stage {_stage}: {count} street markers.");
            }
            catch (Exception ex) { Debug.Print("[Fantasy Calradia] Blight decorations skipped: " + ex.Message); }
        }
    }

    private sealed class Battlefield : MissionLogic
    {
        private readonly int _kind;
        private readonly BreachScenery _art = new BreachScenery();
        private readonly List<Light> _lights = new List<Light>();
        private bool _done;
        private float _elapsed, _next;
        internal Battlefield(int kind) { _kind = kind; }

        private sealed class Seal
        {
            internal GameEntity Entity;
            internal Vec3 Centre;
            internal float Held;
        }
        private readonly List<Seal> _seals = new List<Seal>();
        private float _sample;
        private bool _announced;

        private static void Notice(string text) => InformationManager.DisplayMessage(
            new InformationMessage(new TextObject(text).ToString()));

        private void UpdateSeals(float dt)
        {
            if (_seals.Count == 0 || Mission.Mode != MissionMode.Battle) return;
            _sample += dt;
            if (_sample < .2f) return;
            float seconds = Math.Min(.3f, _sample);
            _sample = 0;
            Agent player = Mission.MainAgent;
            bool valid = player != null && player.IsActive() && player.IsPlayerControlled && player.IsHuman;
            if (valid && !_announced)
            {
                _announced = true;
                Notice(_kind == 1
                    ? "{=fc_invasion_caldera}The Cinder Circle. Stay within six paces of a fiery sun for four seconds to break it. Each broken seal pays 1,200 extra denars on victory."
                    : "{=fc_invasion_cloister}The Silent Cloister. Stay within six paces of a pale star for four seconds to break it. Each broken seal pays 1,200 extra denars on victory.");
            }
            for (int i = _seals.Count - 1; i >= 0; i--)
            {
                var seal = _seals[i];
                float distance = valid ? (player.Position - seal.Centre).LengthSquared : float.MaxValue;
                float before = seal.Held;
                seal.Held = SealTime(before, seconds, distance);
                if (before == 0 && seal.Held > 0) Notice("{=fc_invasion_holding}Hold your ground. The seal is cracking.");
                if (seal.Held < 4) continue;
                _seals.RemoveAt(i);
                Invasions.BreakSeal(_kind);
                seal.Entity.SetVisibilityExcludeParents(false);
                Notice("{=fc_invasion_broken}Seal broken. Victory bounty increased by 1,200 denars.");
            }
        }

        private void BuildArena(Vec3 enemy, Vec3 ally, Vec3 side, Vec3 forward)
        {
            // Centre line stays open. Skip unsafe samples instead of moving agents or altering navigation.
            int pieces = 0;
            float span = Math.Min(140, (enemy - ally).Length * .68f);
            foreach (int d in new[] { -1, 1 })
            {
                for (int j = 0; j < 7; j++)
                {
                    float t = j / 6f;
                    float width = _kind == 1 ? 23f + 19f * (float)Math.Sin(t * Math.PI) : 32f;
                    var at = enemy - forward * (span * t) + side * (d * width);
                    if (Place(at, side, forward, 6, d * (_kind == 1 ? 1.25f - t * 2.5f : 1.57f))) pieces++;
                    if ((j % 2 == 0 || _kind == 2) && Place(at - side * (d * 6f), side, forward, 4)) pieces++;
                }
                float depth = _kind == 1 ? .45f : (d < 0 ? .33f : .63f);
                foreach (float offset in new[] { 0f, 6f, -6f, 12f, -12f })
                {
                    float back = Math.Max(0, Math.Min(span, depth * span + offset));
                    Vec3 at = enemy - forward * back + side * (d * 15f);
                    if (Place(at, side, forward, 8)) break;
                }
            }
            Debug.Print($"[Fantasy Calradia] Arena {_kind} on {Mission.SceneName}: {pieces} pieces, {_seals.Count} seals.");
        }

        private static bool Centre(Team team, out Vec3 centre)
        {
            centre = Vec3.Zero;
            if (team == null) return false;
            int count = 0;
            foreach (var agent in team.ActiveAgents)
            {
                if (!agent.IsHuman || !agent.IsActive()) continue;
                centre += agent.Position;
                if (++count == 48) break;
            }
            if (count == 0) return false;
            centre *= 1f / count;
            return true;
        }

        public override void OnMissionTick(float dt)
        {
            if (_done)
            {
                try { UpdateSeals(dt); }
                catch (Exception ex) { _seals.Clear(); Debug.Print("[Fantasy Calradia] Seals disabled: " + ex.Message); }
                return;
            }
            if ((Mission.Mode != MissionMode.Battle && Mission.Mode != MissionMode.Deployment)) return;
            _elapsed += dt;
            if (_elapsed < _next) return;
            _next = _elapsed + .35f;
            _done = _elapsed > 15;
            try
            {
                if (!Centre(Mission.PlayerTeam, out var ally) || !Centre(Mission.PlayerEnemyTeam, out var enemy)) return;
                var forward = enemy - ally;
                forward.z = 0;
                if (forward.LengthSquared < 25) return;
                forward.Normalize();
                var side = new Vec3(forward.y, -forward.x, 0);
                _done = true;
                BuildArena(enemy, ally, side, forward);
                foreach (float behind in new[] { 23f, 15f, 32f, 10f })
                foreach (float lateral in new[] { 0f, -14f, 14f, -26f, 26f })
                {
                    Vec3 anchor = enemy + forward * behind + side * lateral;
                    if (!Place(anchor, side, forward, 2)) continue;
                    int wards = 0;
                    foreach (float dx in new[] { -12f, 12f, -20f, 20f })
                        if (Place(anchor + side * dx - forward * (Math.Abs(dx) * .45f), side, forward, 4)) wards++;
                    Debug.Print($"[Fantasy Calradia] Battle landmark {_kind} with {wards} wards.");
                    return;
                }
                Debug.Print("[Fantasy Calradia] No dry, level location for battle landmark.");
            }
            catch (Exception ex)
            {
                _done = true;
                Debug.Print("[Fantasy Calradia] Battle landmark skipped: " + ex);
            }
        }

        private bool Ground(Vec3 probe, out float z)
        {
            z = 0;
            if (!Mission.IsPositionInsideBoundaries(probe.AsVec2)) return false;
            probe.z += 20;
            z = Mission.Scene.GetGroundHeightAtPosition(probe);
            return Math.Abs(probe.z - 20 - z) < 16 && z > Mission.GetWaterLevelAtPosition(probe.AsVec2, false) + .05f;
        }

        private bool Place(Vec3 anchor, Vec3 side, Vec3 forward, int slot, float yaw = 0)
        {
            if (!Ground(anchor, out float z)) return false;
            float radius = slot == 4 || slot == 8 ? 1f : 3.9f;
            foreach (var axis in new[] { side, -side, forward, -forward })
                if (!Ground(anchor + axis * radius, out float h) || Math.Abs(z - h) > (slot == 6 ? 1.32f : slot == 4 ? .45f : .69f)) return false;
            var mesh = _art.Make(slot + _kind - 1);
            if (mesh == null) return false;
            var frame = MatrixFrame.Identity;
            frame.rotation.s = side;
            frame.rotation.f = forward;
            frame.rotation.RotateAboutUp(yaw);
            frame.origin = new Vec3(anchor.x, anchor.y, z);
            var entity = GameEntity.CreateEmpty(Mission.Scene, false, false, false);
            entity.SetFrame(ref frame);
            entity.AddMesh(mesh, true);
            if (slot == 4 || slot == 6) return true;
            if (slot == 8) _seals.Add(new Seal { Entity = entity, Centre = frame.origin });
            var light = Light.CreatePointLight(9f);
            if (light == null || !light.IsValid) return true;
            light.LightColor = _kind == 1 ? new Vec3(1,.17f,.035f) : new Vec3(.12f,.88f,1);
            light.Intensity = 5f;
            light.ShadowEnabled = false;
            var local = MatrixFrame.Identity;
            local.origin = slot == 8 ? new Vec3(0,-.7f,3.4f) : new Vec3(0, -1.7f, _kind == 1 ? 4.2f : 5.1f);
            light.Frame = local;
            if (entity.AddLight(light)) _lights.Add(light);
            else light.Dispose();
            return true;
        }
    }
}
