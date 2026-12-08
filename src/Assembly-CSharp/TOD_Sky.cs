// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x20000C7")]
[ExecuteInEditMode]
[RequireComponent(typeof(TOD_Resources))]
[RequireComponent(typeof(TOD_Components))]
public class TOD_Sky : MonoBehaviourSingleton<TOD_Sky>, ITODSky
{
    [Token(Token = "0x400044C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private int probeRenderID;

    [Token(Token = "0x400044D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    public TOD_ColorSpaceType ColorSpace;

    [Token(Token = "0x400044E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public TOD_ColorRangeType ColorRange;

    [Token(Token = "0x400044F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    public TOD_SkyQualityType SkyQuality;

    [Token(Token = "0x4000450")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public TOD_CloudQualityType CloudQuality;

    [Token(Token = "0x4000451")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    public TOD_MeshQualityType MeshQuality;

    [Token(Token = "0x4000452")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    [SerializeField]
    private TOD_CycleParameters Cycle__BackingField;

    [Token(Token = "0x4000453")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public TOD_WorldParameters World;

    [Token(Token = "0x4000454")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    [SerializeField]
    private TOD_AtmosphereParameters Atmosphere__BackingField;

    [Token(Token = "0x4000455")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public TOD_DayParameters Day;

    [Token(Token = "0x4000456")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public TOD_NightParameters Night;

    [Token(Token = "0x4000457")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public TOD_SunParameters Sun;

    [Token(Token = "0x4000458")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public TOD_MoonParameters Moon;

    [Token(Token = "0x4000459")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public TOD_StarParameters Stars;

    [Token(Token = "0x400045A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public TOD_LightParameters Light;

    [Token(Token = "0x400045B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public TOD_FogParameters Fog;

    [Token(Token = "0x400045C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public TOD_AmbientParameters Ambient;

    [Token(Token = "0x400045D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public TOD_ReflectionParameters Reflection;

    [Token(Token = "0x400045E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private bool Initialized__BackingField;

    [Token(Token = "0x400045F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private TOD_Components Components__BackingField;

    [Token(Token = "0x4000460")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private float SunVisibility__BackingField;

    [Token(Token = "0x4000461")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    [CompilerGenerated]
    private float ClearSky__BackingField;

    [Token(Token = "0x4000462")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private TOD_Resources Resources__BackingField;

    [Token(Token = "0x4000463")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private bool IsDay__BackingField;

    [Token(Token = "0x4000464")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB9")]
    [CompilerGenerated]
    private bool IsNight__BackingField;

    [Token(Token = "0x4000465")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
    [CompilerGenerated]
    private float LerpValue__BackingField;

    [Token(Token = "0x4000466")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private float SunZenith__BackingField;

    [Token(Token = "0x4000467")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    [CompilerGenerated]
    private float MoonZenith__BackingField;

    [Token(Token = "0x4000468")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private Vector3 SunDirection__BackingField;

    [Token(Token = "0x4000469")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
    [CompilerGenerated]
    private Vector3 MoonDirection__BackingField;

    [Token(Token = "0x400046A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private Vector3 LightDirection__BackingField;

    [Token(Token = "0x400046B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xEC")]
    [CompilerGenerated]
    private Vector3 LocalSunDirection__BackingField;

    [Token(Token = "0x400046C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private Vector3 LocalMoonDirection__BackingField;

    [Token(Token = "0x400046D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x104")]
    [CompilerGenerated]
    private Vector3 LocalLightDirection__BackingField;

    [Token(Token = "0x400046E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private Color SunLightColor__BackingField;

    [Token(Token = "0x400046F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private Color MoonLightColor__BackingField;

    [Token(Token = "0x4000470")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private Color SunRayColor__BackingField;

    [Token(Token = "0x4000471")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private Color MoonRayColor__BackingField;

    [Token(Token = "0x4000472")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private Color RayColor__BackingField;

    [Token(Token = "0x4000473")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [CompilerGenerated]
    private Color SunSkyColor__BackingField;

    [Token(Token = "0x4000474")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private Color MoonSkyColor__BackingField;

    [Token(Token = "0x4000475")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [CompilerGenerated]
    private Color SunMeshColor__BackingField;

    [Token(Token = "0x4000476")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    [CompilerGenerated]
    private Color MoonMeshColor__BackingField;

    [Token(Token = "0x4000477")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    [CompilerGenerated]
    private Color GroundColor__BackingField;

    [Token(Token = "0x4000478")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    [CompilerGenerated]
    private Color AmbientColor__BackingField;

    [Token(Token = "0x4000479")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    [CompilerGenerated]
    private Color MoonHaloColor__BackingField;

    [Token(Token = "0x400047A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    [CompilerGenerated]
    private ReflectionProbe Probe__BackingField;

    [Token(Token = "0x400047B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private float timeSinceLightUpdate;

    [Token(Token = "0x400047C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1DC")]
    private float timeSinceAmbientUpdate;

    [Token(Token = "0x400047D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private float timeSinceReflectionUpdate;

    [Token(Token = "0x400047E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E4")]
    private float timeRotationsUpdateDuration;

    [Token(Token = "0x400047F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    private float timeRotationsUpdated;

    [Token(Token = "0x4000480")]
    private const int TOD_SAMPLES = 2;

    [Token(Token = "0x4000481")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1EC")]
    private Vector3 kBetaMie;

    [Token(Token = "0x4000482")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    private Vector4 kSun;

    [Token(Token = "0x4000483")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    private Vector4 k4PI;

    [Token(Token = "0x4000484")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    private Vector4 kRadius;

    [Token(Token = "0x4000485")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    private Vector4 kScale;

    [Token(Token = "0x4000486")]
    private const string USE_SIMPLE_REFLECTION_PROBE = "USE_SIMPLE_REFLECTION_PROBE";

    [Token(Token = "0x4000487")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    [Tooltip("sLerp debug rotation speed")]
    public float rotationSpeed;

    [Token(Token = "0x4000488")]
    private const float pi = (float)Math.PI;

    [Token(Token = "0x4000489")]
    private const float tau = (float)Math.PI * 2f;

    [Token(Token = "0x400048A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x23C")]
    private float cached_sun_theta;

    [Token(Token = "0x400048B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    private float cached_sun_phi;

    [Token(Token = "0x400048C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x244")]
    private float cached_moon_theta;

    [Token(Token = "0x400048D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    private float cached_moon_phi;

    [Token(Token = "0x400048E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24C")]
    private Quaternion prevRotation;

    [Token(Token = "0x400048F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x25C")]
    private Quaternion targetRotation;

    [Token(Token = "0x1700018F")]
    public TOD_CycleParameters Cycle
    {
        [Token(Token = "0x60004AF")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004AF nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Cycle__BackingField;
        }
        [Token(Token = "0x60004B0")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004B0 token=0x60004B0 RVA=0x72C160"); }
    }

    [Token(Token = "0x17000190")]
    public TOD_AtmosphereParameters Atmosphere
    {
        [Token(Token = "0x60004B1")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004B1 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Atmosphere__BackingField;
        }
        [Token(Token = "0x60004B2")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004B2 token=0x60004B2 RVA=0x718790"); }
    }

    [Token(Token = "0x17000191")]
    public bool Initialized
    {
        [Token(Token = "0x60004B3")]
        [Address(RVA = "0x72C1C0", Offset = "0x72ABC0", VA = "0x18072C1C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004B3 nativeRVA=0x72C1C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Initialized__BackingField;
        }
        [Token(Token = "0x60004B4")]
        [Address(RVA = "0x72C1D0", Offset = "0x72ABD0", VA = "0x18072C1D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060004B4 nativeRVA=0x72C1D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Initialized__BackingField = value;
        }
    }

    [Token(Token = "0x17000192")]
    public bool Headless
    {
        [Token(Token = "0x60004B5")]
        [Address(RVA = "0x72C1E0", Offset = "0x72ABE0", VA = "0x18072C1E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004B5 token=0x60004B5 RVA=0x72C1E0"); }
    }

    [Token(Token = "0x17000193")]
    public TOD_Components Components
    {
        [Token(Token = "0x60004B6")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004B6 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Components__BackingField;
        }
        [Token(Token = "0x60004B7")]
        [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004B7 token=0x60004B7 RVA=0x722B00"); }
    }

    [Token(Token = "0x17000194")]
    public Light LightObject
    {
        [Token(Token = "0x60004B8")]
        [Address(RVA = "0x72C230", Offset = "0x72AC30", VA = "0x18072C230", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004B8 token=0x60004B8 RVA=0x72C230"); }
    }

    [Token(Token = "0x17000195")]
    public ITOD_Time CurrentTime
    {
        [Token(Token = "0x60004B9")]
        [Address(RVA = "0x72C260", Offset = "0x72AC60", VA = "0x18072C260", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004B9 token=0x60004B9 RVA=0x72C260"); }
    }

    [Token(Token = "0x17000196")]
    public float UpdateInterval
    {
        [Token(Token = "0x60004BA")]
        [Address(RVA = "0x72C290", Offset = "0x72AC90", VA = "0x18072C290", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004BA token=0x60004BA RVA=0x72C290"); }
        [Token(Token = "0x60004BB")]
        [Address(RVA = "0x72C2B0", Offset = "0x72ACB0", VA = "0x18072C2B0", Slot = "12")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004BB token=0x60004BB RVA=0x72C2B0"); }
    }

    [Token(Token = "0x17000197")]
    public float SunVisibility
    {
        [Token(Token = "0x60004BC")]
        [Address(RVA = "0x72C2D0", Offset = "0x72ACD0", VA = "0x18072C2D0", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004BC nativeRVA=0x72C2D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SunVisibility__BackingField;
        }
        [Token(Token = "0x60004BD")]
        [Address(RVA = "0x72C2E0", Offset = "0x72ACE0", VA = "0x18072C2E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060004BD nativeRVA=0x72C2E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SunVisibility__BackingField = value;
        }
    }

    [Token(Token = "0x17000198")]
    public float ClearSky
    {
        [Token(Token = "0x60004BE")]
        [Address(RVA = "0x71BCE0", Offset = "0x71A6E0", VA = "0x18071BCE0", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004BE nativeRVA=0x71BCE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClearSky__BackingField;
        }
        [Token(Token = "0x60004BF")]
        [Address(RVA = "0x72C2F0", Offset = "0x72ACF0", VA = "0x18072C2F0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060004BF nativeRVA=0x72C2F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ClearSky__BackingField = value;
        }
    }

    [Token(Token = "0x17000199")]
    public TOD_Resources Resources
    {
        [Token(Token = "0x60004C0")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004C0 nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Resources__BackingField;
        }
        [Token(Token = "0x60004C1")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004C1 token=0x60004C1 RVA=0x722BD0"); }
    }

    [Token(Token = "0x1700019A")]
    public bool IsDay
    {
        [Token(Token = "0x60004C2")]
        [Address(RVA = "0x72C300", Offset = "0x72AD00", VA = "0x18072C300", Slot = "15")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004C2 nativeRVA=0x72C300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsDay__BackingField;
        }
        [Token(Token = "0x60004C3")]
        [Address(RVA = "0x72C310", Offset = "0x72AD10", VA = "0x18072C310")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060004C3 nativeRVA=0x72C310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsDay__BackingField = value;
        }
    }

    [Token(Token = "0x1700019B")]
    public bool IsNight
    {
        [Token(Token = "0x60004C4")]
        [Address(RVA = "0x72C320", Offset = "0x72AD20", VA = "0x18072C320")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004C4 nativeRVA=0x72C320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsNight__BackingField;
        }
        [Token(Token = "0x60004C5")]
        [Address(RVA = "0x72C330", Offset = "0x72AD30", VA = "0x18072C330")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060004C5 nativeRVA=0x72C330.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsNight__BackingField = value;
        }
    }

    [Token(Token = "0x1700019C")]
    public float Radius
    {
        [Token(Token = "0x60004C6")]
        [Address(RVA = "0x72C340", Offset = "0x72AD40", VA = "0x18072C340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004C6 token=0x60004C6 RVA=0x72C340"); }
    }

    [Token(Token = "0x1700019D")]
    public float Diameter
    {
        [Token(Token = "0x60004C7")]
        [Address(RVA = "0x72C400", Offset = "0x72AE00", VA = "0x18072C400")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004C7 token=0x60004C7 RVA=0x72C400"); }
    }

    [Token(Token = "0x1700019E")]
    public float LerpValue
    {
        [Token(Token = "0x60004C8")]
        [Address(RVA = "0x72C4D0", Offset = "0x72AED0", VA = "0x18072C4D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004C8 nativeRVA=0x72C4D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LerpValue__BackingField;
        }
        [Token(Token = "0x60004C9")]
        [Address(RVA = "0x72C4E0", Offset = "0x72AEE0", VA = "0x18072C4E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060004C9 nativeRVA=0x72C4E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LerpValue__BackingField = value;
        }
    }

    [Token(Token = "0x1700019F")]
    public float SunZenith
    {
        [Token(Token = "0x60004CA")]
        [Address(RVA = "0x72C4F0", Offset = "0x72AEF0", VA = "0x18072C4F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004CA nativeRVA=0x72C4F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SunZenith__BackingField;
        }
        [Token(Token = "0x60004CB")]
        [Address(RVA = "0x72C500", Offset = "0x72AF00", VA = "0x18072C500")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060004CB nativeRVA=0x72C500.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SunZenith__BackingField = value;
        }
    }

    [Token(Token = "0x170001A0")]
    public float MoonZenith
    {
        [Token(Token = "0x60004CC")]
        [Address(RVA = "0x72C510", Offset = "0x72AF10", VA = "0x18072C510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004CC nativeRVA=0x72C510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MoonZenith__BackingField;
        }
        [Token(Token = "0x60004CD")]
        [Address(RVA = "0x72C520", Offset = "0x72AF20", VA = "0x18072C520")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060004CD nativeRVA=0x72C520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MoonZenith__BackingField = value;
        }
    }

    [Token(Token = "0x170001A1")]
    public float LightZenith
    {
        [Token(Token = "0x60004CE")]
        [Address(RVA = "0x72C530", Offset = "0x72AF30", VA = "0x18072C530")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004CE token=0x60004CE RVA=0x72C530"); }
    }

    [Token(Token = "0x170001A2")]
    public float LightIntensity
    {
        [Token(Token = "0x60004CF")]
        [Address(RVA = "0x72C550", Offset = "0x72AF50", VA = "0x18072C550")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004CF token=0x60004CF RVA=0x72C550"); }
    }

    [Token(Token = "0x170001A3")]
    public Vector3 SunDirection
    {
        [Token(Token = "0x60004D0")]
        [Address(RVA = "0x72C600", Offset = "0x72B000", VA = "0x18072C600", Slot = "10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004D0 token=0x60004D0 RVA=0x72C600"); }
        [Token(Token = "0x60004D1")]
        [Address(RVA = "0x72C620", Offset = "0x72B020", VA = "0x18072C620")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004D1 token=0x60004D1 RVA=0x72C620"); }
    }

    [Token(Token = "0x170001A4")]
    public Vector3 MoonDirection
    {
        [Token(Token = "0x60004D2")]
        [Address(RVA = "0x72C640", Offset = "0x72B040", VA = "0x18072C640")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004D2 token=0x60004D2 RVA=0x72C640"); }
        [Token(Token = "0x60004D3")]
        [Address(RVA = "0x72C660", Offset = "0x72B060", VA = "0x18072C660")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004D3 token=0x60004D3 RVA=0x72C660"); }
    }

    [Token(Token = "0x170001A5")]
    public Vector3 LightDirection
    {
        [Token(Token = "0x60004D4")]
        [Address(RVA = "0x72C680", Offset = "0x72B080", VA = "0x18072C680")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004D4 token=0x60004D4 RVA=0x72C680"); }
        [Token(Token = "0x60004D5")]
        [Address(RVA = "0x72C6A0", Offset = "0x72B0A0", VA = "0x18072C6A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004D5 token=0x60004D5 RVA=0x72C6A0"); }
    }

    [Token(Token = "0x170001A6")]
    public Vector3 LocalSunDirection
    {
        [Token(Token = "0x60004D6")]
        [Address(RVA = "0x72C6C0", Offset = "0x72B0C0", VA = "0x18072C6C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004D6 token=0x60004D6 RVA=0x72C6C0"); }
        [Token(Token = "0x60004D7")]
        [Address(RVA = "0x72C6E0", Offset = "0x72B0E0", VA = "0x18072C6E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004D7 token=0x60004D7 RVA=0x72C6E0"); }
    }

    [Token(Token = "0x170001A7")]
    public Vector3 LocalMoonDirection
    {
        [Token(Token = "0x60004D8")]
        [Address(RVA = "0x72C700", Offset = "0x72B100", VA = "0x18072C700")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004D8 token=0x60004D8 RVA=0x72C700"); }
        [Token(Token = "0x60004D9")]
        [Address(RVA = "0x72C720", Offset = "0x72B120", VA = "0x18072C720")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004D9 token=0x60004D9 RVA=0x72C720"); }
    }

    [Token(Token = "0x170001A8")]
    public Vector3 LocalLightDirection
    {
        [Token(Token = "0x60004DA")]
        [Address(RVA = "0x72C740", Offset = "0x72B140", VA = "0x18072C740")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004DA token=0x60004DA RVA=0x72C740"); }
        [Token(Token = "0x60004DB")]
        [Address(RVA = "0x72C760", Offset = "0x72B160", VA = "0x18072C760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004DB token=0x60004DB RVA=0x72C760"); }
    }

    [Token(Token = "0x170001A9")]
    public Color SunLightColor
    {
        [Token(Token = "0x60004DC")]
        [Address(RVA = "0x72C780", Offset = "0x72B180", VA = "0x18072C780")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004DC token=0x60004DC RVA=0x72C780"); }
        [Token(Token = "0x60004DD")]
        [Address(RVA = "0x72C790", Offset = "0x72B190", VA = "0x18072C790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004DD token=0x60004DD RVA=0x72C790"); }
    }

    [Token(Token = "0x170001AA")]
    public Color MoonLightColor
    {
        [Token(Token = "0x60004DE")]
        [Address(RVA = "0x72C7A0", Offset = "0x72B1A0", VA = "0x18072C7A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004DE token=0x60004DE RVA=0x72C7A0"); }
        [Token(Token = "0x60004DF")]
        [Address(RVA = "0x72C7B0", Offset = "0x72B1B0", VA = "0x18072C7B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004DF token=0x60004DF RVA=0x72C7B0"); }
    }

    [Token(Token = "0x170001AB")]
    public Color LightColor
    {
        [Token(Token = "0x60004E0")]
        [Address(RVA = "0x72C7C0", Offset = "0x72B1C0", VA = "0x18072C7C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E0 token=0x60004E0 RVA=0x72C7C0"); }
    }

    [Token(Token = "0x170001AC")]
    public Color SunRayColor
    {
        [Token(Token = "0x60004E1")]
        [Address(RVA = "0x72C8A0", Offset = "0x72B2A0", VA = "0x18072C8A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E1 token=0x60004E1 RVA=0x72C8A0"); }
        [Token(Token = "0x60004E2")]
        [Address(RVA = "0x72C8B0", Offset = "0x72B2B0", VA = "0x18072C8B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E2 token=0x60004E2 RVA=0x72C8B0"); }
    }

    [Token(Token = "0x170001AD")]
    public Color MoonRayColor
    {
        [Token(Token = "0x60004E3")]
        [Address(RVA = "0x72C8C0", Offset = "0x72B2C0", VA = "0x18072C8C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E3 token=0x60004E3 RVA=0x72C8C0"); }
        [Token(Token = "0x60004E4")]
        [Address(RVA = "0x72C8D0", Offset = "0x72B2D0", VA = "0x18072C8D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E4 token=0x60004E4 RVA=0x72C8D0"); }
    }

    [Token(Token = "0x170001AE")]
    public Color RayColor
    {
        [Token(Token = "0x60004E5")]
        [Address(RVA = "0x72C8E0", Offset = "0x72B2E0", VA = "0x18072C8E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E5 token=0x60004E5 RVA=0x72C8E0"); }
        [Token(Token = "0x60004E6")]
        [Address(RVA = "0x72C8F0", Offset = "0x72B2F0", VA = "0x18072C8F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E6 token=0x60004E6 RVA=0x72C8F0"); }
    }

    [Token(Token = "0x170001AF")]
    public Color SunSkyColor
    {
        [Token(Token = "0x60004E7")]
        [Address(RVA = "0x72C900", Offset = "0x72B300", VA = "0x18072C900")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E7 token=0x60004E7 RVA=0x72C900"); }
        [Token(Token = "0x60004E8")]
        [Address(RVA = "0x72C910", Offset = "0x72B310", VA = "0x18072C910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E8 token=0x60004E8 RVA=0x72C910"); }
    }

    [Token(Token = "0x170001B0")]
    public Color MoonSkyColor
    {
        [Token(Token = "0x60004E9")]
        [Address(RVA = "0x72C920", Offset = "0x72B320", VA = "0x18072C920")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004E9 token=0x60004E9 RVA=0x72C920"); }
        [Token(Token = "0x60004EA")]
        [Address(RVA = "0x72C930", Offset = "0x72B330", VA = "0x18072C930")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004EA token=0x60004EA RVA=0x72C930"); }
    }

    [Token(Token = "0x170001B1")]
    public Color SunMeshColor
    {
        [Token(Token = "0x60004EB")]
        [Address(RVA = "0x72C940", Offset = "0x72B340", VA = "0x18072C940")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004EB token=0x60004EB RVA=0x72C940"); }
        [Token(Token = "0x60004EC")]
        [Address(RVA = "0x72C950", Offset = "0x72B350", VA = "0x18072C950")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004EC token=0x60004EC RVA=0x72C950"); }
    }

    [Token(Token = "0x170001B2")]
    public Color MoonMeshColor
    {
        [Token(Token = "0x60004ED")]
        [Address(RVA = "0x72C960", Offset = "0x72B360", VA = "0x18072C960")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004ED token=0x60004ED RVA=0x72C960"); }
        [Token(Token = "0x60004EE")]
        [Address(RVA = "0x72C970", Offset = "0x72B370", VA = "0x18072C970")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004EE token=0x60004EE RVA=0x72C970"); }
    }

    [Token(Token = "0x170001B3")]
    public Color GroundColor
    {
        [Token(Token = "0x60004EF")]
        [Address(RVA = "0x72C980", Offset = "0x72B380", VA = "0x18072C980")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004EF token=0x60004EF RVA=0x72C980"); }
        [Token(Token = "0x60004F0")]
        [Address(RVA = "0x72C990", Offset = "0x72B390", VA = "0x18072C990")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004F0 token=0x60004F0 RVA=0x72C990"); }
    }

    [Token(Token = "0x170001B4")]
    public Color AmbientColor
    {
        [Token(Token = "0x60004F1")]
        [Address(RVA = "0x72C9A0", Offset = "0x72B3A0", VA = "0x18072C9A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004F1 token=0x60004F1 RVA=0x72C9A0"); }
        [Token(Token = "0x60004F2")]
        [Address(RVA = "0x72C9B0", Offset = "0x72B3B0", VA = "0x18072C9B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004F2 token=0x60004F2 RVA=0x72C9B0"); }
    }

    [Token(Token = "0x170001B5")]
    public Color MoonHaloColor
    {
        [Token(Token = "0x60004F3")]
        [Address(RVA = "0x72C9C0", Offset = "0x72B3C0", VA = "0x18072C9C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004F3 token=0x60004F3 RVA=0x72C9C0"); }
        [Token(Token = "0x60004F4")]
        [Address(RVA = "0x72C9D0", Offset = "0x72B3D0", VA = "0x18072C9D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004F4 token=0x60004F4 RVA=0x72C9D0"); }
    }

    [Token(Token = "0x170001B6")]
    public ReflectionProbe Probe
    {
        [Token(Token = "0x60004F5")]
        [Address(RVA = "0x72C9E0", Offset = "0x72B3E0", VA = "0x18072C9E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004F5 nativeRVA=0x72C9E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Probe__BackingField;
        }
        [Token(Token = "0x60004F6")]
        [Address(RVA = "0x72C9F0", Offset = "0x72B3F0", VA = "0x18072C9F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004F6 token=0x60004F6 RVA=0x72C9F0"); }
    }

    [Token(Token = "0x60004F7")]
    [Address(RVA = "0x72CA50", Offset = "0x72B450", VA = "0x18072CA50")]
    public Vector3 OrbitalToUnity(float radius, float theta, float phi)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004F7 token=0x60004F7 RVA=0x72CA50");
    }

    [Token(Token = "0x60004F8")]
    [Address(RVA = "0x72CAF0", Offset = "0x72B4F0", VA = "0x18072CAF0")]
    public Vector3 OrbitalToLocal(float theta, float phi)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004F8 token=0x60004F8 RVA=0x72CAF0");
    }

    [Token(Token = "0x60004F9")]
    [Address(RVA = "0x72CB70", Offset = "0x72B570", VA = "0x18072CB70")]
    public Color SampleAtmosphere(Vector3 direction, bool directLight = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004F9 token=0x60004F9 RVA=0x72CB70");
    }

    [Token(Token = "0x60004FA")]
    [Address(RVA = "0x72CE20", Offset = "0x72B820", VA = "0x18072CE20")]
    public Color SampleAtmosphereRawMT(Quaternion rotation, Vector3 direction, bool directLight = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004FA token=0x60004FA RVA=0x72CE20");
    }

    [Token(Token = "0x60004FB")]
    [Address(RVA = "0x72CB70", Offset = "0x72B570", VA = "0x18072CB70")]
    public Color SampleAtmosphereRaw(Vector3 direction, bool directLight = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004FB token=0x60004FB RVA=0x72CB70");
    }

    [Token(Token = "0x60004FC")]
    [Address(RVA = "0x72D030", Offset = "0x72BA30", VA = "0x18072D030")]
    public static Vector3 InverseDirection(Quaternion rotation, Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004FC token=0x60004FC RVA=0x72D030");
    }

    [Token(Token = "0x60004FD")]
    [Address(RVA = "0x72D280", Offset = "0x72BC80", VA = "0x18072D280")]
    public SphericalHarmonicsL2 RenderToSphericalHarmonics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004FD token=0x60004FD RVA=0x72D280");
    }

    [Token(Token = "0x60004FE")]
    [Address(RVA = "0x72DFF0", Offset = "0x72C9F0", VA = "0x18072DFF0")]
    public void RenderToCubemap([Optional] RenderTexture targetTexture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004FE token=0x60004FE RVA=0x72DFF0");
    }

    [Token(Token = "0x60004FF")]
    [Address(RVA = "0x72EAA0", Offset = "0x72D4A0", VA = "0x18072EAA0")]
    public Color SampleFogColor(bool directLight = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004FF token=0x60004FF RVA=0x72EAA0");
    }

    [Token(Token = "0x6000500")]
    [Address(RVA = "0x72EF30", Offset = "0x72D930", VA = "0x18072EF30")]
    public Color SampleSkyColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000500 token=0x6000500 RVA=0x72EF30");
    }

    [Token(Token = "0x6000501")]
    [Address(RVA = "0x72F060", Offset = "0x72DA60", VA = "0x18072F060")]
    public Color SampleEquatorColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000501 token=0x6000501 RVA=0x72F060");
    }

    [Token(Token = "0x6000502")]
    [Address(RVA = "0x72F180", Offset = "0x72DB80", VA = "0x18072F180")]
    public void UpdateFog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000502 token=0x6000502 RVA=0x72F180");
    }

    [Token(Token = "0x6000503")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void UpdateAmbient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000503 token=0x6000503 RVA=0x6C2000");
    }

    [Token(Token = "0x6000504")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void UpdateReflection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000504 token=0x6000504 RVA=0x6C2000");
    }

    [Token(Token = "0x6000505")]
    [Address(RVA = "0x72F260", Offset = "0x72DC60", VA = "0x18072F260")]
    public void LoadParameters(string xml)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000505 token=0x6000505 RVA=0x72F260");
    }

    [Token(Token = "0x6000506")]
    [Address(RVA = "0x72F420", Offset = "0x72DE20", VA = "0x18072F420")]
    private void UpdateQualitySettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000506 token=0x6000506 RVA=0x72F420");
    }

    [Token(Token = "0x6000507")]
    [Address(RVA = "0x730770", Offset = "0x72F170", VA = "0x180730770")]
    private void UpdateRenderSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000507 token=0x6000507 RVA=0x730770");
    }

    [Token(Token = "0x6000508")]
    [Address(RVA = "0x730A20", Offset = "0x72F420", VA = "0x180730A20")]
    private void UpdateShaderKeywords()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000508 token=0x6000508 RVA=0x730A20");
    }

    [Token(Token = "0x6000509")]
    [Address(RVA = "0x730D20", Offset = "0x72F720", VA = "0x180730D20")]
    private void UpdateShaderProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000509 token=0x6000509 RVA=0x730D20");
    }

    [Token(Token = "0x600050A")]
    [Address(RVA = "0x732280", Offset = "0x730C80", VA = "0x180732280")]
    private void SetColorSpace(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600050A token=0x600050A RVA=0x732280");
    }

    [Token(Token = "0x600050B")]
    [Address(RVA = "0x7323A0", Offset = "0x730DA0", VA = "0x1807323A0")]
    private void SetColorRange(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600050B token=0x600050B RVA=0x7323A0");
    }

    [Token(Token = "0x600050C")]
    [Address(RVA = "0x7325C0", Offset = "0x730FC0", VA = "0x1807325C0")]
    private void SetSkyQuality(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600050C token=0x600050C RVA=0x7325C0");
    }

    [Token(Token = "0x600050D")]
    [Address(RVA = "0x732680", Offset = "0x731080", VA = "0x180732680")]
    private float ShaderScale(float inCos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600050D token=0x600050D RVA=0x732680");
    }

    [Token(Token = "0x600050E")]
    [Address(RVA = "0x7326E0", Offset = "0x7310E0", VA = "0x1807326E0")]
    private float ShaderMiePhase(float eyeCos, float eyeCos2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600050E token=0x600050E RVA=0x7326E0");
    }

    [Token(Token = "0x600050F")]
    [Address(RVA = "0x732730", Offset = "0x731130", VA = "0x180732730")]
    private float ShaderRayleighPhase(float eyeCos2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600050F token=0x600050F RVA=0x732730");
    }

    [Token(Token = "0x6000510")]
    [Address(RVA = "0x732750", Offset = "0x731150", VA = "0x180732750")]
    private Color ShaderNightSkyColor(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000510 token=0x6000510 RVA=0x732750");
    }

    [Token(Token = "0x6000511")]
    [Address(RVA = "0x732800", Offset = "0x731200", VA = "0x180732800")]
    private Color ShaderMoonHaloColor(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000511 token=0x6000511 RVA=0x732800");
    }

    [Token(Token = "0x6000512")]
    [Address(RVA = "0x7328E0", Offset = "0x7312E0", VA = "0x1807328E0")]
    private Color TOD_HDR2LDR(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000512 token=0x6000512 RVA=0x7328E0");
    }

    [Token(Token = "0x6000513")]
    [Address(RVA = "0x7329D0", Offset = "0x7313D0", VA = "0x1807329D0")]
    private Color TOD_HDR2LDR_RAW(Color color, float brightness)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000513 token=0x6000513 RVA=0x7329D0");
    }

    [Token(Token = "0x6000514")]
    [Address(RVA = "0x732AA0", Offset = "0x7314A0", VA = "0x180732AA0")]
    private Color TOD_GAMMA2LINEAR(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000514 token=0x6000514 RVA=0x732AA0");
    }

    [Token(Token = "0x6000515")]
    [Address(RVA = "0x732AE0", Offset = "0x7314E0", VA = "0x180732AE0")]
    private Color TOD_LINEAR2GAMMA(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000515 token=0x6000515 RVA=0x732AE0");
    }

    [Token(Token = "0x6000516")]
    [Address(RVA = "0x732B70", Offset = "0x731570", VA = "0x180732B70")]
    private Color ShaderScatteringColor(Vector3 dir, bool directLight = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000516 token=0x6000516 RVA=0x732B70");
    }

    [Token(Token = "0x6000517")]
    [Address(RVA = "0x733440", Offset = "0x731E40", VA = "0x180733440", Slot = "4")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000517 token=0x6000517 RVA=0x733440");
    }

    [Token(Token = "0x6000518")]
    [Address(RVA = "0x7334F0", Offset = "0x731EF0", VA = "0x1807334F0")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000518 token=0x6000518 RVA=0x7334F0");
    }

    [Token(Token = "0x6000519")]
    [Address(RVA = "0x733870", Offset = "0x732270", VA = "0x180733870", Slot = "5")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000519 token=0x6000519 RVA=0x733870");
    }

    [Token(Token = "0x600051A")]
    [Address(RVA = "0x733A40", Offset = "0x732440", VA = "0x180733A40")]
    protected void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600051A token=0x600051A RVA=0x733A40");
    }

    [Token(Token = "0x600051B")]
    [Address(RVA = "0x733C40", Offset = "0x732640", VA = "0x180733C40")]
    private void UpdateScattering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600051B token=0x600051B RVA=0x733C40");
    }

    [Token(Token = "0x600051C")]
    [Address(RVA = "0x733E10", Offset = "0x732810", VA = "0x180733E10", Slot = "16")]
    public Vector3 LightDirectionExtrapolated(float addTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600051C token=0x600051C RVA=0x733E10");
    }

    [Token(Token = "0x600051D")]
    [Address(RVA = "0x7344B0", Offset = "0x732EB0", VA = "0x1807344B0")]
    private void UpdateCelestials()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600051D token=0x600051D RVA=0x7344B0");
    }

    [Token(Token = "0x600051E")]
    [Address(RVA = "0x737200", Offset = "0x735C00", VA = "0x180737200")]
    public TOD_Sky()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600051E token=0x600051E RVA=0x737200");
    }
}
