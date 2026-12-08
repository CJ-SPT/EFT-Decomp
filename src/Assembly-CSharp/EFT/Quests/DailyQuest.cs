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
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x200421C")]
public sealed class DailyQuest : Quest
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200421D")]
    [CompilerGenerated]
    private struct _003CWaitForExpiration_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x40155F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40155FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40155FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DailyQuest _003C_003E4__this;

        [Token(Token = "0x40155FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x40155FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Task> _003C_003Eu__1;

        [Token(Token = "0x60191F6")]
        [Address(RVA = "0x19E7070", Offset = "0x19E5A70", VA = "0x1819E7070", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191F6 token=0x60191F6 RVA=0x19E7070");
        }

        [Token(Token = "0x60191F7")]
        [Address(RVA = "0x19E7700", Offset = "0x19E6100", VA = "0x1819E7700", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191F7 token=0x60191F7 RVA=0x19E7700");
        }
    }

    [Token(Token = "0x40155F5")]
    private const string DAILY_QUEST_TYPE_NAME = "Daily";

    [Token(Token = "0x40155F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action m_OnExpired;

    [Token(Token = "0x40155F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public readonly int ExpirationDate;

    [Token(Token = "0x40155F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private TaskCompletionSource _completionSource;

    [Token(Token = "0x17003EAA")]
    public override EQuestIconType IconType
    {
        [Token(Token = "0x60191F0")]
        [Address(RVA = "0xF11F40", Offset = "0xF10940", VA = "0x180F11F40", Slot = "38")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191F0 token=0x60191F0 RVA=0xF11F40"); }
    }

    [Token(Token = "0x17003EAB")]
    public override string QuestTypeName
    {
        [Token(Token = "0x60191F1")]
        [Address(RVA = "0x19E6AF0", Offset = "0x19E54F0", VA = "0x1819E6AF0", Slot = "39")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191F1 token=0x60191F1 RVA=0x19E6AF0"); }
    }

    [Token(Token = "0x17003EAC")]
    public bool NeedCountdown
    {
        [Token(Token = "0x60191F2")]
        [Address(RVA = "0x19E6B30", Offset = "0x19E5530", VA = "0x1819E6B30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191F2 token=0x60191F2 RVA=0x19E6B30"); }
    }

    [Token(Token = "0x1400051D")]
    public event Action OnExpired
    {
        [Token(Token = "0x60191EE")]
        [Address(RVA = "0x19E68F0", Offset = "0x19E52F0", VA = "0x1819E68F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191EE token=0x60191EE RVA=0x19E68F0"); }
        [Token(Token = "0x60191EF")]
        [Address(RVA = "0x19E69F0", Offset = "0x19E53F0", VA = "0x1819E69F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191EF token=0x60191EF RVA=0x19E69F0"); }
    }

    [Token(Token = "0x60191F3")]
    [Address(RVA = "0x19E6B80", Offset = "0x19E5580", VA = "0x1819E6B80")]
    public DailyQuest(
        RepeatableQuestTemplate template,
        QuestStatusData statusData,
        Dictionary<MongoID, TaskConditionCounter> conditionCounters,
        bool fromServer,
        bool inRaid
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191F3 token=0x60191F3 RVA=0x19E6B80");
    }

    [Token(Token = "0x60191F4")]
    [Address(RVA = "0x19E6E60", Offset = "0x19E5860", VA = "0x1819E6E60")]
    [AsyncStateMachine(typeof(_003CWaitForExpiration_003Ed__13))]
    private Task WaitForExpiration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191F4 token=0x60191F4 RVA=0x19E6E60");
    }

    [Token(Token = "0x60191F5")]
    [Address(RVA = "0x19E7010", Offset = "0x19E5A10", VA = "0x1819E7010")]
    public void SetExpired()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191F5 token=0x60191F5 RVA=0x19E7010");
    }
}
