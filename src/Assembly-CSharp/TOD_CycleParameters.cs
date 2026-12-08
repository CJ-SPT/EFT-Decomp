// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
[Token(Token = "0x20000B6")]
public class TOD_CycleParameters
{
    [Token(Token = "0x40003A9")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Current hour of the day.")]
    [Range(0f, 24f)]
    [SerializeField]
    [FormerlySerializedAs("Hour")]
    private float _hour;

    [Token(Token = "0x40003AA")]
    [FieldOffset(Offset = "0x14")]
    [Tooltip("Current day of the month.")]
    [Range(0f, 31f)]
    public int Day;

    [Token(Token = "0x40003AB")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Current month of the year.")]
    [Range(0f, 11f)]
    public int Month;

    [Token(Token = "0x40003AC")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Current year.")]
    [TOD_Range(1f, 9999f)]
    public int Year;

    [Token(Token = "0x17000160")]
    public float Hour
    {
        [Token(Token = "0x6000433")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        get
        {
            // Reimplemented token=0x06000433 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hour;
        }
        [Token(Token = "0x6000434")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        set
        {
            // Reimplemented token=0x06000434 nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._hour = value;
        }
    }

    [Token(Token = "0x17000161")]
    public DateTime DateTime
    {
        [Token(Token = "0x6000437")]
        [Address(RVA = "0x726390", Offset = "0x724D90", VA = "0x180726390")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000437 token=0x6000437 RVA=0x726390"); }
        [Token(Token = "0x6000438")]
        [Address(RVA = "0x7264E0", Offset = "0x724EE0", VA = "0x1807264E0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000438 token=0x6000438 RVA=0x7264E0"); }
    }

    [Token(Token = "0x17000162")]
    public long Ticks
    {
        [Token(Token = "0x6000439")]
        [Address(RVA = "0x7266B0", Offset = "0x7250B0", VA = "0x1807266B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000439 token=0x6000439 RVA=0x7266B0"); }
        [Token(Token = "0x600043A")]
        [Address(RVA = "0x726750", Offset = "0x725150", VA = "0x180726750")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600043A token=0x600043A RVA=0x726750"); }
    }

    [Token(Token = "0x6000435")]
    [Address(RVA = "0x7262D0", Offset = "0x724CD0", VA = "0x1807262D0")]
    public TOD_CycleParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000435 token=0x6000435 RVA=0x7262D0");
    }

    [Token(Token = "0x6000436")]
    [Address(RVA = "0x726340", Offset = "0x724D40", VA = "0x180726340")]
    public TOD_CycleParameters(TOD_CycleParameters from)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000436 token=0x6000436 RVA=0x726340");
    }
}
