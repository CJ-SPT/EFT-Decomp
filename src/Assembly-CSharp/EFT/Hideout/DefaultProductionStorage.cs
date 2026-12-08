// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x200255D")]
public sealed class DefaultProductionStorage : IProductionStorage
{
    [Serializable]
    [Token(Token = "0x200255E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D265")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D266")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<string, List<Item>>, bool> _003C_003E9__8_0;

        [Token(Token = "0x400D267")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<string, List<Item>>, bool> _003C_003E9__14_0;

        [Token(Token = "0x400D268")]
        [FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<string, List<Item>>, bool> _003C_003E9__20_0;

        [Token(Token = "0x600EA90")]
        [Address(RVA = "0xD2A210", Offset = "0xD28C10", VA = "0x180D2A210")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA90 token=0x600EA90 RVA=0xD2A210");
        }

        [Token(Token = "0x600EA91")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA91 token=0x600EA91 RVA=0x6C2000");
        }

        [Token(Token = "0x600EA92")]
        [Address(RVA = "0xD2A2B0", Offset = "0xD28CB0", VA = "0x180D2A2B0")]
        internal bool _003Cget_AnyItemsReady_003Eb__8_0(KeyValuePair<string, List<Item>> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA92 token=0x600EA92 RVA=0xD2A2B0");
        }

        [Token(Token = "0x600EA93")]
        [Address(RVA = "0xD2A310", Offset = "0xD28D10", VA = "0x180D2A310")]
        internal bool _003Cget_CompleteItemsCount_003Eb__14_0(KeyValuePair<string, List<Item>> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA93 token=0x600EA93 RVA=0xD2A310");
        }

        [Token(Token = "0x600EA94")]
        [Address(RVA = "0xD2A370", Offset = "0xD28D70", VA = "0x180D2A370")]
        internal bool _003CFindCompleteItems_003Eb__20_0(KeyValuePair<string, List<Item>> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA94 token=0x600EA94 RVA=0xD2A370");
        }
    }

    [Token(Token = "0x400D260")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<IProductionStorage> m_OnCompleteItemsCountChanged;

    [Token(Token = "0x400D261")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<string, List<Item>> _completeItems;

    [Token(Token = "0x400D262")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<string, int> _schemeCapacity;

    [Token(Token = "0x400D263")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<string, int> _completeTimes;

    [Token(Token = "0x400D264")]
    [FieldOffset(Offset = "0x30")]
    private int _additionalCapacity;

    [Token(Token = "0x170021CB")]
    public bool AnyItemsReady
    {
        [Token(Token = "0x600EA82")]
        [Address(RVA = "0xD28C50", Offset = "0xD27650", VA = "0x180D28C50", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA82 token=0x600EA82 RVA=0xD28C50"); }
    }

    [Token(Token = "0x170021CC")]
    public int EarliestCompleteTime
    {
        [Token(Token = "0x600EA83")]
        [Address(RVA = "0xD28DC0", Offset = "0xD277C0", VA = "0x180D28DC0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA83 token=0x600EA83 RVA=0xD28DC0"); }
    }

    [Token(Token = "0x170021CD")]
    public bool Fulfilled
    {
        [Token(Token = "0x600EA84")]
        [Address(RVA = "0xD28E40", Offset = "0xD27840", VA = "0x180D28E40", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA84 token=0x600EA84 RVA=0xD28E40"); }
    }

    [Token(Token = "0x170021CE")]
    public int CompleteItemsCount
    {
        [Token(Token = "0x600EA85")]
        [Address(RVA = "0xD29430", Offset = "0xD27E30", VA = "0x180D29430", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA85 token=0x600EA85 RVA=0xD29430"); }
    }

    [Token(Token = "0x140002B7")]
    public event Action<IProductionStorage> OnCompleteItemsCountChanged
    {
        [Token(Token = "0x600EA80")]
        [Address(RVA = "0xD28A30", Offset = "0xD27430", VA = "0x180D28A30", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA80 token=0x600EA80 RVA=0xD28A30"); }
        [Token(Token = "0x600EA81")]
        [Address(RVA = "0xD28B40", Offset = "0xD27540", VA = "0x180D28B40", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA81 token=0x600EA81 RVA=0xD28B40"); }
    }

    [Token(Token = "0x600EA86")]
    [Address(RVA = "0xD295A0", Offset = "0xD27FA0", VA = "0x180D295A0", Slot = "17")]
    public void InitStorage(IEnumerable<BaseHideoutScheme> schemes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA86 token=0x600EA86 RVA=0xD295A0");
    }

    [Token(Token = "0x600EA87")]
    [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400", Slot = "18")]
    public void SetAdditionalProductionLimit(int additionalLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA87 token=0x600EA87 RVA=0x7C6400");
    }

    [Token(Token = "0x600EA88")]
    [Address(RVA = "0xD29800", Offset = "0xD28200", VA = "0x180D29800", Slot = "10")]
    public void AddItem(string scheme, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA88 token=0x600EA88 RVA=0xD29800");
    }

    [Token(Token = "0x600EA89")]
    [Address(RVA = "0xD29950", Offset = "0xD28350", VA = "0x180D29950", Slot = "11")]
    public void SetItems(string scheme, IEnumerable<Item> items, int completeTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA89 token=0x600EA89 RVA=0xD29950");
    }

    [Token(Token = "0x600EA8A")]
    [Address(RVA = "0xD29AE0", Offset = "0xD284E0", VA = "0x180D29AE0", Slot = "16")]
    public void Clear(string scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA8A token=0x600EA8A RVA=0xD29AE0");
    }

    [Token(Token = "0x600EA8B")]
    [Address(RVA = "0xD29BD0", Offset = "0xD285D0", VA = "0x180D29BD0", Slot = "15")]
    public (string, List<Item>) FindCompleteItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA8B token=0x600EA8B RVA=0xD29BD0");
    }

    [Token(Token = "0x600EA8C")]
    [Address(RVA = "0xD29E70", Offset = "0xD28870", VA = "0x180D29E70", Slot = "14")]
    public List<Item> GetItems(string scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA8C token=0x600EA8C RVA=0xD29E70");
    }

    [Token(Token = "0x600EA8D")]
    [Address(RVA = "0xD29EE0", Offset = "0xD288E0", VA = "0x180D29EE0", Slot = "12")]
    public int GetItemsCount(string scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA8D token=0x600EA8D RVA=0xD29EE0");
    }

    [Token(Token = "0x600EA8E")]
    [Address(RVA = "0xD29F80", Offset = "0xD28980", VA = "0x180D29F80", Slot = "13")]
    public int GetItemsLimit(string scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA8E token=0x600EA8E RVA=0xD29F80");
    }

    [Token(Token = "0x600EA8F")]
    [Address(RVA = "0xD2A040", Offset = "0xD28A40", VA = "0x180D2A040")]
    public DefaultProductionStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA8F token=0x600EA8F RVA=0xD2A040");
    }
}
