// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Weather;

[Token(Token = "0x200275B")]
[ExecuteAlways]
public class TODSkySimple : MonoBehaviourSingleton<TODSkySimple>, ITODSky
{
    [Token(Token = "0x200275C")]
    private struct SphericalHarmonicsContainer
    {
        [Token(Token = "0x400DC7E")]
        [FieldOffset(Offset = "0x0")]
        public SphericalHarmonicsL2 FullSH;

        [Token(Token = "0x400DC7F")]
        [FieldOffset(Offset = "0x6C")]
        public SphericalHarmonicsL2 SHWithoutTop;
    }

    [Token(Token = "0x400DC58")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _globalReflectionProbeId;

    [Token(Token = "0x400DC59")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _todLightDirectionId;

    [Token(Token = "0x400DC5A")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _todLightColorId;

    [Token(Token = "0x400DC5B")]
    private const float THRESHOLD = 0.1f;

    [Token(Token = "0x400DC5C")]
    private const float AMBIENT_CLOUDINESS_COLOR_RATIO = 0.333f;

    [Token(Token = "0x400DC5D")]
    private const string USE_SIMPLE_REFLECTION_PROBE = "USE_SIMPLE_REFLECTION_PROBE";

    [Token(Token = "0x400DC5E")]
    [FieldOffset(Offset = "0x20")]
    private readonly Color _environmentColor;

    [Token(Token = "0x400DC5F")]
    [FieldOffset(Offset = "0x30")]
    private readonly float[] _qualityUpdateIntervals;

    [Token(Token = "0x400DC60")]
    [FieldOffset(Offset = "0x38")]
    private Color _lightSourceColor;

    [Token(Token = "0x400DC61")]
    [FieldOffset(Offset = "0x48")]
    private TOD_Time _currentTime;

    [Token(Token = "0x400DC62")]
    [FieldOffset(Offset = "0x50")]
    [Space]
    public Cubemap AtmosphereCubemap;

    [Token(Token = "0x400DC63")]
    [FieldOffset(Offset = "0x58")]
    public Light LightSource;

    [Token(Token = "0x400DC64")]
    [FieldOffset(Offset = "0x60")]
    public AmbientLight AmbientLight;

    [Token(Token = "0x400DC65")]
    [FieldOffset(Offset = "0x68")]
    [Header("Static Scattering")]
    [SerializeField]
    private Color _sunSkyColor;

    [Token(Token = "0x400DC66")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Color _moonSkyColor;

    [Token(Token = "0x400DC67")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Color _groundColor;

    [Token(Token = "0x400DC68")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TOD_AtmosphereParameters _atmosphere;

    [Token(Token = "0x400DC69")]
    [FieldOffset(Offset = "0xA0")]
    [Space]
    public Gradient LightColorGradient;

    [Token(Token = "0x400DC6A")]
    [FieldOffset(Offset = "0xA8")]
    public Gradient AddTopAmbient;

    [Token(Token = "0x400DC6B")]
    [FieldOffset(Offset = "0xB0")]
    public Gradient AddAmbient;

    [Token(Token = "0x400DC6C")]
    [FieldOffset(Offset = "0xB8")]
    public Color CloudnessLightColor;

    [Token(Token = "0x400DC6D")]
    [FieldOffset(Offset = "0xC8")]
    public AnimationCurve BounceHarmonicIntensity;

    [Token(Token = "0x400DC6E")]
    [FieldOffset(Offset = "0xD0")]
    public AnimationCurve AmbientBrightness;

    [Token(Token = "0x400DC6F")]
    [FieldOffset(Offset = "0xD8")]
    public AnimationCurve AmbientSaturation;

    [Token(Token = "0x400DC70")]
    [FieldOffset(Offset = "0xE0")]
    public AnimationCurve AmbientContrast;

    [Token(Token = "0x400DC71")]
    [FieldOffset(Offset = "0xE8")]
    public float HarmonicsDaylight;

    [Token(Token = "0x400DC72")]
    [FieldOffset(Offset = "0xEC")]
    [Space]
    [Range(-90f, 90f)]
    public float Latitude;

    [Token(Token = "0x400DC73")]
    [FieldOffset(Offset = "0xF0")]
    [Range(-180f, 180f)]
    public float Longitude;

    [Token(Token = "0x400DC74")]
    [FieldOffset(Offset = "0xF4")]
    [Range(-14f, 14f)]
    public float UTC;

    [Token(Token = "0x400DC75")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private float UpdateInterval__BackingField;

    [Token(Token = "0x400DC76")]
    [FieldOffset(Offset = "0xFC")]
    [CompilerGenerated]
    private float ClearSky__BackingField;

    [Token(Token = "0x400DC77")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private readonly float ForceIndoor__BackingField;

    [Token(Token = "0x400DC78")]
    [FieldOffset(Offset = "0x104")]
    [CompilerGenerated]
    private float SunVisibility__BackingField;

    [Token(Token = "0x400DC79")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private bool IsDay__BackingField;

    [Token(Token = "0x400DC7A")]
    [FieldOffset(Offset = "0x109")]
    [CompilerGenerated]
    private bool IsNight__BackingField;

    [Token(Token = "0x400DC7B")]
    [FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    [SerializeField]
    private TOD_CycleParameters Cycle__BackingField;

    [Token(Token = "0x400DC7C")]
    [FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private SphericalHarmonicsL2 SH__BackingField;

    [Token(Token = "0x400DC7D")]
    [FieldOffset(Offset = "0x184")]
    [CompilerGenerated]
    private Vector3 SunDirection__BackingField;

    [Token(Token = "0x1700239B")]
    public float UpdateInterval
    {
        [Token(Token = "0x600F5C8")]
        [Address(RVA = "0xE20260", Offset = "0xE1EC60", VA = "0x180E20260", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F5C8 nativeRVA=0xE20260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UpdateInterval__BackingField;
        }
        [Token(Token = "0x600F5C9")]
        [Address(RVA = "0xE20270", Offset = "0xE1EC70", VA = "0x180E20270", Slot = "12")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F5C9 nativeRVA=0xE20270.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UpdateInterval__BackingField = value;
        }
    }

    [Token(Token = "0x1700239C")]
    public float ClearSky
    {
        [Token(Token = "0x600F5CA")]
        [Address(RVA = "0x776870", Offset = "0x775270", VA = "0x180776870", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F5CA nativeRVA=0x776870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClearSky__BackingField;
        }
        [Token(Token = "0x600F5CB")]
        [Address(RVA = "0x77E260", Offset = "0x77CC60", VA = "0x18077E260")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F5CB nativeRVA=0x77E260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ClearSky__BackingField = value;
        }
    }

    [Token(Token = "0x1700239D")]
    public float ForceIndoor
    {
        [Token(Token = "0x600F5CC")]
        [Address(RVA = "0xBE6B40", Offset = "0xBE5540", VA = "0x180BE6B40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F5CC nativeRVA=0xBE6B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ForceIndoor__BackingField;
        }
    }

    [Token(Token = "0x1700239E")]
    public float SunVisibility
    {
        [Token(Token = "0x600F5CD")]
        [Address(RVA = "0x702D80", Offset = "0x701780", VA = "0x180702D80", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F5CD nativeRVA=0x702D80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SunVisibility__BackingField;
        }
        [Token(Token = "0x600F5CE")]
        [Address(RVA = "0xE20280", Offset = "0xE1EC80", VA = "0x180E20280")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F5CE nativeRVA=0xE20280.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SunVisibility__BackingField = value;
        }
    }

    [Token(Token = "0x1700239F")]
    public bool IsDay
    {
        [Token(Token = "0x600F5CF")]
        [Address(RVA = "0x8D8CE0", Offset = "0x8D76E0", VA = "0x1808D8CE0", Slot = "15")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F5CF nativeRVA=0x8D8CE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsDay__BackingField;
        }
        [Token(Token = "0x600F5D0")]
        [Address(RVA = "0xD07BD0", Offset = "0xD065D0", VA = "0x180D07BD0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F5D0 nativeRVA=0xD07BD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsDay__BackingField = value;
        }
    }

    [Token(Token = "0x170023A0")]
    public bool IsNight
    {
        [Token(Token = "0x600F5D1")]
        [Address(RVA = "0xE20290", Offset = "0xE1EC90", VA = "0x180E20290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F5D1 nativeRVA=0xE20290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsNight__BackingField;
        }
        [Token(Token = "0x600F5D2")]
        [Address(RVA = "0xE202A0", Offset = "0xE1ECA0", VA = "0x180E202A0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F5D2 nativeRVA=0xE202A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsNight__BackingField = value;
        }
    }

    [Token(Token = "0x170023A1")]
    public TOD_CycleParameters Cycle
    {
        [Token(Token = "0x600F5D3")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F5D3 nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Cycle__BackingField;
        }
        [Token(Token = "0x600F5D4")]
        [Address(RVA = "0x7230F0", Offset = "0x721AF0", VA = "0x1807230F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5D4 token=0x600F5D4 RVA=0x7230F0"); }
    }

    [Token(Token = "0x170023A2")]
    public ITOD_Time CurrentTime
    {
        [Token(Token = "0x600F5D5")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5D5 token=0x600F5D5 RVA=0x718780"); }
    }

    [Token(Token = "0x170023A3")]
    public TOD_AtmosphereParameters Atmosphere
    {
        [Token(Token = "0x600F5D6")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40", Slot = "9")]
        get
        {
            // Reimplemented token=0x0600F5D6 nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._atmosphere;
        }
        [Token(Token = "0x600F5D7")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5D7 token=0x600F5D7 RVA=0x722AA0"); }
    }

    [Token(Token = "0x170023A4")]
    public SphericalHarmonicsL2 SH
    {
        [Token(Token = "0x600F5D8")]
        [Address(RVA = "0xE202B0", Offset = "0xE1ECB0", VA = "0x180E202B0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5D8 token=0x600F5D8 RVA=0xE202B0"); }
        [Token(Token = "0x600F5D9")]
        [Address(RVA = "0xE20310", Offset = "0xE1ED10", VA = "0x180E20310")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5D9 token=0x600F5D9 RVA=0xE20310"); }
    }

    [Token(Token = "0x170023A5")]
    public Transform LightTransform
    {
        [Token(Token = "0x600F5DA")]
        [Address(RVA = "0xE20370", Offset = "0xE1ED70", VA = "0x180E20370")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5DA token=0x600F5DA RVA=0xE20370"); }
    }

    [Token(Token = "0x170023A6")]
    public VolumetricLight VolumetricLight
    {
        [Token(Token = "0x600F5DB")]
        [Address(RVA = "0xE20390", Offset = "0xE1ED90", VA = "0x180E20390")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5DB token=0x600F5DB RVA=0xE20390"); }
    }

    [Token(Token = "0x170023A7")]
    public Light LightObject
    {
        [Token(Token = "0x600F5DC")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600F5DC nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LightSource;
        }
    }

    [Token(Token = "0x170023A8")]
    public Vector3 SunDirection
    {
        [Token(Token = "0x600F5DD")]
        [Address(RVA = "0xE203E0", Offset = "0xE1EDE0", VA = "0x180E203E0", Slot = "10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5DD token=0x600F5DD RVA=0xE203E0"); }
        [Token(Token = "0x600F5DE")]
        [Address(RVA = "0xE20400", Offset = "0xE1EE00", VA = "0x180E20400")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5DE token=0x600F5DE RVA=0xE20400"); }
    }

    [Token(Token = "0x600F5DF")]
    [Address(RVA = "0x6E30E0", Offset = "0x6E1AE0", VA = "0x1806E30E0", Slot = "16")]
    public Vector3 LightDirectionExtrapolated(float addTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5DF token=0x600F5DF RVA=0x6E30E0");
    }

    [Token(Token = "0x600F5E0")]
    [Address(RVA = "0xE20420", Offset = "0xE1EE20", VA = "0x180E20420", Slot = "4")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5E0 token=0x600F5E0 RVA=0xE20420");
    }

    [Token(Token = "0x600F5E1")]
    [Address(RVA = "0xE204D0", Offset = "0xE1EED0", VA = "0x180E204D0")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5E1 token=0x600F5E1 RVA=0xE204D0");
    }

    [Token(Token = "0x600F5E2")]
    [Address(RVA = "0xE20940", Offset = "0xE1F340", VA = "0x180E20940")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5E2 token=0x600F5E2 RVA=0xE20940");
    }

    [Token(Token = "0x600F5E3")]
    [Address(RVA = "0xE21560", Offset = "0xE1FF60", VA = "0x180E21560")]
    private void OnGameTimeUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5E3 token=0x600F5E3 RVA=0xE21560");
    }

    [Token(Token = "0x600F5E4")]
    [Address(RVA = "0xE215C0", Offset = "0xE1FFC0", VA = "0x180E215C0", Slot = "5")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5E4 token=0x600F5E4 RVA=0xE215C0");
    }

    [Token(Token = "0x600F5E5")]
    [Address(RVA = "0xE21670", Offset = "0xE20070", VA = "0x180E21670")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5E5 token=0x600F5E5 RVA=0xE21670");
    }

    [Token(Token = "0x600F5E6")]
    [Address(RVA = "0xE21880", Offset = "0xE20280", VA = "0x180E21880")]
    public void SetDebugCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5E6 token=0x600F5E6 RVA=0xE21880");
    }

    [Token(Token = "0x600F5E7")]
    [Address(RVA = "0xE21B70", Offset = "0xE20570", VA = "0x180E21B70")]
    private void OnCameraCreated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5E7 token=0x600F5E7 RVA=0xE21B70");
    }

    [Token(Token = "0x600F5E8")]
    [Address(RVA = "0xE21CF0", Offset = "0xE206F0", VA = "0x180E21CF0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5E8 token=0x600F5E8 RVA=0xE21CF0");
    }

    [Token(Token = "0x600F5E9")]
    [Address(RVA = "0xE22330", Offset = "0xE20D30", VA = "0x180E22330")]
    private void ApplyGlobalReflectionProbe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5E9 token=0x600F5E9 RVA=0xE22330");
    }

    [Token(Token = "0x600F5EA")]
    [Address(RVA = "0xE224F0", Offset = "0xE20EF0", VA = "0x180E224F0")]
    private SphericalHarmonicsContainer CalculateSphericalHarmonics(float t, float t01)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5EA token=0x600F5EA RVA=0xE224F0");
    }

    [Token(Token = "0x600F5EB")]
    [Address(RVA = "0xE23640", Offset = "0xE22040", VA = "0x180E23640")]
    private Color LimitColor(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5EB token=0x600F5EB RVA=0xE23640");
    }

    [Token(Token = "0x600F5EC")]
    [Address(RVA = "0xE23680", Offset = "0xE22080", VA = "0x180E23680")]
    private Color SaturateColor(Color color, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5EC token=0x600F5EC RVA=0xE23680");
    }

    [Token(Token = "0x600F5ED")]
    [Address(RVA = "0xE236F0", Offset = "0xE220F0", VA = "0x180E236F0")]
    private Color ContrastColor(Color color, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5ED token=0x600F5ED RVA=0xE236F0");
    }

    [Token(Token = "0x600F5EE")]
    [Address(RVA = "0xE23750", Offset = "0xE22150", VA = "0x180E23750")]
    private Color ContrastColor(float light, Color color, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5EE token=0x600F5EE RVA=0xE23750");
    }

    [Token(Token = "0x600F5EF")]
    [Address(RVA = "0xE237B0", Offset = "0xE221B0", VA = "0x180E237B0")]
    private void UpdateSunVisibility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5EF token=0x600F5EF RVA=0xE237B0");
    }

    [Token(Token = "0x600F5F0")]
    [Address(RVA = "0xE23C30", Offset = "0xE22630", VA = "0x180E23C30")]
    public TODSkySimple()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5F0 token=0x600F5F0 RVA=0xE23C30");
    }

    [Token(Token = "0x600F5F1")]
    [Address(RVA = "0xE23E20", Offset = "0xE22820", VA = "0x180E23E20")]
    static TODSkySimple()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5F1 token=0x600F5F1 RVA=0xE23E20");
    }
}
