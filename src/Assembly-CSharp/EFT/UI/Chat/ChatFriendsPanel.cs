// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F3F")]
public class ChatFriendsPanel : UIElement, IPointerClickHandler, IEventSystemHandler
{
    [Token(Token = "0x40147D1")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _captionPanel;

    [Token(Token = "0x40147D2")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private FriendsListContentButton _friendsButton;

    [Token(Token = "0x40147D3")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private FriendsListContentButton _requestsButton;

    [Token(Token = "0x40147D4")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private FriendsListContentButton _steamButton;

    [Token(Token = "0x40147D5")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private ChatFriendsListPanel _chatFriendsListPanel;

    [Token(Token = "0x40147D6")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private ChatFriendsRequestsPanel _chatFriendsRequestsPanel;

    [Token(Token = "0x40147D7")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ChatFriendsSteamPanel _chatFriendsSteamPanel;

    [Token(Token = "0x40147D8")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Button _closeButton;

    [Token(Token = "0x40147D9")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x40147DA")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _searchIcon;

    [Token(Token = "0x40147DB")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private ValidationInputField _friendsInputField;

    [Token(Token = "0x40147DC")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private ChatMembersPanel _chatMembersPanel;

    [Token(Token = "0x40147DD")]
    private const int REQUEST_COOLDOWN = 1;

    [Token(Token = "0x40147DE")]
    [FieldOffset(Offset = "0xD0")]
    private SocialNetwork _social;

    [Token(Token = "0x40147DF")]
    [FieldOffset(Offset = "0xD8")]
    private bool _startCounting;

    [Token(Token = "0x40147E0")]
    [FieldOffset(Offset = "0xDC")]
    private float _ticks;

    [Token(Token = "0x6018204")]
    [Address(RVA = "0x18B5870", Offset = "0x18B4270", VA = "0x1818B5870")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018204 token=0x6018204 RVA=0x18B5870");
    }

    [Token(Token = "0x6018205")]
    [Address(RVA = "0x18B5BE0", Offset = "0x18B45E0", VA = "0x1818B5BE0")]
    public void Show(SocialNetwork social)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018205 token=0x6018205 RVA=0x18B5BE0");
    }

    [Token(Token = "0x6018206")]
    [Address(RVA = "0x18B5D00", Offset = "0x18B4700", VA = "0x1818B5D00")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018206 token=0x6018206 RVA=0x18B5D00");
    }

    [Token(Token = "0x6018207")]
    [Address(RVA = "0x18B5EE0", Offset = "0x18B48E0", VA = "0x1818B5EE0")]
    private void SetLoadingProcess(bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018207 token=0x6018207 RVA=0x18B5EE0");
    }

    [Token(Token = "0x6018208")]
    [Address(RVA = "0x1884C50", Offset = "0x1883650", VA = "0x181884C50", Slot = "19")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018208 token=0x6018208 RVA=0x1884C50");
    }

    [Token(Token = "0x6018209")]
    [Address(RVA = "0x1884C60", Offset = "0x1883660", VA = "0x181884C60")]
    private void SetPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018209 token=0x6018209 RVA=0x1884C60");
    }

    [Token(Token = "0x601820A")]
    [Address(RVA = "0x18B5F30", Offset = "0x18B4930", VA = "0x1818B5F30", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601820A token=0x601820A RVA=0x18B5F30");
    }

    [Token(Token = "0x601820B")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public ChatFriendsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601820B token=0x601820B RVA=0xBD6320");
    }

    [Token(Token = "0x601820C")]
    [Address(RVA = "0x18B6320", Offset = "0x18B4D20", VA = "0x1818B6320")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__16_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601820C token=0x601820C RVA=0x18B6320");
    }

    [Token(Token = "0x601820D")]
    [Address(RVA = "0x18B64D0", Offset = "0x18B4ED0", VA = "0x1818B64D0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__16_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601820D token=0x601820D RVA=0x18B64D0");
    }

    [Token(Token = "0x601820E")]
    [Address(RVA = "0x18B6680", Offset = "0x18B5080", VA = "0x1818B6680")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__16_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601820E token=0x601820E RVA=0x18B6680");
    }

    [Token(Token = "0x601820F")]
    [Address(RVA = "0x18B6830", Offset = "0x18B5230", VA = "0x1818B6830")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__16_3(string arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601820F token=0x601820F RVA=0x18B6830");
    }

    [Token(Token = "0x6018210")]
    [Address(RVA = "0x18B6850", Offset = "0x18B5250", VA = "0x1818B6850")]
    [CompilerGenerated]
    private void _003CUpdate_003Eb__18_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018210 token=0x6018210 RVA=0x18B6850");
    }
}
