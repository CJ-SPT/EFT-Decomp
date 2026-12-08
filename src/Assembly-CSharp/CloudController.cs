// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Rendering.Clouds;
using Il2CppDummyDll;
using RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000D85")]
public class CloudController : MonoBehaviour, ICloudController
{
    [Token(Token = "0x40051F8")]
    [FieldOffset(Offset = "0x20")]
    private BuiltinSkyParameters _parameters;

    [Token(Token = "0x40051F9")]
    [FieldOffset(Offset = "0x28")]
    private CloudLayerRenderer _renderer;

    [Token(Token = "0x40051FA")]
    [FieldOffset(Offset = "0x30")]
    private CommandBufferManager _shadowBuffer;

    [Token(Token = "0x40051FB")]
    [FieldOffset(Offset = "0x38")]
    private CommandBufferManager _cloudBuffer;

    [Token(Token = "0x40051FC")]
    [FieldOffset(Offset = "0x40")]
    private AmbientBuffer _ambientBuffer;

    [Token(Token = "0x40051FD")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Gradient _ambientColor;

    [Token(Token = "0x40051FE")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Light _sun;

    [Token(Token = "0x40051FF")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer.CloudLayer _settings;

    [Token(Token = "0x4005200")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private bool IsInitialized__BackingField;

    [Token(Token = "0x17000DFB")]
    public RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer.CloudLayer Settings
    {
        [Token(Token = "0x6005CE0")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "7")]
        get
        {
            // Reimplemented token=0x06005CE0 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._settings;
        }
        [Token(Token = "0x6005CE1")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760", Slot = "8")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CE1 token=0x6005CE1 RVA=0x722760"); }
    }

    [Token(Token = "0x17000DFC")]
    public bool IsInitialized
    {
        [Token(Token = "0x6005CE2")]
        [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005CE2 nativeRVA=0x8C8230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInitialized__BackingField;
        }
        [Token(Token = "0x6005CE3")]
        [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06005CE3 nativeRVA=0x7A4C60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInitialized__BackingField = value;
        }
    }

    [Token(Token = "0x6005CDF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void Apply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CDF token=0x6005CDF RVA=0x6C2000");
    }

    [Token(Token = "0x6005CE4")]
    [Address(RVA = "0x1FA2AF0", Offset = "0x1FA14F0", VA = "0x181FA2AF0", Slot = "5")]
    public void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CE4 token=0x6005CE4 RVA=0x1FA2AF0");
    }

    [Token(Token = "0x6005CE5")]
    [Address(RVA = "0x1FA3180", Offset = "0x1FA1B80", VA = "0x181FA3180", Slot = "4")]
    public void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CE5 token=0x6005CE5 RVA=0x1FA3180");
    }

    [Token(Token = "0x6005CE6")]
    [Address(RVA = "0x1FA34B0", Offset = "0x1FA1EB0", VA = "0x181FA34B0")]
    public void OnPreRenderCamera(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CE6 token=0x6005CE6 RVA=0x1FA34B0");
    }

    [Token(Token = "0x6005CE7")]
    [Address(RVA = "0x1FA3A30", Offset = "0x1FA2430", VA = "0x181FA3A30")]
    public void UpdateAmbient(SphericalHarmonicsL2 sh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CE7 token=0x6005CE7 RVA=0x1FA3A30");
    }

    [Token(Token = "0x6005CE8")]
    [Address(RVA = "0x1FA3C20", Offset = "0x1FA2620", VA = "0x181FA3C20")]
    private void TryRenderShadows(CommandBuffer shadowBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CE8 token=0x6005CE8 RVA=0x1FA3C20");
    }

    [Token(Token = "0x6005CE9")]
    [Address(RVA = "0x1FA3D00", Offset = "0x1FA2700", VA = "0x181FA3D00")]
    private void UpdateParameters(BuiltinSkyParameters parameters, Camera cam, CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CE9 token=0x6005CE9 RVA=0x1FA3D00");
    }

    [Token(Token = "0x6005CEA")]
    [Address(RVA = "0x1FA44D0", Offset = "0x1FA2ED0", VA = "0x181FA44D0")]
    public CloudController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CEA token=0x6005CEA RVA=0x1FA44D0");
    }
}
