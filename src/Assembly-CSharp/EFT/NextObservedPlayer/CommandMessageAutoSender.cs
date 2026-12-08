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
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029B6")]
public class CommandMessageAutoSender
{
    [Token(Token = "0x20029B7")]
    public interface IChecker
    {
        [Token(Token = "0x6010447")]
        bool IsChanged();
    }

    [Token(Token = "0x20029B8")]
    public class Checker<T> : IChecker
        where T : IComparable
    {
        [Token(Token = "0x400E6AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private T _lastValue;

        [Token(Token = "0x400E6AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private T _currentValue;

        [Token(Token = "0x400E6AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private Func<T> _originValueGetter;

        [Token(Token = "0x6010448")]
        public Checker(Func<T> valueGetter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010448 token=0x6010448 RVA=unavailable");
        }

        [Token(Token = "0x6010449")]
        public bool IsChanged()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010449 token=0x6010449 RVA=unavailable");
        }

        [Token(Token = "0x601044A")]
        protected virtual bool CompareValues()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601044A token=0x601044A RVA=unavailable");
        }
    }

    [Token(Token = "0x20029B9")]
    public class FloatChecker : IChecker
    {
        [Token(Token = "0x400E6AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private float _lastValue;

        [Token(Token = "0x400E6B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        private float _currentValue;

        [Token(Token = "0x400E6B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Func<float> _originValueGetter;

        [Token(Token = "0x601044B")]
        [Address(RVA = "0xF083C0", Offset = "0xF06DC0", VA = "0x180F083C0")]
        public FloatChecker(Func<float> valueGetter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601044B token=0x601044B RVA=0xF083C0");
        }

        [Token(Token = "0x601044C")]
        [Address(RVA = "0xF08430", Offset = "0xF06E30", VA = "0x180F08430", Slot = "4")]
        public bool IsChanged()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601044C token=0x601044C RVA=0xF08430");
        }
    }

    [Token(Token = "0x20029BA")]
    public class BoolChecker : IChecker
    {
        [Token(Token = "0x400E6B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private bool _lastValue;

        [Token(Token = "0x400E6B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x11")]
        private bool _currentValue;

        [Token(Token = "0x400E6B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private Func<bool> _originValueGetter;

        [Token(Token = "0x601044D")]
        [Address(RVA = "0xF08480", Offset = "0xF06E80", VA = "0x180F08480")]
        public BoolChecker(Func<bool> valueGetter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601044D token=0x601044D RVA=0xF08480");
        }

        [Token(Token = "0x601044E")]
        [Address(RVA = "0xF084F0", Offset = "0xF06EF0", VA = "0x180F084F0", Slot = "4")]
        public bool IsChanged()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601044E token=0x601044E RVA=0xF084F0");
        }
    }

    [Token(Token = "0x20029BB")]
    public class EnumChecker<T> : IChecker
        where T : struct, Enum
    {
        [Token(Token = "0x400E6B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private T _lastValue;

        [Token(Token = "0x400E6B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private T _currentValue;

        [Token(Token = "0x400E6B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private Func<T> _originValueGetter;

        [Token(Token = "0x601044F")]
        public EnumChecker(Func<T> valueGetter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601044F token=0x601044F RVA=unavailable");
        }

        [Token(Token = "0x6010450")]
        public bool IsChanged()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010450 token=0x6010450 RVA=unavailable");
        }

        [Token(Token = "0x6010451")]
        protected virtual bool CompareValues()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010451 token=0x6010451 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20029BC")]
    [CompilerGenerated]
    private struct _003CStartCommandChecker_003Ed__22 : IAsyncStateMachine
    {
        [Token(Token = "0x400E6B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400E6B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400E6BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CommandMessageAutoSender _003C_003E4__this;

        [Token(Token = "0x400E6BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010452")]
        [Address(RVA = "0xF08540", Offset = "0xF06F40", VA = "0x180F08540", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010452 token=0x6010452 RVA=0xF08540");
        }

        [Token(Token = "0x6010453")]
        [Address(RVA = "0xF08760", Offset = "0xF07160", VA = "0x180F08760", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010453 token=0x6010453 RVA=0xF08760");
        }
    }

    [Token(Token = "0x20029BD")]
    [CompilerGenerated]
    private sealed class _003CStartCommandCheckerCoroutine_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400E6BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400E6BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400E6BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CommandMessageAutoSender _003C_003E4__this;

        [Token(Token = "0x17002775")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6010457")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010457 token=0x6010457 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002776")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6010459")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010459 token=0x6010459 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6010454")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CStartCommandCheckerCoroutine_003Ed__23(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010454 token=0x6010454 RVA=0x6C2010");
        }

        [Token(Token = "0x6010455")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010455 token=0x6010455 RVA=0x6C2000");
        }

        [Token(Token = "0x6010456")]
        [Address(RVA = "0xF087C0", Offset = "0xF071C0", VA = "0x180F087C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010456 token=0x6010456 RVA=0xF087C0");
        }

        [Token(Token = "0x6010458")]
        [Address(RVA = "0xF08890", Offset = "0xF07290", VA = "0x180F08890", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010458 token=0x6010458 RVA=0xF08890");
        }
    }

    [Token(Token = "0x400E6A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Func<bool> m__checkCreateCommand;

    [Token(Token = "0x400E6A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action m__createCommandAction;

    [Token(Token = "0x400E6AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private CancellationTokenSource _cancellationToken;

    [Token(Token = "0x400E6AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private List<IChecker> _checkers;

    [Token(Token = "0x14000333")]
    private event Func<bool> _checkCreateCommand
    {
        [Token(Token = "0x6010437")]
        [Address(RVA = "0xF07510", Offset = "0xF05F10", VA = "0x180F07510")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010437 token=0x6010437 RVA=0xF07510"); }
        [Token(Token = "0x6010438")]
        [Address(RVA = "0xF07620", Offset = "0xF06020", VA = "0x180F07620")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010438 token=0x6010438 RVA=0xF07620"); }
    }

    [Token(Token = "0x14000334")]
    private event Action _createCommandAction
    {
        [Token(Token = "0x6010439")]
        [Address(RVA = "0xF07730", Offset = "0xF06130", VA = "0x180F07730")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010439 token=0x6010439 RVA=0xF07730"); }
        [Token(Token = "0x601043A")]
        [Address(RVA = "0xF07820", Offset = "0xF06220", VA = "0x180F07820")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601043A token=0x601043A RVA=0xF07820"); }
    }

    [Token(Token = "0x601043B")]
    [Address(RVA = "0xF07910", Offset = "0xF06310", VA = "0x180F07910")]
    public CommandMessageAutoSender(Action createCommandAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601043B token=0x601043B RVA=0xF07910");
    }

    [Token(Token = "0x601043C")]
    [Address(RVA = "0xF07A30", Offset = "0xF06430", VA = "0x180F07A30")]
    public void RunTaskChecker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601043C token=0x601043C RVA=0xF07A30");
    }

    [Token(Token = "0x601043D")]
    [Address(RVA = "0xEB6910", Offset = "0xEB5310", VA = "0x180EB6910")]
    public void ForceCreateCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601043D token=0x601043D RVA=0xEB6910");
    }

    [Token(Token = "0x601043E")]
    [Address(RVA = "0xF07D00", Offset = "0xF06700", VA = "0x180F07D00")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601043E token=0x601043E RVA=0xF07D00");
    }

    [Token(Token = "0x601043F")]
    public void AddChecker<T>(Func<T> floatGetter)
        where T : IComparable
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601043F token=0x601043F RVA=unavailable");
    }

    [Token(Token = "0x6010440")]
    [Address(RVA = "0xF07D70", Offset = "0xF06770", VA = "0x180F07D70")]
    public void AddFloatChecker(Func<float> floatGetter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010440 token=0x6010440 RVA=0xF07D70");
    }

    [Token(Token = "0x6010441")]
    [Address(RVA = "0xF07E40", Offset = "0xF06840", VA = "0x180F07E40")]
    public void AddBoolChecker(Func<bool> boolGetter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010441 token=0x6010441 RVA=0xF07E40");
    }

    [Token(Token = "0x6010442")]
    public void AddEnumChecker<T>(Func<T> boolGetter)
        where T : struct, Enum
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010442 token=0x6010442 RVA=unavailable");
    }

    [Token(Token = "0x6010443")]
    [Address(RVA = "0xF07F10", Offset = "0xF06910", VA = "0x180F07F10")]
    public void ManualCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010443 token=0x6010443 RVA=0xF07F10");
    }

    [Token(Token = "0x6010444")]
    [Address(RVA = "0xF07F50", Offset = "0xF06950", VA = "0x180F07F50")]
    [AsyncStateMachine(typeof(_003CStartCommandChecker_003Ed__22))]
    private Task StartCommandChecker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010444 token=0x6010444 RVA=0xF07F50");
    }

    [Token(Token = "0x6010445")]
    [Address(RVA = "0xF08100", Offset = "0xF06B00", VA = "0x180F08100")]
    [IteratorStateMachine(typeof(_003CStartCommandCheckerCoroutine_003Ed__23))]
    public IEnumerator StartCommandCheckerCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010445 token=0x6010445 RVA=0xF08100");
    }

    [Token(Token = "0x6010446")]
    [Address(RVA = "0xF081A0", Offset = "0xF06BA0", VA = "0x180F081A0")]
    private bool NeedToCreateCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010446 token=0x6010446 RVA=0xF081A0");
    }
}
