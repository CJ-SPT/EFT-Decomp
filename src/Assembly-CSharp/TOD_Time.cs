// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

[Token(Token = "0x20000C8")]
public class TOD_Time : MonoBehaviour, ITOD_Time
{
    [Token(Token = "0x4000490")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [FormerlySerializedAs("LockCurrentTime")]
    private bool _lockCurrentTime;

    [Token(Token = "0x4000491")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private GameDateTime GameDateTime__BackingField;

    [Token(Token = "0x4000492")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Length of one day in minutes.")]
    [TOD_Min(1f)]
    public float DayLengthInMinutes;

    [Token(Token = "0x4000493")]
    [FieldOffset(Offset = "0x34")]
    [Tooltip("Set the date to the current device date on start.")]
    public bool UseDeviceDate;

    [Token(Token = "0x4000494")]
    [FieldOffset(Offset = "0x35")]
    [Tooltip("Set the time to the current device time on start.")]
    public bool UseDeviceTime;

    [Token(Token = "0x4000495")]
    [FieldOffset(Offset = "0x36")]
    [Tooltip("Apply the time curve when progressing time.")]
    public bool UseTimeCurve;

    [Token(Token = "0x4000496")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Time progression curve.")]
    public AnimationCurve TimeCurve;

    [Token(Token = "0x4000497")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action m_OnGameTimeUpdated;

    [Token(Token = "0x4000498")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action m_OnMinute;

    [Token(Token = "0x4000499")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action m_OnHour;

    [Token(Token = "0x400049A")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_OnDay;

    [Token(Token = "0x400049B")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action m_OnMonth;

    [Token(Token = "0x400049C")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action m_OnYear;

    [Token(Token = "0x400049D")]
    [FieldOffset(Offset = "0x70")]
    private bool _isTaxonomyDateCached;

    [Token(Token = "0x400049E")]
    [FieldOffset(Offset = "0x78")]
    private AnimationCurve timeCurve;

    [Token(Token = "0x400049F")]
    [FieldOffset(Offset = "0x80")]
    private AnimationCurve timeCurveInverse;

    [Token(Token = "0x40004A0")]
    [FieldOffset(Offset = "0x88")]
    private DateTime _taxonomyTodDateTime;

    [Token(Token = "0x40004A1")]
    private const string DateFormat = "d";

    [Token(Token = "0x170001B7")]
    public bool LockCurrentTime
    {
        [Token(Token = "0x600051F")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600051F nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lockCurrentTime;
        }
        [Token(Token = "0x6000520")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760", Slot = "7")]
        set
        {
            // Reimplemented token=0x06000520 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._lockCurrentTime = value;
        }
    }

    [Token(Token = "0x170001B8")]
    public GameDateTime GameDateTime
    {
        [Token(Token = "0x6000521")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000521 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameDateTime__BackingField;
        }
        [Token(Token = "0x6000522")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000522 token=0x6000522 RVA=0x7246B0"); }
    }

    [Token(Token = "0x14000001")]
    public event Action OnGameTimeUpdated
    {
        [Token(Token = "0x6000523")]
        [Address(RVA = "0x7372B0", Offset = "0x735CB0", VA = "0x1807372B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000523 token=0x6000523 RVA=0x7372B0"); }
        [Token(Token = "0x6000524")]
        [Address(RVA = "0x7373A0", Offset = "0x735DA0", VA = "0x1807373A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000524 token=0x6000524 RVA=0x7373A0"); }
    }

    [Token(Token = "0x14000002")]
    public event Action OnMinute
    {
        [Token(Token = "0x6000525")]
        [Address(RVA = "0x737490", Offset = "0x735E90", VA = "0x180737490")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000525 token=0x6000525 RVA=0x737490"); }
        [Token(Token = "0x6000526")]
        [Address(RVA = "0x737580", Offset = "0x735F80", VA = "0x180737580")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000526 token=0x6000526 RVA=0x737580"); }
    }

    [Token(Token = "0x14000003")]
    public event Action OnHour
    {
        [Token(Token = "0x6000527")]
        [Address(RVA = "0x737670", Offset = "0x736070", VA = "0x180737670")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000527 token=0x6000527 RVA=0x737670"); }
        [Token(Token = "0x6000528")]
        [Address(RVA = "0x737760", Offset = "0x736160", VA = "0x180737760")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000528 token=0x6000528 RVA=0x737760"); }
    }

    [Token(Token = "0x14000004")]
    public event Action OnDay
    {
        [Token(Token = "0x6000529")]
        [Address(RVA = "0x737850", Offset = "0x736250", VA = "0x180737850")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000529 token=0x6000529 RVA=0x737850"); }
        [Token(Token = "0x600052A")]
        [Address(RVA = "0x737940", Offset = "0x736340", VA = "0x180737940")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600052A token=0x600052A RVA=0x737940"); }
    }

    [Token(Token = "0x14000005")]
    public event Action OnMonth
    {
        [Token(Token = "0x600052B")]
        [Address(RVA = "0x737A30", Offset = "0x736430", VA = "0x180737A30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600052B token=0x600052B RVA=0x737A30"); }
        [Token(Token = "0x600052C")]
        [Address(RVA = "0x737B20", Offset = "0x736520", VA = "0x180737B20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600052C token=0x600052C RVA=0x737B20"); }
    }

    [Token(Token = "0x14000006")]
    public event Action OnYear
    {
        [Token(Token = "0x600052D")]
        [Address(RVA = "0x737C10", Offset = "0x736610", VA = "0x180737C10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600052D token=0x600052D RVA=0x737C10"); }
        [Token(Token = "0x600052E")]
        [Address(RVA = "0x737D00", Offset = "0x736700", VA = "0x180737D00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600052E token=0x600052E RVA=0x737D00"); }
    }

    [Token(Token = "0x600052F")]
    [Address(RVA = "0x737DF0", Offset = "0x7367F0", VA = "0x180737DF0")]
    public void RefreshTimeCurve()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600052F token=0x600052F RVA=0x737DF0");
    }

    [Token(Token = "0x6000530")]
    [Address(RVA = "0x7380C0", Offset = "0x736AC0", VA = "0x1807380C0")]
    public float ApplyTimeCurve(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000530 token=0x6000530 RVA=0x7380C0");
    }

    [Token(Token = "0x6000531")]
    [Address(RVA = "0x738320", Offset = "0x736D20", VA = "0x180738320")]
    public void AddHours(float hours, bool adjust = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000531 token=0x6000531 RVA=0x738320");
    }

    [Token(Token = "0x6000532")]
    [Address(RVA = "0x738800", Offset = "0x737200", VA = "0x180738800", Slot = "8")]
    public void AddSeconds(float seconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000532 token=0x6000532 RVA=0x738800");
    }

    [Token(Token = "0x6000533")]
    [Address(RVA = "0x738820", Offset = "0x737220", VA = "0x180738820")]
    private void CalculateLinearTangents(Keyframe[] keys)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000533 token=0x6000533 RVA=0x738820");
    }

    [Token(Token = "0x6000534")]
    [Address(RVA = "0x738930", Offset = "0x737330", VA = "0x180738930")]
    private void ApproximateCurve(AnimationCurve source, out AnimationCurve approxCurve, out AnimationCurve approxInverse)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000534 token=0x6000534 RVA=0x738930");
    }

    [Token(Token = "0x6000535")]
    [Address(RVA = "0x738C60", Offset = "0x737660", VA = "0x180738C60")]
    private DateTime GetTaxonomyTodSkyDate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000535 token=0x6000535 RVA=0x738C60");
    }

    [Token(Token = "0x6000536")]
    [Address(RVA = "0x738DB0", Offset = "0x7377B0", VA = "0x180738DB0")]
    protected void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000536 token=0x6000536 RVA=0x738DB0");
    }

    [Token(Token = "0x6000537")]
    [Address(RVA = "0x739140", Offset = "0x737B40", VA = "0x180739140")]
    protected void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000537 token=0x6000537 RVA=0x739140");
    }

    [Token(Token = "0x6000538")]
    [Address(RVA = "0x7391D0", Offset = "0x737BD0", VA = "0x1807391D0")]
    public TOD_Time()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000538 token=0x6000538 RVA=0x7391D0");
    }
}
