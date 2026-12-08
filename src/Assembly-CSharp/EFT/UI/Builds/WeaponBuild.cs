// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT.UI.Builds;

[Token(Token = "0x20040B0")]
public sealed class WeaponBuild
{
    [Token(Token = "0x40150AD")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MongoID Id__BackingField;

    [Token(Token = "0x40150AE")]
    [FieldOffset(Offset = "0x28")]
    public readonly string ItemIconName;

    [Token(Token = "0x40150AF")]
    [FieldOffset(Offset = "0x30")]
    public readonly string HandbookName;

    [Token(Token = "0x40150B0")]
    [FieldOffset(Offset = "0x38")]
    public readonly bool FromPreset;

    [Token(Token = "0x40150B1")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Item Item__BackingField;

    [Token(Token = "0x17003D9B")]
    public MongoID Id
    {
        [Token(Token = "0x6018ADC")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ADC token=0x6018ADC RVA=0x7FA000"); }
        [Token(Token = "0x6018ADD")]
        [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ADD token=0x6018ADD RVA=0x7FA020"); }
    }

    [Token(Token = "0x17003D9C")]
    public Item Item
    {
        [Token(Token = "0x6018ADE")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018ADE nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item__BackingField;
        }
        [Token(Token = "0x6018ADF")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018ADF token=0x6018ADF RVA=0x7397B0"); }
    }

    [Token(Token = "0x6018AE0")]
    [Address(RVA = "0x1981DF0", Offset = "0x19807F0", VA = "0x181981DF0")]
    public WeaponBuild(MongoID id, string itemIconName, string handbookName, Item item, bool fromPreset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AE0 token=0x6018AE0 RVA=0x1981DF0");
    }

    [Token(Token = "0x6018AE1")]
    [Address(RVA = "0x1981EE0", Offset = "0x19808E0", VA = "0x181981EE0")]
    [JsonConstructor]
    private WeaponBuild(
        [JsonProperty("Id")] MongoID id,
        [JsonProperty("Name")] string name,
        [JsonProperty("Root")] MongoID rootItem,
        [JsonProperty("Items")] FlatItem[] items
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AE1 token=0x6018AE1 RVA=0x1981EE0");
    }

    [Token(Token = "0x6018AE2")]
    [Address(RVA = "0x19820C0", Offset = "0x1980AC0", VA = "0x1819820C0")]
    private WeaponBuild(MongoID id, string itemIconName, string handbookName, bool fromPreset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AE2 token=0x6018AE2 RVA=0x19820C0");
    }

    [Token(Token = "0x6018AE3")]
    [Address(RVA = "0x19821E0", Offset = "0x1980BE0", VA = "0x1819821E0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018AE3 token=0x6018AE3 RVA=0x19821E0");
    }
}
