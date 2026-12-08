// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.GlobalEvents;
using EFT.NextObservedPlayer;
using EFT.UI;
using Il2CppDummyDll;

[Token(Token = "0x200097C")]
public class InRaidSpectatorController : ISpectatorController
{
    [Token(Token = "0x200097D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass40_0
    {
        [Token(Token = "0x40037B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ObservedPlayerView teammate;

        [Token(Token = "0x40037B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public InRaidSpectatorController _003C_003E4__this;

        [Token(Token = "0x60044AB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass40_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044AB token=0x60044AB RVA=0x6C2000");
        }

        [Token(Token = "0x60044AC")]
        [Address(RVA = "0x1D8BB90", Offset = "0x1D8A590", VA = "0x181D8BB90")]
        internal void _003CProcessStartSpectateFromServer_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044AC token=0x60044AC RVA=0x1D8BB90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200097E")]
    [CompilerGenerated]
    private struct _003CEnterSpectatingModeDelayed_003Ed__43 : IAsyncStateMachine
    {
        [Token(Token = "0x40037BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40037BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40037BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InRaidSpectatorController _003C_003E4__this;

        [Token(Token = "0x40037BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ObservedPlayerView teammate;

        [Token(Token = "0x40037BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60044AD")]
        [Address(RVA = "0x1D8BD10", Offset = "0x1D8A710", VA = "0x181D8BD10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044AD token=0x60044AD RVA=0x1D8BD10");
        }

        [Token(Token = "0x60044AE")]
        [Address(RVA = "0x1D8C2C0", Offset = "0x1D8ACC0", VA = "0x181D8C2C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044AE token=0x60044AE RVA=0x1D8C2C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200097F")]
    [CompilerGenerated]
    private struct _003CSpectateTeammateDelayed_003Ed__45 : IAsyncStateMachine
    {
        [Token(Token = "0x40037BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40037C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40037C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int delay;

        [Token(Token = "0x40037C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public InRaidSpectatorController _003C_003E4__this;

        [Token(Token = "0x40037C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ObservedPlayerView teammate;

        [Token(Token = "0x40037C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60044AF")]
        [Address(RVA = "0x1D8C320", Offset = "0x1D8AD20", VA = "0x181D8C320", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044AF token=0x60044AF RVA=0x1D8C320");
        }

        [Token(Token = "0x60044B0")]
        [Address(RVA = "0x1D8C690", Offset = "0x1D8B090", VA = "0x181D8C690", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044B0 token=0x60044B0 RVA=0x1D8C690");
        }
    }

    [Token(Token = "0x40037A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private SpectatingGlobalSettings _globalSettings;

    [Token(Token = "0x40037AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool IsSpectating__BackingField;

    [Token(Token = "0x40037AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private ISpectatorController.SpectatorChangedDelegate m_OnSpectatorChange;

    [Token(Token = "0x40037AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private ISpectatorController.SpectatorHealthEffectDisplayChangedDelegate m_OnHealthEffectDisplayChanged;

    [Token(Token = "0x40037AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private ISpectatorController.SpectatorHealthChangedDelegate m_OnSpectatorHealthChange;

    [Token(Token = "0x40037AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private ISpectatorController.TeammateDeathDelegate m_OnTeammateDeath;

    [Token(Token = "0x40037AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private ISpectatorController.WhiteNoiseEffectStatusChangedDelegate m_OnWhiteNoiseEffectStatusChanged;

    [Token(Token = "0x40037B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private Action _unsubscribeOnDestroyAction;

    [Token(Token = "0x40037B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private int _myPlayerRaidID;

    [Token(Token = "0x40037B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private SpectatorScreen.SpectatorScreenController _spectatorScreenController;

    [Token(Token = "0x40037B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private SpectatorCameraEffectsController _spectatorCameraEffectsController;

    [Token(Token = "0x40037B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private ObservedPlayerView _currentTeammate;

    [Token(Token = "0x40037B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private SpectatorAudioController _spectatorAudio;

    [Token(Token = "0x40037B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private CancellationTokenSource _spectatingDelayCancellation;

    [Token(Token = "0x40037B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private int _missingSpectateTargetRetries;

    [Token(Token = "0x17000AF5")]
    public bool IsSpectating
    {
        [Token(Token = "0x600447F")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600447F nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsSpectating__BackingField;
        }
        [Token(Token = "0x6004480")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06004480 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsSpectating__BackingField = value;
        }
    }

    [Token(Token = "0x17000AF6")]
    public ISpectatorAudio Audio
    {
        [Token(Token = "0x600448B")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600448B token=0x600448B RVA=0x6F3AD0"); }
    }

    [Token(Token = "0x140000D1")]
    public event ISpectatorController.SpectatorChangedDelegate OnSpectatorChange
    {
        [Token(Token = "0x6004481")]
        [Address(RVA = "0x1D86940", Offset = "0x1D85340", VA = "0x181D86940", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004481 token=0x6004481 RVA=0x1D86940"); }
        [Token(Token = "0x6004482")]
        [Address(RVA = "0x1D86A30", Offset = "0x1D85430", VA = "0x181D86A30", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004482 token=0x6004482 RVA=0x1D86A30"); }
    }

    [Token(Token = "0x140000D2")]
    public event ISpectatorController.SpectatorHealthEffectDisplayChangedDelegate OnHealthEffectDisplayChanged
    {
        [Token(Token = "0x6004483")]
        [Address(RVA = "0x1D86B20", Offset = "0x1D85520", VA = "0x181D86B20", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004483 token=0x6004483 RVA=0x1D86B20"); }
        [Token(Token = "0x6004484")]
        [Address(RVA = "0x1D86C10", Offset = "0x1D85610", VA = "0x181D86C10", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004484 token=0x6004484 RVA=0x1D86C10"); }
    }

    [Token(Token = "0x140000D3")]
    public event ISpectatorController.SpectatorHealthChangedDelegate OnSpectatorHealthChange
    {
        [Token(Token = "0x6004485")]
        [Address(RVA = "0x1D86D00", Offset = "0x1D85700", VA = "0x181D86D00", Slot = "8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004485 token=0x6004485 RVA=0x1D86D00"); }
        [Token(Token = "0x6004486")]
        [Address(RVA = "0x1D86DF0", Offset = "0x1D857F0", VA = "0x181D86DF0", Slot = "9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004486 token=0x6004486 RVA=0x1D86DF0"); }
    }

    [Token(Token = "0x140000D4")]
    public event ISpectatorController.TeammateDeathDelegate OnTeammateDeath
    {
        [Token(Token = "0x6004487")]
        [Address(RVA = "0x1D86EE0", Offset = "0x1D858E0", VA = "0x181D86EE0", Slot = "10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004487 token=0x6004487 RVA=0x1D86EE0"); }
        [Token(Token = "0x6004488")]
        [Address(RVA = "0x1D86FD0", Offset = "0x1D859D0", VA = "0x181D86FD0", Slot = "11")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004488 token=0x6004488 RVA=0x1D86FD0"); }
    }

    [Token(Token = "0x140000D5")]
    public event ISpectatorController.WhiteNoiseEffectStatusChangedDelegate OnWhiteNoiseEffectStatusChanged
    {
        [Token(Token = "0x6004489")]
        [Address(RVA = "0x1D870C0", Offset = "0x1D85AC0", VA = "0x181D870C0", Slot = "12")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004489 token=0x6004489 RVA=0x1D870C0"); }
        [Token(Token = "0x600448A")]
        [Address(RVA = "0x1D871B0", Offset = "0x1D85BB0", VA = "0x181D871B0", Slot = "13")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600448A token=0x600448A RVA=0x1D871B0"); }
    }

    [Token(Token = "0x600448C")]
    [Address(RVA = "0x1D872A0", Offset = "0x1D85CA0", VA = "0x181D872A0")]
    public void InitializeClient(Player myPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600448C token=0x600448C RVA=0x1D872A0");
    }

    [Token(Token = "0x600448D")]
    [Address(RVA = "0x1D87BF0", Offset = "0x1D865F0", VA = "0x181D87BF0")]
    private void SubscribeOnTeammate(ObservedPlayerView newTeammate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600448D token=0x600448D RVA=0x1D87BF0");
    }

    [Token(Token = "0x600448E")]
    [Address(RVA = "0x1D881B0", Offset = "0x1D86BB0", VA = "0x181D881B0")]
    private void UnsubscribeFromTeammate(ObservedPlayerView oldTeammate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600448E token=0x600448E RVA=0x1D881B0");
    }

    [Token(Token = "0x600448F")]
    [Address(RVA = "0x1D88780", Offset = "0x1D87180", VA = "0x181D88780")]
    private void HealthEffectDisplayChangedHandler(
        int raidId,
        bool clear,
        EffectOnPlayerStatusCommandMessage.EHealthEffectType effect,
        int count
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600448F token=0x600448F RVA=0x1D88780");
    }

    [Token(Token = "0x6004490")]
    [Address(RVA = "0x8CEE10", Offset = "0x8CD810", VA = "0x1808CEE10")]
    private void OnWhiteNoiseEffectStatus(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004490 token=0x6004490 RVA=0x8CEE10");
    }

    [Token(Token = "0x6004491")]
    [Address(RVA = "0x1D887A0", Offset = "0x1D871A0", VA = "0x181D887A0")]
    private void OnSpectatorBlindnessChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004491 token=0x6004491 RVA=0x1D887A0");
    }

    [Token(Token = "0x6004492")]
    [Address(RVA = "0x1D887D0", Offset = "0x1D871D0", VA = "0x181D887D0")]
    private void OnSpectatorFaceShieldCrackingChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004492 token=0x6004492 RVA=0x1D887D0");
    }

    [Token(Token = "0x6004493")]
    [Address(RVA = "0x1D88830", Offset = "0x1D87230", VA = "0x181D88830", Slot = "17")]
    public void ResetCameraEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004493 token=0x6004493 RVA=0x1D88830");
    }

    [Token(Token = "0x6004494")]
    [Address(RVA = "0x1D88850", Offset = "0x1D87250", VA = "0x181D88850", Slot = "18")]
    public bool GetWhiteNoiseStatus(int raidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004494 token=0x6004494 RVA=0x1D88850");
    }

    [Token(Token = "0x6004495")]
    [Address(RVA = "0x1D88990", Offset = "0x1D87390", VA = "0x181D88990", Slot = "19")]
    public IReadOnlyDictionary<EffectOnPlayerStatusCommandMessage.EHealthEffectType, int> GetHealthStatus(int raidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004495 token=0x6004495 RVA=0x1D88990");
    }

    [Token(Token = "0x6004496")]
    [Address(RVA = "0x1D88B20", Offset = "0x1D87520", VA = "0x181D88B20")]
    private void ProcessStartSpectateFromServer(StartSpectatingForTeammateEvent eventFromServer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004496 token=0x6004496 RVA=0x1D88B20");
    }

    [Token(Token = "0x6004497")]
    [Address(RVA = "0x1D892D0", Offset = "0x1D87CD0", VA = "0x181D892D0")]
    private void RequestChangeSpectatingTeammate(bool next, int skipTargetRaidId = -1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004497 token=0x6004497 RVA=0x1D892D0");
    }

    [Token(Token = "0x6004498")]
    [Address(RVA = "0x1D89360", Offset = "0x1D87D60", VA = "0x181D89360")]
    private void HandleMissingSpectateTarget(int missingRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004498 token=0x6004498 RVA=0x1D89360");
    }

    [Token(Token = "0x6004499")]
    [Address(RVA = "0x1D89490", Offset = "0x1D87E90", VA = "0x181D89490")]
    [AsyncStateMachine(typeof(_003CEnterSpectatingModeDelayed_003Ed__43))]
    private Task EnterSpectatingModeDelayed(ObservedPlayerView teammate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004499 token=0x6004499 RVA=0x1D89490");
    }

    [Token(Token = "0x600449A")]
    [Address(RVA = "0x1D89690", Offset = "0x1D88090", VA = "0x181D89690")]
    private void ProcessChangeSpectatorFromServer(ChangeSpectatingTeammateEventFromServer eventFromServer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600449A token=0x600449A RVA=0x1D89690");
    }

    [Token(Token = "0x600449B")]
    [Address(RVA = "0x1D89BE0", Offset = "0x1D885E0", VA = "0x181D89BE0")]
    [AsyncStateMachine(typeof(_003CSpectateTeammateDelayed_003Ed__45))]
    private Task SpectateTeammateDelayed(ObservedPlayerView teammate, int delay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600449B token=0x600449B RVA=0x1D89BE0");
    }

    [Token(Token = "0x600449C")]
    [Address(RVA = "0x1D89E00", Offset = "0x1D88800", VA = "0x181D89E00")]
    private void SpectateTeammate(ObservedPlayerView teammate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600449C token=0x600449C RVA=0x1D89E00");
    }

    [Token(Token = "0x600449D")]
    [Address(RVA = "0x1D89FC0", Offset = "0x1D889C0", VA = "0x181D89FC0")]
    private void EnterSpectatorMode(ObservedPlayerView teammate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600449D token=0x600449D RVA=0x1D89FC0");
    }

    [Token(Token = "0x600449E")]
    [Address(RVA = "0x1D8A100", Offset = "0x1D88B00", VA = "0x181D8A100")]
    private void PrepareLocalPlayerBodyForSpectate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600449E token=0x600449E RVA=0x1D8A100");
    }

    [Token(Token = "0x600449F")]
    [Address(RVA = "0x1D8A530", Offset = "0x1D88F30", VA = "0x181D8A530")]
    private void SetInfoForMyTeammates(StartSpectatingForTeammateEvent incomeEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600449F token=0x600449F RVA=0x1D8A530");
    }

    [Token(Token = "0x60044A0")]
    [Address(RVA = "0x1D8A870", Offset = "0x1D89270", VA = "0x181D8A870")]
    private void SyncSpectatingTargetInfo(SyncSpectatingTargetInfoEvent incomeEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044A0 token=0x60044A0 RVA=0x1D8A870");
    }

    [Token(Token = "0x60044A1")]
    [Address(RVA = "0x1D8AA10", Offset = "0x1D89410", VA = "0x181D8AA10")]
    private void SyncSpectatingEnable(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044A1 token=0x60044A1 RVA=0x1D8AA10");
    }

    [Token(Token = "0x60044A2")]
    [Address(RVA = "0x1D8AA90", Offset = "0x1D89490", VA = "0x181D8AA90")]
    private void UpdateMyPlayerBodyRenderersOnSpectateEnter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044A2 token=0x60044A2 RVA=0x1D8AA90");
    }

    [Token(Token = "0x60044A3")]
    [Address(RVA = "0x1D8B220", Offset = "0x1D89C20", VA = "0x181D8B220", Slot = "14")]
    public bool IsTeammateAlive(int raidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044A3 token=0x60044A3 RVA=0x1D8B220");
    }

    [Token(Token = "0x60044A4")]
    [Address(RVA = "0x1D8B380", Offset = "0x1D89D80", VA = "0x181D8B380", Slot = "15")]
    public bool TryGetPlayerIcon(int raidId, out PlayerIconRequest iconRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044A4 token=0x60044A4 RVA=0x1D8B380");
    }

    [Token(Token = "0x60044A5")]
    [Address(RVA = "0x1D8B6E0", Offset = "0x1D8A0E0", VA = "0x181D8B6E0", Slot = "16")]
    public void StopSpectating()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044A5 token=0x60044A5 RVA=0x1D8B6E0");
    }

    [Token(Token = "0x60044A6")]
    [Address(RVA = "0x1D8B790", Offset = "0x1D8A190", VA = "0x181D8B790")]
    public static void ApplyTarget(ObservedPlayerView target, EPointOfView pointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044A6 token=0x60044A6 RVA=0x1D8B790");
    }

    [Token(Token = "0x60044A7")]
    [Address(RVA = "0x1D8B940", Offset = "0x1D8A340", VA = "0x181D8B940")]
    public static void RestoreTarget(ObservedPlayerView target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044A7 token=0x60044A7 RVA=0x1D8B940");
    }

    [Token(Token = "0x60044A8")]
    [Address(RVA = "0x1D8B950", Offset = "0x1D8A350", VA = "0x181D8B950")]
    public void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044A8 token=0x60044A8 RVA=0x1D8B950");
    }

    [Token(Token = "0x60044A9")]
    [Address(RVA = "0x1D8BA60", Offset = "0x1D8A460", VA = "0x181D8BA60")]
    public InRaidSpectatorController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044A9 token=0x60044A9 RVA=0x1D8BA60");
    }

    [Token(Token = "0x60044AA")]
    [Address(RVA = "0x1D8BB10", Offset = "0x1D8A510", VA = "0x181D8BB10")]
    [CompilerGenerated]
    private void _003CProcessStartSpectateFromServer_003Eg__PlayerDiedHandler_007C40_0(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044AA token=0x60044AA RVA=0x1D8BB10");
    }
}
