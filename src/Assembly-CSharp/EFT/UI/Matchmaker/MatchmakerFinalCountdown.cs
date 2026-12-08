// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E8D")]
public sealed class MatchmakerFinalCountdown : EftScreen<MatchmakerFinalCountdown.FinalCountdownScreenController, MatchmakerFinalCountdown>
{
    [Token(Token = "0x2003E8E")]
    public sealed class FinalCountdownScreenController
        : EftScreenManager.EftScreenController<FinalCountdownScreenController, MatchmakerFinalCountdown>
    {
        [Token(Token = "0x40143B7")]
        [FieldOffset(Offset = "0x58")]
        public readonly Profile ActiveProfile;

        [Token(Token = "0x40143B8")]
        [FieldOffset(Offset = "0x60")]
        public readonly DateTime GameStartTime;

        [Token(Token = "0x17003C10")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6017CE1")]
            [Address(RVA = "0xF1C390", Offset = "0xF1AD90", VA = "0x180F1C390", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CE1 token=0x6017CE1 RVA=0xF1C390"); }
        }

        [Token(Token = "0x17003C11")]
        public override bool KeyScreen
        {
            [Token(Token = "0x6017CE2")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x06017CE2 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003C12")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6017CE3")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CE3 token=0x6017CE3 RVA=0x90B070"); }
        }

        [Token(Token = "0x6017CE4")]
        [Address(RVA = "0x1824AB0", Offset = "0x18234B0", VA = "0x181824AB0")]
        public FinalCountdownScreenController(Profile activeProfile, DateTime gameStartTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CE4 token=0x6017CE4 RVA=0x1824AB0");
        }
    }

    [Token(Token = "0x40143B4")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TextMeshProUGUI _time;

    [Token(Token = "0x40143B5")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private PlayerNamePanel _namePanel;

    [Token(Token = "0x40143B6")]
    [FieldOffset(Offset = "0xB0")]
    private DateTime _gameStartTime;

    [Token(Token = "0x6017CDC")]
    [Address(RVA = "0x18246B0", Offset = "0x18230B0", VA = "0x1818246B0", Slot = "25")]
    public override void Show(FinalCountdownScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CDC token=0x6017CDC RVA=0x18246B0");
    }

    [Token(Token = "0x6017CDD")]
    [Address(RVA = "0x1824720", Offset = "0x1823120", VA = "0x181824720")]
    private void Show(Profile activeProfile, DateTime gameStartTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CDD token=0x6017CDD RVA=0x1824720");
    }

    [Token(Token = "0x6017CDE")]
    [Address(RVA = "0x1824780", Offset = "0x1823180", VA = "0x181824780")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CDE token=0x6017CDE RVA=0x1824780");
    }

    [Token(Token = "0x6017CDF")]
    [Address(RVA = "0x1824A20", Offset = "0x1823420", VA = "0x181824A20", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CDF token=0x6017CDF RVA=0x1824A20");
    }

    [Token(Token = "0x6017CE0")]
    [Address(RVA = "0x1824A70", Offset = "0x1823470", VA = "0x181824A70")]
    public MatchmakerFinalCountdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CE0 token=0x6017CE0 RVA=0x1824A70");
    }
}
