// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.SessionEnd;

[Token(Token = "0x2003DA7")]
public sealed class SessionResultStatistics : EftScreen<SessionResultStatistics.SessionStatisticsScreenController, SessionResultStatistics>
{
    [Token(Token = "0x2003DA8")]
    public sealed class SessionStatisticsScreenController
        : EftSequenceScreenController<SessionStatisticsScreenController, SessionResultStatistics>
    {
        [Token(Token = "0x4013E7C")]
        [FieldOffset(Offset = "0x60")]
        public readonly Profile Profile;

        [Token(Token = "0x4013E7D")]
        [FieldOffset(Offset = "0x68")]
        public readonly LocationSettings.Location Location;

        [Token(Token = "0x4013E7E")]
        [FieldOffset(Offset = "0x70")]
        public readonly IEftSession Session;

        [Token(Token = "0x17003B35")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x60176D3")]
            [Address(RVA = "0xF37C80", Offset = "0xF36680", VA = "0x180F37C80", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176D3 token=0x60176D3 RVA=0xF37C80"); }
        }

        [Token(Token = "0x17003B36")]
        protected override bool MainEnvironment
        {
            [Token(Token = "0x60176D4")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "40")]
            get
            {
                // Reimplemented token=0x060176D4 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17003B37")]
        public override bool KeyScreen
        {
            [Token(Token = "0x60176D5")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x060176D5 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003B38")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x60176D6")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176D6 token=0x60176D6 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003B39")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x60176D7")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176D7 token=0x60176D7 RVA=0x90B070"); }
        }

        [Token(Token = "0x60176D8")]
        [Address(RVA = "0x17C7E10", Offset = "0x17C6810", VA = "0x1817C7E10")]
        public SessionStatisticsScreenController(Profile profile, LocationSettings.Location location, IEftSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176D8 token=0x60176D8 RVA=0x17C7E10");
        }
    }

    [Token(Token = "0x2003DA9")]
    public sealed class StatGroup
    {
        [Token(Token = "0x4013E7F")]
        [FieldOffset(Offset = "0x10")]
        public readonly List<ProfileStats.StatInfo> StatItems;

        [Token(Token = "0x4013E80")]
        [FieldOffset(Offset = "0x18")]
        public string Caption;

        [Token(Token = "0x4013E81")]
        [FieldOffset(Offset = "0x20")]
        public Sprite Icon;

        [Token(Token = "0x4013E82")]
        [FieldOffset(Offset = "0x28")]
        public StatisticsSpawn.EStatGroupLayoutType LayoutType;

        [Token(Token = "0x60176D9")]
        [Address(RVA = "0x17C7F60", Offset = "0x17C6960", VA = "0x1817C7F60")]
        public StatGroup()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176D9 token=0x60176D9 RVA=0x17C7F60");
        }
    }

    [Token(Token = "0x4013E76")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DefaultUIButton _nextButton;

    [Token(Token = "0x4013E77")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4013E78")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private StatisticsSpawn _statsSpawn;

    [Token(Token = "0x4013E79")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CustomTextMeshProUGUI _locationName;

    [Token(Token = "0x4013E7A")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Image _locationImage;

    [Token(Token = "0x4013E7B")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Sprite _defaultLocationImage;

    [Token(Token = "0x60176CB")]
    [Address(RVA = "0x17C7730", Offset = "0x17C6130", VA = "0x1817C7730")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176CB token=0x60176CB RVA=0x17C7730");
    }

    [Token(Token = "0x60176CC")]
    [Address(RVA = "0x17C7840", Offset = "0x17C6240", VA = "0x1817C7840", Slot = "25")]
    public override void Show(SessionStatisticsScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176CC token=0x60176CC RVA=0x17C7840");
    }

    [Token(Token = "0x60176CD")]
    [Address(RVA = "0x17C7870", Offset = "0x17C6270", VA = "0x1817C7870")]
    private void Show(Profile profile, LocationSettings.Location location, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176CD token=0x60176CD RVA=0x17C7870");
    }

    [Token(Token = "0x60176CE")]
    [Address(RVA = "0x17C7B40", Offset = "0x17C6540", VA = "0x1817C7B40", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176CE token=0x60176CE RVA=0x17C7B40");
    }

    [Token(Token = "0x60176CF")]
    [Address(RVA = "0x17C7C60", Offset = "0x17C6660", VA = "0x1817C7C60", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176CF token=0x60176CF RVA=0x17C7C60");
    }

    [Token(Token = "0x60176D0")]
    [Address(RVA = "0x17C7CD0", Offset = "0x17C66D0", VA = "0x1817C7CD0")]
    public SessionResultStatistics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176D0 token=0x60176D0 RVA=0x17C7CD0");
    }

    [Token(Token = "0x60176D1")]
    [Address(RVA = "0x17C7D10", Offset = "0x17C6710", VA = "0x1817C7D10")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176D1 token=0x60176D1 RVA=0x17C7D10");
    }

    [Token(Token = "0x60176D2")]
    [Address(RVA = "0x17C7D60", Offset = "0x17C6760", VA = "0x1817C7D60")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__8_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176D2 token=0x60176D2 RVA=0x17C7D60");
    }
}
