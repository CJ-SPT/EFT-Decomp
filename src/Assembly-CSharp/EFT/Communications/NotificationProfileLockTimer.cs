// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x20023AD")]
public sealed class NotificationProfileLockTimer : ProfileChangeEventNotification
{
    [Token(Token = "0x20023AE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x400CC55")]
        [FieldOffset(Offset = "0x10")]
        public string profileId;

        [Token(Token = "0x600E2D0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2D0 token=0x600E2D0 RVA=0x6C2000");
        }

        [Token(Token = "0x600E2D1")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CApplySingleChange_003Eb__0(Profile prof)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2D1 token=0x600E2D1 RVA=0x966AF0");
        }
    }

    [Token(Token = "0x17002045")]
    public override ENotificationRequirements Requirement
    {
        [Token(Token = "0x600E2CD")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2CD token=0x600E2CD RVA=0x6C36F0"); }
    }

    [Token(Token = "0x600E2CE")]
    [Address(RVA = "0xC9A730", Offset = "0xC99130", VA = "0x180C9A730", Slot = "13")]
    protected override void ApplySingleChange(IEftSession session, string profileId, double? cooldownSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2CE token=0x600E2CE RVA=0xC9A730");
    }

    [Token(Token = "0x600E2CF")]
    [Address(RVA = "0xC9A720", Offset = "0xC99120", VA = "0x180C9A720")]
    public NotificationProfileLockTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2CF token=0x600E2CF RVA=0xC9A720");
    }
}
