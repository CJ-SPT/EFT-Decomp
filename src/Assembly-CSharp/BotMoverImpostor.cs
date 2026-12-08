// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200051E")]
public class BotMoverImpostor : BotMover
{
    [Token(Token = "0x4001C5D")]
    [FieldOffset(Offset = "0x1B0")]
    private readonly BotFrameMoveContext _lastContext;

    [Token(Token = "0x4001C5E")]
    [FieldOffset(Offset = "0x1B8")]
    private bool _isWorks;

    [Token(Token = "0x4001C5F")]
    [FieldOffset(Offset = "0x1BC")]
    private CollisionFlags _lastFlags;

    [Token(Token = "0x4001C60")]
    [FieldOffset(Offset = "0x1C0")]
    private readonly BotMoverInertion _inertion;

    [Token(Token = "0x4001C61")]
    [FieldOffset(Offset = "0x1C8")]
    private float _maxStepPerFrame;

    [Token(Token = "0x1700061D")]
    public override bool IsImpostorWorks
    {
        [Token(Token = "0x6002643")]
        [Address(RVA = "0x1AD0070", Offset = "0x1ACEA70", VA = "0x181AD0070", Slot = "4")]
        get
        {
            // Reimplemented token=0x06002643 nativeRVA=0x1AD0070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isWorks;
        }
    }

    [Token(Token = "0x1700061E")]
    public override bool Blocked
    {
        [Token(Token = "0x6002644")]
        [Address(RVA = "0x1AD0080", Offset = "0x1ACEA80", VA = "0x181AD0080", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002644 token=0x6002644 RVA=0x1AD0080"); }
    }

    [Token(Token = "0x6002645")]
    [Address(RVA = "0x1AD0090", Offset = "0x1ACEA90", VA = "0x181AD0090")]
    public BotMoverImpostor(BotOwner owner, Player player, AICoversData covers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002645 token=0x6002645 RVA=0x1AD0090");
    }

    [Token(Token = "0x6002646")]
    [Address(RVA = "0x1AD03F0", Offset = "0x1ACEDF0", VA = "0x181AD03F0", Slot = "19")]
    protected override void InertionUpdateOnCoef(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002646 token=0x6002646 RVA=0x1AD03F0");
    }

    [Token(Token = "0x6002647")]
    [Address(RVA = "0x1AD0440", Offset = "0x1ACEE40", VA = "0x181AD0440", Slot = "7")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002647 token=0x6002647 RVA=0x1AD0440");
    }

    [Token(Token = "0x6002648")]
    [Address(RVA = "0x1AD05A0", Offset = "0x1ACEFA0", VA = "0x181AD05A0")]
    private void OnWayChangedAction(bool havePrevWay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002648 token=0x6002648 RVA=0x1AD05A0");
    }

    [Token(Token = "0x6002649")]
    [Address(RVA = "0x1AD0630", Offset = "0x1ACF030", VA = "0x181AD0630", Slot = "12")]
    public override void OnDrawGizmosPrevWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002649 token=0x6002649 RVA=0x1AD0630");
    }

    [Token(Token = "0x600264A")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "14")]
    protected override bool CheckCornerIndexByReachDist(float distCur, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600264A token=0x600264A RVA=0x746A10");
    }

    [Token(Token = "0x600264B")]
    [Address(RVA = "0x1AD0640", Offset = "0x1ACF040", VA = "0x181AD0640", Slot = "15")]
    protected override void SetLastContex(float remainDist, Vector3 directionMove, Vector3 targetPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600264B token=0x600264B RVA=0x1AD0640");
    }

    [Token(Token = "0x600264C")]
    [Address(RVA = "0x1AD0910", Offset = "0x1ACF310", VA = "0x181AD0910", Slot = "16")]
    protected override bool CheckIsOnPoint(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600264C token=0x600264C RVA=0x1AD0910");
    }

    [Token(Token = "0x600264D")]
    [Address(RVA = "0x1AD0A70", Offset = "0x1ACF470", VA = "0x181AD0A70")]
    private void OnMotionApplied(CollisionFlags flags, Vector3 deltaMove)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600264D token=0x600264D RVA=0x1AD0A70");
    }

    [Token(Token = "0x600264E")]
    [Address(RVA = "0x1AD12B0", Offset = "0x1ACFCB0", VA = "0x181AD12B0", Slot = "18")]
    protected override Vector3 InertionOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600264E token=0x600264E RVA=0x1AD12B0");
    }

    [Token(Token = "0x600264F")]
    [Address(RVA = "0x1AD1360", Offset = "0x1ACFD60", VA = "0x181AD1360", Slot = "21")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600264F token=0x600264F RVA=0x1AD1360");
    }

    [Token(Token = "0x6002650")]
    [Address(RVA = "0x1AD1510", Offset = "0x1ACFF10", VA = "0x181AD1510")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__9_0(BotMoverState x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002650 token=0x6002650 RVA=0x1AD1510");
    }
}
