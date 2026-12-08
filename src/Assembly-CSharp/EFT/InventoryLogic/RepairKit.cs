// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F27")]
public class RepairKit : SpecItem
{
    [Token(Token = "0x400F92F")]
    [FieldOffset(Offset = "0x78")]
    [JsonProperty("RepairKit")]
    [Component]
    public readonly RepairKitComponent RepairKitComponent;

    [Token(Token = "0x400F930")]
    [FieldOffset(Offset = "0x80")]
    private RepairKitTemplate _template;

    [Token(Token = "0x17002DCC")]
    public int MaxRepairResource
    {
        [Token(Token = "0x601211E")]
        [Address(RVA = "0x10ED2B0", Offset = "0x10EBCB0", VA = "0x1810ED2B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601211E token=0x601211E RVA=0x10ED2B0"); }
    }

    [Token(Token = "0x17002DCD")]
    public MongoID[] TargetItemFilter
    {
        [Token(Token = "0x601211F")]
        [Address(RVA = "0x10ED2E0", Offset = "0x10EBCE0", VA = "0x1810ED2E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601211F token=0x601211F RVA=0x10ED2E0"); }
    }

    [Token(Token = "0x17002DCE")]
    public float RepairQuality
    {
        [Token(Token = "0x6012120")]
        [Address(RVA = "0x10ED310", Offset = "0x10EBD10", VA = "0x1810ED310")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012120 token=0x6012120 RVA=0x10ED310"); }
    }

    [Token(Token = "0x17002DCF")]
    public float Resource
    {
        [Token(Token = "0x6012121")]
        [Address(RVA = "0x10ED340", Offset = "0x10EBD40", VA = "0x1810ED340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012121 token=0x6012121 RVA=0x10ED340"); }
    }

    [Token(Token = "0x17002DD0")]
    public RepairKitTemplate RepairKitTemplate
    {
        [Token(Token = "0x6012122")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get
        {
            // Reimplemented token=0x06012122 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._template;
        }
    }

    [Token(Token = "0x17002DD1")]
    public ERepairStrategyType[] RepairStrategyTypes
    {
        [Token(Token = "0x6012123")]
        [Address(RVA = "0x10EBF20", Offset = "0x10EA920", VA = "0x1810EBF20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012123 token=0x6012123 RVA=0x10EBF20"); }
    }

    [Token(Token = "0x6012124")]
    [Address(RVA = "0x10ED360", Offset = "0x10EBD60", VA = "0x1810ED360")]
    public RepairKit(string id, RepairKitTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012124 token=0x6012124 RVA=0x10ED360");
    }

    [Token(Token = "0x6012125")]
    [Address(RVA = "0x10ED700", Offset = "0x10EC100", VA = "0x1810ED700", Slot = "26")]
    public override bool Compare(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012125 token=0x6012125 RVA=0x10ED700");
    }

    [Token(Token = "0x6012126")]
    [Address(RVA = "0x10ED790", Offset = "0x10EC190", VA = "0x1810ED790")]
    public bool CompareType(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012126 token=0x6012126 RVA=0x10ED790");
    }

    [Token(Token = "0x6012127")]
    [Address(RVA = "0x10ED850", Offset = "0x10EC250", VA = "0x1810ED850")]
    public bool CanRepair(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012127 token=0x6012127 RVA=0x10ED850");
    }
}
