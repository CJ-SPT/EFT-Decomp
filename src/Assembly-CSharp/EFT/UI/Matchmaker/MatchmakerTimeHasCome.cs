// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.UI.Screens;
using EFT.Utilities;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E9E")]
public sealed class MatchmakerTimeHasCome : EftScreen<MatchmakerTimeHasCome.TimeHasComeScreenController, MatchmakerTimeHasCome>
{
    [Token(Token = "0x2003E9F")]
    public class ReconnectTimeHasComeScreenController : TimeHasComeScreenController
    {
        [Token(Token = "0x17003C1E")]
        public override bool IsReconnecting
        {
            [Token(Token = "0x6017D55")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "51")]
            get
            {
                // Reimplemented token=0x06017D55 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003C1F")]
        protected override string TaskBarButtonCustomTooltip
        {
            [Token(Token = "0x6017D56")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "44")]
            get
            {
                // Reimplemented token=0x06017D56 nativeRVA=0x6C36F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return null;
            }
        }

        [Token(Token = "0x6017D54")]
        [Address(RVA = "0x182EDB0", Offset = "0x182D7B0", VA = "0x18182EDB0")]
        public ReconnectTimeHasComeScreenController(IEftSession session, RaidSettings raidSettings, MatchmakerPlayersController matchmaker)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D54 token=0x6017D54 RVA=0x182EDB0");
        }

