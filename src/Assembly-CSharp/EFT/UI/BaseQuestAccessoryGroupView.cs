// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B6D")]
public abstract class BaseQuestAccessoryGroupView : UIElement
{
    [Token(Token = "0x40132BB")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private ETierAccessoryType _tier;

    [Token(Token = "0x40132BC")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Button _toggleButton;

    [Token(Token = "0x40132BD")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TMP_Text _title;

    [Token(Token = "0x40132BE")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private QuestTierAccessoryIconView _tierAccessoryIconView;

    [Token(Token = "0x40132BF")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _availableToStartIcon;

    [Token(Token = "0x40132C0")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _availableToFinishIcon;

    [Token(Token = "0x40132C1")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _availableToHandoverIcon;

    [Token(Token = "0x40132C2")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _arrowIcon;

    [Token(Token = "0x40132C3")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private EUISoundType _expandSound;

    [Token(Token = "0x40132C4")]
    [FieldOffset(Offset = "0xB4")]
    protected bool _expanded;

    [Token(Token = "0x40132C5")]
    [FieldOffset(Offset = "0xB8")]
    protected IReadOnlyList<EQuestStatus> _excludeFilter;

    [Token(Token = "0x40132C6")]
    [FieldOffset(Offset = "0xC0")]
    protected Action<QuestListItemView> _onQuestSelected;

    [Token(Token = "0x40132C7")]
    [FieldOffset(Offset = "0xC8")]
    protected QuestController _questController;

    [Token(Token = "0x40132C8")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private Action<ETierAccessoryType, bool> m_OnExpandedChanged;

    [Token(Token = "0x170039CB")]
    public ETierAccessoryType Tier
    {
        [Token(Token = "0x601699E")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
        get
        {
            // Reimplemented token=0x0601699E nativeRVA=0xFCDD40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._tier;
        }
    }

    [Token(Token = "0x170039CC")]
    protected abstract RectTransform _contentContainer
    {
        [Token(Token = "0x601699F")]
        get;
    }

    [Token(Token = "0x14000489")]
    public event Action<ETierAccessoryType, bool> OnExpandedChanged
    {
        [Token(Token = "0x601699C")]
        [Address(RVA = "0x1693C10", Offset = "0x1692610", VA = "0x181693C10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601699C token=0x601699C RVA=0x1693C10"); }
        [Token(Token = "0x601699D")]
        [Address(RVA = "0x1693D30", Offset = "0x1692730", VA = "0x181693D30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601699D token=0x601699D RVA=0x1693D30"); }
    }

    [Token(Token = "0x60169A0")]
    [Address(RVA = "0x1693E50", Offset = "0x1692850", VA = "0x181693E50", Slot = "20")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169A0 token=0x60169A0 RVA=0x1693E50");
    }

    [Token(Token = "0x60169A1")]
    [Address(RVA = "0x1694030", Offset = "0x1692A30", VA = "0x181694030")]
    public void Init(Action<QuestListItemView> onQuestSelected, QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169A1 token=0x60169A1 RVA=0x1694030");
    }

    [Token(Token = "0x60169A2")]
    [Address(RVA = "0x16940F0", Offset = "0x1692AF0", VA = "0x1816940F0", Slot = "21")]
    public virtual void ApplyFilters(IReadOnlyList<EQuestStatus> excludeFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169A2 token=0x60169A2 RVA=0x16940F0");
    }

    [Token(Token = "0x60169A3")]
    [Address(RVA = "0x16941F0", Offset = "0x1692BF0", VA = "0x1816941F0")]
    public void SetExpanded(bool expanded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169A3 token=0x60169A3 RVA=0x16941F0");
    }

    [Token(Token = "0x60169A4")]
    [Address(RVA = "0x1694230", Offset = "0x1692C30", VA = "0x181694230")]
    public void EnsureExpanded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169A4 token=0x60169A4 RVA=0x1694230");
    }

    [Token(Token = "0x60169A5")]
    protected abstract void Refresh();

    [Token(Token = "0x60169A6")]
    public abstract void RefreshStatusIcons();

    [Token(Token = "0x60169A7")]
    [Address(RVA = "0x16942A0", Offset = "0x1692CA0", VA = "0x1816942A0")]
    protected void RefreshWithContent(bool hasContent, IReadOnlyList<Quest> questsForStatusIcons)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169A7 token=0x60169A7 RVA=0x16942A0");
    }

    [Token(Token = "0x60169A8")]
    protected abstract void SyncContentContainer();

    [Token(Token = "0x60169A9")]
    protected abstract void ClearContentViews();

    [Token(Token = "0x60169AA")]
    protected abstract void ResetContentState();

    [Token(Token = "0x60169AB")]
    [Address(RVA = "0x1694350", Offset = "0x1692D50", VA = "0x181694350")]
    protected void ShowWhenHasContent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169AB token=0x60169AB RVA=0x1694350");
    }

    [Token(Token = "0x60169AC")]
    [Address(RVA = "0x16943A0", Offset = "0x1692DA0", VA = "0x1816943A0")]
    protected void HideWhenEmpty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169AC token=0x60169AC RVA=0x16943A0");
    }

    [Token(Token = "0x60169AD")]
    [Address(RVA = "0x16943E0", Offset = "0x1692DE0", VA = "0x1816943E0")]
    protected void SetContentContainerActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169AD token=0x60169AD RVA=0x16943E0");
    }

    [Token(Token = "0x60169AE")]
    [Address(RVA = "0x1694510", Offset = "0x1692F10", VA = "0x181694510")]
    protected void UpdateStatusIcons(IReadOnlyList<Quest> quests)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169AE token=0x60169AE RVA=0x1694510");
    }

    [Token(Token = "0x60169AF")]
    protected void DestroySpawnedViews<TView>(List<TView> views)
        where TView : UIElement
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169AF token=0x60169AF RVA=unavailable");
    }

    [Token(Token = "0x60169B0")]
    [Address(RVA = "0x16948E0", Offset = "0x16932E0", VA = "0x1816948E0")]
    private void ToggleExpanded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169B0 token=0x60169B0 RVA=0x16948E0");
    }

    [Token(Token = "0x60169B1")]
    [Address(RVA = "0x16949A0", Offset = "0x16933A0", VA = "0x1816949A0")]
    private void UpdateExpandedArrow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169B1 token=0x60169B1 RVA=0x16949A0");
    }

    [Token(Token = "0x60169B2")]
    [Address(RVA = "0x1694BB0", Offset = "0x16935B0", VA = "0x181694BB0")]
    private void PlayExpandSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169B2 token=0x60169B2 RVA=0x1694BB0");
    }

    [Token(Token = "0x60169B3")]
    [Address(RVA = "0x1694C00", Offset = "0x1693600", VA = "0x181694C00")]
    public void CloseGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169B3 token=0x60169B3 RVA=0x1694C00");
    }

    [Token(Token = "0x60169B4")]
    [Address(RVA = "0x1694EE0", Offset = "0x16938E0", VA = "0x181694EE0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169B4 token=0x60169B4 RVA=0x1694EE0");
    }

    [Token(Token = "0x60169B5")]
    [Address(RVA = "0x1694F30", Offset = "0x1693930", VA = "0x181694F30")]
    protected BaseQuestAccessoryGroupView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060169B5 token=0x60169B5 RVA=0x1694F30");
    }
}
