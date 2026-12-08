// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x20023F0")]
public sealed class NotificationTapeProgress : NotificationWithText
{
    [Token(Token = "0x400CC97")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_OnStop;

    [Token(Token = "0x400CC98")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private float AudioClipDuration__BackingField;

    [Token(Token = "0x17002092")]
    public float AudioClipDuration
    {
        [Token(Token = "0x600E388")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E388 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AudioClipDuration__BackingField;
        }
        [Token(Token = "0x600E389")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E389 nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AudioClipDuration__BackingField = value;
        }
    }

    [Token(Token = "0x1400028D")]
    public event Action OnStop
    {
        [Token(Token = "0x600E386")]
        [Address(RVA = "0xC9E240", Offset = "0xC9CC40", VA = "0x180C9E240")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E386 token=0x600E386 RVA=0xC9E240"); }
        [Token(Token = "0x600E387")]
        [Address(RVA = "0xC9E330", Offset = "0xC9CD30", VA = "0x180C9E330")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E387 token=0x600E387 RVA=0xC9E330"); }
    }

    [Token(Token = "0x600E38A")]
    [Address(RVA = "0xC9E420", Offset = "0xC9CE20", VA = "0x180C9E420")]
    public NotificationTapeProgress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E38A token=0x600E38A RVA=0xC9E420");
    }

    [Token(Token = "0x600E38B")]
    [Address(RVA = "0xC9E440", Offset = "0xC9CE40", VA = "0x180C9E440")]
    public static NotificationTapeProgress New(string tapeName, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E38B token=0x600E38B RVA=0xC9E440");
    }

    [Token(Token = "0x600E38C")]
    [Address(RVA = "0xC9E520", Offset = "0xC9CF20", VA = "0x180C9E520", Slot = "11")]
    public override BaseNotificationView CreateView(INotificationViewFactory viewFactory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E38C token=0x600E38C RVA=0xC9E520");
    }

    [Token(Token = "0x600E38D")]
    [Address(RVA = "0xC9E640", Offset = "0xC9D040", VA = "0x180C9E640")]
    public void RiseStopEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E38D token=0x600E38D RVA=0xC9E640");
    }
}
