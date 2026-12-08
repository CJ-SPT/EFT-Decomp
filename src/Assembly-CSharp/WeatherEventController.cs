// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Weather;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000864")]
public sealed class WeatherEventController : MonoBehaviour
{
    [Token(Token = "0x40030C4")]
    [FieldOffset(Offset = "0x0")]
    public static WeatherEventController Instance;

    [Token(Token = "0x40030C5")]
    public const string WEATHER_EVENT = "weatherEvent";

    [Token(Token = "0x40030C6")]
    public const int PRAY_ANIMATION_LAYER = 17;

    [Token(Token = "0x40030C7")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool EventActive__BackingField;

    [Token(Token = "0x40030C8")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static bool ChangeTimeInProgress__BackingField;

    [Token(Token = "0x40030C9")]
    [FieldOffset(Offset = "0x24")]
    private float _defaultTimeFactor;

    [Token(Token = "0x40030CA")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int DesiredHour__BackingField;

    [Token(Token = "0x40030CB")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private int DesiredMinute__BackingField;

    [Token(Token = "0x40030CC")]
    [FieldOffset(Offset = "0x30")]
    public float SecToChange;

    [Token(Token = "0x40030CD")]
    [FieldOffset(Offset = "0x38")]
    private DateTime _desiredDateTime;

    [Token(Token = "0x40030CE")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly WeatherNode DestWeatherNode__BackingField;

    [Token(Token = "0x40030CF")]
    [FieldOffset(Offset = "0x48")]
    public float currentPercantage;

    [Token(Token = "0x40030D0")]
    [FieldOffset(Offset = "0x50")]
    private long _startTicks;

    [Token(Token = "0x40030D1")]
    [FieldOffset(Offset = "0x58")]
    private float _defaultUpdateInterval;

    [Token(Token = "0x1700098D")]
    public bool EventActive
    {
        [Token(Token = "0x6003B84")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003B84 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EventActive__BackingField;
        }
        [Token(Token = "0x6003B85")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06003B85 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EventActive__BackingField = value;
        }
    }

    [Token(Token = "0x1700098E")]
    public static bool ChangeTimeInProgress
    {
        [Token(Token = "0x6003B86")]
        [Address(RVA = "0x1CBB1C0", Offset = "0x1CB9BC0", VA = "0x181CBB1C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B86 token=0x6003B86 RVA=0x1CBB1C0"); }
        [Token(Token = "0x6003B87")]
        [Address(RVA = "0x1CBB200", Offset = "0x1CB9C00", VA = "0x181CBB200")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B87 token=0x6003B87 RVA=0x1CBB200"); }
    }

    [Token(Token = "0x1700098F")]
    public int DesiredHour
    {
        [Token(Token = "0x6003B88")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003B88 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DesiredHour__BackingField;
        }
        [Token(Token = "0x6003B89")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06003B89 nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DesiredHour__BackingField = value;
        }
    }

    [Token(Token = "0x17000990")]
    public int DesiredMinute
    {
        [Token(Token = "0x6003B8A")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003B8A nativeRVA=0x871A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DesiredMinute__BackingField;
        }
        [Token(Token = "0x6003B8B")]
        [Address(RVA = "0x871A60", Offset = "0x870460", VA = "0x180871A60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06003B8B nativeRVA=0x871A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DesiredMinute__BackingField = value;
        }
    }

    [Token(Token = "0x17000991")]
    public WeatherNode DestWeatherNode
    {
        [Token(Token = "0x6003B8C")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003B8C nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DestWeatherNode__BackingField;
        }
    }

    [Token(Token = "0x17000992")]
    public GameDateTime GameDateTime
    {
        [Token(Token = "0x6003B8D")]
        [Address(RVA = "0x1CBB250", Offset = "0x1CB9C50", VA = "0x181CBB250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B8D token=0x6003B8D RVA=0x1CBB250"); }
    }

    [Token(Token = "0x6003B8E")]
    [Address(RVA = "0x1CBB2F0", Offset = "0x1CB9CF0", VA = "0x181CBB2F0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B8E token=0x6003B8E RVA=0x1CBB2F0");
    }

    [Token(Token = "0x6003B8F")]
    [Address(RVA = "0x1CBB390", Offset = "0x1CB9D90", VA = "0x181CBB390")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B8F token=0x6003B8F RVA=0x1CBB390");
    }

    [Token(Token = "0x6003B90")]
    [Address(RVA = "0x1CBB430", Offset = "0x1CB9E30", VA = "0x181CBB430")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B90 token=0x6003B90 RVA=0x1CBB430");
    }

    [Token(Token = "0x6003B91")]
    [Address(RVA = "0x1CBB750", Offset = "0x1CBA150", VA = "0x181CBB750")]
    public void SetWeather(WeatherEventSettings weatherSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B91 token=0x6003B91 RVA=0x1CBB750");
    }

    [Token(Token = "0x6003B92")]
    [Address(RVA = "0x1CBB840", Offset = "0x1CBA240", VA = "0x181CBB840")]
    public void SetWeather(
        int hours,
        int minutes,
        float cloudness,
        int windDirection,
        float wind,
        float rain,
        float rainRandomness,
        float scaterringFogDensity,
        Vector2 topWindDirection
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B92 token=0x6003B92 RVA=0x1CBB840");
    }

    [Token(Token = "0x6003B93")]
    [Address(RVA = "0x1CBB910", Offset = "0x1CBA310", VA = "0x181CBB910")]
    public void Activate(bool val, int fromPercent = 0, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B93 token=0x6003B93 RVA=0x1CBB910");
    }

    [Token(Token = "0x6003B94")]
    [Address(RVA = "0x1CBC3D0", Offset = "0x1CBADD0", VA = "0x181CBC3D0")]
    private void ActivateNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B94 token=0x6003B94 RVA=0x1CBC3D0");
    }

    [Token(Token = "0x6003B95")]
    [Address(RVA = "0x1CBC470", Offset = "0x1CBAE70", VA = "0x181CBC470")]
    public WeatherEventController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B95 token=0x6003B95 RVA=0x1CBC470");
    }
}
