// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI.Gestures;
using EFT.UI.Insurance;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20036EF")]
public sealed class EftBattleUIScreen : BattleUIScreen<EftBattleUIScreen.EftBattleUIScreenController, EEftScreenType>
{
    [Token(Token = "0x20036F0")]
    public abstract class EftBattleUIScreenController
        : EftScreenManager.EftScreenController<EftBattleUIScreenController, BattleUIScreen<EftBattleUIScreenController, EEftScreenType>>,
            IBattleUIScreenController
    {
        [Token(Token = "0x4011973")]
        [FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private readonly GamePlayerOwner Owner__BackingField;

        [Token(Token = "0x4011974")]
        [FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private InsuranceCompany Insurance__BackingField;

        [Token(Token = "0x4011975")]
        [FieldOffset(Offset = "0x68")]
        private Func<int> _azimuthGetter;

        [Token(Token = "0x1700370B")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6015090")]
            [Address(RVA = "0xDBAAC0", Offset = "0xDB94C0", VA = "0x180DBAAC0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015090 token=0x6015090 RVA=0xDBAAC0"); }
        }

        [Token(Token = "0x1700370C")]
        public GamePlayerOwner Owner
        {
            [Token(Token = "0x6015091")]
            [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "51")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015091 nativeRVA=0x722750.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Owner__BackingField;
            }
        }

        [Token(Token = "0x1700370D")]
        public InsuranceCompany Insurance
        {
            [Token(Token = "0x6015092")]
            [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "53")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06015092 nativeRVA=0x7227C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Insurance__BackingField;
            }
            [Token(Token = "0x6015093")]
            [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
            [CompilerGenerated]
            protected set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015093 token=0x6015093 RVA=0x7227D0");
            }
        }

        [Token(Token = "0x1700370E")]
        protected override EStateSwitcher UnrestrictedFrameRate
        {
            [Token(Token = "0x6015094")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015094 token=0x6015094 RVA=0xB5B000"); }
        }

        [Token(Token = "0x1700370F")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6015095")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015095 token=0x6015095 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003710")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6015096")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015096 token=0x6015096 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003711")]
        protected override EStateSwitcher IgnorePlayerInput
        {
            [Token(Token = "0x6015097")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "45")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015097 token=0x6015097 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003712")]
        protected override EStateSwitcher ShowEnvironment
        {
            [Token(Token = "0x6015098")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "47")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015098 token=0x6015098 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003713")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x6015099")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "48")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015099 token=0x6015099 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003714")]
        protected override EStateSwitcher ShowEnvironmentCamera
        {
            [Token(Token = "0x601509A")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "49")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601509A token=0x601509A RVA=0x90B070"); }
        }

        [Token(Token = "0x17003715")]
        protected override EStateSwitcher CameraBlur
        {
            [Token(Token = "0x601509B")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "46")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601509B token=0x601509B RVA=0x90B070"); }
        }

