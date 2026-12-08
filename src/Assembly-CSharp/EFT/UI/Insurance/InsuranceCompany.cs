// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.Trading;
using Il2CppDummyDll;
using JsonType;

namespace EFT.UI.Insurance;

[Token(Token = "0x2004085")]
public sealed class InsuranceCompany : IAddHandler, IItemRelatedView
{
    [Token(Token = "0x2004086")]
    public enum EInsuranceError
    {
        [Token(Token = "0x4014FF2")]
        NothingToInsure,

        [Token(Token = "0x4014FF3")]
        NotEnoughMoney,

        [Token(Token = "0x4014FF4")]
        InvalidItem,

        [Token(Token = "0x4014FF5")]
        NoPrices,
    }

    [Token(Token = "0x2004087")]
    public struct PriceData
    {
        [Token(Token = "0x4014FF6")]
        [FieldOffset(Offset = "0x0")]
        public int Price;

        [Token(Token = "0x4014FF7")]
        [FieldOffset(Offset = "0x4")]
        public EInsuranceError? Error;

        [Token(Token = "0x60189FF")]
        [Address(RVA = "0x19724B0", Offset = "0x1970EB0", VA = "0x1819724B0")]
        public PriceData(int price, EInsuranceError? error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189FF token=0x60189FF RVA=0x19724B0");
        }
    }

    [Token(Token = "0x2004088")]
    public sealed class InsuranceLogger : AbstractLogger
    {
        [Token(Token = "0x4014FF8")]
        [FieldOffset(Offset = "0x0")]
        private static InsuranceLogger _instance;

        [Token(Token = "0x17003D83")]
        public static InsuranceLogger Instance
        {
            [Token(Token = "0x6018A00")]
            [Address(RVA = "0x19724C0", Offset = "0x1970EC0", VA = "0x1819724C0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A00 token=0x6018A00 RVA=0x19724C0"); }
        }

