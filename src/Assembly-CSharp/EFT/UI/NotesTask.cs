// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003AF9")]
public sealed class NotesTask : UIElement
{
    [Token(Token = "0x4013057")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<RectTransform> m_OnSelected;

    [Token(Token = "0x4013058")]
    private const string DEFAULT_COLOR_KEY = "default";

    [Token(Token = "0x4013059")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private QuestProgressView _progressView;

    [Token(Token = "0x401305A")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private List<Image> _backgroundImages;

    [Token(Token = "0x401305B")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private List<TextMeshProUGUI> _labels;

    [Token(Token = "0x401305C")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Image _statusBackground;

    [Token(Token = "0x401305D")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Image _traderAvatar;

    [Token(Token = "0x401305E")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Image _typeIcon;

    [Token(Token = "0x401305F")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TextMeshProUGUI _taskLabel;

    [Token(Token = "0x4013060")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _statusLabel;

    [Token(Token = "0x4013061")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _locationLabel;

    [Token(Token = "0x4013062")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TextMeshProUGUI _timerLabel;

    [Token(Token = "0x4013063")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private ColorMap _colorMap;

    [Token(Token = "0x4013064")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private float _notAvailableAlphaMultiplier;

    [Token(Token = "0x4013065")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject[] _dailyQuestObjects;

    [Token(Token = "0x4013066")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Image ScavBackground;

    [Token(Token = "0x4013067")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private NotesTaskFavoriteButton _favoriteButton;

    [Token(Token = "0x4013068")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private QuestTierAccessoryIconView _tierAccessoryIcon;

    [Token(Token = "0x4013069")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private bool _isAvailable__BackingField;

    [Token(Token = "0x401306A")]
    [FieldOffset(Offset = "0x100")]
    private readonly Dictionary<TextMeshProUGUI, Color> _labelsColors;

    [Token(Token = "0x401306B")]
    [FieldOffset(Offset = "0x108")]
    private NotesTaskDescriptionShort _taskDescription;

    [Token(Token = "0x401306C")]
    [FieldOffset(Offset = "0x110")]
    private Quest _quest;

    [Token(Token = "0x401306D")]
    [FieldOffset(Offset = "0x118")]
    private IEftSession _session;

    [Token(Token = "0x401306E")]
    [FieldOffset(Offset = "0x120")]
    private InventoryController _inventoryController;

    [Token(Token = "0x401306F")]
    [FieldOffset(Offset = "0x128")]
    private QuestController _questController;

    [Token(Token = "0x4013070")]
    [FieldOffset(Offset = "0x130")]
    private IEnumerator _timerWorker;

    [Token(Token = "0x4013071")]
    [FieldOffset(Offset = "0x138")]
    private bool _inited;

    [Token(Token = "0x4013072")]
    [FieldOffset(Offset = "0x140")]
    private RichTextMarkWrapper[] _reachTextWrappers;

    [Token(Token = "0x4013073")]
    [FieldOffset(Offset = "0x148")]
    private HashSet<string> _activeMarkMask;

    [Token(Token = "0x170039B3")]
    private bool _isAvailable
    {
        [Token(Token = "0x601678A")]
        [Address(RVA = "0x777450", Offset = "0x775E50", VA = "0x180777450")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601678A nativeRVA=0x777450.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isAvailable__BackingField;
        }
        [Token(Token = "0x601678B")]
        [Address(RVA = "0x7C3D10", Offset = "0x7C2710", VA = "0x1807C3D10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0601678B nativeRVA=0x7C3D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._isAvailable__BackingField = value;
        }
    }

    [Token(Token = "0x14000483")]
    public event Action<RectTransform> OnSelected
    {
        [Token(Token = "0x6016788")]
        [Address(RVA = "0x1663F80", Offset = "0x1662980", VA = "0x181663F80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016788 token=0x6016788 RVA=0x1663F80"); }
        [Token(Token = "0x6016789")]
        [Address(RVA = "0x1664090", Offset = "0x1662A90", VA = "0x181664090")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016789 token=0x6016789 RVA=0x1664090"); }
    }

    [Token(Token = "0x601678C")]
    [Address(RVA = "0x16641A0", Offset = "0x1662BA0", VA = "0x1816641A0")]
    internal void Show(
        Quest quest,
        IEftSession session,
        InventoryController inventoryController,
        QuestController questController,
        NotesTaskDescriptionShort description,
        FavoriteQuestManager favoriteQuests,
        bool availability
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601678C token=0x601678C RVA=0x16641A0");
    }

    [Token(Token = "0x601678D")]
    [Address(RVA = "0x16652C0", Offset = "0x1663CC0", VA = "0x1816652C0")]
    public void SetMarkMask(HashSet<string> mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601678D token=0x601678D RVA=0x16652C0");
    }

    [Token(Token = "0x601678E")]
    [Address(RVA = "0x1665390", Offset = "0x1663D90", VA = "0x181665390")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601678E token=0x601678E RVA=0x1665390");
    }

    [Token(Token = "0x601678F")]
    [Address(RVA = "0x1665660", Offset = "0x1664060", VA = "0x181665660")]
    private void OpenTask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601678F token=0x601678F RVA=0x1665660");
    }

    [Token(Token = "0x6016790")]
    [Address(RVA = "0x16658B0", Offset = "0x16642B0", VA = "0x1816658B0")]
    private void HideTask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016790 token=0x6016790 RVA=0x16658B0");
    }

    [Token(Token = "0x6016791")]
    [Address(RVA = "0x1665A80", Offset = "0x1664480", VA = "0x181665A80")]
    private void SetBackgroundsColor(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016791 token=0x6016791 RVA=0x1665A80");
    }

    [Token(Token = "0x6016792")]
    [Address(RVA = "0x1665C10", Offset = "0x1664610", VA = "0x181665C10")]
    private void SetLabelsColor(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016792 token=0x6016792 RVA=0x1665C10");
    }

    [Token(Token = "0x6016793")]
    [Address(RVA = "0x1665F10", Offset = "0x1664910", VA = "0x181665F10")]
    private Color GetColor(string key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016793 token=0x6016793 RVA=0x1665F10");
    }

    [Token(Token = "0x6016794")]
    [Address(RVA = "0x1666040", Offset = "0x1664A40", VA = "0x181666040")]
    private void UpdateTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016794 token=0x6016794 RVA=0x1666040");
    }

    [Token(Token = "0x6016795")]
    [Address(RVA = "0x16661E0", Offset = "0x1664BE0", VA = "0x1816661E0")]
    private void FailDailyQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016795 token=0x6016795 RVA=0x16661E0");
    }

    [Token(Token = "0x6016796")]
    [Address(RVA = "0x16663A0", Offset = "0x1664DA0", VA = "0x1816663A0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016796 token=0x6016796 RVA=0x16663A0");
    }

    [Token(Token = "0x6016797")]
    [Address(RVA = "0x1666490", Offset = "0x1664E90", VA = "0x181666490")]
    public NotesTask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016797 token=0x6016797 RVA=0x1666490");
    }

    [Token(Token = "0x6016798")]
    [Address(RVA = "0x1666560", Offset = "0x1664F60", VA = "0x181666560")]
    [CompilerGenerated]
    private void _003CInit_003Eb__36_0(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016798 token=0x6016798 RVA=0x1666560");
    }
}
