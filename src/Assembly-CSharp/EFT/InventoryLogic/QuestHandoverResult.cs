// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030BF")]
public sealed class QuestHandoverResult : ISyncOperationResult, ISyncOperation, IRollable, IOperationResult, IDialogLineActionResult
{
    [Serializable]
    [Token(Token = "0x20030C0")]
    public class QuestHandoverInventoryCommand : BaseInventoryCommand
    {
        [Token(Token = "0x400FEF3")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x400FEF4")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("qid")]
        public string QuestId;

        [Token(Token = "0x400FEF5")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("conditionId")]
        public MongoID ConditionId;

        [Token(Token = "0x400FEF6")]
        [FieldOffset(Offset = "0x38")]
        [JsonProperty("items")]
        public DestroyedItem[] Items;

        [Token(Token = "0x17002FDA")]
        public override bool Queued
        {
            [Token(Token = "0x60129D4")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
            get
            {
                // Reimplemented token=0x060129D4 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x60129D5")]
        [Address(RVA = "0x1170E60", Offset = "0x116F860", VA = "0x181170E60")]
        public QuestHandoverInventoryCommand(string questId, MongoID conditionId, DestroyedItem[] items)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129D5 token=0x60129D5 RVA=0x1170E60");
        }
    }

    [Serializable]
    [Token(Token = "0x20030C1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400FEF7")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400FEF8")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ItemsCount, DestroyedItem> _003C_003E9__11_0;

        [Token(Token = "0x400FEF9")]
        [FieldOffset(Offset = "0x10")]
        public static Func<ItemsCount, DestroyedItem> _003C_003E9__14_0;

        [Token(Token = "0x60129D6")]
        [Address(RVA = "0x1171010", Offset = "0x116FA10", VA = "0x181171010")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129D6 token=0x60129D6 RVA=0x1171010");
        }

        [Token(Token = "0x60129D7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129D7 token=0x60129D7 RVA=0x6C2000");
        }

        [Token(Token = "0x60129D8")]
        [Address(RVA = "0x11710B0", Offset = "0x116FAB0", VA = "0x1811710B0")]
        internal DestroyedItem _003CToDescriptor_003Eb__11_0(ItemsCount item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129D8 token=0x60129D8 RVA=0x11710B0");
        }

        [Token(Token = "0x60129D9")]
        [Address(RVA = "0x11710B0", Offset = "0x116FAB0", VA = "0x1811710B0")]
        internal DestroyedItem _003CGetBaseInventoryCommand_003Eb__14_0(ItemsCount item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129D9 token=0x60129D9 RVA=0x11710B0");
        }
    }

    [Token(Token = "0x400FEED")]
    [FieldOffset(Offset = "0x10")]
    public readonly Quest Quest;

    [Token(Token = "0x400FEEE")]
    [FieldOffset(Offset = "0x18")]
    public readonly QuestController QuestController;

    [Token(Token = "0x400FEEF")]
    [FieldOffset(Offset = "0x20")]
    public readonly IReadOnlyCollection<ItemsCount> Items;

    [Token(Token = "0x400FEF0")]
    [FieldOffset(Offset = "0x28")]
    public readonly ConditionItem Condition;

    [Token(Token = "0x400FEF1")]
    [FieldOffset(Offset = "0x30")]
    public readonly ItemController ItemController;

    [Token(Token = "0x400FEF2")]
    [FieldOffset(Offset = "0x38")]
    private readonly IReadOnlyList<OperationResult> _removeResults;

    [Token(Token = "0x60129CC")]
    [Address(RVA = "0x1170440", Offset = "0x116EE40", VA = "0x181170440")]
    public QuestHandoverResult(
        Quest quest,
        QuestController questController,
        IReadOnlyCollection<ItemsCount> items,
        ConditionItem condition,
        IReadOnlyList<OperationResult> removeResults,
        ItemController itemController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129CC token=0x60129CC RVA=0x1170440");
    }

    [Token(Token = "0x60129CD")]
    [Address(RVA = "0x1170630", Offset = "0x116F030", VA = "0x181170630", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129CD token=0x60129CD RVA=0x1170630");
    }

    [Token(Token = "0x60129CE")]
    [Address(RVA = "0x1170640", Offset = "0x116F040", VA = "0x181170640", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129CE token=0x60129CE RVA=0x1170640");
    }

    [Token(Token = "0x60129CF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129CF token=0x60129CF RVA=0x6C2000");
    }

    [Token(Token = "0x60129D0")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129D0 token=0x60129D0 RVA=0x746A10");
    }

    [Token(Token = "0x60129D1")]
    [Address(RVA = "0x1170780", Offset = "0x116F180", VA = "0x181170780", Slot = "8")]
    public InventoryOperationDescriptor ToDescriptor(IOperationInfo operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129D1 token=0x60129D1 RVA=0x1170780");
    }

    [Token(Token = "0x60129D2")]
    [Address(RVA = "0x1170B10", Offset = "0x116F510", VA = "0x181170B10", Slot = "9")]
    public Task LoadBundles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129D2 token=0x60129D2 RVA=0x1170B10");
    }

    [Token(Token = "0x60129D3")]
    [Address(RVA = "0x1170BB0", Offset = "0x116F5B0", VA = "0x181170BB0", Slot = "10")]
    public BaseInventoryCommand GetBaseInventoryCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129D3 token=0x60129D3 RVA=0x1170BB0");
    }
}
