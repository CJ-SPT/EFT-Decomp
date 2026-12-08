// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C44")]
public sealed class DamageStats
{
    [Token(Token = "0x2001C45")]
    public enum EDamageResult
    {
        [Token(Token = "0x400A52C")]
        [JsonEnumName("None")]
        None,

        [Token(Token = "0x400A52D")]
        [JsonEnumName("Regular")]
        Regular,

        [Token(Token = "0x400A52E")]
        [JsonEnumName("Lethal")]
        Lethal,
    }

    [Token(Token = "0x400A525")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float Amount__BackingField;

    [Token(Token = "0x400A526")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    public readonly EDamageType Type;

    [Token(Token = "0x400A527")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public readonly string SourceId;

    [Token(Token = "0x400A528")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public readonly EBodyPart? OverDamageFrom;

    [Token(Token = "0x400A529")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public readonly bool Blunt;

    [Token(Token = "0x400A52A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float ImpactsCount__BackingField;

    [Token(Token = "0x17001C13")]
    public float Amount
    {
        [Token(Token = "0x600BB48")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BB48 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Amount__BackingField;
        }
        [Token(Token = "0x600BB49")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600BB49 nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Amount__BackingField = value;
        }
    }

    [Token(Token = "0x17001C14")]
    public float ImpactsCount
    {
        [Token(Token = "0x600BB4A")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BB4A nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ImpactsCount__BackingField;
        }
        [Token(Token = "0x600BB4B")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600BB4B nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ImpactsCount__BackingField = value;
        }
    }

    [Token(Token = "0x600BB4C")]
    [Address(RVA = "0x8E9220", Offset = "0x8E7C20", VA = "0x1808E9220")]
    public DamageStats(DamageStatsDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB4C token=0x600BB4C RVA=0x8E9220");
    }

    [Token(Token = "0x600BB4D")]
    [Address(RVA = "0x8E92C0", Offset = "0x8E7CC0", VA = "0x1808E92C0")]
    public DamageStats(
        EDamageType type,
        float amount,
        EBodyPart? overDamageFrom,
        [Optional] [DefaultParameterValue(false)] bool blunt,
        [Optional] string sourceId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB4D token=0x600BB4D RVA=0x8E92C0");
    }

    [Token(Token = "0x600BB4E")]
    [Address(RVA = "0x8E9340", Offset = "0x8E7D40", VA = "0x1808E9340")]
    public bool IsEqual(DamageStats damageStats, bool compareShots = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB4E token=0x600BB4E RVA=0x8E9340");
    }

    [Token(Token = "0x600BB4F")]
    [Address(RVA = "0x8E9440", Offset = "0x8E7E40", VA = "0x1808E9440")]
    public void Add(DamageStats damage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB4F token=0x600BB4F RVA=0x8E9440");
    }

    [Token(Token = "0x600BB50")]
    [Address(RVA = "0x8E9480", Offset = "0x8E7E80", VA = "0x1808E9480")]
    public void Remove(float amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB50 token=0x600BB50 RVA=0x8E9480");
    }

    [Token(Token = "0x600BB51")]
    [Address(RVA = "0x8E9490", Offset = "0x8E7E90", VA = "0x1808E9490", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB51 token=0x600BB51 RVA=0x8E9490");
    }

    [Token(Token = "0x600BB52")]
    [Address(RVA = "0x8E9780", Offset = "0x8E8180", VA = "0x1808E9780")]
    public DamageStats Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB52 token=0x600BB52 RVA=0x8E9780");
    }
}