        [Token(Token = "0x6017D57")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "54")]
        public override void SwitchTaskBarButtonsAvailability(bool interactable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D57 token=0x6017D57 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003EA0")]
    public class TutorialTimeHasComeScreenController : TimeHasComeScreenController
    {
        [Token(Token = "0x17003C20")]
        public override bool IsPartyInfoPanelVisible
        {
            [Token(Token = "0x6017D59")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "52")]
            get
            {
                // Reimplemented token=0x06017D59 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17003C21")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6017D5A")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D5A token=0x6017D5A RVA=0x90B070"); }
        }

        [Token(Token = "0x6017D58")]
        [Address(RVA = "0x182EDB0", Offset = "0x182D7B0", VA = "0x18182EDB0")]
        public TutorialTimeHasComeScreenController(IEftSession session, RaidSettings raidSettings, MatchmakerPlayersController matchmaker)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D58 token=0x6017D58 RVA=0x182EDB0");
        }
    }

    [Token(Token = "0x2003EA1")]
    public sealed class TransitTimeHasComeScreenController : TimeHasComeScreenController
    {
        [Token(Token = "0x401443F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private MatchmakerPlayersController _matchmaker;

        [Token(Token = "0x4014440")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        [CompilerGenerated]
        private readonly MatchingProgress WaitingProgress__BackingField;

        [Token(Token = "0x17003C22")]
        public override bool IsPartyInfoPanelVisible
        {
            [Token(Token = "0x6017D5C")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "52")]
            get
            {
                // Reimplemented token=0x06017D5C nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17003C23")]
        public MatchingProgress WaitingProgress
        {
            [Token(Token = "0x6017D5D")]
            [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06017D5D nativeRVA=0x702D60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.WaitingProgress__BackingField;
            }
        }

        [Token(Token = "0x17003C24")]
        public override MatchmakerPlayersController Matchmaker
        {
            [Token(Token = "0x6017D5E")]
            [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "53")]
            get
            {
                // Reimplemented token=0x06017D5E nativeRVA=0x722900.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._matchmaker;
            }
        }

        [Token(Token = "0x17003C25")]
        public bool WaitingForMatchmaker
        {
            [Token(Token = "0x6017D5F")]
            [Address(RVA = "0x182EEE0", Offset = "0x182D8E0", VA = "0x18182EEE0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D5F token=0x6017D5F RVA=0x182EEE0"); }
        }

        [Token(Token = "0x6017D5B")]
        [Address(RVA = "0x182EDC0", Offset = "0x182D7C0", VA = "0x18182EDC0")]
        public TransitTimeHasComeScreenController(IEftSession session, RaidSettings raidSettings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D5B token=0x6017D5B RVA=0x182EDC0");
        }

        [Token(Token = "0x6017D60")]
        [Address(RVA = "0x182EEF0", Offset = "0x182D8F0", VA = "0x18182EEF0")]
        public void BindMatchmaker(MatchmakerPlayersController matchmaker)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D60 token=0x6017D60 RVA=0x182EEF0");
        }
    }

    [Token(Token = "0x2003EA2")]
    public class TimeHasComeScreenController : EftScreenManager.EftScreenController<TimeHasComeScreenController, MatchmakerTimeHasCome>
    {
        [Token(Token = "0x4014441")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private readonly Dictionary<EMenuType, EStateSwitcher> TaskbarButtonsStateDuringMatching__BackingField;

        [Token(Token = "0x4014442")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public readonly IEftSession Session;

        [Token(Token = "0x4014443")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly RaidSettings RaidSettings;

        [Token(Token = "0x4014444")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private readonly MatchmakerPlayersController _matchmaker;

        [Token(Token = "0x17003C26")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6017D63")]
            [Address(RVA = "0xF37B60", Offset = "0xF36560", VA = "0x180F37B60", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D63 token=0x6017D63 RVA=0xF37B60"); }
        }

        [Token(Token = "0x17003C27")]
        public virtual bool IsReconnecting
        {
            [Token(Token = "0x6017D64")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "51")]
            get
            {
                // Reimplemented token=0x06017D64 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17003C28")]
        public virtual bool IsPartyInfoPanelVisible
        {
            [Token(Token = "0x6017D65")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "52")]
            get
            {
                // Reimplemented token=0x06017D65 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003C29")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6017D66")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D66 token=0x6017D66 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003C2A")]
        protected override string TaskBarButtonCustomTooltip
        {
            [Token(Token = "0x6017D67")]
            [Address(RVA = "0x182F310", Offset = "0x182DD10", VA = "0x18182F310", Slot = "44")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D67 token=0x6017D67 RVA=0x182F310"); }
        }

        [Token(Token = "0x17003C2B")]
        private Dictionary<EMenuType, EStateSwitcher> TaskbarButtonsStateDuringMatching
        {
            [Token(Token = "0x6017D68")]
            [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06017D68 nativeRVA=0x722750.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.TaskbarButtonsStateDuringMatching__BackingField;
            }
        }

        [Token(Token = "0x17003C2C")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6017D69")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D69 token=0x6017D69 RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003C2D")]
        public virtual MatchmakerPlayersController Matchmaker
        {
            [Token(Token = "0x6017D6A")]
            [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "53")]
            get
            {
                // Reimplemented token=0x06017D6A nativeRVA=0x6F3AD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._matchmaker;
            }
        }

        [Token(Token = "0x17003C2E")]
        public override bool KeyScreen
        {
            [Token(Token = "0x6017D6B")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x06017D6B nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003C2F")]
        public bool LimitedServersAvailability
        {
            [Token(Token = "0x6017D6C")]
            [Address(RVA = "0x182F350", Offset = "0x182DD50", VA = "0x18182F350")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D6C token=0x6017D6C RVA=0x182F350"); }
        }

        [Token(Token = "0x6017D61")]
        [Address(RVA = "0x182F040", Offset = "0x182DA40", VA = "0x18182F040")]
        protected TimeHasComeScreenController(IEftSession session, RaidSettings raidSettings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D61 token=0x6017D61 RVA=0x182F040");
        }

        [Token(Token = "0x6017D62")]
        [Address(RVA = "0x182F2A0", Offset = "0x182DCA0", VA = "0x18182F2A0")]
        public TimeHasComeScreenController(IEftSession session, RaidSettings raidSettings, MatchmakerPlayersController matchmaker)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D62 token=0x6017D62 RVA=0x182F2A0");
        }

        [Token(Token = "0x6017D6D")]
        [Address(RVA = "0x182F3C0", Offset = "0x182DDC0", VA = "0x18182F3C0", Slot = "54")]
        public virtual void SwitchTaskBarButtonsAvailability(bool interactable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D6D token=0x6017D6D RVA=0x182F3C0");
        }
    }

    [Token(Token = "0x2003EA3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x4014445")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ESideType side;

        [Token(Token = "0x4014446")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MatchmakerTimeHasCome _003C_003E4__this;

        [Token(Token = "0x6017D6E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D6E token=0x6017D6E RVA=0x6C2000");
        }

        [Token(Token = "0x6017D6F")]
        [Address(RVA = "0x182F620", Offset = "0x182E020", VA = "0x18182F620")]
        internal bool _003CShow_003Eb__0(Profile value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D6F token=0x6017D6F RVA=0x182F620");
        }

        [Token(Token = "0x6017D70")]
        [Address(RVA = "0x182F660", Offset = "0x182E060", VA = "0x18182F660")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D70 token=0x6017D70 RVA=0x182F660");
        }

        [Token(Token = "0x6017D71")]
        [Address(RVA = "0x182F710", Offset = "0x182E110", VA = "0x18182F710")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D71 token=0x6017D71 RVA=0x182F710");
        }
    }

    [Token(Token = "0x2003EA4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x4014447")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MatchmakerPlayersController matchmaker;

        [Token(Token = "0x4014448")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MatchmakerTimeHasCome _003C_003E4__this;

        [Token(Token = "0x6017D72")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D72 token=0x6017D72 RVA=0x6C2000");
        }

        [Token(Token = "0x6017D73")]
        [Address(RVA = "0x182F8A0", Offset = "0x182E2A0", VA = "0x18182F8A0")]
        internal void _003CSubscribeToMatchmaker_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D73 token=0x6017D73 RVA=0x182F8A0");
        }
    }

    [Token(Token = "0x2003EA5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x4014449")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MatchmakerTimeHasCome _003C_003E4__this;

        [Token(Token = "0x401444A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public PlayerVisualRepresentation playerVisual;

        [Token(Token = "0x401444B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Func<bool> _003C_003E9__0;

        [Token(Token = "0x401444C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action _003C_003E9__1;

        [Token(Token = "0x6017D74")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D74 token=0x6017D74 RVA=0x6C2000");
        }

        [Token(Token = "0x6017D75")]
        [Address(RVA = "0x182FA90", Offset = "0x182E490", VA = "0x18182FA90")]
        internal bool _003CShowPlayerModel_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D75 token=0x6017D75 RVA=0x182FA90");
        }

        [Token(Token = "0x6017D76")]
        [Address(RVA = "0x182FB90", Offset = "0x182E590", VA = "0x18182FB90")]
        internal void _003CShowPlayerModel_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D76 token=0x6017D76 RVA=0x182FB90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003EA6")]
    [CompilerGenerated]
    private struct _003CShowPlayerModel_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x401444D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401444E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401444F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerTimeHasCome _003C_003E4__this;

        [Token(Token = "0x4014450")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PlayerVisualRepresentation playerVisual;

        [Token(Token = "0x4014451")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass27_0 _003C_003E8__1;

        [Token(Token = "0x4014452")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int _003Cattempt_003E5__2;

        [Token(Token = "0x4014453")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017D77")]
        [Address(RVA = "0x182FDD0", Offset = "0x182E7D0", VA = "0x18182FDD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D77 token=0x6017D77 RVA=0x182FDD0");
        }

        [Token(Token = "0x6017D78")]
        [Address(RVA = "0x1830910", Offset = "0x182F310", VA = "0x181830910", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D78 token=0x6017D78 RVA=0x1830910");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003EA7")]
    [CompilerGenerated]
    private struct _003CTryAbortMatching_003Ed__32 : IAsyncStateMachine
    {
        [Token(Token = "0x4014454")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014455")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014456")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerTimeHasCome _003C_003E4__this;

        [Token(Token = "0x4014457")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4014458")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x6017D79")]
        [Address(RVA = "0x1830970", Offset = "0x182F370", VA = "0x181830970", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D79 token=0x6017D79 RVA=0x1830970");
        }

        [Token(Token = "0x6017D7A")]
        [Address(RVA = "0x1830F70", Offset = "0x182F970", VA = "0x181830F70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D7A token=0x6017D7A RVA=0x1830F70");
        }
    }

    [Token(Token = "0x401442E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private PlayerModelView _playerModelView;

    [Token(Token = "0x401442F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private XCoordRotation _rotator;

    [Token(Token = "0x4014430")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DragTrigger _dragTrigger;

    [Token(Token = "0x4014431")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI _locationName;

    [Token(Token = "0x4014432")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private MatchmakerBannersPanel _bannersPanel;

    [Token(Token = "0x4014433")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private PartyInfoPanel _partyInfoPanel;

    [Token(Token = "0x4014434")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TextMeshProUGUI _subCaption;

    [Token(Token = "0x4014435")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TextMeshProUGUI _deployingText;

    [Token(Token = "0x4014436")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private DefaultUIButton _cancelButton;

    [Token(Token = "0x4014437")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private MatchingProgressView _matchingProgressView;

    [Token(Token = "0x4014438")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool _canEscape;

    [Token(Token = "0x4014439")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private readonly UIParent _playerModelSubscriber;

    [Token(Token = "0x401443A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private readonly UIParent _matchmakerSubscriber;

    [Token(Token = "0x401443B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private RaidSettings _raidSettings;

    [Token(Token = "0x401443C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private MatchmakerPlayersController _matchmaker;

    [Token(Token = "0x401443D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private string _currentPlayerModelNickname;

    [Token(Token = "0x401443E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private Coroutine _abortAbilityTimerCoroutine;

    [Token(Token = "0x6017D44")]
    [Address(RVA = "0x182CF30", Offset = "0x182B930", VA = "0x18182CF30")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D44 token=0x6017D44 RVA=0x182CF30");
    }

    [Token(Token = "0x6017D45")]
    [Address(RVA = "0x182CFE0", Offset = "0x182B9E0", VA = "0x18182CFE0", Slot = "25")]
    public override void Show(TimeHasComeScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D45 token=0x6017D45 RVA=0x182CFE0");
    }

    [Token(Token = "0x6017D46")]
    [Address(RVA = "0x182DBD0", Offset = "0x182C5D0", VA = "0x18182DBD0")]
    public void BindTransitMatchmaker(MatchmakerPlayersController matchmaker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D46 token=0x6017D46 RVA=0x182DBD0");
    }

    [Token(Token = "0x6017D47")]
    [Address(RVA = "0x182DCA0", Offset = "0x182C6A0", VA = "0x18182DCA0")]
    private void SubscribeToMatchmaker(MatchmakerPlayersController matchmaker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D47 token=0x6017D47 RVA=0x182DCA0");
    }

    [Token(Token = "0x6017D48")]
    [Address(RVA = "0x182E0F0", Offset = "0x182CAF0", VA = "0x18182E0F0")]
    private void InventoryErrorDuringMatchingHandle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D48 token=0x6017D48 RVA=0x182E0F0");
    }

    [Token(Token = "0x6017D49")]
    [Address(RVA = "0x182E120", Offset = "0x182CB20", VA = "0x18182E120")]
    private void HandleOnPlayerClick(RaidPlayer raidPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D49 token=0x6017D49 RVA=0x182E120");
    }

    [Token(Token = "0x6017D4A")]
    [Address(RVA = "0x182E260", Offset = "0x182CC60", VA = "0x18182E260")]
    [AsyncStateMachine(typeof(_003CShowPlayerModel_003Ed__27))]
    private Task ShowPlayerModel([Optional] PlayerVisualRepresentation playerVisual)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D4A token=0x6017D4A RVA=0x182E260");
    }

    [Token(Token = "0x6017D4B")]
    [Address(RVA = "0x182E470", Offset = "0x182CE70", VA = "0x18182E470")]
    private void DragHandler(PointerEventData pointerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D4B token=0x6017D4B RVA=0x182E470");
    }

    [Token(Token = "0x6017D4C")]
    [Address(RVA = "0x182E4B0", Offset = "0x182CEB0", VA = "0x18182E4B0")]
    private void ChangeCancelButtonVisibility(bool available)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D4C token=0x6017D4C RVA=0x182E4B0");
    }

    [Token(Token = "0x6017D4D")]
    [Address(RVA = "0x182E600", Offset = "0x182D000", VA = "0x18182E600")]
    private void ChangeStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D4D token=0x6017D4D RVA=0x182E600");
    }

    [Token(Token = "0x6017D4E")]
    [Address(RVA = "0x182E630", Offset = "0x182D030", VA = "0x18182E630")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D4E token=0x6017D4E RVA=0x182E630");
    }

    [Token(Token = "0x6017D4F")]
    [Address(RVA = "0x182E740", Offset = "0x182D140", VA = "0x18182E740")]
    [AsyncStateMachine(typeof(_003CTryAbortMatching_003Ed__32))]
    private Task TryAbortMatching()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D4F token=0x6017D4F RVA=0x182E740");
    }

    [Token(Token = "0x6017D50")]
    [Address(RVA = "0x182E8F0", Offset = "0x182D2F0", VA = "0x18182E8F0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D50 token=0x6017D50 RVA=0x182E8F0");
    }

    [Token(Token = "0x6017D51")]
    [Address(RVA = "0x182E940", Offset = "0x182D340", VA = "0x18182E940")]
    public MatchmakerTimeHasCome()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D51 token=0x6017D51 RVA=0x182E940");
    }

    [Token(Token = "0x6017D52")]
    [Address(RVA = "0x182EB10", Offset = "0x182D510", VA = "0x18182EB10")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__21_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D52 token=0x6017D52 RVA=0x182EB10");
    }

    [Token(Token = "0x6017D53")]
    [Address(RVA = "0x182ED50", Offset = "0x182D750", VA = "0x18182ED50")]
    [CompilerGenerated]
    private bool _003CTryAbortMatching_003Eb__32_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D53 token=0x6017D53 RVA=0x182ED50");
    }
}
