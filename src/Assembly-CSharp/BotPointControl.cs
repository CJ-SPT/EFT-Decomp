// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x200053C")]
public class BotPointControl : BotData
{
    [Token(Token = "0x4001CEA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public PatrolWay Way;

    [Token(Token = "0x4001CEB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public PatrolPointContainer _reservedPatrolPoint;

    [Token(Token = "0x4001CEC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Action _onChangeWay;

    [Token(Token = "0x4001CED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Action<PatrolPointContainer, int> _onPointSet;

    [Token(Token = "0x4001CEE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private PatrolPoint _lastSetOwner;

    [Token(Token = "0x4001CEF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<PatrolPointContainer> m_OnTargetPatrolPointSetted;

    [Token(Token = "0x4001CF0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private PatrolPointContainer PatrolPoint__BackingField;

    [Token(Token = "0x17000641")]
    public PatrolPointContainer PatrolPoint
    {
        [Token(Token = "0x6002730")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002730 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PatrolPoint__BackingField;
        }
        [Token(Token = "0x6002731")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002731 token=0x6002731 RVA=0x718790"); }
    }

    [Token(Token = "0x14000047")]
    public event Action<PatrolPointContainer> OnTargetPatrolPointSetted
    {
        [Token(Token = "0x600272E")]
        [Address(RVA = "0x1AE7BA0", Offset = "0x1AE65A0", VA = "0x181AE7BA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600272E token=0x600272E RVA=0x1AE7BA0"); }
        [Token(Token = "0x600272F")]
        [Address(RVA = "0x1AE7CB0", Offset = "0x1AE66B0", VA = "0x181AE7CB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600272F token=0x600272F RVA=0x1AE7CB0"); }
    }

    [Token(Token = "0x6002732")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotPointControl([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002732 token=0x6002732 RVA=0x700780");
    }

    [Token(Token = "0x6002733")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public void SetPointSetter(Action<PatrolPointContainer, int> pointSetted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002733 token=0x6002733 RVA=0x7D5EE0");
    }

    [Token(Token = "0x6002734")]
    [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
    public void SetWayChanged(Action wayChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002734 token=0x6002734 RVA=0x7246B0");
    }

    [Token(Token = "0x6002735")]
    [Address(RVA = "0x1AE7DC0", Offset = "0x1AE67C0", VA = "0x181AE7DC0")]
    public PatrolPointContainer GetPreferableNext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002735 token=0x6002735 RVA=0x1AE7DC0");
    }

    [Token(Token = "0x6002736")]
    [Address(RVA = "0x1AE7E60", Offset = "0x1AE6860", VA = "0x181AE7E60")]
    public void SetWay(PatrolWay way, FindNextPointDelegate findPointAction, [Optional] Action<BotOwner, PatrolWay> findPointForFollower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002736 token=0x6002736 RVA=0x1AE7E60");
    }

    [Token(Token = "0x6002737")]
    [Address(RVA = "0x1AE8250", Offset = "0x1AE6C50", VA = "0x181AE8250")]
    public void SetTarget(PatrolPointContainer point, int index = -1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002737 token=0x6002737 RVA=0x1AE8250");
    }

    [Token(Token = "0x6002738")]
    [Address(RVA = "0x1AE84B0", Offset = "0x1AE6EB0", VA = "0x181AE84B0")]
    public void SetReservedPatrolPoint(PatrolPointContainer p, int index = -1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002738 token=0x6002738 RVA=0x1AE84B0");
    }

    [Token(Token = "0x6002739")]
    [Address(RVA = "0x1AE8650", Offset = "0x1AE7050", VA = "0x181AE8650")]
    private void SetPatrolPoint(PatrolPointContainer p, int index = -1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002739 token=0x6002739 RVA=0x1AE8650");
    }

    [Token(Token = "0x600273A")]
    [Address(RVA = "0x1AE8760", Offset = "0x1AE7160", VA = "0x181AE8760")]
    private void SetPatrolPointOwner(PatrolPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600273A token=0x600273A RVA=0x1AE8760");
    }

    [Token(Token = "0x600273B")]
    [Address(RVA = "0x1AE8960", Offset = "0x1AE7360", VA = "0x181AE8960")]
    private void CheckOwnerId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600273B token=0x600273B RVA=0x1AE8960");
    }

    [Token(Token = "0x600273C")]
    [Address(RVA = "0x1AE8BC0", Offset = "0x1AE75C0", VA = "0x181AE8BC0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600273C token=0x600273C RVA=0x1AE8BC0");
    }
}
