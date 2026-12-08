// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using AnimationEventSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BBF")]
public class IntroActionsEventConsumer : BaseEventConsumer, IIntroActionsEvents
{
    [Token(Token = "0x400A1A7")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<IAnimatorEventParameter> m_OnStartRaisingEvent;

    [Token(Token = "0x400A1A8")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<IAnimatorEventParameter> m_OnFinishRaisingEvent;

    [Token(Token = "0x400A1A9")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<IAnimatorEventParameter> m_OnPlaySoundEvent;

    [Token(Token = "0x140001EA")]
    public event Action<IAnimatorEventParameter> OnStartRaisingEvent
    {
        [Token(Token = "0x600B61E")]
        [Address(RVA = "0x89B280", Offset = "0x899C80", VA = "0x18089B280", Slot = "5")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B61E token=0x600B61E RVA=0x89B280"); }
        [Token(Token = "0x600B61F")]
        [Address(RVA = "0x89B390", Offset = "0x899D90", VA = "0x18089B390", Slot = "6")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B61F token=0x600B61F RVA=0x89B390"); }
    }

    [Token(Token = "0x140001EB")]
    public event Action<IAnimatorEventParameter> OnFinishRaisingEvent
    {
        [Token(Token = "0x600B620")]
        [Address(RVA = "0x89B4A0", Offset = "0x899EA0", VA = "0x18089B4A0", Slot = "7")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B620 token=0x600B620 RVA=0x89B4A0"); }
        [Token(Token = "0x600B621")]
        [Address(RVA = "0x89B5B0", Offset = "0x899FB0", VA = "0x18089B5B0", Slot = "8")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B621 token=0x600B621 RVA=0x89B5B0"); }
    }

    [Token(Token = "0x140001EC")]
    public event Action<IAnimatorEventParameter> OnPlaySoundEvent
    {
        [Token(Token = "0x600B622")]
        [Address(RVA = "0x89B6C0", Offset = "0x89A0C0", VA = "0x18089B6C0", Slot = "9")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B622 token=0x600B622 RVA=0x89B6C0"); }
        [Token(Token = "0x600B623")]
        [Address(RVA = "0x89B7D0", Offset = "0x89A1D0", VA = "0x18089B7D0", Slot = "10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B623 token=0x600B623 RVA=0x89B7D0"); }
    }

    [Token(Token = "0x600B61D")]
    [Address(RVA = "0x89B060", Offset = "0x899A60", VA = "0x18089B060")]
    public IntroActionsEventConsumer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B61D token=0x600B61D RVA=0x89B060");
    }

    [Token(Token = "0x600B624")]
    [Address(RVA = "0x89A190", Offset = "0x898B90", VA = "0x18089A190")]
    private void OnStartRaising(IAnimatorEventParameter param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B624 token=0x600B624 RVA=0x89A190");
    }

    [Token(Token = "0x600B625")]
    [Address(RVA = "0x89ACC0", Offset = "0x8996C0", VA = "0x18089ACC0")]
    private void OnFinishRaising(IAnimatorEventParameter param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B625 token=0x600B625 RVA=0x89ACC0");
    }

    [Token(Token = "0x600B626")]
    [Address(RVA = "0x7D6090", Offset = "0x7D4A90", VA = "0x1807D6090")]
    public void OnPlaySound(IAnimatorEventParameter param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B626 token=0x600B626 RVA=0x7D6090");
    }
}
