// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Video;

namespace EFT.UI;

[Serializable]
[Token(Token = "0x20039FD")]
public class PrestigeAnimationData
{
    [Token(Token = "0x4012B67")]
    [FieldOffset(Offset = "0x10")]
    public int Level;

    [Token(Token = "0x4012B68")]
    [FieldOffset(Offset = "0x18")]
    public VideoClip VideoClip;

    [Token(Token = "0x4012B69")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Relative path in StreamingAssets (e.g. Folder_name/Video_name.webm). Used when VideoClip is null.")]
    public string VideoPath;

    [Token(Token = "0x4012B6A")]
    [FieldOffset(Offset = "0x28")]
    public AudioClip AudioClip;

    [Token(Token = "0x60162FE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PrestigeAnimationData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060162FE token=0x60162FE RVA=0x6C2000");
    }
}
