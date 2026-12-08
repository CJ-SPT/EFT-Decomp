// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B6D")]
public class UnderbarrelRangeValueHandsOperation
    : BaseHandsOperation<UnderbarrelRangeValueCommandMessage, UnderbarrelRangeValueHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B6E")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EFE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x17002968")]
        public Task Complete
        {
            [Token(Token = "0x6010FEE")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FEE token=0x6010FEE RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010FEF")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FEF token=0x6010FEF RVA=0xAB4690"); }
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002B6F")]
    [CompilerGenerated]
    private struct _003CChangeRangeValue_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x400EFE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400EFE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400EFE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public UnderbarrelRangeValueHandsOperation _003C_003E4__this;

        [Token(Token = "0x400EFE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int currentValue;

        [Token(Token = "0x400EFE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public int targetValue;

        [Token(Token = "0x400EFE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public SafeTaskCompleteSource safeTaskCompleteSource;

        [Token(Token = "0x400EFE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400EFE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x6010FF0")]
        [Address(RVA = "0xFF48D0", Offset = "0xFF32D0", VA = "0x180FF48D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FF0 token=0x6010FF0 RVA=0xFF48D0");
        }

        [Token(Token = "0x6010FF1")]
        [Address(RVA = "0xFF4DC0", Offset = "0xFF37C0", VA = "0x180FF4DC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FF1 token=0x6010FF1 RVA=0xFF4DC0");
        }
    }

    [Token(Token = "0x400EFE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly SafeTaskCompleteSource _safeTaskCompleteSource;

    [Token(Token = "0x6010FE9")]
    [Address(RVA = "0xFF42C0", Offset = "0xFF2CC0", VA = "0x180FF42C0")]
    public static UnderbarrelRangeValueHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FE9 token=0x6010FE9 RVA=0xFF42C0");
    }

    [Token(Token = "0x6010FEA")]
    [Address(RVA = "0xFF4460", Offset = "0xFF2E60", VA = "0x180FF4460", Slot = "12")]
    public override OperationCallbacks Start(UnderbarrelRangeValueCommandMessage input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FEA token=0x6010FEA RVA=0xFF4460");
    }

    [Token(Token = "0x6010FEB")]
    [Address(RVA = "0xFF12D0", Offset = "0xFEFCD0", VA = "0x180FF12D0", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FEB token=0x6010FEB RVA=0xFF12D0");
    }

    [Token(Token = "0x6010FEC")]
    [Address(RVA = "0xFF4530", Offset = "0xFF2F30", VA = "0x180FF4530")]
    [AsyncStateMachine(typeof(_003CChangeRangeValue_003Ed__5))]
    private Task ChangeRangeValue(SafeTaskCompleteSource safeTaskCompleteSource, int targetValue, int currentValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FEC token=0x6010FEC RVA=0xFF4530");
    }

    [Token(Token = "0x6010FED")]
    [Address(RVA = "0xFF4760", Offset = "0xFF3160", VA = "0x180FF4760")]
    public UnderbarrelRangeValueHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010FED token=0x6010FED RVA=0xFF4760");
    }
}
