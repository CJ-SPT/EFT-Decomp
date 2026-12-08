// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic.Operations;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DD8")]
public sealed class MainQuestChapterTasksView : UIElement
{
    [Serializable]
    [Token(Token = "0x2003DD9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013F65")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013F66")]
        [FieldOffset(Offset = "0x8")]
        public static Func<(MainQuest Quest, Condition Condition), bool> _003C_003E9__11_0;

        [Token(Token = "0x4013F67")]
        [FieldOffset(Offset = "0x10")]
        public static Func<(MainQuest Quest, Condition Condition), bool> _003C_003E9__11_1;

        [Token(Token = "0x60177F6")]
        [Address(RVA = "0x17CDC70", Offset = "0x17CC670", VA = "0x1817CDC70")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177F6 token=0x60177F6 RVA=0x17CDC70");
        }

        [Token(Token = "0x60177F7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177F7 token=0x60177F7 RVA=0x6C2000");
        }

        [Token(Token = "0x60177F8")]
        [Address(RVA = "0x17CDD10", Offset = "0x17CC710", VA = "0x1817CDD10")]
        internal bool _003CUpdateConditions_003Eb__11_0((MainQuest Quest, Condition Condition) questAndCondition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177F8 token=0x60177F8 RVA=0x17CDD10");
        }

        [Token(Token = "0x60177F9")]
        [Address(RVA = "0x17CDD70", Offset = "0x17CC770", VA = "0x1817CDD70")]
        internal bool _003CUpdateConditions_003Eb__11_1((MainQuest Quest, Condition Condition) questAndCondition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177F9 token=0x60177F9 RVA=0x17CDD70");
        }
    }

    [Token(Token = "0x2003DDA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4013F68")]
        [FieldOffset(Offset = "0x10")]
        public QuestController questController;

        [Token(Token = "0x4013F69")]
        [FieldOffset(Offset = "0x18")]
        public IReadOnlyList<MongoID> subQuests;

        [Token(Token = "0x4013F6A")]
        [FieldOffset(Offset = "0x20")]
        public QuestChapter chapter;

        [Token(Token = "0x4013F6B")]
        [FieldOffset(Offset = "0x28")]
        public MainQuestChapterTasksView _003C_003E4__this;

        [Token(Token = "0x4013F6C")]
        [FieldOffset(Offset = "0x30")]
        public IChaptersViewController viewController;

        [Token(Token = "0x60177FA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177FA token=0x60177FA RVA=0x6C2000");
        }

        [Token(Token = "0x60177FB")]
        [Address(RVA = "0x17CDDD0", Offset = "0x17CC7D0", VA = "0x1817CDDD0")]
        internal void _003CShowConditions_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177FB token=0x60177FB RVA=0x17CDDD0");
        }

        [Token(Token = "0x60177FC")]
        [Address(RVA = "0x17CDE70", Offset = "0x17CC870", VA = "0x1817CDE70")]
        internal void _003CShowConditions_003Eg__QuestChangeHandler_007C1(Conditional<Quest> conditional)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177FC token=0x60177FC RVA=0x17CDE70");
        }
    }

    [Token(Token = "0x4013F5F")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private MainQuestTaskListView _mainTasksList;

    [Token(Token = "0x4013F60")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private MainQuestTaskListView _optionalTasksList;

    [Token(Token = "0x4013F61")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _expandTasksButton;

    [Token(Token = "0x4013F62")]
    [FieldOffset(Offset = "0x88")]
    private IChaptersViewController _viewController;

    [Token(Token = "0x4013F63")]
    [FieldOffset(Offset = "0x90")]
    private bool _alwaysExpanded;

    [Token(Token = "0x4013F64")]
    [FieldOffset(Offset = "0x91")]
    private bool _expanded;

    [Token(Token = "0x60177ED")]
    [Address(RVA = "0x17CD0D0", Offset = "0x17CBAD0", VA = "0x1817CD0D0")]
    public void Show(IChaptersViewController viewController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177ED token=0x60177ED RVA=0x17CD0D0");
    }

    [Token(Token = "0x60177EE")]
    [Address(RVA = "0x17CD3A0", Offset = "0x17CBDA0", VA = "0x1817CD3A0")]
    public void ReadAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177EE token=0x60177EE RVA=0x17CD3A0");
    }

    [Token(Token = "0x60177EF")]
    [Address(RVA = "0x17CD3B0", Offset = "0x17CBDB0", VA = "0x1817CD3B0")]
    private void ReadConditions(ReadChapterConditionsOperation.EChapterConditionType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177EF token=0x60177EF RVA=0x17CD3B0");
    }

    [Token(Token = "0x60177F0")]
    [Address(RVA = "0x17CD4B0", Offset = "0x17CBEB0", VA = "0x1817CD4B0")]
    public void SetExpanded(bool expanded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177F0 token=0x60177F0 RVA=0x17CD4B0");
    }

    [Token(Token = "0x60177F1")]
    [Address(RVA = "0x17CD4F0", Offset = "0x17CBEF0", VA = "0x1817CD4F0")]
    private void ShowConditions(IChaptersViewController viewController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177F1 token=0x60177F1 RVA=0x17CD4F0");
    }

    [Token(Token = "0x60177F2")]
    [Address(RVA = "0x17CD820", Offset = "0x17CC220", VA = "0x1817CD820")]
    private void UpdateConditions(IChaptersViewController viewController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177F2 token=0x60177F2 RVA=0x17CD820");
    }

    [Token(Token = "0x60177F3")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MainQuestChapterTasksView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177F3 token=0x60177F3 RVA=0xBD6320");
    }

    [Token(Token = "0x60177F4")]
    [Address(RVA = "0x17CDC50", Offset = "0x17CC650", VA = "0x1817CDC50")]
    [CompilerGenerated]
    private void _003CShow_003Eb__6_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177F4 token=0x60177F4 RVA=0x17CDC50");
    }

    [Token(Token = "0x60177F5")]
    [Address(RVA = "0x17CDC60", Offset = "0x17CC660", VA = "0x1817CDC60")]
    [CompilerGenerated]
    private void _003CShow_003Eb__6_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177F5 token=0x60177F5 RVA=0x17CDC60");
    }
}
