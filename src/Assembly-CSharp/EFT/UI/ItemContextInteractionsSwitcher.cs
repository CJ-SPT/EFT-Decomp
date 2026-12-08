// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Repairing;
using EFT.UI.Insurance;
using EFT.UI.Ragfair;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20038B9")]
public sealed class ItemContextInteractionsSwitcher
{
    [Serializable]
    [Token(Token = "0x20038BA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012400")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012401")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ItemEventArgs, bool> _003C_003E9__54_0;

        [Token(Token = "0x4012402")]
        [FieldOffset(Offset = "0x10")]
        public static Func<RepairableComponent, Item> _003C_003E9__64_0;

        [Token(Token = "0x4012403")]
        [FieldOffset(Offset = "0x18")]
        public static Func<Slot, bool> _003C_003E9__64_1;

        [Token(Token = "0x6015B77")]
        [Address(RVA = "0x153AA40", Offset = "0x1539440", VA = "0x18153AA40")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B77 token=0x6015B77 RVA=0x153AA40");
        }

        [Token(Token = "0x6015B78")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B78 token=0x6015B78 RVA=0x6C2000");
        }

        [Token(Token = "0x6015B79")]
        [Address(RVA = "0x153AAE0", Offset = "0x15394E0", VA = "0x18153AAE0")]
        internal bool _003Cget_IsBeingExamined_003Eb__54_0(ItemEventArgs eventArgs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B79 token=0x6015B79 RVA=0x153AAE0");
        }

        [Token(Token = "0x6015B7A")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal Item _003CIsInteractive_003Eb__64_0(RepairableComponent repairable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B7A token=0x6015B7A RVA=0x9381A0");
        }

        [Token(Token = "0x6015B7B")]
        [Address(RVA = "0x7E4910", Offset = "0x7E3310", VA = "0x1807E4910")]
        internal bool _003CIsInteractive_003Eb__64_1(Slot camora)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B7B token=0x6015B7B RVA=0x7E4910");
        }
    }

    [Token(Token = "0x40123F5")]
    [FieldOffset(Offset = "0x10")]
    private ItemContext _itemContext;

    [Token(Token = "0x40123F6")]
    [FieldOffset(Offset = "0x18")]
    private Item _item;

    [Token(Token = "0x40123F7")]
    [FieldOffset(Offset = "0x20")]
    private readonly ItemController _itemController;

    [Token(Token = "0x40123F8")]
    [FieldOffset(Offset = "0x28")]
    private readonly IHealthController _healthController;

    [Token(Token = "0x40123F9")]
    [FieldOffset(Offset = "0x30")]
    private readonly EItemUiContextType _contextType;

    [Token(Token = "0x40123FA")]
    [FieldOffset(Offset = "0x38")]
    private readonly RepairController _repairController;

    [Token(Token = "0x40123FB")]
    [FieldOffset(Offset = "0x40")]
    private readonly InsuranceCompany _insurance;

    [Token(Token = "0x40123FC")]
    [FieldOffset(Offset = "0x48")]
    private readonly RagFair _ragfair;

    [Token(Token = "0x40123FD")]
    [FieldOffset(Offset = "0x50")]
    private readonly ItemUiContext _uiContext;

    [Token(Token = "0x40123FE")]
    [FieldOffset(Offset = "0x58")]
    private readonly InventoryEquipment _equipment;

    [Token(Token = "0x40123FF")]
    [FieldOffset(Offset = "0x60")]
    private bool _examinationRequired;

    [Token(Token = "0x17003852")]
    public bool IsOwnedByPlayer
    {
        [Token(Token = "0x6015B58")]
        [Address(RVA = "0x1536440", Offset = "0x1534E40", VA = "0x181536440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B58 token=0x6015B58 RVA=0x1536440"); }
    }

    [Token(Token = "0x17003853")]
    private bool IsQuestItem
    {
        [Token(Token = "0x6015B59")]
        [Address(RVA = "0x756AB0", Offset = "0x7554B0", VA = "0x180756AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B59 token=0x6015B59 RVA=0x756AB0"); }
    }

    [Token(Token = "0x17003854")]
    private EItemViewType CurrentViewType
    {
        [Token(Token = "0x6015B5A")]
        [Address(RVA = "0xA84480", Offset = "0xA82E80", VA = "0x180A84480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B5A token=0x6015B5A RVA=0xA84480"); }
    }

