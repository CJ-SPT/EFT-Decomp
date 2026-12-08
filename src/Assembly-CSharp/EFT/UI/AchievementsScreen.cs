// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Achievements;
using EFT.InventoryLogic;
using EFT.UI.Utilities.LightScroller;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003677")]
[Obfuscation(Exclude = true)]
public sealed class AchievementsScreen : UIElement
{
    [Token(Token = "0x2003678")]
    private enum EAchievementListItemType
    {
        [Token(Token = "0x4011711")]
        Achievement,

        [Token(Token = "0x4011712")]
        HiddenAchievements,
    }

    [Token(Token = "0x2003679")]
    private abstract class AchievementListItem
    {
        [Token(Token = "0x4011713")]
        [FieldOffset(Offset = "0x10")]
        public readonly EAchievementListItemType ItemType;

        [Token(Token = "0x6014DE4")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        protected AchievementListItem(EAchievementListItemType itemType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DE4 token=0x6014DE4 RVA=0x6C2010");
        }
    }

    [Token(Token = "0x200367A")]
    private sealed class AchievementEntryListItem : AchievementListItem
    {
        [Token(Token = "0x4011714")]
        [FieldOffset(Offset = "0x18")]
        public readonly Achievement Achievement;

        [Token(Token = "0x6014DE5")]
        [Address(RVA = "0x1429EB0", Offset = "0x14288B0", VA = "0x181429EB0")]
        public AchievementEntryListItem(Achievement achievement)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DE5 token=0x6014DE5 RVA=0x1429EB0");
        }
    }

    [Token(Token = "0x200367B")]
    private sealed class HiddenAchievementsListItem : AchievementListItem
    {
        [Token(Token = "0x4011715")]
        [FieldOffset(Offset = "0x18")]
        public readonly int HiddenAchievementsCount;

        [Token(Token = "0x6014DE6")]
        [Address(RVA = "0x1429F10", Offset = "0x1428910", VA = "0x181429F10")]
        public HiddenAchievementsListItem(int hiddenAchievementsCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DE6 token=0x6014DE6 RVA=0x1429F10");
        }
    }

    [Token(Token = "0x200367C")]
    public sealed class AchievementsTabController : UIElementTabController<AchievementsScreen>
    {
        [Token(Token = "0x4011716")]
        [FieldOffset(Offset = "0x18")]
        private readonly AchievementsController _achievementsController;

        [Token(Token = "0x4011717")]
        [FieldOffset(Offset = "0x20")]
        private readonly IEftSession _session;

        [Token(Token = "0x4011718")]
        [FieldOffset(Offset = "0x28")]
        private readonly Profile _profile;

        [Token(Token = "0x4011719")]
        [FieldOffset(Offset = "0x30")]
        [CanBeNull]
        private readonly InventoryController _inventoryController;

        [Token(Token = "0x401171A")]
        [FieldOffset(Offset = "0x38")]
        private readonly bool _isInMatching;

        [Token(Token = "0x6014DE7")]
        [Address(RVA = "0x1429F20", Offset = "0x1428920", VA = "0x181429F20")]
        public AchievementsTabController(
            Profile profile,
            AchievementsScreen achievementsScreen,
            AchievementsController achievementsController,
            InventoryController inventoryController,
            bool isInMatching,
            IEftSession session
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DE7 token=0x6014DE7 RVA=0x1429F20");
        }

        [Token(Token = "0x6014DE8")]
        [Address(RVA = "0x142A120", Offset = "0x1428B20", VA = "0x18142A120", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DE8 token=0x6014DE8 RVA=0x142A120");
        }
    }

