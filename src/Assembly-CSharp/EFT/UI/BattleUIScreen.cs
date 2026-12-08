// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Ballistics;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Gestures;
using EFT.UI.Screens;
using EFT.UI.Settings;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20036E4")]
public abstract class BattleUIScreen<TController, TScreenType>
    : BaseScreen<TController, BattleUIScreen<TController, TScreenType>, TScreenType>
    where TController : ScreenManager<TScreenType>.ScreenController<TController, BattleUIScreen<TController, TScreenType>>,
        IBattleUIScreenController
    where TScreenType : struct, Enum
{
    [Serializable]
    [Token(Token = "0x20036E5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011947")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011948")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action<EVoipControllerStatus> _003C_003E9__31_0;

        [Token(Token = "0x6015056")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015056 token=0x6015056 RVA=unavailable");
        }

        [Token(Token = "0x6015057")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015057 token=0x6015057 RVA=unavailable");
        }

        [Token(Token = "0x6015058")]
        internal void _003CSubscribeOnPlayer_003Eb__31_0(EVoipControllerStatus status)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015058 token=0x6015058 RVA=unavailable");
        }
    }

    [Token(Token = "0x20036E6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x4011949")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IPlayerVoipController voipController;

        [Token(Token = "0x401194A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BattleUIScreen<TController, TScreenType> _003C_003E4__this;

        [Token(Token = "0x6015059")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015059 token=0x6015059 RVA=unavailable");
        }

        [Token(Token = "0x601505A")]
        internal void _003CSubscribeOnPlayer_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601505A token=0x601505A RVA=unavailable");
        }

        [Token(Token = "0x601505B")]
        internal void _003CSubscribeOnPlayer_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601505B token=0x601505B RVA=unavailable");
        }

        [Token(Token = "0x601505C")]
        internal void _003CSubscribeOnPlayer_003Eg__PoseLevelChangeHandler_007C3(float _, int __)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601505C token=0x601505C RVA=unavailable");
        }

        [Token(Token = "0x601505D")]
        internal void _003CSubscribeOnPlayer_003Eg__SpeedChangeHandler_007C4(float _, float __, int ___)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601505D token=0x601505D RVA=unavailable");
        }

        [Token(Token = "0x601505E")]
        internal void _003CSubscribeOnPlayer_003Eg__MaxSpeedChangeHandler_007C5(float _, float __, float ___, int ____)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601505E token=0x601505E RVA=unavailable");
        }

        [Token(Token = "0x601505F")]
        internal void _003CSubscribeOnPlayer_003Eg__DamageHandler_007C6(EBodyPart _, float __, DamageInfo ___)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601505F token=0x601505F RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20036E7")]
    [CompilerGenerated]
    private struct _003CProcessMalfunctionExamined_003Ed__46 : IAsyncStateMachine
    {
        [Token(Token = "0x401194B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401194C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401194D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int delayInMilliseconds;

        [Token(Token = "0x401194E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BattleUIScreen<TController, TScreenType> _003C_003E4__this;

        [Token(Token = "0x401194F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015060")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015060 token=0x6015060 RVA=unavailable");
        }

        [Token(Token = "0x6015061")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015061 token=0x6015061 RVA=unavailable");
        }
    }

    [Token(Token = "0x4011938")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    public AmmoSelector AmmoSelector;

    [Token(Token = "0x4011939")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private CharacterHealthPanel _characterHealthPanel;

    [Token(Token = "0x401193A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private BattleStancePanel _battleStancePanel;

    [Token(Token = "0x401193B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private GesturesQuickPanel _gesturesPanel;

    [Token(Token = "0x401193C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private InventoryScreenQuickAccessPanel _quickAccessPanel;

    [Token(Token = "0x401193D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private ActionPanel _actionPanel;

    [Token(Token = "0x401193E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private AmmoCountPanel _ammoCountPanel;

    [Token(Token = "0x401193F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private AzimuthPanel _azimuthPanel;

    [Token(Token = "0x4011940")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private AnimatedTextPanel _opticCratePanel;

    [Token(Token = "0x4011941")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private AnimatedTextPanel _tacticalInteractionPanel;

    [Token(Token = "0x4011942")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private LocationTimeUIPanel _locationTimePanel;

    [Token(Token = "0x4011943")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TutorialHintView _tutorialHintView;

    [Token(Token = "0x4011944")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _sprintDisplayBattleStance;

    [Token(Token = "0x4011945")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private Player _player;

    [Token(Token = "0x4011946")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private TController _controller;

    [Token(Token = "0x17003700")]
    public InventoryScreenQuickAccessPanel QuickAccessPanel
    {
        [Token(Token = "0x601502C")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601502C token=0x601502C RVA=unavailable"); }
    }

    [Token(Token = "0x17003701")]
    public ActionPanel ActionPanel
    {
        [Token(Token = "0x601502D")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601502D token=0x601502D RVA=unavailable"); }
    }

    [Token(Token = "0x17003702")]
    public GesturesQuickPanel GesturesQuickPanel
    {
        [Token(Token = "0x601502E")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601502E token=0x601502E RVA=unavailable"); }
    }

    [Token(Token = "0x17003703")]
    public LocationTimeUIPanel LocationTimePanel
    {
        [Token(Token = "0x601502F")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601502F token=0x601502F RVA=unavailable"); }
    }

    [Token(Token = "0x17003704")]
    private EVisibilityMode QuickSlotsVisibility
    {
        [Token(Token = "0x6015030")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015030 token=0x6015030 RVA=unavailable"); }
    }

    [Token(Token = "0x17003705")]
    private EVisibilityMode StaminaVisibility
    {
        [Token(Token = "0x6015031")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015031 token=0x6015031 RVA=unavailable"); }
    }

    [Token(Token = "0x17003706")]
    private EVisibilityMode HealthVisibility
    {
        [Token(Token = "0x6015032")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015032 token=0x6015032 RVA=unavailable"); }
    }

    [Token(Token = "0x6015033")]
    public override void Show(TController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015033 token=0x6015033 RVA=unavailable");
    }

    [Token(Token = "0x6015034")]
    private void Show(GamePlayerOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015034 token=0x6015034 RVA=unavailable");
    }

    [Token(Token = "0x6015035")]
    private void SubscribeOnPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015035 token=0x6015035 RVA=unavailable");
    }

    [Token(Token = "0x6015036")]
    private void EffectRemovedHandler(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015036 token=0x6015036 RVA=unavailable");
    }

    [Token(Token = "0x6015037")]
    public void ShowAmmoCountZeroingPanel(string message, [Optional] string details)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015037 token=0x6015037 RVA=unavailable");
    }

    [Token(Token = "0x6015038")]
    public void ShowFireMode(Weapon.EFireMode fireMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015038 token=0x6015038 RVA=unavailable");
    }

    [Token(Token = "0x6015039")]
    public void ShowAmmoDetails(int ammoCount, int maxAmmoCount, int mastering, string details, bool foldingMechanimWeapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015039 token=0x6015039 RVA=unavailable");
    }

    [Token(Token = "0x601503A")]
    public void ShowAzimuth(Func<int> valueGetter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601503A token=0x601503A RVA=unavailable");
    }

    [Token(Token = "0x601503B")]
    public void HideAzimuth()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601503B token=0x601503B RVA=unavailable");
    }

    [Token(Token = "0x601503C")]
    public void ShowRaidTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601503C token=0x601503C RVA=unavailable");
    }

    [Token(Token = "0x601503D")]
    private void HideRaidTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601503D token=0x601503D RVA=unavailable");
    }

    [Token(Token = "0x601503E")]
    private void SightChanged(SightComponent sightComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601503E token=0x601503E RVA=unavailable");
    }

    [Token(Token = "0x601503F")]
    private void SmoothSightChanged(SightComponent sightComponent, ESmoothScopeState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601503F token=0x601503F RVA=unavailable");
    }

    [Token(Token = "0x6015040")]
    private void TacticalInteractionChanged(bool isPressed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015040 token=0x6015040 RVA=unavailable");
    }

    [Token(Token = "0x6015041")]
    private void PlayerOnStartQuickdrawPistol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015041 token=0x6015041 RVA=unavailable");
    }

    [Token(Token = "0x6015042")]
    private void PullUpHealthPanelIfEffectIsImportant(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015042 token=0x6015042 RVA=unavailable");
    }

    [Token(Token = "0x6015043")]
    private void MalfunctionExamined(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015043 token=0x6015043 RVA=unavailable");
    }

    [Token(Token = "0x6015044")]
    [AsyncStateMachine(typeof(BattleUIScreen<,>._003CProcessMalfunctionExamined_003Ed__46))]
    private Task ProcessMalfunctionExamined(int delayInMilliseconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015044 token=0x6015044 RVA=unavailable");
    }

    [Token(Token = "0x6015045")]
    private void RefreshBoundSlotsView(IHandsController handsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015045 token=0x6015045 RVA=unavailable");
    }

    [Token(Token = "0x6015046")]
    private void PullUpQuickSlots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015046 token=0x6015046 RVA=unavailable");
    }

    [Token(Token = "0x6015047")]
    private void PullUpHealth()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015047 token=0x6015047 RVA=unavailable");
    }

    [Token(Token = "0x6015048")]
    private void DecideHealthVisibility(bool initialVisibility)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015048 token=0x6015048 RVA=unavailable");
    }

    [Token(Token = "0x6015049")]
    private void PullUpBattleStancePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015049 token=0x6015049 RVA=unavailable");
    }

    [Token(Token = "0x601504A")]
    private void PullUpBattleStancePanelBySprint(bool sprinting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601504A token=0x601504A RVA=unavailable");
    }

    [Token(Token = "0x601504B")]
    private void SetBattleStancePanelVisibility(bool noAutoHide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601504B token=0x601504B RVA=unavailable");
    }

    [Token(Token = "0x601504C")]
    private void ShowTutorialHintHandler(TutorialHintData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601504C token=0x601504C RVA=unavailable");
    }

    [Token(Token = "0x601504D")]
    private void CloseTutorialHint([Optional] [CanBeNull] string trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601504D token=0x601504D RVA=unavailable");
    }

    [Token(Token = "0x601504E")]
    private void CloseTutorialHint([CanBeNull] string trigger, bool force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601504E token=0x601504E RVA=unavailable");
    }

    [Token(Token = "0x601504F")]
    public void UpdatePanelsVisibility(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601504F token=0x601504F RVA=unavailable");
    }

    [Token(Token = "0x6015050")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015050 token=0x6015050 RVA=unavailable");
    }

    [Token(Token = "0x6015051")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015051 token=0x6015051 RVA=unavailable");
    }

    [Token(Token = "0x6015052")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015052 token=0x6015052 RVA=unavailable");
    }

    [Token(Token = "0x6015053")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015053 token=0x6015053 RVA=unavailable");
    }

    [Token(Token = "0x6015054")]
    protected BattleUIScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015054 token=0x6015054 RVA=unavailable");
    }

    [Token(Token = "0x6015055")]
    [CompilerGenerated]
    internal static void _003CSubscribeOnPlayer_003Eg__ShowReportedNotification_007C31_7()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015055 token=0x6015055 RVA=unavailable");
    }
}
