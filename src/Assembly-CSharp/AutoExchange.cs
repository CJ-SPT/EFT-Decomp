// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Trading;
using Il2CppDummyDll;

[Token(Token = "0x2000CB8")]
public class AutoExchange
{
    [Token(Token = "0x2000CB9")]
    public struct AutoExchangeData : IEquatable<AutoExchangeData>
    {
        [Token(Token = "0x4004BFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ECurrencyType CurrencyToAutoExchange;

        [Token(Token = "0x4004BFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public int ExistingAmount;

        [Token(Token = "0x4004BFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public int AmountToAutoExchange;

        [Token(Token = "0x4004BFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public int PriceToAutoExchange;

        [Token(Token = "0x4004C00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Trader ExchangeTrader;

        [Token(Token = "0x600583C")]
        [Address(RVA = "0x1F27A10", Offset = "0x1F26410", VA = "0x181F27A10", Slot = "4")]
        public bool Equals(AutoExchangeData other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600583C token=0x600583C RVA=0x1F27A10");
        }

        [Token(Token = "0x600583D")]
        [Address(RVA = "0x1F27AB0", Offset = "0x1F264B0", VA = "0x181F27AB0", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600583D token=0x600583D RVA=0x1F27AB0");
        }

        [Token(Token = "0x600583E")]
        [Address(RVA = "0x1F27BC0", Offset = "0x1F265C0", VA = "0x181F27BC0", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600583E token=0x600583E RVA=0x1F27BC0");
        }
    }

    [Serializable]
    [Token(Token = "0x2000CBA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4004C01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4004C02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<Item, LocationInGrid>, IEnumerable<Item>> _003C_003E9__14_0;

        [Token(Token = "0x4004C03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Item, bool> _003C_003E9__14_1;

        [Token(Token = "0x600583F")]
        [Address(RVA = "0x1F27C70", Offset = "0x1F26670", VA = "0x181F27C70")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600583F token=0x600583F RVA=0x1F27C70");
        }

        [Token(Token = "0x6005840")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005840 token=0x6005840 RVA=0x6C2000");
        }

        [Token(Token = "0x6005841")]
        [Address(RVA = "0x1F27D10", Offset = "0x1F26710", VA = "0x181F27D10")]
        internal IEnumerable<Item> _003CExchangeCurrency_003Eb__14_0(KeyValuePair<Item, LocationInGrid> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005841 token=0x6005841 RVA=0x1F27D10");
        }

        [Token(Token = "0x6005842")]
        [Address(RVA = "0x1F27D50", Offset = "0x1F26750", VA = "0x181F27D50")]
        internal bool _003CExchangeCurrency_003Eb__14_1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005842 token=0x6005842 RVA=0x1F27D50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000CBB")]
    [CompilerGenerated]
    private struct _003CApproveAutoExchange_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4004C04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004C05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4004C06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AutoExchangeData exchangeData;

        [Token(Token = "0x4004C07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6005843")]
        [Address(RVA = "0x1F27DE0", Offset = "0x1F267E0", VA = "0x181F27DE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005843 token=0x6005843 RVA=0x1F27DE0");
        }

        [Token(Token = "0x6005844")]
        [Address(RVA = "0x1F28310", Offset = "0x1F26D10", VA = "0x181F28310", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005844 token=0x6005844 RVA=0x1F28310");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000CBC")]
    [CompilerGenerated]
    private struct _003CExchangeCurrency_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x4004C08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004C09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4004C0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int amountToBuy;

        [Token(Token = "0x4004C0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AutoExchange _003C_003E4__this;

        [Token(Token = "0x4004C0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ECurrencyType targetCurrency;

        [Token(Token = "0x4004C0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Assortment _003Cassortment_003E5__2;

        [Token(Token = "0x4004C0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Item _003CpreviousItem_003E5__3;

        [Token(Token = "0x4004C0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private int _003CpreviousQuantity_003E5__4;

        [Token(Token = "0x4004C10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6005845")]
        [Address(RVA = "0x1F28380", Offset = "0x1F26D80", VA = "0x181F28380", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005845 token=0x6005845 RVA=0x1F28380");
        }

        [Token(Token = "0x6005846")]
        [Address(RVA = "0x1F28DB0", Offset = "0x1F277B0", VA = "0x181F28DB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005846 token=0x6005846 RVA=0x1F28DB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000CBD")]
    [CompilerGenerated]
    private struct _003CRefreshAssortments_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x4004C11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004C12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x4004C13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AutoExchange _003C_003E4__this;

        [Token(Token = "0x4004C14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskCompletionSource _003CrefreshCompletionSource_003E5__2;

        [Token(Token = "0x4004C15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private List<Trader>.Enumerator _003C_003E7__wrap2;

        [Token(Token = "0x4004C16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6005847")]
        [Address(RVA = "0x1F28E20", Offset = "0x1F27820", VA = "0x181F28E20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005847 token=0x6005847 RVA=0x1F28E20");
        }

        [Token(Token = "0x6005848")]
        [Address(RVA = "0x1F29650", Offset = "0x1F28050", VA = "0x181F29650", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005848 token=0x6005848 RVA=0x1F29650");
        }
    }

    [Token(Token = "0x4004BF6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly InventoryController _stashController;

    [Token(Token = "0x4004BF7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly Trader _peacekeeper;

    [Token(Token = "0x4004BF8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly Trader _skier;

    [Token(Token = "0x4004BF9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly List<Trader> _traders;

    [Token(Token = "0x4004BFA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly List<Trader> _refreshAssortTraders;

    [Token(Token = "0x4004BFB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private TaskCompletionSource _refreshCompletionSource;

    [Token(Token = "0x17000D65")]
    public Task RefreshAssortmentTask
    {
        [Token(Token = "0x6005831")]
        [Address(RVA = "0x1F257D0", Offset = "0x1F241D0", VA = "0x181F257D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005831 token=0x6005831 RVA=0x1F257D0"); }
    }

    [Token(Token = "0x6005832")]
    [Address(RVA = "0x1F25820", Offset = "0x1F24220", VA = "0x181F25820")]
    public AutoExchange(InventoryController stashController, IEnumerable<Trader> traders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005832 token=0x6005832 RVA=0x1F25820");
    }

    [Token(Token = "0x6005833")]
    [Address(RVA = "0x1F25CF0", Offset = "0x1F246F0", VA = "0x181F25CF0")]
    [AsyncStateMachine(typeof(_003CRefreshAssortments_003Ed__10))]
    public Task<IResult> RefreshAssortments()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005833 token=0x6005833 RVA=0x1F25CF0");
    }

    [Token(Token = "0x6005834")]
    [Address(RVA = "0x1F25E90", Offset = "0x1F24890", VA = "0x181F25E90")]
    private Task<IResult> RefreshAssortment(Trader trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005834 token=0x6005834 RVA=0x1F25E90");
    }

    [Token(Token = "0x6005835")]
    [Address(RVA = "0x1F26170", Offset = "0x1F24B70", VA = "0x181F26170")]
    [AsyncStateMachine(typeof(_003CApproveAutoExchange_003Ed__12))]
    public Task<bool> ApproveAutoExchange(AutoExchangeData exchangeData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005835 token=0x6005835 RVA=0x1F26170");
    }

    [Token(Token = "0x6005836")]
    [Address(RVA = "0x1F26310", Offset = "0x1F24D10", VA = "0x181F26310")]
    private bool TryGetExchangeBarterVariant(
        ECurrencyType fromCurrency,
        ECurrencyType toCurrency,
        out BarterVariant barterVariant,
        out Assortment assortment,
        out Item targetCurrencyItem,
        out Trader outTrader
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005836 token=0x6005836 RVA=0x1F26310");
    }

    [Token(Token = "0x6005837")]
    [Address(RVA = "0x1F26F10", Offset = "0x1F25910", VA = "0x181F26F10")]
    [AsyncStateMachine(typeof(_003CExchangeCurrency_003Ed__14))]
    public Task<bool> ExchangeCurrency(ECurrencyType targetCurrency, int amountToBuy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005837 token=0x6005837 RVA=0x1F26F10");
    }

    [Token(Token = "0x6005838")]
    [Address(RVA = "0x1F270D0", Offset = "0x1F25AD0", VA = "0x181F270D0")]
    public bool CanPurchaseWithAutoExchange(Dictionary<ECurrencyType, int> requirements, out AutoExchangeData autoExchangeData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005838 token=0x6005838 RVA=0x1F270D0");
    }

    [Token(Token = "0x6005839")]
    [Address(RVA = "0x1F27440", Offset = "0x1F25E40", VA = "0x181F27440")]
    public bool CanPurchaseAssortmentWithAutoExchange(Assortment purchaseAssortment, out AutoExchangeData autoExchangeData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005839 token=0x6005839 RVA=0x1F27440");
    }

    [Token(Token = "0x600583A")]
    [Address(RVA = "0x1F27760", Offset = "0x1F26160", VA = "0x181F27760")]
    private bool CanAutoExchange(ECurrencyType targetCurrency, int amountToExchange, out int priceAmount, out Trader exchangeTrader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600583A token=0x600583A RVA=0x1F27760");
    }

    [Token(Token = "0x600583B")]
    [Address(RVA = "0x1F27950", Offset = "0x1F26350", VA = "0x181F27950")]
    private int GetPlayerCurrencyAmount(ECurrencyType currencyType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600583B token=0x600583B RVA=0x1F27950");
    }
}
