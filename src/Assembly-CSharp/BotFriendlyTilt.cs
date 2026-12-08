// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000585")]
public class BotFriendlyTilt : BotData
{
    [Token(Token = "0x2000586")]
    private class TiltPLayerRequests
    {
        [Token(Token = "0x4001E66")]
        [FieldOffset(Offset = "0x10")]
        public int Times;

        [Token(Token = "0x4001E67")]
        [FieldOffset(Offset = "0x14")]
        public float LastTime;

        [Token(Token = "0x6002927")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TiltPLayerRequests()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002927 token=0x6002927 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4001E5B")]
    private const float CHANCE_MUMBLE_TILT = 111f;

    [Token(Token = "0x4001E5C")]
    private const float PLAYER_ANSWER_PERIOD_AFTER_MAX = 6f;

    [Token(Token = "0x4001E5D")]
    private const int PLAYER_ANSWER_TIMES_MAX = 6;

    [Token(Token = "0x4001E5E")]
    private const float SIDE_TILT_PERIOD = 0.5f;

    [Token(Token = "0x4001E5F")]
    private const int TILT_LENGHT = 4;

    [Token(Token = "0x4001E60")]
    [FieldOffset(Offset = "0x18")]
    private readonly float[] _times;

    [Token(Token = "0x4001E61")]
    [FieldOffset(Offset = "0x20")]
    private bool prevTiltSide;

    [Token(Token = "0x4001E62")]
    [FieldOffset(Offset = "0x24")]
    private int _tiltIndex;

    [Token(Token = "0x4001E63")]
    [FieldOffset(Offset = "0x28")]
    private bool _tilting;

    [Token(Token = "0x4001E64")]
    [FieldOffset(Offset = "0x30")]
    private IPlayer _lookTo;

    [Token(Token = "0x4001E65")]
    [FieldOffset(Offset = "0x38")]
    private readonly Dictionary<IPlayer, TiltPLayerRequests> _timesRequests;

    [Token(Token = "0x600291A")]
    [Address(RVA = "0x1B19E60", Offset = "0x1B18860", VA = "0x181B19E60")]
    public BotFriendlyTilt(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600291A token=0x600291A RVA=0x1B19E60");
    }

    [Token(Token = "0x600291B")]
    [Address(RVA = "0x1B1A010", Offset = "0x1B18A10", VA = "0x181B1A010")]
    public void StartTilt(BotsPairData closest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600291B token=0x600291B RVA=0x1B1A010");
    }

    [Token(Token = "0x600291C")]
    [Address(RVA = "0x1B1A050", Offset = "0x1B18A50", VA = "0x181B1A050")]
    public void StartTilt(IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600291C token=0x600291C RVA=0x1B1A050");
    }

    [Token(Token = "0x600291D")]
    [Address(RVA = "0x1B1A340", Offset = "0x1B18D40", VA = "0x181B1A340")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600291D token=0x600291D RVA=0x1B1A340");
    }

    [Token(Token = "0x600291E")]
    [Address(RVA = "0x1B1A3E0", Offset = "0x1B18DE0", VA = "0x181B1A3E0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600291E token=0x600291E RVA=0x1B1A3E0");
    }

    [Token(Token = "0x600291F")]
    [Address(RVA = "0x1B1A820", Offset = "0x1B19220", VA = "0x181B1A820")]
    public void EndTilt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600291F token=0x600291F RVA=0x1B1A820");
    }

    [Token(Token = "0x6002920")]
    [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
    public bool HaveActions()
    {
        // Reimplemented token=0x06002920 nativeRVA=0x90B210.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._tilting;
    }

    [Token(Token = "0x6002921")]
    [Address(RVA = "0x1B1A940", Offset = "0x1B19340", VA = "0x181B1A940")]
    public void TryAddRequest(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002921 token=0x6002921 RVA=0x1B1A940");
    }

    [Token(Token = "0x6002922")]
    [Address(RVA = "0x1B1AE50", Offset = "0x1B19850", VA = "0x181B1AE50")]
    private void PlayerDeadOrUnspawn(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002922 token=0x6002922 RVA=0x1B1AE50");
    }

    [Token(Token = "0x6002923")]
    [Address(RVA = "0x1B1AE60", Offset = "0x1B19860", VA = "0x181B1AE60")]
    private void OnPeaceChange(bool isPeace)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002923 token=0x6002923 RVA=0x1B1AE60");
    }

    [Token(Token = "0x6002924")]
    [Address(RVA = "0x1B1AE70", Offset = "0x1B19870", VA = "0x181B1AE70")]
    private void ApplyRequest(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002924 token=0x6002924 RVA=0x1B1AE70");
    }

    [Token(Token = "0x6002925")]
    [Address(RVA = "0x1B1AFC0", Offset = "0x1B199C0", VA = "0x181B1AFC0")]
    private void TryUnsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002925 token=0x6002925 RVA=0x1B1AFC0");
    }

    [Token(Token = "0x6002926")]
    [Address(RVA = "0x1B1B180", Offset = "0x1B19B80", VA = "0x181B1B180")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002926 token=0x6002926 RVA=0x1B1B180");
    }
}