    [Serializable]
    [Token(Token = "0x200367D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401171B")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401171C")]
        [FieldOffset(Offset = "0x8")]
        public static LightScroller.LightScrollerDataTypeGetter<AchievementListItem, Enum> _003C_003E9__23_0;

        [Token(Token = "0x401171D")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Achievement, float> _003C_003E9__24_0;

        [Token(Token = "0x401171E")]
        [FieldOffset(Offset = "0x18")]
        public static Func<Achievement, bool> _003C_003E9__24_1;

        [Token(Token = "0x401171F")]
        [FieldOffset(Offset = "0x20")]
        public static Func<Achievement, DateTime> _003C_003E9__24_2;

        [Token(Token = "0x4011720")]
        [FieldOffset(Offset = "0x28")]
        public static Func<Achievement, int> _003C_003E9__24_3;

        [Token(Token = "0x4011721")]
        [FieldOffset(Offset = "0x30")]
        public static Func<Achievement, bool> _003C_003E9__28_0;

        [Token(Token = "0x4011722")]
        [FieldOffset(Offset = "0x38")]
        public static Func<Achievement, bool> _003C_003E9__28_1;

        [Token(Token = "0x4011723")]
        [FieldOffset(Offset = "0x40")]
        public static Func<Achievement, bool> _003C_003E9__28_2;

        [Token(Token = "0x4011724")]
        [FieldOffset(Offset = "0x48")]
        public static Func<Achievement, bool> _003C_003E9__28_3;

        [Token(Token = "0x4011725")]
        [FieldOffset(Offset = "0x50")]
        public static Func<Achievement, bool> _003C_003E9__28_4;

        [Token(Token = "0x6014DE9")]
        [Address(RVA = "0x142A170", Offset = "0x1428B70", VA = "0x18142A170")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DE9 token=0x6014DE9 RVA=0x142A170");
        }

        [Token(Token = "0x6014DEA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DEA token=0x6014DEA RVA=0x6C2000");
        }

        [Token(Token = "0x6014DEB")]
        [Address(RVA = "0x142A210", Offset = "0x1428C10", VA = "0x18142A210")]
        internal Enum _003CShowAchievements_003Eb__23_0(AchievementListItem listItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DEB token=0x6014DEB RVA=0x142A210");
        }

        [Token(Token = "0x6014DEC")]
        [Address(RVA = "0x142A270", Offset = "0x1428C70", VA = "0x18142A270")]
        internal float _003CGetSortedAchievements_003Eb__24_0(Achievement a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DEC token=0x6014DEC RVA=0x142A270");
        }

        [Token(Token = "0x6014DED")]
        [Address(RVA = "0x142A2A0", Offset = "0x1428CA0", VA = "0x18142A2A0")]
        internal bool _003CGetSortedAchievements_003Eb__24_1(Achievement a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DED token=0x6014DED RVA=0x142A2A0");
        }

        [Token(Token = "0x6014DEE")]
        [Address(RVA = "0x142A2D0", Offset = "0x1428CD0", VA = "0x18142A2D0")]
        internal DateTime _003CGetSortedAchievements_003Eb__24_2(Achievement a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DEE token=0x6014DEE RVA=0x142A2D0");
        }

        [Token(Token = "0x6014DEF")]
        [Address(RVA = "0x142A350", Offset = "0x1428D50", VA = "0x18142A350")]
        internal int _003CGetSortedAchievements_003Eb__24_3(Achievement a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DEF token=0x6014DEF RVA=0x142A350");
        }

        [Token(Token = "0x6014DF0")]
        [Address(RVA = "0x142A2A0", Offset = "0x1428CA0", VA = "0x18142A2A0")]
        internal bool _003CSetupOverallPanel_003Eb__28_0(Achievement a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DF0 token=0x6014DF0 RVA=0x142A2A0");
        }

        [Token(Token = "0x6014DF1")]
        [Address(RVA = "0x142A370", Offset = "0x1428D70", VA = "0x18142A370")]
        internal bool _003CSetupOverallPanel_003Eb__28_1(Achievement a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DF1 token=0x6014DF1 RVA=0x142A370");
        }

        [Token(Token = "0x6014DF2")]
        [Address(RVA = "0x142A3B0", Offset = "0x1428DB0", VA = "0x18142A3B0")]
        internal bool _003CSetupOverallPanel_003Eb__28_2(Achievement a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DF2 token=0x6014DF2 RVA=0x142A3B0");
        }

        [Token(Token = "0x6014DF3")]
        [Address(RVA = "0x142A3F0", Offset = "0x1428DF0", VA = "0x18142A3F0")]
        internal bool _003CSetupOverallPanel_003Eb__28_3(Achievement a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DF3 token=0x6014DF3 RVA=0x142A3F0");
        }

        [Token(Token = "0x6014DF4")]
        [Address(RVA = "0x142A430", Offset = "0x1428E30", VA = "0x18142A430")]
        internal bool _003CSetupOverallPanel_003Eb__28_4(Achievement a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DF4 token=0x6014DF4 RVA=0x142A430");
        }
    }

    [Token(Token = "0x200367E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x4011726")]
        [FieldOffset(Offset = "0x10")]
        public AchievementsScreen _003C_003E4__this;

        [Token(Token = "0x4011727")]
        [FieldOffset(Offset = "0x18")]
        public NotesTaskDescriptionShort description;

        [Token(Token = "0x6014DF5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DF5 token=0x6014DF5 RVA=0x6C2000");
        }

        [Token(Token = "0x6014DF6")]
        [Address(RVA = "0x142A470", Offset = "0x1428E70", VA = "0x18142A470")]
        internal void _003CShowAchievements_003Eb__1(AchievementListItem listItem, UIElement view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DF6 token=0x6014DF6 RVA=0x142A470");
        }
    }

