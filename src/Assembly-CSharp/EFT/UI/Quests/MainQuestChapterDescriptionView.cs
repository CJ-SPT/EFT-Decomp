// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Quests;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DD3")]
public sealed class MainQuestChapterDescriptionView : UIElement
{
    [Token(Token = "0x2003DD4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x4013F48")]
        [FieldOffset(Offset = "0x10")]
        public QuestController quests;

        [Token(Token = "0x4013F49")]
        [FieldOffset(Offset = "0x18")]
        public QuestChapter chapter;

        [Token(Token = "0x4013F4A")]
        [FieldOffset(Offset = "0x20")]
        public MainQuestChapterDescriptionView _003C_003E4__this;

        [Token(Token = "0x60177D6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177D6 token=0x60177D6 RVA=0x6C2000");
        }

        [Token(Token = "0x60177D7")]
        [Address(RVA = "0x17CB100", Offset = "0x17C9B00", VA = "0x1817CB100")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177D7 token=0x60177D7 RVA=0x17CB100");
        }

        [Token(Token = "0x60177D8")]
        [Address(RVA = "0x17CB1B0", Offset = "0x17C9BB0", VA = "0x1817CB1B0")]
        internal void _003CShow_003Eg__QuestChangeHandler_007C1(Conditional<Quest> quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177D8 token=0x60177D8 RVA=0x17CB1B0");
        }
    }

    [Token(Token = "0x4013F45")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x4013F46")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _nameField;

    [Token(Token = "0x4013F47")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Dictionary<EQuestStatus, GameObject> _statusObjects;

    [Token(Token = "0x60177D2")]
    [Address(RVA = "0x17CA720", Offset = "0x17C9120", VA = "0x1817CA720")]
    public void Show(IChaptersViewController viewController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177D2 token=0x60177D2 RVA=0x17CA720");
    }

    [Token(Token = "0x60177D3")]
    [Address(RVA = "0x17CAB80", Offset = "0x17C9580", VA = "0x1817CAB80")]
    private void UpdateStatus(QuestChapter chapter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177D3 token=0x60177D3 RVA=0x17CAB80");
    }

    [Token(Token = "0x60177D4")]
    [Address(RVA = "0x17CB030", Offset = "0x17C9A30", VA = "0x1817CB030")]
    private Task UpdateImage(QuestChapter chapter, IImageLoader loader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177D4 token=0x60177D4 RVA=0x17CB030");
    }

    [Token(Token = "0x60177D5")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MainQuestChapterDescriptionView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177D5 token=0x60177D5 RVA=0xBD6320");
    }
}
