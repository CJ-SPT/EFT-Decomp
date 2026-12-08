// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using BSG.CameraEffects;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

[Token(Token = "0x2000E51")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class ThermalVision : MonoBehaviour, ITextureMaskHolder, IThermalVision
{
    [Token(Token = "0x40057DA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [FormerlySerializedAs("On")]
    private bool _on;

    [Token(Token = "0x40057DB")]
    [FieldOffset(Offset = "0x21")]
    public bool IsNoisy;

    [Token(Token = "0x40057DC")]
    [FieldOffset(Offset = "0x22")]
    public bool IsFpsStuck;

    [Token(Token = "0x40057DD")]
    [FieldOffset(Offset = "0x23")]
    public bool IsMotionBlurred;

    [Token(Token = "0x40057DE")]
    [FieldOffset(Offset = "0x24")]
    public bool IsGlitch;

    [Token(Token = "0x40057DF")]
    [FieldOffset(Offset = "0x25")]
    public bool IsPixelated;

    [Token(Token = "0x40057E0")]
    [FieldOffset(Offset = "0x28")]
    public ThermalVisionUtilities ThermalVisionUtilities;

    [Token(Token = "0x40057E1")]
    [FieldOffset(Offset = "0x30")]
    public StuckFPSUtilities StuckFpsUtilities;

    [Token(Token = "0x40057E2")]
    [FieldOffset(Offset = "0x38")]
    public MotionBlurUtilities MotionBlurUtilities;

    [Token(Token = "0x40057E3")]
    [FieldOffset(Offset = "0x40")]
    public GlitchUtilities GlitchUtilities;

    [Token(Token = "0x40057E4")]
    [FieldOffset(Offset = "0x48")]
    public PixelationUtilities PixelationUtilities;

    [Token(Token = "0x40057E5")]
    [FieldOffset(Offset = "0x50")]
    public TextureMask TextureMask;

    [Token(Token = "0x40057E6")]
    [FieldOffset(Offset = "0x58")]
    public MonoBehaviour[] SwitchComponentsOn;

    [Token(Token = "0x40057E7")]
    [FieldOffset(Offset = "0x60")]
    public MonoBehaviour[] SwitchComponentsOff;

    [Token(Token = "0x40057E8")]
    [FieldOffset(Offset = "0x68")]
    public float ChromaticAberrationThermalShift;

    [Token(Token = "0x40057E9")]
    [FieldOffset(Offset = "0x70")]
    public AnimationCurve BlackFlashGoingToOn;

    [Token(Token = "0x40057EA")]
    [FieldOffset(Offset = "0x78")]
    public AnimationCurve BlackFlashGoingToOff;

    [Token(Token = "0x40057EB")]
    [FieldOffset(Offset = "0x80")]
    public AudioClip SwitchOn;

    [Token(Token = "0x40057EC")]
    [FieldOffset(Offset = "0x88")]
    public AudioClip SwitchOff;

    [Token(Token = "0x40057ED")]
    [FieldOffset(Offset = "0x90")]
    [Header("Unsharp Mask")]
    public float UnsharpRadiusBlur;

    [Token(Token = "0x40057EE")]
    [FieldOffset(Offset = "0x94")]
    public float UnsharpBias;

    [Token(Token = "0x40057EF")]
    [FieldOffset(Offset = "0x98")]
    private StateSwitcher _switcher;

    [Token(Token = "0x40057F0")]
    [FieldOffset(Offset = "0xA0")]
    private bool? _targetState;

    [Token(Token = "0x40057F1")]
    [FieldOffset(Offset = "0xA2")]
    private bool _firstTime;

    [Token(Token = "0x40057F2")]
    [FieldOffset(Offset = "0xA8")]
    private CommandBuffer _thermalVisionCB;

    [Token(Token = "0x40057F3")]
    [FieldOffset(Offset = "0xB0")]
    private CommandBuffer _copyGBufferCB;

    [Token(Token = "0x40057F4")]
    [FieldOffset(Offset = "0xB8")]
    private Material _material;

    [Token(Token = "0x40057F5")]
    [FieldOffset(Offset = "0xC0")]
    private Camera _camera;

    [Token(Token = "0x40057F6")]
    [FieldOffset(Offset = "0xC8")]
    private StuckFPSController _stuckFpsController;

    [Token(Token = "0x40057F7")]
    [FieldOffset(Offset = "0xD0")]
    private MotionBlurController _motionBlurController;

    [Token(Token = "0x40057F8")]
    [FieldOffset(Offset = "0xD8")]
    private GlitchController _glitchController;

    [Token(Token = "0x40057F9")]
    [FieldOffset(Offset = "0xE0")]
    private PixelationController _pixelationController;

    [Token(Token = "0x40057FA")]
    [FieldOffset(Offset = "0xE8")]
    private VolumetricLightRenderer _volumetricLightRenderer;

    [Token(Token = "0x40057FB")]
    [FieldOffset(Offset = "0xF0")]
    private SSAA _ssaa;

    [Token(Token = "0x40057FC")]
    [FieldOffset(Offset = "0xF8")]
    private MBOIT_Scattering _scattering;

    [Token(Token = "0x40057FD")]
    [FieldOffset(Offset = "0x100")]
    private ChromaticAberration _chromaticAberrationToControl;

    [Token(Token = "0x40057FE")]
    [FieldOffset(Offset = "0x108")]
    private float _chromaticAberrationDefaultShift;

    [Token(Token = "0x40057FF")]
    [FieldOffset(Offset = "0x10C")]
    private float _shadowDistance;

    [Token(Token = "0x4005800")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _finalRTId;

    [Token(Token = "0x4005801")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _rampTex;

    [Token(Token = "0x4005802")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _mainTexColorCoef;

    [Token(Token = "0x4005803")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _minimumTemperatureValue;

    [Token(Token = "0x4005804")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _noise;

    [Token(Token = "0x4005805")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _noiseIntensity;

    [Token(Token = "0x4005806")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _depthFade;

    [Token(Token = "0x4005807")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _rampShift;

    [Token(Token = "0x4005808")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _thermalVisionOn;

    [Token(Token = "0x4005809")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _radiusBlur;

    [Token(Token = "0x400580A")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _bias;

    [Token(Token = "0x17000EFD")]
    public bool On
    {
        [Token(Token = "0x6006140")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        get
        {
            // Reimplemented token=0x06006140 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._on;
        }
        [Token(Token = "0x6006141")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        set
        {
            // Reimplemented token=0x06006141 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._on = value;
        }
    }

    [Token(Token = "0x17000EFE")]
    public bool Enabled
    {
        [Token(Token = "0x6006142")]
        [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006142 token=0x6006142 RVA=0x8209B0"); }
    }

    [Token(Token = "0x17000EFF")]
    public bool InProcessSwitching
    {
        [Token(Token = "0x6006143")]
        [Address(RVA = "0x202F460", Offset = "0x202DE60", VA = "0x18202F460", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006143 token=0x6006143 RVA=0x202F460"); }
    }

    [Token(Token = "0x6006144")]
    [Address(RVA = "0x202F480", Offset = "0x202DE80", VA = "0x18202F480")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006144 token=0x6006144 RVA=0x202F480");
    }

    [Token(Token = "0x6006145")]
    [Address(RVA = "0x202F490", Offset = "0x202DE90", VA = "0x18202F490")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006145 token=0x6006145 RVA=0x202F490");
    }

    [Token(Token = "0x6006146")]
    [Address(RVA = "0x20300C0", Offset = "0x202EAC0", VA = "0x1820300C0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006146 token=0x6006146 RVA=0x20300C0");
    }

    [Token(Token = "0x6006147")]
    [Address(RVA = "0x2030250", Offset = "0x202EC50", VA = "0x182030250", Slot = "8")]
    public void FastForwardSwitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006147 token=0x6006147 RVA=0x2030250");
    }

    [Token(Token = "0x6006148")]
    [Address(RVA = "0x2030400", Offset = "0x202EE00", VA = "0x182030400", Slot = "9")]
    public void ApplyTemplate(IThermalVisionComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006148 token=0x6006148 RVA=0x2030400");
    }

    [Token(Token = "0x6006149")]
    [Address(RVA = "0x2030630", Offset = "0x202F030", VA = "0x182030630")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006149 token=0x6006149 RVA=0x2030630");
    }

    [Token(Token = "0x600614A")]
    [Address(RVA = "0x2030880", Offset = "0x202F280", VA = "0x182030880")]
    private void OnPreCull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600614A token=0x600614A RVA=0x2030880");
    }

    [Token(Token = "0x600614B")]
    [Address(RVA = "0x20312C0", Offset = "0x202FCC0", VA = "0x1820312C0")]
    private void OnPostRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600614B token=0x600614B RVA=0x20312C0");
    }

    [Token(Token = "0x600614C")]
    [Address(RVA = "0x20314A0", Offset = "0x202FEA0", VA = "0x1820314A0")]
    public void SetMask(NightVisionComponent.EMask mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600614C token=0x600614C RVA=0x20314A0");
    }

    [Token(Token = "0x600614D")]
    [Address(RVA = "0x2031640", Offset = "0x2030040", VA = "0x182031640")]
    private void Switch(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600614D token=0x600614D RVA=0x2031640");
    }

    [Token(Token = "0x600614E")]
    [Address(RVA = "0x2031890", Offset = "0x2030290", VA = "0x182031890")]
    public void Toggle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600614E token=0x600614E RVA=0x2031890");
    }

    [Token(Token = "0x600614F")]
    [Address(RVA = "0x20319F0", Offset = "0x20303F0", VA = "0x1820319F0", Slot = "7")]
    public void StartSwitch(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600614F token=0x600614F RVA=0x20319F0");
    }

    [Token(Token = "0x6006150")]
    [Address(RVA = "0x2031B20", Offset = "0x2030520", VA = "0x182031B20")]
    public void SetMaterialProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006150 token=0x6006150 RVA=0x2031B20");
    }

    [Token(Token = "0x6006151")]
    [Address(RVA = "0x2032000", Offset = "0x2030A00", VA = "0x182032000")]
    private Texture GetRampTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006151 token=0x6006151 RVA=0x2032000");
    }

    [Token(Token = "0x6006152")]
    [Address(RVA = "0x20320D0", Offset = "0x2030AD0", VA = "0x1820320D0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006152 token=0x6006152 RVA=0x20320D0");
    }

    [Token(Token = "0x6006153")]
    [Address(RVA = "0x2032490", Offset = "0x2030E90", VA = "0x182032490")]
    private static float GetMaxValueTime(AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006153 token=0x6006153 RVA=0x2032490");
    }

    [Token(Token = "0x6006154")]
    [Address(RVA = "0x2032510", Offset = "0x2030F10", VA = "0x182032510")]
    public ThermalVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006154 token=0x6006154 RVA=0x2032510");
    }

    [Token(Token = "0x6006155")]
    [Address(RVA = "0x2032580", Offset = "0x2030F80", VA = "0x182032580")]
    static ThermalVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006155 token=0x6006155 RVA=0x2032580");
    }

    [Token(Token = "0x6006156")]
    [Address(RVA = "0x20327C0", Offset = "0x20311C0", VA = "0x1820327C0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__57_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006156 token=0x6006156 RVA=0x20327C0");
    }

    [Token(Token = "0x6006157")]
    [Address(RVA = "0x20327D0", Offset = "0x20311D0", VA = "0x1820327D0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__57_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006157 token=0x6006157 RVA=0x20327D0");
    }
}
