// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Communications;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.SessionEnd;
using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x2001ECB")]
internal sealed class SessionResultShowOperation : Operation, NotifierView.IProfileChangeHandler
{
    [Serializable]
    [Token(Token = "0x2001ECC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400B457")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400B458")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Item, DogtagComponent> _003C_003E9__70_0;

        [Token(Token = "0x400B459")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<DogtagComponent, bool> _003C_003E9__70_1;

        [Token(Token = "0x600C74C")]
        [Address(RVA = "0xA4CB20", Offset = "0xA4B520", VA = "0x180A4CB20")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C74C token=0x600C74C RVA=0xA4CB20");
        }

        [Token(Token = "0x600C74D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C74D token=0x600C74D RVA=0x6C2000");
        }

        [Token(Token = "0x600C74E")]
        [Address(RVA = "0xA4CBC0", Offset = "0xA4B5C0", VA = "0x180A4CBC0")]
        internal DogtagComponent _003CRunDeferredAfterDeathScreenInit_003Eb__70_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C74E token=0x600C74E RVA=0xA4CBC0");
        }

        [Token(Token = "0x600C74F")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CRunDeferredAfterDeathScreenInit_003Eb__70_1(DogtagComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C74F token=0x600C74F RVA=0x76A2A0");
        }
    }

    [Token(Token = "0x2001ECD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass58_0
    {
        [Token(Token = "0x400B45A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SessionResultShowOperation _003C_003E4__this;

        [Token(Token = "0x400B45B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string error;

        [Token(Token = "0x600C750")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass58_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C750 token=0x600C750 RVA=0x6C2000");
        }

        [Token(Token = "0x600C751")]
        [Address(RVA = "0xA4CC10", Offset = "0xA4B610", VA = "0x180A4CC10")]
        internal void _003COnInventoryError_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C751 token=0x600C751 RVA=0xA4CC10");
        }
    }

    [Token(Token = "0x2001ECE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass62_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001ECF")]
        private struct _003C_003CReloadProfileCore_003Eb__1_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x400B45E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400B45F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400B460")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass62_0 _003C_003E4__this;

            [Token(Token = "0x400B461")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public CancellationToken reloadToken;

            [Token(Token = "0x400B462")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private _003C_003Ec__DisplayClass62_1 _003C_003E8__1;

            [Token(Token = "0x400B463")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public int generation;

            [Token(Token = "0x400B464")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x400B465")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private TaskAwaiter _003C_003Eu__2;

            [Token(Token = "0x600C755")]
            [Address(RVA = "0xA4CF30", Offset = "0xA4B930", VA = "0x180A4CF30", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C755 token=0x600C755 RVA=0xA4CF30");
            }

            [Token(Token = "0x600C756")]
            [Address(RVA = "0xA4DE30", Offset = "0xA4C830", VA = "0x180A4DE30", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C756 token=0x600C756 RVA=0xA4DE30");
            }
        }

        [Token(Token = "0x400B45C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SessionResultShowOperation _003C_003E4__this;

        [Token(Token = "0x400B45D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CancellationToken token;

        [Token(Token = "0x600C752")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass62_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C752 token=0x600C752 RVA=0x6C2000");
        }

        [Token(Token = "0x600C753")]
        [Address(RVA = "0xA4CCD0", Offset = "0xA4B6D0", VA = "0x180A4CCD0")]
        internal Task _003CReloadProfileCore_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C753 token=0x600C753 RVA=0xA4CCD0");
        }

        [Token(Token = "0x600C754")]
        [Address(RVA = "0xA4CD00", Offset = "0xA4B700", VA = "0x180A4CD00")]
        [AsyncStateMachine(typeof(_003C_003CReloadProfileCore_003Eb__1_003Ed))]
        internal Task _003CReloadProfileCore_003Eb__1(int generation, CancellationToken reloadToken)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C754 token=0x600C754 RVA=0xA4CD00");
        }
    }

    [Token(Token = "0x2001ED0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass62_1
    {
        [Token(Token = "0x400B466")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CancellationToken reloadToken;

        [Token(Token = "0x400B467")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass62_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600C757")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass62_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C757 token=0x600C757 RVA=0x6C2000");
        }

        [Token(Token = "0x600C758")]
        [Address(RVA = "0xA4DE90", Offset = "0xA4C890", VA = "0x180A4DE90")]
        internal Task _003CReloadProfileCore_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C758 token=0x600C758 RVA=0xA4DE90");
        }

        [Token(Token = "0x600C759")]
        [Address(RVA = "0xA4DEF0", Offset = "0xA4C8F0", VA = "0x180A4DEF0")]
        internal Task _003CReloadProfileCore_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C759 token=0x600C759 RVA=0xA4DEF0");
        }
    }

    [Token(Token = "0x2001ED1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass75_0
    {
        [Token(Token = "0x400B468")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> taskSource;

        [Token(Token = "0x600C75A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass75_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C75A token=0x600C75A RVA=0x6C2000");
        }

        [Token(Token = "0x600C75B")]
        [Address(RVA = "0xA4DF20", Offset = "0xA4C920", VA = "0x180A4DF20")]
        internal void _003CTryGoToMainMenu_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C75B token=0x600C75B RVA=0xA4DF20");
        }

        [Token(Token = "0x600C75C")]
        [Address(RVA = "0xA4DF90", Offset = "0xA4C990", VA = "0x180A4DF90")]
        internal void _003CTryGoToMainMenu_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C75C token=0x600C75C RVA=0xA4DF90");
        }
    }

    [Token(Token = "0x2001ED2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass77_0
    {
        [Token(Token = "0x400B469")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SessionResultShowOperation _003C_003E4__this;

        [Token(Token = "0x400B46A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int generation;

        [Token(Token = "0x600C75D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass77_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C75D token=0x600C75D RVA=0x6C2000");
        }

        [Token(Token = "0x600C75E")]
        [Address(RVA = "0xA4E000", Offset = "0xA4CA00", VA = "0x180A4E000")]
        internal void _003CFinishScavSession_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C75E token=0x600C75E RVA=0xA4E000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001ED3")]
    [CompilerGenerated]
    private struct _003CAwaitDeferredAfterDeathScreenInit_003Ed__71 : IAsyncStateMachine
    {
        [Token(Token = "0x400B46B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B46C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B46D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SessionResultShowOperation _003C_003E4__this;

        [Token(Token = "0x400B46E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C75F")]
        [Address(RVA = "0xA4E0C0", Offset = "0xA4CAC0", VA = "0x180A4E0C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C75F token=0x600C75F RVA=0xA4E0C0");
        }

        [Token(Token = "0x600C760")]
        [Address(RVA = "0xA4E2A0", Offset = "0xA4CCA0", VA = "0x180A4E2A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C760 token=0x600C760 RVA=0xA4E2A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001ED4")]
    [CompilerGenerated]
    private struct _003CFinishScavSession_003Ed__77 : IAsyncStateMachine
    {
        [Token(Token = "0x400B46F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B470")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B471")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SessionResultShowOperation _003C_003E4__this;

        [Token(Token = "0x400B472")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int generation;

        [Token(Token = "0x400B473")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass77_0 _003C_003E8__1;

        [Token(Token = "0x400B474")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600C761")]
        [Address(RVA = "0xA4E300", Offset = "0xA4CD00", VA = "0x180A4E300", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C761 token=0x600C761 RVA=0xA4E300");
        }

        [Token(Token = "0x600C762")]
        [Address(RVA = "0xA4E9B0", Offset = "0xA4D3B0", VA = "0x180A4E9B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C762 token=0x600C762 RVA=0xA4E9B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001ED5")]
    [CompilerGenerated]
    private struct _003CGoToMainMenu_003Ed__76 : IAsyncStateMachine
    {
        [Token(Token = "0x400B475")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B476")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B477")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SessionResultShowOperation _003C_003E4__this;

        [Token(Token = "0x400B478")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private int _003Cgeneration_003E5__2;

        [Token(Token = "0x400B479")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IDisposable _003C_003E7__wrap2;

        [Token(Token = "0x400B47A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B47B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x400B47C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__3;

        [Token(Token = "0x600C763")]
        [Address(RVA = "0xA4EA10", Offset = "0xA4D410", VA = "0x180A4EA10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C763 token=0x600C763 RVA=0xA4EA10");
        }

        [Token(Token = "0x600C764")]
        [Address(RVA = "0xA4F7E0", Offset = "0xA4E1E0", VA = "0x180A4F7E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C764 token=0x600C764 RVA=0xA4F7E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001ED6")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__54 : IAsyncStateMachine
    {
        [Token(Token = "0x400B47D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B47E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B47F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SessionResultShowOperation _003C_003E4__this;

        [Token(Token = "0x400B480")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x400B481")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003Cgeneration_003E5__3;

        [Token(Token = "0x400B482")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IDisposable _003C_003E7__wrap3;

        [Token(Token = "0x400B483")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B484")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C765")]
        [Address(RVA = "0xA4F840", Offset = "0xA4E240", VA = "0x180A4F840", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C765 token=0x600C765 RVA=0xA4F840");
        }

        [Token(Token = "0x600C766")]
        [Address(RVA = "0xA50450", Offset = "0xA4EE50", VA = "0x180A50450", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C766 token=0x600C766 RVA=0xA50450");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001ED7")]
    [CompilerGenerated]
    private struct _003COnAfterError_003Ed__59 : IAsyncStateMachine
    {
        [Token(Token = "0x400B485")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B486")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B487")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string error;

        [Token(Token = "0x400B488")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SessionResultShowOperation _003C_003E4__this;

        [Token(Token = "0x400B489")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C767")]
        [Address(RVA = "0xA504B0", Offset = "0xA4EEB0", VA = "0x180A504B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C767 token=0x600C767 RVA=0xA504B0");
        }

        [Token(Token = "0x600C768")]
        [Address(RVA = "0xA507E0", Offset = "0xA4F1E0", VA = "0x180A507E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C768 token=0x600C768 RVA=0xA507E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001ED8")]
    [CompilerGenerated]
    private struct _003CProceedAfterGameOverSaveStatusAsync_003Ed__72 : IAsyncStateMachine
    {
        [Token(Token = "0x400B48A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B48B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B48C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SessionResultShowOperation _003C_003E4__this;

        [Token(Token = "0x400B48D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action action;

        [Token(Token = "0x400B48E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003Cgeneration_003E5__2;

        [Token(Token = "0x400B48F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C769")]
        [Address(RVA = "0xA50840", Offset = "0xA4F240", VA = "0x180A50840", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C769 token=0x600C769 RVA=0xA50840");
        }

        [Token(Token = "0x600C76A")]
        [Address(RVA = "0xA50D20", Offset = "0xA4F720", VA = "0x180A50D20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C76A token=0x600C76A RVA=0xA50D20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001ED9")]
    [CompilerGenerated]
    private struct _003CReloadProfileCore_003Ed__62 : IAsyncStateMachine
    {
        [Token(Token = "0x400B490")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B491")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B492")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SessionResultShowOperation _003C_003E4__this;

        [Token(Token = "0x400B493")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B494")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass62_0 _003C_003E8__1;

        [Token(Token = "0x400B495")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CancellationTokenSource _003Clifetime_003E5__2;

        [Token(Token = "0x400B496")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B497")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x400B498")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<bool> _003C_003Eu__3;

        [Token(Token = "0x600C76B")]
        [Address(RVA = "0xA50D80", Offset = "0xA4F780", VA = "0x180A50D80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C76B token=0x600C76B RVA=0xA50D80");
        }

        [Token(Token = "0x600C76C")]
        [Address(RVA = "0xA51C10", Offset = "0xA50610", VA = "0x180A51C10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C76C token=0x600C76C RVA=0xA51C10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EDA")]
    [CompilerGenerated]
    private struct _003CRunDeferredAfterDeathScreenInit_003Ed__70 : IAsyncStateMachine
    {
        [Token(Token = "0x400B499")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B49A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B49B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SessionResultShowOperation _003C_003E4__this;

        [Token(Token = "0x400B49C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B49D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B49E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IDisposable _003C_003E7__wrap1;

        [Token(Token = "0x400B49F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C76D")]
        [Address(RVA = "0xA51C70", Offset = "0xA50670", VA = "0x180A51C70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C76D token=0x600C76D RVA=0xA51C70");
        }

        [Token(Token = "0x600C76E")]
        [Address(RVA = "0xA52980", Offset = "0xA51380", VA = "0x180A52980", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C76E token=0x600C76E RVA=0xA52980");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EDB")]
    [CompilerGenerated]
    private struct _003CTryGoToMainMenu_003Ed__75 : IAsyncStateMachine
    {
        [Token(Token = "0x400B4A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B4A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B4A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SessionResultShowOperation _003C_003E4__this;

        [Token(Token = "0x400B4A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private int _003Cgeneration_003E5__2;

        [Token(Token = "0x400B4A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600C76F")]
        [Address(RVA = "0xA73020", Offset = "0xA71A20", VA = "0x180A73020", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C76F token=0x600C76F RVA=0xA73020");
        }

        [Token(Token = "0x600C770")]
        [Address(RVA = "0xA73AC0", Offset = "0xA724C0", VA = "0x180A73AC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C770 token=0x600C770 RVA=0xA73AC0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EDC")]
    [CompilerGenerated]
    private struct _003CUpdateHealthController_003Ed__74 : IAsyncStateMachine
    {
        [Token(Token = "0x400B4A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B4A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B4A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SessionResultShowOperation _003C_003E4__this;

        [Token(Token = "0x400B4A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private int _003Cgeneration_003E5__2;

        [Token(Token = "0x400B4A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C771")]
        [Address(RVA = "0xA73B20", Offset = "0xA72520", VA = "0x180A73B20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C771 token=0x600C771 RVA=0xA73B20");
        }

        [Token(Token = "0x600C772")]
        [Address(RVA = "0xA73DD0", Offset = "0xA727D0", VA = "0x180A73DD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C772 token=0x600C772 RVA=0xA73DD0");
        }
    }

    [Token(Token = "0x2001EDD")]
    [CompilerGenerated]
    private sealed class _003CWaitForGameOverSaveStatusRoutine_003Ed__66 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400B4AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400B4AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400B4AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SessionResultShowOperation _003C_003E4__this;

        [Token(Token = "0x400B4AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int generation;

        [Token(Token = "0x400B4AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action action;

        [Token(Token = "0x400B4AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IDisposable _003C_003E7__wrap1;

        [Token(Token = "0x17001D21")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600C777")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C777 token=0x600C777 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001D22")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600C779")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C779 token=0x600C779 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600C773")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CWaitForGameOverSaveStatusRoutine_003Ed__66(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C773 token=0x600C773 RVA=0x6C2010");
        }

        [Token(Token = "0x600C774")]
        [Address(RVA = "0xA73E30", Offset = "0xA72830", VA = "0x180A73E30", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C774 token=0x600C774 RVA=0xA73E30");
        }

        [Token(Token = "0x600C775")]
        [Address(RVA = "0xA73F00", Offset = "0xA72900", VA = "0x180A73F00", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C775 token=0x600C775 RVA=0xA73F00");
        }

        [Token(Token = "0x600C776")]
        [Address(RVA = "0xA74290", Offset = "0xA72C90", VA = "0x180A74290")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C776 token=0x600C776 RVA=0xA74290");
        }

        [Token(Token = "0x600C778")]
        [Address(RVA = "0xA742F0", Offset = "0xA72CF0", VA = "0x180A742F0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C778 token=0x600C778 RVA=0xA742F0");
        }
    }

    [Token(Token = "0x400B43C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private IEftSession _session;

    [Token(Token = "0x400B43D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private string _matchProfileId;

    [Token(Token = "0x400B43E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private Profile _initialExitStatusProfile;

    [Token(Token = "0x400B43F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Profile _savageProfile;

    [Token(Token = "0x400B440")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private LocationSettings.Location _location;

    [Token(Token = "0x400B441")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private ExitStatus _exitStatus;

    [Token(Token = "0x400B442")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private TimeSpan _exitTime;

    [Token(Token = "0x400B443")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private PreloaderUI _preloaderUI;

    [Token(Token = "0x400B444")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private OfflineInventoryController _mainController;

    [Token(Token = "0x400B445")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private OfflineInventoryController _scavController;

    [Token(Token = "0x400B446")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private OfflineHealthController _healthController;

    [Token(Token = "0x400B447")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private DogtagComponent[] _tags;

    [Token(Token = "0x400B448")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private RaidSettings _raidSettings;

    [Token(Token = "0x400B449")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private double _healthUpdateTime;

    [Token(Token = "0x400B44A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private bool _waitingForGameOverSaveStatus;

    [Token(Token = "0x400B44B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private Func<CancellationToken, Task> _deferredAfterDeathScreenAction;

    [Token(Token = "0x400B44C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private Task _deferredAfterDeathScreenTask;

    [Token(Token = "0x400B44D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private Task _profileReloadTask;

    [Token(Token = "0x400B44E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private readonly CancellationTokenSource _lifetime;

    [Token(Token = "0x400B44F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private int _profileGeneration;

    [Token(Token = "0x400B450")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private AFKMonitor _afkMonitor;

    [Token(Token = "0x400B451")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private SessionResultExitStatus.ExitStatusScreenController _exitStatusScreenController;

    [Token(Token = "0x400B452")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private SessionResultKillList.KillListScreenController _killListScreenController;

    [Token(Token = "0x400B453")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private ScavengerInventoryScreen.ScavengerInventoryScreenController _scavInventoryScreenController;

    [Token(Token = "0x400B454")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private SessionResultStatistics.SessionStatisticsScreenController _statisticsScreenController;

    [Token(Token = "0x400B455")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private SessionResultExperienceCount.SessionExperienceScreenController _experienceScreenController;

    [Token(Token = "0x400B456")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private HealthTreatmentScreen.HealthTreatmentScreenController _healthTreatmentScreenController;

    [Token(Token = "0x17001D15")]
    private bool IsSavage
    {
        [Token(Token = "0x600C71A")]
        [Address(RVA = "0xA48430", Offset = "0xA46E30", VA = "0x180A48430")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C71A token=0x600C71A RVA=0xA48430"); }
    }

    [Token(Token = "0x17001D16")]
    private bool IsOnline
    {
        [Token(Token = "0x600C71B")]
        [Address(RVA = "0xA48490", Offset = "0xA46E90", VA = "0x180A48490")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C71B token=0x600C71B RVA=0xA48490"); }
    }

    [Token(Token = "0x17001D17")]
    private Profile SelectedProfile
    {
        [Token(Token = "0x600C71C")]
        [Address(RVA = "0xA484C0", Offset = "0xA46EC0", VA = "0x180A484C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C71C token=0x600C71C RVA=0xA484C0"); }
    }

    [Token(Token = "0x17001D18")]
    private PlayerVisualRepresentation LastPlayerState
    {
        [Token(Token = "0x600C71D")]
        [Address(RVA = "0xA48560", Offset = "0xA46F60", VA = "0x180A48560")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C71D token=0x600C71D RVA=0xA48560"); }
    }

    [Token(Token = "0x17001D19")]
    private new bool Completed
    {
        [Token(Token = "0x600C71E")]
        [Address(RVA = "0xA48630", Offset = "0xA47030", VA = "0x180A48630")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C71E token=0x600C71E RVA=0xA48630"); }
    }

    [Token(Token = "0x17001D1A")]
    private bool Survived
    {
        [Token(Token = "0x600C71F")]
        [Address(RVA = "0xA48760", Offset = "0xA47160", VA = "0x180A48760")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C71F token=0x600C71F RVA=0xA48760"); }
    }

    [Token(Token = "0x17001D1B")]
    private SessionResultExitStatus.ExitStatusScreenController ExitStatusScreenController
    {
        [Token(Token = "0x600C720")]
        [Address(RVA = "0xA48780", Offset = "0xA47180", VA = "0x180A48780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C720 token=0x600C720 RVA=0xA48780"); }
    }

    [Token(Token = "0x17001D1C")]
    private SessionResultKillList.KillListScreenController KillListScreenController
    {
        [Token(Token = "0x600C721")]
        [Address(RVA = "0xA48D50", Offset = "0xA47750", VA = "0x180A48D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C721 token=0x600C721 RVA=0xA48D50"); }
    }

    [Token(Token = "0x17001D1D")]
    private ScavengerInventoryScreen.ScavengerInventoryScreenController ScavInventoryScreenController
    {
        [Token(Token = "0x600C723")]
        [Address(RVA = "0xA49040", Offset = "0xA47A40", VA = "0x180A49040")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C723 token=0x600C723 RVA=0xA49040"); }
    }

    [Token(Token = "0x17001D1E")]
    private SessionResultStatistics.SessionStatisticsScreenController StatisticsScreenController
    {
        [Token(Token = "0x600C724")]
        [Address(RVA = "0xA49240", Offset = "0xA47C40", VA = "0x180A49240")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C724 token=0x600C724 RVA=0xA49240"); }
    }

    [Token(Token = "0x17001D1F")]
    private SessionResultExperienceCount.SessionExperienceScreenController ExperienceScreenController
    {
        [Token(Token = "0x600C726")]
        [Address(RVA = "0xA49560", Offset = "0xA47F60", VA = "0x180A49560")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C726 token=0x600C726 RVA=0xA49560"); }
    }

    [Token(Token = "0x17001D20")]
    private HealthTreatmentScreen.HealthTreatmentScreenController HealthTreatmentScreenController
    {
        [Token(Token = "0x600C727")]
        [Address(RVA = "0xA497C0", Offset = "0xA481C0", VA = "0x180A497C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C727 token=0x600C727 RVA=0xA497C0"); }
    }

    [Token(Token = "0x600C719")]
    [Address(RVA = "0xA47BD0", Offset = "0xA465D0", VA = "0x180A47BD0")]
    internal static SessionResultShowOperation Execute(
        IEftSession session,
        string profileId,
        Profile initialExitStatusProfile,
        Profile savageProfile,
        LocationSettings.Location location,
        ExitStatus exitStatus,
        TimeSpan exitTime,
        RaidSettings raidSettings,
        [Optional] Func<CancellationToken, Task> deferredAfterDeathScreenAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C719 token=0x600C719 RVA=0xA47BD0");
    }

    [Token(Token = "0x600C722")]
    [Address(RVA = "0xA48FC0", Offset = "0xA479C0", VA = "0x180A48FC0")]
    private void ProceedFromKillList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C722 token=0x600C722 RVA=0xA48FC0");
    }

    [Token(Token = "0x600C725")]
    [Address(RVA = "0xA494E0", Offset = "0xA47EE0", VA = "0x180A494E0")]
    private void ProceedFromStatistics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C725 token=0x600C725 RVA=0xA494E0");
    }

    [Token(Token = "0x600C728")]
    [Address(RVA = "0xA49A60", Offset = "0xA48460", VA = "0x180A49A60")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__54))]
    private Task Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C728 token=0x600C728 RVA=0xA49A60");
    }

    [Token(Token = "0x600C729")]
    [Address(RVA = "0xA49C20", Offset = "0xA48620", VA = "0x180A49C20")]
    private void PrepareProfileControllers(Profile mainProfile, Profile scavProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C729 token=0x600C729 RVA=0xA49C20");
    }

    [Token(Token = "0x600C72A")]
    [Address(RVA = "0xA4A100", Offset = "0xA48B00", VA = "0x180A4A100")]
    private void ActivateProfileControllers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C72A token=0x600C72A RVA=0xA4A100");
    }

    [Token(Token = "0x600C72B")]
    [Address(RVA = "0xA4A3C0", Offset = "0xA48DC0", VA = "0x180A4A3C0", Slot = "23")]
    public void OnProfileChangeApplied(ENotificationRequirements requirement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C72B token=0x600C72B RVA=0xA4A3C0");
    }

    [Token(Token = "0x600C72C")]
    [Address(RVA = "0xA4A490", Offset = "0xA48E90", VA = "0x180A4A490")]
    private void OnInventoryError(int errorCode, string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C72C token=0x600C72C RVA=0xA4A490");
    }

    [Token(Token = "0x600C72D")]
    [Address(RVA = "0xA4A700", Offset = "0xA49100", VA = "0x180A4A700")]
    [AsyncStateMachine(typeof(_003COnAfterError_003Ed__59))]
    private Task OnAfterError(string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C72D token=0x600C72D RVA=0xA4A700");
    }

    [Token(Token = "0x600C72E")]
    [Address(RVA = "0xA4A900", Offset = "0xA49300", VA = "0x180A4A900")]
    private Task ReInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C72E token=0x600C72E RVA=0xA4A900");
    }

    [Token(Token = "0x600C72F")]
    [Address(RVA = "0xA4A9E0", Offset = "0xA493E0", VA = "0x180A4A9E0")]
    internal Task RecoverProfile(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C72F token=0x600C72F RVA=0xA4A9E0");
    }

    [Token(Token = "0x600C730")]
    [Address(RVA = "0xA4AAE0", Offset = "0xA494E0", VA = "0x180A4AAE0")]
    [AsyncStateMachine(typeof(_003CReloadProfileCore_003Ed__62))]
    private Task ReloadProfileCore(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C730 token=0x600C730 RVA=0xA4AAE0");
    }

    [Token(Token = "0x600C731")]
    [Address(RVA = "0xA4AD00", Offset = "0xA49700", VA = "0x180A4AD00")]
    private void ShowStatistics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C731 token=0x600C731 RVA=0xA4AD00");
    }

    [Token(Token = "0x600C732")]
    [Address(RVA = "0xA4AD40", Offset = "0xA49740", VA = "0x180A4AD40")]
    private void ShowHealthTreatmentScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C732 token=0x600C732 RVA=0xA4AD40");
    }

    [Token(Token = "0x600C733")]
    [Address(RVA = "0xA4AE30", Offset = "0xA49830", VA = "0x180A4AE30")]
    private void ProceedAfterGameOverSaveStatus(Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C733 token=0x600C733 RVA=0xA4AE30");
    }

    [Token(Token = "0x600C734")]
    [Address(RVA = "0xA4B050", Offset = "0xA49A50", VA = "0x180A4B050")]
    [IteratorStateMachine(typeof(_003CWaitForGameOverSaveStatusRoutine_003Ed__66))]
    private IEnumerator WaitForGameOverSaveStatusRoutine(Action action, int generation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C734 token=0x600C734 RVA=0xA4B050");
    }

    [Token(Token = "0x600C735")]
    [Address(RVA = "0xA4B160", Offset = "0xA49B60", VA = "0x180A4B160")]
    private static bool IsGameOverSaveStatusReceived()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C735 token=0x600C735 RVA=0xA4B160");
    }

    [Token(Token = "0x600C736")]
    [Address(RVA = "0xA4B1E0", Offset = "0xA49BE0", VA = "0x180A4B1E0")]
    private Task ResumeDeferredAfterDeathScreen(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C736 token=0x600C736 RVA=0xA4B1E0");
    }

    [Token(Token = "0x600C737")]
    [Address(RVA = "0xA4B3C0", Offset = "0xA49DC0", VA = "0x180A4B3C0")]
    private void StartDeferredAfterDeathScreenInit(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C737 token=0x600C737 RVA=0xA4B3C0");
    }

    [Token(Token = "0x600C738")]
    [Address(RVA = "0xA4B440", Offset = "0xA49E40", VA = "0x180A4B440")]
    [AsyncStateMachine(typeof(_003CRunDeferredAfterDeathScreenInit_003Ed__70))]
    private Task RunDeferredAfterDeathScreenInit(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C738 token=0x600C738 RVA=0xA4B440");
    }

    [Token(Token = "0x600C739")]
    [Address(RVA = "0xA4B650", Offset = "0xA4A050", VA = "0x180A4B650")]
    [AsyncStateMachine(typeof(_003CAwaitDeferredAfterDeathScreenInit_003Ed__71))]
    private Task AwaitDeferredAfterDeathScreenInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C739 token=0x600C739 RVA=0xA4B650");
    }

    [Token(Token = "0x600C73A")]
    [Address(RVA = "0xA4B800", Offset = "0xA4A200", VA = "0x180A4B800")]
    [AsyncStateMachine(typeof(_003CProceedAfterGameOverSaveStatusAsync_003Ed__72))]
    private Task ProceedAfterGameOverSaveStatusAsync(Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C73A token=0x600C73A RVA=0xA4B800");
    }

    [Token(Token = "0x600C73B")]
    [Address(RVA = "0xA4BA10", Offset = "0xA4A410", VA = "0x180A4BA10")]
    private bool CanContinue(int generation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C73B token=0x600C73B RVA=0xA4BA10");
    }

    [Token(Token = "0x600C73C")]
    [Address(RVA = "0xA4BA50", Offset = "0xA4A450", VA = "0x180A4BA50")]
    [AsyncStateMachine(typeof(_003CUpdateHealthController_003Ed__74))]
    private Task UpdateHealthController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C73C token=0x600C73C RVA=0xA4BA50");
    }

    [Token(Token = "0x600C73D")]
    [Address(RVA = "0xA4BC00", Offset = "0xA4A600", VA = "0x180A4BC00")]
    [AsyncStateMachine(typeof(_003CTryGoToMainMenu_003Ed__75))]
    private Task TryGoToMainMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C73D token=0x600C73D RVA=0xA4BC00");
    }

    [Token(Token = "0x600C73E")]
    [Address(RVA = "0xA4BDB0", Offset = "0xA4A7B0", VA = "0x180A4BDB0")]
    [AsyncStateMachine(typeof(_003CGoToMainMenu_003Ed__76))]
    private Task GoToMainMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C73E token=0x600C73E RVA=0xA4BDB0");
    }

    [Token(Token = "0x600C73F")]
    [Address(RVA = "0xA4BF70", Offset = "0xA4A970", VA = "0x180A4BF70")]
    [AsyncStateMachine(typeof(_003CFinishScavSession_003Ed__77))]
    private Task FinishScavSession(int generation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C73F token=0x600C73F RVA=0xA4BF70");
    }

    [Token(Token = "0x600C740")]
    [Address(RVA = "0xA4C140", Offset = "0xA4AB40", VA = "0x180A4C140")]
    private void ConcludeOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C740 token=0x600C740 RVA=0xA4C140");
    }

    [Token(Token = "0x600C741")]
    [Address(RVA = "0xA4C270", Offset = "0xA4AC70", VA = "0x180A4C270")]
    public SessionResultShowOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C741 token=0x600C741 RVA=0xA4C270");
    }

    [Token(Token = "0x600C742")]
    [Address(RVA = "0xA4C420", Offset = "0xA4AE20", VA = "0x180A4C420")]
    [CompilerGenerated]
    private void _003Cget_ExitStatusScreenController_003Eb__36_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C742 token=0x600C742 RVA=0xA4C420");
    }

    [Token(Token = "0x600C743")]
    [Address(RVA = "0xA4C4A0", Offset = "0xA4AEA0", VA = "0x180A4C4A0")]
    [CompilerGenerated]
    private void _003Cget_ExitStatusScreenController_003Eb__36_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C743 token=0x600C743 RVA=0xA4C4A0");
    }

    [Token(Token = "0x600C744")]
    [Address(RVA = "0xA4C4E0", Offset = "0xA4AEE0", VA = "0x180A4C4E0")]
    [CompilerGenerated]
    private void _003Cget_ExitStatusScreenController_003Eb__36_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C744 token=0x600C744 RVA=0xA4C4E0");
    }

    [Token(Token = "0x600C745")]
    [Address(RVA = "0xA4C560", Offset = "0xA4AF60", VA = "0x180A4C560")]
    [CompilerGenerated]
    private void _003Cget_ExitStatusScreenController_003Eb__36_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C745 token=0x600C745 RVA=0xA4C560");
    }

    [Token(Token = "0x600C746")]
    [Address(RVA = "0xA4C7A0", Offset = "0xA4B1A0", VA = "0x180A4C7A0")]
    [CompilerGenerated]
    private void _003CProceedFromKillList_003Eb__40_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C746 token=0x600C746 RVA=0xA4C7A0");
    }

    [Token(Token = "0x600C747")]
    [Address(RVA = "0xA4C800", Offset = "0xA4B200", VA = "0x180A4C800")]
    [CompilerGenerated]
    private void _003Cget_ScavInventoryScreenController_003Eb__43_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C747 token=0x600C747 RVA=0xA4C800");
    }

    [Token(Token = "0x600C748")]
    [Address(RVA = "0xA4C880", Offset = "0xA4B280", VA = "0x180A4C880")]
    [CompilerGenerated]
    private void _003CProceedFromStatistics_003Eb__47_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C748 token=0x600C748 RVA=0xA4C880");
    }

    [Token(Token = "0x600C749")]
    [Address(RVA = "0xA4C970", Offset = "0xA4B370", VA = "0x180A4C970")]
    [CompilerGenerated]
    private void _003Cget_ExperienceScreenController_003Eb__50_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C749 token=0x600C749 RVA=0xA4C970");
    }

    [Token(Token = "0x600C74A")]
    [Address(RVA = "0xA4C9F0", Offset = "0xA4B3F0", VA = "0x180A4C9F0")]
    [CompilerGenerated]
    private void _003Cget_HealthTreatmentScreenController_003Eb__53_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C74A token=0x600C74A RVA=0xA4C9F0");
    }

    [Token(Token = "0x600C74B")]
    [Address(RVA = "0xA4CA70", Offset = "0xA4B470", VA = "0x180A4CA70")]
    [CompilerGenerated]
    private void _003Cget_HealthTreatmentScreenController_003Eb__53_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C74B token=0x600C74B RVA=0xA4CA70");
    }
}
