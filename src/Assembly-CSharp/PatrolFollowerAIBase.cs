// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000559")]
public abstract class PatrolFollowerAIBase
{
    [Token(Token = "0x4001D59")]
    [FieldOffset(Offset = "0x10")]
    protected bool _frontMan;

    [Token(Token = "0x4001D5A")]
    [FieldOffset(Offset = "0x14")]
    protected float _nextGoTime;

    [Token(Token = "0x4001D5B")]
    [FieldOffset(Offset = "0x18")]
    protected bool _closeToPoint;

    [Token(Token = "0x4001D5C")]
    [FieldOffset(Offset = "0x20")]
    protected BotObserveData _observe;

    [Token(Token = "0x4001D5D")]
    [FieldOffset(Offset = "0x28")]
    protected BotOwner _owner;

    [Token(Token = "0x4001D5E")]
    [FieldOffset(Offset = "0x30")]
    protected IBotOwner _persuitable;

    [Token(Token = "0x4001D5F")]
    [FieldOffset(Offset = "0x38")]
    protected bool _someBodyhaveProblems;

    [Token(Token = "0x4001D60")]
    [FieldOffset(Offset = "0x40")]
    protected FollowerPatrolTargetStruct _curSettedTarget;

    [Token(Token = "0x4001D61")]
    [FieldOffset(Offset = "0x60")]
    protected Vector3? _lookSide;

    [Token(Token = "0x4001D62")]
    [FieldOffset(Offset = "0x70")]
    protected PatrolPoint _bossPatrolPoint;

    [Token(Token = "0x4001D63")]
    [FieldOffset(Offset = "0x78")]
    private float _nextPosibleGo;

    [Token(Token = "0x4001D64")]
    [FieldOffset(Offset = "0x7C")]
    [CompilerGenerated]
    private bool HaveProblems__BackingField;

    [Token(Token = "0x1700064A")]
    public int Index
    {
        [Token(Token = "0x60027E1")]
        [Address(RVA = "0x1AFD3F0", Offset = "0x1AFBDF0", VA = "0x181AFD3F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027E1 token=0x60027E1 RVA=0x1AFD3F0"); }
    }

    [Token(Token = "0x1700064B")]
    public bool HaveProblems
    {
        [Token(Token = "0x60027E2")]
        [Address(RVA = "0x1A08D30", Offset = "0x1A07730", VA = "0x181A08D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060027E2 nativeRVA=0x1A08D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveProblems__BackingField;
        }
        [Token(Token = "0x60027E3")]
        [Address(RVA = "0x1A08D40", Offset = "0x1A07740", VA = "0x181A08D40")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060027E3 nativeRVA=0x1A08D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveProblems__BackingField = value;
        }
    }

    [Token(Token = "0x60027E4")]
    [Address(RVA = "0x1AFD420", Offset = "0x1AFBE20", VA = "0x181AFD420")]
    protected PatrolFollowerAIBase(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027E4 token=0x60027E4 RVA=0x1AFD420");
    }

    [Token(Token = "0x60027E5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public virtual void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027E5 token=0x60027E5 RVA=0x6C2000");
    }

    [Token(Token = "0x60027E6")]
    public abstract bool SetTarget(FollowerPatrolTargetStruct trg, Vector3? lookSide);

    [Token(Token = "0x60027E7")]
    public abstract void Update();

    [Token(Token = "0x60027E8")]
    [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
    public void SomeBodyhaveProblems(bool someBodyhaveProblems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027E8 token=0x60027E8 RVA=0x73CB80");
    }

    [Token(Token = "0x60027E9")]
    [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
    public void SetFolloweType(bool front)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027E9 token=0x60027E9 RVA=0x805040");
    }

    [Token(Token = "0x60027EA")]
    [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
    public void SetClseToTarget(bool closeToPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027EA token=0x60027EA RVA=0x9624D0");
    }

    [Token(Token = "0x60027EB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void OnDrawSelectedGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027EB token=0x60027EB RVA=0x6C2000");
    }

    [Token(Token = "0x60027EC")]
    [Address(RVA = "0x1AFD500", Offset = "0x1AFBF00", VA = "0x181AFD500")]
    protected bool GoLikeBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027EC token=0x60027EC RVA=0x1AFD500");
    }

    [Token(Token = "0x60027ED")]
    [Address(RVA = "0x1AFD820", Offset = "0x1AFC220", VA = "0x181AFD820")]
    protected FollowerPatrolTargetStruct PosByTrg(out bool extraTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027ED token=0x60027ED RVA=0x1AFD820");
    }

    [Token(Token = "0x60027EE")]
    [Address(RVA = "0x1AFDBD0", Offset = "0x1AFC5D0", VA = "0x181AFDBD0", Slot = "8")]
    [CanBeNull]
    protected virtual PatrolPoint BossPatrolPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027EE token=0x60027EE RVA=0x1AFDBD0");
    }

    [Token(Token = "0x60027EF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027EF token=0x60027EF RVA=0x6C2000");
    }

    [Token(Token = "0x60027F0")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public void SetPeruit(IBotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027F0 token=0x60027F0 RVA=0x7D5EE0");
    }
}
