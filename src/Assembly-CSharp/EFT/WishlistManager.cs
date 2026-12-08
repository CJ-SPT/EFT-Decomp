// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using EFT.Communications;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using EFT.Settings.Game;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001AC1")]
public sealed class WishlistManager
{
    [Serializable]
    [Token(Token = "0x2001AC2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4009C47")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4009C48")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<MongoID, byte>, MongoID> _003C_003E9__27_0;

        [Token(Token = "0x4009C49")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<MongoID, byte>, EWishlistGroup> _003C_003E9__27_1;

        [Token(Token = "0x4009C4A")]
        [FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<MongoID, EWishlistGroup>, MongoID> _003C_003E9__27_2;

        [Token(Token = "0x4009C4B")]
        [FieldOffset(Offset = "0x20")]
        public static Func<KeyValuePair<MongoID, EWishlistGroup>, EWishlistGroup> _003C_003E9__27_3;

        [Token(Token = "0x600AF53")]
        [Address(RVA = "0x803860", Offset = "0x802260", VA = "0x180803860")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF53 token=0x600AF53 RVA=0x803860");
        }

        [Token(Token = "0x600AF54")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF54 token=0x600AF54 RVA=0x6C2000");
        }

        [Token(Token = "0x600AF55")]
        [Address(RVA = "0x803900", Offset = "0x802300", VA = "0x180803900")]
        internal MongoID _003C_002Ector_003Eb__27_0(KeyValuePair<MongoID, byte> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF55 token=0x600AF55 RVA=0x803900");
        }

        [Token(Token = "0x600AF56")]
        [Address(RVA = "0x803950", Offset = "0x802350", VA = "0x180803950")]
        internal EWishlistGroup _003C_002Ector_003Eb__27_1(KeyValuePair<MongoID, byte> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF56 token=0x600AF56 RVA=0x803950");
        }

        [Token(Token = "0x600AF57")]
        [Address(RVA = "0x8039D0", Offset = "0x8023D0", VA = "0x1808039D0")]
        internal MongoID _003C_002Ector_003Eb__27_2(KeyValuePair<MongoID, EWishlistGroup> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF57 token=0x600AF57 RVA=0x8039D0");
        }

        [Token(Token = "0x600AF58")]
        [Address(RVA = "0x803A20", Offset = "0x802420", VA = "0x180803A20")]
        internal EWishlistGroup _003C_002Ector_003Eb__27_3(KeyValuePair<MongoID, EWishlistGroup> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF58 token=0x600AF58 RVA=0x803A20");
        }
    }

    [Token(Token = "0x2001AC3")]
    [CompilerGenerated]
    private sealed class _003CGetHideoutQolItemsEnumerator_003Ed__40
        : IEnumerable<MongoID>,
            IEnumerable,
            IEnumerator<MongoID>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4009C4C")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4009C4D")]
        [FieldOffset(Offset = "0x18")]
        private MongoID _003C_003E2__current;

