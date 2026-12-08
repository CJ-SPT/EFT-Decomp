// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Builds;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003701")]
public abstract class BuildListView<TWrapper, TBuild> : ButtonFeedback
    where TWrapper : BuildWrapper<TBuild>
    where TBuild : IBuild
{
    [Token(Token = "0x40119CE")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TextMeshProUGUI _buildName;

    [Token(Token = "0x40119CF")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Button _deleteButton;

    [Token(Token = "0x40119D0")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Button _renameButton;

    [Token(Token = "0x40119D1")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private GameObject _selectedBackground;

    [Token(Token = "0x40119D2")]
    [FieldOffset(Offset = "0x0")]
    protected TWrapper BuildWrapper;

    [Token(Token = "0x6015127")]
    [UsedImplicitly]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015127 token=0x6015127 RVA=unavailable");
    }

    [Token(Token = "0x6015128")]
    protected void Show(TWrapper buildWrapper)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015128 token=0x6015128 RVA=unavailable");
    }

    [Token(Token = "0x6015129")]
    protected virtual void SetSelectedVisual(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015129 token=0x6015129 RVA=unavailable");
    }

    [Token(Token = "0x601512A")]
    private void DeletePreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601512A token=0x601512A RVA=unavailable");
    }

    [Token(Token = "0x601512B")]
    private void EditPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601512B token=0x601512B RVA=unavailable");
    }

    [Token(Token = "0x601512C")]
    public override void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601512C token=0x601512C RVA=unavailable");
    }

    [Token(Token = "0x601512D")]
    protected override void PointerEnterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601512D token=0x601512D RVA=unavailable");
    }

    [Token(Token = "0x601512E")]
    protected override void PointerExitHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601512E token=0x601512E RVA=unavailable");
    }

    [Token(Token = "0x601512F")]
    protected BuildListView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601512F token=0x601512F RVA=unavailable");
    }

    [Token(Token = "0x6015130")]
    [CompilerGenerated]
    private void _003CShow_003Eb__6_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015130 token=0x6015130 RVA=unavailable");
    }
}
