// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030BA")]
public sealed class QuestAcceptResult : ISyncOperationResult, ISyncOperation, IRollable, IOperationResult, IDialogLineActionResult
{
    [Serializable]
    [Token(Token = "0x20030BB")]
    public sealed class AcceptQuestInventoryCommand : BaseInventoryCommand
    {
        [Token(Token = "0x400FEDC")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x400FEDD")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("qid")]
        public string QuestId;

        [Token(Token = "0x400FEDE")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type;

        [Token(Token = "0x17002FD8")]
        public override bool Queued
        {
            [Token(Token = "0x60129BD")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
            get
            {
                // Reimplemented token=0x060129BD nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x60129BE")]
        [Address(RVA = "0x116EE10", Offset = "0x116D810", VA = "0x18116EE10")]
        public AcceptQuestInventoryCommand(string questId, bool isRepeatable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129BE token=0x60129BE RVA=0x116EE10");
        }
    }

    [Token(Token = "0x400FEDA")]
    [FieldOffset(Offset = "0x10")]
    public readonly Quest Quest;

    [Token(Token = "0x400FEDB")]
    [FieldOffset(Offset = "0x18")]
    public readonly QuestController QuestController;

    [Token(Token = "0x60129B5")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public QuestAcceptResult(Quest quest, QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129B5 token=0x60129B5 RVA=0x6FF8D0");
    }

    [Token(Token = "0x60129B6")]
    [Address(RVA = "0x116EA60", Offset = "0x116D460", VA = "0x18116EA60", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129B6 token=0x60129B6 RVA=0x116EA60");
    }

    [Token(Token = "0x60129B7")]
    [Address(RVA = "0x116EAA0", Offset = "0x116D4A0", VA = "0x18116EAA0", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129B7 token=0x60129B7 RVA=0x116EAA0");
    }

    [Token(Token = "0x60129B8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129B8 token=0x60129B8 RVA=0x6C2000");
    }

    [Token(Token = "0x60129B9")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129B9 token=0x60129B9 RVA=0x746A10");
    }

    [Token(Token = "0x60129BA")]
    [Address(RVA = "0x116EBE0", Offset = "0x116D5E0", VA = "0x18116EBE0", Slot = "8")]
    public InventoryOperationDescriptor ToDescriptor(IOperationInfo operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129BA token=0x60129BA RVA=0x116EBE0");
    }

    [Token(Token = "0x60129BB")]
    [Address(RVA = "0x116ECC0", Offset = "0x116D6C0", VA = "0x18116ECC0", Slot = "9")]
    public Task LoadBundles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129BB token=0x60129BB RVA=0x116ECC0");
    }

    [Token(Token = "0x60129BC")]
    [Address(RVA = "0x116ED60", Offset = "0x116D760", VA = "0x18116ED60", Slot = "10")]
    public BaseInventoryCommand GetBaseInventoryCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129BC token=0x60129BC RVA=0x116ED60");
    }
}
