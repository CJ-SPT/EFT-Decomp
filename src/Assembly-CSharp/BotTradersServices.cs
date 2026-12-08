// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000361")]
public class BotTradersServices
{
    [Token(Token = "0x40011C2")]
    [FieldOffset(Offset = "0x10")]
    private BotLighthouseKeeperServices _lighthouseKeeperServices;

    [Token(Token = "0x40011C3")]
    [FieldOffset(Offset = "0x18")]
    private BotBTRService _btrServices;

    [Token(Token = "0x170004EF")]
    public BotLighthouseKeeperServices LighthouseKeeperServices
    {
        [Token(Token = "0x6001623")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06001623 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lighthouseKeeperServices;
        }
    }

    [Token(Token = "0x170004F0")]
    public BotBTRService BTRServices
    {
        [Token(Token = "0x6001624")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06001624 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._btrServices;
        }
    }

    [Token(Token = "0x6001625")]
    [Address(RVA = "0xC13C60", Offset = "0xC12660", VA = "0x180C13C60")]
    public BotTradersServices(BotsController botController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001625 token=0x6001625 RVA=0xC13C60");
    }

    [Token(Token = "0x6001626")]
    [Address(RVA = "0xC13EC0", Offset = "0xC128C0", VA = "0x180C13EC0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001626 token=0x6001626 RVA=0xC13EC0");
    }
}
