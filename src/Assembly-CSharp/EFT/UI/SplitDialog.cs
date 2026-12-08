// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003AB1")]
public sealed class SplitDialog : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
    [Token(Token = "0x2003AB2")]
    public enum ESplitDialogType
    {
        [Token(Token = "0x4012F21")]
        Int,

        [Token(Token = "0x4012F22")]
        Float,

        [Token(Token = "0x4012F23")]
        Step,
    }

    [Token(Token = "0x4012F16")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private RectTransform _window;

    [Token(Token = "0x4012F17")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private GameObject _captionPanel;

    [Token(Token = "0x4012F18")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Button _closeButton;

    [Token(Token = "0x4012F19")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Button _acceptButton;

    [Token(Token = "0x4012F1A")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private StepSlider _stepSlider;

    [Token(Token = "0x4012F1B")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private IntSlider _intSlider;

    [Token(Token = "0x4012F1C")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private CustomTextMeshProUGUI _title;

    [Token(Token = "0x4012F1D")]
    [FieldOffset(Offset = "0x58")]
    private Action<int> _acceptAction;

    [Token(Token = "0x4012F1E")]
    [FieldOffset(Offset = "0x60")]
    private Action _cancelAction;

    [Token(Token = "0x4012F1F")]
    [FieldOffset(Offset = "0x68")]
    private Action _acceptButtonClicked;

    [Token(Token = "0x6016665")]
    [Address(RVA = "0x164F060", Offset = "0x164DA60", VA = "0x18164F060")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016665 token=0x6016665 RVA=0x164F060");
    }

    [Token(Token = "0x6016666")]
    [Address(RVA = "0x164F140", Offset = "0x164DB40", VA = "0x18164F140")]
    public void Show(
        string title,
        int maxValue,
        Vector2 position,
        Action<int> acceptAction,
        Action cancelAction,
        ESplitDialogType type = ESplitDialogType.Step
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016666 token=0x6016666 RVA=0x164F140");
    }

    [Token(Token = "0x6016667")]
    [Address(RVA = "0x164F1D0", Offset = "0x164DBD0", VA = "0x18164F1D0")]
    public void Show(
        string title,
        int minSliderValue,
        int maxSliderValue,
        int minValue,
        int maxValue,
        int currentValue,
        Vector2 position,
        Action<int> acceptAction,
        Action cancelAction,
        ESplitDialogType type = ESplitDialogType.Step,
        bool allowZero = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016667 token=0x6016667 RVA=0x164F1D0");
    }

    [Token(Token = "0x6016668")]
    [Address(RVA = "0xD31940", Offset = "0xD30340", VA = "0x180D31940")]
    public void Accept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016668 token=0x6016668 RVA=0xD31940");
    }

    [Token(Token = "0x6016669")]
    [Address(RVA = "0x164F700", Offset = "0x164E100", VA = "0x18164F700")]
    private void UpdateAcceptSubscription(Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016669 token=0x6016669 RVA=0x164F700");
    }

    [Token(Token = "0x601666A")]
    [Address(RVA = "0x164F810", Offset = "0x164E210", VA = "0x18164F810", Slot = "4")]
    public void OnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601666A token=0x601666A RVA=0x164F810");
    }

    [Token(Token = "0x601666B")]
    [Address(RVA = "0x164F8B0", Offset = "0x164E2B0", VA = "0x18164F8B0")]
    private void CorrectPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601666B token=0x601666B RVA=0x164F8B0");
    }

    [Token(Token = "0x601666C")]
    [Address(RVA = "0xBD95E0", Offset = "0xBD7FE0", VA = "0x180BD95E0")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601666C token=0x601666C RVA=0xBD95E0");
    }

    [Token(Token = "0x601666D")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SplitDialog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601666D token=0x601666D RVA=0x6C3700");
    }

    [Token(Token = "0x601666E")]
    [Address(RVA = "0x15BCA60", Offset = "0x15BB460", VA = "0x1815BCA60")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__11_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601666E token=0x601666E RVA=0x15BCA60");
    }

    [Token(Token = "0x601666F")]
    [Address(RVA = "0x164F8E0", Offset = "0x164E2E0", VA = "0x18164F8E0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__13_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601666F token=0x601666F RVA=0x164F8E0");
    }

    [Token(Token = "0x6016670")]
    [Address(RVA = "0x164F920", Offset = "0x164E320", VA = "0x18164F920")]
    [CompilerGenerated]
    private void _003CShow_003Eb__13_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016670 token=0x6016670 RVA=0x164F920");
    }

    [Token(Token = "0x6016671")]
    [Address(RVA = "0x164F960", Offset = "0x164E360", VA = "0x18164F960")]
    [CompilerGenerated]
    private void _003CUpdateAcceptSubscription_003Eb__15_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016671 token=0x6016671 RVA=0x164F960");
    }
}
