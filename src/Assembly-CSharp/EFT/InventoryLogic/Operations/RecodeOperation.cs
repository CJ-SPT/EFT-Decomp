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

[Token(Token = "0x20031D9")]
public sealed class RecodeOperation : AbstractAsyncOperation<RecodeResult>
{
    [Serializable]
    [Token(Token = "0x20031DA")]
    public sealed class RecodeCommand : CommandWithOwner
    {
        [Token(Token = "0x4010231")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4010232")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x4010233")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("value")]
        public bool Value;

        [Token(Token = "0x6012E62")]
        [Address(RVA = "0x11BAFA0", Offset = "0x11B99A0", VA = "0x1811BAFA0")]
        public RecodeCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E62 token=0x6012E62 RVA=0x11BAFA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031DB")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x4010234")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010235")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x4010236")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RecodeOperation _003C_003E4__this;

        [Token(Token = "0x4010237")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012E63")]
        [Address(RVA = "0x11BB030", Offset = "0x11B9A30", VA = "0x1811BB030", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E63 token=0x6012E63 RVA=0x11BB030");
        }

        [Token(Token = "0x6012E64")]
        [Address(RVA = "0x11BB370", Offset = "0x11B9D70", VA = "0x1811BB370", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E64 token=0x6012E64 RVA=0x11BB370");
        }
    }

    [Token(Token = "0x401022E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly RecodableComponent _recodable;

    [Token(Token = "0x401022F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly ItemAddress _from;

    [Token(Token = "0x4010230")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly bool _newValue;

    [Token(Token = "0x6012E5D")]
    [Address(RVA = "0x11BA7F0", Offset = "0x11B91F0", VA = "0x1811BA7F0")]
    internal RecodeOperation(ushort id, ItemController controller, RecodeResult recodeResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E5D token=0x6012E5D RVA=0x11BA7F0");
    }

    [Token(Token = "0x6012E5E")]
    [Address(RVA = "0x11BA950", Offset = "0x11B9350", VA = "0x1811BA950", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__4))]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E5E token=0x6012E5E RVA=0x11BA950");
    }

    [Token(Token = "0x6012E5F")]
    [Address(RVA = "0x11BAAD0", Offset = "0x11B94D0", VA = "0x1811BAAD0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E5F token=0x6012E5F RVA=0x11BAAD0");
    }

    [Token(Token = "0x6012E60")]
    [Address(RVA = "0x11BAB20", Offset = "0x11B9520", VA = "0x1811BAB20", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E60 token=0x6012E60 RVA=0x11BAB20");
    }

    [Token(Token = "0x6012E61")]
    [Address(RVA = "0x11BAD40", Offset = "0x11B9740", VA = "0x1811BAD40", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E61 token=0x6012E61 RVA=0x11BAD40");
    }
}
