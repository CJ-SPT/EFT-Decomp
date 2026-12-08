// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200313C")]
public sealed class ApplyKeyOperation : AbstractAsyncOperation<ApplyKeyResult>
{
    [Serializable]
    [Token(Token = "0x200313D")]
    public sealed class ApplyCommand : CommandWithOwners
    {
        [Token(Token = "0x401005C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x401005D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x401005E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [JsonProperty("target")]
        public string Target;

        [Token(Token = "0x6012C0F")]
        [Address(RVA = "0x118D980", Offset = "0x118C380", VA = "0x18118D980")]
        public ApplyCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C0F token=0x6012C0F RVA=0x118D980");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200313E")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x401005F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010060")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x4010061")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ApplyKeyOperation _003C_003E4__this;

        [Token(Token = "0x4010062")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012C10")]
        [Address(RVA = "0x118DA10", Offset = "0x118C410", VA = "0x18118DA10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C10 token=0x6012C10 RVA=0x118DA10");
        }

        [Token(Token = "0x6012C11")]
        [Address(RVA = "0x118DEC0", Offset = "0x118C8C0", VA = "0x18118DEC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C11 token=0x6012C11 RVA=0x118DEC0");
        }
    }

    [Token(Token = "0x4010058")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly KeyComponent _key;

    [Token(Token = "0x4010059")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly ItemAddress _from;

    [Token(Token = "0x401005A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly LockableComponent _lockable;

    [Token(Token = "0x401005B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly ItemAddress _to;

    [Token(Token = "0x6012C0B")]
    [Address(RVA = "0x118D130", Offset = "0x118BB30", VA = "0x18118D130")]
    internal ApplyKeyOperation(ushort id, ItemController controller, ApplyKeyResult applyKeyResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C0B token=0x6012C0B RVA=0x118D130");
    }

    [Token(Token = "0x6012C0C")]
    [Address(RVA = "0x118D350", Offset = "0x118BD50", VA = "0x18118D350", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__5))]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C0C token=0x6012C0C RVA=0x118D350");
    }

    [Token(Token = "0x6012C0D")]
    [Address(RVA = "0x118D4D0", Offset = "0x118BED0", VA = "0x18118D4D0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C0D token=0x6012C0D RVA=0x118D4D0");
    }

    [Token(Token = "0x6012C0E")]
    [Address(RVA = "0x118D610", Offset = "0x118C010", VA = "0x18118D610", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C0E token=0x6012C0E RVA=0x118D610");
    }
}
