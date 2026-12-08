// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B7D")]
public abstract class ObjectiveView<TObjectiveView> : UIElement
    where TObjectiveView : ObjectiveView<TObjectiveView>
{
    [Token(Token = "0x2003B7E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0<TConditional>
        where TConditional : Conditional<TConditional>
    {
        [Token(Token = "0x4013319")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x401331A")]
        [FieldOffset(Offset = "0x0")]
        public Condition condition;

        [Token(Token = "0x6016A11")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A11 token=0x6016A11 RVA=unavailable");
        }

        [Token(Token = "0x6016A12")]
        internal EQuestStatus _003CShowObjective_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A12 token=0x6016A12 RVA=unavailable");
        }

        [Token(Token = "0x6016A13")]
        internal bool _003CShowObjective_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A13 token=0x6016A13 RVA=unavailable");
        }
    }

    [Token(Token = "0x4013303")]
    private const string GroupProgressTooltipKey = "QuestCondition/GroupProgressTooltip";

    [Token(Token = "0x4013304")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4013305")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TextMeshProUGUI _description;

    [Token(Token = "0x4013306")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Image _groupIcon;

    [Token(Token = "0x4013307")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private HoverTooltipArea _groupIconTooltip;

    [Token(Token = "0x4013308")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Image _progress;

    [Token(Token = "0x4013309")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private GameObject _progressBlock;

    [Token(Token = "0x401330A")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Image _doneIcon;

    [Token(Token = "0x401330B")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TextMeshProUGUI _counter;

    [Token(Token = "0x401330C")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Image _back;

    [Token(Token = "0x401330D")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private ColorMap _backColors;

    [Token(Token = "0x401330E")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected TObjectiveView _childObjectivePrefab;

    [Token(Token = "0x401330F")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected RectTransform _container;

    [Token(Token = "0x4013310")]
    [FieldOffset(Offset = "0x0")]
    protected BindableViewList<Condition, TObjectiveView> ViewList;

    [Token(Token = "0x4013311")]
    [FieldOffset(Offset = "0x0")]
    protected Condition Condition;

    [Token(Token = "0x4013312")]
    [FieldOffset(Offset = "0x0")]
    protected ConditionProgressChecker ConditionProgressChecker;

    [Token(Token = "0x4013313")]
    [FieldOffset(Offset = "0x0")]
    protected Profile Profile;

    [Token(Token = "0x4013314")]
    [FieldOffset(Offset = "0x0")]
    protected ItemController Controller;

    [Token(Token = "0x4013315")]
    [FieldOffset(Offset = "0x0")]
    private Func<EQuestStatus> _getQuestStatus;

    [Token(Token = "0x4013316")]
    [FieldOffset(Offset = "0x0")]
    private Func<bool> _isDone;

    [Token(Token = "0x4013317")]
    [FieldOffset(Offset = "0x0")]
    private Func<Condition, bool> _isConditionDone;

    [Token(Token = "0x4013318")]
    [FieldOffset(Offset = "0x0")]
    private bool _isMainQuest;

    [Token(Token = "0x6016A07")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A07 token=0x6016A07 RVA=unavailable");
    }

    [Token(Token = "0x6016A08")]
    protected void ShowObjective<TConditional>(
        TConditional conditional,
        Condition condition,
        Profile profile,
        ItemController controller,
        [CanBeNull] Sprite icon,
        bool childCondition,
        string prefix
    )
        where TConditional : Conditional<TConditional>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A08 token=0x6016A08 RVA=unavailable");
    }

    [Token(Token = "0x6016A09")]
    private void UpdateGroupIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A09 token=0x6016A09 RVA=unavailable");
    }

    [Token(Token = "0x6016A0A")]
    private void EnableGroupIconTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A0A token=0x6016A0A RVA=unavailable");
    }

    [Token(Token = "0x6016A0B")]
    private void DisableGroupIconTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A0B token=0x6016A0B RVA=unavailable");
    }

    [Token(Token = "0x6016A0C")]
    protected abstract void CreateViewList();

    [Token(Token = "0x6016A0D")]
    private void OnConditionChangedProgressChecker(ConditionProgressChecker conditionProgressChecker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A0D token=0x6016A0D RVA=unavailable");
    }

    [Token(Token = "0x6016A0E")]
    protected virtual void OnConditionChanged(ConditionProgressChecker conditionProgressChecker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A0E token=0x6016A0E RVA=unavailable");
    }

    [Token(Token = "0x6016A0F")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A0F token=0x6016A0F RVA=unavailable");
    }

    [Token(Token = "0x6016A10")]
    protected ObjectiveView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016A10 token=0x6016A10 RVA=unavailable");
    }
}
