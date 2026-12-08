// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using AnimationEventSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BBD")]
public class DropBackpackEventConsumer : BaseEventConsumer, IDropBackPackEvents
{
    [Token(Token = "0x400A1A6")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<IAnimatorEventParameter> m_OnBackpackDropEvent;

    [Token(Token = "0x140001E8")]
    public event Action<IAnimatorEventParameter> OnBackpackDropEvent
    {
        [Token(Token = "0x600B618")]
        [Address(RVA = "0x89AE40", Offset = "0x899840", VA = "0x18089AE40", Slot = "5")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B618 token=0x600B618 RVA=0x89AE40"); }
        [Token(Token = "0x600B619")]
        [Address(RVA = "0x89AF50", Offset = "0x899950", VA = "0x18089AF50", Slot = "6")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B619 token=0x600B619 RVA=0x89AF50"); }
    }

    [Token(Token = "0x600B617")]
    [Address(RVA = "0x89ACE0", Offset = "0x8996E0", VA = "0x18089ACE0")]
    public DropBackpackEventConsumer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B617 token=0x600B617 RVA=0x89ACE0");
    }

    [Token(Token = "0x600B61A")]
    [Address(RVA = "0x89A190", Offset = "0x898B90", VA = "0x18089A190")]
    private void OnBackpackDrop(IAnimatorEventParameter param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B61A token=0x600B61A RVA=0x89A190");
    }
}
