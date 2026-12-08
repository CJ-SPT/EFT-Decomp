// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;

namespace BSG.CameraEffects;

[Token(Token = "0x20012F4")]
[RequireComponent(typeof(Camera))]
public class NightVision : MonoBehaviour, ITextureMaskHolder, INightVision
{
    [Token(Token = "0x20012F5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass70_0
    {
        [Token(Token = "0x400730D")]
        [FieldOffset(Offset = "0x10")]
        public float v;

        [Token(Token = "0x400730E")]
        [FieldOffset(Offset = "0x18")]
        public Func<Keyframe, bool> _003C_003E9__0;

        [Token(Token = "0x6007B13")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass70_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B13 token=0x6007B13 RVA=0x6C2000");
        }

        [Token(Token = "0x6007B14")]
        [Address(RVA = "0x1DD9BC0", Offset = "0x1DD85C0", VA = "0x181DD9BC0")]
        internal bool _003CGetMaxValueTime_003Eb__0(Keyframe key)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B14 token=0x6007B14 RVA=0x1DD9BC0");
        }
    }

    [Token(Token = "0x40072E0")]
    [FieldOffset(Offset = "0x20")]
    public Shader Shader;

    [Token(Token = "0x40072E1")]
    [FieldOffset(Offset = "0x28")]
    public float Intensity;

    [Token(Token = "0x40072E2")]
    [FieldOffset(Offset = "0x30")]
    public Texture Noise;

    [Token(Token = "0x40072E3")]
    [FieldOffset(Offset = "0x38")]
    public Texture Mask;

    [Token(Token = "0x40072E4")]
    [FieldOffset(Offset = "0x40")]
    public float MaskSize;

    [Token(Token = "0x40072E5")]
    [FieldOffset(Offset = "0x44")]
    public float NoiseIntensity;

    [Token(Token = "0x40072E6")]
    [FieldOffset(Offset = "0x48")]
    public float NoiseScale;

    [Token(Token = "0x40072E7")]
    [FieldOffset(Offset = "0x4C")]
    [ColorUsage(false)]
    public Color Color;

    [Token(Token = "0x40072E8")]
    [FieldOffset(Offset = "0x60")]
    public TextureMask TextureMask;

    [Token(Token = "0x40072E9")]
    [FieldOffset(Offset = "0x68")]
    public MonoBehaviour[] SwitchComponentsOn;

    [Token(Token = "0x40072EA")]
    [FieldOffset(Offset = "0x70")]
    public MonoBehaviour[] SwitchComponentsOff;

    [Token(Token = "0x40072EB")]
    [FieldOffset(Offset = "0x78")]
    public AnimationCurve BlackFlashGoingToOn;

    [Token(Token = "0x40072EC")]
    [FieldOffset(Offset = "0x80")]
    public AnimationCurve BlackFlashGoingToOff;

    [Token(Token = "0x40072ED")]
    [FieldOffset(Offset = "0x88")]
    public AudioClip SwitchOn;

    [Token(Token = "0x40072EE")]
    [FieldOffset(Offset = "0x90")]
    public AudioClip SwitchOff;

    [Token(Token = "0x40072EF")]
    [FieldOffset(Offset = "0x98")]
    public Texture ThermalMaskTexture;

    [Token(Token = "0x40072F0")]
    [FieldOffset(Offset = "0xA0")]
    public Texture AnvisMaskTexture;

    [Token(Token = "0x40072F1")]
    [FieldOffset(Offset = "0xA8")]
    public Texture BinocularMaskTexture;

    [Token(Token = "0x40072F2")]
    [FieldOffset(Offset = "0xB0")]
    public Texture GasMaskTexture;

    [Token(Token = "0x40072F3")]
    [FieldOffset(Offset = "0xB8")]
    public Texture OldMonocularMaskTexture;

    [Token(Token = "0x40072F4")]
    [FieldOffset(Offset = "0xC0")]
    public float ambientFactor;

    [Token(Token = "0x40072F5")]
    [FieldOffset(Offset = "0xC4")]
    [SerializeField]
    private bool _on;

    [Token(Token = "0x40072F6")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _color;

    [Token(Token = "0x40072F7")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _intensity;

    [Token(Token = "0x40072F8")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _noise;

    [Token(Token = "0x40072F9")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _noiseScale;

    [Token(Token = "0x40072FA")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _noiseIntensity;

    [Token(Token = "0x40072FB")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _nightVisionOn;

    [Token(Token = "0x40072FC")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _finalRTId;

    [Token(Token = "0x40072FD")]
    [FieldOffset(Offset = "0x20")]
    private static readonly string _nightVisionNoiseKwrd;

    [Token(Token = "0x40072FE")]
    [FieldOffset(Offset = "0xC8")]
    private Material _material;

    [Token(Token = "0x40072FF")]
    [FieldOffset(Offset = "0xD0")]
    private Material _materialUnlit;

    [Token(Token = "0x4007300")]
    [FieldOffset(Offset = "0xD8")]
    private int _lastScreenWidth;

    [Token(Token = "0x4007301")]
    [FieldOffset(Offset = "0xDC")]
    private int _lastScreenHeight;

    [Token(Token = "0x4007302")]
    [FieldOffset(Offset = "0xE0")]
    private StateSwitcher _switcher;

    [Token(Token = "0x4007303")]
    [FieldOffset(Offset = "0xE8")]
    [CanBeNull]
    private SSAA _ssaa;

    [Token(Token = "0x4007304")]
    [FieldOffset(Offset = "0xF0")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x4007305")]
    [FieldOffset(Offset = "0xF8")]
    private NightVisionZBlur _nightVisionZBlur;

    [Token(Token = "0x4007306")]
    [FieldOffset(Offset = "0x100")]
    private bool? _targetState;

    [Token(Token = "0x4007307")]
    [FieldOffset(Offset = "0x102")]
    private bool _firstTime;

    [Token(Token = "0x4007308")]
    [FieldOffset(Offset = "0x108")]
    private CommandBuffer _nightVisionCB;

    [Token(Token = "0x4007309")]
    [FieldOffset(Offset = "0x110")]
    private Camera _camera;

    [Token(Token = "0x400730A")]
    [FieldOffset(Offset = "0x118")]
    private bool _isFpsCamera;

    [Token(Token = "0x400730B")]
    [FieldOffset(Offset = "0x11C")]
    private Vector4 _scaleVector;

    [Token(Token = "0x400730C")]
    [FieldOffset(Offset = "0x12C")]
    private Color _ambient;

    [Token(Token = "0x17001282")]
    private Material Material
    {
        [Token(Token = "0x6007AF9")]
        [Address(RVA = "0x226F110", Offset = "0x226DB10", VA = "0x18226F110")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AF9 token=0x6007AF9 RVA=0x226F110"); }
    }

    [Token(Token = "0x17001283")]
    public bool On
    {
        [Token(Token = "0x6007AFA")]
        [Address(RVA = "0x2083AE0", Offset = "0x20824E0", VA = "0x182083AE0", Slot = "5")]
        get
        {
            // Reimplemented token=0x06007AFA nativeRVA=0x2083AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._on;
        }
        [Token(Token = "0x6007AFB")]
        [Address(RVA = "0x2084810", Offset = "0x2083210", VA = "0x182084810")]
        set
        {
            // Reimplemented token=0x06007AFB nativeRVA=0x2084810.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._on = value;
        }
    }

    [Token(Token = "0x17001284")]
    public bool Enabled
    {
        [Token(Token = "0x6007AFC")]
        [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AFC token=0x6007AFC RVA=0x8209B0"); }
    }

    [Token(Token = "0x17001285")]
    public bool InProcessSwitching
    {
        [Token(Token = "0x6007AFD")]
        [Address(RVA = "0x226F290", Offset = "0x226DC90", VA = "0x18226F290", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AFD token=0x6007AFD RVA=0x226F290"); }
    }

    [Token(Token = "0x17001286")]
    private Color CurrentColor
    {
        [Token(Token = "0x6007AFE")]
        [Address(RVA = "0x226F2B0", Offset = "0x226DCB0", VA = "0x18226F2B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AFE token=0x6007AFE RVA=0x226F2B0"); }
    }

    [Token(Token = "0x6007AFF")]
    [Address(RVA = "0x226F340", Offset = "0x226DD40", VA = "0x18226F340")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AFF token=0x6007AFF RVA=0x226F340");
    }

    [Token(Token = "0x6007B00")]
    [Address(RVA = "0x226F350", Offset = "0x226DD50", VA = "0x18226F350")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B00 token=0x6007B00 RVA=0x226F350");
    }

    [Token(Token = "0x6007B01")]
    [Address(RVA = "0x226FBA0", Offset = "0x226E5A0", VA = "0x18226FBA0")]
    public void SetMask(NightVisionComponent.EMask mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B01 token=0x6007B01 RVA=0x226FBA0");
    }

    [Token(Token = "0x6007B02")]
    [Address(RVA = "0x226FCD0", Offset = "0x226E6D0", VA = "0x18226FCD0")]
    public void ApplySettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B02 token=0x6007B02 RVA=0x226FCD0");
    }

    [Token(Token = "0x6007B03")]
    [Address(RVA = "0x2270250", Offset = "0x226EC50", VA = "0x182270250", Slot = "8")]
    public void StartSwitch(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B03 token=0x6007B03 RVA=0x2270250");
    }

    [Token(Token = "0x6007B04")]
    [Address(RVA = "0x22703C0", Offset = "0x226EDC0", VA = "0x1822703C0", Slot = "9")]
    public void ApplyTemplate(INightVisionComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B04 token=0x6007B04 RVA=0x22703C0");
    }

    [Token(Token = "0x6007B05")]
    [Address(RVA = "0x22705D0", Offset = "0x226EFD0", VA = "0x1822705D0", Slot = "7")]
    public void FastForwardSwitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B05 token=0x6007B05 RVA=0x22705D0");
    }

    [Token(Token = "0x6007B06")]
    [Address(RVA = "0x722FB0", Offset = "0x7219B0", VA = "0x180722FB0")]
    public void Construct(NightVisionZBlur nightVisionZBlur)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B06 token=0x6007B06 RVA=0x722FB0");
    }

    [Token(Token = "0x6007B07")]
    [Address(RVA = "0x2270620", Offset = "0x226F020", VA = "0x182270620")]
    private void OnSwitchComplete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B07 token=0x6007B07 RVA=0x2270620");
    }

    [Token(Token = "0x6007B08")]
    [Address(RVA = "0x2270680", Offset = "0x226F080", VA = "0x182270680")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B08 token=0x6007B08 RVA=0x2270680");
    }

    [Token(Token = "0x6007B09")]
    [Address(RVA = "0x22708A0", Offset = "0x226F2A0", VA = "0x1822708A0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B09 token=0x6007B09 RVA=0x22708A0");
    }

    [Token(Token = "0x6007B0A")]
    [Address(RVA = "0x2270B60", Offset = "0x226F560", VA = "0x182270B60")]
    private void OnPreCull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B0A token=0x6007B0A RVA=0x2270B60");
    }

    [Token(Token = "0x6007B0B")]
    [Address(RVA = "0x2271160", Offset = "0x226FB60", VA = "0x182271160")]
    private void OnPostRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B0B token=0x6007B0B RVA=0x2271160");
    }

    [Token(Token = "0x6007B0C")]
    [Address(RVA = "0x22712B0", Offset = "0x226FCB0", VA = "0x1822712B0")]
    private void Switch(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B0C token=0x6007B0C RVA=0x22712B0");
    }

    [Token(Token = "0x6007B0D")]
    [Address(RVA = "0x22714B0", Offset = "0x226FEB0", VA = "0x1822714B0")]
    private static float GetMaxValueTime(AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B0D token=0x6007B0D RVA=0x22714B0");
    }

    [Token(Token = "0x6007B0E")]
    [Address(RVA = "0x22717D0", Offset = "0x22701D0", VA = "0x1822717D0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B0E token=0x6007B0E RVA=0x22717D0");
    }

    [Token(Token = "0x6007B0F")]
    [Address(RVA = "0x2271990", Offset = "0x2270390", VA = "0x182271990")]
    public NightVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B0F token=0x6007B0F RVA=0x2271990");
    }

    [Token(Token = "0x6007B10")]
    [Address(RVA = "0x22719F0", Offset = "0x22703F0", VA = "0x1822719F0")]
    static NightVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B10 token=0x6007B10 RVA=0x22719F0");
    }

    [Token(Token = "0x6007B11")]
    [Address(RVA = "0x2271BF0", Offset = "0x22705F0", VA = "0x182271BF0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__57_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B11 token=0x6007B11 RVA=0x2271BF0");
    }

    [Token(Token = "0x6007B12")]
    [Address(RVA = "0x2271C00", Offset = "0x2270600", VA = "0x182271C00")]
    [CompilerGenerated]
    private void _003CInit_003Eb__57_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B12 token=0x6007B12 RVA=0x2271C00");
    }
}
