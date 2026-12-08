// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EB5")]
internal class StateSwitcher
{
    [Token(Token = "0x2000EB6")]
    private enum EState
    {
        [Token(Token = "0x4005B29")]
        Off = 0,

        [Token(Token = "0x4005B2A")]
        On = 1,

        [Token(Token = "0x4005B2B")]
        SwitchingOff = 3,

        [Token(Token = "0x4005B2C")]
        SwitchingOn = 2,
    }

    [Token(Token = "0x4005B1A")]
    [FieldOffset(Offset = "0x10")]
    private AnimationCurve _switchingOn;

    [Token(Token = "0x4005B1B")]
    [FieldOffset(Offset = "0x18")]
    private AnimationCurve _switchingOff;

    [Token(Token = "0x4005B1C")]
    [FieldOffset(Offset = "0x20")]
    private float _switchingOnEnd;

    [Token(Token = "0x4005B1D")]
    [FieldOffset(Offset = "0x24")]
    private float _switchingOffEnd;

    [Token(Token = "0x4005B1E")]
    [FieldOffset(Offset = "0x28")]
    private float _time;

    [Token(Token = "0x4005B1F")]
    [FieldOffset(Offset = "0x30")]
    private SortedList<float, Action> _switchingOnList;

    [Token(Token = "0x4005B20")]
    [FieldOffset(Offset = "0x38")]
    private SortedList<float, Action> _switchingOffList;

    [Token(Token = "0x4005B21")]
    [FieldOffset(Offset = "0x40")]
    private IEnumerator<KeyValuePair<float, Action>> _caseEnumerator;

    [Token(Token = "0x4005B22")]
    [FieldOffset(Offset = "0x48")]
    private float _caseTime;

    [Token(Token = "0x4005B23")]
    [FieldOffset(Offset = "0x4C")]
    private EState _switchState;

    [Token(Token = "0x4005B24")]
    [FieldOffset(Offset = "0x50")]
    public Action OnSwitchComplete;

    [Token(Token = "0x4005B25")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool On__BackingField;

    [Token(Token = "0x4005B26")]
    [FieldOffset(Offset = "0x59")]
    [CompilerGenerated]
    private bool InProcess__BackingField;

    [Token(Token = "0x4005B27")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private float Value__BackingField;

    [Token(Token = "0x17000F73")]
    public bool On
    {
        [Token(Token = "0x60063FF")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060063FF nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.On__BackingField;
        }
        [Token(Token = "0x6006400")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006400 nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.On__BackingField = value;
        }
    }

    [Token(Token = "0x17000F74")]
    public bool InProcess
    {
        [Token(Token = "0x6006401")]
        [Address(RVA = "0xBFC750", Offset = "0xBFB150", VA = "0x180BFC750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006401 nativeRVA=0xBFC750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InProcess__BackingField;
        }
        [Token(Token = "0x6006402")]
        [Address(RVA = "0xC20930", Offset = "0xC1F330", VA = "0x180C20930")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006402 nativeRVA=0xC20930.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InProcess__BackingField = value;
        }
    }

    [Token(Token = "0x17000F75")]
    public float Value
    {
        [Token(Token = "0x6006403")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006403 nativeRVA=0xBE6B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Value__BackingField;
        }
        [Token(Token = "0x6006404")]
        [Address(RVA = "0xD99320", Offset = "0xD97D20", VA = "0x180D99320")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006404 nativeRVA=0xD99320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Value__BackingField = value;
        }
    }

    [Token(Token = "0x17000F76")]
    public AnimationCurve SwitchingOn
    {
        [Token(Token = "0x6006405")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06006405 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._switchingOn;
        }
        [Token(Token = "0x6006406")]
        [Address(RVA = "0x2071F80", Offset = "0x2070980", VA = "0x182071F80")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006406 token=0x6006406 RVA=0x2071F80"); }
    }

    [Token(Token = "0x17000F77")]
    public AnimationCurve SwitchingOff
    {
        [Token(Token = "0x6006407")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06006407 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._switchingOff;
        }
        [Token(Token = "0x6006408")]
        [Address(RVA = "0x2072110", Offset = "0x2070B10", VA = "0x182072110")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006408 token=0x6006408 RVA=0x2072110"); }
    }

    [Token(Token = "0x6006409")]
    [Address(RVA = "0x20722A0", Offset = "0x2070CA0", VA = "0x1820722A0")]
    public void Process(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006409 token=0x6006409 RVA=0x20722A0");
    }

    [Token(Token = "0x600640A")]
    [Address(RVA = "0x2072420", Offset = "0x2070E20", VA = "0x182072420")]
    public bool Switch(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600640A token=0x600640A RVA=0x2072420");
    }

    [Token(Token = "0x600640B")]
    [Address(RVA = "0x2072580", Offset = "0x2070F80", VA = "0x182072580")]
    public void ForceSwitch(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600640B token=0x600640B RVA=0x2072580");
    }

    [Token(Token = "0x600640C")]
    [Address(RVA = "0x20725A0", Offset = "0x2070FA0", VA = "0x1820725A0")]
    public void AddCase(float time, Action stateChangedCallback, bool switchingOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600640C token=0x600640C RVA=0x20725A0");
    }

    [Token(Token = "0x600640D")]
    [Address(RVA = "0x2072740", Offset = "0x2071140", VA = "0x182072740")]
    private SortedList<float, Action> GetList(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600640D token=0x600640D RVA=0x2072740");
    }

    [Token(Token = "0x600640E")]
    [Address(RVA = "0x2072750", Offset = "0x2071150", VA = "0x182072750")]
    private void ProcessCase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600640E token=0x600640E RVA=0x2072750");
    }

    [Token(Token = "0x600640F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public StateSwitcher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600640F token=0x600640F RVA=0x6C2000");
    }
}
