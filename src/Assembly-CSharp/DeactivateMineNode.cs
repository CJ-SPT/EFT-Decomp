// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000167")]
public class DeactivateMineNode : MoveNode<CoreActionResultParams>
{
    [Token(Token = "0x4000826")]
    [FieldOffset(Offset = "0x28")]
    private float _nextAct;

    [Token(Token = "0x4000827")]
    private const float CLOSE_SDIST = 5.29f;

    [Token(Token = "0x4000828")]
    [FieldOffset(Offset = "0x30")]
    private AIPeriodAction _periodCHeck;

    [Token(Token = "0x4000829")]
    [FieldOffset(Offset = "0x38")]
    private bool lineCastResult;

    [Token(Token = "0x600090E")]
    [Address(RVA = "0x1CD3D80", Offset = "0x1CD2780", VA = "0x181CD3D80")]
    public DeactivateMineNode(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600090E token=0x600090E RVA=0x1CD3D80");
    }

    [Token(Token = "0x600090F")]
    [Address(RVA = "0x1CD3EF0", Offset = "0x1CD28F0", VA = "0x181CD3EF0")]
    private void RayCastCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600090F token=0x600090F RVA=0x1CD3EF0");
    }

    [Token(Token = "0x6000910")]
    [Address(RVA = "0x1CD40D0", Offset = "0x1CD2AD0", VA = "0x181CD40D0", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000910 token=0x6000910 RVA=0x1CD40D0");
    }

    [Token(Token = "0x6000911")]
    [Address(RVA = "0x1CD4580", Offset = "0x1CD2F80", VA = "0x181CD4580")]
    private void DoDeactivateProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000911 token=0x6000911 RVA=0x1CD4580");
    }

    [Token(Token = "0x6000912")]
    [Address(RVA = "0x1CD45B0", Offset = "0x1CD2FB0", VA = "0x181CD45B0")]
    private void GoToClose(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000912 token=0x6000912 RVA=0x1CD45B0");
    }
}
