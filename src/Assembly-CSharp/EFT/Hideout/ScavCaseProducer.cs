// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Communications;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x200258D")]
public sealed class ScavCaseProducer : ItemsProducerBase
{
    [Token(Token = "0x400D374")]
    [FieldOffset(Offset = "0xE8")]
    private float _discount;

    [Token(Token = "0x400D375")]
    [FieldOffset(Offset = "0xF0")]
    private readonly Item[] _emptyArray;

    [Token(Token = "0x400D376")]
    [FieldOffset(Offset = "0xF8")]
    private readonly Profile.FenceTraderInfo _fenceTraderInfo;

    [Token(Token = "0x400D377")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private ScavProductVariation CompleteItemsCountVariation__BackingField;

    [Token(Token = "0x17002221")]
    public ScavProductVariation CompleteItemsCountVariation
    {
        [Token(Token = "0x600EC4E")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC4E token=0x600EC4E RVA=0x723010"); }
        [Token(Token = "0x600EC4F")]
        [Address(RVA = "0xD47580", Offset = "0xD45F80", VA = "0x180D47580")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC4F token=0x600EC4F RVA=0xD47580"); }
    }

    [Token(Token = "0x17002222")]
    public override EHideoutNotificationType NotificationType
    {
        [Token(Token = "0x600EC50")]
        [Address(RVA = "0xD47590", Offset = "0xD45F90", VA = "0x180D47590", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC50 token=0x600EC50 RVA=0xD47590"); }
    }

    [Token(Token = "0x17002223")]
    public override float ReductionCoefficient
    {
        [Token(Token = "0x600EC51")]
        [Address(RVA = "0xD475A0", Offset = "0xD45FA0", VA = "0x180D475A0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC51 token=0x600EC51 RVA=0xD475A0"); }
    }

    [Token(Token = "0x17002224")]
    public override bool CanStart
    {
        [Token(Token = "0x600EC52")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "13")]
        get
        {
            // Reimplemented token=0x0600EC52 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
        [Token(Token = "0x600EC53")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC53 token=0x600EC53 RVA=0x6C2000"); }
    }

    [Token(Token = "0x600EC54")]
    [Address(RVA = "0xD475E0", Offset = "0xD45FE0", VA = "0x180D475E0")]
    public ScavCaseProducer(Profile.FenceTraderInfo fenceTraderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC54 token=0x600EC54 RVA=0xD475E0");
    }

    [Token(Token = "0x600EC55")]
    [Address(RVA = "0xD47700", Offset = "0xD46100", VA = "0x180D47700", Slot = "22")]
    protected override void InitDetails(AreaData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC55 token=0x600EC55 RVA=0xD47700");
    }

    [Token(Token = "0x600EC56")]
    [Address(RVA = "0xD47760", Offset = "0xD46160", VA = "0x180D47760", Slot = "17")]
    protected override void InitProduction(List<ProductionData> productions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC56 token=0x600EC56 RVA=0xD47760");
    }

    [Token(Token = "0x600EC57")]
    [Address(RVA = "0xD47AC0", Offset = "0xD464C0", VA = "0x180D47AC0", Slot = "25")]
    protected override void ApplySkillsAndBuffsOnInit(SkillManager skillManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC57 token=0x600EC57 RVA=0xD47AC0");
    }

    [Token(Token = "0x600EC58")]
    [Address(RVA = "0xD47C30", Offset = "0xD46630", VA = "0x180D47C30")]
    private void SetExtraAvailableProductions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC58 token=0x600EC58 RVA=0xD47C30");
    }

    [Token(Token = "0x600EC59")]
    [Address(RVA = "0xD47CC0", Offset = "0xD466C0", VA = "0x180D47CC0", Slot = "23")]
    public override void InitAreaDataEarly(AreaData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC59 token=0x600EC59 RVA=0xD47CC0");
    }

    [Token(Token = "0x600EC5A")]
    [Address(RVA = "0xD47CF0", Offset = "0xD466F0", VA = "0x180D47CF0")]
    public void UpdateScavCaseDiscount(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC5A token=0x600EC5A RVA=0xD47CF0");
    }

    [Token(Token = "0x600EC5B")]
    [Address(RVA = "0xD48000", Offset = "0xD46A00", VA = "0x180D48000", Slot = "29")]
    protected override Item CreateCompleteItem(BaseHideoutScheme scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC5B token=0x600EC5B RVA=0xD48000");
    }

    [Token(Token = "0x600EC5C")]
    [Address(RVA = "0xD480D0", Offset = "0xD46AD0", VA = "0x180D480D0", Slot = "21")]
    public override void GetItems(string schemeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC5C token=0x600EC5C RVA=0xD480D0");
    }
}
