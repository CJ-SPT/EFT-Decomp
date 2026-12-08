// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20004F6")]
public class BotNeutralsCheskData : BotData
{
    [Token(Token = "0x4001B3F")]
    [FieldOffset(Offset = "0x18")]
    private IPlayer _closestsVisible;

    [Token(Token = "0x4001B40")]
    [FieldOffset(Offset = "0x20")]
    private float _periodUpdate;

    [Token(Token = "0x4001B41")]
    [FieldOffset(Offset = "0x24")]
    private float _settedTime;

    [Token(Token = "0x4001B42")]
    private const float PERIOD_CHECK = 5f;

    [Token(Token = "0x170005CF")]
    public IPlayer ClosestsVisible
    {
        [Token(Token = "0x60024B6")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060024B6 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._closestsVisible;
        }
    }

    [Token(Token = "0x60024B7")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotNeutralsCheskData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024B7 token=0x60024B7 RVA=0x700780");
    }

    [Token(Token = "0x60024B8")]
    [Address(RVA = "0x1AAE930", Offset = "0x1AAD330", VA = "0x181AAE930")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024B8 token=0x60024B8 RVA=0x1AAE930");
    }

    [Token(Token = "0x60024B9")]
    [Address(RVA = "0x1AAEDE0", Offset = "0x1AAD7E0", VA = "0x181AAEDE0")]
    public bool CanSeeNeautral(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024B9 token=0x60024B9 RVA=0x1AAEDE0");
    }

    [Token(Token = "0x60024BA")]
    [Address(RVA = "0x1AAF130", Offset = "0x1AADB30", VA = "0x181AAF130")]
    private void SetClosests(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024BA token=0x60024BA RVA=0x1AAF130");
    }

    [Token(Token = "0x60024BB")]
    [Address(RVA = "0x1AAF2D0", Offset = "0x1AADCD0", VA = "0x181AAF2D0")]
    private void OnIPlayerDeadOrUnspawn(IPlayer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024BB token=0x60024BB RVA=0x1AAF2D0");
    }

    [Token(Token = "0x60024BC")]
    [Address(RVA = "0x1AAF2E0", Offset = "0x1AADCE0", VA = "0x181AAF2E0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024BC token=0x60024BC RVA=0x1AAF2E0");
    }

    [Token(Token = "0x60024BD")]
    [Address(RVA = "0x1AAF390", Offset = "0x1AADD90", VA = "0x181AAF390")]
    public bool IsInPeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024BD token=0x60024BD RVA=0x1AAF390");
    }
}
