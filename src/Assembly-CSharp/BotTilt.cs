// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200036B")]
public class BotTilt : BotData
{
    [Token(Token = "0x40011EA")]
    [FieldOffset(Offset = "0x18")]
    private bool _coreTilt;

    [Token(Token = "0x40011EB")]
    [FieldOffset(Offset = "0x19")]
    private readonly bool _canITilt;

    [Token(Token = "0x40011EC")]
    [FieldOffset(Offset = "0x1C")]
    private float tiltOff;

    [Token(Token = "0x40011ED")]
    [FieldOffset(Offset = "0x20")]
    private float _curTilt;

    [Token(Token = "0x40011EE")]
    [FieldOffset(Offset = "0x24")]
    private BotTiltType _botTiltType;

    [Token(Token = "0x6001678")]
    [Address(RVA = "0xC1EBB0", Offset = "0xC1D5B0", VA = "0x180C1EBB0")]
    public BotTilt(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001678 token=0x6001678 RVA=0xC1EBB0");
    }

    [Token(Token = "0x6001679")]
    [Address(RVA = "0xC1ED00", Offset = "0xC1D700", VA = "0x180C1ED00")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001679 token=0x6001679 RVA=0xC1ED00");
    }

    [Token(Token = "0x600167A")]
    [Address(RVA = "0xC1EDF0", Offset = "0xC1D7F0", VA = "0x180C1EDF0")]
    public static void TryTiltToEnemySide(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600167A token=0x600167A RVA=0xC1EDF0");
    }

    [Token(Token = "0x600167B")]
    [Address(RVA = "0xC1F010", Offset = "0xC1DA10", VA = "0x180C1F010")]
    public void Stop(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600167B token=0x600167B RVA=0xC1F010");
    }

    [Token(Token = "0x600167C")]
    [Address(RVA = "0xC1F060", Offset = "0xC1DA60", VA = "0x180C1F060")]
    public void Set(BotTiltType tiltSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600167C token=0x600167C RVA=0xC1F060");
    }

    [Token(Token = "0x600167D")]
    [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
    public float CurStatus()
    {
        // Reimplemented token=0x0600167D nativeRVA=0x7D5CA0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._curTilt;
    }
}
