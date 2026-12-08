// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT.SeasonBP;

[Token(Token = "0x2002419")]
public sealed class BattlePassController : IDisposable
{
    [Token(Token = "0x200241A")]
    public readonly struct BattlePassRewardHandover
    {
        [Token(Token = "0x400CCE5")]
        [FieldOffset(Offset = "0x0")]
        public readonly IReadOnlyDictionary<BattlePassItem, int> Items;

        [Token(Token = "0x400CCE6")]
        [FieldOffset(Offset = "0x8")]
        public readonly IReadOnlyCollection<BattlePassRewardDocumentHandover> MissingDocuments;

        [Token(Token = "0x400CCE7")]
        [FieldOffset(Offset = "0x10")]
        public readonly int UniversalDocuments;

        [Token(Token = "0x600E427")]
        [Address(RVA = "0xCA7840", Offset = "0xCA6240", VA = "0x180CA7840")]
        public BattlePassRewardHandover(
            IReadOnlyDictionary<BattlePassItem, int> items,
            IReadOnlyCollection<BattlePassRewardDocumentHandover> missingDocuments,
            int universalDocuments
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E427 token=0x600E427 RVA=0xCA7840");
        }
    }

    [Token(Token = "0x200241B")]
    public readonly struct BattlePassRewardDocumentHandover
    {
        [Token(Token = "0x400CCE8")]
        [FieldOffset(Offset = "0x0")]
        public readonly BattlePassDocumentScheme Document;

        [Token(Token = "0x400CCE9")]
        [FieldOffset(Offset = "0x8")]
        public readonly int RequiredCount;

        [Token(Token = "0x600E428")]
        [Address(RVA = "0xCA7900", Offset = "0xCA6300", VA = "0x180CA7900")]
        public BattlePassRewardDocumentHandover(BattlePassDocumentScheme document, int requiredCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E428 token=0x600E428 RVA=0xCA7900");
        }
    }

    [Serializable]
    [Token(Token = "0x200241C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400CCEA")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400CCEB")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BattlePassItem, int> _003C_003E9__34_0;

        [Token(Token = "0x400CCEC")]
        [FieldOffset(Offset = "0x10")]
        public static Func<BattlePassDocumentScheme, BattlePassDocumentScheme> _003C_003E9__36_0;

        [Token(Token = "0x600E429")]
        [Address(RVA = "0xCA7960", Offset = "0xCA6360", VA = "0x180CA7960")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E429 token=0x600E429 RVA=0xCA7960");
        }

        [Token(Token = "0x600E42A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E42A token=0x600E42A RVA=0x6C2000");
        }

        [Token(Token = "0x600E42B")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003CGetItemsCount_003Eb__34_0(BattlePassItem item2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E42B token=0x600E42B RVA=0x768970");
        }

        [Token(Token = "0x600E42C")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal BattlePassDocumentScheme _003CTrySelectItems_003Eb__36_0(BattlePassDocumentScheme doc)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E42C token=0x600E42C RVA=0x7BF0C0");
        }
    }

    [Token(Token = "0x200241D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x400CCED")]
        [FieldOffset(Offset = "0x10")]
        public BattlePassData battlePassData;

        [Token(Token = "0x600E42D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E42D token=0x600E42D RVA=0x6C2000");
        }

        [Token(Token = "0x600E42E")]
        [Address(RVA = "0xCA7A00", Offset = "0xCA6400", VA = "0x180CA7A00")]
        internal bool _003C_002Ector_003Eb__0(BattlePassProgressData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E42E token=0x600E42E RVA=0xCA7A00");
        }
    }

    [Token(Token = "0x200241E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x400CCEE")]
        [FieldOffset(Offset = "0x10")]
        public InventoryController inventoryController;

        [Token(Token = "0x400CCEF")]
        [FieldOffset(Offset = "0x18")]
        public BattlePassController _003C_003E4__this;

        [Token(Token = "0x600E42F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E42F token=0x600E42F RVA=0x6C2000");
        }

