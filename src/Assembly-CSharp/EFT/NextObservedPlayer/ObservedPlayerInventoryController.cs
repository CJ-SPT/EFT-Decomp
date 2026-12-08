// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002AFD")]
public sealed class ObservedPlayerInventoryController : InventoryController, IOperationHandler, IDisposable
{
    [Token(Token = "0x2002AFE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x400ED90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource weaponOut;

        [Token(Token = "0x6010CA0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CA0 token=0x6010CA0 RVA=0x6C2000");
        }

        [Token(Token = "0x6010CA1")]
        [Address(RVA = "0xFBECD0", Offset = "0xFBD6D0", VA = "0x180FBECD0")]
        internal void _003CAwaitHandsChangesBeforeThrow_003Eg__Handler_007C0(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CA1 token=0x6010CA1 RVA=0xFBECD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002AFF")]
    [CompilerGenerated]
    private struct _003CAwaitHandsChangesBeforeThrow_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x400ED91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ED92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ED93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ObservedPlayerInventoryController _003C_003E4__this;

        [Token(Token = "0x400ED94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass16_0 _003C_003E8__1;

        [Token(Token = "0x400ED95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Callback callback;

        [Token(Token = "0x400ED96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Task> _003C_003Eu__1;

        [Token(Token = "0x6010CA2")]
        [Address(RVA = "0xFBED40", Offset = "0xFBD740", VA = "0x180FBED40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CA2 token=0x6010CA2 RVA=0xFBED40");
        }

        [Token(Token = "0x6010CA3")]
        [Address(RVA = "0xFBF770", Offset = "0xFBE170", VA = "0x180FBF770", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CA3 token=0x6010CA3 RVA=0xFBF770");
        }
    }

    [Token(Token = "0x400ED8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private readonly IPlayer _player;

    [Token(Token = "0x400ED8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private readonly ObservedPlayerInventoryInfo _profile;

    [Token(Token = "0x400ED8D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private readonly ObservedPlayerHandsController _handsController;

    [Token(Token = "0x400ED8E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private readonly GameWorld _gameWorld;

    [Token(Token = "0x400ED8F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private readonly Grid _temporaryGrid;

    [Token(Token = "0x6010C91")]
    [Address(RVA = "0xFBCD30", Offset = "0xFBB730", VA = "0x180FBCD30")]
    public ObservedPlayerInventoryController(
        IPlayer player,
        ObservedPlayerInventoryInfo profile,
        ObservedPlayerHandsController handsController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C91 token=0x6010C91 RVA=0xFBCD30");
    }

    [Token(Token = "0x6010C92")]
    [Address(RVA = "0xFBD2C0", Offset = "0xFBBCC0", VA = "0x180FBD2C0", Slot = "84")]
    public override bool TryFindItem(string itemId, out Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C92 token=0x6010C92 RVA=0xFBD2C0");
    }

    [Token(Token = "0x6010C93")]
    [Address(RVA = "0xFBD300", Offset = "0xFBBD00", VA = "0x180FBD300", Slot = "105")]
    protected override IContainer FindContainer(ContainerDescriptor container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C93 token=0x6010C93 RVA=0xFBD300");
    }

    [Token(Token = "0x6010C94")]
    [Address(RVA = "0xFBD500", Offset = "0xFBBF00", VA = "0x180FBD500")]
    public void Execute(ICommandMessage commandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C94 token=0x6010C94 RVA=0xFBD500");
    }

    [Token(Token = "0x6010C95")]
    [Address(RVA = "0xFBD6D0", Offset = "0xFBC0D0", VA = "0x180FBD6D0")]
    public void ExecuteSpectator(ICommandMessage commandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C95 token=0x6010C95 RVA=0xFBD6D0");
    }

    [Token(Token = "0x6010C96")]
    [Address(RVA = "0xFBD860", Offset = "0xFBC260", VA = "0x180FBD860")]
    private void ApplySpectatorInventoryOperation(SpectatorInventoryOperationCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C96 token=0x6010C96 RVA=0xFBD860");
    }

    [Token(Token = "0x6010C97")]
    [Address(RVA = "0xFBD9C0", Offset = "0xFBC3C0", VA = "0x180FBD9C0", Slot = "91")]
    public override void OutProcess(Item item, ItemAddress from, ItemAddress to, IInventoryOperation operation, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C97 token=0x6010C97 RVA=0xFBD9C0");
    }

    [Token(Token = "0x6010C98")]
    [Address(RVA = "0xFBDCB0", Offset = "0xFBC6B0", VA = "0x180FBDCB0", Slot = "148")]
    private OperationCreationResult EFT_002EInventoryLogic_002EIOperationHandler_002ECreateOperationFromDescriptor(
        InventoryOperationDescriptor descriptor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C98 token=0x6010C98 RVA=0xFBDCB0");
    }

    [Token(Token = "0x6010C99")]
    [Address(RVA = "0xFBE160", Offset = "0xFBCB60", VA = "0x180FBE160")]
    public void ApplyDeath(CreateCorpsePacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C99 token=0x6010C99 RVA=0xFBE160");
    }

    [Token(Token = "0x6010C9A")]
    [Address(RVA = "0xFBE2C0", Offset = "0xFBCCC0", VA = "0x180FBE2C0")]
    private void ApplyThrowItemAsLoot(ThrowPatronAsLootCommandMessage commandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C9A token=0x6010C9A RVA=0xFBE2C0");
    }

    [Token(Token = "0x6010C9B")]
    [Address(RVA = "0xFBE3F0", Offset = "0xFBCDF0", VA = "0x180FBE3F0")]
    private void ApplyMedResource(MedEffectResourceCommandMessage commandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C9B token=0x6010C9B RVA=0xFBE3F0");
    }

    [Token(Token = "0x6010C9C")]
    [Address(RVA = "0xFBE6A0", Offset = "0xFBD0A0", VA = "0x180FBE6A0")]
    [AsyncStateMachine(typeof(_003CAwaitHandsChangesBeforeThrow_003Ed__16))]
    private Task AwaitHandsChangesBeforeThrow(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C9C token=0x6010C9C RVA=0xFBE6A0");
    }

    [Token(Token = "0x6010C9D")]
    [Address(RVA = "0xFBE8B0", Offset = "0xFBD2B0", VA = "0x180FBE8B0", Slot = "116")]
    public override Option<Item> FindItemById(MongoID itemId, bool checkDistance = true, bool checkOwnership = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C9D token=0x6010C9D RVA=0xFBE8B0");
    }

    [Token(Token = "0x6010C9E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "149")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C9E token=0x6010C9E RVA=0x6C2000");
    }

    [Token(Token = "0x6010C9F")]
    [Address(RVA = "0xFBEBC0", Offset = "0xFBD5C0", VA = "0x180FBEBC0")]
    [CompilerGenerated]
    private void _003CApplySpectatorInventoryOperation_003Eb__10_0(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C9F token=0x6010C9F RVA=0xFBEBC0");
    }
}
