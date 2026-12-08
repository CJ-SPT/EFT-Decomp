// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeferredDecals;

[Token(Token = "0x2000F60")]
public class DeferredDecalRenderer : MonoBehaviour
{
    [Token(Token = "0x2000F61")]
    public class ManagedMesh : IDisposable
    {
        [Token(Token = "0x4005FAD")]
        [FieldOffset(Offset = "0x10")]
        public readonly int VertexCount;

        [Token(Token = "0x4005FAE")]
        [FieldOffset(Offset = "0x18")]
        public readonly Mesh Mesh;

        [Token(Token = "0x4005FAF")]
        [FieldOffset(Offset = "0x20")]
        public readonly Vector3[] Vertices;

        [Token(Token = "0x4005FB0")]
        [FieldOffset(Offset = "0x28")]
        public readonly Vector3[] Normals;

        [Token(Token = "0x4005FB1")]
        [FieldOffset(Offset = "0x30")]
        public readonly Vector4[] Tangents;

        [Token(Token = "0x4005FB2")]
        [FieldOffset(Offset = "0x38")]
        public readonly List<Vector4> Uvs0;

        [Token(Token = "0x4005FB3")]
        [FieldOffset(Offset = "0x40")]
        public readonly List<Vector4> Uvs1;

        [Token(Token = "0x4005FB4")]
        [FieldOffset(Offset = "0x48")]
        public readonly List<Vector4> Uvs2;

        [Token(Token = "0x4005FB5")]
        [FieldOffset(Offset = "0x0")]
        private static int[] _triangles;

        [Token(Token = "0x4005FB6")]
        [FieldOffset(Offset = "0x8")]
        private static int _nDecals;

        [Token(Token = "0x4005FB7")]
        private const int BoundsSize = 10000;

        [Token(Token = "0x600680B")]
        [Address(RVA = "0x20E7F40", Offset = "0x20E6940", VA = "0x1820E7F40")]
        public ManagedMesh(int nDecals)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600680B token=0x600680B RVA=0x20E7F40");
        }

