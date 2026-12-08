// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace Systems.Effects;

[Token(Token = "0x2000F7E")]
[ExecuteInEditMode]
public class TubeLightRenderer : MonoBehaviour
{
    [Token(Token = "0x4006099")]
    [MetadataOffset(Offset = "0x106936")]
    private const CameraEvent K_CAMERA_EVENT = default(CameraEvent);

    [Token(Token = "0x400609A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [HideInInspector]
    private Mesh _mesh;

    [Token(Token = "0x400609B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [HideInInspector]
    private Shader _shader;

    [Token(Token = "0x400609C")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _enabledInstancing;

    [Token(Token = "0x400609D")]
    [FieldOffset(Offset = "0x38")]
    private IBaseLightDrawer<TubeLight> _drawer;

    [Token(Token = "0x400609E")]
    [FieldOffset(Offset = "0x40")]
    private CommandBufferManager _bufferManager;

    [Token(Token = "0x400609F")]
    [FieldOffset(Offset = "0x48")]
    private Material _material;

    [Token(Token = "0x40060A0")]
    [FieldOffset(Offset = "0x50")]
    private int _debugCount;

    [Token(Token = "0x40060A1")]
    [FieldOffset(Offset = "0x54")]
    private int _version;

    [Token(Token = "0x40060A2")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool IsInitialized__BackingField;

    [Token(Token = "0x17001031")]
    public bool IsInitialized
    {
        [Token(Token = "0x60068F9")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060068F9 nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInitialized__BackingField;
        }
        [Token(Token = "0x60068FA")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060068FA nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInitialized__BackingField = value;
        }
    }

    [Token(Token = "0x17001032")]
    public bool EnabledInstancing
    {
        [Token(Token = "0x60068FB")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        get
        {
            // Reimplemented token=0x060068FB nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._enabledInstancing;
        }
        [Token(Token = "0x60068FC")]
        [Address(RVA = "0x2112A50", Offset = "0x2111450", VA = "0x182112A50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068FC token=0x60068FC RVA=0x2112A50"); }
    }

    [Token(Token = "0x60068FD")]
    [Address(RVA = "0x2112A60", Offset = "0x2111460", VA = "0x182112A60")]
    public void Reinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068FD token=0x60068FD RVA=0x2112A60");
    }

    [Token(Token = "0x60068FE")]
    [Address(RVA = "0x2112C20", Offset = "0x2111620", VA = "0x182112C20")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068FE token=0x60068FE RVA=0x2112C20");
    }

    [Token(Token = "0x60068FF")]
    [Address(RVA = "0x2113150", Offset = "0x2111B50", VA = "0x182113150")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068FF token=0x60068FF RVA=0x2113150");
    }

    [Token(Token = "0x6006900")]
    [Address(RVA = "0x210E0D0", Offset = "0x210CAD0", VA = "0x18210E0D0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006900 token=0x6006900 RVA=0x210E0D0");
    }

    [Token(Token = "0x6006901")]
    [Address(RVA = "0x2113270", Offset = "0x2111C70", VA = "0x182113270")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006901 token=0x6006901 RVA=0x2113270");
    }

    [Token(Token = "0x6006902")]
    [Address(RVA = "0x2113440", Offset = "0x2111E40", VA = "0x182113440")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006902 token=0x6006902 RVA=0x2113440");
    }

    [Token(Token = "0x6006903")]
    [Address(RVA = "0x21134D0", Offset = "0x2111ED0", VA = "0x1821134D0")]
    private void Render(Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006903 token=0x6006903 RVA=0x21134D0");
    }

    [Token(Token = "0x6006904")]
    [Address(RVA = "0x21139F0", Offset = "0x21123F0", VA = "0x1821139F0")]
    private void CheckSettingsAndReinitIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006904 token=0x6006904 RVA=0x21139F0");
    }

    [Token(Token = "0x6006905")]
    [Address(RVA = "0x2113BA0", Offset = "0x21125A0", VA = "0x182113BA0")]
    private static void SetCameraTag(Camera camera, CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006905 token=0x6006905 RVA=0x2113BA0");
    }

    [Token(Token = "0x6006906")]
    [Address(RVA = "0xB30100", Offset = "0xB2EB00", VA = "0x180B30100")]
    public TubeLightRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006906 token=0x6006906 RVA=0xB30100");
    }
}
