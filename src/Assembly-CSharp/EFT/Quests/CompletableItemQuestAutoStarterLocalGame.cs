// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004280")]
public sealed class CompletableItemQuestAutoStarterLocalGame : CompletableItemQuestAutoStarter
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004281")]
    [CompilerGenerated]
    private struct _003CLoadAssociatedQuests_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x40157C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40157C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40157C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CompletableItemQuestAutoStarterLocalGame _003C_003E4__this;

        [Token(Token = "0x40157C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MongoID itemId;

        [Token(Token = "0x40157C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<List<QuestTemplate>> _003C_003Eu__1;

        [Token(Token = "0x6019414")]
        [Address(RVA = "0x1A0BD20", Offset = "0x1A0A720", VA = "0x181A0BD20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019414 token=0x6019414 RVA=0x1A0BD20");
        }

        [Token(Token = "0x6019415")]
        [Address(RVA = "0x1A0C280", Offset = "0x1A0AC80", VA = "0x181A0C280", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019415 token=0x6019415 RVA=0x1A0C280");
        }
    }

    [Token(Token = "0x40157BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly QuestControllerClientLocalGame _questController;

    [Token(Token = "0x6019411")]
    [Address(RVA = "0x1A0B8F0", Offset = "0x1A0A2F0", VA = "0x181A0B8F0")]
    public CompletableItemQuestAutoStarterLocalGame(
        Profile profile,
        QuestControllerClientLocalGame questController,
        Func<string, bool> canAutoStartQuest
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019411 token=0x6019411 RVA=0x1A0B8F0");
    }

    [Token(Token = "0x6019412")]
    [Address(RVA = "0x1A0BA10", Offset = "0x1A0A410", VA = "0x181A0BA10", Slot = "8")]
    protected override void CompletableItemProgressChange(MongoID itemId, bool completed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019412 token=0x6019412 RVA=0x1A0BA10");
    }

    [Token(Token = "0x6019413")]
    [Address(RVA = "0x1A0BB00", Offset = "0x1A0A500", VA = "0x181A0BB00")]
    [AsyncStateMachine(typeof(_003CLoadAssociatedQuests_003Ed__3))]
    private Task LoadAssociatedQuests(MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019413 token=0x6019413 RVA=0x1A0BB00");
    }
}
