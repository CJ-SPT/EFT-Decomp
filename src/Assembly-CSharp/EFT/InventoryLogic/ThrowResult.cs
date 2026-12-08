// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003097")]
public sealed class ThrowResult : ISyncOperation, IRollable, IItemOperationResult, IOperationResult, IPossibleDestroyResult
{
    [Token(Token = "0x400FE72")]
    [FieldOffset(Offset = "0x10")]
    private readonly DiscardResult _discardResult;

    [Token(Token = "0x400FE73")]
    [FieldOffset(Offset = "0x18")]
    private readonly IDestroyResult _destroyResult;

    [Token(Token = "0x400FE74")]
    [FieldOffset(Offset = "0x20")]
    private readonly ItemController _itemController;

    [Token(Token = "0x17002FA9")]
    public Item Item
    {
        [Token(Token = "0x6012900")]
        [Address(RVA = "0x1166210", Offset = "0x1164C10", VA = "0x181166210", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012900 token=0x6012900 RVA=0x1166210"); }
    }

    [Token(Token = "0x17002FAA")]
    public ItemAddress From
    {
        [Token(Token = "0x6012901")]
        [Address(RVA = "0x1166240", Offset = "0x1164C40", VA = "0x181166240", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012901 token=0x6012901 RVA=0x1166240"); }
    }

    [Token(Token = "0x17002FAB")]
    public bool DestroysMainItem
    {
        [Token(Token = "0x6012902")]
        [Address(RVA = "0x1166270", Offset = "0x1164C70", VA = "0x181166270", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012902 token=0x6012902 RVA=0x1166270"); }
    }

    [Token(Token = "0x17002FAC")]
    private Item EFT_002EInventoryLogic_002EIItemOperationResult_002EResultItem
    {
        [Token(Token = "0x6012903")]
        [Address(RVA = "0x1166210", Offset = "0x1164C10", VA = "0x181166210", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012903 token=0x6012903 RVA=0x1166210"); }
    }

    [Token(Token = "0x17002FAD")]
    private ItemAddress EFT_002EInventoryLogic_002EIPossibleDestroyResult_002ETo
    {
        [Token(Token = "0x6012904")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "12")]
        get
        {
            // Reimplemented token=0x06012904 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17002FAE")]
    private bool EFT_002EInventoryLogic_002EIPossibleDestroyResult_002EItemsDestroyRequired
    {
        [Token(Token = "0x6012905")]
        [Address(RVA = "0x11662C0", Offset = "0x1164CC0", VA = "0x1811662C0", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012905 token=0x6012905 RVA=0x11662C0"); }
    }

    [Token(Token = "0x17002FAF")]
    public IEnumerable<ItemsCount> ItemsToDestroy
    {
        [Token(Token = "0x6012906")]
        [Address(RVA = "0x1166310", Offset = "0x1164D10", VA = "0x181166310", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012906 token=0x6012906 RVA=0x1166310"); }
    }

    [Token(Token = "0x6012907")]
    [Address(RVA = "0x8E6B80", Offset = "0x8E5580", VA = "0x1808E6B80")]
    public ThrowResult(DiscardResult discardResult, IDestroyResult destroyResult, ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012907 token=0x6012907 RVA=0x8E6B80");
    }

    [Token(Token = "0x6012908")]
    [Address(RVA = "0x1166360", Offset = "0x1164D60", VA = "0x181166360", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012908 token=0x6012908 RVA=0x1166360");
    }

    [Token(Token = "0x6012909")]
    [Address(RVA = "0x11664C0", Offset = "0x1164EC0", VA = "0x1811664C0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012909 token=0x6012909 RVA=0x11664C0");
    }

    [Token(Token = "0x601290A")]
    [Address(RVA = "0x1166570", Offset = "0x1164F70", VA = "0x181166570", Slot = "9")]
    public void RaiseEvents(IItemOwner itemController, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601290A token=0x601290A RVA=0x1166570");
    }

    [Token(Token = "0x601290B")]
    [Address(RVA = "0x11665F0", Offset = "0x1164FF0", VA = "0x1811665F0", Slot = "10")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601290B token=0x601290B RVA=0x11665F0");
    }
}
