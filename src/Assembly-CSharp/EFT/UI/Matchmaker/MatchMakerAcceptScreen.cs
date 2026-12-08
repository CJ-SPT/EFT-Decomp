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
using Comfort.Common;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JsonType;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E6A")]
public sealed class MatchMakerAcceptScreen
    : MatchmakerEftScreen<MatchMakerAcceptScreen.MatchmakerAcceptScreenController, MatchMakerAcceptScreen>
{
    [Token(Token = "0x2003E6B")]
    public sealed class MatchmakerAcceptScreenController
        : EftMatchmakerScreenController<MatchmakerAcceptScreenController, MatchMakerAcceptScreen>
    {
        [Token(Token = "0x2003E6C")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass20_0
        {
            [Token(Token = "0x40142AB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public IBaseScreenController<EEftScreenType> previousScreen;

            [Token(Token = "0x6017BFC")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass20_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BFC token=0x6017BFC RVA=0x6C2000");
            }

            [Token(Token = "0x6017BFD")]
            [Address(RVA = "0x180FA40", Offset = "0x180E440", VA = "0x18180FA40")]
            internal void _003CNavigateToRoot_003Eb__0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BFD token=0x6017BFD RVA=0x180FA40");
            }
        }

        [Token(Token = "0x40142A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        [CompilerGenerated]
        private Action m_OnReadyToStartRaid;

        [Token(Token = "0x40142A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public readonly IEftSession Session;

        [Token(Token = "0x40142A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public readonly RaidSettings RaidSettings;

        [Token(Token = "0x40142AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public readonly RaidSettings OfflineRaidSettings;

        [Token(Token = "0x17003BF2")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6017BF0")]
            [Address(RVA = "0xF18990", Offset = "0xF17390", VA = "0x180F18990", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BF0 token=0x6017BF0 RVA=0xF18990"); }
        }

        [Token(Token = "0x17003BF3")]
        public override bool KeyScreen
        {
            [Token(Token = "0x6017BF3")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x06017BF3 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003BF4")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6017BF4")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BF4 token=0x6017BF4 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003BF5")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6017BF5")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BF5 token=0x6017BF5 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003BF6")]
        protected override EStateSwitcher ShowEnvironment
        {
            [Token(Token = "0x6017BF6")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "47")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BF6 token=0x6017BF6 RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003BF7")]
        protected override EStateSwitcher ShowEnvironmentCamera
        {
            [Token(Token = "0x6017BF7")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "49")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BF7 token=0x6017BF7 RVA=0xB5B000"); }
        }

        [Token(Token = "0x140004D8")]
        public event Action OnReadyToStartRaid
        {
            [Token(Token = "0x6017BF1")]
            [Address(RVA = "0x180EC40", Offset = "0x180D640", VA = "0x18180EC40")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BF1 token=0x6017BF1 RVA=0x180EC40"); }
            [Token(Token = "0x6017BF2")]
            [Address(RVA = "0x180ED30", Offset = "0x180D730", VA = "0x18180ED30")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BF2 token=0x6017BF2 RVA=0x180ED30"); }
        }

        [Token(Token = "0x6017BF8")]
        [Address(RVA = "0x180EE20", Offset = "0x180D820", VA = "0x18180EE20")]
        public MatchmakerAcceptScreenController(
            IEftSession session,
            ref RaidSettings raidSettings,
            ref RaidSettings offlineRaidSettings,
            MatchmakerPlayersController matchmakerPlayersController
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BF8 token=0x6017BF8 RVA=0x180EE20");
        }

        [Token(Token = "0x6017BF9")]
        [Address(RVA = "0x111EE10", Offset = "0x111D810", VA = "0x18111EE10")]
        public new void ShowNextScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BF9 token=0x6017BF9 RVA=0x111EE10");
        }

        [Token(Token = "0x6017BFA")]
        [Address(RVA = "0x180F060", Offset = "0x180DA60", VA = "0x18180F060")]
        public void NavigateToRoot()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BFA token=0x6017BFA RVA=0x180F060");
        }

        [Token(Token = "0x6017BFB")]
        [Address(RVA = "0x180F5A0", Offset = "0x180DFA0", VA = "0x18180F5A0", Slot = "32")]
        protected override void CloseAction(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BFB token=0x6017BFB RVA=0x180F5A0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003E6D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40142AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40142AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<RaidPlayer, int> _003C_003E9__41_0;

        [Token(Token = "0x40142AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<RaidPlayer, int> _003C_003E9__41_1;

        [Token(Token = "0x40142AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<RaidPlayer, int> _003C_003E9__42_0;

        [Token(Token = "0x6017BFE")]
        [Address(RVA = "0x180FBC0", Offset = "0x180E5C0", VA = "0x18180FBC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BFE token=0x6017BFE RVA=0x180FBC0");
        }

        [Token(Token = "0x6017BFF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BFF token=0x6017BFF RVA=0x6C2000");
        }

        [Token(Token = "0x6017C00")]
        [Address(RVA = "0x9C76D0", Offset = "0x9C60D0", VA = "0x1809C76D0")]
        internal int _003CUpdateLocationByLevel_003Eb__41_0(RaidPlayer p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C00 token=0x6017C00 RVA=0x9C76D0");
        }

        [Token(Token = "0x6017C01")]
        [Address(RVA = "0x9C76D0", Offset = "0x9C60D0", VA = "0x1809C76D0")]
        internal int _003CUpdateLocationByLevel_003Eb__41_1(RaidPlayer p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C01 token=0x6017C01 RVA=0x9C76D0");
        }

        [Token(Token = "0x6017C02")]
        [Address(RVA = "0x9C76D0", Offset = "0x9C60D0", VA = "0x1809C76D0")]
        internal int _003CSetReadyStatus_003Eb__42_0(RaidPlayer p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C02 token=0x6017C02 RVA=0x9C76D0");
        }
    }

    [Token(Token = "0x2003E6E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass53_0
    {
        [Token(Token = "0x40142B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MatchMakerAcceptScreen _003C_003E4__this;

        [Token(Token = "0x40142B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MatchmakerAcceptScreenController screenController;

        [Token(Token = "0x40142B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Func<bool> _003C_003E9__0;

        [Token(Token = "0x6017C03")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass53_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C03 token=0x6017C03 RVA=0x6C2000");
        }

        [Token(Token = "0x6017C04")]
        [Address(RVA = "0x180FC60", Offset = "0x180E660", VA = "0x18180FC60")]
        internal bool _003CRepeatGetStatus_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C04 token=0x6017C04 RVA=0x180FC60");
        }
    }

    [Token(Token = "0x2003E6F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass54_0
    {
        [Token(Token = "0x40142B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TweenerCore<Quaternion, Vector3, QuaternionOptions> tween;

        [Token(Token = "0x6017C05")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass54_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C05 token=0x6017C05 RVA=0x6C2000");
        }

        [Token(Token = "0x6017C06")]
        [Address(RVA = "0xBDC9B0", Offset = "0xBDB3B0", VA = "0x180BDC9B0")]
        internal void _003CLockUpdateButton_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C06 token=0x6017C06 RVA=0xBDC9B0");
        }
    }

    [Token(Token = "0x2003E70")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass59_0
    {
        [Token(Token = "0x40142B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MatchmakerAcceptScreenController screenController;

        [Token(Token = "0x6017C07")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass59_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C07 token=0x6017C07 RVA=0x6C2000");
        }

        [Token(Token = "0x6017C08")]
        [Address(RVA = "0x180FCC0", Offset = "0x180E6C0", VA = "0x18180FCC0")]
        internal bool _003CWaitForTimeout_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C08 token=0x6017C08 RVA=0x180FCC0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E71")]
    [CompilerGenerated]
    private struct _003CGameStart_003Ed__58 : IAsyncStateMachine
    {
        [Token(Token = "0x40142B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40142B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40142B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchMakerAcceptScreen _003C_003E4__this;

        [Token(Token = "0x40142B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017C09")]
        [Address(RVA = "0x180FD10", Offset = "0x180E710", VA = "0x18180FD10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C09 token=0x6017C09 RVA=0x180FD10");
        }

        [Token(Token = "0x6017C0A")]
        [Address(RVA = "0x1810160", Offset = "0x180EB60", VA = "0x181810160", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C0A token=0x6017C0A RVA=0x1810160");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E72")]
    [CompilerGenerated]
    private struct _003CLockUpdateButton_003Ed__54 : IAsyncStateMachine
    {
        [Token(Token = "0x40142B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40142BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40142BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchMakerAcceptScreen _003C_003E4__this;

        [Token(Token = "0x40142BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x40142BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Tween> _003C_003Eu__1;

        [Token(Token = "0x6017C0B")]
        [Address(RVA = "0x18101C0", Offset = "0x180EBC0", VA = "0x1818101C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C0B token=0x6017C0B RVA=0x18101C0");
        }

        [Token(Token = "0x6017C0C")]
        [Address(RVA = "0x1810850", Offset = "0x180F250", VA = "0x181810850", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C0C token=0x6017C0C RVA=0x1810850");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E73")]
    [CompilerGenerated]
    private struct _003COnQuestUnloadClicked_003Ed__39 : IAsyncStateMachine
    {
        [Token(Token = "0x40142BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40142BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40142C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchMakerAcceptScreen _003C_003E4__this;

        [Token(Token = "0x40142C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CanvasGroup _003Ccg_003E5__2;

        [Token(Token = "0x40142C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x40142C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Tween> _003C_003Eu__2;

        [Token(Token = "0x6017C0D")]
        [Address(RVA = "0x18108B0", Offset = "0x180F2B0", VA = "0x1818108B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C0D token=0x6017C0D RVA=0x18108B0");
        }

        [Token(Token = "0x6017C0E")]
        [Address(RVA = "0x1811110", Offset = "0x180FB10", VA = "0x181811110", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C0E token=0x6017C0E RVA=0x1811110");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E74")]
    [CompilerGenerated]
    private struct _003CRepeatGetStatus_003Ed__53 : IAsyncStateMachine
    {
        [Token(Token = "0x40142C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40142C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40142C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchMakerAcceptScreen _003C_003E4__this;

        [Token(Token = "0x40142C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass53_0 _003C_003E8__1;

        [Token(Token = "0x40142C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Task _003CdelayTask_003E5__2;

        [Token(Token = "0x40142C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x40142CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Task> _003C_003Eu__2;

        [Token(Token = "0x6017C0F")]
        [Address(RVA = "0x1811170", Offset = "0x180FB70", VA = "0x181811170", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C0F token=0x6017C0F RVA=0x1811170");
        }

        [Token(Token = "0x6017C10")]
        [Address(RVA = "0x18119D0", Offset = "0x18103D0", VA = "0x1818119D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C10 token=0x6017C10 RVA=0x18119D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E75")]
    [CompilerGenerated]
    private struct _003CSetReadyStatus_003Ed__42 : IAsyncStateMachine
    {
        [Token(Token = "0x40142CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40142CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40142CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchMakerAcceptScreen _003C_003E4__this;

        [Token(Token = "0x40142CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6017C11")]
        [Address(RVA = "0x1811A30", Offset = "0x1810430", VA = "0x181811A30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C11 token=0x6017C11 RVA=0x1811A30");
        }

        [Token(Token = "0x6017C12")]
        [Address(RVA = "0x1812010", Offset = "0x1810A10", VA = "0x181812010", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C12 token=0x6017C12 RVA=0x1812010");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E76")]
    [CompilerGenerated]
    private struct _003CStopMatching_003Ed__61 : IAsyncStateMachine
    {
        [Token(Token = "0x40142CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40142D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40142D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchMakerAcceptScreen _003C_003E4__this;

        [Token(Token = "0x40142D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action callback;

        [Token(Token = "0x6017C13")]
        [Address(RVA = "0x1812070", Offset = "0x1810A70", VA = "0x181812070", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C13 token=0x6017C13 RVA=0x1812070");
        }

        [Token(Token = "0x6017C14")]
        [Address(RVA = "0x1812230", Offset = "0x1810C30", VA = "0x181812230", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C14 token=0x6017C14 RVA=0x1812230");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E77")]
    [CompilerGenerated]
    private struct _003CWaitForTimeout_003Ed__59 : IAsyncStateMachine
    {
        [Token(Token = "0x40142D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40142D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40142D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchMakerAcceptScreen _003C_003E4__this;

        [Token(Token = "0x40142D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Task _003CexitTask_003E5__2;

        [Token(Token = "0x40142D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Task> _003C_003Eu__1;

        [Token(Token = "0x6017C15")]
        [Address(RVA = "0x1812290", Offset = "0x1810C90", VA = "0x181812290", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C15 token=0x6017C15 RVA=0x1812290");
        }

        [Token(Token = "0x6017C16")]
        [Address(RVA = "0x18128E0", Offset = "0x18112E0", VA = "0x1818128E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017C16 token=0x6017C16 RVA=0x18128E0");
        }
    }

    [Token(Token = "0x401428B")]
    private const string STARTED_LOOKING_FOR_GROUP_NOTIFICATION = "Looking for group...";

    [Token(Token = "0x401428C")]
    private const string STOPPED_LOOKING_FOR_GROUP_NOTIFICATION = "Stop looking for group";

    [Token(Token = "0x401428D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private PlayersRaidReadyPanel _playersRaidReadyPanel;

    [Token(Token = "0x401428E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUIButton _acceptButton;

    [Token(Token = "0x401428F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4014290")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TextMeshProUGUI _locationName;

    [Token(Token = "0x4014291")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TextMeshProUGUI _groupMembersCountLabel;

    [Token(Token = "0x4014292")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject _coopHighLoadPanel;

    [Token(Token = "0x4014293")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Button _updateListButton;

    [Token(Token = "0x4014294")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Button _coopSettingsButton;

    [Token(Token = "0x4014295")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private MatchMakerPlayerPreview _playerModelView;

    [Token(Token = "0x4014296")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private MatchMakerGroupPreview _groupPreview;

    [Token(Token = "0x4014297")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private LocationConditionsPanel _conditions;

    [Token(Token = "0x4014298")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private SimpleContextMenu _contextMenu;

    [Token(Token = "0x4014299")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x401429A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private CoopSettingsWindow _coopSettingsWindow;

    [Token(Token = "0x401429B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private DefaultUiButtonNewStyle _questItemsButton;

    [Token(Token = "0x401429C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private IEftSession _backEndSession;

    [Token(Token = "0x401429D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private Profile _selectedProfile;

    [Token(Token = "0x401429E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private ERaidMode _raidMode;

    [Token(Token = "0x401429F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x13C")]
    private bool _statusUpdateInterruption;

    [Token(Token = "0x40142A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x13D")]
    private bool _getStatusInterrupt;

    [Token(Token = "0x40142A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private RaidSettings _raidSettings;

    [Token(Token = "0x40142A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private RaidSettings _offlineRaidSettings;

    [Token(Token = "0x40142A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private string _currentProfileAid;

    [Token(Token = "0x40142A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private DialogWindowContext _context;

    [Token(Token = "0x40142A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private LocationBlockedForPlayersTooltip _locationBlockedForPlayersTooltip;

    [Token(Token = "0x40142A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private List<GroupPlayer> _lockedForPlayersList;

    [Token(Token = "0x17003BF0")]
    private static int GroupStatusInterval
    {
        [Token(Token = "0x6017BC1")]
        [Address(RVA = "0x1809500", Offset = "0x1807F00", VA = "0x181809500")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BC1 token=0x6017BC1 RVA=0x1809500"); }
    }

    [Token(Token = "0x17003BF1")]
    private static int GroupStatusButtonUpdateInterval
    {
        [Token(Token = "0x6017BC2")]
        [Address(RVA = "0x1809600", Offset = "0x1808000", VA = "0x181809600")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BC2 token=0x6017BC2 RVA=0x1809600"); }
    }

    [Token(Token = "0x6017BC3")]
    [Address(RVA = "0x1809700", Offset = "0x1808100", VA = "0x181809700")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BC3 token=0x6017BC3 RVA=0x1809700");
    }

    [Token(Token = "0x6017BC4")]
    [Address(RVA = "0x1809990", Offset = "0x1808390", VA = "0x181809990", Slot = "25")]
    public override void Show(MatchmakerAcceptScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BC4 token=0x6017BC4 RVA=0x1809990");
    }

    [Token(Token = "0x6017BC5")]
    [Address(RVA = "0x1809A20", Offset = "0x1808420", VA = "0x181809A20")]
    public void ShowContextMenu(RaidPlayer player, Vector2 position, bool allowFriendPin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BC5 token=0x6017BC5 RVA=0x1809A20");
    }

    [Token(Token = "0x6017BC6")]
    [Address(RVA = "0x1809AF0", Offset = "0x18084F0", VA = "0x181809AF0")]
    private void Show(IEftSession session, RaidSettings raidSettings, RaidSettings offlineRaidSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BC6 token=0x6017BC6 RVA=0x1809AF0");
    }

    [Token(Token = "0x6017BC7")]
    [Address(RVA = "0x180B370", Offset = "0x1809D70", VA = "0x18180B370")]
    private List<GroupPlayer> AvailableForPlayers(LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BC7 token=0x6017BC7 RVA=0x180B370");
    }

    [Token(Token = "0x6017BC8")]
    [Address(RVA = "0x180B660", Offset = "0x180A060", VA = "0x18180B660")]
    private bool NeedUnloadQuestItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BC8 token=0x6017BC8 RVA=0x180B660");
    }

    [Token(Token = "0x6017BC9")]
    [Address(RVA = "0x180B6D0", Offset = "0x180A0D0", VA = "0x18180B6D0")]
    [AsyncStateMachine(typeof(_003COnQuestUnloadClicked_003Ed__39))]
    private Task OnQuestUnloadClicked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BC9 token=0x6017BC9 RVA=0x180B6D0");
    }

    [Token(Token = "0x6017BCA")]
    [Address(RVA = "0x180B880", Offset = "0x180A280", VA = "0x18180B880")]
    private void UpdateTeamGroupBonusUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BCA token=0x6017BCA RVA=0x180B880");
    }

    [Token(Token = "0x6017BCB")]
    [Address(RVA = "0x180B8C0", Offset = "0x180A2C0", VA = "0x18180B8C0")]
    private void UpdateLocationByLevel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BCB token=0x6017BCB RVA=0x180B8C0");
    }

    [Token(Token = "0x6017BCC")]
    [Address(RVA = "0x180BE20", Offset = "0x180A820", VA = "0x18180BE20")]
    [AsyncStateMachine(typeof(_003CSetReadyStatus_003Ed__42))]
    private Task SetReadyStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BCC token=0x6017BCC RVA=0x180BE20");
    }

    [Token(Token = "0x6017BCD")]
    [Address(RVA = "0x180BFD0", Offset = "0x180A9D0", VA = "0x18180BFD0", Slot = "26")]
    protected override void InviteAcceptedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BCD token=0x6017BCD RVA=0x180BFD0");
    }

    [Token(Token = "0x6017BCE")]
    [Address(RVA = "0x180C070", Offset = "0x180AA70", VA = "0x18180C070", Slot = "27")]
    protected override void MatchingTypeUpdateHandler(EMatchingType matchingType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BCE token=0x6017BCE RVA=0x180C070");
    }

    [Token(Token = "0x6017BCF")]
    [Address(RVA = "0x180C080", Offset = "0x180AA80", VA = "0x18180C080")]
    private void DisableInsuranceScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BCF token=0x6017BCF RVA=0x180C080");
    }

    [Token(Token = "0x6017BD0")]
    [Address(RVA = "0x180C250", Offset = "0x180AC50", VA = "0x18180C250")]
    private void RaidReadyStatusChangedHandler(RaidPlayer player, bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BD0 token=0x6017BD0 RVA=0x180C250");
    }

    [Token(Token = "0x6017BD1")]
    [Address(RVA = "0x180C330", Offset = "0x180AD30", VA = "0x18180C330")]
    private void PreTransferLeadershipHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BD1 token=0x6017BD1 RVA=0x180C330");
    }

    [Token(Token = "0x6017BD2")]
    [Address(RVA = "0x180C360", Offset = "0x180AD60", VA = "0x18180C360")]
    private void OpenCoopSettingsWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BD2 token=0x6017BD2 RVA=0x180C360");
    }

    [Token(Token = "0x6017BD3")]
    [Address(RVA = "0x180C520", Offset = "0x180AF20", VA = "0x18180C520")]
    private void LimitedServersAvailability(bool maxPveExceeded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BD3 token=0x6017BD3 RVA=0x180C520");
    }

    [Token(Token = "0x6017BD4")]
    [Address(RVA = "0x180C550", Offset = "0x180AF50", VA = "0x18180C550")]
    private void MatchingTypeUpdate(EMatchingType matchingType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BD4 token=0x6017BD4 RVA=0x180C550");
    }

    [Token(Token = "0x6017BD5")]
    [Address(RVA = "0x180CAA0", Offset = "0x180B4A0", VA = "0x18180CAA0")]
    private void UpdateCoopPanels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BD5 token=0x6017BD5 RVA=0x180CAA0");
    }

    [Token(Token = "0x6017BD6")]
    [Address(RVA = "0x180CAF0", Offset = "0x180B4F0", VA = "0x18180CAF0")]
    private void MatchingAvailabilityChanged(EMatchingStatus matchingStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BD6 token=0x6017BD6 RVA=0x180CAF0");
    }

    [Token(Token = "0x6017BD7")]
    [Address(RVA = "0x180CBA0", Offset = "0x180B5A0", VA = "0x18180CBA0")]
    [AsyncStateMachine(typeof(_003CRepeatGetStatus_003Ed__53))]
    private Task RepeatGetStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BD7 token=0x6017BD7 RVA=0x180CBA0");
    }

    [Token(Token = "0x6017BD8")]
    [Address(RVA = "0x180CD60", Offset = "0x180B760", VA = "0x18180CD60")]
    [AsyncStateMachine(typeof(_003CLockUpdateButton_003Ed__54))]
    private Task LockUpdateButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BD8 token=0x6017BD8 RVA=0x180CD60");
    }

    [Token(Token = "0x6017BD9")]
    [Address(RVA = "0x180CF10", Offset = "0x180B910", VA = "0x18180CF10")]
    private Task UpdateStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BD9 token=0x6017BD9 RVA=0x180CF10");
    }

    [Token(Token = "0x6017BDA")]
    [Address(RVA = "0x180CFF0", Offset = "0x180B9F0", VA = "0x18180CFF0")]
    private void LookingForGroupHandler(bool isLooking)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BDA token=0x6017BDA RVA=0x180CFF0");
    }

    [Token(Token = "0x6017BDB")]
    [Address(RVA = "0x180D000", Offset = "0x180BA00", VA = "0x18180D000")]
    private void UpdateLookingForGroup(bool isLooking, bool notify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BDB token=0x6017BDB RVA=0x180D000");
    }

    [Token(Token = "0x6017BDC")]
    [Address(RVA = "0x180D260", Offset = "0x180BC60", VA = "0x18180D260")]
    [AsyncStateMachine(typeof(_003CGameStart_003Ed__58))]
    private Task GameStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BDC token=0x6017BDC RVA=0x180D260");
    }

    [Token(Token = "0x6017BDD")]
    [Address(RVA = "0x180D410", Offset = "0x180BE10", VA = "0x18180D410")]
    [AsyncStateMachine(typeof(_003CWaitForTimeout_003Ed__59))]
    private Task WaitForTimeout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BDD token=0x6017BDD RVA=0x180D410");
    }

    [Token(Token = "0x6017BDE")]
    [Address(RVA = "0x180D5C0", Offset = "0x180BFC0", VA = "0x18180D5C0")]
    private void NavigateToRoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BDE token=0x6017BDE RVA=0x180D5C0");
    }

    [Token(Token = "0x6017BDF")]
    [Address(RVA = "0x180D5F0", Offset = "0x180BFF0", VA = "0x18180D5F0")]
    [AsyncStateMachine(typeof(_003CStopMatching_003Ed__61))]
    private Task StopMatching([Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BDF token=0x6017BDF RVA=0x180D5F0");
    }

    [Token(Token = "0x6017BE0")]
    [Address(RVA = "0x180D7F0", Offset = "0x180C1F0", VA = "0x18180D7F0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BE0 token=0x6017BE0 RVA=0x180D7F0");
    }

    [Token(Token = "0x6017BE1")]
    [Address(RVA = "0x180DA40", Offset = "0x180C440", VA = "0x18180DA40", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BE1 token=0x6017BE1 RVA=0x180DA40");
    }

    [Token(Token = "0x6017BE2")]
    [Address(RVA = "0x180DAB0", Offset = "0x180C4B0", VA = "0x18180DAB0")]
    public MatchMakerAcceptScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BE2 token=0x6017BE2 RVA=0x180DAB0");
    }

    [Token(Token = "0x6017BE3")]
    [Address(RVA = "0x180DAF0", Offset = "0x180C4F0", VA = "0x18180DAF0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BE3 token=0x6017BE3 RVA=0x180DAF0");
    }

    [Token(Token = "0x6017BE4")]
    [Address(RVA = "0x180DD30", Offset = "0x180C730", VA = "0x18180DD30")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BE4 token=0x6017BE4 RVA=0x180DD30");
    }

    [Token(Token = "0x6017BE5")]
    [Address(RVA = "0x180DE40", Offset = "0x180C840", VA = "0x18180DE40")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_5()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BE5 token=0x6017BE5 RVA=0x180DE40");
    }

    [Token(Token = "0x6017BE6")]
    [Address(RVA = "0x180DE90", Offset = "0x180C890", VA = "0x18180DE90")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BE6 token=0x6017BE6 RVA=0x180DE90");
    }

    [Token(Token = "0x6017BE7")]
    [Address(RVA = "0x180DF50", Offset = "0x180C950", VA = "0x18180DF50")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BE7 token=0x6017BE7 RVA=0x180DF50");
    }

    [Token(Token = "0x6017BE8")]
    [Address(RVA = "0x180E020", Offset = "0x180CA20", VA = "0x18180E020")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__33_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BE8 token=0x6017BE8 RVA=0x180E020");
    }

    [Token(Token = "0x6017BE9")]
    [Address(RVA = "0x180E050", Offset = "0x180CA50", VA = "0x18180E050")]
    [CompilerGenerated]
    private void _003CShow_003Eb__36_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BE9 token=0x6017BE9 RVA=0x180E050");
    }

    [Token(Token = "0x6017BEA")]
    [Address(RVA = "0x180E0A0", Offset = "0x180CAA0", VA = "0x18180E0A0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__36_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BEA token=0x6017BEA RVA=0x180E0A0");
    }

    [Token(Token = "0x6017BEB")]
    [Address(RVA = "0x180E7A0", Offset = "0x180D1A0", VA = "0x18180E7A0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__36_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BEB token=0x6017BEB RVA=0x180E7A0");
    }

    [Token(Token = "0x6017BEC")]
    [Address(RVA = "0x180E990", Offset = "0x180D390", VA = "0x18180E990")]
    [CompilerGenerated]
    private void _003CShow_003Eb__36_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BEC token=0x6017BEC RVA=0x180E990");
    }

    [Token(Token = "0x6017BED")]
    [Address(RVA = "0x180EBD0", Offset = "0x180D5D0", VA = "0x18180EBD0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__36_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BED token=0x6017BED RVA=0x180EBD0");
    }

    [Token(Token = "0x6017BEE")]
    [Address(RVA = "0x180EC00", Offset = "0x180D600", VA = "0x18180EC00")]
    [CompilerGenerated]
    private RaidGroupContextInteractions _003CMatchingTypeUpdate_003Eb__50_0(RaidPlayer player, bool canShowProfile, bool inLobby)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BEE token=0x6017BEE RVA=0x180EC00");
    }

    [Token(Token = "0x6017BEF")]
    [Address(RVA = "0x180EC00", Offset = "0x180D600", VA = "0x18180EC00")]
    [CompilerGenerated]
    private RaidGroupContextInteractions _003CMatchingTypeUpdate_003Eb__50_1(RaidPlayer player, bool canShowProfile, bool inLobby)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017BEF token=0x6017BEF RVA=0x180EC00");
    }
}
