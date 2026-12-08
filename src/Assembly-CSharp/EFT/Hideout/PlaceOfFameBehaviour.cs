// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using ChatShared;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x20025B9")]
public class PlaceOfFameBehaviour : AreaBehaviour, ITooltipHideoutArea
{
    [Serializable]
    [Token(Token = "0x20025BA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D3FD")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D3FE")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Bonus, bool> _003C_003E9__10_0;

        [Token(Token = "0x400D3FF")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Item, bool> _003C_003E9__11_0;

        [Token(Token = "0x400D400")]
        [FieldOffset(Offset = "0x18")]
        public static Func<Item, DogtagComponent> _003C_003E9__11_1;

        [Token(Token = "0x600ED5A")]
        [Address(RVA = "0xD55A70", Offset = "0xD54470", VA = "0x180D55A70")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED5A token=0x600ED5A RVA=0xD55A70");
        }

        [Token(Token = "0x600ED5B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED5B token=0x600ED5B RVA=0x6C2000");
        }

        [Token(Token = "0x600ED5C")]
        [Address(RVA = "0xD55B10", Offset = "0xD54510", VA = "0x180D55B10")]
        internal bool _003CConfigureBonusesCustom_003Eb__10_0(Bonus bonus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED5C token=0x600ED5C RVA=0xD55B10");
        }

        [Token(Token = "0x600ED5D")]
        [Address(RVA = "0xD55B60", Offset = "0xD54560", VA = "0x180D55B60")]
        internal bool _003CCalculateExpBonus_003Eb__11_0(Item i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED5D token=0x600ED5D RVA=0xD55B60");
        }

        [Token(Token = "0x600ED5E")]
        [Address(RVA = "0xD55BB0", Offset = "0xD545B0", VA = "0x180D55BB0")]
        internal DogtagComponent _003CCalculateExpBonus_003Eb__11_1(Item dogtagItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED5E token=0x600ED5E RVA=0xD55BB0");
        }
    }

    [Token(Token = "0x20025BB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x400D401")]
        [FieldOffset(Offset = "0x10")]
        public DogtagComponent dogtag;

        [Token(Token = "0x600ED5F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED5F token=0x600ED5F RVA=0x6C2000");
        }

        [Token(Token = "0x600ED60")]
        [Address(RVA = "0xD55C00", Offset = "0xD54600", VA = "0x180D55C00")]
        internal bool _003CCalculateExpBonus_003Eb__2(UpdatableChatMember f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED60 token=0x600ED60 RVA=0xD55C00");
        }
    }

    [Token(Token = "0x400D3F9")]
    [FieldOffset(Offset = "0x68")]
    private CompoundItem _stash;

    [Token(Token = "0x400D3FA")]
    [FieldOffset(Offset = "0x70")]
    private double _calculatedExpBonus;

    [Token(Token = "0x400D3FB")]
    [FieldOffset(Offset = "0x78")]
    private int _playerMaxLevel;

    [Token(Token = "0x400D3FC")]
    [FieldOffset(Offset = "0x7C")]
    private float _expForLevelOneDogtag;

    [Token(Token = "0x600ED4F")]
    [Address(RVA = "0xD546F0", Offset = "0xD530F0", VA = "0x180D546F0", Slot = "12")]
    protected override void Init(AreaData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED4F token=0x600ED4F RVA=0xD546F0");
    }

    [Token(Token = "0x600ED50")]
    [Address(RVA = "0xD54990", Offset = "0xD53390", VA = "0x180D54990", Slot = "11")]
    public override void ReleaseSubscriptions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED50 token=0x600ED50 RVA=0xD54990");
    }

    [Token(Token = "0x600ED51")]
    [Address(RVA = "0xD54A90", Offset = "0xD53490", VA = "0x180D54A90")]
    private void OnItemRemoved(RemoveItemEventArgs removeInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED51 token=0x600ED51 RVA=0xD54A90");
    }

    [Token(Token = "0x600ED52")]
    [Address(RVA = "0xD54A90", Offset = "0xD53490", VA = "0x180D54A90")]
    private void OnItemAdded(AddItemEventArgs addInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED52 token=0x600ED52 RVA=0xD54A90");
    }

    [Token(Token = "0x600ED53")]
    [Address(RVA = "0xD54AD0", Offset = "0xD534D0", VA = "0x180D54AD0")]
    private void TryReCalculateBonuses(Item item, IContainer itemContainer, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED53 token=0x600ED53 RVA=0xD54AD0");
    }

    [Token(Token = "0x600ED54")]
    [Address(RVA = "0xD54C20", Offset = "0xD53620", VA = "0x180D54C20")]
    private bool IsContainerOfItemIsLocalStash(IContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED54 token=0x600ED54 RVA=0xD54C20");
    }

    [Token(Token = "0x600ED55")]
    [Address(RVA = "0xD54D00", Offset = "0xD53700", VA = "0x180D54D00", Slot = "9")]
    public override void ConfigureBonusesCustom(ref RelatedBonuses relatedBonuses, ELevelType levelType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED55 token=0x600ED55 RVA=0xD54D00");
    }

    [Token(Token = "0x600ED56")]
    [Address(RVA = "0xD54EF0", Offset = "0xD538F0", VA = "0x180D54EF0")]
    private void CalculateExpBonus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED56 token=0x600ED56 RVA=0xD54EF0");
    }

    [Token(Token = "0x600ED57")]
    [Address(RVA = "0xD55810", Offset = "0xD54210", VA = "0x180D55810", Slot = "14")]
    public bool TryGetTooltipText(out string tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED57 token=0x600ED57 RVA=0xD55810");
    }

    [Token(Token = "0x600ED58")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PlaceOfFameBehaviour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED58 token=0x600ED58 RVA=0x6C2000");
    }

    [Token(Token = "0x600ED59")]
    [Address(RVA = "0xD55A30", Offset = "0xD54430", VA = "0x180D55A30")]
    [CompilerGenerated]
    private bool _003CIsContainerOfItemIsLocalStash_003Eb__9_0(Item parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED59 token=0x600ED59 RVA=0xD55A30");
    }
}