        [Token(Token = "0x600680C")]
        [Address(RVA = "0x20E87E0", Offset = "0x20E71E0", VA = "0x1820E87E0")]
        public void UpdateInnerMesh()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600680C token=0x600680C RVA=0x20E87E0");
        }

        [Token(Token = "0x600680D")]
        [Address(RVA = "0x20E88F0", Offset = "0x20E72F0", VA = "0x1820E88F0")]
        public void PasteProjectorIntoMiddle(
            int startvIndex,
            Vector3[] newDecalVerts,
            Vector4[] newDecalTangents,
            Vector3[] newDecalNormals,
            Vector4[] decalUv0Right,
            Vector4[] decalUv1Up,
            Vector4[] decalUv2Fwd
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600680D token=0x600680D RVA=0x20E88F0");
        }

        [Token(Token = "0x600680E")]
        [Address(RVA = "0x20E8C10", Offset = "0x20E7610", VA = "0x1820E8C10", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600680E token=0x600680E RVA=0x20E8C10");
        }
    }

    [Serializable]
    [Token(Token = "0x2000F62")]
    public class SingleDecal
    {
        [Token(Token = "0x4005FB8")]
        [FieldOffset(Offset = "0x10")]
        public bool RandomizeRotation;

        [Token(Token = "0x4005FB9")]
        [FieldOffset(Offset = "0x14")]
        [MinMaxVec2(0f, 2f, -1f)]
        public Vector2 DecalSize;

        [Token(Token = "0x4005FBA")]
        [FieldOffset(Offset = "0x1C")]
        [Range(1f, 10f)]
        public int TileSheetRows;

        [Token(Token = "0x4005FBB")]
        [FieldOffset(Offset = "0x20")]
        [Range(1f, 10f)]
        public int TileSheetColumns;

        [Token(Token = "0x4005FBC")]
        [FieldOffset(Offset = "0x28")]
        public MaterialType[] DecalMaterialType;

        [Token(Token = "0x4005FBD")]
        [FieldOffset(Offset = "0x30")]
        public Material DecalMaterial;

        [Token(Token = "0x4005FBE")]
        [FieldOffset(Offset = "0x38")]
        public Material DynamicDecalMaterial;

        [Token(Token = "0x4005FBF")]
        [FieldOffset(Offset = "0x40")]
        [HideInInspector]
        public float TileUSize;

        [Token(Token = "0x4005FC0")]
        [FieldOffset(Offset = "0x44")]
        [HideInInspector]
        public float TileVSize;

        [Token(Token = "0x4005FC1")]
        [FieldOffset(Offset = "0x48")]
        [HideInInspector]
        public bool IsTiled;

        [Token(Token = "0x600680F")]
        [Address(RVA = "0x20E8CA0", Offset = "0x20E76A0", VA = "0x1820E8CA0")]
        public void Init()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600680F token=0x600680F RVA=0x20E8CA0");
        }

        [Token(Token = "0x6006810")]
        [Address(RVA = "0x20E8CF0", Offset = "0x20E76F0", VA = "0x1820E8CF0")]
        public SingleDecal()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006810 token=0x6006810 RVA=0x20E8CF0");
        }
    }

    [Token(Token = "0x2000F63")]
    private class CameraData
    {
        [Token(Token = "0x4005FC2")]
        [FieldOffset(Offset = "0x10")]
        public CommandBuffer StaticDecalsBuffer;

        [Token(Token = "0x4005FC3")]
        [FieldOffset(Offset = "0x18")]
        public CommandBuffer DynamicDecalsBuffer;

        [Token(Token = "0x4005FC4")]
        [FieldOffset(Offset = "0x20")]
        public CullingGroup CullGroup;

        [Token(Token = "0x4005FC5")]
        [FieldOffset(Offset = "0x28")]
        public bool IsStaticBufferDirty;

        [Token(Token = "0x4005FC6")]
        [FieldOffset(Offset = "0x29")]
        public bool IsDynamicBufferDirty;

        [Token(Token = "0x6006811")]
        [Address(RVA = "0x20E8D10", Offset = "0x20E7710", VA = "0x1820E8D10")]
        public CameraData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006811 token=0x6006811 RVA=0x20E8D10");
        }
    }

    [Token(Token = "0x4005F8D")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [Range(0.001f, 3f)]
    private float _decalProjectorHeight;

    [Token(Token = "0x4005F8E")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    [Range(0.001f, 3f)]
    private float _decalProjectorHeightForGrenade;

    [Token(Token = "0x4005F8F")]
    [FieldOffset(Offset = "0x28")]
    [Range(1f, 1024f)]
    [SerializeField]
    private int _maxDecals;

    [Token(Token = "0x4005F90")]
    [FieldOffset(Offset = "0x2C")]
    [Range(1f, 1024f)]
    [SerializeField]
    private int _maxDynamicDecals;

    [Token(Token = "0x4005F91")]
    [FieldOffset(Offset = "0x30")]
    [Range(1f, 1000f)]
    [SerializeField]
    private int _cullDistance;

    [Token(Token = "0x4005F92")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private SingleDecal[] _decals;

    [Token(Token = "0x4005F93")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private SingleDecal _environmentBlood;

    [Token(Token = "0x4005F94")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private SingleDecal _bleedingDecal;

    [Token(Token = "0x4005F95")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private SingleDecal _grenadeDecal;

    [Token(Token = "0x4005F96")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private SingleDecal _genericDecal;

    [Token(Token = "0x4005F97")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Mesh _cube;

    [Token(Token = "0x4005F98")]
    [FieldOffset(Offset = "0x68")]
    private readonly Queue<ManagedMesh> _managedMeshes;

    [Token(Token = "0x4005F99")]
    [FieldOffset(Offset = "0x70")]
    private readonly Dictionary<Material, ManagedMesh> _meshesDict;

    [Token(Token = "0x4005F9A")]
    [FieldOffset(Offset = "0x78")]
    private readonly Dictionary<MaterialType, SingleDecal> _decalsDict;

    [Token(Token = "0x4005F9B")]
    [FieldOffset(Offset = "0x80")]
    private int _currentDecalIndex;

    [Token(Token = "0x4005F9C")]
    [FieldOffset(Offset = "0x84")]
    private int _maxVertsInMesh;

    [Token(Token = "0x4005F9D")]
    [FieldOffset(Offset = "0x88")]
    private int _normalsId;

    [Token(Token = "0x4005F9E")]
    [FieldOffset(Offset = "0x90")]
    private Dictionary<Camera, CameraData> _cameras;

    [Token(Token = "0x4005F9F")]
    [FieldOffset(Offset = "0x98")]
    private BoundingSphere[] _dynamicDecalsBoundingSpheres;

    [Token(Token = "0x4005FA0")]
    [FieldOffset(Offset = "0xA0")]
    private int _currentDynamicDecalIndex;

    [Token(Token = "0x4005FA1")]
    [FieldOffset(Offset = "0xA8")]
    private List<DynamicDeferredDecalRenderer> _dynamicDecals;

    [Token(Token = "0x4005FA2")]
    [FieldOffset(Offset = "0xB0")]
    private Vector4[] _decalUv0Right;

    [Token(Token = "0x4005FA3")]
    [FieldOffset(Offset = "0xB8")]
    private Vector4[] _decalUv1Up;

    [Token(Token = "0x4005FA4")]
    [FieldOffset(Offset = "0xC0")]
    private Vector4[] _decalUv2Fwd;

    [Token(Token = "0x4005FA5")]
    [FieldOffset(Offset = "0xC8")]
    private Vector3[] _newDecalVerts;

    [Token(Token = "0x4005FA6")]
    [FieldOffset(Offset = "0xD0")]
    private Vector3[] _newDecalNormals;

    [Token(Token = "0x4005FA7")]
    [FieldOffset(Offset = "0xD8")]
    private Vector4[] _newDecalTangents;

    [Token(Token = "0x4005FA8")]
    [FieldOffset(Offset = "0xE0")]
    private Transform _dynamicDecalsParent;

    [Token(Token = "0x4005FA9")]
    private const float MaxStaticDecalSize = 0.4f;

    [Token(Token = "0x4005FAA")]
    [FieldOffset(Offset = "0xE8")]
    private CommandBuffer _staticBuf;

    [Token(Token = "0x4005FAB")]
    [FieldOffset(Offset = "0xF0")]
    private CommandBuffer _dynamicBuf;

    [Token(Token = "0x4005FAC")]
    [FieldOffset(Offset = "0xF8")]
    private bool _updateBuffersInNewCamera;

    [Token(Token = "0x60067EF")]
    [Address(RVA = "0x20E0320", Offset = "0x20DED20", VA = "0x1820E0320")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067EF token=0x60067EF RVA=0x20E0320");
    }

    [Token(Token = "0x60067F0")]
    [Address(RVA = "0x20E0FF0", Offset = "0x20DF9F0", VA = "0x1820E0FF0")]
    public void DrawDecal(RaycastHit hit, BallisticCollider hitCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067F0 token=0x60067F0 RVA=0x20E0FF0");
    }

    [Token(Token = "0x60067F1")]
    [Address(RVA = "0x20E1040", Offset = "0x20DFA40", VA = "0x1820E1040")]
    public void SetMaxStaticDecals(int maxDecals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067F1 token=0x60067F1 RVA=0x20E1040");
    }

    [Token(Token = "0x60067F2")]
    [Address(RVA = "0x20E1240", Offset = "0x20DFC40", VA = "0x1820E1240")]
    public void SetMaxDynamicDecals(int maxDecals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067F2 token=0x60067F2 RVA=0x20E1240");
    }

    [Token(Token = "0x60067F3")]
    [Address(RVA = "0x20E1460", Offset = "0x20DFE60", VA = "0x1820E1460")]
    public void EmitBloodOnEnvironment(Vector3 position, Vector3 normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067F3 token=0x60067F3 RVA=0x20E1460");
    }

    [Token(Token = "0x60067F4")]
    [Address(RVA = "0x20E1740", Offset = "0x20E0140", VA = "0x1820E1740")]
    public void EmitBleeding(Vector3 position, Vector3 normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067F4 token=0x60067F4 RVA=0x20E1740");
    }

    [Token(Token = "0x60067F5")]
    [Address(RVA = "0x20E1A20", Offset = "0x20E0420", VA = "0x1820E1A20")]
    public void DrawDecal(Vector3 position, Vector3 normal, BallisticCollider hitCollider, bool isGrenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067F5 token=0x60067F5 RVA=0x20E1A20");
    }

    [Token(Token = "0x60067F6")]
    [Address(RVA = "0x20E2110", Offset = "0x20E0B10", VA = "0x1820E2110")]
    private SingleDecal GetSingleDecal(BallisticCollider hitCollider, bool isGrenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067F6 token=0x60067F6 RVA=0x20E2110");
    }

    [Token(Token = "0x60067F7")]
    [Address(RVA = "0x20E2290", Offset = "0x20E0C90", VA = "0x1820E2290")]
    private void CreateManagedMeshes(int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067F7 token=0x60067F7 RVA=0x20E2290");
    }

    [Token(Token = "0x60067F8")]
    [Address(RVA = "0x20E2360", Offset = "0x20E0D60", VA = "0x1820E2360")]
    private ManagedMesh GetManagedMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067F8 token=0x60067F8 RVA=0x20E2360");
    }

    [Token(Token = "0x60067F9")]
    [Address(RVA = "0x20E2440", Offset = "0x20E0E40", VA = "0x1820E2440")]
    private void CreateDynamicDecals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067F9 token=0x60067F9 RVA=0x20E2440");
    }

    [Token(Token = "0x60067FA")]
    [Address(RVA = "0x20E2D60", Offset = "0x20E1760", VA = "0x1820E2D60")]
    private void DestroyDynamicDecals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067FA token=0x60067FA RVA=0x20E2D60");
    }

    [Token(Token = "0x60067FB")]
    [Address(RVA = "0x20E3120", Offset = "0x20E1B20", VA = "0x1820E3120")]
    private void GetDynamicDecal(
        Vector3 position,
        Vector3 normal,
        BallisticCollider hitCollider,
        SingleDecal currentDecal,
        Material currentMaterial,
        float projectorHeight
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067FB token=0x60067FB RVA=0x20E3120");
    }

    [Token(Token = "0x60067FC")]
    [Address(RVA = "0x20E3A70", Offset = "0x20E2470", VA = "0x1820E3A70")]
    private void AddCubeToMesh(Vector3 position, Vector3 normal, ManagedMesh mesh, SingleDecal decal, float projectorHeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067FC token=0x60067FC RVA=0x20E3A70");
    }

    [Token(Token = "0x60067FD")]
    [Address(RVA = "0x20E46A0", Offset = "0x20E30A0", VA = "0x1820E46A0")]
    private void CreateDecalMesh(SingleDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067FD token=0x60067FD RVA=0x20E46A0");
    }

    [Token(Token = "0x60067FE")]
    [Address(RVA = "0x20E4830", Offset = "0x20E3230", VA = "0x1820E4830")]
    public void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067FE token=0x60067FE RVA=0x20E4830");
    }

    [Token(Token = "0x60067FF")]
    [Address(RVA = "0x20E4840", Offset = "0x20E3240", VA = "0x1820E4840")]
    private void ClearCamData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067FF token=0x60067FF RVA=0x20E4840");
    }

    [Token(Token = "0x6006800")]
    [Address(RVA = "0x20E4B80", Offset = "0x20E3580", VA = "0x1820E4B80")]
    public void OnPreCullCameraRender(Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006800 token=0x6006800 RVA=0x20E4B80");
    }

    [Token(Token = "0x6006801")]
    [Address(RVA = "0x20E5B40", Offset = "0x20E4540", VA = "0x1820E5B40")]
    public void OnPreCameraRender(Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006801 token=0x6006801 RVA=0x20E5B40");
    }

    [Token(Token = "0x6006802")]
    [Address(RVA = "0x20E5CC0", Offset = "0x20E46C0", VA = "0x1820E5CC0")]
    private void UpdateBuffer(CommandBuffer buffer, Camera currentCamera, Action<Camera, CommandBuffer> drawFunc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006802 token=0x6006802 RVA=0x20E5CC0");
    }

    [Token(Token = "0x6006803")]
    [Address(RVA = "0x20E6140", Offset = "0x20E4B40", VA = "0x1820E6140")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006803 token=0x6006803 RVA=0x20E6140");
    }

    [Token(Token = "0x6006804")]
    [Address(RVA = "0x20E6300", Offset = "0x20E4D00", VA = "0x1820E6300")]
    private void DrawDynamicDecals(Camera currentCamera, CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006804 token=0x6006804 RVA=0x20E6300");
    }

    [Token(Token = "0x6006805")]
    [Address(RVA = "0x20E6610", Offset = "0x20E5010", VA = "0x1820E6610")]
    private void DrawStaticDecals(Camera currentCamera, CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006805 token=0x6006805 RVA=0x20E6610");
    }

    [Token(Token = "0x6006806")]
    [Address(RVA = "0x20E6880", Offset = "0x20E5280", VA = "0x1820E6880")]
    private bool CanBeRendered(Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006806 token=0x6006806 RVA=0x20E6880");
    }

    [Token(Token = "0x6006807")]
    [Address(RVA = "0x20E6C40", Offset = "0x20E5640", VA = "0x1820E6C40")]
    private void MakeDynamicBufferDirty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006807 token=0x6006807 RVA=0x20E6C40");
    }

    [Token(Token = "0x6006808")]
    [Address(RVA = "0x20E6DD0", Offset = "0x20E57D0", VA = "0x1820E6DD0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006808 token=0x6006808 RVA=0x20E6DD0");
    }

    [Token(Token = "0x6006809")]
    [Address(RVA = "0x20E7710", Offset = "0x20E6110", VA = "0x1820E7710")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006809 token=0x6006809 RVA=0x20E7710");
    }

    [Token(Token = "0x600680A")]
    [Address(RVA = "0x20E7C50", Offset = "0x20E6650", VA = "0x1820E7C50")]
    public DeferredDecalRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600680A token=0x600680A RVA=0x20E7C50");
    }
}