        [Token(Token = "0x600E430")]
        [Address(RVA = "0xCA7B00", Offset = "0xCA6500", VA = "0x180CA7B00")]
        internal void _003CInitInventoryController_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E430 token=0x600E430 RVA=0xCA7B00");
        }

        [Token(Token = "0x600E431")]
        [Address(RVA = "0xCA7C60", Offset = "0xCA6660", VA = "0x180CA7C60")]
        internal void _003CInitInventoryController_003Eg__AddItemHandler_007C1(AddItemEventArgs args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E431 token=0x600E431 RVA=0xCA7C60");
        }

        [Token(Token = "0x600E432")]
        [Address(RVA = "0xCA7CB0", Offset = "0xCA66B0", VA = "0x180CA7CB0")]
        internal void _003CInitInventoryController_003Eg__RemoveItemHandler_007C2(RemoveItemEventArgs args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E432 token=0x600E432 RVA=0xCA7CB0");
        }

        [Token(Token = "0x600E433")]
        [Address(RVA = "0xCA7ED0", Offset = "0xCA68D0", VA = "0x180CA7ED0")]
        internal void _003CInitInventoryController_003Eg__RefreshItemHandler_007C3(RefreshItemEventArgs args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E433 token=0x600E433 RVA=0xCA7ED0");
        }
    }

    [Token(Token = "0x400CCDD")]
    [FieldOffset(Offset = "0x10")]
    private readonly BindableEvent<BattlePassItem> _onItemsChanged;

    [Token(Token = "0x400CCDE")]
    [FieldOffset(Offset = "0x18")]
    private readonly BindableEvent<BattlePassItem> _onItemsCountChanged;

    [Token(Token = "0x400CCDF")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<BattlePass> _battlePasses;

    [Token(Token = "0x400CCE0")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<MongoID, BindableList<BattlePassItem>> _items;

    [Token(Token = "0x400CCE1")]
    [FieldOffset(Offset = "0x30")]
    private readonly CompositeDisposable _unsubscriber;

    [Token(Token = "0x400CCE2")]
    [FieldOffset(Offset = "0x38")]
    public readonly BindableState<int> UniversalDocuments;

    [Token(Token = "0x400CCE3")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private InventoryController InventoryController__BackingField;

    [Token(Token = "0x400CCE4")]
    [FieldOffset(Offset = "0x48")]
    public readonly BattlePassDocumentScheme UniversalDocument;

    [Token(Token = "0x170020D5")]
    public IBindableEvent<BattlePassItem> OnItemsChanged
    {
        [Token(Token = "0x600E40D")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E40D token=0x600E40D RVA=0x747140"); }
    }

    [Token(Token = "0x170020D6")]
    public IBindableEvent<BattlePassItem> OnItemsCountChanged
    {
        [Token(Token = "0x600E40E")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E40E token=0x600E40E RVA=0x765DD0"); }
    }

    [Token(Token = "0x170020D7")]
    public IEnumerable<BattlePass> BattlePasses
    {
        [Token(Token = "0x600E40F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E40F token=0x600E40F RVA=0x710A10"); }
    }

    [Token(Token = "0x170020D8")]
    public bool IsAvailable
    {
        [Token(Token = "0x600E410")]
        [Address(RVA = "0xCA2CE0", Offset = "0xCA16E0", VA = "0x180CA2CE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E410 token=0x600E410 RVA=0xCA2CE0"); }
    }

    [Token(Token = "0x170020D9")]
    public InventoryController InventoryController
    {
        [Token(Token = "0x600E411")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E411 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InventoryController__BackingField;
        }
        [Token(Token = "0x600E412")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E412 token=0x600E412 RVA=0x7397B0"); }
    }

    [Token(Token = "0x600E413")]
    [Address(RVA = "0xCA2D30", Offset = "0xCA1730", VA = "0x180CA2D30")]
    public BattlePassController(
        GlobalConfiguration.BattlePassConfig config,
        IReadOnlyCollection<BattlePassProgressData> progressDataList,
        IReadOnlyDictionary<MongoID, Profile.BattlePassDocumentLimitData> limits,
        int universalDocuments
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E413 token=0x600E413 RVA=0xCA2D30");
    }

    [Token(Token = "0x600E414")]
    [Address(RVA = "0xCA3680", Offset = "0xCA2080", VA = "0x180CA3680")]
    public void Init(InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E414 token=0x600E414 RVA=0xCA3680");
    }

    [Token(Token = "0x600E415")]
    [Address(RVA = "0xCA3690", Offset = "0xCA2090", VA = "0x180CA3690")]
    public OperationResult<BattlePassClaimRewardOperationResult> ClaimBattlePassReward(
        BattlePassReward reward,
        int universalDocuments,
        IReadOnlyDictionary<BattlePassItem, int> itemsToHandover,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E415 token=0x600E415 RVA=0xCA3690");
    }

    [Token(Token = "0x600E416")]
    [Address(RVA = "0xCA40F0", Offset = "0xCA2AF0", VA = "0x180CA40F0")]
    public OperationResult<BattlePassExchangeDocumentsOperationResult> ExchangeBattlePassDocuments(
        BattlePass battlePass,
        BattlePassDocumentScheme documentScheme,
        int exchangeCount,
        IReadOnlyDictionary<BattlePassItem, int> itemsToHandover,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E416 token=0x600E416 RVA=0xCA40F0");
    }

    [Token(Token = "0x600E417")]
    [Address(RVA = "0xCA45E0", Offset = "0xCA2FE0", VA = "0x180CA45E0")]
    public OperationResult<BattlePassBuyItemOperationResult> BuyItemBattlePassItem(
        BattlePass battlePass,
        int exchangeCount,
        IReadOnlyDictionary<BattlePassItem, int> itemsToHandover,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E417 token=0x600E417 RVA=0xCA45E0");
    }

    [Token(Token = "0x600E418")]
    [Address(RVA = "0xCA4990", Offset = "0xCA3390", VA = "0x180CA4990")]
    private Option<IEnumerable<IRemoveToNowhereResult>> ExpandItems(IReadOnlyDictionary<BattlePassItem, int> itemsToHandover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E418 token=0x600E418 RVA=0xCA4990");
    }

    [Token(Token = "0x600E419")]
    [Address(RVA = "0xCA54F0", Offset = "0xCA3EF0", VA = "0x180CA54F0")]
    public IBindableList<BattlePassItem> GetItemsList(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E419 token=0x600E419 RVA=0xCA54F0");
    }

    [Token(Token = "0x600E41A")]
    [Address(RVA = "0xCA56B0", Offset = "0xCA40B0", VA = "0x180CA56B0")]
    private void InitInventoryController(InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E41A token=0x600E41A RVA=0xCA56B0");
    }

    [Token(Token = "0x600E41B")]
    [Address(RVA = "0xCA5B80", Offset = "0xCA4580", VA = "0x180CA5B80")]
    private void AddItem(BattlePassItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E41B token=0x600E41B RVA=0xCA5B80");
    }

    [Token(Token = "0x600E41C")]
    [Address(RVA = "0xCA5E50", Offset = "0xCA4850", VA = "0x180CA5E50")]
    private void RemoveItem(BattlePassItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E41C token=0x600E41C RVA=0xCA5E50");
    }

    [Token(Token = "0x600E41D")]
    [Address(RVA = "0xCA6040", Offset = "0xCA4A40", VA = "0x180CA6040")]
    private void RefreshItem(BattlePassItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E41D token=0x600E41D RVA=0xCA6040");
    }

    [Token(Token = "0x600E41E")]
    [Address(RVA = "0xCA61E0", Offset = "0xCA4BE0", VA = "0x180CA61E0")]
    public List<BattlePassProgressData> ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E41E token=0x600E41E RVA=0xCA61E0");
    }

    [Token(Token = "0x600E41F")]
    [Address(RVA = "0xCA6770", Offset = "0xCA5170", VA = "0x180CA6770", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E41F token=0x600E41F RVA=0xCA6770");
    }

    [Token(Token = "0x600E420")]
    [Address(RVA = "0xCA6790", Offset = "0xCA5190", VA = "0x180CA6790")]
    public int GetDocumentCount(BattlePassDocumentScheme document)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E420 token=0x600E420 RVA=0xCA6790");
    }

    [Token(Token = "0x600E421")]
    [Address(RVA = "0xCA67D0", Offset = "0xCA51D0", VA = "0x180CA67D0")]
    public BattlePassRewardHandover GetRewardHandover(BattlePassReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E421 token=0x600E421 RVA=0xCA67D0");
    }

    [Token(Token = "0x600E422")]
    [Address(RVA = "0xCA6EA0", Offset = "0xCA58A0", VA = "0x180CA6EA0")]
    private int GetItemsCount(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E422 token=0x600E422 RVA=0xCA6EA0");
    }

    [Token(Token = "0x600E423")]
    [Address(RVA = "0xCA7090", Offset = "0xCA5A90", VA = "0x180CA7090")]
    public bool TrySelectDocumentItems(IEnumerable<BattlePassDocumentScheme> documents, out Dictionary<BattlePassItem, int> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E423 token=0x600E423 RVA=0xCA7090");
    }

    [Token(Token = "0x600E424")]
    [Address(RVA = "0xCA70A0", Offset = "0xCA5AA0", VA = "0x180CA70A0")]
    private bool TrySelectItems(IEnumerable<BattlePassDocumentScheme> documents, out Dictionary<BattlePassItem, int> selectedItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E424 token=0x600E424 RVA=0xCA70A0");
    }

    [Token(Token = "0x600E425")]
    [Address(RVA = "0xCA74A0", Offset = "0xCA5EA0", VA = "0x180CA74A0")]
    private void SelectItems(Item sourceItem, int neededCount, Dictionary<BattlePassItem, int> selectedItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E425 token=0x600E425 RVA=0xCA74A0");
    }

    [Token(Token = "0x600E426")]
    [Address(RVA = "0xCA7720", Offset = "0xCA6120", VA = "0x180CA7720")]
    [CompilerGenerated]
    internal static bool _003CInitInventoryController_003Eg__TryGetItem_007C26_4(ItemEventArgs args, out BattlePassItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E426 token=0x600E426 RVA=0xCA7720");
    }
}
