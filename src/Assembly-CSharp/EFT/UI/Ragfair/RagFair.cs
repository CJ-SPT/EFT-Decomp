// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Binding;
using EFT.Communications;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.Trading;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2003FF8")]
public sealed class RagFair
{
    [Token(Token = "0x2003FF9")]
    public enum ERagFairStatus
    {
        [Token(Token = "0x4014C3F")]
        Available,

        [Token(Token = "0x4014C40")]
        Disabled,

        [Token(Token = "0x4014C41")]
        LevelCapped,

        [Token(Token = "0x4014C42")]
        Banned,
    }

    [Token(Token = "0x2003FFA")]
    public enum EUpdatePagesStatus
    {
        [Token(Token = "0x4014C44")]
        Default = 0,

        [Token(Token = "0x4014C45")]
        DoNotUpdate = -1,

        [Token(Token = "0x4014C46")]
        DoNotUpdateCached = -2,
    }

    [Token(Token = "0x2003FFB")]
    public enum ESetFilterSource
    {
        [Token(Token = "0x4014C48")]
        FilterWindow,

        [Token(Token = "0x4014C49")]
        IdSelected,
    }

    [Token(Token = "0x2003FFC")]
    private sealed class CachedRagfairInfo
    {
        [Token(Token = "0x2003FFD")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass5_0
        {
            [Token(Token = "0x4014C4C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public string offerId;

            [Token(Token = "0x601869D")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass5_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601869D token=0x601869D RVA=0x6C2000");
            }

            [Token(Token = "0x601869E")]
            [Address(RVA = "0x1922B10", Offset = "0x1921510", VA = "0x181922B10")]
            internal bool _003CTryRemove_003Eb__0(Offer x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601869E token=0x601869E RVA=0x1922B10");
            }
        }

        [Token(Token = "0x4014C4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly Dictionary<string, int> Categories;

        [Token(Token = "0x4014C4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private readonly List<Offer> OffersList__BackingField;

        [Token(Token = "0x17003CFE")]
        public List<Offer> OffersList
        {
            [Token(Token = "0x601869A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601869A nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.OffersList__BackingField;
            }
        }

        [Token(Token = "0x601869B")]
        [Address(RVA = "0xE91C30", Offset = "0xE90630", VA = "0x180E91C30")]
        public CachedRagfairInfo(List<Offer> offers, Dictionary<string, int> categories)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601869B token=0x601869B RVA=0xE91C30");
        }

        [Token(Token = "0x601869C")]
        [Address(RVA = "0x19229B0", Offset = "0x19213B0", VA = "0x1819229B0")]
        public void TryRemove(string offerId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601869C token=0x601869C RVA=0x19229B0");
        }
    }

    [Token(Token = "0x2003FFE")]
    private sealed class Cache : Dictionary<FilterRule, CachedRagfairInfo>
    {
        [Token(Token = "0x601869F")]
        [Address(RVA = "0x1922B70", Offset = "0x1921570", VA = "0x181922B70")]
        public void Remove(string offerId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601869F token=0x601869F RVA=0x1922B70");
        }

        [Token(Token = "0x60186A0")]
        [Address(RVA = "0x1922E70", Offset = "0x1921870", VA = "0x181922E70")]
        public Cache()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186A0 token=0x60186A0 RVA=0x1922E70");
        }
    }

    [Serializable]
    [Token(Token = "0x2003FFF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014C4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014C4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<RagfairSettings.OfferCount, float> _003C_003E9__160_0;

        [Token(Token = "0x4014C4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<RagfairSettings.OfferCount, float> _003C_003E9__160_1;

        [Token(Token = "0x4014C50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<HandbookNode, IEnumerable<HandbookNode>> _003C_003E9__163_0;

        [Token(Token = "0x4014C51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<HandbookNode, HandbookNode> _003C_003E9__163_2;

        [Token(Token = "0x4014C52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<HandbookNode, string> _003C_003E9__163_3;

        [Token(Token = "0x4014C53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<HandbookNode, HandbookNode> _003C_003E9__163_4;

        [Token(Token = "0x4014C54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<Offer, bool> _003C_003E9__179_0;

        [Token(Token = "0x4014C55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<Offer, string> _003C_003E9__180_0;

        [Token(Token = "0x4014C56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Func<Offer, string> _003C_003E9__180_1;

        [Token(Token = "0x4014C57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public static Func<Offer, bool> _003C_003E9__180_2;

        [Token(Token = "0x4014C58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public static Func<Offer, bool> _003C_003E9__180_3;

        [Token(Token = "0x4014C59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public static Func<Offer, string> _003C_003E9__180_4;

        [Token(Token = "0x4014C5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public static Func<Offer, int> _003C_003E9__180_5;

        [Token(Token = "0x4014C5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public static Func<Offer, string> _003C_003E9__180_6;

        [Token(Token = "0x4014C5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public static Func<Offer, int> _003C_003E9__180_7;

        [Token(Token = "0x4014C5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public static Func<Offer, int> _003C_003E9__180_8;

        [Token(Token = "0x4014C5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public static Func<Offer, int> _003C_003E9__180_9;

        [Token(Token = "0x4014C5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public static Func<Offer, DateTime> _003C_003E9__180_10;

        [Token(Token = "0x4014C60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public static Func<Offer, DateTime> _003C_003E9__180_11;

        [Token(Token = "0x4014C61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public static Func<CommodityToPurchase, string> _003C_003E9__197_0;

        [Token(Token = "0x4014C62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public static Func<FilterRule, bool> _003C_003E9__210_0;

        [Token(Token = "0x4014C63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public static Func<CancellableFilter, bool> _003C_003E9__213_1;

        [Token(Token = "0x4014C64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        public static Func<RagfairSearch, bool> _003C_003E9__222_0;

        [Token(Token = "0x4014C65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        public static Func<RagfairSearch, bool> _003C_003E9__222_1;

        [Token(Token = "0x4014C66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        public static Func<KeyValuePair<string, HandbookNode>, int> _003C_003E9__224_0;

        [Token(Token = "0x4014C67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
        public static Func<KeyValuePair<string, HandbookNode>, string> _003C_003E9__224_1;

        [Token(Token = "0x4014C68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
        public static Func<KeyValuePair<string, HandbookNode>, bool> _003C_003E9__224_2;

        [Token(Token = "0x60186A1")]
        [Address(RVA = "0x1922F20", Offset = "0x1921920", VA = "0x181922F20")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186A1 token=0x60186A1 RVA=0x1922F20");
        }

        [Token(Token = "0x60186A2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186A2 token=0x60186A2 RVA=0x6C2000");
        }

        [Token(Token = "0x60186A3")]
        [Address(RVA = "0xDE66A0", Offset = "0xDE50A0", VA = "0x180DE66A0")]
        internal float _003CUpdateSettings_003Eb__160_0(RagfairSettings.OfferCount x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186A3 token=0x60186A3 RVA=0xDE66A0");
        }

        [Token(Token = "0x60186A4")]
        [Address(RVA = "0x1922FC0", Offset = "0x19219C0", VA = "0x181922FC0")]
        internal float _003CUpdateSettings_003Eb__160_1(RagfairSettings.OfferCount x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186A4 token=0x60186A4 RVA=0x1922FC0");
        }

        [Token(Token = "0x60186A5")]
        [Address(RVA = "0x16C6660", Offset = "0x16C5060", VA = "0x1816C6660")]
        internal IEnumerable<HandbookNode> _003CUpdateWishlist_003Eb__163_0(HandbookNode x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186A5 token=0x60186A5 RVA=0x16C6660");
        }

        [Token(Token = "0x60186A6")]
        [Address(RVA = "0x1922FE0", Offset = "0x19219E0", VA = "0x181922FE0")]
        internal HandbookNode _003CUpdateWishlist_003Eb__163_2(HandbookNode x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186A6 token=0x60186A6 RVA=0x1922FE0");
        }

        [Token(Token = "0x60186A7")]
        [Address(RVA = "0x1923010", Offset = "0x1921A10", VA = "0x181923010")]
        internal string _003CUpdateWishlist_003Eb__163_3(HandbookNode x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186A7 token=0x60186A7 RVA=0x1923010");
        }

        [Token(Token = "0x60186A8")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal HandbookNode _003CUpdateWishlist_003Eb__163_4(HandbookNode x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186A8 token=0x60186A8 RVA=0x7BF0C0");
        }

        [Token(Token = "0x60186A9")]
        [Address(RVA = "0x18E53D0", Offset = "0x18E3DD0", VA = "0x1818E53D0")]
        internal bool _003CFilterNodes_003Eb__179_0(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186A9 token=0x60186A9 RVA=0x18E53D0");
        }

        [Token(Token = "0x60186AA")]
        [Address(RVA = "0x1923040", Offset = "0x1921A40", VA = "0x181923040")]
        internal string _003COrderOffers_003Eb__180_0(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186AA token=0x60186AA RVA=0x1923040");
        }

        [Token(Token = "0x60186AB")]
        [Address(RVA = "0x1923040", Offset = "0x1921A40", VA = "0x181923040")]
        internal string _003COrderOffers_003Eb__180_1(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186AB token=0x60186AB RVA=0x1923040");
        }

        [Token(Token = "0x60186AC")]
        [Address(RVA = "0x1923060", Offset = "0x1921A60", VA = "0x181923060")]
        internal bool _003COrderOffers_003Eb__180_2(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186AC token=0x60186AC RVA=0x1923060");
        }

        [Token(Token = "0x60186AD")]
        [Address(RVA = "0x1923060", Offset = "0x1921A60", VA = "0x181923060")]
        internal bool _003COrderOffers_003Eb__180_3(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186AD token=0x60186AD RVA=0x1923060");
        }

        [Token(Token = "0x60186AE")]
        [Address(RVA = "0x1923080", Offset = "0x1921A80", VA = "0x181923080")]
        internal string _003COrderOffers_003Eb__180_4(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186AE token=0x60186AE RVA=0x1923080");
        }

        [Token(Token = "0x60186AF")]
        [Address(RVA = "0x1923130", Offset = "0x1921B30", VA = "0x181923130")]
        internal int _003COrderOffers_003Eb__180_5(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186AF token=0x60186AF RVA=0x1923130");
        }

        [Token(Token = "0x60186B0")]
        [Address(RVA = "0x1923080", Offset = "0x1921A80", VA = "0x181923080")]
        internal string _003COrderOffers_003Eb__180_6(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186B0 token=0x60186B0 RVA=0x1923080");
        }

        [Token(Token = "0x60186B1")]
        [Address(RVA = "0x1923130", Offset = "0x1921B30", VA = "0x181923130")]
        internal int _003COrderOffers_003Eb__180_7(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186B1 token=0x60186B1 RVA=0x1923130");
        }

        [Token(Token = "0x60186B2")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003COrderOffers_003Eb__180_8(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186B2 token=0x60186B2 RVA=0x768970");
        }

        [Token(Token = "0x60186B3")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003COrderOffers_003Eb__180_9(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186B3 token=0x60186B3 RVA=0x768970");
        }

        [Token(Token = "0x60186B4")]
        [Address(RVA = "0x126E8A0", Offset = "0x126D2A0", VA = "0x18126E8A0")]
        internal DateTime _003COrderOffers_003Eb__180_10(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186B4 token=0x60186B4 RVA=0x126E8A0");
        }

        [Token(Token = "0x60186B5")]
        [Address(RVA = "0x126E8A0", Offset = "0x126D2A0", VA = "0x18126E8A0")]
        internal DateTime _003COrderOffers_003Eb__180_11(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186B5 token=0x60186B5 RVA=0x126E8A0");
        }

        [Token(Token = "0x60186B6")]
        [Address(RVA = "0x1923150", Offset = "0x1921B50", VA = "0x181923150")]
        internal string _003CPurchase_003Eb__197_0(CommodityToPurchase x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186B6 token=0x60186B6 RVA=0x1923150");
        }

        [Token(Token = "0x60186B7")]
        [Address(RVA = "0x19231B0", Offset = "0x1921BB0", VA = "0x1819231B0")]
        internal bool _003CClearWishListCache_003Eb__210_0(FilterRule key)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186B7 token=0x60186B7 RVA=0x19231B0");
        }

        [Token(Token = "0x60186B8")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CRemoveCancellableFilter_003Eb__213_1(CancellableFilter foundFilter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186B8 token=0x60186B8 RVA=0x76A2A0");
        }

        [Token(Token = "0x60186B9")]
        [Address(RVA = "0x19231C0", Offset = "0x1921BC0", VA = "0x1819231C0")]
        internal bool _003CSetSearches_003Eb__222_0(RagfairSearch search)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186B9 token=0x60186B9 RVA=0x19231C0");
        }

        [Token(Token = "0x60186BA")]
        [Address(RVA = "0x19231E0", Offset = "0x1921BE0", VA = "0x1819231E0")]
        internal bool _003CSetSearches_003Eb__222_1(RagfairSearch search)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186BA token=0x60186BA RVA=0x19231E0");
        }

        [Token(Token = "0x60186BB")]
        [Address(RVA = "0x1923200", Offset = "0x1921C00", VA = "0x181923200")]
        internal int _003COnFilterRemoved_003Eb__224_0(KeyValuePair<string, HandbookNode> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186BB token=0x60186BB RVA=0x1923200");
        }

        [Token(Token = "0x60186BC")]
        [Address(RVA = "0x1923250", Offset = "0x1921C50", VA = "0x181923250")]
        internal string _003COnFilterRemoved_003Eb__224_1(KeyValuePair<string, HandbookNode> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186BC token=0x60186BC RVA=0x1923250");
        }

        [Token(Token = "0x60186BD")]
        [Address(RVA = "0x19232A0", Offset = "0x1921CA0", VA = "0x1819232A0")]
        internal bool _003COnFilterRemoved_003Eb__224_2(KeyValuePair<string, HandbookNode> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186BD token=0x60186BD RVA=0x19232A0");
        }
    }

    [Token(Token = "0x2004000")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass162_0
    {
        [Token(Token = "0x4014C69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public NotificationRagfairOfferSold _003CofferSold_003E5__2;

        [Token(Token = "0x60186BE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass162_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186BE token=0x60186BE RVA=0x6C2000");
        }

        [Token(Token = "0x60186BF")]
        [Address(RVA = "0x19232F0", Offset = "0x1921CF0", VA = "0x1819232F0")]
        internal bool _003CNotificationReceivedHandler_003Eb__0(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186BF token=0x60186BF RVA=0x19232F0");
        }
    }

    [Token(Token = "0x2004001")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass163_0
    {
        [Token(Token = "0x4014C6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IReadOnlyDictionary<MongoID, EWishlistGroup> wishlist;

        [Token(Token = "0x4014C6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public RagFair _003C_003E4__this;

        [Token(Token = "0x60186C0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass163_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186C0 token=0x60186C0 RVA=0x6C2000");
        }

        [Token(Token = "0x60186C1")]
        [Address(RVA = "0x1923360", Offset = "0x1921D60", VA = "0x181923360")]
        internal bool _003CUpdateWishlist_003Eb__1(HandbookNode y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186C1 token=0x60186C1 RVA=0x1923360");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004002")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass168_0
    {
        [Token(Token = "0x4014C6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public List<RagfairSearch> ragfairSearches;
    }

    [Token(Token = "0x2004003")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass172_0
    {
        [Token(Token = "0x4014C6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string templateId;

        [Token(Token = "0x60186C2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass172_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186C2 token=0x60186C2 RVA=0x6C2000");
        }

        [Token(Token = "0x60186C3")]
        [Address(RVA = "0x1923550", Offset = "0x1921F50", VA = "0x181923550")]
        internal bool _003CProceedWithOffers_003Eb__0(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186C3 token=0x60186C3 RVA=0x1923550");
        }
    }

    [Token(Token = "0x2004004")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass196_0
    {
        [Token(Token = "0x4014C6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action<ItemMarketPrices> prices;

        [Token(Token = "0x60186C4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass196_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186C4 token=0x60186C4 RVA=0x6C2000");
        }

        [Token(Token = "0x60186C5")]
        [Address(RVA = "0x1923680", Offset = "0x1922080", VA = "0x181923680")]
        internal void _003CGetMarketPrices_003Eb__0(Result<ItemMarketPrices> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186C5 token=0x60186C5 RVA=0x1923680");
        }
    }

    [Token(Token = "0x2004005")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass199_0
    {
        [Token(Token = "0x4014C6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RagFair _003C_003E4__this;

        [Token(Token = "0x4014C70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action callback;

        [Token(Token = "0x60186C6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass199_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186C6 token=0x60186C6 RVA=0x6C2000");
        }

        [Token(Token = "0x60186C7")]
        [Address(RVA = "0x1923730", Offset = "0x1922130", VA = "0x181923730")]
        internal void _003CAddOffer_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186C7 token=0x60186C7 RVA=0x1923730");
        }
    }

    [Token(Token = "0x2004006")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass200_0
    {
        [Token(Token = "0x4014C71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string offerId;

        [Token(Token = "0x60186C8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass200_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186C8 token=0x60186C8 RVA=0x6C2000");
        }

        [Token(Token = "0x60186C9")]
        [Address(RVA = "0x1922B10", Offset = "0x1921510", VA = "0x181922B10")]
        internal bool _003CRemoveOfferFromList_003Eb__0(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186C9 token=0x60186C9 RVA=0x1922B10");
        }

        [Token(Token = "0x60186CA")]
        [Address(RVA = "0x1922B10", Offset = "0x1921510", VA = "0x181922B10")]
        internal bool _003CRemoveOfferFromList_003Eb__1(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186CA token=0x60186CA RVA=0x1922B10");
        }

        [Token(Token = "0x60186CB")]
        [Address(RVA = "0x1922B10", Offset = "0x1921510", VA = "0x181922B10")]
        internal bool _003CRemoveOfferFromList_003Eb__2(Offer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186CB token=0x60186CB RVA=0x1922B10");
        }
    }

    [Token(Token = "0x2004007")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass201_0
    {
        [Token(Token = "0x4014C72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RagFair _003C_003E4__this;

        [Token(Token = "0x4014C73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Offer offer;

        [Token(Token = "0x60186CC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass201_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186CC token=0x60186CC RVA=0x6C2000");
        }

        [Token(Token = "0x60186CD")]
        [Address(RVA = "0x1923800", Offset = "0x1922200", VA = "0x181923800")]
        internal void _003CRemoveOffer_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186CD token=0x60186CD RVA=0x1923800");
        }
    }

    [Token(Token = "0x2004008")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass202_0
    {
        [Token(Token = "0x4014C74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RagFair _003C_003E4__this;

        [Token(Token = "0x4014C75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Offer offer;

        [Token(Token = "0x4014C76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DateTime oldEndTime;

        [Token(Token = "0x60186CE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass202_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186CE token=0x60186CE RVA=0x6C2000");
        }

        [Token(Token = "0x60186CF")]
        [Address(RVA = "0x1923870", Offset = "0x1922270", VA = "0x181923870")]
        internal void _003CRenewOffer_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186CF token=0x60186CF RVA=0x1923870");
        }
    }

    [Token(Token = "0x2004009")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass212_0
    {
        [Token(Token = "0x4014C77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RagFair _003C_003E4__this;

        [Token(Token = "0x4014C78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EFilterType type;

        [Token(Token = "0x60186D0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass212_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186D0 token=0x60186D0 RVA=0x6C2000");
        }

        [Token(Token = "0x60186D1")]
        [Address(RVA = "0x1923950", Offset = "0x1922350", VA = "0x181923950")]
        internal void _003CAddCancellableFilter_003Eb__0(CancellableFilter filter, bool sendCallback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186D1 token=0x60186D1 RVA=0x1923950");
        }

        [Token(Token = "0x60186D2")]
        [Address(RVA = "0x1923AA0", Offset = "0x19224A0", VA = "0x181923AA0")]
        internal bool _003CAddCancellableFilter_003Eb__1(CancellableFilter x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186D2 token=0x60186D2 RVA=0x1923AA0");
        }
    }

    [Token(Token = "0x200400A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass212_1
    {
        [Token(Token = "0x4014C79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EFilterType item;

        [Token(Token = "0x60186D3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass212_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186D3 token=0x60186D3 RVA=0x6C2000");
        }

        [Token(Token = "0x60186D4")]
        [Address(RVA = "0x907DB0", Offset = "0x9067B0", VA = "0x180907DB0")]
        internal bool _003CAddCancellableFilter_003Eb__2(CancellableFilter x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186D4 token=0x60186D4 RVA=0x907DB0");
        }
    }

    [Token(Token = "0x200400B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass213_0
    {
        [Token(Token = "0x4014C7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EFilterType item;

        [Token(Token = "0x60186D5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass213_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186D5 token=0x60186D5 RVA=0x6C2000");
        }

        [Token(Token = "0x60186D6")]
        [Address(RVA = "0x907DB0", Offset = "0x9067B0", VA = "0x180907DB0")]
        internal bool _003CRemoveCancellableFilter_003Eb__2(CancellableFilter x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186D6 token=0x60186D6 RVA=0x907DB0");
        }
    }

    [Token(Token = "0x200400C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass222_0
    {
        [Token(Token = "0x4014C7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public object value;

        [Token(Token = "0x4014C7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public RagFair _003C_003E4__this;

        [Token(Token = "0x60186D7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass222_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186D7 token=0x60186D7 RVA=0x6C2000");
        }

        [Token(Token = "0x60186D8")]
        [Address(RVA = "0x1923AC0", Offset = "0x19224C0", VA = "0x181923AC0")]
        internal void _003CSetSearches_003Eg__ManageFoundOffer_007C2(Offer offer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186D8 token=0x60186D8 RVA=0x1923AC0");
        }
    }

    [Token(Token = "0x200400D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass222_1
    {
        [Token(Token = "0x4014C7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public long longId;

        [Token(Token = "0x4014C7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public FilterRule ruleToApply;

        [Token(Token = "0x4014C7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public _003C_003Ec__DisplayClass222_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x60186D9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass222_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186D9 token=0x60186D9 RVA=0x6C2000");
        }

        [Token(Token = "0x60186DA")]
        [Address(RVA = "0x1923B60", Offset = "0x1922560", VA = "0x181923B60")]
        internal void _003CSetSearches_003Eb__3(Result<Offer> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186DA token=0x60186DA RVA=0x1923B60");
        }
    }

    [Token(Token = "0x200400E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass222_2
    {
        [Token(Token = "0x4014C80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RagfairSearch filter;

        [Token(Token = "0x60186DB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass222_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186DB token=0x60186DB RVA=0x6C2000");
        }

        [Token(Token = "0x60186DC")]
        [Address(RVA = "0x1924060", Offset = "0x1922A60", VA = "0x181924060")]
        internal bool _003CSetSearches_003Eb__4(CancellableFilter x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186DC token=0x60186DC RVA=0x1924060");
        }
    }

    [Token(Token = "0x200400F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass227_0
    {
        [Token(Token = "0x4014C81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float rating;

        [Token(Token = "0x60186DD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass227_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186DD token=0x60186DD RVA=0x6C2000");
        }

        [Token(Token = "0x60186DE")]
        [Address(RVA = "0x1924090", Offset = "0x1922A90", VA = "0x181924090")]
        internal bool _003CGetMaxOffersCount_003Eb__0(RagfairSettings.OfferCount x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186DE token=0x60186DE RVA=0x1924090");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004010")]
    [CompilerGenerated]
    private struct _003CExpirationAwaiter_003Ed__195 : IAsyncStateMachine
    {
        [Token(Token = "0x4014C82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014C83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4014C84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RagFair _003C_003E4__this;

        [Token(Token = "0x4014C85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float timeSeconds;

        [Token(Token = "0x4014C86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4014C87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60186DF")]
        [Address(RVA = "0x19240D0", Offset = "0x1922AD0", VA = "0x1819240D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186DF token=0x60186DF RVA=0x19240D0");
        }

        [Token(Token = "0x60186E0")]
        [Address(RVA = "0x1924530", Offset = "0x1922F30", VA = "0x181924530", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186E0 token=0x60186E0 RVA=0x1924530");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004011")]
    [CompilerGenerated]
    private struct _003CGetOffers_003Ed__171 : IAsyncStateMachine
    {
        [Token(Token = "0x4014C88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014C89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<OffersData>> _003C_003Et__builder;

        [Token(Token = "0x4014C8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RagFair _003C_003E4__this;

        [Token(Token = "0x4014C8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public FilterRule filterRule;

        [Token(Token = "0x4014C8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public bool updateCategories;

        [Token(Token = "0x4014C8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA1")]
        private bool _003CupdateOffersCount_003E5__2;

        [Token(Token = "0x4014C8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private Result<OffersList> _003CgetOffersResult_003E5__3;

        [Token(Token = "0x4014C8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        private TaskAwaiter<Result<OffersList>> _003C_003Eu__1;

        [Token(Token = "0x4014C90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x60186E1")]
        [Address(RVA = "0x19245A0", Offset = "0x1922FA0", VA = "0x1819245A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186E1 token=0x60186E1 RVA=0x19245A0");
        }

        [Token(Token = "0x60186E2")]
        [Address(RVA = "0x1925A90", Offset = "0x1924490", VA = "0x181925A90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186E2 token=0x60186E2 RVA=0x1925A90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004012")]
    [CompilerGenerated]
    private struct _003CPurchaseInternal_003Ed__198 : IAsyncStateMachine
    {
        [Token(Token = "0x4014C91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014C92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x4014C93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RagFair _003C_003E4__this;

        [Token(Token = "0x4014C94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CommoditiesToPurchase purchases;

        [Token(Token = "0x4014C95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string[] offerIds;

        [Token(Token = "0x4014C96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x60186E3")]
        [Address(RVA = "0x1925B00", Offset = "0x1924500", VA = "0x181925B00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186E3 token=0x60186E3 RVA=0x1925B00");
        }

        [Token(Token = "0x60186E4")]
        [Address(RVA = "0x1926010", Offset = "0x1924A10", VA = "0x181926010", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186E4 token=0x60186E4 RVA=0x1926010");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004013")]
    [CompilerGenerated]
    private struct _003CStartHourTimer_003Ed__194 : IAsyncStateMachine
    {
        [Token(Token = "0x4014C97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014C98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014C99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Offer timeOffer;

        [Token(Token = "0x4014C9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RagFair _003C_003E4__this;

        [Token(Token = "0x4014C9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x60186E5")]
        [Address(RVA = "0x1926080", Offset = "0x1924A80", VA = "0x181926080", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186E5 token=0x60186E5 RVA=0x1926080");
        }

        [Token(Token = "0x60186E6")]
        [Address(RVA = "0x19264B0", Offset = "0x1924EB0", VA = "0x1819264B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186E6 token=0x60186E6 RVA=0x19264B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004014")]
    [CompilerGenerated]
    private struct _003CStartZeroTimer_003Ed__193 : IAsyncStateMachine
    {
        [Token(Token = "0x4014C9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014C9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014C9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Offer offer;

        [Token(Token = "0x4014C9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public RagFair _003C_003E4__this;

        [Token(Token = "0x4014CA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x60186E7")]
        [Address(RVA = "0x1926510", Offset = "0x1924F10", VA = "0x181926510", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186E7 token=0x60186E7 RVA=0x1926510");
        }

        [Token(Token = "0x60186E8")]
        [Address(RVA = "0x1926940", Offset = "0x1925340", VA = "0x181926940", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186E8 token=0x60186E8 RVA=0x1926940");
        }
    }

    [Token(Token = "0x4014C04")]
    private const string RAGFAIR_TRADER_OFFERS_ONLY_FORCED = "Ragfair/AddOfferBlockedByPerk{0}";

    [Token(Token = "0x4014C05")]
    private const string DEFAULT_FILTER_SAVED_NAME = "DefaultFilterRule";

    [Token(Token = "0x4014C06")]
    public const string NOT_ENOUGH_MONEY_HEADER = "ragfair/Not enough money";

    [Token(Token = "0x4014C07")]
    public const string LOCK_BY_LEVEL_HINT = "ragfair/UnlockAtLevel{0}";

    [Token(Token = "0x4014C08")]
    public const string LOCK_BY_LEVEL_ATTRIBUTE = "ragfair/UnlockAtLevelAttribute";

    [Token(Token = "0x4014C09")]
    public const string NOT_FOR_RAGFAIR = "ragfair/This item cannot be placed at ragfair";

    [Token(Token = "0x4014C0A")]
    public const string NOT_FOR_SELL = "ragfair/NotForSell";

    [Token(Token = "0x4014C0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static RagfairSettings Settings__BackingField;

    [Token(Token = "0x4014C0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static RagfairIconsLoader IconsLoader__BackingField;

    [Token(Token = "0x4014C0D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<Offer, bool> m_OnOfferSelected;

    [Token(Token = "0x4014C0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action m_OnSelectedOffersCleared;

    [Token(Token = "0x4014C0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_OnMoneySpend;

    [Token(Token = "0x4014C10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<ESetFilterSource, bool, bool> m_OnFilterRuleChanged;

    [Token(Token = "0x4014C11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<IEnumerable<string>, bool> m_OnOfferProcessing;

    [Token(Token = "0x4014C12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<bool> m_OnPurchaseProcessing;

    [Token(Token = "0x4014C13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<Offer, int, string> m_OnYourOfferSold;

    [Token(Token = "0x4014C14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<bool> m_OnGettingOffersProcessing;

    [Token(Token = "0x4014C15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<RagfairSearch> m_OnRagfairSearch;

    [Token(Token = "0x4014C16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<Offer, object, bool> m_OnFindById;

    [Token(Token = "0x4014C17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action<float, bool> m_OnRatingUpdated;

    [Token(Token = "0x4014C18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<Dictionary<string, float>> m_OnNodePriceUpdated;

    [Token(Token = "0x4014C19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<string> m_OnOfferRemoved;

    [Token(Token = "0x4014C1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public readonly CancellableFilters CancellableFilters;

    [Token(Token = "0x4014C1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly Dictionary<EBackendErrorCode, string> _errorKeys;

    [Token(Token = "0x4014C1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public readonly FilterRule DefaultFilterRule;

    [Token(Token = "0x4014C1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private readonly FilterRule _weaponBuildsFilterRule;

    [Token(Token = "0x4014C1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    public readonly FilterRule WishListFilterRule;

    [Token(Token = "0x4014C1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    private readonly FilterRule _myOffersFilterRule;

    [NonSerialized]
    [Token(Token = "0x4014C20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    public readonly BindableEvent<EViewListType> OnFilteredOffersCountChanged;

    [NonSerialized]
    [Token(Token = "0x4014C21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    public readonly BindableEvent<ERagFairStatus> OnStatusChanged;

    [Token(Token = "0x4014C22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x278")]
    private readonly List<Offer> _selectedOffers;

    [Token(Token = "0x4014C23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x280")]
    private readonly Cache _cachedInfo;

    [Token(Token = "0x4014C24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x288")]
    private readonly IEftSession _session;

    [Token(Token = "0x4014C25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x290")]
    private readonly Dictionary<EViewListType, FilterRule> _defaultRules;

    [Token(Token = "0x4014C26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x298")]
    private readonly Dictionary<EViewListType, FilterRule> _savedRules;

    [Token(Token = "0x4014C27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A0")]
    public OffersWithNodes Offers;

    [Token(Token = "0x4014C28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A8")]
    public OffersWithNodes MyOffersFiltered;

    [Token(Token = "0x4014C29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B0")]
    public OffersWithNodes WeaponBuildsFiltered;

    [Token(Token = "0x4014C2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B8")]
    public readonly Dictionary<EViewListType, string> LastSelectedIds;

    [Token(Token = "0x4014C2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C0")]
    public bool ForceNextUpdate;

    [Token(Token = "0x4014C2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C8")]
    private Profile _profile;

    [Token(Token = "0x4014C2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D0")]
    private Handbook _handbook;

    [Token(Token = "0x4014C2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D8")]
    private FilterRule _previousRule;

    [Token(Token = "0x4014C2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x350")]
    private string _backEndSelectedCategory;

    [Token(Token = "0x4014C30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x358")]
    private WishlistManager _wishlistManager;

    [Token(Token = "0x4014C31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x360")]
    private bool _uiStateWarmed;

    [Token(Token = "0x4014C32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x368")]
    private CancellationTokenSource _offerCancelTokenSource;

    [Token(Token = "0x4014C33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x370")]
    [CompilerGenerated]
    private ERagFairStatus Status__BackingField;

    [Token(Token = "0x4014C34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x374")]
    [CompilerGenerated]
    private int OffersPerPageCount__BackingField;

    [Token(Token = "0x4014C35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x378")]
    [CompilerGenerated]
    private bool IsRatingGrowing__BackingField;

    [Token(Token = "0x4014C36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x380")]
    [CompilerGenerated]
    private List<Offer> WeaponBuilds__BackingField;

    [Token(Token = "0x4014C37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x388")]
    [CompilerGenerated]
    private HandbookNodes Wishlist__BackingField;

    [Token(Token = "0x4014C38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x390")]
    [CompilerGenerated]
    private FilterRule FilterRule__BackingField;

    [Token(Token = "0x4014C39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x408")]
    [CompilerGenerated]
    private bool GettingOffers__BackingField;

    [Token(Token = "0x4014C3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x409")]
    [CompilerGenerated]
    private bool UpdatingCategories__BackingField;

    [Token(Token = "0x4014C3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40A")]
    [CompilerGenerated]
    private bool IsPurchaseInProgress__BackingField;

    [Token(Token = "0x4014C3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x410")]
    [CompilerGenerated]
    private List<Offer> MyOffers__BackingField;

    [Token(Token = "0x4014C3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x418")]
    private float _myRating;

    [Token(Token = "0x17003CE6")]
    public static Color RagfiarAttributeColor
    {
        [Token(Token = "0x60185F8")]
        [Address(RVA = "0x190D620", Offset = "0x190C020", VA = "0x18190D620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185F8 token=0x60185F8 RVA=0x190D620"); }
    }

    [Token(Token = "0x17003CE7")]
    public static RagfairSettings Settings
    {
        [Token(Token = "0x60185F9")]
        [Address(RVA = "0x190D640", Offset = "0x190C040", VA = "0x18190D640")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185F9 token=0x60185F9 RVA=0x190D640"); }
        [Token(Token = "0x60185FA")]
        [Address(RVA = "0x190D6A0", Offset = "0x190C0A0", VA = "0x18190D6A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185FA token=0x60185FA RVA=0x190D6A0"); }
    }

    [Token(Token = "0x17003CE8")]
    public static RagfairIconsLoader IconsLoader
    {
        [Token(Token = "0x60185FB")]
        [Address(RVA = "0x190D750", Offset = "0x190C150", VA = "0x18190D750")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185FB token=0x60185FB RVA=0x190D750"); }
        [Token(Token = "0x60185FC")]
        [Address(RVA = "0x190D7B0", Offset = "0x190C1B0", VA = "0x18190D7B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185FC token=0x60185FC RVA=0x190D7B0"); }
    }

    [Token(Token = "0x17003CE9")]
    public bool TraderOffersOnlyForced
    {
        [Token(Token = "0x6018617")]
        [Address(RVA = "0x190F390", Offset = "0x190DD90", VA = "0x18190F390")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018617 token=0x6018617 RVA=0x190F390"); }
    }

    [Token(Token = "0x17003CEA")]
    public string TraderOffersOnlyForcedTooltip
    {
        [Token(Token = "0x6018618")]
        [Address(RVA = "0x190F450", Offset = "0x190DE50", VA = "0x18190F450")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018618 token=0x6018618 RVA=0x190F450"); }
    }

    [Token(Token = "0x17003CEB")]
    public ERagFairStatus Status
    {
        [Token(Token = "0x6018619")]
        [Address(RVA = "0x190F5F0", Offset = "0x190DFF0", VA = "0x18190F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018619 nativeRVA=0x190F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Status__BackingField;
        }
        [Token(Token = "0x601861A")]
        [Address(RVA = "0x190F600", Offset = "0x190E000", VA = "0x18190F600")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601861A nativeRVA=0x190F600.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Status__BackingField = value;
        }
    }

    [Token(Token = "0x17003CEC")]
    public int OffersPerPageCount
    {
        [Token(Token = "0x601861B")]
        [Address(RVA = "0x190F610", Offset = "0x190E010", VA = "0x18190F610")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601861B nativeRVA=0x190F610.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OffersPerPageCount__BackingField;
        }
        [Token(Token = "0x601861C")]
        [Address(RVA = "0x190F620", Offset = "0x190E020", VA = "0x18190F620")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601861C nativeRVA=0x190F620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OffersPerPageCount__BackingField = value;
        }
    }

    [Token(Token = "0x17003CED")]
    public bool IsBuildFilterActive
    {
        [Token(Token = "0x601861D")]
        [Address(RVA = "0x190F630", Offset = "0x190E030", VA = "0x18190F630")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601861D token=0x601861D RVA=0x190F630"); }
    }

    [Token(Token = "0x17003CEE")]
    public bool IsRatingGrowing
    {
        [Token(Token = "0x601861E")]
        [Address(RVA = "0x190F660", Offset = "0x190E060", VA = "0x18190F660")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601861E nativeRVA=0x190F660.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsRatingGrowing__BackingField;
        }
        [Token(Token = "0x601861F")]
        [Address(RVA = "0x190F670", Offset = "0x190E070", VA = "0x18190F670")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601861F nativeRVA=0x190F670.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsRatingGrowing__BackingField = value;
        }
    }

    [Token(Token = "0x17003CEF")]
    public bool Available
    {
        [Token(Token = "0x6018620")]
        [Address(RVA = "0x190F680", Offset = "0x190E080", VA = "0x18190F680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018620 token=0x6018620 RVA=0x190F680"); }
    }

    [Token(Token = "0x17003CF0")]
    public bool Disabled
    {
        [Token(Token = "0x6018621")]
        [Address(RVA = "0x190F690", Offset = "0x190E090", VA = "0x18190F690")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018621 token=0x6018621 RVA=0x190F690"); }
    }

    [Token(Token = "0x17003CF1")]
    public List<Offer> WeaponBuilds
    {
        [Token(Token = "0x6018622")]
        [Address(RVA = "0x80B3B0", Offset = "0x809DB0", VA = "0x18080B3B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018622 nativeRVA=0x80B3B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeaponBuilds__BackingField;
        }
        [Token(Token = "0x6018623")]
        [Address(RVA = "0x80B3C0", Offset = "0x809DC0", VA = "0x18080B3C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018623 token=0x6018623 RVA=0x80B3C0"); }
    }

    [Token(Token = "0x17003CF2")]
    public HandbookNodes Wishlist
    {
        [Token(Token = "0x6018624")]
        [Address(RVA = "0x80B420", Offset = "0x809E20", VA = "0x18080B420")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018624 nativeRVA=0x80B420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Wishlist__BackingField;
        }
        [Token(Token = "0x6018625")]
        [Address(RVA = "0x80B430", Offset = "0x809E30", VA = "0x18080B430")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018625 token=0x6018625 RVA=0x80B430"); }
    }

    [Token(Token = "0x17003CF3")]
    public FilterRule FilterRule
    {
        [Token(Token = "0x6018626")]
        [Address(RVA = "0x190F6A0", Offset = "0x190E0A0", VA = "0x18190F6A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018626 token=0x6018626 RVA=0x190F6A0"); }
        [Token(Token = "0x6018627")]
        [Address(RVA = "0x190F700", Offset = "0x190E100", VA = "0x18190F700")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018627 token=0x6018627 RVA=0x190F700"); }
    }

    [Token(Token = "0x17003CF4")]
    public bool GettingOffers
    {
        [Token(Token = "0x6018628")]
        [Address(RVA = "0x190F7B0", Offset = "0x190E1B0", VA = "0x18190F7B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018628 nativeRVA=0x190F7B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GettingOffers__BackingField;
        }
        [Token(Token = "0x6018629")]
        [Address(RVA = "0x190F7C0", Offset = "0x190E1C0", VA = "0x18190F7C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06018629 nativeRVA=0x190F7C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GettingOffers__BackingField = value;
        }
    }

    [Token(Token = "0x17003CF5")]
    public bool UpdatingCategories
    {
        [Token(Token = "0x601862A")]
        [Address(RVA = "0x190F7D0", Offset = "0x190E1D0", VA = "0x18190F7D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601862A nativeRVA=0x190F7D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UpdatingCategories__BackingField;
        }
        [Token(Token = "0x601862B")]
        [Address(RVA = "0x190F7E0", Offset = "0x190E1E0", VA = "0x18190F7E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601862B nativeRVA=0x190F7E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UpdatingCategories__BackingField = value;
        }
    }

    [Token(Token = "0x17003CF6")]
    public bool IsPurchaseInProgress
    {
        [Token(Token = "0x601862C")]
        [Address(RVA = "0x190F7F0", Offset = "0x190E1F0", VA = "0x18190F7F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601862C nativeRVA=0x190F7F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsPurchaseInProgress__BackingField;
        }
        [Token(Token = "0x601862D")]
        [Address(RVA = "0x190F800", Offset = "0x190E200", VA = "0x18190F800")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601862D nativeRVA=0x190F800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsPurchaseInProgress__BackingField = value;
        }
    }

    [Token(Token = "0x17003CF7")]
    private List<Offer> MyOffers
    {
        [Token(Token = "0x601862E")]
        [Address(RVA = "0x80C120", Offset = "0x80AB20", VA = "0x18080C120")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601862E nativeRVA=0x80C120.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MyOffers__BackingField;
        }
        [Token(Token = "0x601862F")]
        [Address(RVA = "0x80C130", Offset = "0x80AB30", VA = "0x18080C130")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601862F token=0x601862F RVA=0x80C130"); }
    }

    [Token(Token = "0x17003CF8")]
    public int MyOffersCount
    {
        [Token(Token = "0x6018630")]
        [Address(RVA = "0x190F810", Offset = "0x190E210", VA = "0x18190F810")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018630 token=0x6018630 RVA=0x190F810"); }
    }

    [Token(Token = "0x17003CF9")]
    public int MaxOffersCount
    {
        [Token(Token = "0x6018631")]
        [Address(RVA = "0x190F860", Offset = "0x190E260", VA = "0x18190F860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018631 token=0x6018631 RVA=0x190F860"); }
    }

    [Token(Token = "0x17003CFA")]
    public ITradingSession TradingSession
    {
        [Token(Token = "0x6018632")]
        [Address(RVA = "0x80A620", Offset = "0x809020", VA = "0x18080A620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018632 token=0x6018632 RVA=0x80A620"); }
    }

    [Token(Token = "0x17003CFB")]
    public bool HasMinLevel
    {
        [Token(Token = "0x6018633")]
        [Address(RVA = "0x190F870", Offset = "0x190E270", VA = "0x18190F870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018633 token=0x6018633 RVA=0x190F870"); }
    }

    [Token(Token = "0x17003CFC")]
    public string CategoryName
    {
        [Token(Token = "0x6018634")]
        [Address(RVA = "0x190F940", Offset = "0x190E340", VA = "0x18190F940")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018634 token=0x6018634 RVA=0x190F940"); }
    }

    [Token(Token = "0x17003CFD")]
    public float MyRating
    {
        [Token(Token = "0x6018635")]
        [Address(RVA = "0x190FB70", Offset = "0x190E570", VA = "0x18190FB70")]
        get
        {
            // Reimplemented token=0x06018635 nativeRVA=0x190FB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._myRating;
        }
        [Token(Token = "0x6018636")]
        [Address(RVA = "0x190FB80", Offset = "0x190E580", VA = "0x18190FB80")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018636 token=0x6018636 RVA=0x190FB80"); }
    }

    [Token(Token = "0x140004EC")]
    public event Action<Offer, bool> OnOfferSelected
    {
        [Token(Token = "0x60185FD")]
        [Address(RVA = "0x190D870", Offset = "0x190C270", VA = "0x18190D870")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185FD token=0x60185FD RVA=0x190D870"); }
        [Token(Token = "0x60185FE")]
        [Address(RVA = "0x190D980", Offset = "0x190C380", VA = "0x18190D980")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185FE token=0x60185FE RVA=0x190D980"); }
    }

    [Token(Token = "0x140004ED")]
    public event Action OnSelectedOffersCleared
    {
        [Token(Token = "0x60185FF")]
        [Address(RVA = "0x190DA90", Offset = "0x190C490", VA = "0x18190DA90")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185FF token=0x60185FF RVA=0x190DA90"); }
        [Token(Token = "0x6018600")]
        [Address(RVA = "0x190DB80", Offset = "0x190C580", VA = "0x18190DB80")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018600 token=0x6018600 RVA=0x190DB80"); }
    }

    [Token(Token = "0x140004EE")]
    public event Action OnMoneySpend
    {
        [Token(Token = "0x6018601")]
        [Address(RVA = "0x190DC70", Offset = "0x190C670", VA = "0x18190DC70")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018601 token=0x6018601 RVA=0x190DC70"); }
        [Token(Token = "0x6018602")]
        [Address(RVA = "0x190DD60", Offset = "0x190C760", VA = "0x18190DD60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018602 token=0x6018602 RVA=0x190DD60"); }
    }

    [Token(Token = "0x140004EF")]
    public event Action<ESetFilterSource, bool, bool> OnFilterRuleChanged
    {
        [Token(Token = "0x6018603")]
        [Address(RVA = "0x190DE50", Offset = "0x190C850", VA = "0x18190DE50")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018603 token=0x6018603 RVA=0x190DE50"); }
        [Token(Token = "0x6018604")]
        [Address(RVA = "0x190DF60", Offset = "0x190C960", VA = "0x18190DF60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018604 token=0x6018604 RVA=0x190DF60"); }
    }

    [Token(Token = "0x140004F0")]
    public event Action<IEnumerable<string>, bool> OnOfferProcessing
    {
        [Token(Token = "0x6018605")]
        [Address(RVA = "0x190E070", Offset = "0x190CA70", VA = "0x18190E070")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018605 token=0x6018605 RVA=0x190E070"); }
        [Token(Token = "0x6018606")]
        [Address(RVA = "0x190E180", Offset = "0x190CB80", VA = "0x18190E180")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018606 token=0x6018606 RVA=0x190E180"); }
    }

    [Token(Token = "0x140004F1")]
    public event Action<bool> OnPurchaseProcessing
    {
        [Token(Token = "0x6018607")]
        [Address(RVA = "0x190E290", Offset = "0x190CC90", VA = "0x18190E290")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018607 token=0x6018607 RVA=0x190E290"); }
        [Token(Token = "0x6018608")]
        [Address(RVA = "0x190E3A0", Offset = "0x190CDA0", VA = "0x18190E3A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018608 token=0x6018608 RVA=0x190E3A0"); }
    }

    [Token(Token = "0x140004F2")]
    public event Action<Offer, int, string> OnYourOfferSold
    {
        [Token(Token = "0x6018609")]
        [Address(RVA = "0x190E4B0", Offset = "0x190CEB0", VA = "0x18190E4B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018609 token=0x6018609 RVA=0x190E4B0"); }
        [Token(Token = "0x601860A")]
        [Address(RVA = "0x190E5C0", Offset = "0x190CFC0", VA = "0x18190E5C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601860A token=0x601860A RVA=0x190E5C0"); }
    }

    [Token(Token = "0x140004F3")]
    public event Action<bool> OnGettingOffersProcessing
    {
        [Token(Token = "0x601860B")]
        [Address(RVA = "0x190E6D0", Offset = "0x190D0D0", VA = "0x18190E6D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601860B token=0x601860B RVA=0x190E6D0"); }
        [Token(Token = "0x601860C")]
        [Address(RVA = "0x190E7E0", Offset = "0x190D1E0", VA = "0x18190E7E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601860C token=0x601860C RVA=0x190E7E0"); }
    }

    [Token(Token = "0x140004F4")]
    public event Action<RagfairSearch> OnRagfairSearch
    {
        [Token(Token = "0x601860D")]
        [Address(RVA = "0x190E8F0", Offset = "0x190D2F0", VA = "0x18190E8F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601860D token=0x601860D RVA=0x190E8F0"); }
        [Token(Token = "0x601860E")]
        [Address(RVA = "0x190EA00", Offset = "0x190D400", VA = "0x18190EA00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601860E token=0x601860E RVA=0x190EA00"); }
    }

    [Token(Token = "0x140004F5")]
    public event Action<Offer, object, bool> OnFindById
    {
        [Token(Token = "0x601860F")]
        [Address(RVA = "0x190EB10", Offset = "0x190D510", VA = "0x18190EB10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601860F token=0x601860F RVA=0x190EB10"); }
        [Token(Token = "0x6018610")]
        [Address(RVA = "0x190EC20", Offset = "0x190D620", VA = "0x18190EC20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018610 token=0x6018610 RVA=0x190EC20"); }
    }

    [Token(Token = "0x140004F6")]
    public event Action<float, bool> OnRatingUpdated
    {
        [Token(Token = "0x6018611")]
        [Address(RVA = "0x190ED30", Offset = "0x190D730", VA = "0x18190ED30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018611 token=0x6018611 RVA=0x190ED30"); }
        [Token(Token = "0x6018612")]
        [Address(RVA = "0x190EE40", Offset = "0x190D840", VA = "0x18190EE40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018612 token=0x6018612 RVA=0x190EE40"); }
    }

    [Token(Token = "0x140004F7")]
    public event Action<Dictionary<string, float>> OnNodePriceUpdated
    {
        [Token(Token = "0x6018613")]
        [Address(RVA = "0x190EF50", Offset = "0x190D950", VA = "0x18190EF50")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018613 token=0x6018613 RVA=0x190EF50"); }
        [Token(Token = "0x6018614")]
        [Address(RVA = "0x190F060", Offset = "0x190DA60", VA = "0x18190F060")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018614 token=0x6018614 RVA=0x190F060"); }
    }

    [Token(Token = "0x140004F8")]
    public event Action<string> OnOfferRemoved
    {
        [Token(Token = "0x6018615")]
        [Address(RVA = "0x190F170", Offset = "0x190DB70", VA = "0x18190F170")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018615 token=0x6018615 RVA=0x190F170"); }
        [Token(Token = "0x6018616")]
        [Address(RVA = "0x190F280", Offset = "0x190DC80", VA = "0x18190F280")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018616 token=0x6018616 RVA=0x190F280"); }
    }

    [Token(Token = "0x6018637")]
    [Address(RVA = "0x190FC50", Offset = "0x190E650", VA = "0x18190FC50")]
    public RagFair(IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018637 token=0x6018637 RVA=0x190FC50");
    }

    [Token(Token = "0x6018638")]
    [Address(RVA = "0x1911790", Offset = "0x1910190", VA = "0x181911790")]
    private OffersWithNodes CreateOffersWithNodes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018638 token=0x6018638 RVA=0x1911790");
    }

    [Token(Token = "0x6018639")]
    [Address(RVA = "0x19118B0", Offset = "0x19102B0", VA = "0x1819118B0")]
    public OffersWithNodes GetMyOffersFiltered()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018639 token=0x6018639 RVA=0x19118B0");
    }

    [Token(Token = "0x601863A")]
    [Address(RVA = "0x19119A0", Offset = "0x19103A0", VA = "0x1819119A0")]
    public OffersWithNodes GetWeaponBuildsFiltered()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601863A token=0x601863A RVA=0x19119A0");
    }

    [Token(Token = "0x601863B")]
    [Address(RVA = "0x1911A90", Offset = "0x1910490", VA = "0x181911A90")]
    public static bool CanUseForBarterExchange(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601863B token=0x601863B RVA=0x1911A90");
    }

    [Token(Token = "0x601863C")]
    [Address(RVA = "0x1911AF0", Offset = "0x19104F0", VA = "0x181911AF0")]
    public static bool CanUseForBarterExchange(Item item, out string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601863C token=0x601863C RVA=0x1911AF0");
    }

    [Token(Token = "0x601863D")]
    [Address(RVA = "0x1911DC0", Offset = "0x19107C0", VA = "0x181911DC0")]
    public string GetFormattedStatusDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601863D token=0x601863D RVA=0x1911DC0");
    }

    [Token(Token = "0x601863E")]
    [Address(RVA = "0x1911DD0", Offset = "0x19107D0", VA = "0x181911DD0")]
    public string GetRawStatusDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601863E token=0x601863E RVA=0x1911DD0");
    }

    [Token(Token = "0x601863F")]
    [Address(RVA = "0x1911DE0", Offset = "0x19107E0", VA = "0x181911DE0")]
    private string GetStatusDescription(bool formatted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601863F token=0x601863F RVA=0x1911DE0");
    }

    [Token(Token = "0x6018640")]
    [Address(RVA = "0x1912160", Offset = "0x1910B60", VA = "0x181912160")]
    public bool CanBeSelectedAtRagfair(Item item, ItemController itemController, out string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018640 token=0x6018640 RVA=0x1912160");
    }

    [Token(Token = "0x6018641")]
    [Address(RVA = "0x1912560", Offset = "0x1910F60", VA = "0x181912560")]
    public void UpdateSettings(RagfairSettings settings, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018641 token=0x6018641 RVA=0x1912560");
    }

    [Token(Token = "0x6018642")]
    [Address(RVA = "0x19132D0", Offset = "0x1911CD0", VA = "0x1819132D0")]
    public void WarmupUiState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018642 token=0x6018642 RVA=0x19132D0");
    }

    [Token(Token = "0x6018643")]
    [Address(RVA = "0x1913A00", Offset = "0x1912400", VA = "0x181913A00")]
    private void NotificationReceivedHandler(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018643 token=0x6018643 RVA=0x1913A00");
    }

    [Token(Token = "0x6018644")]
    [Address(RVA = "0x1913DA0", Offset = "0x19127A0", VA = "0x181913DA0")]
    public void UpdateWishlist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018644 token=0x6018644 RVA=0x1913DA0");
    }

    [Token(Token = "0x6018645")]
    [Address(RVA = "0x19144E0", Offset = "0x1912EE0", VA = "0x1819144E0")]
    private void UpdateRagfairStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018645 token=0x6018645 RVA=0x19144E0");
    }

    [Token(Token = "0x6018646")]
    [Address(RVA = "0x19146E0", Offset = "0x19130E0", VA = "0x1819146E0")]
    private static string GetFilterName(EViewListType viewListType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018646 token=0x6018646 RVA=0x19146E0");
    }

    [Token(Token = "0x6018647")]
    [Address(RVA = "0x19147A0", Offset = "0x19131A0", VA = "0x1819147A0")]
    private FilterRule GetPreferredRule(EViewListType viewListType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018647 token=0x6018647 RVA=0x19147A0");
    }

    [Token(Token = "0x6018648")]
    [Address(RVA = "0x1914A30", Offset = "0x1913430", VA = "0x181914A30")]
    private void HandleDefaultFilter(EViewListType viewListType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018648 token=0x6018648 RVA=0x1914A30");
    }

    [Token(Token = "0x6018649")]
    [Address(RVA = "0x1914B40", Offset = "0x1913540", VA = "0x181914B40")]
    public void AddSearchesInRule(FilterRule rule, bool setRule)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018649 token=0x6018649 RVA=0x1914B40");
    }

    [Token(Token = "0x601864A")]
    [Address(RVA = "0x1915090", Offset = "0x1913A90", VA = "0x181915090")]
    public void SetMyRating(float rating, bool isGrowing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601864A token=0x601864A RVA=0x1915090");
    }

    [Token(Token = "0x601864B")]
    [Address(RVA = "0x19150C0", Offset = "0x1913AC0", VA = "0x1819150C0")]
    public void OfferSold(Offer offer, int count, string handbookId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601864B token=0x601864B RVA=0x19150C0");
    }

    [Token(Token = "0x601864C")]
    [Address(RVA = "0x1915150", Offset = "0x1913B50", VA = "0x181915150")]
    [AsyncStateMachine(typeof(_003CGetOffers_003Ed__171))]
    public Task<Result<OffersData>> GetOffers(bool updateCategories, FilterRule filterRule)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601864C token=0x601864C RVA=0x1915150");
    }

    [Token(Token = "0x601864D")]
    [Address(RVA = "0x19153B0", Offset = "0x1913DB0", VA = "0x1819153B0")]
    private (int, string) ProceedWithOffers(
        OffersList result,
        Dictionary<string, int> buildItems,
        bool updateCategories,
        bool updateOffersCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601864D token=0x601864D RVA=0x19153B0");
    }

    [Token(Token = "0x601864E")]
    [Address(RVA = "0x1915C20", Offset = "0x1914620", VA = "0x181915C20")]
    private void ProceedOffersErrors(Result<OffersList> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601864E token=0x601864E RVA=0x1915C20");
    }

    [Token(Token = "0x601864F")]
    [Address(RVA = "0x1915EE0", Offset = "0x19148E0", VA = "0x181915EE0")]
    private void HandleNewOffers(
        ICollection<Offer> newOffers,
        bool updateCategories,
        bool updateOffersCount,
        Dictionary<string, int> newCategories
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601864F token=0x601864F RVA=0x1915EE0");
    }

    [Token(Token = "0x6018650")]
    [Address(RVA = "0x1916840", Offset = "0x1915240", VA = "0x181916840")]
    public void UpdateMyOffers(Offer[] newOffers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018650 token=0x6018650 RVA=0x1916840");
    }

    [Token(Token = "0x6018651")]
    [Address(RVA = "0x19169C0", Offset = "0x19153C0", VA = "0x1819169C0")]
    public void UpdateMyOffersProfileIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018651 token=0x6018651 RVA=0x19169C0");
    }

    [Token(Token = "0x6018652")]
    [Address(RVA = "0x1916C10", Offset = "0x1915610", VA = "0x181916C10")]
    public void FilterMyOffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018652 token=0x6018652 RVA=0x1916C10");
    }

    [Token(Token = "0x6018653")]
    [Address(RVA = "0x1916C50", Offset = "0x1915650", VA = "0x181916C50")]
    public void FilterWeaponBuildOffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018653 token=0x6018653 RVA=0x1916C50");
    }

    [Token(Token = "0x6018654")]
    [Address(RVA = "0x1916C90", Offset = "0x1915690", VA = "0x181916C90")]
    private void FilterNodes(EViewListType type, OffersWithNodes filteredList, List<Offer> cachedNodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018654 token=0x6018654 RVA=0x1916C90");
    }

    [Token(Token = "0x6018655")]
    [Address(RVA = "0x19177B0", Offset = "0x19161B0", VA = "0x1819177B0")]
    private IEnumerable<Offer> OrderOffers(IOrderedEnumerable<Offer> offers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018655 token=0x6018655 RVA=0x19177B0");
    }

    [Token(Token = "0x6018656")]
    [Address(RVA = "0x19185E0", Offset = "0x1916FE0", VA = "0x1819185E0")]
    private bool IsOfferAcceptable(Offer offer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018656 token=0x6018656 RVA=0x19185E0");
    }

    [Token(Token = "0x6018657")]
    [Address(RVA = "0x19196E0", Offset = "0x19180E0", VA = "0x1819196E0")]
    private void SelectOffer(Offer offer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018657 token=0x6018657 RVA=0x19196E0");
    }

    [Token(Token = "0x6018658")]
    [Address(RVA = "0x19197B0", Offset = "0x19181B0", VA = "0x1819197B0")]
    private void DeselectOffer(Offer offer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018658 token=0x6018658 RVA=0x19197B0");
    }

    [Token(Token = "0x6018659")]
    [Address(RVA = "0x1919880", Offset = "0x1918280", VA = "0x181919880")]
    public void SwitchOfferSelection(Offer offer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018659 token=0x6018659 RVA=0x1919880");
    }

    [Token(Token = "0x601865A")]
    [Address(RVA = "0x19198D0", Offset = "0x19182D0", VA = "0x1819198D0")]
    public bool IsSelected(Offer offer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601865A token=0x601865A RVA=0x19198D0");
    }

    [Token(Token = "0x601865B")]
    [Address(RVA = "0x1919980", Offset = "0x1918380", VA = "0x181919980")]
    public void ClearCachedInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601865B token=0x601865B RVA=0x1919980");
    }

    [Token(Token = "0x601865C")]
    [Address(RVA = "0x1919A20", Offset = "0x1918420", VA = "0x181919A20")]
    private void UpdateCategories(OffersWithNodes offers, Dictionary<string, int> categories)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601865C token=0x601865C RVA=0x1919A20");
    }

    [Token(Token = "0x601865D")]
    [Address(RVA = "0x1919AB0", Offset = "0x19184B0", VA = "0x181919AB0")]
    private static void UpdateNodes(HandbookNodes nodes, Dictionary<string, int> categories)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601865D token=0x601865D RVA=0x1919AB0");
    }

    [Token(Token = "0x601865E")]
    [Address(RVA = "0x191A190", Offset = "0x1918B90", VA = "0x18191A190")]
    public void AddMyOffers(Offer[] offers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601865E token=0x601865E RVA=0x191A190");
    }

    [Token(Token = "0x601865F")]
    [Address(RVA = "0x191A290", Offset = "0x1918C90", VA = "0x18191A290")]
    private void UpdateOfferTimers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601865F token=0x601865F RVA=0x191A290");
    }

    [Token(Token = "0x6018660")]
    [Address(RVA = "0x191A2A0", Offset = "0x1918CA0", VA = "0x18191A2A0")]
    private void ClearOfferTimers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018660 token=0x6018660 RVA=0x191A2A0");
    }

    [Token(Token = "0x6018661")]
    [Address(RVA = "0x191A360", Offset = "0x1918D60", VA = "0x18191A360")]
    private void SetTimersForMyOffers(IEnumerable<Offer> offers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018661 token=0x6018661 RVA=0x191A360");
    }

    [Token(Token = "0x6018662")]
    [Address(RVA = "0x191A890", Offset = "0x1919290", VA = "0x18191A890")]
    [AsyncStateMachine(typeof(_003CStartZeroTimer_003Ed__193))]
    private Task StartZeroTimer(Offer offer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018662 token=0x6018662 RVA=0x191A890");
    }

    [Token(Token = "0x6018663")]
    [Address(RVA = "0x191AA90", Offset = "0x1919490", VA = "0x18191AA90")]
    [AsyncStateMachine(typeof(_003CStartHourTimer_003Ed__194))]
    private Task StartHourTimer(Offer timeOffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018663 token=0x6018663 RVA=0x191AA90");
    }

    [Token(Token = "0x6018664")]
    [Address(RVA = "0x191AC90", Offset = "0x1919690", VA = "0x18191AC90")]
    [AsyncStateMachine(typeof(_003CExpirationAwaiter_003Ed__195))]
    private Task<bool> ExpirationAwaiter(float timeSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018664 token=0x6018664 RVA=0x191AC90");
    }

    [Token(Token = "0x6018665")]
    [Address(RVA = "0x191AE40", Offset = "0x1919840", VA = "0x18191AE40")]
    public void GetMarketPrices(string templateId, Action<ItemMarketPrices> prices)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018665 token=0x6018665 RVA=0x191AE40");
    }

    [Token(Token = "0x6018666")]
    [Address(RVA = "0x191AFF0", Offset = "0x19199F0", VA = "0x18191AFF0")]
    public Task<IResult> Purchase(CommoditiesToPurchase purchases)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018666 token=0x6018666 RVA=0x191AFF0");
    }

    [Token(Token = "0x6018667")]
    [Address(RVA = "0x191B260", Offset = "0x1919C60", VA = "0x18191B260")]
    [AsyncStateMachine(typeof(_003CPurchaseInternal_003Ed__198))]
    private Task<IResult> PurchaseInternal(CommoditiesToPurchase purchases, string[] offerIds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018667 token=0x6018667 RVA=0x191B260");
    }

    [Token(Token = "0x6018668")]
    [Address(RVA = "0x191B4A0", Offset = "0x1919EA0", VA = "0x18191B4A0")]
    public void AddOffer(bool sellInOnePiece, string[] items, BarterTemplate[] requirements, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018668 token=0x6018668 RVA=0x191B4A0");
    }

    [Token(Token = "0x6018669")]
    [Address(RVA = "0x191B6C0", Offset = "0x191A0C0", VA = "0x18191B6C0")]
    public void RemoveOfferFromList(string offerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018669 token=0x6018669 RVA=0x191B6C0");
    }

    [Token(Token = "0x601866A")]
    [Address(RVA = "0x191BA30", Offset = "0x191A430", VA = "0x18191BA30")]
    public void RemoveOffer(Offer offer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601866A token=0x601866A RVA=0x191BA30");
    }

    [Token(Token = "0x601866B")]
    [Address(RVA = "0x191BBF0", Offset = "0x191A5F0", VA = "0x18191BBF0")]
    public void RenewOffer(Offer offer, bool priority, int renewTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601866B token=0x601866B RVA=0x191BBF0");
    }

    [Token(Token = "0x601866C")]
    [Address(RVA = "0x191BF00", Offset = "0x191A900", VA = "0x18191BF00")]
    public void ReportOffer([NotNull] Offer offer, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601866C token=0x601866C RVA=0x191BF00");
    }

    [Token(Token = "0x601866D")]
    [Address(RVA = "0x191C000", Offset = "0x191AA00", VA = "0x18191C000")]
    private void BeginPurchaseProcessing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601866D token=0x601866D RVA=0x191C000");
    }

    [Token(Token = "0x601866E")]
    [Address(RVA = "0x191C030", Offset = "0x191AA30", VA = "0x18191C030")]
    private void EndPurchaseProcessing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601866E token=0x601866E RVA=0x191C030");
    }

    [Token(Token = "0x601866F")]
    [Address(RVA = "0x191C060", Offset = "0x191AA60", VA = "0x18191C060")]
    private void ProcessOffer(string offerId, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601866F token=0x601866F RVA=0x191C060");
    }

    [Token(Token = "0x6018670")]
    [Address(RVA = "0xE00640", Offset = "0xDFF040", VA = "0x180E00640")]
    private void ProcessOffer(IEnumerable<string> offerIds, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018670 token=0x6018670 RVA=0xE00640");
    }

    [Token(Token = "0x6018671")]
    [Address(RVA = "0x191C100", Offset = "0x191AB00", VA = "0x18191C100")]
    public void AddToWishList(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018671 token=0x6018671 RVA=0x191C100");
    }

    [Token(Token = "0x6018672")]
    [Address(RVA = "0x191C220", Offset = "0x191AC20", VA = "0x18191C220")]
    public void RemoveFromWishList(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018672 token=0x6018672 RVA=0x191C220");
    }

    [Token(Token = "0x6018673")]
    [Address(RVA = "0x191C270", Offset = "0x191AC70", VA = "0x18191C270")]
    private void ClearWishListCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018673 token=0x6018673 RVA=0x191C270");
    }

    [Token(Token = "0x6018674")]
    [Address(RVA = "0x191C6A0", Offset = "0x191B0A0", VA = "0x18191C6A0")]
    public void SetFilterRule(
        FilterRule rule,
        bool clear,
        bool updateCategories = true,
        ESetFilterSource source = ESetFilterSource.FilterWindow
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018674 token=0x6018674 RVA=0x191C6A0");
    }

    [Token(Token = "0x6018675")]
    [Address(RVA = "0x191CE30", Offset = "0x191B830", VA = "0x18191CE30")]
    private void AddCancellableFilter(EFilterType type, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018675 token=0x6018675 RVA=0x191CE30");
    }

    [Token(Token = "0x6018676")]
    [Address(RVA = "0x191D1B0", Offset = "0x191BBB0", VA = "0x18191D1B0")]
    public void RemoveCancellableFilter(CancellableFilter filter, bool sendCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018676 token=0x6018676 RVA=0x191D1B0");
    }

    [Token(Token = "0x6018677")]
    [Address(RVA = "0x191D660", Offset = "0x191C060", VA = "0x18191D660")]
    public void ApplyRule(EViewListType listType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018677 token=0x6018677 RVA=0x191D660");
    }

    [Token(Token = "0x6018678")]
    [Address(RVA = "0x191D8D0", Offset = "0x191C2D0", VA = "0x18191D8D0")]
    public void ForceSetFilterRule(FilterRule newRule)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018678 token=0x6018678 RVA=0x191D8D0");
    }

    [Token(Token = "0x6018679")]
    [Address(RVA = "0x191DAE0", Offset = "0x191C4E0", VA = "0x18191DAE0")]
    private FilterRule NormalizeFilterRule(FilterRule rule)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018679 token=0x6018679 RVA=0x191DAE0");
    }

    [Token(Token = "0x601867A")]
    [Address(RVA = "0x191DB60", Offset = "0x191C560", VA = "0x18191DB60")]
    private bool IsForcedTraderOffersFilter(EFilterType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601867A token=0x601867A RVA=0x191DB60");
    }

    [Token(Token = "0x601867B")]
    [Address(RVA = "0x191DB90", Offset = "0x191C590", VA = "0x18191DB90")]
    public void SaveRuleAsDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601867B token=0x601867B RVA=0x191DB90");
    }

    [Token(Token = "0x601867C")]
    [Address(RVA = "0x191DF60", Offset = "0x191C960", VA = "0x18191DF60")]
    public void ClearSavedFilters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601867C token=0x601867C RVA=0x191DF60");
    }

    [Token(Token = "0x601867D")]
    [Address(RVA = "0x191E000", Offset = "0x191CA00", VA = "0x18191E000")]
    public void ExternalRagfairSearch([CanBeNull] RagfairSearch search)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601867D token=0x601867D RVA=0x191E000");
    }

    [Token(Token = "0x601867E")]
    [Address(RVA = "0x191E020", Offset = "0x191CA20", VA = "0x18191E020")]
    public void SetSearch(RagfairSearch search, bool sendBackendData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601867E token=0x601867E RVA=0x191E020");
    }

    [Token(Token = "0x601867F")]
    [Address(RVA = "0x191E190", Offset = "0x191CB90", VA = "0x18191E190")]
    private void SetSearches(EViewListType viewListType, RagfairSearch[] searches, bool sendBackendData, out FilterRule newRule)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601867F token=0x601867F RVA=0x191E190");
    }

    [Token(Token = "0x6018680")]
    [Address(RVA = "0x191FBC0", Offset = "0x191E5C0", VA = "0x18191FBC0")]
    private void SaveFilter(FilterRule rule)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018680 token=0x6018680 RVA=0x191FBC0");
    }

    [Token(Token = "0x6018681")]
    [Address(RVA = "0x191FDA0", Offset = "0x191E7A0", VA = "0x18191FDA0")]
    private FilterRule OnFilterRemoved(EFilterType filterType, FilterRule resetRule, bool sendCallback, bool displayChange = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018681 token=0x6018681 RVA=0x191FDA0");
    }

    [Token(Token = "0x6018682")]
    [Address(RVA = "0x1920AE0", Offset = "0x191F4E0", VA = "0x181920AE0")]
    public void RefreshItemPrices()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018682 token=0x6018682 RVA=0x1920AE0");
    }

    [Token(Token = "0x6018683")]
    [Address(RVA = "0x1920C00", Offset = "0x191F600", VA = "0x181920C00")]
    public void ClearOffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018683 token=0x6018683 RVA=0x1920C00");
    }

    [Token(Token = "0x6018684")]
    [Address(RVA = "0x1920CE0", Offset = "0x191F6E0", VA = "0x181920CE0")]
    public int GetMaxOffersCount(float rating)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018684 token=0x6018684 RVA=0x1920CE0");
    }

    [Token(Token = "0x6018685")]
    [Address(RVA = "0x1920EE0", Offset = "0x191F8E0", VA = "0x181920EE0")]
    public bool OfferAlreadyReported(long offerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018685 token=0x6018685 RVA=0x1920EE0");
    }

    [Token(Token = "0x6018686")]
    [Address(RVA = "0x1920F50", Offset = "0x191F950", VA = "0x181920F50")]
    public static bool IsAddOffersTemporaryDisabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018686 token=0x6018686 RVA=0x1920F50");
    }

    [Token(Token = "0x6018687")]
    [Address(RVA = "0x1921080", Offset = "0x191FA80", VA = "0x181921080")]
    public static string GetAddOffersTempDisabledText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018687 token=0x6018687 RVA=0x1921080");
    }

    [Token(Token = "0x6018688")]
    [Address(RVA = "0x1921270", Offset = "0x191FC70", VA = "0x181921270")]
    public bool IsCategoryOrItemLockedByLevelRecursive(string id, out int unlockLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018688 token=0x6018688 RVA=0x1921270");
    }

    [Token(Token = "0x6018689")]
    [Address(RVA = "0x1921330", Offset = "0x191FD30", VA = "0x181921330")]
    public static bool IsCategoryOrItemLockedByLevelRecursive(string id, int playerLevel, Handbook handbook, out int unlockLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018689 token=0x6018689 RVA=0x1921330");
    }

    [Token(Token = "0x601868A")]
    [Address(RVA = "0x1921460", Offset = "0x191FE60", VA = "0x181921460")]
    public static bool IsCategoryOrItemLockedByLevel(string id, int playerLevel, Handbook handbook, out int level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601868A token=0x601868A RVA=0x1921460");
    }

    [Token(Token = "0x601868B")]
    [Address(RVA = "0x19215B0", Offset = "0x191FFB0", VA = "0x1819215B0")]
    public bool IsCategoryOrItemLockedByLevel(string id, out int unlockLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601868B token=0x601868B RVA=0x19215B0");
    }

    [Token(Token = "0x601868C")]
    [Address(RVA = "0x1921670", Offset = "0x1920070", VA = "0x181921670")]
    public bool ShouldShowCategoryOrItemLevelLock(string id, out int unlockLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601868C token=0x601868C RVA=0x1921670");
    }

    [Token(Token = "0x601868D")]
    [Address(RVA = "0x1921750", Offset = "0x1920150", VA = "0x181921750")]
    public bool IsItemOrChildLockedByLevelRecursive(Item item, out int unlockLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601868D token=0x601868D RVA=0x1921750");
    }

    [Token(Token = "0x601868E")]
    [Address(RVA = "0x1921810", Offset = "0x1920210", VA = "0x181921810")]
    public static bool IsItemOrChildLockedByLevelRecursive(Item item, int playerLevel, Handbook handbook, out int unlockLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601868E token=0x601868E RVA=0x1921810");
    }

    [Token(Token = "0x601868F")]
    [Address(RVA = "0x1921CB0", Offset = "0x19206B0", VA = "0x181921CB0")]
    public static string GetLocalizedLevelLockHint(int level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601868F token=0x601868F RVA=0x1921CB0");
    }

    [Token(Token = "0x6018690")]
    [Address(RVA = "0x1921DB0", Offset = "0x19207B0", VA = "0x181921DB0")]
    private void ValidateOffersMaxRestriction(IEnumerable<Offer> offers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018690 token=0x6018690 RVA=0x1921DB0");
    }

    [Token(Token = "0x6018691")]
    [Address(RVA = "0x19220C0", Offset = "0x1920AC0", VA = "0x1819220C0")]
    static RagFair()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018691 token=0x6018691 RVA=0x19220C0");
    }

    [Token(Token = "0x6018692")]
    [Address(RVA = "0x1922240", Offset = "0x1920C40", VA = "0x181922240")]
    [CompilerGenerated]
    private bool _003Cget_CategoryName_003Eb__145_0(HandbookData category)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018692 token=0x6018692 RVA=0x1922240");
    }

    [Token(Token = "0x6018693")]
    [Address(RVA = "0x190F620", Offset = "0x190E020", VA = "0x18190F620")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__150_0(int x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018693 token=0x6018693 RVA=0x190F620");
    }

    [Token(Token = "0x6018694")]
    [Address(RVA = "0x1922330", Offset = "0x1920D30", VA = "0x181922330")]
    [CompilerGenerated]
    private void _003CWarmupUiState_003Eb__161_0(int _, int _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018694 token=0x6018694 RVA=0x1922330");
    }

    [Token(Token = "0x6018695")]
    [Address(RVA = "0x1922340", Offset = "0x1920D40", VA = "0x181922340")]
    [CompilerGenerated]
    private void _003CWarmupUiState_003Eb__161_1(EBanType banType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018695 token=0x6018695 RVA=0x1922340");
    }

    [Token(Token = "0x6018696")]
    [Address(RVA = "0x1922350", Offset = "0x1920D50", VA = "0x181922350")]
    [CompilerGenerated]
    private static void _003CAddSearchesInRule_003Eg__AddSearch_007C168_0(
        EFilterType type,
        int value,
        int defaultValue,
        ref _003C_003Ec__DisplayClass168_0 P_3
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018696 token=0x6018696 RVA=0x1922350");
    }

    [Token(Token = "0x6018697")]
    [Address(RVA = "0x1922450", Offset = "0x1920E50", VA = "0x181922450")]
    [CompilerGenerated]
    private bool _003CIsOfferAcceptable_003Eb__181_0(IExchangeRequirement x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018697 token=0x6018697 RVA=0x1922450");
    }

    [Token(Token = "0x6018698")]
    [Address(RVA = "0x1922520", Offset = "0x1920F20", VA = "0x181922520")]
    [CompilerGenerated]
    private CancellableFilter _003CRemoveCancellableFilter_003Eb__213_0(EFilterType item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018698 token=0x6018698 RVA=0x1922520");
    }

    [Token(Token = "0x6018699")]
    [Address(RVA = "0x1922600", Offset = "0x1921000", VA = "0x181922600")]
    [CompilerGenerated]
    private void _003CRefreshItemPrices_003Eb__225_0(Result<Dictionary<string, float>> prices)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018699 token=0x6018699 RVA=0x1922600");
    }
}
