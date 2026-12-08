// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000336")]
public class BotGoalTarget : BotData
{
    [Token(Token = "0x40010B9")]
    [FieldOffset(Offset = "0x18")]
    private ZeroGoalTarget _zeroGoal;

    [Token(Token = "0x40010BA")]
    [FieldOffset(Offset = "0x20")]
    private PlaceForCheck _goalTarget;

    [Token(Token = "0x40010BB")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<PlaceForCheck, PlaceForCheck> m_OnGoalTargetChange;

    [Token(Token = "0x40010BC")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m_OnZeroGoalSetted;

    [Token(Token = "0x170004C2")]
    public PlaceForCheck GoalTarget
    {
        [Token(Token = "0x60014B9")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060014B9 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._goalTarget;
        }
        [Token(Token = "0x60014BA")]
        [Address(RVA = "0xA52F60", Offset = "0xA51960", VA = "0x180A52F60")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014BA token=0x60014BA RVA=0xA52F60"); }
    }

    [Token(Token = "0x170004C3")]
    public double CreatedTime
    {
        [Token(Token = "0x60014BB")]
        [Address(RVA = "0xA53100", Offset = "0xA51B00", VA = "0x180A53100")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014BB token=0x60014BB RVA=0xA53100"); }
    }

    [Token(Token = "0x170004C4")]
    public bool IsDanger
    {
        [Token(Token = "0x60014BC")]
        [Address(RVA = "0xA53120", Offset = "0xA51B20", VA = "0x180A53120")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014BC token=0x60014BC RVA=0xA53120"); }
    }

    [Token(Token = "0x170004C5")]
    public PlaceForCheckType Type
    {
        [Token(Token = "0x60014BD")]
        [Address(RVA = "0xA53140", Offset = "0xA51B40", VA = "0x180A53140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014BD token=0x60014BD RVA=0xA53140"); }
    }

    [Token(Token = "0x170004C6")]
    public int EnvironmentId
    {
        [Token(Token = "0x60014BE")]
        [Address(RVA = "0xA53160", Offset = "0xA51B60", VA = "0x180A53160")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014BE token=0x60014BE RVA=0xA53160"); }
    }

    [Token(Token = "0x170004C7")]
    public Vector3? Position
    {
        [Token(Token = "0x60014BF")]
        [Address(RVA = "0xA53180", Offset = "0xA51B80", VA = "0x180A53180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014BF token=0x60014BF RVA=0xA53180"); }
    }

    [Token(Token = "0x14000032")]
    public event Action<PlaceForCheck, PlaceForCheck> OnGoalTargetChange
    {
        [Token(Token = "0x60014B5")]
        [Address(RVA = "0xA52B60", Offset = "0xA51560", VA = "0x180A52B60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014B5 token=0x60014B5 RVA=0xA52B60"); }
        [Token(Token = "0x60014B6")]
        [Address(RVA = "0xA52C70", Offset = "0xA51670", VA = "0x180A52C70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014B6 token=0x60014B6 RVA=0xA52C70"); }
    }

    [Token(Token = "0x14000033")]
    public event Action OnZeroGoalSetted
    {
        [Token(Token = "0x60014B7")]
        [Address(RVA = "0xA52D80", Offset = "0xA51780", VA = "0x180A52D80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014B7 token=0x60014B7 RVA=0xA52D80"); }
        [Token(Token = "0x60014B8")]
        [Address(RVA = "0xA52E70", Offset = "0xA51870", VA = "0x180A52E70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014B8 token=0x60014B8 RVA=0xA52E70"); }
    }

    [Token(Token = "0x60014C0")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotGoalTarget([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C0 token=0x60014C0 RVA=0x700780");
    }

    [Token(Token = "0x60014C1")]
    [Address(RVA = "0x7B4480", Offset = "0x7B2E80", VA = "0x1807B4480")]
    public bool HavePlaceTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C1 token=0x60014C1 RVA=0x7B4480");
    }

    [Token(Token = "0x60014C2")]
    [Address(RVA = "0x8BBBD0", Offset = "0x8BA5D0", VA = "0x1808BBBD0")]
    public bool HaveZeroTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C2 token=0x60014C2 RVA=0x8BBBD0");
    }

    [Token(Token = "0x60014C3")]
    [Address(RVA = "0xA53230", Offset = "0xA51C30", VA = "0x180A53230")]
    public void SetZeroGoal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C3 token=0x60014C3 RVA=0xA53230");
    }

    [Token(Token = "0x60014C4")]
    [Address(RVA = "0xA53300", Offset = "0xA51D00", VA = "0x180A53300")]
    public void SetTarget(PlaceForCheck place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C4 token=0x60014C4 RVA=0xA53300");
    }

    [Token(Token = "0x60014C5")]
    [Address(RVA = "0xA53550", Offset = "0xA51F50", VA = "0x180A53550")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C5 token=0x60014C5 RVA=0xA53550");
    }

    [Token(Token = "0x60014C6")]
    [Address(RVA = "0xA535C0", Offset = "0xA51FC0", VA = "0x180A535C0")]
    public bool CanCheckBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C6 token=0x60014C6 RVA=0xA535C0");
    }

    [Token(Token = "0x60014C7")]
    [Address(RVA = "0xA53660", Offset = "0xA52060", VA = "0x180A53660")]
    public void PointLookComplete(int lookingIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C7 token=0x60014C7 RVA=0xA53660");
    }

    [Token(Token = "0x60014C8")]
    [Address(RVA = "0xA53710", Offset = "0xA52110", VA = "0x180A53710")]
    public bool HaveMainTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C8 token=0x60014C8 RVA=0xA53710");
    }

    [Token(Token = "0x60014C9")]
    [Address(RVA = "0xA53550", Offset = "0xA51F50", VA = "0x180A53550")]
    private void SetTargetsToZero()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014C9 token=0x60014C9 RVA=0xA53550");
    }
}
