// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

namespace AbsolutDecals;

[Serializable]
[Token(Token = "0x2000F69")]
[ExecuteInEditMode]
public class DecalSystem : MonoBehaviourSingleton<DecalSystem>
{
    [Token(Token = "0x2000F6A")]
    public enum BakeResult
    {
        [Token(Token = "0x4006010")]
        Unsuccess,

        [Token(Token = "0x4006011")]
        BakedToSkinnedMesh,

        [Token(Token = "0x4006012")]
        BakedToMesh,
    }

    [Serializable]
    [Token(Token = "0x2000F6B")]
    public class SingleDecal
    {
        [Token(Token = "0x4006013")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Material DecalMaterial;

        [Token(Token = "0x4006014")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int TileSheetRows;

        [Token(Token = "0x4006015")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public int TileSheetColumns;

        [Token(Token = "0x4006016")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool UseRandomScale;

        [Token(Token = "0x4006017")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public Vector3 MaxScale;

        [Token(Token = "0x4006018")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Vector3 MinScale;

        [Token(Token = "0x4006019")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public bool CanRotate;

        [Token(Token = "0x400601A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public MaterialType TypeOfMaterial;

        [Token(Token = "0x400601B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        private bool _isPrecalculated;

        [Token(Token = "0x400601C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private Vector2[][] uvSet;

        [Token(Token = "0x600685A")]
        [Address(RVA = "0x20F4B90", Offset = "0x20F3590", VA = "0x1820F4B90")]
        public Vector3 GetScale()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600685A token=0x600685A RVA=0x20F4B90");
        }

        [Token(Token = "0x600685B")]
        [Address(RVA = "0x20F4CB0", Offset = "0x20F36B0", VA = "0x1820F4CB0")]
        public Vector2[] GetUv()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600685B token=0x600685B RVA=0x20F4CB0");
        }

        [Token(Token = "0x600685C")]
        [Address(RVA = "0x20F4DF0", Offset = "0x20F37F0", VA = "0x1820F4DF0")]
        private void CalculateUv()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600685C token=0x600685C RVA=0x20F4DF0");
        }

        [Token(Token = "0x600685D")]
        [Address(RVA = "0x20F5150", Offset = "0x20F3B50", VA = "0x1820F5150")]
        public SingleDecal()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600685D token=0x600685D RVA=0x20F5150");
        }
    }

    [Token(Token = "0x4005FEA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public SingleDecal DefaultMaterial;

    [Token(Token = "0x4005FEB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public SingleDecal BloodOnWallsMaterial;

    [Token(Token = "0x4005FEC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public SingleDecal[] Decals;

    [Token(Token = "0x4005FED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private List<Renderer> _renderers;

    [Token(Token = "0x4005FEE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private List<Mesh> _meshes;

    [Token(Token = "0x4005FEF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private List<TemporaryMesh> _tmpMeshes;

    [Token(Token = "0x4005FF0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private List<Transform> _transforms;

    [Token(Token = "0x4005FF1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private List<Renderer> _staticRenderers;

    [Token(Token = "0x4005FF2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private List<Mesh> _staticMeshes;

    [Token(Token = "0x4005FF3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    private List<TemporaryMesh> _staticTmpMeshes;

    [Token(Token = "0x4005FF4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private List<Transform> _staticTransforms;

    [Token(Token = "0x4005FF5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public int count;

    [Token(Token = "0x4005FF6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static List<SkinnedMeshRenderer> _skinnedMeshRenderers;

    [Token(Token = "0x4005FF7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static List<BoneWeight[]> _skinnedMeshBoneWeights;

    [Token(Token = "0x4005FF8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static List<Transform> _skinnedMeshTransforms;

    [Token(Token = "0x4005FF9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    [SerializeField]
    private float _offset;

    [Token(Token = "0x4005FFA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private string[] _ignoreProjectorTags;

    [Token(Token = "0x4005FFB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private LayerMask _ingoreDecalsLayers;

    [Token(Token = "0x4005FFC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
    [SerializeField]
    private int _maxDecalsOnSkinMesh;

    [Token(Token = "0x4005FFD")]
    private const string IgnoreProjectorTag = "DecalIgnore";

    [Token(Token = "0x4005FFE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static TemporaryMesh _terrainMesh;

    [Token(Token = "0x4005FFF")]
    private const int _maxUniqueDecalQueueCapasity = 20;

    [Token(Token = "0x4006000")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static GameObject _decalsParent;

    [Token(Token = "0x4006001")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private int MaxMeshVerticies;

    [Token(Token = "0x4006002")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    [SerializeField]
    private bool _includeTerrain;

    [Token(Token = "0x4006003")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private static Dictionary<Material, List<MeshFilter>> _bakedMeshes;

    [Token(Token = "0x4006004")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private static Dictionary<Material, MeshFilter> _bakedReusableMeshes;

    [Token(Token = "0x4006005")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private static Dictionary<MeshFilter, List<ProjectorHelper>> _reusableMeshesProjectors;

    [Token(Token = "0x4006006")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private static Dictionary<DecalProjector, ProjectorHelper> _projectors;

    [Token(Token = "0x4006007")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private static Dictionary<DecalProjector, GameObject> _uniqueMeshes;

    [Token(Token = "0x4006008")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private static Queue<GameObject> _uniqueMeshObjects;

    [Token(Token = "0x4006009")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private static Dictionary<SkinnedMeshRenderer, List<SkinnedMeshRenderer>> _skinnedDecals;

    [Token(Token = "0x400600A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private static int _currentIndex;

    [Token(Token = "0x400600B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public Action<List<Mesh>> OnAssetsReadyToSave;

    [Token(Token = "0x400600C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public static Action CallProjectors;

    [Token(Token = "0x400600D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private GameObject ProjectorsParent__BackingField;

    [Token(Token = "0x400600E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private List<Mesh> _skinnedMeshes;

    [Token(Token = "0x17001024")]
    public GameObject ProjectorsParent
    {
        [Token(Token = "0x6006837")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006837 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProjectorsParent__BackingField;
        }
        [Token(Token = "0x6006838")]
        [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006838 token=0x6006838 RVA=0x722B00"); }
    }

    [Token(Token = "0x6006836")]
    [Address(RVA = "0x20EBAB0", Offset = "0x20EA4B0", VA = "0x1820EBAB0")]
    protected DecalSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006836 token=0x6006836 RVA=0x20EBAB0");
    }

    [Token(Token = "0x6006839")]
    [Address(RVA = "0x20EBFF0", Offset = "0x20EA9F0", VA = "0x1820EBFF0", Slot = "4")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006839 token=0x6006839 RVA=0x20EBFF0");
    }

    [Token(Token = "0x600683A")]
    [Address(RVA = "0x20EC0D0", Offset = "0x20EAAD0", VA = "0x1820EC0D0")]
    private void CallDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600683A token=0x600683A RVA=0x20EC0D0");
    }

    [Token(Token = "0x600683B")]
    [Address(RVA = "0x20EC0E0", Offset = "0x20EAAE0", VA = "0x1820EC0E0")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600683B token=0x600683B RVA=0x20EC0E0");
    }

    [Token(Token = "0x600683C")]
    [Address(RVA = "0x20EC180", Offset = "0x20EAB80", VA = "0x1820EC180")]
    public void UpdateSkinnedMeshSceneData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600683C token=0x600683C RVA=0x20EC180");
    }

    [Token(Token = "0x600683D")]
    [Address(RVA = "0x20EC4A0", Offset = "0x20EAEA0", VA = "0x1820EC4A0")]
    public void UpdateNonStaticSceneData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600683D token=0x600683D RVA=0x20EC4A0");
    }

    [Token(Token = "0x600683E")]
    [Address(RVA = "0x20EC4B0", Offset = "0x20EAEB0", VA = "0x1820EC4B0")]
    public void UpdateSceneData(bool updateStatic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600683E token=0x600683E RVA=0x20EC4B0");
    }

    [Token(Token = "0x600683F")]
    [Address(RVA = "0x20EDAB0", Offset = "0x20EC4B0", VA = "0x1820EDAB0")]
    public void UpdateStaticSceneData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600683F token=0x600683F RVA=0x20EDAB0");
    }

    [Token(Token = "0x6006840")]
    [Address(RVA = "0x20EDAC0", Offset = "0x20EC4C0", VA = "0x1820EDAC0")]
    private bool AddMeshToList(Renderer currentRenderer, bool forStatic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006840 token=0x6006840 RVA=0x20EDAC0");
    }

    [Token(Token = "0x6006841")]
    [Address(RVA = "0x20EE230", Offset = "0x20ECC30", VA = "0x1820EE230")]
    public void RegisterRenderer(GameObject go)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006841 token=0x6006841 RVA=0x20EE230");
    }

    [Token(Token = "0x6006842")]
    [Address(RVA = "0x20EE4D0", Offset = "0x20ECED0", VA = "0x1820EE4D0")]
    public void BakeAndSaveAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006842 token=0x6006842 RVA=0x20EE4D0");
    }

    [Token(Token = "0x6006843")]
    [Address(RVA = "0x20EF690", Offset = "0x20EE090", VA = "0x1820EF690")]
    public SingleDecal GetDecal(MaterialType typeOfMaterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006843 token=0x6006843 RVA=0x20EF690");
    }

    [Token(Token = "0x6006844")]
    [Address(RVA = "0x20EF710", Offset = "0x20EE110", VA = "0x1820EF710")]
    public void RegisterProjector(DecalProjector projector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006844 token=0x6006844 RVA=0x20EF710");
    }

    [Token(Token = "0x6006845")]
    [Address(RVA = "0x20EF8B0", Offset = "0x20EE2B0", VA = "0x1820EF8B0")]
    public bool BakeUniqueDecal(DecalProjector projector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006845 token=0x6006845 RVA=0x20EF8B0");
    }

    [Token(Token = "0x6006846")]
    [Address(RVA = "0x20EFE20", Offset = "0x20EE820", VA = "0x1820EFE20")]
    public BakeResult BakeDecal(DecalProjector projector, bool bakeToReusableMesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006846 token=0x6006846 RVA=0x20EFE20");
    }

    [Token(Token = "0x6006847")]
    [Address(RVA = "0x20EFF10", Offset = "0x20EE910", VA = "0x1820EFF10")]
    private BakeResult BakeToReusableMesh(Material projectorMaterial, ProjectorHelper projectorHelper, DecalProjector projector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006847 token=0x6006847 RVA=0x20EFF10");
    }

    [Token(Token = "0x6006848")]
    [Address(RVA = "0x20F0820", Offset = "0x20EF220", VA = "0x1820F0820")]
    public BakeResult BakeToSkinnedMesh(TemporaryMesh meshToBake, DecalProjector projector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006848 token=0x6006848 RVA=0x20F0820");
    }

    [Token(Token = "0x6006849")]
    [Address(RVA = "0x20F0910", Offset = "0x20EF310", VA = "0x1820F0910")]
    public Transform GetRelativeTransform(SkinnedMeshRenderer doll, out bool success)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006849 token=0x6006849 RVA=0x20F0910");
    }

    [Token(Token = "0x600684A")]
    [Address(RVA = "0x20F0E20", Offset = "0x20EF820", VA = "0x1820F0E20")]
    private SkinnedMeshRenderer CreateSkinnedDecal(SkinnedMeshRenderer doll)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600684A token=0x600684A RVA=0x20F0E20");
    }

    [Token(Token = "0x600684B")]
    [Address(RVA = "0x20F1160", Offset = "0x20EFB60", VA = "0x1820F1160")]
    private BakeResult BakeToInfinityListOfMeshes(Material projectorMaterial, ProjectorHelper projectorHelper, DecalProjector projector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600684B token=0x600684B RVA=0x20F1160");
    }

    [Token(Token = "0x600684C")]
    [Address(RVA = "0x20F1560", Offset = "0x20EFF60", VA = "0x1820F1560")]
    private void AddToExistingMesh(ProjectorHelper projectorHelper, MeshFilter filter, Mesh mesh, TemporaryMesh tmpMesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600684C token=0x600684C RVA=0x20F1560");
    }

    [Token(Token = "0x600684D")]
    [Address(RVA = "0x20F1880", Offset = "0x20F0280", VA = "0x1820F1880")]
    private bool CreateNewMesh(
        DecalProjector projector,
        string namePrefix,
        Material projectorMaterial,
        ProjectorHelper projectorHelper,
        out MeshFilter resultFilter,
        [Optional] TemporaryMesh tmpMeshPrecalc
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600684D token=0x600684D RVA=0x20F1880");
    }

    [Token(Token = "0x600684E")]
    [Address(RVA = "0x20F1EC0", Offset = "0x20F08C0", VA = "0x1820F1EC0")]
    public void UnbakeDecal(DecalProjector projector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600684E token=0x600684E RVA=0x20F1EC0");
    }

    [Token(Token = "0x600684F")]
    [Address(RVA = "0x20F22F0", Offset = "0x20F0CF0", VA = "0x1820F22F0")]
    public TemporaryMesh GetDecalMesh(DecalProjector projector, bool inProjectorSpace)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600684F token=0x600684F RVA=0x20F22F0");
    }

    [Token(Token = "0x6006850")]
    [Address(RVA = "0x20F2490", Offset = "0x20F0E90", VA = "0x1820F2490", Slot = "5")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006850 token=0x6006850 RVA=0x20F2490");
    }

    [Token(Token = "0x6006851")]
    [Address(RVA = "0x20F2540", Offset = "0x20F0F40", VA = "0x1820F2540")]
    private void ClearAllLists()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006851 token=0x6006851 RVA=0x20F2540");
    }

    [Token(Token = "0x6006852")]
    [Address(RVA = "0x20F2AE0", Offset = "0x20F14E0", VA = "0x1820F2AE0")]
    public void ClearStaticLists()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006852 token=0x6006852 RVA=0x20F2AE0");
    }

    [Token(Token = "0x6006853")]
    [Address(RVA = "0x20F2DB0", Offset = "0x20F17B0", VA = "0x1820F2DB0")]
    private void ClearDynamicLists()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006853 token=0x6006853 RVA=0x20F2DB0");
    }

    [Token(Token = "0x6006854")]
    [Address(RVA = "0x20F3040", Offset = "0x20F1A40", VA = "0x1820F3040")]
    private void ClearSkinnedLists()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006854 token=0x6006854 RVA=0x20F3040");
    }

    [Token(Token = "0x6006855")]
    [Address(RVA = "0x20F32B0", Offset = "0x20F1CB0", VA = "0x1820F32B0")]
    private void OnDestroy(bool destroyProjectors)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006855 token=0x6006855 RVA=0x20F32B0");
    }

    [Token(Token = "0x6006856")]
    [Address(RVA = "0x20F3AB0", Offset = "0x20F24B0", VA = "0x1820F3AB0")]
    public void UnregisterProjector(DecalProjector decalProjector, bool destroyMesh = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006856 token=0x6006856 RVA=0x20F3AB0");
    }

    [Token(Token = "0x6006857")]
    [Address(RVA = "0x20EC0E0", Offset = "0x20EAAE0", VA = "0x1820EC0E0")]
    public void FindProjectors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006857 token=0x6006857 RVA=0x20EC0E0");
    }

    [Token(Token = "0x6006858")]
    [Address(RVA = "0x20F3E30", Offset = "0x20F2830", VA = "0x1820F3E30")]
    private static void UpdateProjectorsAfterRemoval(
        ProjectorHelper projector,
        Dictionary<DecalProjector, ProjectorHelper> projectorHelpers
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006858 token=0x6006858 RVA=0x20F3E30");
    }

    [Token(Token = "0x6006859")]
    [Address(RVA = "0x20F43F0", Offset = "0x20F2DF0", VA = "0x1820F43F0")]
    static DecalSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006859 token=0x6006859 RVA=0x20F43F0");
    }
}
