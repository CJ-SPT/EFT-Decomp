// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003AE0")]
public abstract class LabelsTooltip<T> : Tooltip
    where T : LabelContentRow
{
    [Token(Token = "0x401300C")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TMP_Text _headerText;

    [Token(Token = "0x401300D")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private GameObject _labelTemplate;

    [Token(Token = "0x401300E")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Transform _labelsParent;

    [Token(Token = "0x401300F")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Transform _conditionsText;

    [Token(Token = "0x4013010")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private LayoutElement _layoutElement;

    [Token(Token = "0x4013011")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected List<T> _labelsPool;

    [Token(Token = "0x601673D")]
    protected virtual void Show(string title, int labelsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601673D token=0x601673D RVA=unavailable");
    }

    [Token(Token = "0x601673E")]
    private void TryCreateNewLabels(int labelsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601673E token=0x601673E RVA=unavailable");
    }

    [Token(Token = "0x601673F")]
    protected LabelsTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601673F token=0x601673F RVA=unavailable");
    }
}
