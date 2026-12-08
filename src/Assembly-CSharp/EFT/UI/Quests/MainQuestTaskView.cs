// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Dialogs;
using EFT.Quests;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Quests;

[Token(Token = "0x2003DE7")]
public sealed class MainQuestTaskView : UIElement
{
    [Token(Token = "0x2003DE8")]
    private enum EConditionStatus
    {
        [Token(Token = "0x4013FD3")]
        Active,

        [Token(Token = "0x4013FD4")]
        Completed,

        [Token(Token = "0x4013FD5")]
        Incomplete,

        [Token(Token = "0x4013FD6")]
        Failed,

        [Token(Token = "0x4013FD7")]
        Skipped,
    }

    [Token(Token = "0x4013FBE")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Graphic _checkMarkBorder;

    [Token(Token = "0x4013FBF")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Graphic _checkMark;

    [Token(Token = "0x4013FC0")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Graphic _crossMark;

    [Token(Token = "0x4013FC1")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Graphic _skipMark;

    [Token(Token = "0x4013FC2")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TMP_Text _descriptionField;

    [Token(Token = "0x4013FC3")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TMP_Text _titleField;

    [Token(Token = "0x4013FC4")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TMP_Text _counterField;

    [Token(Token = "0x4013FC5")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private QuestObjectiveView _conditionView;

    [Token(Token = "0x4013FC6")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DialogButtonsContainer _dialogButtonsContainer;

    [Token(Token = "0x4013FC7")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Color32 _activeColor;

    [Token(Token = "0x4013FC8")]
    [FieldOffset(Offset = "0xBC")]
    [SerializeField]
    private Color32 _finishedColor;

    [Token(Token = "0x4013FC9")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Color32 _failedColor;

    [Token(Token = "0x4013FCA")]
    [FieldOffset(Offset = "0xC4")]
    [SerializeField]
    private Color32 _inactiveColor;

    [Token(Token = "0x4013FCB")]
    [FieldOffset(Offset = "0xC8")]
    private MainQuest _quest;

    [Token(Token = "0x4013FCC")]
    [FieldOffset(Offset = "0xD0")]
    private QuestChapter _chapter;

    [Token(Token = "0x4013FCD")]
    [FieldOffset(Offset = "0xD8")]
    private Condition _condition;

    [Token(Token = "0x4013FCE")]
    [FieldOffset(Offset = "0xE0")]
    private QuestController _questController;

    [Token(Token = "0x4013FCF")]
    [FieldOffset(Offset = "0xE8")]
    private ConditionProgressChecker _progressChecker;

    [Token(Token = "0x4013FD0")]
    [FieldOffset(Offset = "0xF0")]
    private IChaptersViewController _viewController;

    [Token(Token = "0x4013FD1")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private EConditionStatus Status__BackingField;

    [Token(Token = "0x17003B7F")]
    private EConditionStatus Status
    {
        [Token(Token = "0x601784B")]
        [Address(RVA = "0x729B70", Offset = "0x728570", VA = "0x180729B70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601784B nativeRVA=0x729B70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Status__BackingField;
        }
        [Token(Token = "0x601784C")]
        [Address(RVA = "0x729B80", Offset = "0x728580", VA = "0x180729B80")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0601784C nativeRVA=0x729B80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Status__BackingField = value;
        }
    }

    [Token(Token = "0x601784D")]
    [Address(RVA = "0x17D5760", Offset = "0x17D4160", VA = "0x1817D5760")]
    public void Show(MainQuest quest, Condition condition, IChaptersViewController viewController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601784D token=0x601784D RVA=0x17D5760");
    }

    [Token(Token = "0x601784E")]
    [Address(RVA = "0x17D5C60", Offset = "0x17D4660", VA = "0x1817D5C60")]
    private void ConditionChangeHandler(Conditional<Quest> _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601784E token=0x601784E RVA=0x17D5C60");
    }

    [Token(Token = "0x601784F")]
    [Address(RVA = "0x17D5C70", Offset = "0x17D4670", VA = "0x1817D5C70")]
    private void UpdateVisibility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601784F token=0x601784F RVA=0x17D5C70");
    }

    [Token(Token = "0x6017850")]
    [Address(RVA = "0x17D5D00", Offset = "0x17D4700", VA = "0x1817D5D00")]
    private void UpdateConditionStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017850 token=0x6017850 RVA=0x17D5D00");
    }

    [Token(Token = "0x6017851")]
    [Address(RVA = "0x17D6650", Offset = "0x17D5050", VA = "0x1817D6650")]
    private void UpdateVisitTraderButtonVisibility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017851 token=0x6017851 RVA=0x17D6650");
    }

    [Token(Token = "0x6017852")]
    [Address(RVA = "0x17D67C0", Offset = "0x17D51C0", VA = "0x1817D67C0")]
    private void InitVisitTraderButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017852 token=0x6017852 RVA=0x17D67C0");
    }

    [Token(Token = "0x6017853")]
    [Address(RVA = "0x17D6B50", Offset = "0x17D5550", VA = "0x1817D6B50")]
    private void SetColor(Color32 color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017853 token=0x6017853 RVA=0x17D6B50");
    }

    [Token(Token = "0x6017854")]
    [Address(RVA = "0x17D6E60", Offset = "0x17D5860", VA = "0x1817D6E60")]
    private void StatusChangeHandler(Quest quest, bool _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017854 token=0x6017854 RVA=0x17D6E60");
    }

    [Token(Token = "0x6017855")]
    [Address(RVA = "0x17D6EF0", Offset = "0x17D58F0", VA = "0x1817D6EF0")]
    private void UpdateText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017855 token=0x6017855 RVA=0x17D6EF0");
    }

    [Token(Token = "0x6017856")]
    [Address(RVA = "0x17D7020", Offset = "0x17D5A20", VA = "0x1817D7020")]
    private void ProgressChangeHandler(ConditionProgressChecker _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017856 token=0x6017856 RVA=0x17D7020");
    }

    [Token(Token = "0x6017857")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MainQuestTaskView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017857 token=0x6017857 RVA=0xBD6320");
    }

    [Token(Token = "0x6017858")]
    [Address(RVA = "0x17D7030", Offset = "0x17D5A30", VA = "0x1817D7030")]
    [CompilerGenerated]
    private void _003CShow_003Eb__24_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017858 token=0x6017858 RVA=0x17D7030");
    }

    [Token(Token = "0x6017859")]
    [Address(RVA = "0x17D7200", Offset = "0x17D5C00", VA = "0x1817D7200")]
    [CompilerGenerated]
    private void _003CInitVisitTraderButton_003Eb__29_0(DialogStartData dialogData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017859 token=0x6017859 RVA=0x17D7200");
    }
}
