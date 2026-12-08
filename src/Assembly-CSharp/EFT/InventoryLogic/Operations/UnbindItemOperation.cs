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

[Token(Token = "0x20031A7")]
public sealed class UnbindItemOperation : AbstractAsyncOperation<UnbindResult>
{
    [Serializable]
    [Token(Token = "0x20031A8")]
    public sealed class UnbindCommand : CommandWithOwner
    {
        [Token(Token = "0x40101A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x40101A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x40101A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("index")]
        public EBoundItem Index;

        [Token(Token = "0x6012DB1")]
        [Address(RVA = "0x11AC710", Offset = "0x11AB110", VA = "0x1811AC710")]
        public UnbindCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DB1 token=0x6012DB1 RVA=0x11AC710");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031A9")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x40101A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40101AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40101AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public UnbindItemOperation _003C_003E4__this;

        [Token(Token = "0x40101AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012DB2")]
        [Address(RVA = "0x11AC7A0", Offset = "0x11AB1A0", VA = "0x1811AC7A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DB2 token=0x6012DB2 RVA=0x11AC7A0");
        }

        [Token(Token = "0x6012DB3")]
        [Address(RVA = "0x11ACA80", Offset = "0x11AB480", VA = "0x1811ACA80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DB3 token=0x6012DB3 RVA=0x11ACA80");
        }
    }

    [Token(Token = "0x40101A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly InventoryController _inventoryController;

    [Token(Token = "0x40101A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly Item _item;

    [Token(Token = "0x40101A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly EBoundItem _index;

    [Token(Token = "0x40101A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly ItemAddress _from;

    [Token(Token = "0x40101A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly bool _removeFromHands;

    [Token(Token = "0x6012DAD")]
    [Address(RVA = "0x11AC0D0", Offset = "0x11AAAD0", VA = "0x1811AC0D0")]
    public UnbindItemOperation(ushort id, InventoryController controller, UnbindResult simulatedResult, bool removeFromHands = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DAD token=0x6012DAD RVA=0x11AC0D0");
    }

    [Token(Token = "0x6012DAE")]
    [Address(RVA = "0x11AC280", Offset = "0x11AAC80", VA = "0x1811AC280", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__6))]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DAE token=0x6012DAE RVA=0x11AC280");
    }

    [Token(Token = "0x6012DAF")]
    [Address(RVA = "0x11AC400", Offset = "0x11AAE00", VA = "0x1811AC400", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DAF token=0x6012DAF RVA=0x11AC400");
    }

    [Token(Token = "0x6012DB0")]
    [Address(RVA = "0x11AC4D0", Offset = "0x11AAED0", VA = "0x1811AC4D0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DB0 token=0x6012DB0 RVA=0x11AC4D0");
    }
}
