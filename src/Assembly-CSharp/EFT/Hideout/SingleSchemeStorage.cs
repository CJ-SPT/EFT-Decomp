// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x200258E")]
public sealed class SingleSchemeStorage : IProductionStorage
{
    [Token(Token = "0x400D378")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<IProductionStorage> m_OnCompleteItemsCountChanged;

    [Token(Token = "0x400D379")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<Item> _completeItems;

    [Token(Token = "0x400D37A")]
    [FieldOffset(Offset = "0x20")]
    private int _capacity;

    [Token(Token = "0x400D37B")]
    [FieldOffset(Offset = "0x24")]
    private int _additionalCapacity;

    [Token(Token = "0x400D37C")]
    [FieldOffset(Offset = "0x28")]
    private string _schemeId;

    [Token(Token = "0x400D37D")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private int EarliestCompleteTime__BackingField;

    [Token(Token = "0x17002225")]
    public bool AnyItemsReady
    {
        [Token(Token = "0x600EC5F")]
        [Address(RVA = "0xD48410", Offset = "0xD46E10", VA = "0x180D48410", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC5F token=0x600EC5F RVA=0xD48410"); }
    }

    [Token(Token = "0x17002226")]
    public bool Fulfilled
    {
        [Token(Token = "0x600EC60")]
        [Address(RVA = "0xD48460", Offset = "0xD46E60", VA = "0x180D48460", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC60 token=0x600EC60 RVA=0xD48460"); }
    }

    [Token(Token = "0x17002227")]
    public int CompleteItemsCount
    {
        [Token(Token = "0x600EC61")]
        [Address(RVA = "0xD484B0", Offset = "0xD46EB0", VA = "0x180D484B0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC61 token=0x600EC61 RVA=0xD484B0"); }
    }

    [Token(Token = "0x17002228")]
    public int EarliestCompleteTime
    {
        [Token(Token = "0x600EC62")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600EC62 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EarliestCompleteTime__BackingField;
        }
        [Token(Token = "0x600EC63")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600EC63 nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EarliestCompleteTime__BackingField = value;
        }
    }

    [Token(Token = "0x140002C8")]
    public event Action<IProductionStorage> OnCompleteItemsCountChanged
    {
        [Token(Token = "0x600EC5D")]
        [Address(RVA = "0xD481F0", Offset = "0xD46BF0", VA = "0x180D481F0", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC5D token=0x600EC5D RVA=0xD481F0"); }
        [Token(Token = "0x600EC5E")]
        [Address(RVA = "0xD48300", Offset = "0xD46D00", VA = "0x180D48300", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC5E token=0x600EC5E RVA=0xD48300"); }
    }

    [Token(Token = "0x600EC64")]
    [Address(RVA = "0xD48500", Offset = "0xD46F00", VA = "0x180D48500", Slot = "17")]
    public void InitStorage(IEnumerable<BaseHideoutScheme> schemes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC64 token=0x600EC64 RVA=0xD48500");
    }

    [Token(Token = "0x600EC65")]
    [Address(RVA = "0x871A40", Offset = "0x870440", VA = "0x180871A40", Slot = "18")]
    public void SetAdditionalProductionLimit(int additionalLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC65 token=0x600EC65 RVA=0x871A40");
    }

    [Token(Token = "0x600EC66")]
    [Address(RVA = "0xD485C0", Offset = "0xD46FC0", VA = "0x180D485C0", Slot = "10")]
    public void AddItem(string scheme, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC66 token=0x600EC66 RVA=0xD485C0");
    }

    [Token(Token = "0x600EC67")]
    [Address(RVA = "0xD48630", Offset = "0xD47030", VA = "0x180D48630", Slot = "16")]
    public void Clear(string scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC67 token=0x600EC67 RVA=0xD48630");
    }

    [Token(Token = "0x600EC68")]
    [Address(RVA = "0xD486C0", Offset = "0xD470C0", VA = "0x180D486C0", Slot = "15")]
    public (string, List<Item>) FindCompleteItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC68 token=0x600EC68 RVA=0xD486C0");
    }

    [Token(Token = "0x600EC69")]
    [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "14")]
    public List<Item> GetItems(string scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC69 token=0x600EC69 RVA=0x765DD0");
    }

    [Token(Token = "0x600EC6A")]
    [Address(RVA = "0xD48720", Offset = "0xD47120", VA = "0x180D48720", Slot = "12")]
    public int GetItemsCount(string scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC6A token=0x600EC6A RVA=0xD48720");
    }

    [Token(Token = "0x600EC6B")]
    [Address(RVA = "0xD48770", Offset = "0xD47170", VA = "0x180D48770", Slot = "13")]
    public int GetItemsLimit(string scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC6B token=0x600EC6B RVA=0xD48770");
    }

    [Token(Token = "0x600EC6C")]
    [Address(RVA = "0xD48780", Offset = "0xD47180", VA = "0x180D48780", Slot = "11")]
    public void SetItems(string scheme, IEnumerable<Item> items, int completeTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC6C token=0x600EC6C RVA=0xD48780");
    }

    [Token(Token = "0x600EC6D")]
    [Address(RVA = "0xD48860", Offset = "0xD47260", VA = "0x180D48860")]
    public SingleSchemeStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC6D token=0x600EC6D RVA=0xD48860");
    }
}
