// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.Tutorial;
using Il2CppDummyDll;

namespace Game.Tutorial;

[Token(Token = "0x2001016")]
public sealed class TimeTillEndTutorialHintController : BaseTutorialHintController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001017")]
    [CompilerGenerated]
    private struct _003CSessionTimerHint_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x4006425")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4006426")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4006427")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float seconds;

        [Token(Token = "0x4006428")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TimeTillEndTutorialHintController _003C_003E4__this;

        [Token(Token = "0x4006429")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6006BE2")]
        [Address(RVA = "0x2179220", Offset = "0x2177C20", VA = "0x182179220", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BE2 token=0x6006BE2 RVA=0x2179220");
        }

        [Token(Token = "0x6006BE3")]
        [Address(RVA = "0x21795C0", Offset = "0x2177FC0", VA = "0x1821795C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BE3 token=0x6006BE3 RVA=0x21795C0");
        }
    }

    [Token(Token = "0x4006423")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private float[] _sessionTimeHints;

    [Token(Token = "0x4006424")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private CancellationTokenSource _cancellationTokenSource;

    [Token(Token = "0x6006BDF")]
    [Address(RVA = "0x2178B70", Offset = "0x2177570", VA = "0x182178B70")]
    public TimeTillEndTutorialHintController(
        TutorialHintData hint,
        Player player,
        Action<TutorialHintData> showHint,
        Action<TutorialHintData> closeHint
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BDF token=0x6006BDF RVA=0x2178B70");
    }

    [Token(Token = "0x6006BE0")]
    [Address(RVA = "0x2178FF0", Offset = "0x21779F0", VA = "0x182178FF0")]
    [AsyncStateMachine(typeof(_003CSessionTimerHint_003Ed__3))]
    private Task SessionTimerHint(float seconds, TutorialHintData message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BE0 token=0x6006BE0 RVA=0x2178FF0");
    }

    [Token(Token = "0x6006BE1")]
    [Address(RVA = "0x21791B0", Offset = "0x2177BB0", VA = "0x1821791B0", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BE1 token=0x6006BE1 RVA=0x21791B0");
    }
}
