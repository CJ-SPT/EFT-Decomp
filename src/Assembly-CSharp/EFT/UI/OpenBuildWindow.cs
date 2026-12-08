// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.HandBook;
using EFT.UI.Builds;
using EFT.UI.Ragfair;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003CB4")]
public sealed class OpenBuildWindow : BaseUiWindow
{
    [Token(Token = "0x40139A1")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private DefaultUIButton _openButton;

    [Token(Token = "0x40139A2")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private BuildsCategoriesPanel _categoriesPanel;

    [Token(Token = "0x40139A3")]
    [FieldOffset(Offset = "0x90")]
    private WeaponBuildsStorage _buildsStorage;

    [Token(Token = "0x40139A4")]
    [FieldOffset(Offset = "0x98")]
    private NodeBaseView _selectedItemPanel;

    [Token(Token = "0x40139A5")]
    [FieldOffset(Offset = "0xA0")]
    private Action<WeaponBuild> _onBuildSelected;

    [Token(Token = "0x40139A6")]
    [FieldOffset(Offset = "0xA8")]
    private string _selectedId;

    [Token(Token = "0x6017121")]
    [Address(RVA = "0x175F250", Offset = "0x175DC50", VA = "0x18175F250", Slot = "19")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017121 token=0x6017121 RVA=0x175F250");
    }

    [Token(Token = "0x6017122")]
    [Address(RVA = "0x175F300", Offset = "0x175DD00", VA = "0x18175F300")]
    public void Show(
        RagFair ragfair,
        Handbook handbook,
        WeaponBuildsStorage storage,
        [CanBeNull] string selectedWeaponTemplateId,
        Action<WeaponBuild> onBuildSelected
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017122 token=0x6017122 RVA=0x175F300");
    }

    [Token(Token = "0x6017123")]
    [Address(RVA = "0x175F630", Offset = "0x175E030", VA = "0x18175F630", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017123 token=0x6017123 RVA=0x175F630");
    }

    [Token(Token = "0x6017124")]
    [Address(RVA = "0x175F690", Offset = "0x175E090", VA = "0x18175F690")]
    private void OpenSelectedBuild()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017124 token=0x6017124 RVA=0x175F690");
    }

    [Token(Token = "0x6017125")]
    [Address(RVA = "0x175F7A0", Offset = "0x175E1A0", VA = "0x18175F7A0")]
    private void OnBuildOpened(NodeBaseView view, string buildId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017125 token=0x6017125 RVA=0x175F7A0");
    }

    [Token(Token = "0x6017126")]
    [Address(RVA = "0x175F960", Offset = "0x175E360", VA = "0x18175F960")]
    private void OnBuildSelected(NodeBaseView view, string buildId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017126 token=0x6017126 RVA=0x175F960");
    }

    [Token(Token = "0x6017127")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public OpenBuildWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017127 token=0x6017127 RVA=0xBD6320");
    }
}
