using System;
using System.IO;
using BinaryReader = System.IO.BinaryReader;
using System.IO.Compression;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace FantasyCalradia.BattaniaScenes;

// Baked buffers live in the mod assembly. No global scene, mesh or material overrides.
internal sealed class Tival
{
    internal const string Gate = "fc_tival_gate", Lamp = "fc_tival_lantern";
    private const int Size = 1024;
    // Only the immutable CPU buffers outlive the mission. Engine resources belong to the scene.
    private sealed class ModelData
    {
        internal readonly Shape GateShape, LampShape;
        internal readonly byte[] Pixels;
        internal ModelData()
        {
            using var stream = typeof(Tival).Assembly.GetManifestResourceStream("FantasyCalradia.Tival.gz");
            using var reader = new BinaryReader(new BufferedStream(new GZipStream(stream, CompressionMode.Decompress), 65536));
            Pixels = reader.ReadBytes(4 * Size * Size);
            GateShape = new Shape(reader);
            LampShape = new Shape(reader);
            if (reader.BaseStream.ReadByte() != -1)
                throw new InvalidDataException("Unexpected end of Tival model data");
        }
    }

    private static readonly Lazy<ModelData> Cached = new Lazy<ModelData>(() => new ModelData());
    private readonly ModelData _data = Cached.Value;
    private Texture _texture;
    private Material _material;

    internal sealed class Shape
    {
        private readonly Vec3[] _points, _normals;
        private readonly Vec2[] _uv;
        private readonly int[] _indices;
        private static Vec3 Read3(BinaryReader r) => new Vec3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());

        internal Shape(BinaryReader r)
        {
            int n = r.ReadInt32(), faces = r.ReadInt32();
            if (n <= 0 || n >= 65535 || faces <= 0 || faces > 30000)
                throw new InvalidDataException("Invalid Tival model dimensions");
            _points = new Vec3[n];
            _normals = new Vec3[n];
            _uv = new Vec2[n];
            for (int i = 0; i < n; i++)
            {
                _points[i] = Read3(r);
                _normals[i] = Read3(r);
                _uv[i] = new Vec2(r.ReadSingle(), r.ReadSingle());
            }
            _indices = new int[faces * 3];
            for (int i = 0; i < _indices.Length; i++)
            {
                int j = r.ReadInt32();
                if (j < 0 || j >= n)
                    throw new InvalidDataException("Invalid Tival model index");
                _indices[i] = j;
            }
        }

        internal MeshBuilder Build(float slope)
        {
            var builder = new MeshBuilder();
            for (int i = 0; i < _points.Length; i++)
            {
                Vec3 p = _points[i];
                // Extend each foot to the ground without shearing the arch or the pendant.
                p.z += Math.Sign(p.x) * slope * Math.Max(0f, Math.Min(1f, (2f - p.z) / 1.15f));
                builder.AddFaceCorner(p, _normals[i], _uv[i], 0xffffffff);
            }
            for (int i = 0; i < _indices.Length; i += 3)
                builder.AddFace(_indices[i], _indices[i + 1], _indices[i + 2]);
            return builder;
        }
    }

    internal Mesh Make(Scene scene, bool gate, ref MatrixFrame frame, float scale)
    {
        float slope = 0;
        if (gate)
        {
            Vec3 offset = frame.rotation.s * 1.86f;
            Vec3 probe = frame.origin + new Vec3(0, 0, 2.4f);
            float left = scene.GetGroundHeightAtPosition(probe - offset);
            float right = scene.GetGroundHeightAtPosition(probe + offset);
            if (float.IsNaN(left) || float.IsNaN(right) || Math.Abs(left - right) > .92f ||
                Math.Abs(frame.origin.z - left) > .75f || Math.Abs(frame.origin.z - right) > .75f)
                return null;
            frame.origin.z = (left + right) * .5f;
            slope = (right - left) * .5f / scale;
        }
        if (_material == null)
        {
            _texture = Texture.CreateFromByteArray(_data.Pixels, Size, Size);
            var original = Material.GetDefaultMaterial();
            if (_texture == null || original == null)
                return null;
            var copy = original.CreateCopy();
            copy.SetTexture(Material.MBTextureType.DiffuseMap, _texture);
            copy.UsingSunLight = true;
            copy.UsingDynamicLight = true;
            copy.IsSunShadowReceiver = true;
            _material = copy;
        }
        var mesh = (gate ? _data.GateShape : _data.LampShape).Build(slope).Finalize();
        if (mesh != null)
        {
            mesh.SetMaterial(_material);
            mesh.UpdateBoundingBox();
        }
        return mesh;
    }
}

