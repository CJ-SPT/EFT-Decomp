// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace UI;

[Token(Token = "0x2000FC1")]
public class StudyItemAudio : UIElement
{
    [Token(Token = "0x2000FC2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x4006263")]
        [FieldOffset(Offset = "0x10")]
        public InventoryController inventoryController;

        [Token(Token = "0x4006264")]
        [FieldOffset(Offset = "0x18")]
        public StudyItemAudio _003C_003E4__this;

        [Token(Token = "0x6006A5A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A5A token=0x6006A5A RVA=0x6C2000");
        }

        [Token(Token = "0x6006A5B")]
        [Address(RVA = "0x21369A0", Offset = "0x21353A0", VA = "0x1821369A0")]
        internal void _003CInit_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A5B token=0x6006A5B RVA=0x21369A0");
        }
    }

    [Token(Token = "0x400625F")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private AudioSource _audioSource;

    [Token(Token = "0x4006260")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private SoundBank _soundBank;

    [Token(Token = "0x4006261")]
    [FieldOffset(Offset = "0x80")]
    private EStudyState _currentState;

    [Token(Token = "0x4006262")]
    [FieldOffset(Offset = "0x88")]
    private Item _currentItem;

    [Token(Token = "0x6006A56")]
    [Address(RVA = "0x2136470", Offset = "0x2134E70", VA = "0x182136470")]
    public void Init(InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A56 token=0x6006A56 RVA=0x2136470");
    }

    [Token(Token = "0x6006A57")]
    [Address(RVA = "0x2136640", Offset = "0x2135040", VA = "0x182136640")]
    private void StudyItemProgressChangeHandler(Item item, float progress, EStudyState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A57 token=0x6006A57 RVA=0x2136640");
    }

    [Token(Token = "0x6006A58")]
    [Address(RVA = "0x2136880", Offset = "0x2135280", VA = "0x182136880")]
    public AudioClip FindClip(string clipName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A58 token=0x6006A58 RVA=0x2136880");
    }

    [Token(Token = "0x6006A59")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public StudyItemAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A59 token=0x6006A59 RVA=0xBD6320");
    }
}
