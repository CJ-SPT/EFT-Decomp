// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x200266B")]
public class ItemRequirement : Requirement, IExchangeRequirement
{
    [Token(Token = "0x400D74A")]
    [FieldOffset(Offset = "0x38")]
    private int _notEmptyCompoundItems;

    [Token(Token = "0x400D74B")]
    [FieldOffset(Offset = "0x40")]
    private Item _item;

    [Token(Token = "0x400D74C")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private string TemplateId__BackingField;

    [Token(Token = "0x400D74D")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private bool IsSpawnedInSession__BackingField;

    [Token(Token = "0x400D74E")]
    [FieldOffset(Offset = "0x51")]
    [CompilerGenerated]
    private bool OnlyFunctional__BackingField;

    [Token(Token = "0x400D74F")]
    [FieldOffset(Offset = "0x52")]
    [CompilerGenerated]
    private bool IsEncoded__BackingField;

    [Token(Token = "0x400D750")]
    [FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private int UserItemsCount__BackingField;

    [Token(Token = "0x400D751")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private int IntCount__BackingField;

    [Token(Token = "0x400D752")]
    [FieldOffset(Offset = "0x5C")]
    private int _baseCount;

    [Token(Token = "0x170022E8")]
    public override ERequirementType Type
    {
        [Token(Token = "0x600F0BA")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0BA token=0x600F0BA RVA=0xB5B000"); }
    }

    [Token(Token = "0x170022E9")]
    [JsonProperty("templateId")]
    public string TemplateId
    {
        [Token(Token = "0x600F0BB")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F0BB nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TemplateId__BackingField;
        }
        [Token(Token = "0x600F0BC")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0BC token=0x600F0BC RVA=0x718790"); }
    }

    [Token(Token = "0x170022EA")]
    [JsonProperty("count")]
    public int BaseCount
    {
        [Token(Token = "0x600F0BD")]
        [Address(RVA = "0x702D00", Offset = "0x701700", VA = "0x180702D00")]
        get
        {
            // Reimplemented token=0x0600F0BD nativeRVA=0x702D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._baseCount;
        }
        [Token(Token = "0x600F0BE")]
        [Address(RVA = "0xDBE2E0", Offset = "0xDBCCE0", VA = "0x180DBE2E0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0BE token=0x600F0BE RVA=0xDBE2E0"); }
    }

    [Token(Token = "0x170022EB")]
    public double PreciseCount
    {
        [Token(Token = "0x600F0BF")]
        [Address(RVA = "0xDBE2F0", Offset = "0xDBCCF0", VA = "0x180DBE2F0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0BF token=0x600F0BF RVA=0xDBE2F0"); }
    }

    [Token(Token = "0x170022EC")]
    [JsonProperty("isSpawnedInSession")]
    public bool IsSpawnedInSession
    {
        [Token(Token = "0x600F0C0")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F0C0 nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsSpawnedInSession__BackingField;
        }
        [Token(Token = "0x600F0C1")]
        [Address(RVA = "0x718800", Offset = "0x717200", VA = "0x180718800")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F0C1 nativeRVA=0x718800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsSpawnedInSession__BackingField = value;
        }
    }

    [Token(Token = "0x170022ED")]
    [JsonProperty("isFunctional")]
    public bool OnlyFunctional
    {
        [Token(Token = "0x600F0C2")]
        [Address(RVA = "0x8AB160", Offset = "0x8A9B60", VA = "0x1808AB160", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F0C2 nativeRVA=0x8AB160.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OnlyFunctional__BackingField;
        }
        [Token(Token = "0x600F0C3")]
        [Address(RVA = "0xA60BF0", Offset = "0xA5F5F0", VA = "0x180A60BF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F0C3 nativeRVA=0xA60BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OnlyFunctional__BackingField = value;
        }
    }

    [Token(Token = "0x170022EE")]
    [JsonProperty("isEncoded")]
    public bool IsEncoded
    {
        [Token(Token = "0x600F0C4")]
        [Address(RVA = "0xDBE300", Offset = "0xDBCD00", VA = "0x180DBE300", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F0C4 nativeRVA=0xDBE300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsEncoded__BackingField;
        }
        [Token(Token = "0x600F0C5")]
        [Address(RVA = "0xDBE310", Offset = "0xDBCD10", VA = "0x180DBE310")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F0C5 nativeRVA=0xDBE310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsEncoded__BackingField = value;
        }
    }

    [Token(Token = "0x170022EF")]
    [JsonIgnore]
    public int UserItemsCount
    {
        [Token(Token = "0x600F0C6")]
        [Address(RVA = "0xDBE320", Offset = "0xDBCD20", VA = "0x180DBE320")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F0C6 nativeRVA=0xDBE320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UserItemsCount__BackingField;
        }
        [Token(Token = "0x600F0C7")]
        [Address(RVA = "0xDBE330", Offset = "0xDBCD30", VA = "0x180DBE330")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F0C7 nativeRVA=0xDBE330.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UserItemsCount__BackingField = value;
        }
    }

    [Token(Token = "0x170022F0")]
    [JsonIgnore]
    public int IntCount
    {
        [Token(Token = "0x600F0C8")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F0C8 nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IntCount__BackingField;
        }
        [Token(Token = "0x600F0C9")]
        [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F0C9 nativeRVA=0xCC40B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IntCount__BackingField = value;
        }
    }

    [Token(Token = "0x170022F1")]
    [JsonIgnore]
    public Item Item
    {
        [Token(Token = "0x600F0CA")]
        [Address(RVA = "0xDBE340", Offset = "0xDBCD40", VA = "0x180DBE340", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0CA token=0x600F0CA RVA=0xDBE340"); }
    }

    [Token(Token = "0x170022F2")]
    [JsonIgnore]
    public string ItemName
    {
        [Token(Token = "0x600F0CB")]
        [Address(RVA = "0xDBE4D0", Offset = "0xDBCED0", VA = "0x180DBE4D0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0CB token=0x600F0CB RVA=0xDBE4D0"); }
    }

    [Token(Token = "0x170022F3")]
    public float CountModifier
    {
        [Token(Token = "0x600F0CC")]
        [Address(RVA = "0xDBE580", Offset = "0xDBCF80", VA = "0x180DBE580")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0CC token=0x600F0CC RVA=0xDBE580"); }
    }

    [Token(Token = "0x600F0CD")]
    [Address(RVA = "0xDBE6A0", Offset = "0xDBD0A0", VA = "0x180DBE6A0")]
    public static bool IsSuitableItem(IExchangeRequirement requirement, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0CD token=0x600F0CD RVA=0xDBE6A0");
    }

    [Token(Token = "0x600F0CE")]
    [Address(RVA = "0xDBE950", Offset = "0xDBD350", VA = "0x180DBE950")]
    public bool IsSuitableItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0CE token=0x600F0CE RVA=0xDBE950");
    }

    [Token(Token = "0x600F0CF")]
    [Address(RVA = "0xDBE960", Offset = "0xDBD360", VA = "0x180DBE960")]
    public void Retest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0CF token=0x600F0CF RVA=0xDBE960");
    }

    [Token(Token = "0x600F0D0")]
    [Address(RVA = "0xDBEA40", Offset = "0xDBD440", VA = "0x180DBEA40")]
    public void Test(IEnumerable<Item> value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0D0 token=0x600F0D0 RVA=0xDBEA40");
    }

    [Token(Token = "0x600F0D1")]
    [Address(RVA = "0xDBE2C0", Offset = "0xDBCCC0", VA = "0x180DBE2C0")]
    public ItemRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0D1 token=0x600F0D1 RVA=0xDBE2C0");
    }
}
