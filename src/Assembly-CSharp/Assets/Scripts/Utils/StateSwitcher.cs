// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Assets.Scripts.Utils;

[Token(Token = "0x200149E")]
public class StateSwitcher
{
    [Token(Token = "0x200149F")]
    public enum State
    {
        [Token(Token = "0x4007D49")]
        off = 0,

        [Token(Token = "0x4007D4A")]
        on = 1,

        [Token(Token = "0x4007D4B")]
        switchingOff = 3,

        [Token(Token = "0x4007D4C")]
        switchingOn = 2,
    }

    [Token(Token = "0x4007D3B")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private State SwitchState__BackingField;

    [Token(Token = "0x4007D3C")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private bool On__BackingField;

    [Token(Token = "0x4007D3D")]
    [FieldOffset(Offset = "0x15")]
    [CompilerGenerated]
    private bool InProcess__BackingField;

    [Token(Token = "0x4007D3E")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float Value__BackingField;

    [Token(Token = "0x4007D3F")]
    [FieldOffset(Offset = "0x20")]
    private AnimationCurve _switchingOn;

    [Token(Token = "0x4007D40")]
    [FieldOffset(Offset = "0x28")]
    private AnimationCurve _switchingOff;

    [Token(Token = "0x4007D41")]
    [FieldOffset(Offset = "0x30")]
    private float _switchingOnEnd;

    [Token(Token = "0x4007D42")]
    [FieldOffset(Offset = "0x34")]
    private float _switchingOffEnd;

    [Token(Token = "0x4007D43")]
    [FieldOffset(Offset = "0x38")]
    private float t;

    [Token(Token = "0x4007D44")]
    [FieldOffset(Offset = "0x40")]
    private SortedList<float, Action> _switchingOnList;

    [Token(Token = "0x4007D45")]
    [FieldOffset(Offset = "0x48")]
    private SortedList<float, Action> _switchingOffList;

    [Token(Token = "0x4007D46")]
    [FieldOffset(Offset = "0x50")]
    private IEnumerator<KeyValuePair<float, Action>> _caseEnumerator;

    [Token(Token = "0x4007D47")]
    [FieldOffset(Offset = "0x58")]
    private float _caseTime;

    [Token(Token = "0x1700138B")]
    public State SwitchState
    {
        [Token(Token = "0x60084AE")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060084AE nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SwitchState__BackingField;
        }
        [Token(Token = "0x60084AF")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060084AF nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SwitchState__BackingField = value;
        }
    }

    [Token(Token = "0x1700138C")]
    public bool On
    {
        [Token(Token = "0x60084B0")]
        [Address(RVA = "0xBFB2E0", Offset = "0xBF9CE0", VA = "0x180BFB2E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060084B0 nativeRVA=0xBFB2E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.On__BackingField;
        }
        [Token(Token = "0x60084B1")]
        [Address(RVA = "0xBFB2F0", Offset = "0xBF9CF0", VA = "0x180BFB2F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060084B1 nativeRVA=0xBFB2F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.On__BackingField = value;
        }
    }

    [Token(Token = "0x1700138D")]
    public bool InProcess
    {
        [Token(Token = "0x60084B2")]
        [Address(RVA = "0x23700D0", Offset = "0x236EAD0", VA = "0x1823700D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060084B2 nativeRVA=0x23700D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InProcess__BackingField;
        }
        [Token(Token = "0x60084B3")]
        [Address(RVA = "0x23700E0", Offset = "0x236EAE0", VA = "0x1823700E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060084B3 nativeRVA=0x23700E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InProcess__BackingField = value;
        }
    }

    [Token(Token = "0x1700138E")]
    public float Value
    {
        [Token(Token = "0x60084B4")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060084B4 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Value__BackingField;
        }
        [Token(Token = "0x60084B5")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060084B5 nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Value__BackingField = value;
        }
    }

    [Token(Token = "0x1700138F")]
    public AnimationCurve SwitchingOn
    {
        [Token(Token = "0x60084B6")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060084B6 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._switchingOn;
        }
        [Token(Token = "0x60084B7")]
        [Address(RVA = "0x23700F0", Offset = "0x236EAF0", VA = "0x1823700F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084B7 token=0x60084B7 RVA=0x23700F0"); }
    }

    [Token(Token = "0x17001390")]
    public AnimationCurve SwitchingOff
    {
        [Token(Token = "0x60084B8")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060084B8 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._switchingOff;
        }
        [Token(Token = "0x60084B9")]
        [Address(RVA = "0x2370270", Offset = "0x236EC70", VA = "0x182370270")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084B9 token=0x60084B9 RVA=0x2370270"); }
    }

    [Token(Token = "0x60084BA")]
    [Address(RVA = "0x23703F0", Offset = "0x236EDF0", VA = "0x1823703F0")]
    public void Process(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084BA token=0x60084BA RVA=0x23703F0");
    }

    [Token(Token = "0x60084BB")]
    [Address(RVA = "0x2370570", Offset = "0x236EF70", VA = "0x182370570")]
    public bool Switch(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084BB token=0x60084BB RVA=0x2370570");
    }

    [Token(Token = "0x60084BC")]
    [Address(RVA = "0x23706D0", Offset = "0x236F0D0", VA = "0x1823706D0")]
    public void ForceSwitch(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084BC token=0x60084BC RVA=0x23706D0");
    }

    [Token(Token = "0x60084BD")]
    [Address(RVA = "0x23706F0", Offset = "0x236F0F0", VA = "0x1823706F0")]
    public void AddCase(float time, Action Func, bool switchingOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084BD token=0x60084BD RVA=0x23706F0");
    }

    [Token(Token = "0x60084BE")]
    [Address(RVA = "0x2370890", Offset = "0x236F290", VA = "0x182370890")]
    private SortedList<float, Action> getList(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084BE token=0x60084BE RVA=0x2370890");
    }

    [Token(Token = "0x60084BF")]
    [Address(RVA = "0x23708A0", Offset = "0x236F2A0", VA = "0x1823708A0")]
    private void ProcessCase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084BF token=0x60084BF RVA=0x23708A0");
    }

    [Token(Token = "0x60084C0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public StateSwitcher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084C0 token=0x60084C0 RVA=0x6C2000");
    }
}
