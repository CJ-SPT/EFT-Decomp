// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using EFT.Prestige;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.Prestige;

[Token(Token = "0x2003DEE")]
[UsedImplicitly]
public class PrestigeConditionCounterView : ConditionProgressView
{
    [Token(Token = "0x4013FF7")]
    [FieldOffset(Offset = "0xC8")]
    private readonly BindableEvent _onCounterChanged;

    [Token(Token = "0x17003B81")]
    public IBindableEvent OnCounterChanged
    {
        [Token(Token = "0x6017875")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017875 token=0x6017875 RVA=0x722D10"); }
    }

    [Token(Token = "0x17003B82")]
    public new bool Complete
    {
        [Token(Token = "0x6017876")]
        [Address(RVA = "0xB25070", Offset = "0xB23A70", VA = "0x180B25070")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017876 token=0x6017876 RVA=0xB25070"); }
    }

    [Token(Token = "0x17003B83")]
    protected override bool HideValueObjectsWhenEmpty
    {
        [Token(Token = "0x6017877")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "20")]
        get
        {
            // Reimplemented token=0x06017877 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6017878")]
    [Address(RVA = "0x17DAC00", Offset = "0x17D9600", VA = "0x1817DAC00")]
    public void Show(PrestigeLevel prestige, ConditionProgressChecker progress, Color colorReady, Color colorNotReady)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017878 token=0x6017878 RVA=0x17DAC00");
    }

    [Token(Token = "0x6017879")]
    [Address(RVA = "0x17DAC50", Offset = "0x17D9650", VA = "0x1817DAC50", Slot = "21")]
    protected override void OnStateUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017879 token=0x6017879 RVA=0x17DAC50");
    }

    [Token(Token = "0x601787A")]
    [Address(RVA = "0x17DAC90", Offset = "0x17D9690", VA = "0x1817DAC90")]
    public PrestigeConditionCounterView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601787A token=0x601787A RVA=0x17DAC90");
    }
}
