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

[Token(Token = "0x20042AF")]
public sealed class RepeatableQuestUpdater
{
    [Serializable]
    [Token(Token = "0x20042B0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4015856")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4015857")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<RepeatableQuestsRange, int> _003C_003E9__11_0;

        [Token(Token = "0x60194D5")]
        [Address(RVA = "0x1A1B3E0", Offset = "0x1A19DE0", VA = "0x181A1B3E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194D5 token=0x60194D5 RVA=0x1A1B3E0");
        }

        [Token(Token = "0x60194D6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194D6 token=0x60194D6 RVA=0x6C2000");
        }

        [Token(Token = "0x60194D7")]
        [Address(RVA = "0x1A1B480", Offset = "0x1A19E80", VA = "0x181A1B480")]
        internal int _003CGetDailyQuests_003Eb__11_0(RepeatableQuestsRange questRange)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194D7 token=0x60194D7 RVA=0x1A1B480");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20042B1")]
    [CompilerGenerated]
    private struct _003CGetDailyQuests_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x4015858")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015859")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<int> _003C_003Et__builder;

        [Token(Token = "0x401585A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RepeatableQuestUpdater _003C_003E4__this;

        [Token(Token = "0x401585B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<RepeatableQuestsRange[]> _003C_003Eu__1;

        [Token(Token = "0x60194D8")]
        [Address(RVA = "0x1A1B4A0", Offset = "0x1A19EA0", VA = "0x181A1B4A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194D8 token=0x60194D8 RVA=0x1A1B4A0");
        }

        [Token(Token = "0x60194D9")]
        [Address(RVA = "0x1A1BC10", Offset = "0x1A1A610", VA = "0x181A1BC10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194D9 token=0x60194D9 RVA=0x1A1BC10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20042B2")]
    [CompilerGenerated]
    private struct _003CUpdateDailyQuests_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x401585C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401585D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401585E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RepeatableQuestUpdater _003C_003E4__this;

        [Token(Token = "0x401585F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<int> _003C_003Eu__1;

        [Token(Token = "0x4015860")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x60194DA")]
        [Address(RVA = "0x1A1BC80", Offset = "0x1A1A680", VA = "0x181A1BC80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194DA token=0x60194DA RVA=0x1A1BC80");
        }

        [Token(Token = "0x60194DB")]
        [Address(RVA = "0x1A1C570", Offset = "0x1A1AF70", VA = "0x181A1C570", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194DB token=0x60194DB RVA=0x1A1C570");
        }
    }

    [Token(Token = "0x4015850")]
    private const int MIN_REPEAT_DELAY_SECONDS = 30;

    [Token(Token = "0x4015851")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<IEnumerable<RepeatableQuestsRange>, bool> m_OnDailyQuestsUpdated;

    [Token(Token = "0x4015852")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly IQuestSession _session;

    [Token(Token = "0x4015853")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private Task<RepeatableQuestsRange[]> _prefetchedQuestsTask;

    [Token(Token = "0x4015854")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private CancellationTokenSource _cancellation;

    [Token(Token = "0x4015855")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly TaskCompletionSource<bool> _loadingTaskSource;

    [Token(Token = "0x14000526")]
    public event Action<IEnumerable<RepeatableQuestsRange>, bool> OnDailyQuestsUpdated
    {
        [Token(Token = "0x60194CD")]
        [Address(RVA = "0x1A1A8B0", Offset = "0x1A192B0", VA = "0x181A1A8B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194CD token=0x60194CD RVA=0x1A1A8B0"); }
        [Token(Token = "0x60194CE")]
        [Address(RVA = "0x1A1A9C0", Offset = "0x1A193C0", VA = "0x181A1A9C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194CE token=0x60194CE RVA=0x1A1A9C0"); }
    }

    [Token(Token = "0x60194CF")]
    [Address(RVA = "0x1A1AAD0", Offset = "0x1A194D0", VA = "0x181A1AAD0")]
    public RepeatableQuestUpdater(IQuestSession session, [Optional] Task<RepeatableQuestsRange[]> prefetchedQuestsTask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194CF token=0x60194CF RVA=0x1A1AAD0");
    }

    [Token(Token = "0x60194D0")]
    [Address(RVA = "0x1A1ACD0", Offset = "0x1A196D0", VA = "0x181A1ACD0")]
    public Task Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194D0 token=0x60194D0 RVA=0x1A1ACD0");
    }

    [Token(Token = "0x60194D1")]
    [Address(RVA = "0x1A1AF30", Offset = "0x1A19930", VA = "0x181A1AF30")]
    [AsyncStateMachine(typeof(_003CUpdateDailyQuests_003Ed__10))]
    private Task UpdateDailyQuests()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194D1 token=0x60194D1 RVA=0x1A1AF30");
    }

    [Token(Token = "0x60194D2")]
    [Address(RVA = "0x1A1B0E0", Offset = "0x1A19AE0", VA = "0x181A1B0E0")]
    [AsyncStateMachine(typeof(_003CGetDailyQuests_003Ed__11))]
    private Task<int> GetDailyQuests()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194D2 token=0x60194D2 RVA=0x1A1B0E0");
    }

    [Token(Token = "0x60194D3")]
    [Address(RVA = "0x1A1B260", Offset = "0x1A19C60", VA = "0x181A1B260")]
    public void StopUpdating()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194D3 token=0x60194D3 RVA=0x1A1B260");
    }

    [Token(Token = "0x60194D4")]
    [Address(RVA = "0x1A1B3D0", Offset = "0x1A19DD0", VA = "0x181A1B3D0")]
    private void ApplicationQuittingHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194D4 token=0x60194D4 RVA=0x1A1B3D0");
    }
}
