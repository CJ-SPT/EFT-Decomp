// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI.Ragfair;

[Serializable]
[Token(Token = "0x2004015")]
public sealed class HandoverRequirement : IExchangeRequirement
{
    [Token(Token = "0x4014CA1")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Offer Offer__BackingField;

    [Token(Token = "0x4014CA2")]
    [FieldOffset(Offset = "0x18")]
    private Item _item;

    [Token(Token = "0x4014CA3")]
    [FieldOffset(Offset = "0x20")]
    public int Level;

    [Token(Token = "0x4014CA4")]
    [FieldOffset(Offset = "0x24")]
    public EDogtagExchangeSide Side;

    [Token(Token = "0x4014CA5")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly string TemplateId__BackingField;

    [Token(Token = "0x4014CA6")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly int IntCount__BackingField;

    [Token(Token = "0x4014CA7")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly double PreciseCount__BackingField;

    [Token(Token = "0x4014CA8")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly bool OnlyFunctional__BackingField;

    [Token(Token = "0x4014CA9")]
    [FieldOffset(Offset = "0x41")]
    [CompilerGenerated]
    private readonly bool IsEncoded__BackingField;

    [Token(Token = "0x4014CAA")]
    [FieldOffset(Offset = "0x42")]
    [CompilerGenerated]
    private readonly bool IsSpawnedInSession__BackingField;

    [Token(Token = "0x17003CFF")]
    public Offer Offer
    {
        [Token(Token = "0x60186E9")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        private get
        {
            // Reimplemented token=0x060186E9 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Offer__BackingField;
        }
        [Token(Token = "0x60186EA")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186EA token=0x60186EA RVA=0x700780"); }
    }

    [Token(Token = "0x17003D00")]
    public string ItemName
    {
        [Token(Token = "0x60186EB")]
        [Address(RVA = "0x19269A0", Offset = "0x19253A0", VA = "0x1819269A0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186EB token=0x60186EB RVA=0x19269A0"); }
    }

    [Token(Token = "0x17003D01")]
    public Item Item
    {
        [Token(Token = "0x60186EC")]
        [Address(RVA = "0x1926A50", Offset = "0x1925450", VA = "0x181926A50", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186EC token=0x60186EC RVA=0x1926A50"); }
    }

    [Token(Token = "0x17003D02")]
    public string TemplateId
    {
        [Token(Token = "0x60186ED")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060186ED nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TemplateId__BackingField;
        }
    }

    [Token(Token = "0x17003D03")]
    public int IntCount
    {
        [Token(Token = "0x60186EE")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060186EE nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IntCount__BackingField;
        }
    }

    [Token(Token = "0x17003D04")]
    public double PreciseCount
    {
        [Token(Token = "0x60186EF")]
        [Address(RVA = "0x829820", Offset = "0x828220", VA = "0x180829820", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060186EF nativeRVA=0x829820.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PreciseCount__BackingField;
        }
    }

    [Token(Token = "0x17003D05")]
    public bool OnlyFunctional
    {
        [Token(Token = "0x60186F0")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060186F0 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OnlyFunctional__BackingField;
        }
    }

    [Token(Token = "0x17003D06")]
    public bool IsEncoded
    {
        [Token(Token = "0x60186F1")]
        [Address(RVA = "0x8AB140", Offset = "0x8A9B40", VA = "0x1808AB140", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060186F1 nativeRVA=0x8AB140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsEncoded__BackingField;
        }
    }

    [Token(Token = "0x17003D07")]
    public bool IsSpawnedInSession
    {
        [Token(Token = "0x60186F2")]
        [Address(RVA = "0xC67430", Offset = "0xC65E30", VA = "0x180C67430", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060186F2 nativeRVA=0xC67430.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsSpawnedInSession__BackingField;
        }
    }

    [Token(Token = "0x60186F3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HandoverRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186F3 token=0x60186F3 RVA=0x6C2000");
    }

    [Token(Token = "0x60186F4")]
    [Address(RVA = "0x1926CF0", Offset = "0x19256F0", VA = "0x181926CF0")]
    public HandoverRequirement(string template, double itemCount, bool onlyFunctional, bool isEncoded = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186F4 token=0x60186F4 RVA=0x1926CF0");
    }
}
