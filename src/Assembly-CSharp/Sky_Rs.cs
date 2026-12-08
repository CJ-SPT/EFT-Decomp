// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine;

[Token(Token = "0x2000A6C")]
public class Sky_Rs : MonoBehaviour, ITODSky
{
    [Token(Token = "0x4003D7E")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _sunVisibilityId;

    [Token(Token = "0x4003D7F")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _clearSkyId;

    [Token(Token = "0x4003D80")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _indoorLightAttenuationId;

    [Token(Token = "0x4003D81")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _indoorLightIntensityId;

    [Token(Token = "0x4003D82")]
    [FieldOffset(Offset = "0x20")]
    private ISky _sky;

    [Token(Token = "0x4003D83")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Light _light;

    [Token(Token = "0x4003D84")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private TOD_CycleParameters _cycle;

    [Token(Token = "0x4003D85")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private TOD_Time _todTime;

    [Token(Token = "0x4003D86")]
    [FieldOffset(Offset = "0x40")]
    [Space]
    [SerializeField]
    private AnimationCurve _sunVisibilityCurve;

    [Token(Token = "0x4003D87")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _indoorLightAttenuation;

    [Token(Token = "0x4003D88")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _indoorLightIntensity;

    [Token(Token = "0x4003D89")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private TOD_AtmosphereParameters Atmosphere__BackingField;

    [Token(Token = "0x4003D8A")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Vector3 SunDirection__BackingField;

    [Token(Token = "0x4003D8B")]
    [FieldOffset(Offset = "0x64")]
    [CompilerGenerated]
    private float UpdateInterval__BackingField;

    [Token(Token = "0x17000BA0")]
    public Light LightObject
    {
        [Token(Token = "0x60049D8")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "4")]
        get
        {
            // Reimplemented token=0x060049D8 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._light;
        }
    }

    [Token(Token = "0x17000BA1")]
    public TOD_CycleParameters Cycle
    {
        [Token(Token = "0x60049D9")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "5")]
        get
        {
            // Reimplemented token=0x060049D9 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cycle;
        }
    }

    [Token(Token = "0x17000BA2")]
    public ITOD_Time CurrentTime
    {
        [Token(Token = "0x60049DA")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049DA token=0x60049DA RVA=0x72C150"); }
    }

    [Token(Token = "0x17000BA3")]
    public TOD_AtmosphereParameters Atmosphere
    {
        [Token(Token = "0x60049DB")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060049DB nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Atmosphere__BackingField;
        }
        [Token(Token = "0x60049DC")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049DC token=0x60049DC RVA=0x7226F0"); }
    }

    [Token(Token = "0x17000BA4")]
    public Vector3 SunDirection
    {
        [Token(Token = "0x60049DD")]
        [Address(RVA = "0x1AC3C60", Offset = "0x1AC2660", VA = "0x181AC3C60", Slot = "8")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049DD token=0x60049DD RVA=0x1AC3C60"); }
        [Token(Token = "0x60049DE")]
        [Address(RVA = "0x1DDC2E0", Offset = "0x1DDACE0", VA = "0x181DDC2E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049DE token=0x60049DE RVA=0x1DDC2E0"); }
    }

    [Token(Token = "0x17000BA5")]
    public float UpdateInterval
    {
        [Token(Token = "0x60049DF")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060049DF nativeRVA=0x78D420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UpdateInterval__BackingField;
        }
        [Token(Token = "0x60049E0")]
        [Address(RVA = "0xFBB7E0", Offset = "0xFBA1E0", VA = "0x180FBB7E0", Slot = "10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060049E0 nativeRVA=0xFBB7E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UpdateInterval__BackingField = value;
        }
    }

    [Token(Token = "0x17000BA6")]
    public float IndoorLightAttenuation
    {
        [Token(Token = "0x60049E1")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x060049E1 nativeRVA=0xCCD1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._indoorLightAttenuation;
        }
    }

    [Token(Token = "0x17000BA7")]
    public float SunVisibility
    {
        [Token(Token = "0x60049E2")]
        [Address(RVA = "0x1DDC2F0", Offset = "0x1DDACF0", VA = "0x181DDC2F0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049E2 token=0x60049E2 RVA=0x1DDC2F0"); }
    }

    [Token(Token = "0x17000BA8")]
    public float ClearSky
    {
        [Token(Token = "0x60049E3")]
        [Address(RVA = "0x1DDC340", Offset = "0x1DDAD40", VA = "0x181DDC340", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049E3 token=0x60049E3 RVA=0x1DDC340"); }
    }

    [Token(Token = "0x17000BA9")]
    public bool IsDay
    {
        [Token(Token = "0x60049E4")]
        [Address(RVA = "0x1DDC390", Offset = "0x1DDAD90", VA = "0x181DDC390", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049E4 token=0x60049E4 RVA=0x1DDC390"); }
    }

    [Token(Token = "0x60049E5")]
    [Address(RVA = "0x6E30E0", Offset = "0x6E1AE0", VA = "0x1806E30E0", Slot = "14")]
    public Vector3 LightDirectionExtrapolated(float addTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049E5 token=0x60049E5 RVA=0x6E30E0");
    }

    [Token(Token = "0x60049E6")]
    [Address(RVA = "0x1DDC3E0", Offset = "0x1DDADE0", VA = "0x181DDC3E0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049E6 token=0x60049E6 RVA=0x1DDC3E0");
    }

    [Token(Token = "0x60049E7")]
    [Address(RVA = "0x1DDC3F0", Offset = "0x1DDADF0", VA = "0x181DDC3F0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049E7 token=0x60049E7 RVA=0x1DDC3F0");
    }

    [Token(Token = "0x60049E8")]
    [Address(RVA = "0x1DDC480", Offset = "0x1DDAE80", VA = "0x181DDC480")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049E8 token=0x60049E8 RVA=0x1DDC480");
    }

    [Token(Token = "0x60049E9")]
    [Address(RVA = "0x1DDC800", Offset = "0x1DDB200", VA = "0x181DDC800")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049E9 token=0x60049E9 RVA=0x1DDC800");
    }

    [Token(Token = "0x60049EA")]
    [Address(RVA = "0x1DDC810", Offset = "0x1DDB210", VA = "0x181DDC810")]
    public Sky_Rs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049EA token=0x60049EA RVA=0x1DDC810");
    }

    [Token(Token = "0x60049EB")]
    [Address(RVA = "0x1DDC8D0", Offset = "0x1DDB2D0", VA = "0x181DDC8D0")]
    static Sky_Rs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049EB token=0x60049EB RVA=0x1DDC8D0");
    }
}
