// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000D51")]
[ExecuteInEditMode]
[ScriptOrder(20010)]
public class StaticDeferredDecalRenderer : MonoBehaviour
{
    [Token(Token = "0x2000D52")]
    public class DecalsData
    {
        [Token(Token = "0x4004F74")]
        [FieldOffset(Offset = "0x10")]
        public string Hash;

        [Token(Token = "0x4004F75")]
        [FieldOffset(Offset = "0x18")]
        public Material ParentMaterial;

        [Token(Token = "0x4004F76")]
        [FieldOffset(Offset = "0x20")]
        public Material OwnMaterial;

        [Token(Token = "0x4004F77")]
        [FieldOffset(Offset = "0x28")]
        public int DecalQueue;

        [Token(Token = "0x4004F78")]
        [FieldOffset(Offset = "0x30")]
        public List<StaticDeferredDecal> Decals;

        [Token(Token = "0x4004F79")]
        [FieldOffset(Offset = "0x38")]
        public Bounds Bounds;

        [Token(Token = "0x6005B5A")]
        [Address(RVA = "0x1F73460", Offset = "0x1F71E60", VA = "0x181F73460")]
        public DecalsData(string hash, Material decalMaterial, int decalQueue, List<StaticDeferredDecal> decals, Bounds initialBounds)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B5A token=0x6005B5A RVA=0x1F73460");
        }
    }

    [Token(Token = "0x2000D53")]
    private class CameraDecalsCommandBuffers
    {
        [Token(Token = "0x4004F7A")]
        [FieldOffset(Offset = "0x10")]
        public CommandBuffer BeginCB;

        [Token(Token = "0x4004F7B")]
        [FieldOffset(Offset = "0x18")]
        public CommandBuffer EndCB;

        [Token(Token = "0x4004F7C")]
        [FieldOffset(Offset = "0x20")]
        public HashSet<CommandBuffer> DrawCBs;

        [Token(Token = "0x6005B5B")]
        [Address(RVA = "0x1F73650", Offset = "0x1F72050", VA = "0x181F73650")]
        public CameraDecalsCommandBuffers()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B5B token=0x6005B5B RVA=0x1F73650");
        }
    }

    [Token(Token = "0x4004F4C")]
    [FieldOffset(Offset = "0x20")]
    public int DecalsGridSize;

    [Token(Token = "0x4004F4D")]
    [FieldOffset(Offset = "0x28")]
    private BoundingFrustum CameraFrustum;

    [Token(Token = "0x4004F4E")]
    [FieldOffset(Offset = "0x30")]
    public bool UseQuadTreeRenderInEditor;

    [Token(Token = "0x4004F4F")]
    [FieldOffset(Offset = "0x31")]
    public bool UseQuadTreeRenderInPlayMode;

    [Token(Token = "0x4004F50")]
    [FieldOffset(Offset = "0x32")]
    public bool UseTexturesQuadTreeInEditor;

    [Token(Token = "0x4004F51")]
    [FieldOffset(Offset = "0x33")]
    public bool UseTexturesQuadTreeInPlayMode;

    [Token(Token = "0x4004F52")]
    [FieldOffset(Offset = "0x34")]
    public bool QuadTreeRecordPerFrame;

    [Token(Token = "0x4004F53")]
    [FieldOffset(Offset = "0x35")]
    public bool UseTreeAsync;

    [Token(Token = "0x4004F54")]
    [FieldOffset(Offset = "0x36")]
    private bool _oldUseRenderGrid;

    [Token(Token = "0x4004F55")]
    [FieldOffset(Offset = "0x37")]
    private bool _oldUseTexturesGrid;

    [Token(Token = "0x4004F56")]
    [FieldOffset(Offset = "0x38")]
    public int TreeCmdBufMaxDepth;

    [Token(Token = "0x4004F57")]
    [FieldOffset(Offset = "0x3C")]
    public int TreeTexturesMaxDepth;

    [Token(Token = "0x4004F58")]
    [FieldOffset(Offset = "0x40")]
    public int TreeThreadSleepTime;

    [Token(Token = "0x4004F59")]
    [FieldOffset(Offset = "0x44")]
    private float CameraMaxHScale;

    [Token(Token = "0x4004F5A")]
    [FieldOffset(Offset = "0x48")]
    private float CameraMaxVScale;

    [Token(Token = "0x4004F5B")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static StaticDeferredDecalRenderer Instance__BackingField;

    [Token(Token = "0x4004F5C")]
    [FieldOffset(Offset = "0x4C")]
    private int _oldDecalsGridSize;

    [Token(Token = "0x4004F5D")]
    private const int MaxDecalsCount = 60000;

    [Token(Token = "0x4004F5E")]
    [FieldOffset(Offset = "0x50")]
    private int _allDecalsCount;

    [Token(Token = "0x4004F5F")]
    [FieldOffset(Offset = "0x54")]
    private bool _decalBuffersDirty;

    [Token(Token = "0x4004F60")]
    [FieldOffset(Offset = "0x55")]
    private bool _instancesBuilt;

    [Token(Token = "0x4004F61")]
    [FieldOffset(Offset = "0x58")]
    private readonly DictionaryListHydra<string, DecalsData> _decals;

    [Token(Token = "0x4004F62")]
    [FieldOffset(Offset = "0x60")]
    private readonly Dictionary<StaticDeferredDecal, string> _decalHashes;

    [Token(Token = "0x4004F63")]
    [FieldOffset(Offset = "0x68")]
    private readonly SortedList<string, StaticDeferredDecalDrawInstance> _instances;

    [Token(Token = "0x4004F64")]
    [FieldOffset(Offset = "0x70")]
    private readonly Dictionary<Camera, CameraDecalsCommandBuffers> _cameras;

    [Token(Token = "0x4004F65")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _bumpMapTextureID;

    [Token(Token = "0x4004F66")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _decalID;

    [Token(Token = "0x4004F67")]
    [FieldOffset(Offset = "0x78")]
    private Mesh _decalMesh;

    [Token(Token = "0x4004F68")]
    [FieldOffset(Offset = "0x80")]
    private StaticDeferredDecalQuadTree _quadTree;

    [Token(Token = "0x4004F69")]
    [FieldOffset(Offset = "0x88")]
    private Dictionary<Texture2D, TextureQuadTree> _texturesQuadTrees;

    [Token(Token = "0x4004F6A")]
    [FieldOffset(Offset = "0x90")]
    private List<TextureQuadTree> _texturesQuadTreesList;

    [Token(Token = "0x4004F6B")]
    [FieldOffset(Offset = "0x98")]
    public int UpdateTexturesPerFrame;

    [Token(Token = "0x4004F6C")]
    [FieldOffset(Offset = "0x9C")]
    private int _lastUpdatedTexture;

    [Token(Token = "0x4004F6D")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int[] _trigs;

    [Token(Token = "0x4004F6E")]
    [FieldOffset(Offset = "0x18")]
    private static readonly Vector3[] _verts;

    [Token(Token = "0x4004F6F")]
    [FieldOffset(Offset = "0xA0")]
    private readonly RenderTargetIdentifier[] _mrt;

    [Token(Token = "0x4004F70")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _normalsId;

    [Token(Token = "0x4004F71")]
    [FieldOffset(Offset = "0xA8")]
    private Vector4[] frustumPlanesVectors;

    [Token(Token = "0x4004F72")]
    [FieldOffset(Offset = "0xB0")]
    private Plane[] frustumPlanes;

    [Token(Token = "0x4004F73")]
    [FieldOffset(Offset = "0xB8")]
    private Vector3[] corners;

    [Token(Token = "0x17000DBE")]
    public static StaticDeferredDecalRenderer Instance
    {
        [Token(Token = "0x6005B35")]
        [Address(RVA = "0x1F6AE90", Offset = "0x1F69890", VA = "0x181F6AE90")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B35 token=0x6005B35 RVA=0x1F6AE90"); }
        [Token(Token = "0x6005B36")]
        [Address(RVA = "0x1F6AEF0", Offset = "0x1F698F0", VA = "0x181F6AEF0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B36 token=0x6005B36 RVA=0x1F6AEF0"); }
    }

    [Token(Token = "0x6005B37")]
    [Address(RVA = "0x1F6AFA0", Offset = "0x1F699A0", VA = "0x181F6AFA0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B37 token=0x6005B37 RVA=0x1F6AFA0");
    }

    [Token(Token = "0x6005B38")]
    [Address(RVA = "0x1F6B460", Offset = "0x1F69E60", VA = "0x181F6B460")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B38 token=0x6005B38 RVA=0x1F6B460");
    }

    [Token(Token = "0x6005B39")]
    [Address(RVA = "0x1F6B740", Offset = "0x1F6A140", VA = "0x181F6B740")]
    private void ClearTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B39 token=0x6005B39 RVA=0x1F6B740");
    }

    [Token(Token = "0x6005B3A")]
    [Address(RVA = "0x1F6BAA0", Offset = "0x1F6A4A0", VA = "0x181F6BAA0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B3A token=0x6005B3A RVA=0x1F6BAA0");
    }

    [Token(Token = "0x6005B3B")]
    [Address(RVA = "0x1F6BC00", Offset = "0x1F6A600", VA = "0x181F6BC00")]
    private void CreateMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B3B token=0x6005B3B RVA=0x1F6BC00");
    }

    [Token(Token = "0x6005B3C")]
    [Address(RVA = "0x1F6BE70", Offset = "0x1F6A870", VA = "0x181F6BE70")]
    private Mesh GetMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B3C token=0x6005B3C RVA=0x1F6BE70");
    }

    [Token(Token = "0x6005B3D")]
    [Address(RVA = "0x1F6BF50", Offset = "0x1F6A950", VA = "0x181F6BF50")]
    private void DestroyMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B3D token=0x6005B3D RVA=0x1F6BF50");
    }

    [Token(Token = "0x6005B3E")]
    [Address(RVA = "0x1F6C080", Offset = "0x1F6AA80", VA = "0x181F6C080")]
    private void RegisterDecal(StaticDeferredDecal decal, bool updateInstances)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B3E token=0x6005B3E RVA=0x1F6C080");
    }

    [Token(Token = "0x6005B3F")]
    [Address(RVA = "0x1F6C100", Offset = "0x1F6AB00", VA = "0x181F6C100")]
    private void UnregisterDecal(StaticDeferredDecal decal, bool updateInstances)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B3F token=0x6005B3F RVA=0x1F6C100");
    }

    [Token(Token = "0x6005B40")]
    [Address(RVA = "0x1F6C110", Offset = "0x1F6AB10", VA = "0x181F6C110")]
    private string ComputeHash(StaticDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B40 token=0x6005B40 RVA=0x1F6C110");
    }

    [Token(Token = "0x6005B41")]
    [Address(RVA = "0x1F6C670", Offset = "0x1F6B070", VA = "0x181F6C670")]
    private void ComputeDecalMinMaxPoints(StaticDeferredDecal decal, ref Vector3 minPoint, ref Vector3 maxPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B41 token=0x6005B41 RVA=0x1F6C670");
    }

    [Token(Token = "0x6005B42")]
    [Address(RVA = "0x1F6CAB0", Offset = "0x1F6B4B0", VA = "0x181F6CAB0")]
    private void AddDecal(StaticDeferredDecal decal, bool updateInstances)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B42 token=0x6005B42 RVA=0x1F6CAB0");
    }

    [Token(Token = "0x6005B43")]
    [Address(RVA = "0x1F6D380", Offset = "0x1F6BD80", VA = "0x181F6D380")]
    private void RemoveDecal(StaticDeferredDecal decal, bool updateInstances)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B43 token=0x6005B43 RVA=0x1F6D380");
    }

    [Token(Token = "0x6005B44")]
    [Address(RVA = "0x1F6DC40", Offset = "0x1F6C640", VA = "0x181F6DC40")]
    public StaticDeferredDecalDrawInstance[] GetDecalDrawInstancesArray()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B44 token=0x6005B44 RVA=0x1F6DC40");
    }

    [Token(Token = "0x6005B45")]
    [Address(RVA = "0x1F6DF40", Offset = "0x1F6C940", VA = "0x181F6DF40")]
    private void AddEarlyDecals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B45 token=0x6005B45 RVA=0x1F6DF40");
    }

    [Token(Token = "0x6005B46")]
    [Address(RVA = "0x1F6E0B0", Offset = "0x1F6CAB0", VA = "0x181F6E0B0")]
    private void SubscribeOnDecalEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B46 token=0x6005B46 RVA=0x1F6E0B0");
    }

    [Token(Token = "0x6005B47")]
    [Address(RVA = "0x1F6E400", Offset = "0x1F6CE00", VA = "0x181F6E400")]
    private void UnsubscribeFromDecalEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B47 token=0x6005B47 RVA=0x1F6E400");
    }

    [Token(Token = "0x6005B48")]
    [Address(RVA = "0x1F6E750", Offset = "0x1F6D150", VA = "0x181F6E750")]
    private void SubscribeOnCameraEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B48 token=0x6005B48 RVA=0x1F6E750");
    }

    [Token(Token = "0x6005B49")]
    [Address(RVA = "0x1F6E8C0", Offset = "0x1F6D2C0", VA = "0x181F6E8C0")]
    private void UnsubscribeFromCameraEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B49 token=0x6005B49 RVA=0x1F6E8C0");
    }

    [Token(Token = "0x6005B4A")]
    [Address(RVA = "0x1F6EA30", Offset = "0x1F6D430", VA = "0x181F6EA30")]
    private void CameraRender(Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B4A token=0x6005B4A RVA=0x1F6EA30");
    }

    [Token(Token = "0x6005B4B")]
    [Address(RVA = "0x1F6EC80", Offset = "0x1F6D680", VA = "0x181F6EC80")]
    private void AddCommandBufferOnCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B4B token=0x6005B4B RVA=0x1F6EC80");
    }

    [Token(Token = "0x6005B4C")]
    [Address(RVA = "0x1F6EFA0", Offset = "0x1F6D9A0", VA = "0x181F6EFA0")]
    public void UpdateInstancesBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B4C token=0x6005B4C RVA=0x1F6EFA0");
    }

    [Token(Token = "0x6005B4D")]
    [Address(RVA = "0x1F6F640", Offset = "0x1F6E040", VA = "0x181F6F640")]
    private void ConstructQuadTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B4D token=0x6005B4D RVA=0x1F6F640");
    }

    [Token(Token = "0x6005B4E")]
    [Address(RVA = "0x1F6FFD0", Offset = "0x1F6E9D0", VA = "0x181F6FFD0")]
    private bool FrustumTest(StaticDeferredDecalDrawInstance drawInstance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B4E token=0x6005B4E RVA=0x1F6FFD0");
    }

    [Token(Token = "0x6005B4F")]
    [Address(RVA = "0x1F704D0", Offset = "0x1F6EED0", VA = "0x181F704D0")]
    private void UpdateBuffer(Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B4F token=0x6005B4F RVA=0x1F704D0");
    }

    [Token(Token = "0x6005B50")]
    [Address(RVA = "0x1F71B30", Offset = "0x1F70530", VA = "0x181F71B30")]
    private void QuadTreeNodePreDraw(CommandBuffer cmdBuf)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B50 token=0x6005B50 RVA=0x1F71B30");
    }

    [Token(Token = "0x6005B51")]
    [Address(RVA = "0x1F71BC0", Offset = "0x1F705C0", VA = "0x181F71BC0")]
    private void ClearCamerasData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B51 token=0x6005B51 RVA=0x1F71BC0");
    }

    [Token(Token = "0x6005B52")]
    [Address(RVA = "0x1F71EE0", Offset = "0x1F708E0", VA = "0x181F71EE0")]
    private void RemoveCommandBuffersForCamera(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B52 token=0x6005B52 RVA=0x1F71EE0");
    }

    [Token(Token = "0x6005B53")]
    [Address(RVA = "0x1F72160", Offset = "0x1F70B60", VA = "0x181F72160")]
    private void ClearDecals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B53 token=0x6005B53 RVA=0x1F72160");
    }

    [Token(Token = "0x6005B54")]
    [Address(RVA = "0x1F72600", Offset = "0x1F71000", VA = "0x181F72600")]
    public void ReInitialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B54 token=0x6005B54 RVA=0x1F72600");
    }

    [Token(Token = "0x6005B55")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B55 token=0x6005B55 RVA=0x6C2000");
    }

    [Token(Token = "0x6005B56")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void RefreshDecals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B56 token=0x6005B56 RVA=0x6C2000");
    }

    [Token(Token = "0x6005B57")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B57 token=0x6005B57 RVA=0x6C2000");
    }

    [Token(Token = "0x6005B58")]
    [Address(RVA = "0x1F72650", Offset = "0x1F71050", VA = "0x181F72650")]
    public StaticDeferredDecalRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B58 token=0x6005B58 RVA=0x1F72650");
    }

    [Token(Token = "0x6005B59")]
    [Address(RVA = "0x1F72F10", Offset = "0x1F71910", VA = "0x181F72F10")]
    static StaticDeferredDecalRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B59 token=0x6005B59 RVA=0x1F72F10");
    }
}
