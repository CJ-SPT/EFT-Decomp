// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000192")]
public class GoToPointRequestNode : MoveNode<CoreActionResultParams>
{
    [Token(Token = "0x400088A")]
    [FieldOffset(Offset = "0x28")]
    private float _nextUpdTimer;

    [Token(Token = "0x400088B")]
    [FieldOffset(Offset = "0x2C")]
    private Vector3 targetPoint;

    [Token(Token = "0x400088C")]
    [FieldOffset(Offset = "0x38")]
    private bool lastFrameCanShootTotrg;

    [Token(Token = "0x17000283")]
    private GoToPointRequest Request
    {
        [Token(Token = "0x60009AC")]
        [Address(RVA = "0x1CE3BE0", Offset = "0x1CE25E0", VA = "0x181CE3BE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009AC token=0x60009AC RVA=0x1CE3BE0"); }
    }

    [Token(Token = "0x60009AD")]
    [Address(RVA = "0x1CE3C80", Offset = "0x1CE2680", VA = "0x181CE3C80")]
    public GoToPointRequestNode(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009AD token=0x60009AD RVA=0x1CE3C80");
    }

    [Token(Token = "0x60009AE")]
    [Address(RVA = "0x1CE3CD0", Offset = "0x1CE26D0", VA = "0x181CE3CD0", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009AE token=0x60009AE RVA=0x1CE3CD0");
    }

    [Token(Token = "0x60009AF")]
    [Address(RVA = "0x1CE3F50", Offset = "0x1CE2950", VA = "0x181CE3F50")]
    private void SearchAround()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009AF token=0x60009AF RVA=0x1CE3F50");
    }

    [Token(Token = "0x60009B0")]
    [Address(RVA = "0x1CE3FB0", Offset = "0x1CE29B0", VA = "0x181CE3FB0")]
    private void InPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009B0 token=0x60009B0 RVA=0x1CE3FB0");
    }

    [Token(Token = "0x60009B1")]
    [Address(RVA = "0x1CE4050", Offset = "0x1CE2A50", VA = "0x181CE4050")]
    private void RestartFind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009B1 token=0x60009B1 RVA=0x1CE4050");
    }
}