        [Token(Token = "0x6018A01")]
        [Address(RVA = "0x1972600", Offset = "0x1971000", VA = "0x181972600")]
        private InsuranceLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A01 token=0x6018A01 RVA=0x1972600");
        }
    }

    [Token(Token = "0x2004089")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4014FF9")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Mod, InsuredItem> _003C0_003E__FindOrCreate;

        [Token(Token = "0x4014FFA")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Item, InsuredItem> _003C1_003E__FindOrCreate;
    }

    [Serializable]
    [Token(Token = "0x200408A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014FFB")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014FFC")]
        [FieldOffset(Offset = "0x8")]
        public static Func<InsuredItem, IEnumerable<InsuredItem>> _003C_003E9__29_0;

        [Token(Token = "0x4014FFD")]
        [FieldOffset(Offset = "0x10")]
        public static Func<InsuredProfileItems, string> _003C_003E9__33_0;

        [Token(Token = "0x4014FFE")]
        [FieldOffset(Offset = "0x18")]
        public static Func<Mod, Item> _003C_003E9__37_0;

        [Token(Token = "0x4014FFF")]
        [FieldOffset(Offset = "0x20")]
        public static Func<IContainer, IEnumerable<Item>> _003C_003E9__37_1;

        [Token(Token = "0x4015000")]
        [FieldOffset(Offset = "0x28")]
        public static Func<Slot, Item> _003C_003E9__39_0;

        [Token(Token = "0x4015001")]
        [FieldOffset(Offset = "0x30")]
        public static Func<IContainer, IEnumerable<Item>> _003C_003E9__39_1;

        [Token(Token = "0x4015002")]
        [FieldOffset(Offset = "0x38")]
        public static Func<InsuredItem, string> _003C_003E9__41_2;

        [Token(Token = "0x4015003")]
        [FieldOffset(Offset = "0x40")]
        public static Func<Trader, string> _003C_003E9__56_0;

        [Token(Token = "0x4015004")]
        [FieldOffset(Offset = "0x48")]
        public static Func<InsuredItem, string> _003C_003E9__56_1;

        [Token(Token = "0x6018A02")]
        [Address(RVA = "0x1972680", Offset = "0x1971080", VA = "0x181972680")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A02 token=0x6018A02 RVA=0x1972680");
        }

        [Token(Token = "0x6018A03")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A03 token=0x6018A03 RVA=0x6C2000");
        }

        [Token(Token = "0x6018A04")]
        [Address(RVA = "0xBB9670", Offset = "0xBB8070", VA = "0x180BB9670")]
        internal IEnumerable<InsuredItem> _003Cget_AllItemsToInsure_003Eb__29_0(InsuredItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A04 token=0x6018A04 RVA=0xBB9670");
        }

        [Token(Token = "0x6018A05")]
        [Address(RVA = "0x1972720", Offset = "0x1971120", VA = "0x181972720")]
        internal string _003CRegisterInsuredItems_003Eb__33_0(InsuredProfileItems x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A05 token=0x6018A05 RVA=0x1972720");
        }

        [Token(Token = "0x6018A06")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal Item _003CGetItemChildren_003Eb__37_0(Mod x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A06 token=0x6018A06 RVA=0x7BF0C0");
        }

        [Token(Token = "0x6018A07")]
        [Address(RVA = "0x1972770", Offset = "0x1971170", VA = "0x181972770")]
        internal IEnumerable<Item> _003CGetItemChildren_003Eb__37_1(IContainer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A07 token=0x6018A07 RVA=0x1972770");
        }

        [Token(Token = "0x6018A08")]
        [Address(RVA = "0x7BF060", Offset = "0x7BDA60", VA = "0x1807BF060")]
        internal Item _003CGetItemChildren_003Eb__39_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A08 token=0x6018A08 RVA=0x7BF060");
        }

        [Token(Token = "0x6018A09")]
        [Address(RVA = "0x19727C0", Offset = "0x19711C0", VA = "0x1819727C0")]
        internal IEnumerable<Item> _003CGetItemChildren_003Eb__39_1(IContainer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A09 token=0x6018A09 RVA=0x19727C0");
        }

        [Token(Token = "0x6018A0A")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003CInsureItems_003Eb__41_2(InsuredItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A0A token=0x6018A0A RVA=0x9381A0");
        }

        [Token(Token = "0x6018A0B")]
        [Address(RVA = "0x9C74B0", Offset = "0x9C5EB0", VA = "0x1809C74B0")]
        internal string _003CGetInsurePriceAsync_003Eb__56_0(Trader x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A0B token=0x6018A0B RVA=0x9C74B0");
        }

        [Token(Token = "0x6018A0C")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003CGetInsurePriceAsync_003Eb__56_1(InsuredItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A0C token=0x6018A0C RVA=0x9381A0");
        }
    }

    [Token(Token = "0x200408B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass35_0
    {
        [Token(Token = "0x4015005")]
        [FieldOffset(Offset = "0x10")]
        public InsurePrices selectedSummary;

        [Token(Token = "0x6018A0D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass35_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A0D token=0x6018A0D RVA=0x6C2000");
        }

        [Token(Token = "0x6018A0E")]
        [Address(RVA = "0x1972810", Offset = "0x1971210", VA = "0x181972810")]
        internal bool _003CItemsPrice_003Eb__0(InsuredItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A0E token=0x6018A0E RVA=0x1972810");
        }

        [Token(Token = "0x6018A0F")]
        [Address(RVA = "0x1972890", Offset = "0x1971290", VA = "0x181972890")]
        internal int _003CItemsPrice_003Eb__1(InsuredItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A0F token=0x6018A0F RVA=0x1972890");
        }
    }

    [Token(Token = "0x200408C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass40_0
    {
        [Token(Token = "0x4015006")]
        [FieldOffset(Offset = "0x10")]
        public InsuredItem item;

        [Token(Token = "0x4015007")]
        [FieldOffset(Offset = "0x18")]
        public InsuranceCompany _003C_003E4__this;

        [Token(Token = "0x6018A10")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass40_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A10 token=0x6018A10 RVA=0x6C2000");
        }

        [Token(Token = "0x6018A11")]
        [Address(RVA = "0x1972900", Offset = "0x1971300", VA = "0x181972900")]
        internal bool _003CGetFlattenChildren_003Eb__0(InsuredItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A11 token=0x6018A11 RVA=0x1972900");
        }
    }

    [Token(Token = "0x200408D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass41_0
    {
        [Token(Token = "0x4015008")]
        [FieldOffset(Offset = "0x10")]
        public InsuranceCompany _003C_003E4__this;

        [Token(Token = "0x4015009")]
        [FieldOffset(Offset = "0x18")]
        public InsuredItem[] appropriateItems;

        [Token(Token = "0x401500A")]
        [FieldOffset(Offset = "0x20")]
        public Trader insurer;

        [Token(Token = "0x401500B")]
        [FieldOffset(Offset = "0x28")]
        public Callback callback;

        [Token(Token = "0x6018A12")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass41_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A12 token=0x6018A12 RVA=0x6C2000");
        }

        [Token(Token = "0x6018A13")]
        [Address(RVA = "0x19729E0", Offset = "0x19713E0", VA = "0x1819729E0")]
        internal bool _003CInsureItems_003Eb__0(InsuredItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A13 token=0x6018A13 RVA=0x19729E0");
        }

        [Token(Token = "0x6018A14")]
        [Address(RVA = "0x1972A50", Offset = "0x1971450", VA = "0x181972A50")]
        internal bool _003CInsureItems_003Eb__1(InsuredItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A14 token=0x6018A14 RVA=0x1972A50");
        }

        [Token(Token = "0x6018A15")]
        [Address(RVA = "0x1972AF0", Offset = "0x19714F0", VA = "0x181972AF0")]
        internal void _003CInsureItems_003Eb__3(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A15 token=0x6018A15 RVA=0x1972AF0");
        }
    }

    [Token(Token = "0x200408E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass51_0
    {
        [Token(Token = "0x401500C")]
        [FieldOffset(Offset = "0x10")]
        public Type itemType;

        [Token(Token = "0x6018A16")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass51_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A16 token=0x6018A16 RVA=0x6C2000");
        }

        [Token(Token = "0x6018A17")]
        [Address(RVA = "0x1972EA0", Offset = "0x19718A0", VA = "0x181972EA0")]
        internal bool _003CItemTypeAvailable_003Eb__0(Type type)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A17 token=0x6018A17 RVA=0x1972EA0");
        }
    }

    [Token(Token = "0x200408F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass53_0
    {
        [Token(Token = "0x401500D")]
        [FieldOffset(Offset = "0x10")]
        public string itemId;

        [Token(Token = "0x6018A18")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass53_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A18 token=0x6018A18 RVA=0x6C2000");
        }

        [Token(Token = "0x6018A19")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CInsured_003Eb__0(InsuredItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A19 token=0x6018A19 RVA=0x966AF0");
        }
    }

    [Token(Token = "0x2004090")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass54_0
    {
        [Token(Token = "0x401500E")]
        [FieldOffset(Offset = "0x10")]
        public string itemId;

        [Token(Token = "0x6018A1A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass54_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A1A token=0x6018A1A RVA=0x6C2000");
        }

        [Token(Token = "0x6018A1B")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CInInsuranceQueue_003Eb__0(InsuredItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A1B token=0x6018A1B RVA=0x966AF0");
        }
    }

    [Token(Token = "0x2004091")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass56_0
    {
        [Token(Token = "0x401500F")]
        [FieldOffset(Offset = "0x10")]
        public List<InsuredItem> newItems;

        [Token(Token = "0x4015010")]
        [FieldOffset(Offset = "0x18")]
        public InsuranceCompany _003C_003E4__this;

        [Token(Token = "0x4015011")]
        [FieldOffset(Offset = "0x20")]
        public Action<InsuredItem[]> callback;

        [Token(Token = "0x6018A1C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass56_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A1C token=0x6018A1C RVA=0x6C2000");
        }

        [Token(Token = "0x6018A1D")]
        [Address(RVA = "0x1972F10", Offset = "0x1971910", VA = "0x181972F10")]
        internal void _003CGetInsurePriceAsync_003Eb__2(Result<Dictionary<string, Dictionary<string, int>>> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A1D token=0x6018A1D RVA=0x1972F10");
        }
    }

    [Token(Token = "0x2004092")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass57_0
    {
        [Token(Token = "0x4015012")]
        [FieldOffset(Offset = "0x10")]
        public string traderId;

        [Token(Token = "0x6018A1E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass57_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A1E token=0x6018A1E RVA=0x6C2000");
        }

        [Token(Token = "0x6018A1F")]
        [Address(RVA = "0x9CE420", Offset = "0x9CCE20", VA = "0x1809CE420")]
        internal bool _003CProcessItem_003Eb__0(Trader trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A1F token=0x6018A1F RVA=0x9CE420");
        }
    }

    [Token(Token = "0x2004093")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass58_0
    {
        [Token(Token = "0x4015013")]
        [FieldOffset(Offset = "0x10")]
        public Item item;

        [Token(Token = "0x6018A20")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass58_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A20 token=0x6018A20 RVA=0x6C2000");
        }

        [Token(Token = "0x6018A21")]
        [Address(RVA = "0x1973150", Offset = "0x1971B50", VA = "0x181973150")]
        internal bool _003CEFT_002EIAddHandler_002EOnItemAdded_003Eb__0(InsuredProfileItems x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A21 token=0x6018A21 RVA=0x1973150");
        }
    }

    [Token(Token = "0x4014FE4")]
    public const string ITEM_CAN_NOT_BE_INSURED = "Item is not available for insurance";

    [Token(Token = "0x4014FE5")]
    [FieldOffset(Offset = "0x0")]
    public static readonly Dictionary<string, InsuredItem> AllInsuredItemsTemplates;

    [Token(Token = "0x4014FE6")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly UpdatableBindableList<InsuredItem> ItemsToInsure__BackingField;

    [Token(Token = "0x4014FE7")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly UpdatableBindableList<InsuredItem> InsuredItems__BackingField;

    [Token(Token = "0x4014FE8")]
    [FieldOffset(Offset = "0x20")]
    private readonly Type[] _restrictedTypes;

    [NonSerialized]
    [Token(Token = "0x4014FE9")]
    [FieldOffset(Offset = "0x28")]
    public readonly BindableEvent<InsuredItem> OnItemCovered;

    [NonSerialized]
    [Token(Token = "0x4014FEA")]
    [FieldOffset(Offset = "0x30")]
    public readonly BindableEvent<InsuredItem> OnItemUncovered;

    [NonSerialized]
    [Token(Token = "0x4014FEB")]
    [FieldOffset(Offset = "0x38")]
    public readonly BindableEvent<InsuredItem> OnItemInsured;

    [Token(Token = "0x4014FEC")]
    [FieldOffset(Offset = "0x40")]
    public string SelectedInsurerId;

    [Token(Token = "0x4014FED")]
    [FieldOffset(Offset = "0x48")]
    private readonly ITradingSession _session;

    [Token(Token = "0x4014FEE")]
    [FieldOffset(Offset = "0x50")]
    private readonly Profile _profile;

    [Token(Token = "0x4014FEF")]
    [FieldOffset(Offset = "0x58")]
    public readonly InsureSummary InsureSummary;

    [Token(Token = "0x4014FF0")]
    [FieldOffset(Offset = "0x60")]
    private List<InsuredProfileItems> _missingInsuredItems;

    [Token(Token = "0x17003D7B")]
    public InsuranceLogger Logger
    {
        [Token(Token = "0x60189DB")]
        [Address(RVA = "0x196B9C0", Offset = "0x196A3C0", VA = "0x18196B9C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189DB token=0x60189DB RVA=0x196B9C0"); }
    }

    [Token(Token = "0x17003D7C")]
    public UpdatableBindableList<InsuredItem> ItemsToInsure
    {
        [Token(Token = "0x60189DC")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060189DC nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemsToInsure__BackingField;
        }
    }

    [Token(Token = "0x17003D7D")]
    public UpdatableBindableList<InsuredItem> InsuredItems
    {
        [Token(Token = "0x60189DD")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060189DD nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InsuredItems__BackingField;
        }
    }

    [Token(Token = "0x17003D7E")]
    public IEnumerable<Trader> Insurers
    {
        [Token(Token = "0x60189DE")]
        [Address(RVA = "0x196BB00", Offset = "0x196A500", VA = "0x18196BB00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189DE token=0x60189DE RVA=0x196BB00"); }
    }

    [Token(Token = "0x17003D7F")]
    public Trader SelectedInsurer
    {
        [Token(Token = "0x60189DF")]
        [Address(RVA = "0x196BBA0", Offset = "0x196A5A0", VA = "0x18196BBA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189DF token=0x60189DF RVA=0x196BBA0"); }
    }

    [Token(Token = "0x17003D80")]
    public PriceData OverallPrice
    {
        [Token(Token = "0x60189E0")]
        [Address(RVA = "0x196BBF0", Offset = "0x196A5F0", VA = "0x18196BBF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189E0 token=0x60189E0 RVA=0x196BBF0"); }
    }

    [Token(Token = "0x17003D81")]
    public List<InsuredItem> AllItemsToInsure
    {
        [Token(Token = "0x60189E1")]
        [Address(RVA = "0x196C090", Offset = "0x196AA90", VA = "0x18196C090")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189E1 token=0x60189E1 RVA=0x196C090"); }
    }

    [Token(Token = "0x17003D82")]
    public bool HasInsurers
    {
        [Token(Token = "0x60189E2")]
        [Address(RVA = "0x196C270", Offset = "0x196AC70", VA = "0x18196C270")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189E2 token=0x60189E2 RVA=0x196C270"); }
    }

    [Token(Token = "0x60189E3")]
    [Address(RVA = "0x196C3A0", Offset = "0x196ADA0", VA = "0x18196C3A0")]
    public void ClearInsuredItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189E3 token=0x60189E3 RVA=0x196C3A0");
    }

    [Token(Token = "0x60189E4")]
    [Address(RVA = "0x196C3D0", Offset = "0x196ADD0", VA = "0x18196C3D0")]
    public void RegisterInsuredItems(IEnumerable<InsuredProfileItems> insuredItems, IEnumerable<Item> playerItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189E4 token=0x60189E4 RVA=0x196C3D0");
    }

    [Token(Token = "0x60189E5")]
    [Address(RVA = "0x196CDD0", Offset = "0x196B7D0", VA = "0x18196CDD0")]
    private InsuredItem RegisterSingleItem(InsuredProfileItems preinsuredItem, Item actualItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189E5 token=0x60189E5 RVA=0x196CDD0");
    }

    [Token(Token = "0x60189E6")]
    [Address(RVA = "0x196D070", Offset = "0x196BA70", VA = "0x18196D070")]
    public int ItemsPrice(List<InsuredItem> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189E6 token=0x60189E6 RVA=0x196D070");
    }

    [Token(Token = "0x60189E7")]
    [Address(RVA = "0x196D250", Offset = "0x196BC50", VA = "0x18196D250")]
    public InsuranceCompany(ITradingSession session, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189E7 token=0x60189E7 RVA=0x196D250");
    }

    [Token(Token = "0x60189E8")]
    [Address(RVA = "0x196DD50", Offset = "0x196C750", VA = "0x18196DD50")]
    public List<Item> GetItemChildren(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189E8 token=0x60189E8 RVA=0x196DD50");
    }

    [Token(Token = "0x60189E9")]
    [Address(RVA = "0x196E150", Offset = "0x196CB50", VA = "0x18196E150")]
    public bool Examined(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189E9 token=0x60189E9 RVA=0x196E150");
    }

    [Token(Token = "0x60189EA")]
    [Address(RVA = "0x196E1E0", Offset = "0x196CBE0", VA = "0x18196E1E0")]
    public List<InsuredItem> GetItemChildren(InsuredItem insuredItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189EA token=0x60189EA RVA=0x196E1E0");
    }

    [Token(Token = "0x60189EB")]
    [Address(RVA = "0x196E9E0", Offset = "0x196D3E0", VA = "0x18196E9E0")]
    public List<InsuredItem> GetFlattenChildren(InsuredItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189EB token=0x60189EB RVA=0x196E9E0");
    }

    [Token(Token = "0x60189EC")]
    [Address(RVA = "0x196EC60", Offset = "0x196D660", VA = "0x18196EC60")]
    public void InsureItems(List<InsuredItem> items, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189EC token=0x60189EC RVA=0x196EC60");
    }

    [Token(Token = "0x60189ED")]
    [Address(RVA = "0x196F380", Offset = "0x196DD80", VA = "0x18196F380")]
    public void AddItemToInsuranceQueue(Item item, bool addChildren, bool playSound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189ED token=0x60189ED RVA=0x196F380");
    }

    [Token(Token = "0x60189EE")]
    [Address(RVA = "0x196F3E0", Offset = "0x196DDE0", VA = "0x18196F3E0")]
    public void AddItemToInsuranceQueue(InsuredItem item, bool addChildren = true, bool playSound = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189EE token=0x60189EE RVA=0x196F3E0");
    }

    [Token(Token = "0x60189EF")]
    [Address(RVA = "0x196F700", Offset = "0x196E100", VA = "0x18196F700")]
    private void AddChildrenRecursively(InsuredItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189EF token=0x60189EF RVA=0x196F700");
    }

    [Token(Token = "0x60189F0")]
    [Address(RVA = "0x196FA60", Offset = "0x196E460", VA = "0x18196FA60")]
    public void RemoveItemFromInsuranceQueue(Item item, bool removeChildren = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189F0 token=0x60189F0 RVA=0x196FA60");
    }

    [Token(Token = "0x60189F1")]
    [Address(RVA = "0x196FAA0", Offset = "0x196E4A0", VA = "0x18196FAA0")]
    public void RemoveItemFromInsuranceQueue(InsuredItem item, bool removeChildren = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189F1 token=0x60189F1 RVA=0x196FAA0");
    }

    [Token(Token = "0x60189F2")]
    [Address(RVA = "0x19701E0", Offset = "0x196EBE0", VA = "0x1819701E0")]
    public void UpdateInsuranceItemsPrices(IEnumerable<InsuredItem> items, Action<InsuredItem[]> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189F2 token=0x60189F2 RVA=0x19701E0");
    }

    [Token(Token = "0x60189F3")]
    [Address(RVA = "0x1970250", Offset = "0x196EC50", VA = "0x181970250")]
    public int GetParentsCount(InsuredItem item, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189F3 token=0x60189F3 RVA=0x1970250");
    }

    [Token(Token = "0x60189F4")]
    [Address(RVA = "0x1970320", Offset = "0x196ED20", VA = "0x181970320")]
    public bool ItemTypeAvailableForInsurance(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189F4 token=0x60189F4 RVA=0x1970320");
    }

    [Token(Token = "0x60189F5")]
    [Address(RVA = "0x1970410", Offset = "0x196EE10", VA = "0x181970410")]
    public bool ItemTypeAvailableForInsurance(InsuredItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189F5 token=0x60189F5 RVA=0x1970410");
    }

    [Token(Token = "0x60189F6")]
    [Address(RVA = "0x1970570", Offset = "0x196EF70", VA = "0x181970570")]
    private bool ItemTypeAvailable(Type itemType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189F6 token=0x60189F6 RVA=0x1970570");
    }

    [Token(Token = "0x60189F7")]
    [Address(RVA = "0x1970690", Offset = "0x196F090", VA = "0x181970690")]
    private bool CanAddToQueue(InsuredItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189F7 token=0x60189F7 RVA=0x1970690");
    }

    [Token(Token = "0x60189F8")]
    [Address(RVA = "0x1970740", Offset = "0x196F140", VA = "0x181970740")]
    public bool Insured(string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189F8 token=0x60189F8 RVA=0x1970740");
    }

    [Token(Token = "0x60189F9")]
    [Address(RVA = "0x1970860", Offset = "0x196F260", VA = "0x181970860")]
    public bool InInsuranceQueue(string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189F9 token=0x60189F9 RVA=0x1970860");
    }

    [Token(Token = "0x60189FA")]
    [Address(RVA = "0x1970980", Offset = "0x196F380", VA = "0x181970980")]
    public void ClearInsuranceQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189FA token=0x60189FA RVA=0x1970980");
    }

    [Token(Token = "0x60189FB")]
    [Address(RVA = "0x1970A80", Offset = "0x196F480", VA = "0x181970A80")]
    public void GetInsurePriceAsync(IEnumerable<InsuredItem> items, Action<InsuredItem[]> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189FB token=0x60189FB RVA=0x1970A80");
    }

    [Token(Token = "0x60189FC")]
    [Address(RVA = "0x1971770", Offset = "0x1970170", VA = "0x181971770")]
    private void ProcessItem(Dictionary<string, Dictionary<string, int>> traderToPrices, InsuredItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189FC token=0x60189FC RVA=0x1971770");
    }

    [Token(Token = "0x60189FD")]
    [Address(RVA = "0x1971FE0", Offset = "0x19709E0", VA = "0x181971FE0", Slot = "4")]
    private void EFT_002EIAddHandler_002EOnItemAdded(AddItemEventArgs arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189FD token=0x60189FD RVA=0x1971FE0");
    }

    [Token(Token = "0x60189FE")]
    [Address(RVA = "0x19723D0", Offset = "0x1970DD0", VA = "0x1819723D0")]
    static InsuranceCompany()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060189FE token=0x60189FE RVA=0x19723D0");
    }
}
