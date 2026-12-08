// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003797")]
public abstract class ConditionProgressView : UIElement
{
    [Token(Token = "0x2003798")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4011E0B")]
        [FieldOffset(Offset = "0x10")]
        public ConditionProgressChecker progress;

        [Token(Token = "0x4011E0C")]
        [FieldOffset(Offset = "0x18")]
        public ConditionProgressView _003C_003E4__this;

        [Token(Token = "0x6015526")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015526 token=0x6015526 RVA=0x6C2000");
        }

        [Token(Token = "0x6015527")]
        [Address(RVA = "0x14B78C0", Offset = "0x14B62C0", VA = "0x1814B78C0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015527 token=0x6015527 RVA=0x14B78C0");
        }
    }

    [Token(Token = "0x4011E02")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TMP_Text _conditionName;

    [Token(Token = "0x4011E03")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _targetValue;

    [Token(Token = "0x4011E04")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TMP_Text _currentValue;

    [Token(Token = "0x4011E05")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Graphic[] _valueObjects;

    [Token(Token = "0x4011E06")]
    [FieldOffset(Offset = "0x90")]
    private IConditional _conditional;

    [Token(Token = "0x4011E07")]
    [FieldOffset(Offset = "0x98")]
    private Condition _condition;

    [Token(Token = "0x4011E08")]
    [FieldOffset(Offset = "0xA0")]
    private Color _colorReady;

    [Token(Token = "0x4011E09")]
    [FieldOffset(Offset = "0xB0")]
    private Color _colorNotReady;

    [Token(Token = "0x4011E0A")]
    [FieldOffset(Offset = "0xC0")]
    private bool _complete;

    [Token(Token = "0x170037A5")]
    protected IConditional CurrentConditional
    {
        [Token(Token = "0x601551A")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get
        {
            // Reimplemented token=0x0601551A nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._conditional;
        }
    }

    [Token(Token = "0x170037A6")]
    protected Condition CurrentCondition
    {
        [Token(Token = "0x601551B")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        get
        {
            // Reimplemented token=0x0601551B nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._condition;
        }
    }

    [Token(Token = "0x170037A7")]
    protected bool Complete
    {
        [Token(Token = "0x601551C")]
        [Address(RVA = "0xB25070", Offset = "0xB23A70", VA = "0x180B25070")]
        get
        {
            // Reimplemented token=0x0601551C nativeRVA=0xB25070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._complete;
        }
    }

    [Token(Token = "0x170037A8")]
    protected virtual bool HideTargetValueWhenEmpty
    {
        [Token(Token = "0x601551D")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "19")]
        get
        {
            // Reimplemented token=0x0601551D nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170037A9")]
    protected virtual bool HideValueObjectsWhenEmpty
    {
        [Token(Token = "0x601551E")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
        get
        {
            // Reimplemented token=0x0601551E nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x601551F")]
    [Address(RVA = "0x14B6760", Offset = "0x14B5160", VA = "0x1814B6760")]
    protected void Show(IConditional conditional, Condition condition, Color colorReady, Color colorNotReady)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601551F token=0x601551F RVA=0x14B6760");
    }

    [Token(Token = "0x6015520")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    protected virtual void OnStateUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015520 token=0x6015520 RVA=0x6C2000");
    }

    [Token(Token = "0x6015521")]
    [Address(RVA = "0x14B6E50", Offset = "0x14B5850", VA = "0x1814B6E50")]
    private void UpdateProgress(ConditionProgressChecker progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015521 token=0x6015521 RVA=0x14B6E50");
    }

    [Token(Token = "0x6015522")]
    [Address(RVA = "0x14B7450", Offset = "0x14B5E50", VA = "0x1814B7450", Slot = "22")]
    protected virtual void GetConditionLocalization(Condition condition, out string typeName, out string nameText, out string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015522 token=0x6015522 RVA=0x14B7450");
    }

    [Token(Token = "0x6015523")]
    [Address(RVA = "0x14B7480", Offset = "0x14B5E80", VA = "0x1814B7480", Slot = "23")]
    protected virtual bool TryGetCurrentValue(ConditionProgressChecker progress, out double count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015523 token=0x6015523 RVA=0x14B7480");
    }

    [Token(Token = "0x6015524")]
    [Address(RVA = "0x14B74C0", Offset = "0x14B5EC0", VA = "0x1814B74C0")]
    private void SetStaticState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015524 token=0x6015524 RVA=0x14B74C0");
    }

    [Token(Token = "0x6015525")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    protected ConditionProgressView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015525 token=0x6015525 RVA=0xBD6320");
    }
}
