// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x2000348")]
public class BotLootingData : BotData
{
    [Token(Token = "0x2000349")]
    private sealed class WeightedItem
    {
        [Token(Token = "0x400112A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly float Weight;

        [Token(Token = "0x400112B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly Item Item;

        [Token(Token = "0x6001570")]
        [Address(RVA = "0xA66990", Offset = "0xA65390", VA = "0x180A66990")]
        public WeightedItem(float weight, Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001570 token=0x6001570 RVA=0xA66990");
        }

        [Token(Token = "0x6001571")]
        [Address(RVA = "0xA669F0", Offset = "0xA653F0", VA = "0x180A669F0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001571 token=0x6001571 RVA=0xA669F0");
        }
    }

    [Serializable]
    [Token(Token = "0x200034A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400112C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400112D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Item, bool> _003C_003E9__5_0;

        [Token(Token = "0x400112E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Item, bool> _003C_003E9__5_1;

        [Token(Token = "0x400112F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Predicate<WeightedItem> _003C_003E9__5_2;

        [Token(Token = "0x4001130")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Comparison<WeightedItem> _003C_003E9__13_0;

        [Token(Token = "0x4001131")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Comparison<WeightedItem> _003C_003E9__13_1;

        [Token(Token = "0x6001572")]
        [Address(RVA = "0xA66AC0", Offset = "0xA654C0", VA = "0x180A66AC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001572 token=0x6001572 RVA=0xA66AC0");
        }

        [Token(Token = "0x6001573")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001573 token=0x6001573 RVA=0x6C2000");
        }

        [Token(Token = "0x6001574")]
        [Address(RVA = "0xA66B60", Offset = "0xA65560", VA = "0x180A66B60")]
        internal bool _003CLootItemsAsync_003Eb__5_0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001574 token=0x6001574 RVA=0xA66B60");
        }

        [Token(Token = "0x6001575")]
        [Address(RVA = "0xA66BE0", Offset = "0xA655E0", VA = "0x180A66BE0")]
        internal bool _003CLootItemsAsync_003Eb__5_1(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001575 token=0x6001575 RVA=0xA66BE0");
        }

        [Token(Token = "0x6001576")]
        [Address(RVA = "0xA66C70", Offset = "0xA65670", VA = "0x180A66C70")]
        internal bool _003CLootItemsAsync_003Eb__5_2(WeightedItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001576 token=0x6001576 RVA=0xA66C70");
        }

        [Token(Token = "0x6001577")]
        [Address(RVA = "0xA66D30", Offset = "0xA65730", VA = "0x180A66D30")]
        internal int _003CSortItemsByWeight_003Eb__13_0(WeightedItem a, WeightedItem b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001577 token=0x6001577 RVA=0xA66D30");
        }

        [Token(Token = "0x6001578")]
        [Address(RVA = "0xA66DB0", Offset = "0xA657B0", VA = "0x180A66DB0")]
        internal int _003CSortItemsByWeight_003Eb__13_1(WeightedItem a, WeightedItem b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001578 token=0x6001578 RVA=0xA66DB0");
        }
    }

    [Token(Token = "0x200034B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x4001132")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> completion;

        [Token(Token = "0x6001579")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001579 token=0x6001579 RVA=0x6C2000");
        }

        [Token(Token = "0x600157A")]
        [Address(RVA = "0xA66E30", Offset = "0xA65830", VA = "0x180A66E30")]
        internal void _003CTryReplaceWithNewItem_003Eb__0(IResult arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600157A token=0x600157A RVA=0xA66E30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200034C")]
    [CompilerGenerated]
    private struct _003CLootItemsAsync_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x4001133")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4001134")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4001135")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotLootingData _003C_003E4__this;

        [Token(Token = "0x4001136")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Item rootItem;

        [Token(Token = "0x4001137")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public EBotLootSource lootSource;

        [Token(Token = "0x4001138")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken token;

        [Token(Token = "0x4001139")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private InventoryEquipment _003CbotEquipment_003E5__2;

        [Token(Token = "0x400113A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private (bool ContinueLooting, bool RootItemWasMoved) _003CequipResult_003E5__3;

        [Token(Token = "0x400113B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<(bool continueLooting, bool rootItemWasMoved)> _003C_003Eu__1;

        [Token(Token = "0x400113C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x600157B")]
        [Address(RVA = "0xA66ED0", Offset = "0xA658D0", VA = "0x180A66ED0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600157B token=0x600157B RVA=0xA66ED0");
        }

        [Token(Token = "0x600157C")]
        [Address(RVA = "0xA683E0", Offset = "0xA66DE0", VA = "0x180A683E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600157C token=0x600157C RVA=0xA683E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200034D")]
    [CompilerGenerated]
    private struct _003CLootingRemainingItemsAsync_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x400113D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400113E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400113F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotLootingData _003C_003E4__this;

        [Token(Token = "0x4001140")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public List<WeightedItem> itemsToLoot;

        [Token(Token = "0x4001141")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Item rootItem;

        [Token(Token = "0x4001142")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken token;

        [Token(Token = "0x4001143")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private bool _003CrootItemWasMoved_003E5__2;

        [Token(Token = "0x4001144")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private InventoryController _003CbotInventoryController_003E5__3;

        [Token(Token = "0x4001145")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private Item _003CitemToLoot_003E5__4;

        [Token(Token = "0x4001146")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private bool _003CisRootItem_003E5__5;

        [Token(Token = "0x4001147")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x4001148")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x600157D")]
        [Address(RVA = "0xA68450", Offset = "0xA66E50", VA = "0x180A68450", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600157D token=0x600157D RVA=0xA68450");
        }

        [Token(Token = "0x600157E")]
        [Address(RVA = "0xA69CD0", Offset = "0xA686D0", VA = "0x180A69CD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600157E token=0x600157E RVA=0xA69CD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200034E")]
    [CompilerGenerated]
    private struct _003CTryEquipItemsAsync_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x4001149")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400114A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<(bool continueLooting, bool rootItemWasMoved)> _003C_003Et__builder;

        [Token(Token = "0x400114B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryController botInventoryController;

        [Token(Token = "0x400114C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotLootingData _003C_003E4__this;

        [Token(Token = "0x400114D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Item sourceRootItem;

        [Token(Token = "0x400114E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public EBotLootSource lootSource;

        [Token(Token = "0x400114F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public CancellationToken token;

        [Token(Token = "0x4001150")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private bool _003CrootItemWasMoved_003E5__2;

        [Token(Token = "0x4001151")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private Slot _003CholsterSlot_003E5__3;

        [Token(Token = "0x4001152")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private bool _003ClootItemIsRoot_003E5__4;

        [Token(Token = "0x4001153")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x59")]
        private (bool CanEquip, bool IsBackpack) _003CevaluationData_003E5__5;

        [Token(Token = "0x4001154")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600157F")]
        [Address(RVA = "0xA69D40", Offset = "0xA68740", VA = "0x180A69D40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600157F token=0x600157F RVA=0xA69D40");
        }

        [Token(Token = "0x6001580")]
        [Address(RVA = "0xA6AFA0", Offset = "0xA699A0", VA = "0x180A6AFA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001580 token=0x6001580 RVA=0xA6AFA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200034F")]
    [CompilerGenerated]
    private struct _003CTryReplaceWithNewItem_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x4001155")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4001156")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4001157")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryController botInventoryController;

        [Token(Token = "0x4001158")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Item lootItem;

        [Token(Token = "0x4001159")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Option<ItemAddress> itemAddressData;

        [Token(Token = "0x400115A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Item itemToThrow;

        [Token(Token = "0x400115B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public BotLootingData _003C_003E4__this;

        [Token(Token = "0x400115C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public CancellationToken token;

        [Token(Token = "0x400115D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private OperationResult<MoveResult> _003CmoveOperation_003E5__2;

        [Token(Token = "0x400115E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private Task<IResult> _003CnetworkTransactionTask_003E5__3;

        [Token(Token = "0x400115F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6001581")]
        [Address(RVA = "0xA6B010", Offset = "0xA69A10", VA = "0x180A6B010", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001581 token=0x6001581 RVA=0xA6B010");
        }

        [Token(Token = "0x6001582")]
        [Address(RVA = "0xA6C620", Offset = "0xA6B020", VA = "0x180A6C620", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001582 token=0x6001582 RVA=0xA6C620");
        }
    }

    [Token(Token = "0x4001126")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly List<CompoundItem> _botContainersCache;

    [Token(Token = "0x4001127")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly List<WeightedItem> _sortedItemsToLoot;

    [Token(Token = "0x4001128")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private int _moveItemIdx;

    [Token(Token = "0x4001129")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly HashSet<string> _templatesWithoutPrice;

    [Token(Token = "0x6001565")]
    [Address(RVA = "0xA64320", Offset = "0xA62D20", VA = "0x180A64320")]
    public BotLootingData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001565 token=0x6001565 RVA=0xA64320");
    }

    [Token(Token = "0x6001566")]
    [Address(RVA = "0xA644F0", Offset = "0xA62EF0", VA = "0x180A644F0")]
    [AsyncStateMachine(typeof(_003CLootItemsAsync_003Ed__5))]
    public Task<bool> LootItemsAsync(Item rootItem, EBotLootSource lootSource, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001566 token=0x6001566 RVA=0xA644F0");
    }

    [Token(Token = "0x6001567")]
    [Address(RVA = "0xA64760", Offset = "0xA63160", VA = "0x180A64760")]
    [AsyncStateMachine(typeof(_003CTryEquipItemsAsync_003Ed__6))]
    private Task<(bool, bool)> TryEquipItemsAsync(
        InventoryController botInventoryController,
        Item sourceRootItem,
        EBotLootSource lootSource,
        CancellationToken token
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001567 token=0x6001567 RVA=0xA64760");
    }

    [Token(Token = "0x6001568")]
    [Address(RVA = "0xA64A30", Offset = "0xA63430", VA = "0x180A64A30")]
    [AsyncStateMachine(typeof(_003CTryReplaceWithNewItem_003Ed__7))]
    private Task<bool> TryReplaceWithNewItem(
        InventoryController botInventoryController,
        Item itemToThrow,
        Item lootItem,
        Option<ItemAddress> itemAddressData,
        CancellationToken token
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001568 token=0x6001568 RVA=0xA64A30");
    }

    [Token(Token = "0x6001569")]
    [Address(RVA = "0xA64DA0", Offset = "0xA637A0", VA = "0x180A64DA0")]
    [AsyncStateMachine(typeof(_003CLootingRemainingItemsAsync_003Ed__8))]
    private Task<bool> LootingRemainingItemsAsync(Item rootItem, List<WeightedItem> itemsToLoot, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001569 token=0x6001569 RVA=0xA64DA0");
    }

    [Token(Token = "0x600156A")]
    [Address(RVA = "0xA65050", Offset = "0xA63A50", VA = "0x180A65050")]
    private void UpdateBotContainersCache(InventoryEquipment botEquipment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600156A token=0x600156A RVA=0xA65050");
    }

    [Token(Token = "0x600156B")]
    [Address(RVA = "0xA651F0", Offset = "0xA63BF0", VA = "0x180A651F0")]
    private void ResetLootState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600156B token=0x600156B RVA=0xA651F0");
    }

    [Token(Token = "0x600156C")]
    [Address(RVA = "0xA653C0", Offset = "0xA63DC0", VA = "0x180A653C0")]
    private static double GetLootPrice(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600156C token=0x600156C RVA=0xA653C0");
    }

    [Token(Token = "0x600156D")]
    [Address(RVA = "0xA65850", Offset = "0xA64250", VA = "0x180A65850")]
    private static void SortItemsByWeight(IEnumerable<Item> source, List<WeightedItem> sortedList, bool ascending)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600156D token=0x600156D RVA=0xA65850");
    }

    [Token(Token = "0x600156E")]
    [Address(RVA = "0xA65E90", Offset = "0xA64890", VA = "0x180A65E90")]
    private (bool, bool) EvaluateItemForEquip(Item itemFromSlot, Item lootItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600156E token=0x600156E RVA=0xA65E90");
    }

    [Token(Token = "0x600156F")]
    [Address(RVA = "0xA668B0", Offset = "0xA652B0", VA = "0x180A668B0")]
    static BotLootingData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600156F token=0x600156F RVA=0xA668B0");
    }
}
