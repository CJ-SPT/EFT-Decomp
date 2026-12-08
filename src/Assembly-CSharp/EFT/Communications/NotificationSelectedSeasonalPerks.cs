// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x20023C6")]
public sealed class NotificationSelectedSeasonalPerks : ProfileChangeNotification<MongoID[]>
{
    [Token(Token = "0x20023C7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x400CC5B")]
        [FieldOffset(Offset = "0x10")]
        public string profileId;

        [Token(Token = "0x600E30F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E30F token=0x600E30F RVA=0x6C2000");
        }

        [Token(Token = "0x600E310")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CApplySingleChange_003Eb__0(Profile prof)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E310 token=0x600E310 RVA=0x966AF0");
        }
    }

    [Token(Token = "0x17002051")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E30B")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E30B nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002052")]
    public override string Description
    {
        [Token(Token = "0x600E30C")]
        [Address(RVA = "0xC9BD40", Offset = "0xC9A740", VA = "0x180C9BD40", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E30C token=0x600E30C RVA=0xC9BD40"); }
    }

    [Token(Token = "0x600E30D")]
    [Address(RVA = "0xC9BDE0", Offset = "0xC9A7E0", VA = "0x180C9BDE0", Slot = "13")]
    protected override void ApplySingleChange(IEftSession session, string profileId, MongoID[] perkIds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E30D token=0x600E30D RVA=0xC9BDE0");
    }

    [Token(Token = "0x600E30E")]
    [Address(RVA = "0xC9C020", Offset = "0xC9AA20", VA = "0x180C9C020")]
    public NotificationSelectedSeasonalPerks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E30E token=0x600E30E RVA=0xC9C020");
    }
}
