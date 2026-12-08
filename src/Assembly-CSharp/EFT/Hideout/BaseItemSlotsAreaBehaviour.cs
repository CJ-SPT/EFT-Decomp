// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20025A8")]
public abstract class BaseItemSlotsAreaBehaviour : AreaBehaviour, IItemSlotsAreaBehaviour
{
    [Token(Token = "0x400D3EA")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<Item, int> m_OnItemInSlotChanged;

    [Token(Token = "0x400D3EB")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Item[] UsingItems__BackingField;

    [Token(Token = "0x1700224C")]
    public Item[] UsingItems
    {
        [Token(Token = "0x600ED04")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600ED04 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UsingItems__BackingField;
        }
        [Token(Token = "0x600ED05")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED05 token=0x600ED05 RVA=0x7228A0"); }
    }

    [Token(Token = "0x1700224D")]
    public bool Changeable
    {
        [Token(Token = "0x600ED06")]
        [Address(RVA = "0xD4DB30", Offset = "0xD4C530", VA = "0x180D4DB30", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED06 token=0x600ED06 RVA=0xD4DB30"); }
    }

    [Token(Token = "0x140002CA")]
    public event Action<Item, int> OnItemInSlotChanged
    {
        [Token(Token = "0x600ED02")]
        [Address(RVA = "0xD511C0", Offset = "0xD4FBC0", VA = "0x180D511C0", Slot = "14")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED02 token=0x600ED02 RVA=0xD511C0"); }
        [Token(Token = "0x600ED03")]
        [Address(RVA = "0xD512D0", Offset = "0xD4FCD0", VA = "0x180D512D0", Slot = "15")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED03 token=0x600ED03 RVA=0xD512D0"); }
    }

    [Token(Token = "0x600ED07")]
    [Address(RVA = "0xD513E0", Offset = "0xD4FDE0", VA = "0x180D513E0")]
    protected void InitializeItemSlots(AreaInfo profileInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED07 token=0x600ED07 RVA=0xD513E0");
    }

    [Token(Token = "0x600ED08")]
    [Address(RVA = "0xD51670", Offset = "0xD50070", VA = "0x180D51670", Slot = "21")]
    protected virtual void SetItems(Item[] installedSupplies)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED08 token=0x600ED08 RVA=0xD51670");
    }

    [Token(Token = "0x600ED09")]
    [Address(RVA = "0xD51740", Offset = "0xD50140", VA = "0x180D51740", Slot = "22")]
    public virtual void InstallConsumableItems(Item[] installedSupplies)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED09 token=0x600ED09 RVA=0xD51740");
    }

    [Token(Token = "0x600ED0A")]
    [Address(RVA = "0xD51930", Offset = "0xD50330", VA = "0x180D51930", Slot = "23")]
    protected virtual bool IsItemMatchesFilters(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED0A token=0x600ED0A RVA=0xD51930");
    }

    [Token(Token = "0x600ED0B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
    protected virtual void OnInitializeItemInserted(Item item, int slotIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED0B token=0x600ED0B RVA=0x6C2000");
    }

    [Token(Token = "0x600ED0C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    protected virtual void OnItemRemoved(Item item, int slotIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED0C token=0x600ED0C RVA=0x6C2000");
    }

    [Token(Token = "0x600ED0D")]
    public abstract bool CanAcceptItem(Item item);

    [Token(Token = "0x600ED0E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected BaseItemSlotsAreaBehaviour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600ED0E token=0x600ED0E RVA=0x6C2000");
    }
}
