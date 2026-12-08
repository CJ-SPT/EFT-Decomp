// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BA3")]
public class HysteresisFilter : MonoBehaviour, IHysteresisFilter
{
    [Token(Token = "0x40045B3")]
    [FieldOffset(Offset = "0x20")]
    public AnimationCurve Forward;

    [Token(Token = "0x40045B4")]
    [FieldOffset(Offset = "0x28")]
    public AnimationCurve Backward;

    [Token(Token = "0x40045B5")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<bool, bool> m_OnEnd;

    [Token(Token = "0x40045B6")]
    [FieldOffset(Offset = "0x38")]
    private Action<float> _action;

    [Token(Token = "0x40045B7")]
    [FieldOffset(Offset = "0x40")]
    private bool _direction;

    [Token(Token = "0x40045B8")]
    [FieldOffset(Offset = "0x44")]
    private float _t;

    [Token(Token = "0x40045B9")]
    [FieldOffset(Offset = "0x48")]
    private float _targetT;

    [Token(Token = "0x40045BA")]
    [FieldOffset(Offset = "0x4C")]
    private float _currentValue;

    [Token(Token = "0x40045BB")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<float> m_OnValueChanged;

    [Token(Token = "0x17000CC1")]
    public bool Direction
    {
        [Token(Token = "0x6005294")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        get
        {
            // Reimplemented token=0x06005294 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._direction;
        }
    }

    [Token(Token = "0x140000F1")]
    public event Action<bool, bool> OnEnd
    {
        [Token(Token = "0x6005292")]
        [Address(RVA = "0x1EAA770", Offset = "0x1EA9170", VA = "0x181EAA770")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005292 token=0x6005292 RVA=0x1EAA770"); }
        [Token(Token = "0x6005293")]
        [Address(RVA = "0x1EAA880", Offset = "0x1EA9280", VA = "0x181EAA880")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005293 token=0x6005293 RVA=0x1EAA880"); }
    }

    [Token(Token = "0x140000F2")]
    public event Action<float> OnValueChanged
    {
        [Token(Token = "0x6005295")]
        [Address(RVA = "0x1EAA990", Offset = "0x1EA9390", VA = "0x181EAA990")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005295 token=0x6005295 RVA=0x1EAA990"); }
        [Token(Token = "0x6005296")]
        [Address(RVA = "0x1EAAAA0", Offset = "0x1EA94A0", VA = "0x181EAAAA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005296 token=0x6005296 RVA=0x1EAAAA0"); }
    }

    [Token(Token = "0x6005297")]
    [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160", Slot = "6")]
    public void Init(Action<float> action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005297 token=0x6005297 RVA=0x72C160");
    }

    [Token(Token = "0x6005298")]
    [Address(RVA = "0x1EAABB0", Offset = "0x1EA95B0", VA = "0x181EAABB0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005298 token=0x6005298 RVA=0x1EAABB0");
    }

    [Token(Token = "0x6005299")]
    [Address(RVA = "0x1EAABE0", Offset = "0x1EA95E0", VA = "0x181EAABE0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005299 token=0x6005299 RVA=0x1EAABE0");
    }

    [Token(Token = "0x600529A")]
    [Address(RVA = "0x1EAAC10", Offset = "0x1EA9610", VA = "0x181EAAC10", Slot = "5")]
    public void Deinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600529A token=0x600529A RVA=0x1EAAC10");
    }

    [Token(Token = "0x600529B")]
    [Address(RVA = "0x1EAAD30", Offset = "0x1EA9730", VA = "0x181EAAD30", Slot = "4")]
    public void Set(bool isOn, bool initial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600529B token=0x600529B RVA=0x1EAAD30");
    }

    [Token(Token = "0x600529C")]
    [Address(RVA = "0x1EAAF50", Offset = "0x1EA9950", VA = "0x181EAAF50")]
    private bool ShouldChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600529C token=0x600529C RVA=0x1EAAF50");
    }

    [Token(Token = "0x600529D")]
    [Address(RVA = "0x1EAAF70", Offset = "0x1EA9970", VA = "0x181EAAF70")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600529D token=0x600529D RVA=0x1EAAF70");
    }

    [Token(Token = "0x600529E")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HysteresisFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600529E token=0x600529E RVA=0x6C3700");
    }
}
