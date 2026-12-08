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
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20026A7")]
public class QTEController : UIElement
{
    [Serializable]
    [Token(Token = "0x20026A8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D882")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D883")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<GameObject, bool> _003C_003E9__13_0;

        [Token(Token = "0x600F258")]
        [Address(RVA = "0xDD9A60", Offset = "0xDD8460", VA = "0x180DD9A60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F258 token=0x600F258 RVA=0xDD9A60");
        }

        [Token(Token = "0x600F259")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F259 token=0x600F259 RVA=0x6C2000");
        }

        [Token(Token = "0x600F25A")]
        [Address(RVA = "0xDD9B00", Offset = "0xDD8500", VA = "0x180DD9B00")]
        internal bool _003CStop_003Eb__13_0(GameObject spawnedQte)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F25A token=0x600F25A RVA=0xDD9B00");
        }
    }

    [Token(Token = "0x20026A9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x400D884")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public QuickTimeEvent quickTimeEvent;

        [Token(Token = "0x600F25B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F25B token=0x600F25B RVA=0x6C2000");
        }

        [Token(Token = "0x600F25C")]
        [Address(RVA = "0xDD9BD0", Offset = "0xDD85D0", VA = "0x180DD9BD0")]
        internal bool _003CSpawnAction_003Eb__0(QteTemplate q)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F25C token=0x600F25C RVA=0xDD9BD0");
        }
    }

    [Token(Token = "0x20026AA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x400D885")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x600F25D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F25D token=0x600F25D RVA=0x6C2000");
        }

        [Token(Token = "0x600F25E")]
        [Address(RVA = "0xDD9BF0", Offset = "0xDD85F0", VA = "0x180DD9BF0")]
        internal bool _003CStartQteBySequence_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F25E token=0x600F25E RVA=0xDD9BF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026AB")]
    [CompilerGenerated]
    private struct _003CRunEvent_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x400D886")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D887")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400D888")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QTEController _003C_003E4__this;

        [Token(Token = "0x400D889")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public QuickTimeEvent quickTimeEvent;

        [Token(Token = "0x400D88A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x400D88B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private QTEAction _003Caction_003E5__3;

        [Token(Token = "0x400D88C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400D88D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x600F25F")]
        [Address(RVA = "0xDD9C60", Offset = "0xDD8660", VA = "0x180DD9C60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F25F token=0x600F25F RVA=0xDD9C60");
        }

        [Token(Token = "0x600F260")]
        [Address(RVA = "0xDDA440", Offset = "0xDD8E40", VA = "0x180DDA440", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F260 token=0x600F260 RVA=0xDDA440");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026AC")]
    [CompilerGenerated]
    private struct _003CStartQteBySequence_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x400D88E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D88F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<QTEResult> _003C_003Et__builder;

        [Token(Token = "0x400D890")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QTEController _003C_003E4__this;

        [Token(Token = "0x400D891")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IEnumerable<QuickTimeEvent> qteDatas;

        [Token(Token = "0x400D892")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

        [Token(Token = "0x400D893")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Task _003CcancelTask_003E5__2;

        [Token(Token = "0x400D894")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<QuickTimeEvent> _003C_003E7__wrap2;

        [Token(Token = "0x400D895")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Task> _003C_003Eu__1;

        [Token(Token = "0x400D896")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<QTEResult> _003C_003Eu__2;

        [Token(Token = "0x600F261")]
        [Address(RVA = "0xDDA4B0", Offset = "0xDD8EB0", VA = "0x180DDA4B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F261 token=0x600F261 RVA=0xDDA4B0");
        }

        [Token(Token = "0x600F262")]
        [Address(RVA = "0xDDB360", Offset = "0xDD9D60", VA = "0x180DDB360", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F262 token=0x600F262 RVA=0xDDB360");
        }
    }

    [Token(Token = "0x400D87A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private QteTemplate[] _qteTemplates;

    [Token(Token = "0x400D87B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private bool _isLoop;

    [Token(Token = "0x400D87C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private IEnumerable<QuickTimeEvent> _qteDatas;

    [Token(Token = "0x400D87D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly CompositeDisposable _compositeDisposable;

    [Token(Token = "0x400D87E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly List<GameObject> _spawnedQtes;

    [Token(Token = "0x400D87F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private QTEResult _qteResult;

    [Token(Token = "0x400D880")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private bool _forceStop;

    [Token(Token = "0x400D881")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Action<bool, QTEResult> m_OnSingleQteFinished;

    [Token(Token = "0x140002D9")]
    public event Action<bool, QTEResult> OnSingleQteFinished
    {
        [Token(Token = "0x600F251")]
        [Address(RVA = "0xDD88D0", Offset = "0xDD72D0", VA = "0x180DD88D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F251 token=0x600F251 RVA=0xDD88D0"); }
        [Token(Token = "0x600F252")]
        [Address(RVA = "0xDD89F0", Offset = "0xDD73F0", VA = "0x180DD89F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F252 token=0x600F252 RVA=0xDD89F0"); }
    }

    [Token(Token = "0x600F253")]
    [Address(RVA = "0xDD8B10", Offset = "0xDD7510", VA = "0x180DD8B10")]
    private QTEAction SpawnAction(QuickTimeEvent quickTimeEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F253 token=0x600F253 RVA=0xDD8B10");
    }

    [Token(Token = "0x600F254")]
    [Address(RVA = "0xDD9010", Offset = "0xDD7A10", VA = "0x180DD9010")]
    [AsyncStateMachine(typeof(_003CRunEvent_003Ed__11))]
    private Task<bool> RunEvent(QuickTimeEvent quickTimeEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F254 token=0x600F254 RVA=0xDD9010");
    }

    [Token(Token = "0x600F255")]
    [Address(RVA = "0xDD9200", Offset = "0xDD7C00", VA = "0x180DD9200")]
    [AsyncStateMachine(typeof(_003CStartQteBySequence_003Ed__12))]
    public Task<QTEResult> StartQteBySequence(IEnumerable<QuickTimeEvent> qteDatas)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F255 token=0x600F255 RVA=0xDD9200");
    }

    [Token(Token = "0x600F256")]
    [Address(RVA = "0xDD9400", Offset = "0xDD7E00", VA = "0x180DD9400")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F256 token=0x600F256 RVA=0xDD9400");
    }

    [Token(Token = "0x600F257")]
    [Address(RVA = "0xDD97D0", Offset = "0xDD81D0", VA = "0x180DD97D0")]
    public QTEController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F257 token=0x600F257 RVA=0xDD97D0");
    }
}
