// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001D22")]
public class EventObject : MonoBehaviour
{
    [Token(Token = "0x2001D23")]
    public enum EInteraction
    {
        [Token(Token = "0x400AB1A")]
        Run,

        [Token(Token = "0x400AB1B")]
        Repair,
    }

    [Token(Token = "0x2001D24")]
    public enum EState
    {
        [Token(Token = "0x400AB1D")]
        Disable,

        [Token(Token = "0x400AB1E")]
        Ready,

        [Token(Token = "0x400AB1F")]
        Running,

        [Token(Token = "0x400AB20")]
        Broken,
    }

    [Token(Token = "0x400AB0B")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private EventObjectTrigger _trigger;

    [Token(Token = "0x400AB0C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private EventObjectInteractive _interactive;

    [Token(Token = "0x400AB0D")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ulong[] _controlledLampGroupIDs;

    [Token(Token = "0x400AB0E")]
    [FieldOffset(Offset = "0x38")]
    public BallisticCollider ballistics;

    [Token(Token = "0x400AB0F")]
    [FieldOffset(Offset = "0x40")]
    public int id;

    [Token(Token = "0x400AB10")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private EState State__BackingField;

    [Token(Token = "0x400AB11")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private RunddansController Controller__BackingField;

    [Token(Token = "0x400AB12")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private bool Handled__BackingField;

    [Token(Token = "0x400AB13")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<EState> m_OnStateChanged;

    [Token(Token = "0x400AB14")]
    [FieldOffset(Offset = "0x60")]
    private float _secToBreak;

    [Token(Token = "0x400AB15")]
    [FieldOffset(Offset = "0x64")]
    private float _durability;

    [Token(Token = "0x400AB16")]
    [FieldOffset(Offset = "0x68")]
    private int _lastHitFrame;

    [Token(Token = "0x400AB17")]
    [FieldOffset(Offset = "0x70")]
    private DateTime _dateTime;

    [Token(Token = "0x400AB18")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action m_OnFinish;

    [Token(Token = "0x17001CAC")]
    public EState State
    {
        [Token(Token = "0x600BFF5")]
        [Address(RVA = "0x954BF0", Offset = "0x9535F0", VA = "0x180954BF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BFF5 nativeRVA=0x954BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.State__BackingField;
        }
        [Token(Token = "0x600BFF6")]
        [Address(RVA = "0x954C00", Offset = "0x953600", VA = "0x180954C00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600BFF6 nativeRVA=0x954C00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.State__BackingField = value;
        }
    }

    [Token(Token = "0x17001CAD")]
    public RunddansController Controller
    {
        [Token(Token = "0x600BFF7")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BFF7 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Controller__BackingField;
        }
        [Token(Token = "0x600BFF8")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFF8 token=0x600BFF8 RVA=0x718790"); }
    }

    [Token(Token = "0x17001CAE")]
    public bool Handled
    {
        [Token(Token = "0x600BFF9")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BFF9 nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Handled__BackingField;
        }
        [Token(Token = "0x600BFFA")]
        [Address(RVA = "0x718800", Offset = "0x717200", VA = "0x180718800")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600BFFA nativeRVA=0x718800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Handled__BackingField = value;
        }
    }

    [Token(Token = "0x17001CAF")]
    public bool InProgress
    {
        [Token(Token = "0x600BFFE")]
        [Address(RVA = "0x954ED0", Offset = "0x9538D0", VA = "0x180954ED0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFFE token=0x600BFFE RVA=0x954ED0"); }
    }

    [Token(Token = "0x17001CB0")]
    private bool IsVulnerable
    {
        [Token(Token = "0x600BFFF")]
        [Address(RVA = "0x954FB0", Offset = "0x9539B0", VA = "0x180954FB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFFF token=0x600BFFF RVA=0x954FB0"); }
    }

    [Token(Token = "0x1400023E")]
    public event Action<EState> OnStateChanged
    {
        [Token(Token = "0x600BFFB")]
        [Address(RVA = "0x954C10", Offset = "0x953610", VA = "0x180954C10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFFB token=0x600BFFB RVA=0x954C10"); }
        [Token(Token = "0x600BFFC")]
        [Address(RVA = "0x954D20", Offset = "0x953720", VA = "0x180954D20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFFC token=0x600BFFC RVA=0x954D20"); }
    }

    [Token(Token = "0x1400023F")]
    public event Action OnFinish
    {
        [Token(Token = "0x600C000")]
        [Address(RVA = "0x954FD0", Offset = "0x9539D0", VA = "0x180954FD0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C000 token=0x600C000 RVA=0x954FD0"); }
        [Token(Token = "0x600C001")]
        [Address(RVA = "0x9550C0", Offset = "0x953AC0", VA = "0x1809550C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C001 token=0x600C001 RVA=0x9550C0"); }
    }

    [Token(Token = "0x600BFFD")]
    [Address(RVA = "0x954E30", Offset = "0x953830", VA = "0x180954E30")]
    private static string GetStateText(EState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFFD token=0x600BFFD RVA=0x954E30");
    }

    [Token(Token = "0x600C002")]
    [Address(RVA = "0x9551B0", Offset = "0x953BB0", VA = "0x1809551B0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C002 token=0x600C002 RVA=0x9551B0");
    }

    [Token(Token = "0x600C003")]
    [Address(RVA = "0x9552F0", Offset = "0x953CF0", VA = "0x1809552F0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C003 token=0x600C003 RVA=0x9552F0");
    }

    [Token(Token = "0x600C004")]
    [Address(RVA = "0x9553E0", Offset = "0x953DE0", VA = "0x1809553E0")]
    private void Hit(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C004 token=0x600C004 RVA=0x9553E0");
    }

    [Token(Token = "0x600C005")]
    [Address(RVA = "0x955640", Offset = "0x954040", VA = "0x180955640")]
    public void ExplosionCheck(IExplosiveItem grenadeItem, in Vector3 grenadePosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C005 token=0x600C005 RVA=0x955640");
    }

    [Token(Token = "0x600C006")]
    [Address(RVA = "0x955920", Offset = "0x954320", VA = "0x180955920")]
    public void SetTime(ICollection<TransitPoint> points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C006 token=0x600C006 RVA=0x955920");
    }

    [Token(Token = "0x600C007")]
    [Address(RVA = "0x955BD0", Offset = "0x9545D0", VA = "0x180955BD0")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C007 token=0x600C007 RVA=0x955BD0");
    }

    [Token(Token = "0x600C008")]
    [Address(RVA = "0x955CF0", Offset = "0x9546F0", VA = "0x180955CF0")]
    public void SetState(EState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C008 token=0x600C008 RVA=0x955CF0");
    }

    [Token(Token = "0x600C009")]
    [Address(RVA = "0x955E50", Offset = "0x954850", VA = "0x180955E50")]
    private void TurnLamps(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C009 token=0x600C009 RVA=0x955E50");
    }

    [Token(Token = "0x600C00A")]
    [Address(RVA = "0x956020", Offset = "0x954A20", VA = "0x180956020")]
    public void ShowPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C00A token=0x600C00A RVA=0x956020");
    }

    [Token(Token = "0x600C00B")]
    [Address(RVA = "0x956120", Offset = "0x954B20", VA = "0x180956120")]
    public EventObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C00B token=0x600C00B RVA=0x956120");
    }
}
