// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000343")]
public class BotLeaveData : BotData
{
    [Token(Token = "0x40010FC")]
    [FieldOffset(Offset = "0x18")]
    private Vector3 _pointToLeave;

    [Token(Token = "0x40010FD")]
    [FieldOffset(Offset = "0x28")]
    private AIPeriodAction _gotoPeriod;

    [Token(Token = "0x40010FE")]
    [FieldOffset(Offset = "0x30")]
    private AIPeriodAction _checkPeriod;

    [Token(Token = "0x40010FF")]
    [FieldOffset(Offset = "0x38")]
    private bool _canLeave;

    [Token(Token = "0x4001100")]
    [FieldOffset(Offset = "0x39")]
    private bool _canLeaveByMyself;

    [Token(Token = "0x4001101")]
    [FieldOffset(Offset = "0x3C")]
    private float DistToCanLeave;

    [Token(Token = "0x4001102")]
    [FieldOffset(Offset = "0x40")]
    private readonly float MinLeaveTime;

    [Token(Token = "0x4001103")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<BotOwner> m_OnLeave;

    [Token(Token = "0x4001104")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private bool WannaLeave__BackingField;

    [Token(Token = "0x4001105")]
    [FieldOffset(Offset = "0x51")]
    [CompilerGenerated]
    private bool LeaveComplete__BackingField;

    [Token(Token = "0x170004DA")]
    public bool WannaLeave
    {
        [Token(Token = "0x6001543")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001543 nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WannaLeave__BackingField;
        }
        [Token(Token = "0x6001544")]
        [Address(RVA = "0x718800", Offset = "0x717200", VA = "0x180718800")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001544 nativeRVA=0x718800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WannaLeave__BackingField = value;
        }
    }

    [Token(Token = "0x170004DB")]
    public bool LeaveComplete
    {
        [Token(Token = "0x6001545")]
        [Address(RVA = "0x8AB160", Offset = "0x8A9B60", VA = "0x1808AB160")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001545 nativeRVA=0x8AB160.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LeaveComplete__BackingField;
        }
        [Token(Token = "0x6001546")]
        [Address(RVA = "0xA60BF0", Offset = "0xA5F5F0", VA = "0x180A60BF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001546 nativeRVA=0xA60BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LeaveComplete__BackingField = value;
        }
    }

    [Token(Token = "0x14000037")]
    public event Action<BotOwner> OnLeave
    {
        [Token(Token = "0x6001541")]
        [Address(RVA = "0xA609D0", Offset = "0xA5F3D0", VA = "0x180A609D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001541 token=0x6001541 RVA=0xA609D0"); }
        [Token(Token = "0x6001542")]
        [Address(RVA = "0xA60AE0", Offset = "0xA5F4E0", VA = "0x180A60AE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001542 token=0x6001542 RVA=0xA60AE0"); }
    }

    [Token(Token = "0x6001547")]
    [Address(RVA = "0xA60C00", Offset = "0xA5F600", VA = "0x180A60C00")]
    public BotLeaveData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001547 token=0x6001547 RVA=0xA60C00");
    }

    [Token(Token = "0x6001548")]
    [Address(RVA = "0xA60C60", Offset = "0xA5F660", VA = "0x180A60C60")]
    public void Activate(float leaveDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001548 token=0x6001548 RVA=0xA60C60");
    }

    [Token(Token = "0x6001549")]
    [Address(RVA = "0xA610C0", Offset = "0xA5FAC0", VA = "0x180A610C0")]
    public void DoLeaveExternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001549 token=0x6001549 RVA=0xA610C0");
    }

    [Token(Token = "0x600154A")]
    [Address(RVA = "0xA61230", Offset = "0xA5FC30", VA = "0x180A61230")]
    public void CheckCanLeave()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600154A token=0x600154A RVA=0xA61230");
    }

    [Token(Token = "0x600154B")]
    [Address(RVA = "0xA61A50", Offset = "0xA60450", VA = "0x180A61A50")]
    public void UpdateByNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600154B token=0x600154B RVA=0xA61A50");
    }

    [Token(Token = "0x600154C")]
    [Address(RVA = "0xA61A80", Offset = "0xA60480", VA = "0x180A61A80")]
    public void UpdateFromLayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600154C token=0x600154C RVA=0xA61A80");
    }

    [Token(Token = "0x600154D")]
    [Address(RVA = "0xA61AA0", Offset = "0xA604A0", VA = "0x180A61AA0")]
    public void BlockLeave()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600154D token=0x600154D RVA=0xA61AA0");
    }

    [Token(Token = "0x600154E")]
    [Address(RVA = "0xA61AB0", Offset = "0xA604B0", VA = "0x180A61AB0")]
    public void RemoveFromMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600154E token=0x600154E RVA=0xA61AB0");
    }

    [Token(Token = "0x600154F")]
    [Address(RVA = "0xA61E10", Offset = "0xA60810", VA = "0x180A61E10")]
    private void GoToCompletePoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600154F token=0x600154F RVA=0xA61E10");
    }

    [Token(Token = "0x6001550")]
    [Address(RVA = "0xA621B0", Offset = "0xA60BB0", VA = "0x180A621B0")]
    private void DoLeave()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001550 token=0x6001550 RVA=0xA621B0");
    }

    [Token(Token = "0x6001551")]
    [Address(RVA = "0xA625B0", Offset = "0xA60FB0", VA = "0x180A625B0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001551 token=0x6001551 RVA=0xA625B0");
    }

    [Token(Token = "0x6001552")]
    [Address(RVA = "0xA62660", Offset = "0xA61060", VA = "0x180A62660")]
    [CompilerGenerated]
    private Vector3 _003CDoLeave_003Eb__27_0(int i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001552 token=0x6001552 RVA=0xA62660");
    }
}
