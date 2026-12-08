// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x2000527")]
public class BotSteeringWithConstrains : BotSteering
{
    [Token(Token = "0x600268C")]
    [Address(RVA = "0x1AD4B10", Offset = "0x1AD3510", VA = "0x181AD4B10")]
    public BotSteeringWithConstrains([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600268C token=0x600268C RVA=0x1AD4B10");
    }

    [Token(Token = "0x600268D")]
    [Address(RVA = "0x1AD4B20", Offset = "0x1AD3520", VA = "0x181AD4B20", Slot = "4")]
    protected override void SetXAngle(float degPerSec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600268D token=0x600268D RVA=0x1AD4B20");
    }

    [Token(Token = "0x600268E")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
    protected override bool CanSteerToMovingDirection()
    {
        // Reimplemented token=0x0600268E nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }
}