    [Token(Token = "0x40116FF")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private LocalizedText _overallLabelText;

    [Token(Token = "0x4011700")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _currentProgressValueText;

    [Token(Token = "0x4011701")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _progressBar;

    [Token(Token = "0x4011702")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TMP_Text _commonAchievementsCountText;

    [Token(Token = "0x4011703")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TMP_Text _rareAchievementsCountText;

    [Token(Token = "0x4011704")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TMP_Text _legendaryAchievementsCountText;

    [Token(Token = "0x4011705")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TMP_Text _seasonalAchievementsCountText;

    [Token(Token = "0x4011706")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private AchievementView _achievementViewTemplate;

    [Token(Token = "0x4011707")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private HiddenAchievementsSummaryView _hiddenAchievementsViewTemplate;

    [Token(Token = "0x4011708")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _taskDescriptionTemplate;

    [Token(Token = "0x4011709")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _taskDescription;

    [Token(Token = "0x401170A")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private LightScroller _scroller;

    [Token(Token = "0x401170B")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private AchievementsSortPanel _achievementsSortPanel;

    [Token(Token = "0x401170C")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private CanvasGroup _allPlayersPercentCanvasGroup;

    [Token(Token = "0x401170D")]
    [FieldOffset(Offset = "0xE0")]
    private AchievementsController _achievementsController;

    [Token(Token = "0x401170E")]
    [FieldOffset(Offset = "0xE8")]
    private IEftSession _session;

    [Token(Token = "0x401170F")]
    [FieldOffset(Offset = "0xF0")]
    public InventoryPlayerModelWithStatsWindow PlayerModelWithStatsWindow;

    [Token(Token = "0x6014DDA")]
    [Address(RVA = "0x1427D50", Offset = "0x1426750", VA = "0x181427D50")]
    private void Show(
        Profile profile,
        AchievementsController achievementsController,
        InventoryController inventoryController,
        bool isInMatching,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DDA token=0x6014DDA RVA=0x1427D50");
    }

    [Token(Token = "0x6014DDB")]
    [Address(RVA = "0x1428020", Offset = "0x1426A20", VA = "0x181428020")]
    private void ShowAchievements(EAchievementsSortType sortType, bool sortAscend)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DDB token=0x6014DDB RVA=0x1428020");
    }

    [Token(Token = "0x6014DDC")]
    [Address(RVA = "0x1428400", Offset = "0x1426E00", VA = "0x181428400")]
    private List<Achievement> GetSortedAchievements(EAchievementsSortType sortType, bool sortAscend)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DDC token=0x6014DDC RVA=0x1428400");
    }

    [Token(Token = "0x6014DDD")]
    [Address(RVA = "0x1428AC0", Offset = "0x14274C0", VA = "0x181428AC0")]
    private static BindableList<AchievementListItem> BuildAchievementListItems(List<Achievement> achievements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DDD token=0x6014DDD RVA=0x1428AC0");
    }

    [Token(Token = "0x6014DDE")]
    [Address(RVA = "0x1428D00", Offset = "0x1427700", VA = "0x181428D00")]
    private UIElement GetAchievementListItemView(AchievementListItem listItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DDE token=0x6014DDE RVA=0x1428D00");
    }

    [Token(Token = "0x6014DDF")]
    [Address(RVA = "0x1428DD0", Offset = "0x14277D0", VA = "0x181428DD0")]
    private void ShowAchievementListItem(AchievementListItem listItem, UIElement view, NotesTaskDescriptionShort description)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DDF token=0x6014DDF RVA=0x1428DD0");
    }

    [Token(Token = "0x6014DE0")]
    [Address(RVA = "0x14291C0", Offset = "0x1427BC0", VA = "0x1814291C0")]
    private void SetupOverallPanel(List<Achievement> achievements)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DE0 token=0x6014DE0 RVA=0x14291C0");
    }

    [Token(Token = "0x6014DE1")]
    [Address(RVA = "0x1429DA0", Offset = "0x14287A0", VA = "0x181429DA0")]
    public void Sort(EAchievementsSortType sortType, bool sortDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DE1 token=0x6014DE1 RVA=0x1429DA0");
    }

    [Token(Token = "0x6014DE2")]
    [Address(RVA = "0x1429DB0", Offset = "0x14287B0", VA = "0x181429DB0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DE2 token=0x6014DE2 RVA=0x1429DB0");
    }

    [Token(Token = "0x6014DE3")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public AchievementsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DE3 token=0x6014DE3 RVA=0xBD6320");
    }
}
