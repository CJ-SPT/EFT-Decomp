// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003BDA")]
public class ServiceListItem : UIElement
{
    [Token(Token = "0x401354D")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _serviceIcon;

    [Token(Token = "0x401354E")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _serviceIconBackground;

    [Token(Token = "0x401354F")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _serviceIconBorder;

    [Token(Token = "0x4013550")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Button _serviceButton;

    [Token(Token = "0x4013551")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _serviceBackgroud;

    [Token(Token = "0x4013552")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Image _selectedArrow;

    [Token(Token = "0x4013553")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TextMeshProUGUI _serviceText;

    [Token(Token = "0x4013554")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private ColorMap _backColors;

    [Token(Token = "0x4013555")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private ColorMap _textColors;

    [Token(Token = "0x4013556")]
    [FieldOffset(Offset = "0xB8")]
    private Action<ServiceListItem> _onSelected;

    [Token(Token = "0x4013557")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private ServicesListView.ServiceInfo ServiceInfo__BackingField;

    [Token(Token = "0x17003A0E")]
    public ServicesListView.ServiceInfo ServiceInfo
    {
        [Token(Token = "0x6016C78")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016C78 nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ServiceInfo__BackingField;
        }
        [Token(Token = "0x6016C79")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C79 token=0x6016C79 RVA=0x722CB0"); }
    }

    [Token(Token = "0x6016C7A")]
    [Address(RVA = "0x16D1E10", Offset = "0x16D0810", VA = "0x1816D1E10")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C7A token=0x6016C7A RVA=0x16D1E10");
    }

    [Token(Token = "0x6016C7B")]
    [Address(RVA = "0x16D1EC0", Offset = "0x16D08C0", VA = "0x1816D1EC0")]
    public void Init(Action<ServiceListItem> onSelected, ServicesListView.ServiceInfo serviceInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C7B token=0x6016C7B RVA=0x16D1EC0");
    }

    [Token(Token = "0x6016C7C")]
    [Address(RVA = "0x16D2090", Offset = "0x16D0A90", VA = "0x1816D2090")]
    public void UpdateView(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C7C token=0x6016C7C RVA=0x16D2090");
    }

    [Token(Token = "0x6016C7D")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ServiceListItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C7D token=0x6016C7D RVA=0xBD6320");
    }

    [Token(Token = "0x6016C7E")]
    [Address(RVA = "0x16D2510", Offset = "0x16D0F10", VA = "0x1816D2510")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__14_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C7E token=0x6016C7E RVA=0x16D2510");
    }
}
