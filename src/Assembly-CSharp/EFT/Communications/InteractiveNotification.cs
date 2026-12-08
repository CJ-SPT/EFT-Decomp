// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x200240B")]
public abstract class InteractiveNotification : Notification
{
    [Token(Token = "0x400CCB5")]
    [FieldOffset(Offset = "0x30")]
    private Action _onClick;

    [NonSerialized]
    [Token(Token = "0x400CCB6")]
    [FieldOffset(Offset = "0x38")]
    public BindableEvent OnRemove;

    [Token(Token = "0x600E3DF")]
    [Address(RVA = "0xCA0750", Offset = "0xC9F150", VA = "0x180CA0750")]
    protected InteractiveNotification(Action onClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3DF token=0x600E3DF RVA=0xCA0750");
    }

    [Token(Token = "0x600E3E0")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    protected void Init(Action onClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3E0 token=0x600E3E0 RVA=0x7D5EE0");
    }

    [Token(Token = "0x600E3E1")]
    [Address(RVA = "0xCA0860", Offset = "0xC9F260", VA = "0x180CA0860", Slot = "12")]
    public virtual void OnClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E3E1 token=0x600E3E1 RVA=0xCA0860");
    }
}
