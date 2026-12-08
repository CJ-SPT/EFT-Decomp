// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.UI.Tutorial;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace UI.BattleUI;

[Token(Token = "0x2000FFF")]
public class TutorialHintLineView : MonoBehaviour
{
    [Token(Token = "0x400639C")]
    private const string DOUBLE_CLICK = "double_click";

    [Token(Token = "0x400639D")]
    private const string CUSTOM = "custom";

    [Token(Token = "0x400639E")]
    private const string CUSTOM_SEPARATOR = "_";

    [Token(Token = "0x400639F")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private TMP_Text _label;

    [Token(Token = "0x40063A0")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private RectTransform _contentRoot;

    [Token(Token = "0x40063A1")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private KeyView _keyViewTemplate;

    [Token(Token = "0x40063A2")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private KeyViewContentGenerator _keyViewContentGenerator;

    [Token(Token = "0x40063A3")]
    [FieldOffset(Offset = "0x40")]
    private List<KeyView> _keyViewInstances;

    [Token(Token = "0x6006B7E")]
    [Address(RVA = "0x216F320", Offset = "0x216DD20", VA = "0x18216F320")]
    public void SetLine(TutorialHintLine data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B7E token=0x6006B7E RVA=0x216F320");
    }

    [Token(Token = "0x6006B7F")]
    [Address(RVA = "0x216F4F0", Offset = "0x216DEF0", VA = "0x18216F4F0")]
    private void ValidateKeyBindings(TutorialHintLine data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B7F token=0x6006B7F RVA=0x216F4F0");
    }

    [Token(Token = "0x6006B80")]
    [Address(RVA = "0x216F990", Offset = "0x216E390", VA = "0x18216F990")]
    private KeyBinding GetLineKeyBinding(TutorialHintLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B80 token=0x6006B80 RVA=0x216F990");
    }

    [Token(Token = "0x6006B81")]
    [Address(RVA = "0x216FAA0", Offset = "0x216E4A0", VA = "0x18216FAA0")]
    private bool TryGetCustomKeyButtons(string input, out KeyBinding result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B81 token=0x6006B81 RVA=0x216FAA0");
    }

    [Token(Token = "0x6006B82")]
    [Address(RVA = "0x216FE60", Offset = "0x216E860", VA = "0x18216FE60")]
    private void ClearInstances()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B82 token=0x6006B82 RVA=0x216FE60");
    }

    [Token(Token = "0x6006B83")]
    [Address(RVA = "0x2170130", Offset = "0x216EB30", VA = "0x182170130")]
    public void ValidateLayout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B83 token=0x6006B83 RVA=0x2170130");
    }

    [Token(Token = "0x6006B84")]
    [Address(RVA = "0x2170550", Offset = "0x216EF50", VA = "0x182170550")]
    public TutorialHintLineView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B84 token=0x6006B84 RVA=0x2170550");
    }
}
