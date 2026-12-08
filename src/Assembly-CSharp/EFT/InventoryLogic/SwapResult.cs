// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030B2")]
public sealed class SwapResult : ISyncOperation, IRollable, IPossibleDestroyResult, IOperationResult
{
    [Token(Token = "0x400FEB9")]
    [FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x400FEBA")]
    [FieldOffset(Offset = "0x18")]
    private readonly ItemAddress _from;

    [Token(Token = "0x400FEBB")]
    [FieldOffset(Offset = "0x20")]
    public readonly ItemAddress To;

    [Token(Token = "0x400FEBC")]
    [FieldOffset(Offset = "0x28")]
    public readonly Item Item2;

    [Token(Token = "0x400FEBD")]
    [FieldOffset(Offset = "0x30")]
    private readonly ItemAddress _from2;

    [Token(Token = "0x400FEBE")]
    [FieldOffset(Offset = "0x38")]
    public readonly ItemAddress To2;

    [Token(Token = "0x400FEBF")]
    [FieldOffset(Offset = "0x40")]
    private readonly ItemController _itemController;

    [Token(Token = "0x400FEC0")]
    [FieldOffset(Offset = "0x48")]
    private readonly IDestroyResult _destroyResult1;

    [Token(Token = "0x400FEC1")]
    [FieldOffset(Offset = "0x50")]
    private readonly IDestroyResult _destroyResult2;

    [Token(Token = "0x400FEC2")]
    [FieldOffset(Offset = "0x58")]
    private readonly RemoveResult _removeResult1;

    [Token(Token = "0x400FEC3")]
    [FieldOffset(Offset = "0x60")]
    private readonly RemoveResult _removeResult2;

    [Token(Token = "0x400FEC4")]
    [FieldOffset(Offset = "0x68")]
    private readonly AddResult _addResult1;

    [Token(Token = "0x400FEC5")]
    [FieldOffset(Offset = "0x70")]
    private readonly AddResult _addResult2;

    [Token(Token = "0x17002FD3")]
    public bool ItemsDestroyRequired
    {
        [Token(Token = "0x6012989")]
        [Address(RVA = "0x116BCD0", Offset = "0x116A6D0", VA = "0x18116BCD0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012989 token=0x6012989 RVA=0x116BCD0"); }
    }

    [Token(Token = "0x17002FD4")]
    private ItemAddress EFT_002EInventoryLogic_002EIPossibleDestroyResult_002EFrom
    {
        [Token(Token = "0x601298A")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
        get
        {
            // Reimplemented token=0x0601298A nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from;
        }
    }

    [Token(Token = "0x17002FD5")]
    private ItemAddress EFT_002EInventoryLogic_002EIPossibleDestroyResult_002ETo
    {
        [Token(Token = "0x601298B")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "7")]
        get
        {
            // Reimplemented token=0x0601298B nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.To;
        }
    }

    [Token(Token = "0x17002FD6")]
    private bool EFT_002EInventoryLogic_002EIPossibleDestroyResult_002EDestroysMainItem
    {
        [Token(Token = "0x601298C")]
        [Address(RVA = "0x116BD40", Offset = "0x116A740", VA = "0x18116BD40", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601298C token=0x601298C RVA=0x116BD40"); }
    }

    [Token(Token = "0x17002FD7")]
    public IEnumerable<ItemsCount> ItemsToDestroy
    {
        [Token(Token = "0x601298D")]
        [Address(RVA = "0x116BDC0", Offset = "0x116A7C0", VA = "0x18116BDC0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601298D token=0x601298D RVA=0x116BDC0"); }
    }

    [Token(Token = "0x601298E")]
    [Address(RVA = "0x116BFB0", Offset = "0x116A9B0", VA = "0x18116BFB0")]
    public SwapResult(
        Item item,
        ItemAddress fromAddress,
        ItemAddress toAddress,
        Item item2,
        ItemAddress fromAddress1,
        ItemAddress toAddress1,
        ItemController itemController,
        IDestroyResult destroyResult1,
        IDestroyResult destroyResult2,
        RemoveResult removeResult1,
        RemoveResult removeResult2,
        AddResult addResult1,
        AddResult addResult2
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601298E token=0x601298E RVA=0x116BFB0");
    }

    [Token(Token = "0x601298F")]
    [Address(RVA = "0x116C400", Offset = "0x116AE00", VA = "0x18116C400", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601298F token=0x601298F RVA=0x116C400");
    }

    [Token(Token = "0x6012990")]
    [Address(RVA = "0x116C570", Offset = "0x116AF70", VA = "0x18116C570", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012990 token=0x6012990 RVA=0x116C570");
    }

    [Token(Token = "0x6012991")]
    [Address(RVA = "0x116C620", Offset = "0x116B020", VA = "0x18116C620", Slot = "11")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012991 token=0x6012991 RVA=0x116C620");
    }

    [Token(Token = "0x6012992")]
    [Address(RVA = "0x116C7D0", Offset = "0x116B1D0", VA = "0x18116C7D0", Slot = "12")]
    public bool CanExecute(ItemController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012992 token=0x6012992 RVA=0x116C7D0");
    }
}