        [Token(Token = "0x4009C4E")]
        [FieldOffset(Offset = "0x30")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4009C4F")]
        [FieldOffset(Offset = "0x38")]
        public WishlistManager _003C_003E4__this;

        [Token(Token = "0x4009C50")]
        [FieldOffset(Offset = "0x40")]
        private HideoutRepresentation _003Chideout_003E5__2;

        [Token(Token = "0x4009C51")]
        [FieldOffset(Offset = "0x48")]
        private List<AreaData>.Enumerator _003C_003E7__wrap2;

        [Token(Token = "0x4009C52")]
        [FieldOffset(Offset = "0x60")]
        private IEnumerator<Requirement> _003C_003E7__wrap3;

        [Token(Token = "0x4009C53")]
        [FieldOffset(Offset = "0x68")]
        private IEnumerator<ProductionScheme> _003C_003E7__wrap4;

        [Token(Token = "0x4009C54")]
        [FieldOffset(Offset = "0x70")]
        private IEnumerator<ItemRequirement> _003C_003E7__wrap5;

        [Token(Token = "0x170019E7")]
        private MongoID System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EMongoID_003E_002ECurrent
        {
            [Token(Token = "0x600AF60")]
            [Address(RVA = "0x760320", Offset = "0x75ED20", VA = "0x180760320", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF60 token=0x600AF60 RVA=0x760320"); }
        }

        [Token(Token = "0x170019E8")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600AF62")]
            [Address(RVA = "0x804C30", Offset = "0x803630", VA = "0x180804C30", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF62 token=0x600AF62 RVA=0x804C30"); }
        }

        [Token(Token = "0x600AF59")]
        [Address(RVA = "0x803A60", Offset = "0x802460", VA = "0x180803A60")]
        [DebuggerHidden]
        public _003CGetHideoutQolItemsEnumerator_003Ed__40(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF59 token=0x600AF59 RVA=0x803A60");
        }

        [Token(Token = "0x600AF5A")]
        [Address(RVA = "0x803A80", Offset = "0x802480", VA = "0x180803A80", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF5A token=0x600AF5A RVA=0x803A80");
        }

        [Token(Token = "0x600AF5B")]
        [Address(RVA = "0x803E10", Offset = "0x802810", VA = "0x180803E10", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF5B token=0x600AF5B RVA=0x803E10");
        }

        [Token(Token = "0x600AF5C")]
        [Address(RVA = "0x804A80", Offset = "0x803480", VA = "0x180804A80")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF5C token=0x600AF5C RVA=0x804A80");
        }

        [Token(Token = "0x600AF5D")]
        [Address(RVA = "0x804AD0", Offset = "0x8034D0", VA = "0x180804AD0")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF5D token=0x600AF5D RVA=0x804AD0");
        }

        [Token(Token = "0x600AF5E")]
        [Address(RVA = "0x804B30", Offset = "0x803530", VA = "0x180804B30")]
        private void _003C_003Em__Finally3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF5E token=0x600AF5E RVA=0x804B30");
        }

        [Token(Token = "0x600AF5F")]
        [Address(RVA = "0x804B90", Offset = "0x803590", VA = "0x180804B90")]
        private void _003C_003Em__Finally4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF5F token=0x600AF5F RVA=0x804B90");
        }

        [Token(Token = "0x600AF61")]
        [Address(RVA = "0x804BF0", Offset = "0x8035F0", VA = "0x180804BF0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF61 token=0x600AF61 RVA=0x804BF0");
        }

        [Token(Token = "0x600AF63")]
        [Address(RVA = "0x804C90", Offset = "0x803690", VA = "0x180804C90", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<MongoID> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EMongoID_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF63 token=0x600AF63 RVA=0x804C90");
        }

        [Token(Token = "0x600AF64")]
        [Address(RVA = "0x804C90", Offset = "0x803690", VA = "0x180804C90", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF64 token=0x600AF64 RVA=0x804C90");
        }
    }

    [Token(Token = "0x4009C3E")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<MongoID, EWishlistGroup> m_OnAddInWishlist;

    [Token(Token = "0x4009C3F")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<MongoID, EWishlistGroup> m_OnRemoveFromWishlist;

    [Token(Token = "0x4009C40")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<MongoID, EWishlistGroup> m_OnChangeGroup;

    [Token(Token = "0x4009C41")]
    [FieldOffset(Offset = "0x0")]
    private static readonly LocalizedErrorWithKey _alreadyInWishlistError;

    [Token(Token = "0x4009C42")]
    [FieldOffset(Offset = "0x8")]
    private static readonly LocalizedErrorWithKey _notInWishlistError;

    [Token(Token = "0x4009C43")]
    [FieldOffset(Offset = "0x10")]
    private static readonly LocalizedErrorWithKey _wishlistLimitReachedError;

    [Token(Token = "0x4009C44")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<MongoID, EWishlistGroup> _userItems;

    [Token(Token = "0x4009C45")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<MongoID, EWishlistGroup> _wishlistItems;

    [Token(Token = "0x4009C46")]
    [FieldOffset(Offset = "0x38")]
    private readonly Dictionary<MongoID, Item> _cachedRecipesResults;

    [Token(Token = "0x170019E1")]
    public IReadOnlyDictionary<MongoID, EWishlistGroup> UserItems
    {
        [Token(Token = "0x600AF3D")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF3D token=0x600AF3D RVA=0x7246A0"); }
    }

    [Token(Token = "0x170019E2")]
    private static WishlistSettings WishlistSettings
    {
        [Token(Token = "0x600AF3E")]
        [Address(RVA = "0x800710", Offset = "0x7FF110", VA = "0x180800710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF3E token=0x600AF3E RVA=0x800710"); }
    }

    [Token(Token = "0x170019E3")]
    private static int MaxWishlistItemsCount
    {
        [Token(Token = "0x600AF3F")]
        [Address(RVA = "0x8007F0", Offset = "0x7FF1F0", VA = "0x1808007F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF3F token=0x600AF3F RVA=0x8007F0"); }
    }

    [Token(Token = "0x170019E4")]
    private static GameSettingsGroup.EAutoAddToWishlist AutoAddHideoutOption
    {
        [Token(Token = "0x600AF40")]
        [Address(RVA = "0x800910", Offset = "0x7FF310", VA = "0x180800910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF40 token=0x600AF40 RVA=0x800910"); }
    }

    [Token(Token = "0x170019E5")]
    private static bool AutoAddZones
    {
        [Token(Token = "0x600AF41")]
        [Address(RVA = "0x8009C0", Offset = "0x7FF3C0", VA = "0x1808009C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF41 token=0x600AF41 RVA=0x8009C0"); }
    }

    [Token(Token = "0x170019E6")]
    private static bool AutoAddRecipes
    {
        [Token(Token = "0x600AF42")]
        [Address(RVA = "0x800A10", Offset = "0x7FF410", VA = "0x180800A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF42 token=0x600AF42 RVA=0x800A10"); }
    }

    [Token(Token = "0x140001D5")]
    public event Action<MongoID, EWishlistGroup> OnAddInWishlist
    {
        [Token(Token = "0x600AF37")]
        [Address(RVA = "0x8000B0", Offset = "0x7FEAB0", VA = "0x1808000B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF37 token=0x600AF37 RVA=0x8000B0"); }
        [Token(Token = "0x600AF38")]
        [Address(RVA = "0x8001C0", Offset = "0x7FEBC0", VA = "0x1808001C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF38 token=0x600AF38 RVA=0x8001C0"); }
    }

    [Token(Token = "0x140001D6")]
    public event Action<MongoID, EWishlistGroup> OnRemoveFromWishlist
    {
        [Token(Token = "0x600AF39")]
        [Address(RVA = "0x8002D0", Offset = "0x7FECD0", VA = "0x1808002D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF39 token=0x600AF39 RVA=0x8002D0"); }
        [Token(Token = "0x600AF3A")]
        [Address(RVA = "0x8003E0", Offset = "0x7FEDE0", VA = "0x1808003E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF3A token=0x600AF3A RVA=0x8003E0"); }
    }

    [Token(Token = "0x140001D7")]
    public event Action<MongoID, EWishlistGroup> OnChangeGroup
    {
        [Token(Token = "0x600AF3B")]
        [Address(RVA = "0x8004F0", Offset = "0x7FEEF0", VA = "0x1808004F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF3B token=0x600AF3B RVA=0x8004F0"); }
        [Token(Token = "0x600AF3C")]
        [Address(RVA = "0x800600", Offset = "0x7FF000", VA = "0x180800600")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF3C token=0x600AF3C RVA=0x800600"); }
    }

    [Token(Token = "0x600AF43")]
    [Address(RVA = "0x800A70", Offset = "0x7FF470", VA = "0x180800A70")]
    public WishlistManager(Dictionary<MongoID, byte> wishlistItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF43 token=0x600AF43 RVA=0x800A70");
    }

    [Token(Token = "0x600AF44")]
    [Address(RVA = "0x8011E0", Offset = "0x7FFBE0", VA = "0x1808011E0")]
    public bool IsInWishlist(MongoID templateId, bool includeQol, out EWishlistGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF44 token=0x600AF44 RVA=0x8011E0");
    }

    [Token(Token = "0x600AF45")]
    [Address(RVA = "0x8012F0", Offset = "0x7FFCF0", VA = "0x1808012F0")]
    public OperationResult<AddToWishlistOperationResult> AddToWishlist(MongoID templateId, EWishlistGroup groupType, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF45 token=0x600AF45 RVA=0x8012F0");
    }

    [Token(Token = "0x600AF46")]
    [Address(RVA = "0x8017F0", Offset = "0x8001F0", VA = "0x1808017F0")]
    public OperationResult<RemoveFromWishlistOperationResult> RemoveFromWishlist(MongoID templateId, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF46 token=0x600AF46 RVA=0x8017F0");
    }

    [Token(Token = "0x600AF47")]
    [Address(RVA = "0x801B80", Offset = "0x800580", VA = "0x180801B80")]
    public OperationResult<ChangeWishlistItemCategoryOperationResult> ChangeItemGroup(
        MongoID templateId,
        EWishlistGroup groupType,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF47 token=0x600AF47 RVA=0x801B80");
    }

    [Token(Token = "0x600AF48")]
    [Address(RVA = "0x802070", Offset = "0x800A70", VA = "0x180802070")]
    public IReadOnlyDictionary<MongoID, EWishlistGroup> GetWishlist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF48 token=0x600AF48 RVA=0x802070");
    }

    [Token(Token = "0x600AF49")]
    [Address(RVA = "0x802640", Offset = "0x801040", VA = "0x180802640")]
    public static bool IsAvailableForWishlist(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF49 token=0x600AF49 RVA=0x802640");
    }

    [Token(Token = "0x600AF4A")]
    [Address(RVA = "0x8027B0", Offset = "0x8011B0", VA = "0x1808027B0")]
    public static bool IsNotificationsEnableInRaid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF4A token=0x600AF4A RVA=0x8027B0");
    }

    [Token(Token = "0x600AF4B")]
    [Address(RVA = "0x802870", Offset = "0x801270", VA = "0x180802870")]
    public static bool IsNotificationsEnableInMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF4B token=0x600AF4B RVA=0x802870");
    }

    [Token(Token = "0x600AF4C")]
    [Address(RVA = "0x802930", Offset = "0x801330", VA = "0x180802930")]
    public static ENotificationIconType GroupToWishlistIcon(EWishlistGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF4C token=0x600AF4C RVA=0x802930");
    }

    [Token(Token = "0x600AF4D")]
    [Address(RVA = "0x802970", Offset = "0x801370", VA = "0x180802970")]
    private bool IsAvailableForWishlist(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF4D token=0x600AF4D RVA=0x802970");
    }

    [Token(Token = "0x600AF4E")]
    [Address(RVA = "0x802EE0", Offset = "0x8018E0", VA = "0x180802EE0")]
    private HashSet<MongoID> GetHideoutQolItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF4E token=0x600AF4E RVA=0x802EE0");
    }

    [Token(Token = "0x600AF4F")]
    [Address(RVA = "0x803170", Offset = "0x801B70", VA = "0x180803170")]
    private bool IsInHideoutQolWishlist(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF4F token=0x600AF4F RVA=0x803170");
    }

    [Token(Token = "0x600AF50")]
    [Address(RVA = "0x8033B0", Offset = "0x801DB0", VA = "0x1808033B0")]
    [IteratorStateMachine(typeof(_003CGetHideoutQolItemsEnumerator_003Ed__40))]
    private IEnumerable<MongoID> GetHideoutQolItemsEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF50 token=0x600AF50 RVA=0x8033B0");
    }

    [Token(Token = "0x600AF51")]
    [Address(RVA = "0x803460", Offset = "0x801E60", VA = "0x180803460")]
    private static bool IgnoreAreaWithUnfulfilledNonItemRequirement(RelatedRequirements requirements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF51 token=0x600AF51 RVA=0x803460");
    }

    [Token(Token = "0x600AF52")]
    [Address(RVA = "0x803630", Offset = "0x802030", VA = "0x180803630")]
    static WishlistManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF52 token=0x600AF52 RVA=0x803630");
    }
}
