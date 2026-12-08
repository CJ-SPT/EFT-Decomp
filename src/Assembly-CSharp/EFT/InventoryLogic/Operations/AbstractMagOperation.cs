// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200315D")]
public abstract class AbstractMagOperation<TDescriptorType>
    : AbstractOperation,
        IParentOperation,
        IInventoryOperation,
        IObservedOperation,
        IOperationInfo
    where TDescriptorType : MagOperationDescriptor, new()
{
    [Token(Token = "0x200315E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x40100B8")]
        [FieldOffset(Offset = "0x0")]
        public AbstractMagOperation<TDescriptorType> _003C_003E4__this;

        [Token(Token = "0x40100B9")]
        [FieldOffset(Offset = "0x0")]
        public Callback callback;

        [Token(Token = "0x6012C79")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C79 token=0x6012C79 RVA=unavailable");
        }

        [Token(Token = "0x6012C7A")]
        internal void _003CExecuteInternal_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C7A token=0x6012C7A RVA=unavailable");
        }
    }

    [Token(Token = "0x40100B7")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly AbstractOperation InternalOperation__BackingField;

    [Token(Token = "0x17003047")]
    public AbstractOperation InternalOperation
    {
        [Token(Token = "0x6012C71")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C71 token=0x6012C71 RVA=unavailable"); }
    }

    [Token(Token = "0x6012C72")]
    protected AbstractMagOperation(ushort id, ItemController controller, AbstractOperation internalOperation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C72 token=0x6012C72 RVA=unavailable");
    }

    [Token(Token = "0x6012C73")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C73 token=0x6012C73 RVA=unavailable");
    }

    [Token(Token = "0x6012C74")]
    protected abstract void SucceedAmmoManipulationHandler();

    [Token(Token = "0x6012C75")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C75 token=0x6012C75 RVA=unavailable");
    }

    [Token(Token = "0x6012C76")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C76 token=0x6012C76 RVA=unavailable");
    }

    [Token(Token = "0x6012C77")]
    public sealed override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C77 token=0x6012C77 RVA=unavailable");
    }

    [Token(Token = "0x6012C78")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C78 token=0x6012C78 RVA=unavailable");
    }
}
