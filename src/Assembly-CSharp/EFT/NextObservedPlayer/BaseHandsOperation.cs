// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A5C")]
public abstract class BaseHandsOperation<TI, TO> : IHandOperation, IHandOperationLifeCircle
    where TO : IHandsOperationResult
{
    [Token(Token = "0x400E96B")]
    [FieldOffset(Offset = "0x0")]
    protected BaseAnimationHandsController _handsController;

    [Token(Token = "0x400E96C")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly HandsOperationAnimatorCallbacks Callbacks__BackingField;

    [Token(Token = "0x17002803")]
    public HandsOperationAnimatorCallbacks Callbacks
    {
        [Token(Token = "0x6010882")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010882 token=0x6010882 RVA=unavailable"); }
    }

    [Token(Token = "0x17002804")]
    public virtual bool CanFastForward
    {
        [Token(Token = "0x6010883")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010883 token=0x6010883 RVA=unavailable"); }
    }

    [Token(Token = "0x6010884")]
    public abstract TO Start(TI input);

    [Token(Token = "0x6010885")]
    public void SetController(BaseAnimationHandsController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010885 token=0x6010885 RVA=unavailable");
    }

    [Token(Token = "0x6010886")]
    public virtual void Entry(IHandOperation from)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010886 token=0x6010886 RVA=unavailable");
    }

    [Token(Token = "0x6010887")]
    public virtual void Transition(Type toOperation, IHandOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010887 token=0x6010887 RVA=unavailable");
    }

    [Token(Token = "0x6010888")]
    public virtual void Exit(IHandOperation to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010888 token=0x6010888 RVA=unavailable");
    }

    [Token(Token = "0x6010889")]
    public abstract void FastForward();

    [Token(Token = "0x601088A")]
    public virtual void CheckAbort(CommandMessageType messageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601088A token=0x601088A RVA=unavailable");
    }

    [Token(Token = "0x601088B")]
    protected BaseHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601088B token=0x601088B RVA=unavailable");
    }
}
