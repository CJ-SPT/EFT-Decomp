// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Serializable]
[Token(Token = "0x2003823")]
public sealed class MenuEnvironmentAudioSet
{
    [Token(Token = "0x40120C6")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Optional. These tracks replace or mix into the main menu playlist. Empty does nothing.")]
    public AudioClip[] Music;

    [Token(Token = "0x40120C7")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Replace: only these tracks. Mix: these tracks plus the standard playlist.")]
    public EMenuPlaylistMode Mode;

    [Token(Token = "0x40120C8")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Optional. Looped ambient on top of any menu music. Empty means no ambient.")]
    public AudioClip Ambient;

    [Token(Token = "0x40120C9")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Mute ambient outside the main menu. Off: ambient plays while this background is visible.")]
    public bool MuteAmbientOnOtherScreens;

    [Token(Token = "0x170037F7")]
    public bool HasMusic
    {
        [Token(Token = "0x60157CC")]
        [Address(RVA = "0x14E9790", Offset = "0x14E8190", VA = "0x1814E9790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157CC token=0x60157CC RVA=0x14E9790"); }
    }

    [Token(Token = "0x60157CD")]
    [Address(RVA = "0x14E98D0", Offset = "0x14E82D0", VA = "0x1814E98D0")]
    public MenuEnvironmentAudioSet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157CD token=0x60157CD RVA=0x14E98D0");
    }
}
