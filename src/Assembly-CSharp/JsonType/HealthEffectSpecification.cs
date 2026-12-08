// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Token(Token = "0x2001471")]
public sealed class HealthEffectSpecification : ISpecification
{
    [Token(Token = "0x4007C8E")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("delay")]
    public float Delay;

    [Token(Token = "0x4007C8F")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("duration")]
    public float Duration;

    [Token(Token = "0x4007C90")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float Value__BackingField;

    [Token(Token = "0x1700135C")]
    [JsonProperty("value")]
    public float Value
    {
        [Token(Token = "0x6008370")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008370 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Value__BackingField;
        }
        [Token(Token = "0x6008371")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06008371 nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Value__BackingField = value;
        }
    }

    [Token(Token = "0x6008372")]
    [Address(RVA = "0x235F310", Offset = "0x235DD10", VA = "0x18235F310")]
    public HealthEffectSpecification CutPiece(float piece)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008372 token=0x6008372 RVA=0x235F310");
    }

    [Token(Token = "0x6008373")]
    [Address(RVA = "0x235F3A0", Offset = "0x235DDA0", VA = "0x18235F3A0", Slot = "6")]
    public string GetStringValue(string postfix = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008373 token=0x6008373 RVA=0x235F3A0");
    }

    [Token(Token = "0x6008374")]
    [Address(RVA = "0x235F720", Offset = "0x235E120", VA = "0x18235F720", Slot = "7")]
    public string GetFullStringValue(string displayName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008374 token=0x6008374 RVA=0x235F720");
    }

    [Token(Token = "0x6008375")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HealthEffectSpecification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008375 token=0x6008375 RVA=0x6C2000");
    }
}
