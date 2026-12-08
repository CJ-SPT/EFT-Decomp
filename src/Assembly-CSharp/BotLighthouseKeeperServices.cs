// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000365")]
public class BotLighthouseKeeperServices
{
    [Token(Token = "0x40011CA")]
    private const float CHECK_FRIENDLY_PERIOD = 5f;

    [Token(Token = "0x40011CB")]
    [FieldOffset(Offset = "0x10")]
    private float _nextCheckTime;

    [Token(Token = "0x40011CC")]
    [FieldOffset(Offset = "0x18")]
    private BotsController _botsController;

    [Token(Token = "0x40011CD")]
    [FieldOffset(Offset = "0x20")]
    private List<BotLighthouseKeeperFriendlyExUsecs> _friendlyExUsecs;

    [Token(Token = "0x40011CE")]
    [FieldOffset(Offset = "0x28")]
    private List<BotLighthouseKeeperFriendlyZryachiy> _friendlyZryachiy;

    [Token(Token = "0x40011CF")]
    [FieldOffset(Offset = "0x30")]
    private List<int> _markedPlayers;

    [Token(Token = "0x170004F3")]
    public List<BotLighthouseKeeperFriendlyExUsecs> FriendlyExUsecs
    {
        [Token(Token = "0x600164D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600164D nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._friendlyExUsecs;
        }
    }

    [Token(Token = "0x170004F4")]
    public List<BotLighthouseKeeperFriendlyZryachiy> FriendlyZryachiy
    {
        [Token(Token = "0x600164E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600164E nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._friendlyZryachiy;
        }
    }

    [Token(Token = "0x170004F5")]
    public List<int> MarkedPlayers
    {
        [Token(Token = "0x600164F")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600164F nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._markedPlayers;
        }
    }

    [Token(Token = "0x6001650")]
    [Address(RVA = "0xC1A390", Offset = "0xC18D90", VA = "0x180C1A390")]
    public BotLighthouseKeeperServices(BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001650 token=0x6001650 RVA=0xC1A390");
    }

    [Token(Token = "0x6001651")]
    [Address(RVA = "0xC1A5F0", Offset = "0xC18FF0", VA = "0x180C1A5F0")]
    public bool IsPlayerExUsecFriendly(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001651 token=0x6001651 RVA=0xC1A5F0");
    }

    [Token(Token = "0x6001652")]
    [Address(RVA = "0xC1A840", Offset = "0xC19240", VA = "0x180C1A840")]
    public bool IsPlayerZryachiyFriendly(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001652 token=0x6001652 RVA=0xC1A840");
    }

    [Token(Token = "0x6001653")]
    [Address(RVA = "0xC1AA90", Offset = "0xC19490", VA = "0x180C1AA90")]
    public bool ShallWarn(BotOwner owner, IPlayer playerToWarn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001653 token=0x6001653 RVA=0xC1AA90");
    }

    [Token(Token = "0x6001654")]
    [Address(RVA = "0xC1AC40", Offset = "0xC19640", VA = "0x180C1AC40")]
    public void OnFriendlyExUsecPurchased(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001654 token=0x6001654 RVA=0xC1AC40");
    }

    [Token(Token = "0x6001655")]
    [Address(RVA = "0xC1AE00", Offset = "0xC19800", VA = "0x180C1AE00")]
    public void OnFriendlyZryachiyPurchased(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001655 token=0x6001655 RVA=0xC1AE00");
    }

    [Token(Token = "0x6001656")]
    [Address(RVA = "0xC1AF00", Offset = "0xC19900", VA = "0x180C1AF00")]
    public void CancelAllLighthouseKeeperServicesForPlayersTeam(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001656 token=0x6001656 RVA=0xC1AF00");
    }

    [Token(Token = "0x6001657")]
    [Address(RVA = "0xC1B290", Offset = "0xC19C90", VA = "0x180C1B290")]
    private void CancelAllLighthouseKeeperServicesForPlayersTeam(string playerProfileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001657 token=0x6001657 RVA=0xC1B290");
    }

    [Token(Token = "0x6001658")]
    [Address(RVA = "0xC1B4A0", Offset = "0xC19EA0", VA = "0x180C1B4A0")]
    public bool IsExUsecsServiceActive(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001658 token=0x6001658 RVA=0xC1B4A0");
    }

    [Token(Token = "0x6001659")]
    [Address(RVA = "0xC1B6A0", Offset = "0xC1A0A0", VA = "0x180C1B6A0")]
    private void CancelAllServicesForPlayer(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001659 token=0x6001659 RVA=0xC1B6A0");
    }

    [Token(Token = "0x600165A")]
    [Address(RVA = "0xC1C0D0", Offset = "0xC1AAD0", VA = "0x180C1C0D0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600165A token=0x600165A RVA=0xC1C0D0");
    }
}
