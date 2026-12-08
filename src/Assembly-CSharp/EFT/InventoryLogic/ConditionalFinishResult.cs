// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030BD")]
public sealed class ConditionalFinishResult<TConditional>
    : ISyncOperationResult,
        ISyncOperation,
        IRollable,
        IOperationResult,
        IDialogLineActionResult
    where TConditional : Conditional<TConditional>
{
    [Serializable]
    [Token(Token = "0x20030BE")]
    public sealed class FinishQuestInventoryCommand : BaseInventoryCommand
    {
        [Token(Token = "0x400FEE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x400FEEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [JsonProperty("qid")]
        public string QuestId;

        [Token(Token = "0x400FEEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [JsonProperty("removeExcessItems")]
        public bool RemoveExcessItems;

        [Token(Token = "0x400FEEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type;

        [Token(Token = "0x17002FD9")]
        public override bool Queued
        {
            [Token(Token = "0x60129CA")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129CA token=0x60129CA RVA=unavailable"); }
        }

        [Token(Token = "0x60129CB")]
        public FinishQuestInventoryCommand(string questId, bool isRepeatable, bool removeExcessItems = true)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129CB token=0x60129CB RVA=unavailable");
        }
    }

    [Token(Token = "0x400FEE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public readonly TConditional Conditional;

    [Token(Token = "0x400FEE4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public readonly ConditionalController<TConditional> ConditionalController;

    [Token(Token = "0x400FEE5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public readonly IReadOnlyList<MoveResult> Rewards;

    [Token(Token = "0x400FEE6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public readonly ItemController ItemController;

    [Token(Token = "0x400FEE7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly int _totalCloneCount;

    [Token(Token = "0x400FEE8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CanBeNull]
    private readonly ProfileRewardsChange _profileRewardsChange;

    [Token(Token = "0x60129C2")]
    public ConditionalFinishResult(
        TConditional conditional,
        ConditionalController<TConditional> conditionalController,
        ItemController itemController,
        IReadOnlyList<MoveResult> rewards,
        int totalCloneCount,
        [Optional] ProfileRewardsChange profileRewardsChange
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129C2 token=0x60129C2 RVA=unavailable");
    }

    [Token(Token = "0x60129C3")]
    public Task LoadBundles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129C3 token=0x60129C3 RVA=unavailable");
    }

    [Token(Token = "0x60129C4")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129C4 token=0x60129C4 RVA=unavailable");
    }

    [Token(Token = "0x60129C5")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129C5 token=0x60129C5 RVA=unavailable");
    }

    [Token(Token = "0x60129C6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129C6 token=0x60129C6 RVA=unavailable");
    }

    [Token(Token = "0x60129C7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129C7 token=0x60129C7 RVA=unavailable");
    }

    [Token(Token = "0x60129C8")]
    public InventoryOperationDescriptor ToDescriptor(IOperationInfo operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129C8 token=0x60129C8 RVA=unavailable");
    }

    [Token(Token = "0x60129C9")]
    public BaseInventoryCommand GetBaseInventoryCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129C9 token=0x60129C9 RVA=unavailable");
    }
}
