// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Diz.Binding;
using EFT.Communications;
using Il2CppDummyDll;
using JsonType;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E51")]
public sealed class MatchmakerPlayersController : BaseMatchmakerController<RaidSettings>
{
    [Token(Token = "0x2003E52")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x40141F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public OtherPlayerProfileScreen.OtherPlayerProfileScreenController screenController;

        [Token(Token = "0x40141F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MatchmakerPlayersController _003C_003E4__this;

        [Token(Token = "0x6017B30")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B30 token=0x6017B30 RVA=0x6C2000");
        }

        [Token(Token = "0x6017B31")]
        [Address(RVA = "0x17FC040", Offset = "0x17FAA40", VA = "0x1817FC040")]
        internal void _003COpenPlayerProfile_003Eg__OnOtherPlayerProfileMoveForward_007C1(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B31 token=0x6017B31 RVA=0x17FC040");
        }
    }

    [Token(Token = "0x2003E53")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass36_0
    {
        [Token(Token = "0x40141F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MatchmakerPlayersController _003C_003E4__this;

        [Token(Token = "0x40141F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool abortAvailable;

        [Token(Token = "0x6017B32")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass36_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B32 token=0x6017B32 RVA=0x6C2000");
        }

        [Token(Token = "0x6017B33")]
        [Address(RVA = "0x17FC1E0", Offset = "0x17FABE0", VA = "0x1817FC1E0")]
        internal void _003CSetMatchingAbortAvailability_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B33 token=0x6017B33 RVA=0x17FC1E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E54")]
    [CompilerGenerated]
    private struct _003CDisposeAsync_003Ed__45 : IAsyncStateMachine
    {
        [Token(Token = "0x40141F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40141F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40141FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerPlayersController _003C_003E4__this;

        [Token(Token = "0x40141FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017B34")]
        [Address(RVA = "0x17FC250", Offset = "0x17FAC50", VA = "0x1817FC250", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B34 token=0x6017B34 RVA=0x17FC250");
        }

        [Token(Token = "0x6017B35")]
        [Address(RVA = "0x17FC790", Offset = "0x17FB190", VA = "0x1817FC790", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B35 token=0x6017B35 RVA=0x17FC790");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E55")]
    [CompilerGenerated]
    private struct _003CEnableMatchingAbortAbilityDelayed_003Ed__39 : IAsyncStateMachine
    {
        [Token(Token = "0x40141FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40141FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40141FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int duration;

        [Token(Token = "0x40141FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x4014200")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public MatchmakerPlayersController _003C_003E4__this;

        [Token(Token = "0x4014201")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private DateTime _003CendTime_003E5__2;

        [Token(Token = "0x4014202")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017B36")]
        [Address(RVA = "0x17FC7F0", Offset = "0x17FB1F0", VA = "0x1817FC7F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B36 token=0x6017B36 RVA=0x17FC7F0");
        }

        [Token(Token = "0x6017B37")]
        [Address(RVA = "0x17FCB70", Offset = "0x17FB570", VA = "0x1817FCB70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B37 token=0x6017B37 RVA=0x17FCB70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E56")]
    [CompilerGenerated]
    private struct _003CSetMatchingAbortAvailabilityDelayed_003Ed__37 : IAsyncStateMachine
    {
        [Token(Token = "0x4014203")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014204")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014205")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerPlayersController _003C_003E4__this;

        [Token(Token = "0x4014206")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EMatchingStage targetStage;

        [Token(Token = "0x4014207")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public bool abortAvailable;

        [Token(Token = "0x4014208")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int? blockAbortAbilityDurationSeconds;

        [Token(Token = "0x4014209")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public bool? showAbortConfirmationPopup;

        [Token(Token = "0x401420A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3A")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017B38")]
        [Address(RVA = "0x17FCBD0", Offset = "0x17FB5D0", VA = "0x1817FCBD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B38 token=0x6017B38 RVA=0x17FCBD0");
        }

        [Token(Token = "0x6017B39")]
        [Address(RVA = "0x17FCE80", Offset = "0x17FB880", VA = "0x1817FCE80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B39 token=0x6017B39 RVA=0x17FCE80");
        }
    }

    [Token(Token = "0x40141EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private readonly IEftSession _eftSession;

    [Token(Token = "0x40141ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private Task _matchingAbortAbilityAwaiterTask;

    [Token(Token = "0x40141EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private CancellationTokenSource _matchingAbortAbilityAwaiterTaskCtc;

    [Token(Token = "0x40141EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private int _estimateTimeForGroupPlayer;

    [Token(Token = "0x40141F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private Action m_OnReadyToStartRaid;

    [Token(Token = "0x40141F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private readonly BindableEvent<bool> OnAbortAvailabilityChanged__BackingField;

    [Token(Token = "0x40141F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [CompilerGenerated]
    private readonly BindableState<bool> IsProcessingReadyButtonPress__BackingField;

    [Token(Token = "0x40141F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [CompilerGenerated]
    private Action m_OnInventoryErrorDuringMatching;

    [Token(Token = "0x17003BDC")]
    public override bool SupportsLookingForGroup
    {
        [Token(Token = "0x6017B0D")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "49")]
        get
        {
            // Reimplemented token=0x06017B0D nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003BDD")]
    public override bool CoopAvailableForGroup
    {
        [Token(Token = "0x6017B0E")]
        [Address(RVA = "0x17F8C80", Offset = "0x17F7680", VA = "0x1817F8C80", Slot = "50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B0E token=0x6017B0E RVA=0x17F8C80"); }
    }

    [Token(Token = "0x17003BDE")]
    public bool MatchingAbortAvailability
    {
        [Token(Token = "0x6017B0F")]
        [Address(RVA = "0x17F8E90", Offset = "0x17F7890", VA = "0x1817F8E90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B0F token=0x6017B0F RVA=0x17F8E90"); }
    }

    [Token(Token = "0x17003BDF")]
    public BindableEvent<bool> OnAbortAvailabilityChanged
    {
        [Token(Token = "0x6017B12")]
        [Address(RVA = "0x8097E0", Offset = "0x8081E0", VA = "0x1808097E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017B12 nativeRVA=0x8097E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OnAbortAvailabilityChanged__BackingField;
        }
    }

    [Token(Token = "0x17003BE0")]
    public BindableState<bool> IsProcessingReadyButtonPress
    {
        [Token(Token = "0x6017B13")]
        [Address(RVA = "0x70C2A0", Offset = "0x70ACA0", VA = "0x18070C2A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017B13 nativeRVA=0x70C2A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsProcessingReadyButtonPress__BackingField;
        }
    }

    [Token(Token = "0x140004D2")]
    public event Action OnReadyToStartRaid
    {
        [Token(Token = "0x6017B10")]
        [Address(RVA = "0x17F8EE0", Offset = "0x17F78E0", VA = "0x1817F8EE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B10 token=0x6017B10 RVA=0x17F8EE0"); }
        [Token(Token = "0x6017B11")]
        [Address(RVA = "0x17F8FE0", Offset = "0x17F79E0", VA = "0x1817F8FE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B11 token=0x6017B11 RVA=0x17F8FE0"); }
    }

    [Token(Token = "0x140004D3")]
    public event Action OnInventoryErrorDuringMatching
    {
        [Token(Token = "0x6017B14")]
        [Address(RVA = "0x17F90E0", Offset = "0x17F7AE0", VA = "0x1817F90E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B14 token=0x6017B14 RVA=0x17F90E0"); }
        [Token(Token = "0x6017B15")]
        [Address(RVA = "0x17F91E0", Offset = "0x17F7BE0", VA = "0x1817F91E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B15 token=0x6017B15 RVA=0x17F91E0"); }
    }

    [Token(Token = "0x6017B16")]
    [Address(RVA = "0x17F92E0", Offset = "0x17F7CE0", VA = "0x1817F92E0")]
    public MatchmakerPlayersController(
        IEftSession session,
        RaidSettings raidSettings,
        SocialNetwork socialNetwork,
        bool notificationsEnabled
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B16 token=0x6017B16 RVA=0x17F92E0");
    }

    [Token(Token = "0x6017B17")]
    [Address(RVA = "0x17F9500", Offset = "0x17F7F00", VA = "0x1817F9500", Slot = "51")]
    protected override DialogWindowContext ShowInviteInGroupWindow(GroupInvite groupInvite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B17 token=0x6017B17 RVA=0x17F9500");
    }

    [Token(Token = "0x6017B18")]
    [Address(RVA = "0x17F9640", Offset = "0x17F8040", VA = "0x1817F9640", Slot = "52")]
    protected override PlayerInfo CreateRaidPlayerInfo(Profile mainProfile, Profile profileOfPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B18 token=0x6017B18 RVA=0x17F9640");
    }

    [Token(Token = "0x6017B19")]
    [Address(RVA = "0x17F9920", Offset = "0x17F8320", VA = "0x1817F9920", Slot = "55")]
    protected override void NotificationReceivedHandler(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B19 token=0x6017B19 RVA=0x17F9920");
    }

    [Token(Token = "0x6017B1A")]
    [Address(RVA = "0x17F9B20", Offset = "0x17F8520", VA = "0x1817F9B20", Slot = "57")]
    protected override void ShowInviteInRaidWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B1A token=0x6017B1A RVA=0x17F9B20");
    }

    [Token(Token = "0x6017B1B")]
    [Address(RVA = "0x17F9B90", Offset = "0x17F8590", VA = "0x1817F9B90", Slot = "58")]
    public override RaidGroupContextInteractions GetContextInteractions(
        GroupPlayer player,
        bool canShowProfile,
        bool inLobby = false,
        bool allowFriendPin = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B1B token=0x6017B1B RVA=0x17F9B90");
    }

    [Token(Token = "0x6017B1C")]
    [Address(RVA = "0x17F9CE0", Offset = "0x17F86E0", VA = "0x1817F9CE0", Slot = "54")]
    public override void StartSearchingForGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B1C token=0x6017B1C RVA=0x17F9CE0");
    }

    [Token(Token = "0x6017B1D")]
    [Address(RVA = "0x17F9E80", Offset = "0x17F8880", VA = "0x1817F9E80")]
    public bool GetCoopBlockReason(out ECoopBlock reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B1D token=0x6017B1D RVA=0x17F9E80");
    }

    [Token(Token = "0x6017B1E")]
    [Address(RVA = "0x17FA060", Offset = "0x17F8A60", VA = "0x1817FA060")]
    private bool CheckMyAccessToCoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B1E token=0x6017B1E RVA=0x17FA060");
    }

    [Token(Token = "0x6017B1F")]
    [Address(RVA = "0x17FA120", Offset = "0x17F8B20", VA = "0x1817FA120", Slot = "53")]
    public override void OpenPlayerProfile(string accountId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B1F token=0x6017B1F RVA=0x17FA120");
    }

    [Token(Token = "0x6017B20")]
    [Address(RVA = "0x17FA2B0", Offset = "0x17F8CB0", VA = "0x1817FA2B0")]
    public void UpdateMatchingStatus(EMatchingStage stage, [Optional] float? progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B20 token=0x6017B20 RVA=0x17FA2B0");
    }

    [Token(Token = "0x6017B21")]
    [Address(RVA = "0x17FA320", Offset = "0x17F8D20", VA = "0x1817FA320")]
    public void InvokeInventoryErrorDuringMatching()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B21 token=0x6017B21 RVA=0x17FA320");
    }

    [Token(Token = "0x6017B22")]
    [Address(RVA = "0x17FA360", Offset = "0x17F8D60", VA = "0x1817FA360")]
    private void ReturnToMatchingScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B22 token=0x6017B22 RVA=0x17FA360");
    }

    [Token(Token = "0x6017B23")]
    [Address(RVA = "0x17FA580", Offset = "0x17F8F80", VA = "0x1817FA580")]
    public void SetProcessingReadyButtonPress(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B23 token=0x6017B23 RVA=0x17FA580");
    }

    [Token(Token = "0x6017B24")]
    [Address(RVA = "0x17FA630", Offset = "0x17F9030", VA = "0x1817FA630")]
    public void SetMatchingAbortAvailability(
        bool abortAvailable,
        [Optional] int? blockAbortAbilityDurationSeconds,
        [Optional] bool? showAbortConfirmationPopup
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B24 token=0x6017B24 RVA=0x17FA630");
    }

    [Token(Token = "0x6017B25")]
    [Address(RVA = "0x17FAB80", Offset = "0x17F9580", VA = "0x1817FAB80")]
    [AsyncStateMachine(typeof(_003CSetMatchingAbortAvailabilityDelayed_003Ed__37))]
    private Task SetMatchingAbortAvailabilityDelayed(
        EMatchingStage targetStage,
        bool abortAvailable,
        [Optional] int? blockAbortAbilityDurationSeconds,
        [Optional] bool? showAbortConfirmationPopup
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B25 token=0x6017B25 RVA=0x17FAB80");
    }

    [Token(Token = "0x6017B26")]
    [Address(RVA = "0x17FAD80", Offset = "0x17F9780", VA = "0x1817FAD80")]
    public void SetIsMatchingAbortRequested(bool requested)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B26 token=0x6017B26 RVA=0x17FAD80");
    }

    [Token(Token = "0x6017B27")]
    [Address(RVA = "0x17FAF30", Offset = "0x17F9930", VA = "0x1817FAF30")]
    [AsyncStateMachine(typeof(_003CEnableMatchingAbortAbilityDelayed_003Ed__39))]
    private Task EnableMatchingAbortAbilityDelayed(int duration, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B27 token=0x6017B27 RVA=0x17FAF30");
    }

    [Token(Token = "0x6017B28")]
    [Address(RVA = "0x17FB160", Offset = "0x17F9B60", VA = "0x1817FB160")]
    private void ReceiveRaidSettings(NotificationMatchRaidSettings notificationMatchRaidSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B28 token=0x6017B28 RVA=0x17FB160");
    }

    [Token(Token = "0x6017B29")]
    [Address(RVA = "0x17FB1C0", Offset = "0x17F9BC0", VA = "0x1817FB1C0")]
    private void ReceiveMatchingStartNotification(NotificationStartGame notificationStartGame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B29 token=0x6017B29 RVA=0x17FB1C0");
    }

    [Token(Token = "0x6017B2A")]
    [Address(RVA = "0x17FB270", Offset = "0x17F9C70", VA = "0x1817FB270")]
    private void ReceiveUserMatchedNotification(NotificationUserMatched notification, EMatchingStage stage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B2A token=0x6017B2A RVA=0x17FB270");
    }

    [Token(Token = "0x6017B2B")]
    [Address(RVA = "0x17FB670", Offset = "0x17FA070", VA = "0x1817FB670")]
    public void SetEstimateTimeForGroupPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B2B token=0x6017B2B RVA=0x17FB670");
    }

    [Token(Token = "0x6017B2C")]
    [Address(RVA = "0x17FB7B0", Offset = "0x17FA1B0", VA = "0x1817FB7B0", Slot = "56")]
    public override void MatchingAbort()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B2C token=0x6017B2C RVA=0x17FB7B0");
    }

    [Token(Token = "0x6017B2D")]
    [Address(RVA = "0x17FBA40", Offset = "0x17FA440", VA = "0x1817FBA40", Slot = "59")]
    [AsyncStateMachine(typeof(_003CDisposeAsync_003Ed__45))]
    protected override Task DisposeAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B2D token=0x6017B2D RVA=0x17FBA40");
    }

    [Token(Token = "0x6017B2E")]
    [Address(RVA = "0x17FBBF0", Offset = "0x17FA5F0", VA = "0x1817FBBF0")]
    [CompilerGenerated]
    private void _003COpenPlayerProfile_003Eb__31_0(Task<OtherPlayerProfileScreen.OtherPlayerProfileScreenController> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B2E token=0x6017B2E RVA=0x17FBBF0");
    }

    [Token(Token = "0x6017B2F")]
    [Address(RVA = "0x17FBE70", Offset = "0x17FA870", VA = "0x1817FBE70")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B2F token=0x6017B2F RVA=0x17FBE70");
    }
}
