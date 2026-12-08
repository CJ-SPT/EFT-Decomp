// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Communications;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F57")]
public sealed class ProfileEventsWindow : Window<ProfileEventsWindowContext>
{
    [Serializable]
    [Token(Token = "0x2003F58")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014871")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014872")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ProfileChangeEvent, bool> _003C_003E9__8_0;

        [Token(Token = "0x601827E")]
        [Address(RVA = "0x18BE560", Offset = "0x18BCF60", VA = "0x1818BE560")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601827E token=0x601827E RVA=0x18BE560");
        }

        [Token(Token = "0x601827F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601827F token=0x601827F RVA=0x6C2000");
        }

        [Token(Token = "0x6018280")]
        [Address(RVA = "0x18ACF20", Offset = "0x18AB920", VA = "0x1818ACF20")]
        internal bool _003CAcceptAll_003Eb__8_0(ProfileChangeEvent profileEvent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018280 token=0x6018280 RVA=0x18ACF20");
        }
    }

    [Token(Token = "0x401486C")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Transform _eventsList;

    [Token(Token = "0x401486D")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private ProfileEventView _eventViewTemplate;

    [Token(Token = "0x401486E")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private DefaultUIButton _applyAllButton;

    [Token(Token = "0x401486F")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private DefaultUIButton _cancelButton;

    [Token(Token = "0x4014870")]
    [FieldOffset(Offset = "0xE0")]
    private IEnumerable<ProfileChangeEvent> _profileEvents;

    [Token(Token = "0x6018277")]
    [Address(RVA = "0x18BDDB0", Offset = "0x18BC7B0", VA = "0x1818BDDB0", Slot = "36")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018277 token=0x6018277 RVA=0x18BDDB0");
    }

    [Token(Token = "0x6018278")]
    [Address(RVA = "0x18BDEE0", Offset = "0x18BC8E0", VA = "0x1818BDEE0")]
    public ProfileEventsWindowContext Show(IEnumerable<ProfileChangeEvent> profileEvents)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018278 token=0x6018278 RVA=0x18BDEE0");
    }

    [Token(Token = "0x6018279")]
    [Address(RVA = "0x18BE0F0", Offset = "0x18BCAF0", VA = "0x1818BE0F0")]
    private void Accept(IEnumerable<ProfileChangeEvent> events)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018279 token=0x6018279 RVA=0x18BE0F0");
    }

    [Token(Token = "0x601827A")]
    [Address(RVA = "0x18BE1B0", Offset = "0x18BCBB0", VA = "0x1818BE1B0")]
    private void AcceptAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601827A token=0x601827A RVA=0x18BE1B0");
    }

    [Token(Token = "0x601827B")]
    [Address(RVA = "0x18BE330", Offset = "0x18BCD30", VA = "0x1818BE330")]
    public ProfileEventsWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601827B token=0x601827B RVA=0x18BE330");
    }

    [Token(Token = "0x601827C")]
    [Address(RVA = "0x18BE370", Offset = "0x18BCD70", VA = "0x1818BE370")]
    [CompilerGenerated]
    private void _003CShow_003Eb__6_0(ProfileChangeEvent item, ProfileEventView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601827C token=0x601827C RVA=0x18BE370");
    }

    [Token(Token = "0x601827D")]
    [Address(RVA = "0x18BE490", Offset = "0x18BCE90", VA = "0x1818BE490")]
    [CompilerGenerated]
    private void _003CShow_003Eb__6_1(ProfileChangeEvent profileEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601827D token=0x601827D RVA=0x18BE490");
    }
}