    [Token(Token = "0x17003855")]
    private bool Gameplay
    {
        [Token(Token = "0x6015B5B")]
        [Address(RVA = "0x1536470", Offset = "0x1534E70", VA = "0x181536470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B5B token=0x6015B5B RVA=0x1536470"); }
    }

    [Token(Token = "0x17003856")]
    private bool Examined
    {
        [Token(Token = "0x6015B5C")]
        [Address(RVA = "0x15364B0", Offset = "0x1534EB0", VA = "0x1815364B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B5C token=0x6015B5C RVA=0x15364B0"); }
    }

    [Token(Token = "0x17003857")]
    private bool Equipped
    {
        [Token(Token = "0x6015B5D")]
        [Address(RVA = "0x15364F0", Offset = "0x1534EF0", VA = "0x1815364F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B5D token=0x6015B5D RVA=0x15364F0"); }
    }

    [Token(Token = "0x17003858")]
    private bool BadContextType
    {
        [Token(Token = "0x6015B5E")]
        [Address(RVA = "0x1536590", Offset = "0x1534F90", VA = "0x181536590")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B5E token=0x6015B5E RVA=0x1536590"); }
    }

    [Token(Token = "0x17003859")]
    private bool RagFairAvailable
    {
        [Token(Token = "0x6015B5F")]
        [Address(RVA = "0x15365B0", Offset = "0x1534FB0", VA = "0x1815365B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B5F token=0x6015B5F RVA=0x15365B0"); }
    }

    [Token(Token = "0x1700385A")]
    private FoldableComponent Foldable
    {
        [Token(Token = "0x6015B60")]
        [Address(RVA = "0x1536670", Offset = "0x1535070", VA = "0x181536670")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B60 token=0x6015B60 RVA=0x1536670"); }
    }

    [Token(Token = "0x1700385B")]
    private RecodableComponent Recodable
    {
        [Token(Token = "0x6015B61")]
        [Address(RVA = "0x15366E0", Offset = "0x15350E0", VA = "0x1815366E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B61 token=0x6015B61 RVA=0x15366E0"); }
    }

    [Token(Token = "0x1700385C")]
    private Weapon Weapon
    {
        [Token(Token = "0x6015B62")]
        [Address(RVA = "0x1536750", Offset = "0x1535150", VA = "0x181536750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B62 token=0x6015B62 RVA=0x1536750"); }
    }

    [Token(Token = "0x1700385D")]
    private bool MagazineIsEmpty
    {
        [Token(Token = "0x6015B63")]
        [Address(RVA = "0x15367D0", Offset = "0x15351D0", VA = "0x1815367D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B63 token=0x6015B63 RVA=0x15367D0"); }
    }

    [Token(Token = "0x1700385E")]
    private bool InternalMag
    {
        [Token(Token = "0x6015B64")]
        [Address(RVA = "0x1536810", Offset = "0x1535210", VA = "0x181536810")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B64 token=0x6015B64 RVA=0x1536810"); }
    }

    [Token(Token = "0x1700385F")]
    private IItemOwner Owner
    {
        [Token(Token = "0x6015B65")]
        [Address(RVA = "0x1536840", Offset = "0x1535240", VA = "0x181536840")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B65 token=0x6015B65 RVA=0x1536840"); }
    }

    [Token(Token = "0x17003860")]
    private TogglableComponent Togglable
    {
        [Token(Token = "0x6015B66")]
        [Address(RVA = "0x1536870", Offset = "0x1535270", VA = "0x181536870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B66 token=0x6015B66 RVA=0x1536870"); }
    }

    [Token(Token = "0x17003861")]
    private bool CanToggle
    {
        [Token(Token = "0x6015B67")]
        [Address(RVA = "0x15368E0", Offset = "0x15352E0", VA = "0x1815368E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B67 token=0x6015B67 RVA=0x15368E0"); }
    }

    [Token(Token = "0x17003862")]
    private bool HasOwner
    {
        [Token(Token = "0x6015B68")]
        [Address(RVA = "0x15369D0", Offset = "0x15353D0", VA = "0x1815369D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B68 token=0x6015B68 RVA=0x15369D0"); }
    }

    [Token(Token = "0x17003863")]
    private Item Parent
    {
        [Token(Token = "0x6015B69")]
        [Address(RVA = "0x1536A00", Offset = "0x1535400", VA = "0x181536A00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B69 token=0x6015B69 RVA=0x1536A00"); }
    }

    [Token(Token = "0x17003864")]
    private bool ModInstalled
    {
        [Token(Token = "0x6015B6A")]
        [Address(RVA = "0x1536A70", Offset = "0x1535470", VA = "0x181536A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B6A token=0x6015B6A RVA=0x1536A70"); }
    }

    [Token(Token = "0x17003865")]
    private bool HealAvailable
    {
        [Token(Token = "0x6015B6B")]
        [Address(RVA = "0x1536B00", Offset = "0x1535500", VA = "0x181536B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B6B token=0x6015B6B RVA=0x1536B00"); }
    }

    [Token(Token = "0x17003866")]
    private bool UseAvailable
    {
        [Token(Token = "0x6015B6C")]
        [Address(RVA = "0x8BC6D0", Offset = "0x8BB0D0", VA = "0x1808BC6D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B6C token=0x6015B6C RVA=0x8BC6D0"); }
    }

    [Token(Token = "0x17003867")]
    private bool IsBeingExamined
    {
        [Token(Token = "0x6015B6D")]
        [Address(RVA = "0x1536B50", Offset = "0x1535550", VA = "0x181536B50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B6D token=0x6015B6D RVA=0x1536B50"); }
    }

    [Token(Token = "0x17003868")]
    private bool PlayerBusy
    {
        [Token(Token = "0x6015B6E")]
        [Address(RVA = "0x1536CE0", Offset = "0x15356E0", VA = "0x181536CE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B6E token=0x6015B6E RVA=0x1536CE0"); }
    }

    [Token(Token = "0x17003869")]
    private bool IsBlockInteractionsForItem
    {
        [Token(Token = "0x6015B6F")]
        [Address(RVA = "0x1536D00", Offset = "0x1535700", VA = "0x181536D00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B6F token=0x6015B6F RVA=0x1536D00"); }
    }

    [Token(Token = "0x6015B70")]
    [Address(RVA = "0x1536D30", Offset = "0x1535730", VA = "0x181536D30")]
    public ItemContextInteractionsSwitcher(
        ItemController itemController,
        IHealthController healthController,
        InsuranceCompany insurance,
        RepairController repairController,
        RagFair ragfair,
        ItemUiContext uiContext,
        InventoryEquipment equipment
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B70 token=0x6015B70 RVA=0x1536D30");
    }

    [Token(Token = "0x6015B71")]
    [Address(RVA = "0x1536FB0", Offset = "0x15359B0", VA = "0x181536FB0")]
    public ItemContextInteractionsSwitcher Init(ItemContext itemContext, bool examinationRequired)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B71 token=0x6015B71 RVA=0x1536FB0");
    }

    [Token(Token = "0x6015B72")]
    [Address(RVA = "0x1537150", Offset = "0x1535B50", VA = "0x181537150")]
    private bool CanLoadAmmoFromMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B72 token=0x6015B72 RVA=0x1537150");
    }

    [Token(Token = "0x6015B73")]
    [Address(RVA = "0x1537370", Offset = "0x1535D70", VA = "0x181537370")]
    private bool CanRepair(RepairItemContext repairItemContext, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B73 token=0x6015B73 RVA=0x1537370");
    }

    [Token(Token = "0x6015B74")]
    [Address(RVA = "0x1537540", Offset = "0x1535F40", VA = "0x181537540")]
    public bool IsActive(EItemInfoButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B74 token=0x6015B74 RVA=0x1537540");
    }

    [Token(Token = "0x6015B75")]
    [Address(RVA = "0x15384E0", Offset = "0x1536EE0", VA = "0x1815384E0")]
    public IResult IsInteractive(EItemInfoButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B75 token=0x6015B75 RVA=0x15384E0");
    }

    [Token(Token = "0x6015B76")]
    [Address(RVA = "0x153A7E0", Offset = "0x15391E0", VA = "0x18153A7E0")]
    private bool CanModifyItem(out FailedResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B76 token=0x6015B76 RVA=0x153A7E0");
    }
}
