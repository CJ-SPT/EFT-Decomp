// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031AC")]
public abstract class BaseQuestOperation : AbstractOperation
{
    [Token(Token = "0x20031AD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x40101B8")]
        [FieldOffset(Offset = "0x10")]
        public Callback callback;

        [Token(Token = "0x6012DC1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DC1 token=0x6012DC1 RVA=0x6C2000");
        }

        [Token(Token = "0x6012DC2")]
        [Address(RVA = "0x11ADA70", Offset = "0x11AC470", VA = "0x1811ADA70")]
        internal void _003CExecuteInternal_003Eb__0(Task<IResult> acceptTask)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DC2 token=0x6012DC2 RVA=0x11ADA70");
        }
    }

    [Token(Token = "0x40101B6")]
    [FieldOffset(Offset = "0x40")]
    protected readonly Quest Quest;

    [Token(Token = "0x40101B7")]
    [FieldOffset(Offset = "0x48")]
    protected readonly QuestController QuestController;

    [Token(Token = "0x6012DBE")]
    [Address(RVA = "0x11AD7D0", Offset = "0x11AC1D0", VA = "0x1811AD7D0")]
    protected BaseQuestOperation(ushort id, ItemController controller, QuestController questController, Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DBE token=0x6012DBE RVA=0x11AD7D0");
    }

    [Token(Token = "0x6012DBF")]
    protected abstract Task<IResult> ExecuteAsync();

    [Token(Token = "0x6012DC0")]
    [Address(RVA = "0x11AD8B0", Offset = "0x11AC2B0", VA = "0x1811AD8B0", Slot = "8")]
    protected sealed override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DC0 token=0x6012DC0 RVA=0x11AD8B0");
    }
}
