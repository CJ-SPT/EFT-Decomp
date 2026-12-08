// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200398C")]
public sealed class MenuMusicPlaylist
{
    [Token(Token = "0x401289B")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<AudioClip> _activeTracks;

    [Token(Token = "0x401289C")]
    [FieldOffset(Offset = "0x18")]
    private AudioClip[] _baseTracks;

    [Token(Token = "0x401289D")]
    [FieldOffset(Offset = "0x20")]
    private AudioClip[] _overlayTracks;

    [Token(Token = "0x401289E")]
    [FieldOffset(Offset = "0x28")]
    private bool _replaceBase;

    [Token(Token = "0x401289F")]
    [FieldOffset(Offset = "0x2C")]
    private int _lastIndex;

    [Token(Token = "0x40128A0")]
    [FieldOffset(Offset = "0x30")]
    private bool _preferUnique;

    [Token(Token = "0x6015FFB")]
    [Address(RVA = "0x15C1E50", Offset = "0x15C0850", VA = "0x1815C1E50")]
    public void SetBase(AudioClip[] tracks)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FFB token=0x6015FFB RVA=0x15C1E50");
    }

    [Token(Token = "0x6015FFC")]
    [Address(RVA = "0x15C1F30", Offset = "0x15C0930", VA = "0x1815C1F30")]
    public void SetOverlay(AudioClip[] clips, EMenuPlaylistMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FFC token=0x6015FFC RVA=0x15C1F30");
    }

    [Token(Token = "0x6015FFD")]
    [Address(RVA = "0x15C2030", Offset = "0x15C0A30", VA = "0x1815C2030")]
    public void ClearOverlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FFD token=0x6015FFD RVA=0x15C2030");
    }

    [Token(Token = "0x6015FFE")]
    [Address(RVA = "0x15C2180", Offset = "0x15C0B80", VA = "0x1815C2180")]
    public AudioClip Next()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FFE token=0x6015FFE RVA=0x15C2180");
    }

    [Token(Token = "0x6015FFF")]
    [Address(RVA = "0x15C22D0", Offset = "0x15C0CD0", VA = "0x1815C22D0")]
    private void Rebuild()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FFF token=0x6015FFF RVA=0x15C22D0");
    }

    [Token(Token = "0x6016000")]
    [Address(RVA = "0x15C2370", Offset = "0x15C0D70", VA = "0x1815C2370")]
    private int PickUniqueAdditionIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016000 token=0x6016000 RVA=0x15C2370");
    }

    [Token(Token = "0x6016001")]
    [Address(RVA = "0x15C27C0", Offset = "0x15C11C0", VA = "0x1815C27C0")]
    private static bool Contains(AudioClip[] clips, AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016001 token=0x6016001 RVA=0x15C27C0");
    }

    [Token(Token = "0x6016002")]
    [Address(RVA = "0x15C2930", Offset = "0x15C1330", VA = "0x1815C2930")]
    private static void AddUnique(List<AudioClip> target, AudioClip[] clips)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016002 token=0x6016002 RVA=0x15C2930");
    }

    [Token(Token = "0x6016003")]
    [Address(RVA = "0x1507240", Offset = "0x1505C40", VA = "0x181507240")]
    private static int PickNextIndex(int count, ref int lastIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016003 token=0x6016003 RVA=0x1507240");
    }

    [Token(Token = "0x6016004")]
    [Address(RVA = "0x15C2AA0", Offset = "0x15C14A0", VA = "0x1815C2AA0")]
    public MenuMusicPlaylist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016004 token=0x6016004 RVA=0x15C2AA0");
    }
}