        [Token(Token = "0x17003716")]
        public virtual bool AllowQuickPanel
        {
            [Token(Token = "0x601509C")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "74")]
            get
            {
                // Reimplemented token=0x0601509C nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003717")]
        public virtual bool AllowHealthPanel
        {
            [Token(Token = "0x601509D")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "75")]
            get
            {
                // Reimplemented token=0x0601509D nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003718")]
        public virtual bool AllowStancePanel
        {
            [Token(Token = "0x601509E")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "76")]
            get
            {
                // Reimplemented token=0x0601509E nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003719")]
        public bool AzimuthActive
        {
            [Token(Token = "0x601509F")]
            [Address(RVA = "0x145FDE0", Offset = "0x145E7E0", VA = "0x18145FDE0", Slot = "54")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601509F token=0x601509F RVA=0x145FDE0"); }
        }

        [Token(Token = "0x1700371A")]
        public bool AmmoSelectorAvailable
        {
            [Token(Token = "0x60150A2")]
            [Address(RVA = "0x145FDF0", Offset = "0x145E7F0", VA = "0x18145FDF0", Slot = "65")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150A2 token=0x60150A2 RVA=0x145FDF0"); }
        }

        [Token(Token = "0x1700371B")]
        public GesturesQuickPanel GesturesQuickPanel
        {
            [Token(Token = "0x60150A3")]
            [Address(RVA = "0x145FE30", Offset = "0x145E830", VA = "0x18145FE30", Slot = "52")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150A3 token=0x60150A3 RVA=0x145FE30"); }
        }

        [Token(Token = "0x60150A0")]
        public abstract void SubscribeOnMalfunctions(Action<Weapon> func);

        [Token(Token = "0x60150A1")]
        public abstract void UnsubscribeFromMalfunctions(Action<Weapon> func);

        [Token(Token = "0x60150A4")]
        [Address(RVA = "0x145FE80", Offset = "0x145E880", VA = "0x18145FE80")]
        protected EftBattleUIScreenController(GamePlayerOwner owner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150A4 token=0x60150A4 RVA=0x145FE80");
        }

        [Token(Token = "0x60150A5")]
        [Address(RVA = "0x145FF90", Offset = "0x145E990", VA = "0x18145FF90", Slot = "59")]
        public void ShowAmmoDetails(int ammoCount, int maxAmmoCount, int mastering, string details, bool foldingMechanimWeapon)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150A5 token=0x60150A5 RVA=0x145FF90");
        }

        [Token(Token = "0x60150A6")]
        [Address(RVA = "0x14600D0", Offset = "0x145EAD0", VA = "0x1814600D0", Slot = "60")]
        public void ShowFireMode(Weapon.EFireMode fireMode)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150A6 token=0x60150A6 RVA=0x14600D0");
        }

        [Token(Token = "0x60150A7")]
        [Address(RVA = "0x1460180", Offset = "0x145EB80", VA = "0x181460180", Slot = "61")]
        public void ShowAmmoCountZeroingPanel(string message)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150A7 token=0x60150A7 RVA=0x1460180");
        }

        [Token(Token = "0x60150A8")]
        [Address(RVA = "0x1460230", Offset = "0x145EC30", VA = "0x181460230", Slot = "57")]
        public void ShowAzimuthPanel(Func<int> valueGetter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150A8 token=0x60150A8 RVA=0x1460230");
        }

        [Token(Token = "0x60150A9")]
        [Address(RVA = "0x1460300", Offset = "0x145ED00", VA = "0x181460300", Slot = "58")]
        public void HideAzimuthPanel()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150A9 token=0x60150A9 RVA=0x1460300");
        }

        [Token(Token = "0x60150AA")]
        [Address(RVA = "0x14603B0", Offset = "0x145EDB0", VA = "0x1814603B0", Slot = "73")]
        public void ShowRaidTime()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150AA token=0x60150AA RVA=0x14603B0");
        }

        [Token(Token = "0x60150AB")]
        [Address(RVA = "0x1460410", Offset = "0x145EE10", VA = "0x181460410", Slot = "35")]
        protected override bool ShowScreenAsPrevious()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150AB token=0x60150AB RVA=0x1460410");
        }
    }

    [Token(Token = "0x20036F1")]
    public sealed class RaidBattleUIScreenController : EftBattleUIScreenController
    {
        [Token(Token = "0x4011976")]
        [FieldOffset(Offset = "0x70")]
        private GameDateTime _dateTime;

        [Token(Token = "0x4011977")]
        [FieldOffset(Offset = "0x78")]
        private LocationSettings.Location _location;

        [Token(Token = "0x4011978")]
        [FieldOffset(Offset = "0x80")]
        private bool _firstShow;

        [Token(Token = "0x1700371C")]
        protected override EShadingStateSwitcher ShadingType
        {
            [Token(Token = "0x60150AC")]
            [Address(RVA = "0xDBF4E0", Offset = "0xDBDEE0", VA = "0x180DBF4E0", Slot = "41")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150AC token=0x60150AC RVA=0xDBF4E0"); }
        }

        [Token(Token = "0x60150AD")]
        [Address(RVA = "0x14604B0", Offset = "0x145EEB0", VA = "0x1814604B0")]
        public RaidBattleUIScreenController(
            GamePlayerOwner owner,
            GameDateTime dateTime,
            LocationSettings.Location location,
            InsuranceCompany insurance
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150AD token=0x60150AD RVA=0x14604B0");
        }

        [Token(Token = "0x60150AE")]
        [Address(RVA = "0x14605E0", Offset = "0x145EFE0", VA = "0x1814605E0", Slot = "36")]
        protected override void ShowAction(BattleUIScreen<EftBattleUIScreenController, EEftScreenType> screen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150AE token=0x60150AE RVA=0x14605E0");
        }

        [Token(Token = "0x60150AF")]
        [Address(RVA = "0x1460930", Offset = "0x145F330", VA = "0x181460930")]
        private void ShowRaidStartInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150AF token=0x60150AF RVA=0x1460930");
        }

        [Token(Token = "0x60150B0")]
        [Address(RVA = "0x1460FD0", Offset = "0x145F9D0", VA = "0x181460FD0")]
        private void ShowPointer(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150B0 token=0x60150B0 RVA=0x1460FD0");
        }

        [Token(Token = "0x60150B1")]
        [Address(RVA = "0x1461050", Offset = "0x145FA50", VA = "0x181461050")]
        private void UpdateQuestPointer(bool haveAnyQuestItem, Vector3 nearestQuestItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150B1 token=0x60150B1 RVA=0x1461050");
        }

        [Token(Token = "0x60150B2")]
        [Address(RVA = "0x1461140", Offset = "0x145FB40", VA = "0x181461140", Slot = "32")]
        protected override void CloseAction(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150B2 token=0x60150B2 RVA=0x1461140");
        }

        [Token(Token = "0x60150B3")]
        [Address(RVA = "0x1461430", Offset = "0x145FE30", VA = "0x181461430", Slot = "77")]
        public override void SubscribeOnMalfunctions(Action<Weapon> func)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150B3 token=0x60150B3 RVA=0x1461430");
        }

        [Token(Token = "0x60150B4")]
        [Address(RVA = "0x1461480", Offset = "0x145FE80", VA = "0x181461480", Slot = "78")]
        public override void UnsubscribeFromMalfunctions(Action<Weapon> func)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150B4 token=0x60150B4 RVA=0x1461480");
        }
    }

    [Token(Token = "0x20036F2")]
    public sealed class HideoutBattleUIScreenController : EftBattleUIScreenController
    {
        [Token(Token = "0x4011979")]
        [FieldOffset(Offset = "0x70")]
        private IBaseScreenController<EEftScreenType> _hideoutScreenController;

        [Token(Token = "0x401197A")]
        [FieldOffset(Offset = "0x78")]
        private readonly HideoutPlayerOwner _hideoutPlayerOwner;

        [Token(Token = "0x401197B")]
        [FieldOffset(Offset = "0x80")]
        private bool _shootingRangeStatus;

        [Token(Token = "0x1700371D")]
        public override bool AllowQuickPanel
        {
            [Token(Token = "0x60150B5")]
            [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50", Slot = "74")]
            get
            {
                // Reimplemented token=0x060150B5 nativeRVA=0xA53B50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._shootingRangeStatus;
            }
        }

        [Token(Token = "0x1700371E")]
        public override bool AllowHealthPanel
        {
            [Token(Token = "0x60150B6")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "75")]
            get
            {
                // Reimplemented token=0x060150B6 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x1700371F")]
        public override bool AllowStancePanel
        {
            [Token(Token = "0x60150B7")]
            [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50", Slot = "76")]
            get
            {
                // Reimplemented token=0x060150B7 nativeRVA=0xA53B50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._shootingRangeStatus;
            }
        }

        [Token(Token = "0x17003720")]
        protected override EShadingStateSwitcher ShadingType
        {
            [Token(Token = "0x60150B8")]
            [Address(RVA = "0xDBAAC0", Offset = "0xDB94C0", VA = "0x180DBAAC0", Slot = "41")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150B8 token=0x60150B8 RVA=0xDBAAC0"); }
        }

        [Token(Token = "0x17003721")]
        public override bool KeyScreen
        {
            [Token(Token = "0x60150BB")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x060150BB nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x60150B9")]
        [Address(RVA = "0x1461710", Offset = "0x1460110", VA = "0x181461710", Slot = "77")]
        public override void SubscribeOnMalfunctions(Action<Weapon> func)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150B9 token=0x60150B9 RVA=0x1461710");
        }

        [Token(Token = "0x60150BA")]
        [Address(RVA = "0x1461750", Offset = "0x1460150", VA = "0x181461750", Slot = "78")]
        public override void UnsubscribeFromMalfunctions(Action<Weapon> func)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150BA token=0x60150BA RVA=0x1461750");
        }

        [Token(Token = "0x60150BC")]
        [Address(RVA = "0x1461790", Offset = "0x1460190", VA = "0x181461790")]
        public HideoutBattleUIScreenController(HideoutPlayerOwner owner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150BC token=0x60150BC RVA=0x1461790");
        }

        [Token(Token = "0x60150BD")]
        [Address(RVA = "0x1461800", Offset = "0x1460200", VA = "0x181461800", Slot = "28")]
        public override void ShowScreen(EScreenState screenState)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150BD token=0x60150BD RVA=0x1461800");
        }

        [Token(Token = "0x60150BE")]
        [Address(RVA = "0x1461900", Offset = "0x1460300", VA = "0x181461900", Slot = "35")]
        protected override bool ShowScreenAsPrevious()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150BE token=0x60150BE RVA=0x1461900");
        }

        [Token(Token = "0x60150BF")]
        [Address(RVA = "0x14619E0", Offset = "0x14603E0", VA = "0x1814619E0", Slot = "36")]
        protected override void ShowAction(BattleUIScreen<EftBattleUIScreenController, EEftScreenType> screen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150BF token=0x60150BF RVA=0x14619E0");
        }

        [Token(Token = "0x60150C0")]
        [Address(RVA = "0x1461A50", Offset = "0x1460450", VA = "0x181461A50", Slot = "37")]
        protected override Task<bool> CloseCurrentScreen(bool forced)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150C0 token=0x60150C0 RVA=0x1461A50");
        }

        [Token(Token = "0x60150C1")]
        [Address(RVA = "0x1461CC0", Offset = "0x14606C0", VA = "0x181461CC0", Slot = "32")]
        protected override void CloseAction(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150C1 token=0x60150C1 RVA=0x1461CC0");
        }

        [Token(Token = "0x60150C2")]
        [Address(RVA = "0x1461DD0", Offset = "0x14607D0", VA = "0x181461DD0")]
        private void OnShootingRangeStatus(bool status)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150C2 token=0x60150C2 RVA=0x1461DD0");
        }

        [Token(Token = "0x60150C3")]
        [Address(RVA = "0x14619E0", Offset = "0x14603E0", VA = "0x1814619E0")]
        private void UpdatePointerVisibility()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150C3 token=0x60150C3 RVA=0x14619E0");
        }

        [Token(Token = "0x60150C4")]
        [Address(RVA = "0x1461EC0", Offset = "0x14608C0", VA = "0x181461EC0")]
        private void Subscribe()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150C4 token=0x60150C4 RVA=0x1461EC0");
        }

        [Token(Token = "0x60150C5")]
        [Address(RVA = "0x1461FA0", Offset = "0x14609A0", VA = "0x181461FA0")]
        private void UnSubscribe()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060150C5 token=0x60150C5 RVA=0x1461FA0");
        }
    }

    [Token(Token = "0x601508F")]
    [Address(RVA = "0x145FDA0", Offset = "0x145E7A0", VA = "0x18145FDA0")]
    public EftBattleUIScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601508F token=0x601508F RVA=0x145FDA0");
    }
}
