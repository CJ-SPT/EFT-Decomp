// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.DataProviding;
using Il2CppDummyDll;

namespace Audio.Data;

[Token(Token = "0x20011F4")]
public class BtrDriverSoundDataContainer : IDataContainer
{
    [Token(Token = "0x4006E59")]
    [FieldOffset(Offset = "0x10")]
    private BtrDriverSoundBankContainer _soundContainer;

    [Token(Token = "0x4006E5A")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<string, EBtrDriverPhraseTrigger> _pathIdToStationTrigger;

    [Token(Token = "0x4006E5B")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<EPlayerSide, EBtrDriverPhraseTrigger> _playerSideToGreetingTrigger;

    [Token(Token = "0x170011F9")]
    public static string LocationID
    {
        [Token(Token = "0x60075FA")]
        [Address(RVA = "0x22270D0", Offset = "0x2225AD0", VA = "0x1822270D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075FA token=0x60075FA RVA=0x22270D0"); }
    }

    [Token(Token = "0x60075FB")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public void SetPhrasesData(BtrDriverSoundBankContainer soundContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075FB token=0x60075FB RVA=0x700780");
    }

    [Token(Token = "0x60075FC")]
    [Address(RVA = "0x2227140", Offset = "0x2225B40", VA = "0x182227140")]
    public bool TryGetNamedStationTrigger(string pathID, out EBtrDriverPhraseTrigger trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075FC token=0x60075FC RVA=0x2227140");
    }

    [Token(Token = "0x60075FD")]
    [Address(RVA = "0x22271B0", Offset = "0x2225BB0", VA = "0x1822271B0")]
    public bool TryGetGreetingTrigger(EPlayerSide playerSide, out EBtrDriverPhraseTrigger trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075FD token=0x60075FD RVA=0x22271B0");
    }

    [Token(Token = "0x60075FE")]
    [Address(RVA = "0x2227270", Offset = "0x2225C70", VA = "0x182227270")]
    public bool TryGetBank(EBtrDriverPhraseTrigger trigger, out SoundBankWithSettings bank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075FE token=0x60075FE RVA=0x2227270");
    }

    [Token(Token = "0x60075FF")]
    [Address(RVA = "0x22273E0", Offset = "0x2225DE0", VA = "0x1822273E0")]
    public BtrDriverSoundDataContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075FF token=0x60075FF RVA=0x22273E0");
    }
}
