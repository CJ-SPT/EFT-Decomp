// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.SessionEnd;

[Token(Token = "0x2003D9A")]
public sealed class SessionResultExperienceCount
    : EftScreen<SessionResultExperienceCount.SessionExperienceScreenController, SessionResultExperienceCount>
{
    [Token(Token = "0x2003D9B")]
    public sealed class SessionExperienceScreenController
        : EftSequenceScreenController<SessionExperienceScreenController, SessionResultExperienceCount>
    {
        [Token(Token = "0x4013E58")]
        [FieldOffset(Offset = "0x60")]
        public readonly Profile Profile;

        [Token(Token = "0x4013E59")]
        [FieldOffset(Offset = "0x68")]
        public readonly bool IsOnline;

        [Token(Token = "0x4013E5A")]
        [FieldOffset(Offset = "0x6C")]
        public readonly ExitStatus ExitStatus;

        [Token(Token = "0x17003B25")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x601769A")]
            [Address(RVA = "0xF1B600", Offset = "0xF1A000", VA = "0x180F1B600", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601769A token=0x601769A RVA=0xF1B600"); }
        }

        [Token(Token = "0x17003B26")]
        protected override bool MainEnvironment
        {
            [Token(Token = "0x601769B")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "40")]
            get
            {
                // Reimplemented token=0x0601769B nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17003B27")]
        public override bool KeyScreen
        {
            [Token(Token = "0x601769C")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x0601769C nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003B28")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x601769D")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601769D token=0x601769D RVA=0x90B070"); }
        }

        [Token(Token = "0x17003B29")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x601769E")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601769E token=0x601769E RVA=0x90B070"); }
        }

        [Token(Token = "0x601769F")]
        [Address(RVA = "0x17C6070", Offset = "0x17C4A70", VA = "0x1817C6070")]
        public SessionExperienceScreenController(Profile profile, bool isOnline, ExitStatus exitStatus)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601769F token=0x601769F RVA=0x17C6070");
        }
    }

    [Serializable]
    [Token(Token = "0x2003D9C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013E5B")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013E5C")]
        [FieldOffset(Offset = "0x8")]
        public static Action<ExperienceSection, ExperienceSectionView> _003C_003E9__20_0;

        [Token(Token = "0x60176A0")]
        [Address(RVA = "0x17C6120", Offset = "0x17C4B20", VA = "0x1817C6120")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176A0 token=0x60176A0 RVA=0x17C6120");
        }

        [Token(Token = "0x60176A1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176A1 token=0x60176A1 RVA=0x6C2000");
        }

        [Token(Token = "0x60176A2")]
        [Address(RVA = "0x17C61C0", Offset = "0x17C4BC0", VA = "0x1817C61C0")]
        internal void _003CShow_003Eb__20_0(ExperienceSection section, ExperienceSectionView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176A2 token=0x60176A2 RVA=0x17C61C0");
        }
    }

    [Token(Token = "0x4013E47")]
    [FieldOffset(Offset = "0x0")]
    private static readonly IReadOnlyDictionary<ExitStatus, Color> _bonusColors;

    [Token(Token = "0x4013E48")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DefaultUIButton _nextButton;

    [Token(Token = "0x4013E49")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4013E4A")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private SessionExperiencePanel _experiencePanel;

    [Token(Token = "0x4013E4B")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CustomTextMeshProUGUI _resultExperience;

    [Token(Token = "0x4013E4C")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _sectionsScroller;

    [Token(Token = "0x4013E4D")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Transform _sectionsContainer;

    [Token(Token = "0x4013E4E")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private ExperienceSectionView _sectionTemplate;

    [Token(Token = "0x4013E4F")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private SpriteMap _bonusGlow;

    [Token(Token = "0x4013E50")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private SpriteMap _bonusIcons;

    [Token(Token = "0x4013E51")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private CustomTextMeshProUGUI _bonusTitle;

    [Token(Token = "0x4013E52")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private CustomTextMeshProUGUI _bonusValue;

    [Token(Token = "0x4013E53")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private PlayerExperienceIcon _expIcon;

    [Token(Token = "0x4013E54")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Image _bonusBack;

    [Token(Token = "0x4013E55")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Image _bonusIcon;

    [Token(Token = "0x4013E56")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Image _bonusHalo;

    [Token(Token = "0x4013E57")]
    [FieldOffset(Offset = "0x118")]
    private ViewList<ExperienceSection, ExperienceSectionView> _list;

    [Token(Token = "0x6017690")]
    [Address(RVA = "0x17C4210", Offset = "0x17C2C10", VA = "0x1817C4210")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017690 token=0x6017690 RVA=0x17C4210");
    }

    [Token(Token = "0x6017691")]
    [Address(RVA = "0x17C4320", Offset = "0x17C2D20", VA = "0x1817C4320", Slot = "25")]
    public override void Show(SessionExperienceScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017691 token=0x6017691 RVA=0x17C4320");
    }

    [Token(Token = "0x6017692")]
    [Address(RVA = "0x17C4350", Offset = "0x17C2D50", VA = "0x1817C4350")]
    private void Show(Profile profile, bool isOnline, ExitStatus exitStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017692 token=0x6017692 RVA=0x17C4350");
    }

    [Token(Token = "0x6017693")]
    [Address(RVA = "0x17C4BD0", Offset = "0x17C35D0", VA = "0x1817C4BD0")]
    private static SessionExperience FormatSessionExperience(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017693 token=0x6017693 RVA=0x17C4BD0");
    }

    [Token(Token = "0x6017694")]
    [Address(RVA = "0x17C57D0", Offset = "0x17C41D0", VA = "0x1817C57D0")]
    private static string BuildExperienceFormula(
        float exitStatusMultiplier,
        float bonusMultiplier,
        float perkMultiplier,
        float gameEditionMultiplier,
        float referralMultiplier,
        int totalExperience
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017694 token=0x6017694 RVA=0x17C57D0");
    }

    [Token(Token = "0x6017695")]
    [Address(RVA = "0x17C5BE0", Offset = "0x17C45E0", VA = "0x1817C5BE0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017695 token=0x6017695 RVA=0x17C5BE0");
    }

    [Token(Token = "0x6017696")]
    [Address(RVA = "0x17C5D00", Offset = "0x17C4700", VA = "0x1817C5D00")]
    public SessionResultExperienceCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017696 token=0x6017696 RVA=0x17C5D00");
    }

    [Token(Token = "0x6017697")]
    [Address(RVA = "0x17C5D40", Offset = "0x17C4740", VA = "0x1817C5D40")]
    static SessionResultExperienceCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017697 token=0x6017697 RVA=0x17C5D40");
    }

    [Token(Token = "0x6017698")]
    [Address(RVA = "0x17C5FC0", Offset = "0x17C49C0", VA = "0x1817C5FC0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__18_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017698 token=0x6017698 RVA=0x17C5FC0");
    }

    [Token(Token = "0x6017699")]
    [Address(RVA = "0x17C6020", Offset = "0x17C4A20", VA = "0x1817C6020")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__18_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017699 token=0x6017699 RVA=0x17C6020");
    }
}
