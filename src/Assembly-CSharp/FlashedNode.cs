// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200016F")]
public class FlashedNode : Aiming
{
    [Token(Token = "0x4000838")]
    [FieldOffset(Offset = "0x38")]
    private float t;

    [Token(Token = "0x4000839")]
    [FieldOffset(Offset = "0x3C")]
    private Vector3 angLerpFrom;

    [Token(Token = "0x400083A")]
    [FieldOffset(Offset = "0x48")]
    private Vector3 angLerpTo;

    [Token(Token = "0x400083B")]
    [FieldOffset(Offset = "0x54")]
    private Vector3 curTrg;

    [Token(Token = "0x400083C")]
    [FieldOffset(Offset = "0x60")]
    private float endTime;

    [Token(Token = "0x400083D")]
    [FieldOffset(Offset = "0x64")]
    private float deltaTime;

    [Token(Token = "0x400083E")]
    [FieldOffset(Offset = "0x68")]
    private readonly float RndOffset;

    [Token(Token = "0x400083F")]
    [FieldOffset(Offset = "0x6C")]
    private int SingX;

    [Token(Token = "0x4000840")]
    [FieldOffset(Offset = "0x70")]
    private int SingZ;

    [Token(Token = "0x600092B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public static void DrawCross(Vector3 v, Color c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600092B token=0x600092B RVA=0x6C2000");
    }

    [Token(Token = "0x600092C")]
    [Address(RVA = "0x1CD78D0", Offset = "0x1CD62D0", VA = "0x181CD78D0")]
    public FlashedNode(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600092C token=0x600092C RVA=0x1CD78D0");
    }

    [Token(Token = "0x600092D")]
    [Address(RVA = "0x1CD78F0", Offset = "0x1CD62F0", VA = "0x181CD78F0", Slot = "7")]
    public override void UpdateNodeByBrain(AimingResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600092D token=0x600092D RVA=0x1CD78F0");
    }

    [Token(Token = "0x600092E")]
    [Address(RVA = "0x1CD7AE0", Offset = "0x1CD64E0", VA = "0x181CD7AE0", Slot = "10")]
    protected override BotAimTarget? GetTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600092E token=0x600092E RVA=0x1CD7AE0");
    }

    [Token(Token = "0x600092F")]
    [Address(RVA = "0x1CD7B60", Offset = "0x1CD6560", VA = "0x181CD7B60")]
    private void SetVals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600092F token=0x600092F RVA=0x1CD7B60");
    }

    [Token(Token = "0x6000930")]
    [Address(RVA = "0x1CD7E00", Offset = "0x1CD6800", VA = "0x181CD7E00")]
    private Vector3 GetRndDelta()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000930 token=0x6000930 RVA=0x1CD7E00");
    }
}
