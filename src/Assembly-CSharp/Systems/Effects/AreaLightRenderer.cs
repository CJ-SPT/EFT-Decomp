// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace Systems.Effects;

[Token(Token = "0x2000F79")]
[ExecuteInEditMode]
public class AreaLightRenderer : MonoBehaviour
{
    [Token(Token = "0x400606F")]
    [MetadataOffset(Offset = "0x106931")]
    private const CameraEvent K_CAMERA_EVENT = default(CameraEvent);

    [Token(Token = "0x4006070")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _transformInvDiffuseId;

    [Token(Token = "0x4006071")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _transformInvSpecularId;

    [Token(Token = "0x4006072")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _ampDiffAmpSpecFresnelId;

    [Token(Token = "0x4006073")]
    [FieldOffset(Offset = "0x10")]
    private static Texture2D _transformInvTextureSpecular;

    [Token(Token = "0x4006074")]
    [FieldOffset(Offset = "0x18")]
    private static Texture2D _transformInvTextureDiffuse;

    [Token(Token = "0x4006075")]
    [FieldOffset(Offset = "0x20")]
    private static Texture2D _ampDiffAmpSpecFresnel;

    [Token(Token = "0x4006076")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [HideInInspector]
    private Mesh _mesh;

    [Token(Token = "0x4006077")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [HideInInspector]
    private Shader _shader;

    [Token(Token = "0x4006078")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _enabledInstancing;

    [Token(Token = "0x4006079")]
    [FieldOffset(Offset = "0x38")]
    private IBaseLightDrawer<AreaLight> _drawer;

    [Token(Token = "0x400607A")]
    [FieldOffset(Offset = "0x40")]
    private CommandBufferManager _bufferManager;

    [Token(Token = "0x400607B")]
    [FieldOffset(Offset = "0x48")]
    private Material _material;

    [Token(Token = "0x400607C")]
    [FieldOffset(Offset = "0x50")]
    private int _debugCount;

    [Token(Token = "0x400607D")]
    [FieldOffset(Offset = "0x54")]
    private int _version;

    [Token(Token = "0x400607E")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool IsInitialized__BackingField;

    [Token(Token = "0x1700102B")]
    public bool IsInitialized
    {
        [Token(Token = "0x60068C1")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060068C1 nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInitialized__BackingField;
        }
        [Token(Token = "0x60068C2")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060068C2 nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInitialized__BackingField = value;
        }
    }

    [Token(Token = "0x1700102C")]
    public bool EnabledInstancing
    {
        [Token(Token = "0x60068C3")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        get
        {
            // Reimplemented token=0x060068C3 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._enabledInstancing;
        }
        [Token(Token = "0x60068C4")]
        [Address(RVA = "0x210D360", Offset = "0x210BD60", VA = "0x18210D360")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068C4 token=0x60068C4 RVA=0x210D360"); }
    }

    [Token(Token = "0x60068C5")]
    [Address(RVA = "0x210D370", Offset = "0x210BD70", VA = "0x18210D370")]
    public void Reinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068C5 token=0x60068C5 RVA=0x210D370");
    }

    [Token(Token = "0x60068C6")]
    [Address(RVA = "0x210D530", Offset = "0x210BF30", VA = "0x18210D530")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068C6 token=0x60068C6 RVA=0x210D530");
    }

    [Token(Token = "0x60068C7")]
    [Address(RVA = "0x210DFB0", Offset = "0x210C9B0", VA = "0x18210DFB0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068C7 token=0x60068C7 RVA=0x210DFB0");
    }

    [Token(Token = "0x60068C8")]
    [Address(RVA = "0x210E0D0", Offset = "0x210CAD0", VA = "0x18210E0D0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068C8 token=0x60068C8 RVA=0x210E0D0");
    }

    [Token(Token = "0x60068C9")]
    [Address(RVA = "0x210E0F0", Offset = "0x210CAF0", VA = "0x18210E0F0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068C9 token=0x60068C9 RVA=0x210E0F0");
    }

    [Token(Token = "0x60068CA")]
    [Address(RVA = "0x210E2C0", Offset = "0x210CCC0", VA = "0x18210E2C0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068CA token=0x60068CA RVA=0x210E2C0");
    }

    [Token(Token = "0x60068CB")]
    [Address(RVA = "0x210E350", Offset = "0x210CD50", VA = "0x18210E350")]
    private void Render(Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068CB token=0x60068CB RVA=0x210E350");
    }

    [Token(Token = "0x60068CC")]
    [Address(RVA = "0x210E890", Offset = "0x210D290", VA = "0x18210E890")]
    private void CheckSettingsAndReinitIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068CC token=0x60068CC RVA=0x210E890");
    }

    [Token(Token = "0x60068CD")]
    [Address(RVA = "0x210EA40", Offset = "0x210D440", VA = "0x18210EA40")]
    private static void SetCameraTag(Camera camera, CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068CD token=0x60068CD RVA=0x210EA40");
    }

    [Token(Token = "0x60068CE")]
    [Address(RVA = "0x210EB20", Offset = "0x210D520", VA = "0x18210EB20")]
    public AreaLightRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068CE token=0x60068CE RVA=0x210EB20");
    }

    [Token(Token = "0x60068CF")]
    [Address(RVA = "0x210EB70", Offset = "0x210D570", VA = "0x18210EB70")]
    static AreaLightRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068CF token=0x60068CF RVA=0x210EB70");
    }
}
