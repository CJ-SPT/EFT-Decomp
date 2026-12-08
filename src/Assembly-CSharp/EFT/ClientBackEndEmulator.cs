// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using Diz.Binding;
using EFT.Achievements;
using EFT.AnimationSequencePlayer;
using EFT.Builds;
using EFT.Counters;
using EFT.Customization;
using EFT.Dialogs;
using EFT.Expansions;
using EFT.HandBook;
using EFT.HealthSystem;
using EFT.Hideout;
using EFT.Quests;
using EFT.Repairing;
using EFT.SeasonalPerks;
using EFT.Trading;
using EFT.UI.Builds;
using EFT.UI.Chat;
using EFT.UI.Insurance;
using EFT.UI.Ragfair;
using EFT.Utilities;
using EFT.Weather;
using Il2CppDummyDll;
using JsonType;
using UI.Seasons;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001F2E")]
public sealed class ClientBackEndEmulator
    : IClientBackEnd<ClientBackEndEmulator.ClientBackendSessionEmulator>,
        IBackEnd,
        ILocalizationLoader
{
    [Token(Token = "0x2001F2F")]
    public sealed class ClientBackendSessionEmulator
        : IEftSession,
            IRepairController,
            IMatchmakerSession<RaidSettings>,
            IProfileSession,
            IBackendSession,
            IClientSession,
            ITradingSession,
            IImageLoader,
            ISocial,
            IQuestSession,
            ILocalizationLoader
    {
        [Serializable]
        [Token(Token = "0x2001F30")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400B6BB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400B6BC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<Trader, bool> _003C_003E9__191_0;

            [Token(Token = "0x400B6BD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public static Func<Trader, bool> _003C_003E9__193_0;

            [Token(Token = "0x400B6BE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public static Func<Trader, bool> _003C_003E9__195_0;

            [Token(Token = "0x400B6BF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public static Func<Trader, bool> _003C_003E9__197_0;

            [Token(Token = "0x400B6C0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public static Callback _003C_003E9__242_0;

            [Token(Token = "0x600CA35")]
            [Address(RVA = "0xA96D30", Offset = "0xA95730", VA = "0x180A96D30")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA35 token=0x600CA35 RVA=0xA96D30");
            }

            [Token(Token = "0x600CA36")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA36 token=0x600CA36 RVA=0x6C2000");
            }

            [Token(Token = "0x600CA37")]
            [Address(RVA = "0xA96DD0", Offset = "0xA957D0", VA = "0x180A96DD0")]
            internal bool _003Cget_DisplayableTraders_003Eb__191_0(Trader trader)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA37 token=0x600CA37 RVA=0xA96DD0");
            }

            [Token(Token = "0x600CA38")]
            [Address(RVA = "0xA96E10", Offset = "0xA95810", VA = "0x180A96E10")]
            internal bool _003Cget_Insurers_003Eb__193_0(Trader trader)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA38 token=0x600CA38 RVA=0xA96E10");
            }

            [Token(Token = "0x600CA39")]
            [Address(RVA = "0xA96E60", Offset = "0xA95860", VA = "0x180A96E60")]
            internal bool _003Cget_Repairers_003Eb__195_0(Trader trader)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA39 token=0x600CA39 RVA=0xA96E60");
            }

            [Token(Token = "0x600CA3A")]
            [Address(RVA = "0xA96EB0", Offset = "0xA958B0", VA = "0x180A96EB0")]
            internal bool _003Cget_Medic_003Eb__197_0(Trader trader)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA3A token=0x600CA3A RVA=0xA96EB0");
            }

            [Token(Token = "0x600CA3B")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            internal void _003CAbortMatchingAsync_003Eb__242_0(IResult _)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA3B token=0x600CA3B RVA=0x6C2000");
            }
        }

        [Token(Token = "0x2001F31")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass100_0
        {
            [Token(Token = "0x400B6C1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Profile profile;

            [Token(Token = "0x600CA3C")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass100_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA3C token=0x600CA3C RVA=0x6C2000");
            }

            [Token(Token = "0x600CA3D")]
            [Address(RVA = "0xA96F00", Offset = "0xA95900", VA = "0x180A96F00")]
            internal bool _003CGetProfileStatus_003Eb__0(ProfileStatus status)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA3D token=0x600CA3D RVA=0xA96F00");
            }
        }

        [Token(Token = "0x2001F32")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass131_0
        {
            [Token(Token = "0x400B6C2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public ClientBackendSessionEmulator _003C_003E4__this;

            [Token(Token = "0x400B6C3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public Callback<ProfileStatus[]> callback;

            [Token(Token = "0x600CA3E")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass131_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA3E token=0x600CA3E RVA=0x6C2000");
            }

            [Token(Token = "0x600CA3F")]
            [Address(RVA = "0xA96F70", Offset = "0xA95970", VA = "0x180A96F70")]
            internal void _003CRefreshProfileStatuses_003Eb__0(Result<ProfileStatus[]> result)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA3F token=0x600CA3F RVA=0xA96F70");
            }
        }

        [Token(Token = "0x2001F33")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass132_0
        {
            [Token(Token = "0x400B6C4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public ClientBackendSessionEmulator _003C_003E4__this;

            [Token(Token = "0x400B6C5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public TaskCompletionSource<LocationSettings> completionSource;

            [Token(Token = "0x600CA40")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass132_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA40 token=0x600CA40 RVA=0x6C2000");
            }

            [Token(Token = "0x600CA41")]
            [Address(RVA = "0xA971B0", Offset = "0xA95BB0", VA = "0x180A971B0")]
            internal void _003CGetLevelSettings_003Eb__0(Result<LocationSettings> result)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA41 token=0x600CA41 RVA=0xA971B0");
            }
        }

        [Token(Token = "0x2001F34")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass134_0
        {
            [Token(Token = "0x400B6C6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public CancellationToken cancellationToken;

            [Token(Token = "0x400B6C7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public ClientBackendSessionEmulator _003C_003E4__this;

            [Token(Token = "0x400B6C8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public TaskCompletionSource<Profile[]> completionSource;

            [Token(Token = "0x600CA42")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass134_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA42 token=0x600CA42 RVA=0x6C2000");
            }

            [Token(Token = "0x600CA43")]
            [Address(RVA = "0xA972E0", Offset = "0xA95CE0", VA = "0x180A972E0")]
            internal void _003CGetProfiles_003Eb__0(Result<Profile[]> result)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA43 token=0x600CA43 RVA=0xA972E0");
            }
        }

        [Token(Token = "0x2001F35")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass221_0
        {
            [Token(Token = "0x400B6C9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public string traderId;

            [Token(Token = "0x600CA44")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass221_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA44 token=0x600CA44 RVA=0x6C2000");
            }

            [Token(Token = "0x600CA45")]
            [Address(RVA = "0x9CE420", Offset = "0x9CCE20", VA = "0x1809CE420")]
            internal bool _003CEFT_002ETrading_002EITradingSession_002EGetTrader_003Eb__0(Trader trader)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA45 token=0x600CA45 RVA=0x9CE420");
            }
        }

        [Token(Token = "0x2001F36")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass238_0
        {
            [Token(Token = "0x400B6CA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public string profileId;

            [Token(Token = "0x600CA46")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass238_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA46 token=0x600CA46 RVA=0x6C2000");
            }

            [Token(Token = "0x600CA47")]
            [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
            internal bool _003CSelectProfile_003Eb__0(Profile profile)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA47 token=0x600CA47 RVA=0x966AF0");
            }
        }

        [Token(Token = "0x2001F37")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass347_0
        {
            [Token(Token = "0x400B6CB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Result<TraderAssortment> assortment;

            [Token(Token = "0x600CA48")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass347_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA48 token=0x600CA48 RVA=0x6C2000");
            }

            [Token(Token = "0x600CA49")]
            [Address(RVA = "0x9C4AD0", Offset = "0x9C34D0", VA = "0x1809C4AD0")]
            internal void _003CGetTraderAssortment_003Eb__0(Result<TraderAssortment> assort)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA49 token=0x600CA49 RVA=0x9C4AD0");
            }
        }

        [Token(Token = "0x2001F38")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass99_0
        {
            [Token(Token = "0x400B6CC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Profile profile;

            [Token(Token = "0x600CA4A")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass99_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA4A token=0x600CA4A RVA=0x6C2000");
            }

            [Token(Token = "0x600CA4B")]
            [Address(RVA = "0xA96F00", Offset = "0xA95900", VA = "0x180A96F00")]
            internal bool _003Cget_ActivePetStatus_003Eb__0(ProfileStatus status)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA4B token=0x600CA4B RVA=0xA96F00");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001F39")]
        [CompilerGenerated]
        private struct _003CGetGlobalConfig_003Ed__285<T> : IAsyncStateMachine
            where T : GlobalConfigurationResponse
        {
            [Token(Token = "0x400B6CD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400B6CE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

            [Token(Token = "0x400B6CF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public ClientBackendSessionEmulator _003C_003E4__this;

            [Token(Token = "0x400B6D0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskCompletionSource<GlobalConfiguration.TraderSettings[]> _003CtradersCompletionSource_003E5__2;

            [Token(Token = "0x400B6D1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private T _003CglobalConfig_003E5__3;

            [Token(Token = "0x400B6D2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter<T> _003C_003Eu__1;

            [Token(Token = "0x400B6D3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter<GlobalConfiguration.TraderSettings[]> _003C_003Eu__2;

            [Token(Token = "0x600CA4C")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA4C token=0x600CA4C RVA=unavailable");
            }

            [Token(Token = "0x600CA4D")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA4D token=0x600CA4D RVA=unavailable");
            }
        }

        [Token(Token = "0x2001F3A")]
        [CompilerGenerated]
        private sealed class _003CStartMatchingEnumerator_003Ed__241 : IEnumerator<object>, IEnumerator, IDisposable
        {
            [Token(Token = "0x400B6D4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            private int _003C_003E1__state;

            [Token(Token = "0x400B6D5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            private object _003C_003E2__current;

            [Token(Token = "0x400B6D6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public ClientBackendSessionEmulator _003C_003E4__this;

            [Token(Token = "0x400B6D7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public bool isPet;

            [Token(Token = "0x400B6D8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public string locationId;

            [Token(Token = "0x400B6D9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public Callback<MatchingData> callback;

            [Token(Token = "0x17001D7A")]
            private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
            {
                [Token(Token = "0x600CA51")]
                [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
                [DebuggerHidden]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA51 token=0x600CA51 RVA=0x765DD0"); }
            }

            [Token(Token = "0x17001D7B")]
            private object System_002ECollections_002EIEnumerator_002ECurrent
            {
                [Token(Token = "0x600CA53")]
                [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
                [DebuggerHidden]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA53 token=0x600CA53 RVA=0x765DD0"); }
            }

            [Token(Token = "0x600CA4E")]
            [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
            [DebuggerHidden]
            public _003CStartMatchingEnumerator_003Ed__241(int _003C_003E1__state)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA4E token=0x600CA4E RVA=0x6C2010");
            }

            [Token(Token = "0x600CA4F")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
            [DebuggerHidden]
            private void System_002EIDisposable_002EDispose()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA4F token=0x600CA4F RVA=0x6C2000");
            }

            [Token(Token = "0x600CA50")]
            [Address(RVA = "0xA974D0", Offset = "0xA95ED0", VA = "0x180A974D0", Slot = "6")]
            private bool MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA50 token=0x600CA50 RVA=0xA974D0");
            }

            [Token(Token = "0x600CA52")]
            [Address(RVA = "0xA97810", Offset = "0xA96210", VA = "0x180A97810", Slot = "8")]
            [DebuggerHidden]
            private void System_002ECollections_002EIEnumerator_002EReset()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA52 token=0x600CA52 RVA=0xA97810");
            }
        }

        [Token(Token = "0x400B691")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _joinRequestNum;

        [Token(Token = "0x400B692")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private ClientBackEndEmulator _backEnd;

        [Token(Token = "0x400B693")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private bool _downloadTemplatesFromFile;

        [Token(Token = "0x400B694")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private string LocationTime__BackingField;

        [Token(Token = "0x400B695")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [CompilerGenerated]
        private float Acceleration__BackingField;

        [Token(Token = "0x400B696")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private ChatServerState[] ChatServers__BackingField;

        [Token(Token = "0x400B697")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [CompilerGenerated]
        private readonly EGameMode GameMode__BackingField;

        [Token(Token = "0x400B698")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        [CompilerGenerated]
        private readonly GameModeDescriptor GameModeDescriptor__BackingField;

        [Token(Token = "0x400B699")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        [CompilerGenerated]
        private Action<int, string> m_InventoryErrorHappened;

        [Token(Token = "0x400B69A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private Action<EBackendErrorCode, string> m_OnSessionError;

        [Token(Token = "0x400B69B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private Action m_OnTransportLost;

        [Token(Token = "0x400B69C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        [CompilerGenerated]
        private Action m_OnTransportRestored;

        [Token(Token = "0x400B69D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        [CompilerGenerated]
        private Action<IInventoryWarning> m_InventoryWarningHappened;

        [Token(Token = "0x400B69E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        [CompilerGenerated]
        private bool IsGameSynced__BackingField;

        [Token(Token = "0x400B69F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        [CompilerGenerated]
        private LocationSettings LocationSettings__BackingField;

        [Token(Token = "0x400B6A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        [CompilerGenerated]
        private Profile[] AllProfiles__BackingField;

        [Token(Token = "0x400B6A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        [CompilerGenerated]
        private Profile Profile__BackingField;

        [Token(Token = "0x400B6A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        [CompilerGenerated]
        private CountersCollection OverallAccountStats__BackingField;

        [Token(Token = "0x400B6A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        [CompilerGenerated]
        private float ProfilesUpdateTime__BackingField;

        [Token(Token = "0x400B6A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
        [CompilerGenerated]
        private bool LimitedServersAvailability__BackingField;

        [Token(Token = "0x400B6A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        [CompilerGenerated]
        private PlayerVisualRepresentation LastPlayerState__BackingField;

        [Token(Token = "0x400B6A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        [CompilerGenerated]
        private ProfileStats LastPlayerStats__BackingField;

        [Token(Token = "0x400B6A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        [CompilerGenerated]
        private ProfileStatus[] AllProfileStatus__BackingField;

        [Token(Token = "0x400B6A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        [CompilerGenerated]
        private GameServerPing[] GameServers__BackingField;

        [Token(Token = "0x400B6A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        [CompilerGenerated]
        private readonly InsuranceCompany InsuranceCompany__BackingField;

        [Token(Token = "0x400B6AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
        [CompilerGenerated]
        private readonly RagFair RagFair__BackingField;

        [Token(Token = "0x400B6AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
        [CompilerGenerated]
        private readonly FinalsResponse FinalsResponse__BackingField;

        [Token(Token = "0x400B6AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
        [CompilerGenerated]
        private SocialNetwork SocialNetwork__BackingField;

        [Token(Token = "0x400B6AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
        private List<Trader> _traders;

        [Token(Token = "0x400B6AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
        private RepairController _repairController;

        [Token(Token = "0x400B6AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
        [CompilerGenerated]
        private EOperationQueueStatus QueueStatus__BackingField;

        [Token(Token = "0x400B6B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
        [CompilerGenerated]
        private Action m_ProfileRecoveryRequired;

        [Token(Token = "0x400B6B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
        private int _queueGeneration;

        [Token(Token = "0x400B6B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10C")]
        private bool _recoveryPrepared;

        [Token(Token = "0x400B6B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
        private readonly BindableEvent _queueStatusChanged;

        [Token(Token = "0x400B6B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
        private IEftSession _eftEndSessionImplementation;

        [Token(Token = "0x400B6B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
        [CompilerGenerated]
        private Action<MongoID> ExamineRequestFailed__BackingField;

        [Token(Token = "0x400B6B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
        [CompilerGenerated]
        private DateTime GetCurrentLocationTime__BackingField;

        [Token(Token = "0x400B6B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
        [CompilerGenerated]
        private bool Destroyed__BackingField;

        [Token(Token = "0x400B6B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
        [CompilerGenerated]
        private GlobalConfigurationResponse BackEndConfig__BackingField;

        [Token(Token = "0x400B6B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
        [CompilerGenerated]
        private readonly SeasonRanksDataStorage SeasonRankDataStorage__BackingField;

        [Token(Token = "0x400B6BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
        [CompilerGenerated]
        private Action<WsPushNotificationMessage> m_OnLobbyPushNotificationReceived;

        [Token(Token = "0x17001D48")]
        public IBackendCache Cache
        {
            [Token(Token = "0x600C8F0")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "9")]
            get
            {
                // Reimplemented token=0x0600C8F0 nativeRVA=0x6C36F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return null;
            }
        }

        [Token(Token = "0x17001D49")]
        public ESeason Season
        {
            [Token(Token = "0x600C8F1")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "37")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8F1 token=0x600C8F1 RVA=0x6C3680"); }
        }

        [Token(Token = "0x17001D4A")]
        public SeasonsSettings SeasonsSettings
        {
            [Token(Token = "0x600C8F2")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "38")]
            get
            {
                // Reimplemented token=0x0600C8F2 nativeRVA=0x6C36F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return null;
            }
        }

        [Token(Token = "0x17001D4B")]
        public WeatherNode Weather
        {
            [Token(Token = "0x600C8F3")]
            [Address(RVA = "0xA8BDC0", Offset = "0xA8A7C0", VA = "0x180A8BDC0", Slot = "118")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8F3 token=0x600C8F3 RVA=0xA8BDC0"); }
        }

        [Token(Token = "0x17001D4C")]
        public string LocationTime
        {
            [Token(Token = "0x600C8F4")]
            [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "40")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C8F4 nativeRVA=0x7246A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.LocationTime__BackingField;
            }
            [Token(Token = "0x600C8F5")]
            [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8F5 token=0x600C8F5 RVA=0x7246B0"); }
        }

        [Token(Token = "0x17001D4D")]
        public float Acceleration
        {
            [Token(Token = "0x600C8F6")]
            [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510", Slot = "41")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C8F6 nativeRVA=0x8AF510.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Acceleration__BackingField;
            }
            [Token(Token = "0x600C8F7")]
            [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600C8F7 nativeRVA=0x8AF520.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Acceleration__BackingField = value;
            }
        }

        [Token(Token = "0x17001D4E")]
        public ChatServerState[] ChatServers
        {
            [Token(Token = "0x600C8F8")]
            [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "252")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C8F8 nativeRVA=0x72C150.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ChatServers__BackingField;
            }
            [Token(Token = "0x600C8F9")]
            [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8F9 token=0x600C8F9 RVA=0x72C160"); }
        }

        [Token(Token = "0x17001D4F")]
        public ELinkedPlatform[] LinkedPlatforms
        {
            [Token(Token = "0x600C8FA")]
            [Address(RVA = "0xA8BE10", Offset = "0xA8A810", VA = "0x180A8BE10", Slot = "253")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8FA token=0x600C8FA RVA=0xA8BE10"); }
        }

        [Token(Token = "0x17001D50")]
        public EGameMode GameMode
        {
            [Token(Token = "0x600C8FB")]
            [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00", Slot = "151")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C8FB nativeRVA=0x759E00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.GameMode__BackingField;
            }
        }

        [Token(Token = "0x17001D51")]
        public GameModeDescriptor GameModeDescriptor
        {
            [Token(Token = "0x600C8FC")]
            [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "152")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C8FC nativeRVA=0x718780.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.GameModeDescriptor__BackingField;
            }
        }

        [Token(Token = "0x17001D52")]
        public long TotalInGameTime
        {
            [Token(Token = "0x600C908")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "191")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C908 token=0x600C908 RVA=0x6C36F0"); }
        }

        [Token(Token = "0x17001D53")]
        public Dictionary<EGame, bool> PurchasedGames
        {
            [Token(Token = "0x600C909")]
            [Address(RVA = "0xA8CBE0", Offset = "0xA8B5E0", VA = "0x180A8CBE0", Slot = "192")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C909 token=0x600C909 RVA=0xA8CBE0"); }
        }

        [Token(Token = "0x17001D54")]
        public bool IsGameSynced
        {
            [Token(Token = "0x600C90A")]
            [Address(RVA = "0xA8CCC0", Offset = "0xA8B6C0", VA = "0x180A8CCC0", Slot = "193")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C90A nativeRVA=0xA8CCC0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.IsGameSynced__BackingField;
            }
            [Token(Token = "0x600C90B")]
            [Address(RVA = "0xA8CCD0", Offset = "0xA8B6D0", VA = "0x180A8CCD0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600C90B nativeRVA=0xA8CCD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.IsGameSynced__BackingField = value;
            }
        }

        [Token(Token = "0x17001D55")]
        public bool ReportAvailable
        {
            [Token(Token = "0x600C90C")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "286")]
            get
            {
                // Reimplemented token=0x0600C90C nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17001D56")]
        public LocationSettings LocationSettings
        {
            [Token(Token = "0x600C90D")]
            [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "147")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C90D nativeRVA=0x702D60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.LocationSettings__BackingField;
            }
            [Token(Token = "0x600C90E")]
            [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C90E token=0x600C90E RVA=0x722970"); }
        }

        [Token(Token = "0x17001D57")]
        public Profile[] AllProfiles
        {
            [Token(Token = "0x600C90F")]
            [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "173")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C90F nativeRVA=0x7229D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.AllProfiles__BackingField;
            }
            [Token(Token = "0x600C910")]
            [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C910 token=0x600C910 RVA=0x7229E0"); }
        }

        [Token(Token = "0x17001D58")]
        public Profile Profile
        {
            [Token(Token = "0x600C911")]
            [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "136")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C911 nativeRVA=0x702D30.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Profile__BackingField;
            }
            [Token(Token = "0x600C912")]
            [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C912 token=0x600C912 RVA=0x722A40"); }
        }

        [Token(Token = "0x17001D59")]
        public CountersCollection OverallAccountStats
        {
            [Token(Token = "0x600C913")]
            [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40", Slot = "177")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C913 nativeRVA=0x702D40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.OverallAccountStats__BackingField;
            }
            [Token(Token = "0x600C914")]
            [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
            [CompilerGenerated]
            protected set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C914 token=0x600C914 RVA=0x722AA0");
            }
        }

        [Token(Token = "0x17001D5A")]
        public float ProfilesUpdateTime
        {
            [Token(Token = "0x600C915")]
            [Address(RVA = "0x87D2B0", Offset = "0x87BCB0", VA = "0x18087D2B0", Slot = "31")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C915 nativeRVA=0x87D2B0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ProfilesUpdateTime__BackingField;
            }
            [Token(Token = "0x600C916")]
            [Address(RVA = "0xA8CCE0", Offset = "0xA8B6E0", VA = "0x180A8CCE0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600C916 nativeRVA=0xA8CCE0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.ProfilesUpdateTime__BackingField = value;
            }
        }

        [Token(Token = "0x17001D5B")]
        public bool LimitedServersAvailability
        {
            [Token(Token = "0x600C917")]
            [Address(RVA = "0xA8CCF0", Offset = "0xA8B6F0", VA = "0x180A8CCF0", Slot = "196")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C917 nativeRVA=0xA8CCF0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.LimitedServersAvailability__BackingField;
            }
            [Token(Token = "0x600C918")]
            [Address(RVA = "0xA8CD00", Offset = "0xA8B700", VA = "0x180A8CD00")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600C918 nativeRVA=0xA8CD00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.LimitedServersAvailability__BackingField = value;
            }
        }

        [Token(Token = "0x17001D5C")]
        public PlayerVisualRepresentation LastPlayerState
        {
            [Token(Token = "0x600C919")]
            [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20", Slot = "215")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C919 nativeRVA=0x702D20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.LastPlayerState__BackingField;
            }
            [Token(Token = "0x600C91A")]
            [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60", Slot = "216")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C91A token=0x600C91A RVA=0x722B60"); }
        }

        [Token(Token = "0x17001D5D")]
        public ProfileStats LastPlayerStats
        {
            [Token(Token = "0x600C91B")]
            [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0", Slot = "217")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C91B nativeRVA=0x722BC0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.LastPlayerStats__BackingField;
            }
            [Token(Token = "0x600C91C")]
            [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0", Slot = "218")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C91C token=0x600C91C RVA=0x722BD0"); }
        }

        [Token(Token = "0x17001D5E")]
        public Profile ProfileOfPet
        {
            [Token(Token = "0x600C91D")]
            [Address(RVA = "0xA8CD10", Offset = "0xA8B710", VA = "0x180A8CD10", Slot = "137")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C91D token=0x600C91D RVA=0xA8CD10"); }
        }

        [Token(Token = "0x17001D5F")]
        public ProfileStatus[] AllProfileStatus
        {
            [Token(Token = "0x600C91E")]
            [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30", Slot = "174")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C91E nativeRVA=0x722C30.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.AllProfileStatus__BackingField;
            }
            [Token(Token = "0x600C91F")]
            [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C91F token=0x600C91F RVA=0x722C40"); }
        }

        [Token(Token = "0x17001D60")]
        public ProfileStatus ActiveProfileStatus
        {
            [Token(Token = "0x600C920")]
            [Address(RVA = "0xA8CDD0", Offset = "0xA8B7D0", VA = "0x180A8CDD0", Slot = "175")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C920 token=0x600C920 RVA=0xA8CDD0"); }
        }

        [Token(Token = "0x17001D61")]
        public ProfileStatus ActivePetStatus
        {
            [Token(Token = "0x600C921")]
            [Address(RVA = "0xA8CE90", Offset = "0xA8B890", VA = "0x180A8CE90", Slot = "32")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C921 token=0x600C921 RVA=0xA8CE90"); }
        }

        [Token(Token = "0x17001D62")]
        public GameServerPing[] GameServers
        {
            [Token(Token = "0x600C925")]
            [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0", Slot = "197")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C925 nativeRVA=0x722CA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.GameServers__BackingField;
            }
            [Token(Token = "0x600C926")]
            [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C926 token=0x600C926 RVA=0x722CB0"); }
        }

        [Token(Token = "0x17001D63")]
        public IEnumerable<Trader> Traders
        {
            [Token(Token = "0x600C978")]
            [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0", Slot = "238")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C978 token=0x600C978 RVA=0x722EC0"); }
        }

        [Token(Token = "0x17001D64")]
        public IEnumerable<Trader> DisplayableTraders
        {
            [Token(Token = "0x600C979")]
            [Address(RVA = "0xA90350", Offset = "0xA8ED50", VA = "0x180A90350", Slot = "239")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C979 token=0x600C979 RVA=0xA90350"); }
        }

        [Token(Token = "0x17001D65")]
        public IEnumerable<Trader> Insurers
        {
            [Token(Token = "0x600C97A")]
            [Address(RVA = "0xA904C0", Offset = "0xA8EEC0", VA = "0x180A904C0", Slot = "240")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C97A token=0x600C97A RVA=0xA904C0"); }
        }

        [Token(Token = "0x17001D66")]
        public IEnumerable<Trader> Repairers
        {
            [Token(Token = "0x600C97B")]
            [Address(RVA = "0xA90630", Offset = "0xA8F030", VA = "0x180A90630", Slot = "241")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C97B token=0x600C97B RVA=0xA90630"); }
        }

        [Token(Token = "0x17001D67")]
        public Trader Medic
        {
            [Token(Token = "0x600C97C")]
            [Address(RVA = "0xA907A0", Offset = "0xA8F1A0", VA = "0x180A907A0", Slot = "243")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C97C token=0x600C97C RVA=0xA907A0"); }
        }

        [Token(Token = "0x17001D68")]
        public RepairController RepairController
        {
            [Token(Token = "0x600C97D")]
            [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30", Slot = "115")]
            get
            {
                // Reimplemented token=0x0600C97D nativeRVA=0x722F30.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._repairController;
            }
        }

        [Token(Token = "0x17001D69")]
        public InsuranceCompany InsuranceCompany
        {
            [Token(Token = "0x600C97E")]
            [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10", Slot = "242")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C97E nativeRVA=0x722D10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.InsuranceCompany__BackingField;
            }
        }

        [Token(Token = "0x17001D6A")]
        public RagFair RagFair
        {
            [Token(Token = "0x600C97F")]
            [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70", Slot = "15")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C97F nativeRVA=0x702D70.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.RagFair__BackingField;
            }
        }

        [Token(Token = "0x17001D6B")]
        public WeaponBuildsStorage WeaponBuildsStorage
        {
            [Token(Token = "0x600C980")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "16")]
            get
            {
                // Reimplemented token=0x0600C980 nativeRVA=0x6C36F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return null;
            }
        }

        [Token(Token = "0x17001D6C")]
        public EquipmentBuildsStorage EquipmentBuildsStorage
        {
            [Token(Token = "0x600C981")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "17")]
            get
            {
                // Reimplemented token=0x0600C981 nativeRVA=0x6C36F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return null;
            }
        }

        [Token(Token = "0x17001D6D")]
        public MagBuildsStorage MagBuildsStorage
        {
            [Token(Token = "0x600C982")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "18")]
            get
            {
                // Reimplemented token=0x0600C982 nativeRVA=0x6C36F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return null;
            }
        }

        [Token(Token = "0x17001D6E")]
        public FinalsResponse FinalsResponse
        {
            [Token(Token = "0x600C983")]
            [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0", Slot = "19")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C983 nativeRVA=0x722DE0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.FinalsResponse__BackingField;
            }
        }

        [Token(Token = "0x17001D6F")]
        public SocialNetwork SocialNetwork
        {
            [Token(Token = "0x600C984")]
            [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50", Slot = "251")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C984 nativeRVA=0x722E50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.SocialNetwork__BackingField;
            }
            [Token(Token = "0x600C985")]
            [Address(RVA = "0x722E60", Offset = "0x721860", VA = "0x180722E60")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C985 token=0x600C985 RVA=0x722E60"); }
        }

        [Token(Token = "0x17001D70")]
        public bool IsFlushing
        {
            [Token(Token = "0x600C99F")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "158")]
            get
            {
                // Reimplemented token=0x0600C99F nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17001D71")]
        public EOperationQueueStatus QueueStatus
        {
            [Token(Token = "0x600C9A0")]
            [Address(RVA = "0x729B70", Offset = "0x728570", VA = "0x180729B70", Slot = "159")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C9A0 nativeRVA=0x729B70.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.QueueStatus__BackingField;
            }
            [Token(Token = "0x600C9A1")]
            [Address(RVA = "0x729B80", Offset = "0x728580", VA = "0x180729B80")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600C9A1 nativeRVA=0x729B80.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.QueueStatus__BackingField = value;
            }
        }

        [Token(Token = "0x17001D72")]
        public int InventoryGeneration
        {
            [Token(Token = "0x600C9A2")]
            [Address(RVA = "0x729BF0", Offset = "0x7285F0", VA = "0x180729BF0", Slot = "160")]
            get
            {
                // Reimplemented token=0x0600C9A2 nativeRVA=0x729BF0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._queueGeneration;
            }
        }

        [Token(Token = "0x17001D73")]
        public BindableEvent QueueStatusChanged
        {
            [Token(Token = "0x600C9A9")]
            [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0", Slot = "167")]
            get
            {
                // Reimplemented token=0x0600C9A9 nativeRVA=0x702DA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._queueStatusChanged;
            }
        }

        [Token(Token = "0x17001D74")]
        public Action<MongoID> ExamineRequestFailed
        {
            [Token(Token = "0x600C9AA")]
            [Address(RVA = "0x7231B0", Offset = "0x721BB0", VA = "0x1807231B0", Slot = "168")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C9AA nativeRVA=0x7231B0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ExamineRequestFailed__BackingField;
            }
            [Token(Token = "0x600C9AB")]
            [Address(RVA = "0x7231C0", Offset = "0x721BC0", VA = "0x1807231C0", Slot = "169")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9AB token=0x600C9AB RVA=0x7231C0"); }
        }

        [Token(Token = "0x17001D75")]
        public DateTime GetCurrentLocationTime
        {
            [Token(Token = "0x600C9AC")]
            [Address(RVA = "0x723220", Offset = "0x721C20", VA = "0x180723220", Slot = "117")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9AC token=0x600C9AC RVA=0x723220"); }
            [Token(Token = "0x600C9AD")]
            [Address(RVA = "0xA921D0", Offset = "0xA90BD0", VA = "0x180A921D0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9AD token=0x600C9AD RVA=0xA921D0"); }
        }

        [Token(Token = "0x17001D76")]
        public bool Destroyed
        {
            [Token(Token = "0x600C9B1")]
            [Address(RVA = "0x776F50", Offset = "0x775950", VA = "0x180776F50", Slot = "138")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C9B1 nativeRVA=0x776F50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Destroyed__BackingField;
            }
            [Token(Token = "0x600C9B2")]
            [Address(RVA = "0xA924F0", Offset = "0xA90EF0", VA = "0x180A924F0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600C9B2 nativeRVA=0xA924F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Destroyed__BackingField = value;
            }
        }

        [Token(Token = "0x17001D77")]
        public GlobalConfigurationResponse BackEndConfig
        {
            [Token(Token = "0x600C9B8")]
            [Address(RVA = "0x723300", Offset = "0x721D00", VA = "0x180723300", Slot = "201")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C9B8 nativeRVA=0x723300.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.BackEndConfig__BackingField;
            }
            [Token(Token = "0x600C9B9")]
            [Address(RVA = "0x723310", Offset = "0x721D10", VA = "0x180723310")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9B9 token=0x600C9B9 RVA=0x723310"); }
        }

        [Token(Token = "0x17001D78")]
        public SeasonRanksDataStorage SeasonRankDataStorage
        {
            [Token(Token = "0x600CA16")]
            [Address(RVA = "0x809540", Offset = "0x807F40", VA = "0x180809540", Slot = "109")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600CA16 nativeRVA=0x809540.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.SeasonRankDataStorage__BackingField;
            }
        }

        [Token(Token = "0x17001D79")]
        public bool IsLobbyConnectionEstablished
        {
            [Token(Token = "0x600CA2B")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "146")]
            get
            {
                // Reimplemented token=0x0600CA2B nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x1400024F")]
        public event Action<int, string> InventoryErrorHappened
        {
            [Token(Token = "0x600C8FD")]
            [Address(RVA = "0xA8BE80", Offset = "0xA8A880", VA = "0x180A8BE80", Slot = "4")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8FD token=0x600C8FD RVA=0xA8BE80"); }
            [Token(Token = "0x600C8FE")]
            [Address(RVA = "0xA8BF90", Offset = "0xA8A990", VA = "0x180A8BF90", Slot = "5")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8FE token=0x600C8FE RVA=0xA8BF90"); }
        }

        [Token(Token = "0x14000250")]
        public event Action<EBackendErrorCode, string> OnSessionError
        {
            [Token(Token = "0x600C8FF")]
            [Address(RVA = "0xA8C0A0", Offset = "0xA8AAA0", VA = "0x180A8C0A0", Slot = "142")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8FF token=0x600C8FF RVA=0xA8C0A0"); }
            [Token(Token = "0x600C900")]
            [Address(RVA = "0xA8C1B0", Offset = "0xA8ABB0", VA = "0x180A8C1B0", Slot = "143")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C900 token=0x600C900 RVA=0xA8C1B0"); }
        }

        [Token(Token = "0x14000251")]
        public event Action OnTransportLost
        {
            [Token(Token = "0x600C901")]
            [Address(RVA = "0xA8C2C0", Offset = "0xA8ACC0", VA = "0x180A8C2C0", Slot = "209")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C901 token=0x600C901 RVA=0xA8C2C0"); }
            [Token(Token = "0x600C902")]
            [Address(RVA = "0xA8C3B0", Offset = "0xA8ADB0", VA = "0x180A8C3B0", Slot = "210")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C902 token=0x600C902 RVA=0xA8C3B0"); }
        }

        [Token(Token = "0x14000252")]
        public event Action OnTransportRestored
        {
            [Token(Token = "0x600C903")]
            [Address(RVA = "0xA8C4A0", Offset = "0xA8AEA0", VA = "0x180A8C4A0", Slot = "211")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C903 token=0x600C903 RVA=0xA8C4A0"); }
            [Token(Token = "0x600C904")]
            [Address(RVA = "0xA8C590", Offset = "0xA8AF90", VA = "0x180A8C590", Slot = "212")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C904 token=0x600C904 RVA=0xA8C590"); }
        }

        [Token(Token = "0x14000253")]
        public event Action<IInventoryWarning> InventoryWarningHappened
        {
            [Token(Token = "0x600C905")]
            [Address(RVA = "0xA8C680", Offset = "0xA8B080", VA = "0x180A8C680", Slot = "6")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C905 token=0x600C905 RVA=0xA8C680"); }
            [Token(Token = "0x600C906")]
            [Address(RVA = "0xA8C790", Offset = "0xA8B190", VA = "0x180A8C790", Slot = "7")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C906 token=0x600C906 RVA=0xA8C790"); }
        }

        [Token(Token = "0x14000254")]
        public event Action ProfileRecoveryRequired
        {
            [Token(Token = "0x600C9A3")]
            [Address(RVA = "0xA91EF0", Offset = "0xA908F0", VA = "0x180A91EF0", Slot = "161")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9A3 token=0x600C9A3 RVA=0xA91EF0"); }
            [Token(Token = "0x600C9A4")]
            [Address(RVA = "0xA91FF0", Offset = "0xA909F0", VA = "0x180A91FF0", Slot = "162")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9A4 token=0x600C9A4 RVA=0xA91FF0"); }
        }

        [Token(Token = "0x14000255")]
        public event Action<WsPushNotificationMessage> OnLobbyPushNotificationReceived
        {
            [Token(Token = "0x600CA2C")]
            [Address(RVA = "0xA96800", Offset = "0xA95200", VA = "0x180A96800", Slot = "144")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA2C token=0x600CA2C RVA=0xA96800"); }
            [Token(Token = "0x600CA2D")]
            [Address(RVA = "0xA96920", Offset = "0xA95320", VA = "0x180A96920", Slot = "145")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA2D token=0x600CA2D RVA=0xA96920"); }
        }

        [Token(Token = "0x600C8EF")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "8")]
        public string GetPhpSessionId()
        {
            // Reimplemented token=0x0600C8EF nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }

        [Token(Token = "0x600C907")]
        [Address(RVA = "0xA8C8A0", Offset = "0xA8B2A0", VA = "0x180A8C8A0")]
        public ClientBackendSessionEmulator(ClientBackEndEmulator backEnd, bool downloadTemplatesFromFile = true)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C907 token=0x600C907 RVA=0xA8C8A0");
        }

        [Token(Token = "0x600C922")]
        [Address(RVA = "0xA8CFD0", Offset = "0xA8B9D0", VA = "0x180A8CFD0", Slot = "33")]
        public ProfileStatus GetProfileStatus(bool isPet)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C922 token=0x600C922 RVA=0xA8CFD0");
        }

        [Token(Token = "0x600C923")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "195")]
        public Profile GetProfileBySide(ESideType side)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C923 token=0x600C923 RVA=0x6C36F0");
        }

        [Token(Token = "0x600C924")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "194")]
        public string GetSessionId(bool isPet)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C924 token=0x600C924 RVA=0xA8D1C0");
        }

        [Token(Token = "0x600C927")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "150")]
        public void ClearProfileUpdaters()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C927 token=0x600C927 RVA=0x6C2000");
        }

        [Token(Token = "0x600C928")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "149")]
        public void RegisterProfileUpdater(string profileId, IProfileUpdatesHandler profileUpdater)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C928 token=0x600C928 RVA=0x6C2000");
        }

        [Token(Token = "0x600C929")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
        public void RegisterCaptchaHandler(ICaptchaHandler captchaHandler)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C929 token=0x600C929 RVA=0x6C2000");
        }

        [Token(Token = "0x600C92A")]
        [Address(RVA = "0xA8D1E0", Offset = "0xA8BBE0", VA = "0x180A8D1E0", Slot = "231")]
        public Task<Result<ECaptchaResult>> RequestCaptcha()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C92A token=0x600C92A RVA=0xA8D1E0");
        }

        [Token(Token = "0x600C92B")]
        [Address(RVA = "0xA8D300", Offset = "0xA8BD00", VA = "0x180A8D300", Slot = "178")]
        public Task<AvailableCustomizationsResponse> GetAvailableCustomizationsStorage()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C92B token=0x600C92B RVA=0xA8D300");
        }

        [Token(Token = "0x600C92C")]
        [Address(RVA = "0xA8D410", Offset = "0xA8BE10", VA = "0x180A8D410", Slot = "180")]
        public void ChangeNickname(string profileId, string nickname, Callback<ChangeNicknameStatus> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C92C token=0x600C92C RVA=0xA8D410");
        }

        [Token(Token = "0x600C92D")]
        [Address(RVA = "0xA8D460", Offset = "0xA8BE60", VA = "0x180A8D460", Slot = "181")]
        public Task ValidateNickname(string profileNickname)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C92D token=0x600C92D RVA=0xA8D460");
        }

        [Token(Token = "0x600C92E")]
        [Address(RVA = "0xA8D570", Offset = "0xA8BF70", VA = "0x180A8D570", Slot = "182")]
        public Task<string> GetReservedNickname()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C92E token=0x600C92E RVA=0xA8D570");
        }

        [Token(Token = "0x600C92F")]
        [Address(RVA = "0xA8D680", Offset = "0xA8C080", VA = "0x180A8D680", Slot = "148")]
        public Task<IResult> CreateProfile(
            EPlayerSide profileSide,
            string profileNickname,
            string headId,
            string voiceId,
            IReadOnlyCollection<MongoID> selectedPerkIds
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C92F token=0x600C92F RVA=0xA8D680");
        }

        [Token(Token = "0x600C930")]
        [Address(RVA = "0xA8D750", Offset = "0xA8C150", VA = "0x180A8D750", Slot = "206")]
        public Task SendDisconnectEvent(string profileId, string clientHost, string serverHost)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C930 token=0x600C930 RVA=0xA8D750");
        }

        [Token(Token = "0x600C931")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "207")]
        public void StartKeepAliveCoroutine(int keepAliveInterval, bool keepAliveStaticInterval)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C931 token=0x600C931 RVA=0x6C2000");
        }

        [Token(Token = "0x600C932")]
        [Address(RVA = "0xA8D7F0", Offset = "0xA8C1F0", VA = "0x180A8D7F0", Slot = "213")]
        public Task<bool> ProbeBackend()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C932 token=0x600C932 RVA=0xA8D7F0");
        }

        [Token(Token = "0x600C933")]
        [Address(RVA = "0xA8D850", Offset = "0xA8C250", VA = "0x180A8D850", Slot = "214")]
        public Task WaitForTransportRestoreAsync()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C933 token=0x600C933 RVA=0xA8D850");
        }

        [Token(Token = "0x600C934")]
        [Address(RVA = "0xA8D8F0", Offset = "0xA8C2F0", VA = "0x180A8D8F0", Slot = "139")]
        public Task<ItemTemplates> GetTemplates(ItemTemplates defaultValueInCaseOfCache)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C934 token=0x600C934 RVA=0xA8D8F0");
        }

        [Token(Token = "0x600C935")]
        [Address(RVA = "0xA8DAB0", Offset = "0xA8C4B0", VA = "0x180A8DAB0", Slot = "141")]
        public Task<Dictionary<MongoID, BaseCustomizationItem>> GetAllCustomizations(
            [Optional] Dictionary<MongoID, BaseCustomizationItem> returnInCaseOfCache
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C935 token=0x600C935 RVA=0xA8DAB0");
        }

        [Token(Token = "0x600C936")]
        [Address(RVA = "0xA8DC70", Offset = "0xA8C670", VA = "0x180A8DC70", Slot = "300")]
        public Task<Result<AutoStartQuestsDTO>> SendQuestComplete(string questId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C936 token=0x600C936 RVA=0xA8DC70");
        }

        [Token(Token = "0x600C937")]
        [Address(RVA = "0xA8DE10", Offset = "0xA8C810", VA = "0x180A8DE10", Slot = "301")]
        public Task<Result<AutoStartQuestsDTO>> SendQuestFail(string questId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C937 token=0x600C937 RVA=0xA8DE10");
        }

        [Token(Token = "0x600C938")]
        [Address(RVA = "0xA8DFB0", Offset = "0xA8C9B0", VA = "0x180A8DFB0", Slot = "140")]
        public void AddNotificationToHandle(string notificationType, Action<string> action)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C938 token=0x600C938 RVA=0xA8DFB0");
        }

        [Token(Token = "0x600C939")]
        [Address(RVA = "0xA8DFF0", Offset = "0xA8C9F0", VA = "0x180A8DFF0", Slot = "203")]
        public Task<HandbookInfo<HandbookData>> RequestHandbookInfo([Optional] HandbookInfo<HandbookData> returnInCaseOfCache)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C939 token=0x600C939 RVA=0xA8DFF0");
        }

        [Token(Token = "0x600C93A")]
        [Address(RVA = "0xA8E090", Offset = "0xA8CA90", VA = "0x180A8E090", Slot = "226")]
        public Task<IResult> RequestBuilds()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C93A token=0x600C93A RVA=0xA8E090");
        }

        [Token(Token = "0x600C93B")]
        [Address(RVA = "0xA8E160", Offset = "0xA8CB60", VA = "0x180A8E160", Slot = "227")]
        public Task<IResult> SaveMagBuild(MagPreset preset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C93B token=0x600C93B RVA=0xA8E160");
        }

        [Token(Token = "0x600C93C")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "228")]
        public Task SendMetricsJson(string output, string error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C93C token=0x600C93C RVA=0x6C36F0");
        }

        [Token(Token = "0x600C93D")]
        [Address(RVA = "0xA8E230", Offset = "0xA8CC30", VA = "0x180A8E230", Slot = "229")]
        public Task<Profile> GetTutorialProfile()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C93D token=0x600C93D RVA=0xA8E230");
        }

        [Token(Token = "0x600C93E")]
        [Address(RVA = "0xA8E270", Offset = "0xA8CC70", VA = "0x180A8E270", Slot = "171")]
        public Task<bool> WaitForProfileStatus(EProfileStatus status, EProfileStatus interruptStatus, bool isPet)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C93E token=0x600C93E RVA=0xA8E270");
        }

        [Token(Token = "0x600C93F")]
        [Address(RVA = "0xA8E2B0", Offset = "0xA8CCB0", VA = "0x180A8E2B0", Slot = "172")]
        public void RefreshProfileStatuses(bool isPet, [Optional] Callback<ProfileStatus[]> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C93F token=0x600C93F RVA=0xA8E2B0");
        }

        [Token(Token = "0x600C940")]
        [Address(RVA = "0xA8E440", Offset = "0xA8CE40", VA = "0x180A8E440", Slot = "34")]
        public Task<LocationSettings> GetLevelSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C940 token=0x600C940 RVA=0xA8E440");
        }

        [Token(Token = "0x600C941")]
        [Address(RVA = "0xA8E630", Offset = "0xA8D030", VA = "0x180A8E630", Slot = "11")]
        public Task<SelectProfileResponse> SetMainProfile(Profile profile, [Optional] CancellationToken cancellationToken)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C941 token=0x600C941 RVA=0xA8E630");
        }

        [Token(Token = "0x600C942")]
        [Address(RVA = "0xA8ED10", Offset = "0xA8D710", VA = "0x180A8ED10", Slot = "12")]
        public Task GetProfiles([Optional] CancellationToken cancellationToken)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C942 token=0x600C942 RVA=0xA8ED10");
        }

        [Token(Token = "0x600C943")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "170")]
        public void ChangeProfileStatus(ProfileStatus status)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C943 token=0x600C943 RVA=0x6C2000");
        }

        [Token(Token = "0x600C944")]
        [Address(RVA = "0xA8EF70", Offset = "0xA8D970", VA = "0x180A8EF70", Slot = "120")]
        public void GetRaidReadyStatus(object readyStatusParams, Callback<MatchmakerPlayersStatus> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C944 token=0x600C944 RVA=0xA8EF70");
        }

        [Token(Token = "0x600C945")]
        [Address(RVA = "0xA8F080", Offset = "0xA8DA80", VA = "0x180A8F080", Slot = "183")]
        public void SendClientProfileSettings(
            bool? groupInvitesRestrict,
            EMemberCategory? selectedIcon,
            Callback callback,
            [Optional] EGameMode? prestigeGameMode
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C945 token=0x600C945 RVA=0xA8F080");
        }

        [Token(Token = "0x600C946")]
        [Address(RVA = "0xA8F110", Offset = "0xA8DB10", VA = "0x180A8F110", Slot = "121")]
        public void SendGroupInvite(string accountId, bool inLobby, Callback<GroupInviteResponse> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C946 token=0x600C946 RVA=0xA8F110");
        }

        [Token(Token = "0x600C947")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "122")]
        public void CancelInvite(string requestId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C947 token=0x600C947 RVA=0x7C9540");
        }

        [Token(Token = "0x600C948")]
        [Address(RVA = "0xA8F150", Offset = "0xA8DB50", VA = "0x180A8F150", Slot = "123")]
        public Task<IResult> CancelAllInvites()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C948 token=0x600C948 RVA=0xA8F150");
        }

        [Token(Token = "0x600C949")]
        [Address(RVA = "0xA8F200", Offset = "0xA8DC00", VA = "0x180A8F200", Slot = "124")]
        public void AcceptGroupInvite(string requestId, Callback<GroupPlayer[]> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C949 token=0x600C949 RVA=0xA8F200");
        }

        [Token(Token = "0x600C94A")]
        [Address(RVA = "0xA8F310", Offset = "0xA8DD10", VA = "0x180A8F310", Slot = "125")]
        public void GetGroupStatus(Callback<MatchmakerGroupStatus<RaidSettings>> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C94A token=0x600C94A RVA=0xA8F310");
        }

        [Token(Token = "0x600C94B")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "126")]
        public void DeclineGroupInvite(string requestId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C94B token=0x600C94B RVA=0x7C9540");
        }

        [Token(Token = "0x600C94C")]
        [Address(RVA = "0xA8F420", Offset = "0xA8DE20", VA = "0x180A8F420", Slot = "127")]
        public void SetReadyRaidStatus(Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C94C token=0x600C94C RVA=0xA8F420");
        }

        [Token(Token = "0x600C94D")]
        [Address(RVA = "0xA8F420", Offset = "0xA8DE20", VA = "0x180A8F420", Slot = "128")]
        public void SetNotReadyReadyStatus(Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C94D token=0x600C94D RVA=0xA8F420");
        }

        [Token(Token = "0x600C94E")]
        [Address(RVA = "0xA8F420", Offset = "0xA8DE20", VA = "0x180A8F420", Slot = "129")]
        public void DisbandRaidGroup(Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C94E token=0x600C94E RVA=0xA8F420");
        }

        [Token(Token = "0x600C94F")]
        [Address(RVA = "0xA8F4A0", Offset = "0xA8DEA0", VA = "0x180A8F4A0", Slot = "130")]
        public Task<IResult> LeaveMatchmakerGroup()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C94F token=0x600C94F RVA=0xA8F4A0");
        }

        [Token(Token = "0x600C950")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "131")]
        public void RemovePlayerFromGroup(string profileAid, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C950 token=0x600C950 RVA=0x7C9540");
        }

        [Token(Token = "0x600C951")]
        [Address(RVA = "0xA8F550", Offset = "0xA8DF50", VA = "0x180A8F550", Slot = "133")]
        public Task<IResult> ExitFromMatchmakerGroupMenu()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C951 token=0x600C951 RVA=0xA8F550");
        }

        [Token(Token = "0x600C952")]
        [Address(RVA = "0xA8F600", Offset = "0xA8E000", VA = "0x180A8F600", Slot = "132")]
        public void TransferGroupLeadership(string profileAid, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C952 token=0x600C952 RVA=0xA8F600");
        }

        [Token(Token = "0x600C953")]
        [Address(RVA = "0xA8F640", Offset = "0xA8E040", VA = "0x180A8F640", Slot = "184")]
        public Task<MatchingData> StartGameGroupLeader(string groupId, bool isPet)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C953 token=0x600C953 RVA=0xA8F640");
        }

        [Token(Token = "0x600C954")]
        [Address(RVA = "0xA8F680", Offset = "0xA8E080", VA = "0x180A8F680", Slot = "185")]
        public Task<MatchingData> StartGameGroupPlayer(string groupId, bool isPet)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C954 token=0x600C954 RVA=0xA8F680");
        }

        [Token(Token = "0x600C955")]
        [Address(RVA = "0xA8F6C0", Offset = "0xA8E0C0", VA = "0x180A8F6C0", Slot = "186")]
        public Task<IResult> CancelGameSearching(bool isPet)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C955 token=0x600C955 RVA=0xA8F6C0");
        }

        [Token(Token = "0x600C956")]
        [Address(RVA = "0xA8F700", Offset = "0xA8E100", VA = "0x180A8F700", Slot = "134")]
        public Task<IResult> StartLookingForGroup()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C956 token=0x600C956 RVA=0xA8F700");
        }

        [Token(Token = "0x600C957")]
        [Address(RVA = "0xA8F740", Offset = "0xA8E140", VA = "0x180A8F740", Slot = "135")]
        public Task<IResult> StopLookingForGroup()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C957 token=0x600C957 RVA=0xA8F740");
        }

        [Token(Token = "0x600C958")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "287")]
        public bool PlayerAlreadyReported(string playerId, EReportType reportType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C958 token=0x600C958 RVA=0x6C3680");
        }

        [Token(Token = "0x600C959")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "13")]
        public bool OfferAlreadyReported(long offerId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C959 token=0x600C959 RVA=0x6C3680");
        }

        [Token(Token = "0x600C95A")]
        [Address(RVA = "0xA8F780", Offset = "0xA8E180", VA = "0x180A8F780", Slot = "254")]
        public Task<Result<ChatRoomInformation[]>> ChatGetDialogList(int limit, int offset)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C95A token=0x600C95A RVA=0xA8F780");
        }

        [Token(Token = "0x600C95B")]
        [Address(RVA = "0xA8B1A0", Offset = "0xA89BA0", VA = "0x180A8B1A0", Slot = "255")]
        public void ChatCreateGroupDialog(string chatName, string[] groupMembers, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C95B token=0x600C95B RVA=0xA8B1A0");
        }

        [Token(Token = "0x600C95C")]
        [Address(RVA = "0xA8F920", Offset = "0xA8E320", VA = "0x180A8F920", Slot = "256")]
        public void ChatSendMessage(string id, int type, string text, string replyTo, Callback<string> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C95C token=0x600C95C RVA=0xA8F920");
        }

        [Token(Token = "0x600C95D")]
        [Address(RVA = "0xA8FA40", Offset = "0xA8E440", VA = "0x180A8FA40", Slot = "257")]
        public void ChatDeleteMessage(string dialogId, string messageId, Callback<string> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C95D token=0x600C95D RVA=0xA8FA40");
        }

        [Token(Token = "0x600C95E")]
        [Address(RVA = "0xA8FB70", Offset = "0xA8E570", VA = "0x180A8FB70", Slot = "258")]
        public Task<bool> ChatDeleteAllMessages(string dialogId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C95E token=0x600C95E RVA=0xA8FB70");
        }

        [Token(Token = "0x600C95F")]
        [Address(RVA = "0xA8FBD0", Offset = "0xA8E5D0", VA = "0x180A8FBD0", Slot = "259")]
        public Task<bool> DeleteDialog(string dialogId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C95F token=0x600C95F RVA=0xA8FBD0");
        }

        [Token(Token = "0x600C960")]
        [Address(RVA = "0xA8FC30", Offset = "0xA8E630", VA = "0x180A8FC30", Slot = "260")]
        public void ChatGetDialogMessages(string id, int type, int limit, double time, Callback<ChatMessagesList> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C960 token=0x600C960 RVA=0xA8FC30");
        }

        [Token(Token = "0x600C961")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "261")]
        public void PinDialog(string dialogId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C961 token=0x600C961 RVA=0x7C9540");
        }

        [Token(Token = "0x600C962")]
        [Address(RVA = "0xA8FD40", Offset = "0xA8E740", VA = "0x180A8FD40", Slot = "263")]
        public void AllAttachmentsFromDialog(string dialogId, Callback<ChatMessagesList> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C962 token=0x600C962 RVA=0xA8FD40");
        }

        [Token(Token = "0x600C963")]
        [Address(RVA = "0xA8FE50", Offset = "0xA8E850", VA = "0x180A8FE50", Slot = "265")]
        public Task<bool> RedeemProfileRewards(ChatMessageProfileEvent[] rewards)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C963 token=0x600C963 RVA=0xA8FE50");
        }

        [Token(Token = "0x600C964")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "262")]
        public void UnpinDialog(string dialogId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C964 token=0x600C964 RVA=0x7C9540");
        }

        [Token(Token = "0x600C965")]
        [Address(RVA = "0xA8FEB0", Offset = "0xA8E8B0", VA = "0x180A8FEB0", Slot = "264")]
        public void GetDialogInformation(string dialogId, Callback<ChatRoomInformation> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C965 token=0x600C965 RVA=0xA8FEB0");
        }

        [Token(Token = "0x600C966")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "266")]
        public void MutePlayer(string uid, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C966 token=0x600C966 RVA=0x7C9540");
        }

        [Token(Token = "0x600C967")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "267")]
        public void UnmutePlayer(string uid, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C967 token=0x600C967 RVA=0x7C9540");
        }

        [Token(Token = "0x600C968")]
        [Address(RVA = "0xA8B1A0", Offset = "0xA89BA0", VA = "0x180A8B1A0", Slot = "268")]
        public void InviteToDialogue(string dialogId, string[] uid, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C968 token=0x600C968 RVA=0xA8B1A0");
        }

        [Token(Token = "0x600C969")]
        [Address(RVA = "0xA8B1A0", Offset = "0xA89BA0", VA = "0x180A8B1A0", Slot = "269")]
        public void RemoveFromDialogue(string dialogId, string uid, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C969 token=0x600C969 RVA=0xA8B1A0");
        }

        [Token(Token = "0x600C96A")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "270")]
        public void LeaveChatDialogue(string dialogId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C96A token=0x600C96A RVA=0x7C9540");
        }

        [Token(Token = "0x600C96B")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "271")]
        public void ChatReadDialogues(string[] dialogs, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C96B token=0x600C96B RVA=0x7C9540");
        }

        [Token(Token = "0x600C96C")]
        [Address(RVA = "0xA8FFC0", Offset = "0xA8E9C0", VA = "0x180A8FFC0", Slot = "272")]
        public void FindAccountByNickname(string nickname, Callback<UpdatableChatMember[]> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C96C token=0x600C96C RVA=0xA8FFC0");
        }

        [Token(Token = "0x600C96D")]
        [Address(RVA = "0xA900D0", Offset = "0xA8EAD0", VA = "0x180A900D0", Slot = "273")]
        public Task<Result<ChatContacts>> GetFriendsList()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C96D token=0x600C96D RVA=0xA900D0");
        }

        [Token(Token = "0x600C96E")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "274")]
        public void RemoveFromFriendsList(string id, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C96E token=0x600C96E RVA=0x7C9540");
        }

        [Token(Token = "0x600C96F")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "275")]
        public void PinFriend(string friendId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C96F token=0x600C96F RVA=0x7C9540");
        }

        [Token(Token = "0x600C970")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "276")]
        public void UnpinFriend(string friendId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C970 token=0x600C970 RVA=0x7C9540");
        }

        [Token(Token = "0x600C971")]
        [Address(RVA = "0xA90240", Offset = "0xA8EC40", VA = "0x180A90240", Slot = "277")]
        public void SendFriendRequest(string id, Callback<FriendsRequestResponse> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C971 token=0x600C971 RVA=0xA90240");
        }

        [Token(Token = "0x600C972")]
        [Address(RVA = "0xA90290", Offset = "0xA8EC90", VA = "0x180A90290", Slot = "278")]
        public Task<IResult> CancelFriendRequest(string profileId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C972 token=0x600C972 RVA=0xA90290");
        }

        [Token(Token = "0x600C973")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "279")]
        public void AcceptFriendRequest(string profileId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C973 token=0x600C973 RVA=0x7C9540");
        }

        [Token(Token = "0x600C974")]
        [Address(RVA = "0xA902D0", Offset = "0xA8ECD0", VA = "0x180A902D0", Slot = "280")]
        public Task<IResult> AcceptAllFriendRequests()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C974 token=0x600C974 RVA=0xA902D0");
        }

        [Token(Token = "0x600C975")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "281")]
        public void DeclineFriendRequest(string profileId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C975 token=0x600C975 RVA=0x7C9540");
        }

        [Token(Token = "0x600C976")]
        [Address(RVA = "0xA8B1A0", Offset = "0xA89BA0", VA = "0x180A8B1A0", Slot = "282")]
        public void TransferChatLeadership(string dialogId, string uid, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C976 token=0x600C976 RVA=0xA8B1A0");
        }

        [Token(Token = "0x600C977")]
        [Address(RVA = "0xA90310", Offset = "0xA8ED10", VA = "0x180A90310", Slot = "250")]
        public Task<Texture2D> LoadTextureMain(string url)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C977 token=0x600C977 RVA=0xA90310");
        }

        [Token(Token = "0x600C986")]
        [Address(RVA = "0xA90910", Offset = "0xA8F310", VA = "0x180A90910", Slot = "244")]
        private Trader EFT_002ETrading_002EITradingSession_002EGetTrader(string traderId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C986 token=0x600C986 RVA=0xA90910");
        }

        [Token(Token = "0x600C987")]
        [Address(RVA = "0xA90A40", Offset = "0xA8F440", VA = "0x180A90A40", Slot = "20")]
        public void RagfairAddOffer(bool sellInOnePiece, string[] items, BarterTemplate[] requirements, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C987 token=0x600C987 RVA=0xA90A40");
        }

        [Token(Token = "0x600C988")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "21")]
        public void RagfairRemoveOffer(string offerId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C988 token=0x600C988 RVA=0x7C9540");
        }

        [Token(Token = "0x600C989")]
        [Address(RVA = "0xA90A40", Offset = "0xA8F440", VA = "0x180A90A40", Slot = "22")]
        public void RagfairRenewOffer(string offerId, bool priority, int renewalTime, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C989 token=0x600C989 RVA=0xA90A40");
        }

        [Token(Token = "0x600C98A")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540")]
        public void RagfairPurchaseOffers(CommoditiesToPurchase commodities, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C98A token=0x600C98A RVA=0x7C9540");
        }

        [Token(Token = "0x600C98B")]
        [Address(RVA = "0xA90AC0", Offset = "0xA8F4C0", VA = "0x180A90AC0", Slot = "23")]
        public Task<IResult> RagfairPurchaseOffers(CommoditiesToPurchase commodities)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C98B token=0x600C98B RVA=0xA90AC0");
        }

        [Token(Token = "0x600C98C")]
        [Address(RVA = "0xA90B90", Offset = "0xA8F590", VA = "0x180A90B90", Slot = "26")]
        public Task<Result<CaptchaData>> GetCaptcha()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C98C token=0x600C98C RVA=0xA90B90");
        }

        [Token(Token = "0x600C98D")]
        [Address(RVA = "0xA90D00", Offset = "0xA8F700", VA = "0x180A90D00", Slot = "27")]
        public Task<Result<CaptchaValidation>> ValidateCaptcha(IEnumerable<string> items, string captchaType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C98D token=0x600C98D RVA=0xA90D00");
        }

        [Token(Token = "0x600C98E")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "25")]
        public void RagfairReportOffer(long offerId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C98E token=0x600C98E RVA=0x7C9540");
        }

        [Token(Token = "0x600C98F")]
        [Address(RVA = "0xA90E70", Offset = "0xA8F870", VA = "0x180A90E70", Slot = "24")]
        public void RagfairGetPrices(Callback<Dictionary<string, float>> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C98F token=0x600C98F RVA=0xA90E70");
        }

        [Token(Token = "0x600C990")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "28")]
        public Task<Result<OffersList>> GetOffers(
            int page,
            int limit,
            int sortType,
            bool direction,
            int currency,
            int priceFrom,
            int priceTo,
            int quantityFrom,
            int quantityTo,
            int conditionFrom,
            int conditionTo,
            bool oneHourExpiration,
            bool removeBartering,
            int offerOwnerType,
            bool onlyFunctional,
            string handbookId,
            string linkedSearchId,
            string neededSearchId,
            Dictionary<string, int> buildItems,
            int buildCount,
            bool updateOfferCount
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C990 token=0x600C990 RVA=0x6C36F0");
        }

        [Token(Token = "0x600C991")]
        [Address(RVA = "0xA90F80", Offset = "0xA8F980", VA = "0x180A90F80", Slot = "29")]
        public void GetMarketPrices(string templateId, Callback<ItemMarketPrices> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C991 token=0x600C991 RVA=0xA90F80");
        }

        [Token(Token = "0x600C992")]
        [Address(RVA = "0xA91090", Offset = "0xA8FA90", VA = "0x180A91090", Slot = "30")]
        public void FindById(long id, Callback<Offer> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C992 token=0x600C992 RVA=0xA91090");
        }

        [Token(Token = "0x600C993")]
        [Address(RVA = "0x7C9540", Offset = "0x7C7F40", VA = "0x1807C9540", Slot = "157")]
        public void ReadEncyclopedia(string[] ids, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C993 token=0x600C993 RVA=0x7C9540");
        }

        [Token(Token = "0x600C994")]
        [Address(RVA = "0xA911A0", Offset = "0xA8FBA0", VA = "0x180A911A0", Slot = "246")]
        public Task<IResult> RepairItemsByTrader(string traderId, RepairItem repairItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C994 token=0x600C994 RVA=0xA911A0");
        }

        [Token(Token = "0x600C995")]
        [Address(RVA = "0xA91270", Offset = "0xA8FC70", VA = "0x180A91270", Slot = "116")]
        public Task<IResult> RepairItemsByRepairKit(RepairItem[] repairKitsInfo, string targetItemId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C995 token=0x600C995 RVA=0xA91270");
        }

        [Token(Token = "0x600C996")]
        [Address(RVA = "0xA91340", Offset = "0xA8FD40", VA = "0x180A91340", Slot = "68")]
        public Task<IResult> Unpack(string targetItemId, string profileId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C996 token=0x600C996 RVA=0xA91340");
        }

        [Token(Token = "0x600C997")]
        [Address(RVA = "0xA91410", Offset = "0xA8FE10", VA = "0x180A91410")]
        public Task<SelectProfileResponse> SelectProfile(string profileId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C997 token=0x600C997 RVA=0xA91410");
        }

        [Token(Token = "0x600C998")]
        [Address(RVA = "0xA91660", Offset = "0xA90060", VA = "0x180A91660", Slot = "187")]
        public Task<bool> IsMatchingAvailable()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C998 token=0x600C998 RVA=0xA91660");
        }

        [Token(Token = "0x600C999")]
        [Address(RVA = "0xA916C0", Offset = "0xA900C0", VA = "0x180A916C0", Slot = "188")]
        public Task<MatchingData> StartMatching(
            string locationId,
            bool isPet,
            EDateTime dateTime,
            string keyId,
            Action<int> estimateTimeSetter
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C999 token=0x600C999 RVA=0xA916C0");
        }

        [Token(Token = "0x600C99A")]
        [Address(RVA = "0xA91900", Offset = "0xA90300", VA = "0x180A91900")]
        [IteratorStateMachine(typeof(_003CStartMatchingEnumerator_003Ed__241))]
        private IEnumerator StartMatchingEnumerator(string locationId, bool isPet, Callback<MatchingData> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C99A token=0x600C99A RVA=0xA91900");
        }

        [Token(Token = "0x600C99B")]
        [Address(RVA = "0xA91A70", Offset = "0xA90470", VA = "0x180A91A70", Slot = "190")]
        public Task AbortMatchingAsync(bool isPet)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C99B token=0x600C99B RVA=0xA91A70");
        }

        [Token(Token = "0x600C99C")]
        [Address(RVA = "0xA91D50", Offset = "0xA90750", VA = "0x180A91D50", Slot = "189")]
        public void AbortMatching(bool isPet, Callback callback, bool ignoreCallbacks = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C99C token=0x600C99C RVA=0xA91D50");
        }

        [Token(Token = "0x600C99D")]
        [Address(RVA = "0xA91E70", Offset = "0xA90870", VA = "0x180A91E70", Slot = "153")]
        public void SendOperationRightNow(object operation, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C99D token=0x600C99D RVA=0xA91E70");
        }

        [Token(Token = "0x600C99E")]
        [Address(RVA = "0xA91EB0", Offset = "0xA908B0", VA = "0x180A91EB0", Slot = "156")]
        public void SendOperationQueued(object operation, Action<Callback> execute, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C99E token=0x600C99E RVA=0xA91EB0");
        }

        [Token(Token = "0x600C9A5")]
        [Address(RVA = "0xA920F0", Offset = "0xA90AF0", VA = "0x180A920F0", Slot = "163")]
        public void RequireProfileRecovery()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9A5 token=0x600C9A5 RVA=0xA920F0");
        }

        [Token(Token = "0x600C9A6")]
        [Address(RVA = "0xA92140", Offset = "0xA90B40", VA = "0x180A92140", Slot = "164")]
        public int BeginProfileRecovery()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9A6 token=0x600C9A6 RVA=0xA92140");
        }

        [Token(Token = "0x600C9A7")]
        [Address(RVA = "0xA92180", Offset = "0xA90B80", VA = "0x180A92180", Slot = "165")]
        public void PrepareProfileRecovery(int generation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9A7 token=0x600C9A7 RVA=0xA92180");
        }

        [Token(Token = "0x600C9A8")]
        [Address(RVA = "0xA921A0", Offset = "0xA90BA0", VA = "0x180A921A0", Slot = "166")]
        public void CompleteProfileRecovery(int generation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9A8 token=0x600C9A8 RVA=0xA921A0");
        }

        [Token(Token = "0x600C9AE")]
        [Address(RVA = "0xA921E0", Offset = "0xA90BE0", VA = "0x180A921E0", Slot = "35")]
        public Task<WeatherResponse> WeatherRequest()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9AE token=0x600C9AE RVA=0xA921E0");
        }

        [Token(Token = "0x600C9AF")]
        [Address(RVA = "0xA92290", Offset = "0xA90C90", VA = "0x180A92290", Slot = "36")]
        public Task<LocationWeatherTime> GetWeatherAndTime()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9AF token=0x600C9AF RVA=0xA92290");
        }

        [Token(Token = "0x600C9B0")]
        [Address(RVA = "0xA924A0", Offset = "0xA90EA0", VA = "0x180A924A0", Slot = "198")]
        public void CreateNotifierChannel(Callback<NotifierParams> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9B0 token=0x600C9B0 RVA=0xA924A0");
        }

        [Token(Token = "0x600C9B3")]
        [Address(RVA = "0xA92500", Offset = "0xA90F00", VA = "0x180A92500")]
        public void Destroy()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9B3 token=0x600C9B3 RVA=0xA92500");
        }

        [Token(Token = "0x600C9B4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "154")]
        public void TrySendCommands()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9B4 token=0x600C9B4 RVA=0x6C2000");
        }

        [Token(Token = "0x600C9B5")]
        [Address(RVA = "0xA927E0", Offset = "0xA911E0", VA = "0x180A927E0", Slot = "155")]
        public Task<IResult> FlushOperationQueue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9B5 token=0x600C9B5 RVA=0xA927E0");
        }

        [Token(Token = "0x600C9B6")]
        [AsyncStateMachine(typeof(_003CGetGlobalConfig_003Ed__285<>))]
        public Task<T> GetGlobalConfig<T>()
            where T : GlobalConfigurationResponse
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9B6 token=0x600C9B6 RVA=unavailable");
        }

        [Token(Token = "0x600C9B7")]
        [Address(RVA = "0xA92950", Offset = "0xA91350", VA = "0x180A92950", Slot = "200")]
        public Task<ClientSettingsResponse> GetClientSettingsConfig()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9B7 token=0x600C9B7 RVA=0xA92950");
        }

        [Token(Token = "0x600C9BA")]
        [Address(RVA = "0xA92A60", Offset = "0xA91460", VA = "0x180A92A60", Slot = "289")]
        private Task<List<QuestTemplate>> EFT_002EIQuestSession_002ERequestQuestsTemplates(bool withCompleted)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9BA token=0x600C9BA RVA=0xA92A60");
        }

        [Token(Token = "0x600C9BB")]
        [Address(RVA = "0xA92AA0", Offset = "0xA914A0", VA = "0x180A92AA0", Slot = "290")]
        private Task<Dictionary<string, string[]>> EFT_002EIQuestSession_002ERequestQuestChains()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9BB token=0x600C9BB RVA=0xA92AA0");
        }

        [Token(Token = "0x600C9BC")]
        [Address(RVA = "0xA92B70", Offset = "0xA91570", VA = "0x180A92B70", Slot = "291")]
        private Task<RepeatableQuestsRange[]> EFT_002EIQuestSession_002EGetDailyQuests()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9BC token=0x600C9BC RVA=0xA92B70");
        }

        [Token(Token = "0x600C9BD")]
        [Address(RVA = "0xA92BB0", Offset = "0xA915B0", VA = "0x180A92BB0", Slot = "292")]
        private Task<IResult> EFT_002EIQuestSession_002EQuestChange(string qid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9BD token=0x600C9BD RVA=0xA92BB0");
        }

        [Token(Token = "0x600C9BE")]
        [Address(RVA = "0xA92BF0", Offset = "0xA915F0", VA = "0x180A92BF0", Slot = "293")]
        private Task<IResult> EFT_002EIQuestSession_002EQuestAccept(string qid, bool isRepeatable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9BE token=0x600C9BE RVA=0xA92BF0");
        }

        [Token(Token = "0x600C9BF")]
        [Address(RVA = "0xA92CC0", Offset = "0xA916C0", VA = "0x180A92CC0", Slot = "294")]
        private Task<IResult> EFT_002EIQuestSession_002EAchievementComplete(string qid, bool removeExcessItems)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9BF token=0x600C9BF RVA=0xA92CC0");
        }

        [Token(Token = "0x600C9C0")]
        [Address(RVA = "0xA92D90", Offset = "0xA91790", VA = "0x180A92D90", Slot = "298")]
        private Task<IResult> EFT_002EIQuestSession_002EQuestFail(string qid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9C0 token=0x600C9C0 RVA=0xA92D90");
        }

        [Token(Token = "0x600C9C1")]
        [Address(RVA = "0xA92E60", Offset = "0xA91860", VA = "0x180A92E60", Slot = "220")]
        public void SetBotSettings(GlobalConfigurationResponse backEndConfig)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9C1 token=0x600C9C1 RVA=0xA92E60");
        }

        [Token(Token = "0x600C9C2")]
        [Address(RVA = "0xA92EA0", Offset = "0xA918A0", VA = "0x180A92EA0", Slot = "223")]
        public Task<IResult> SaveWeaponBuild(MongoID id, string name, string root, FlatItem[] items)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9C2 token=0x600C9C2 RVA=0xA92EA0");
        }

        [Token(Token = "0x600C9C3")]
        [Address(RVA = "0xA92F70", Offset = "0xA91970", VA = "0x180A92F70", Slot = "224")]
        public Task<IResult> SaveEquipmentBuild(MongoID id, string name, string root, FlatItem[] items)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9C3 token=0x600C9C3 RVA=0xA92F70");
        }

        [Token(Token = "0x600C9C4")]
        [Address(RVA = "0xA93040", Offset = "0xA91A40", VA = "0x180A93040", Slot = "225")]
        public Task<IResult> RemoveBuild(MongoID id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9C4 token=0x600C9C4 RVA=0xA93040");
        }

        [Token(Token = "0x600C9C5")]
        [Address(RVA = "0xA93110", Offset = "0xA91B10", VA = "0x180A93110", Slot = "42")]
        public Task<IResult> FinishScavSession()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9C5 token=0x600C9C5 RVA=0xA93110");
        }

        [Token(Token = "0x600C9C6")]
        [Address(RVA = "0xA93150", Offset = "0xA91B50", VA = "0x180A93150")]
        public Task<IResult> SetVariableValue(List<VariableDataDto> variableData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9C6 token=0x600C9C6 RVA=0xA93150");
        }

        [Token(Token = "0x600C9C7")]
        [Address(RVA = "0xA93220", Offset = "0xA91C20", VA = "0x180A93220", Slot = "219")]
        public Task<Profile[]> LoadBots(List<CountTypeBotWave> limit)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9C7 token=0x600C9C7 RVA=0xA93220");
        }

        [Token(Token = "0x600C9C8")]
        [Address(RVA = "0xA93260", Offset = "0xA91C60", VA = "0x180A93260", Slot = "249")]
        public void GetInsurancePrice(string[] traderId, string[] itemIds, Callback<Dictionary<string, Dictionary<string, int>>> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9C8 token=0x600C9C8 RVA=0xA93260");
        }

        [Token(Token = "0x600C9C9")]
        [Address(RVA = "0xA8B1A0", Offset = "0xA89BA0", VA = "0x180A8B1A0", Slot = "247")]
        public void InsureItems(string[] items, string traderId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9C9 token=0x600C9C9 RVA=0xA8B1A0");
        }

        [Token(Token = "0x600C9CA")]
        [Address(RVA = "0xA93370", Offset = "0xA91D70", VA = "0x180A93370", Slot = "248")]
        public Task<IResult> ArenaManagerItemsTransfer(ArenaEftTransferItem[] items, string traderId, int transferTax)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9CA token=0x600C9CA RVA=0xA93370");
        }

        [Token(Token = "0x600C9CB")]
        [Address(RVA = "0xA93440", Offset = "0xA91E40", VA = "0x180A93440", Slot = "283")]
        public void GetChatServers(string versionId, Callback<ChatServerState[]> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9CB token=0x600C9CB RVA=0xA93440");
        }

        [Token(Token = "0x600C9CC")]
        [Address(RVA = "0xA93540", Offset = "0xA91F40", VA = "0x180A93540", Slot = "284")]
        public Task<Result<OtherPlayerProfileDescriptor>> GetOtherPlayerProfile(string accountId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9CC token=0x600C9CC RVA=0xA93540");
        }

        [Token(Token = "0x600C9CD")]
        [Address(RVA = "0xA93580", Offset = "0xA91F80", VA = "0x180A93580", Slot = "43")]
        public void RefreshPings(int sendPingResultInterval, int pingServersInterval, Callback<GameServerPing[]> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9CD token=0x600C9CD RVA=0xA93580");
        }

        [Token(Token = "0x600C9CE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public void ChangeVoice(string voice, [Optional] Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9CE token=0x600C9CE RVA=0x6C2000");
        }

        [Token(Token = "0x600C9CF")]
        [Address(RVA = "0xA93680", Offset = "0xA92080", VA = "0x180A93680", Slot = "14")]
        public void CheckLoginQueue(Callback<ClientQueueCallback> callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9CF token=0x600C9CF RVA=0xA93680");
        }

        [Token(Token = "0x600C9D0")]
        [Address(RVA = "0xA936C0", Offset = "0xA920C0", VA = "0x180A936C0", Slot = "202")]
        public Task<ClientMetricsConfig> GetMetricsConfig()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9D0 token=0x600C9D0 RVA=0xA936C0");
        }

        [Token(Token = "0x600C9D1")]
        [Address(RVA = "0xA93750", Offset = "0xA92150", VA = "0x180A93750", Slot = "204")]
        public Task SendMetrics(ClientMetrics metrics)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9D1 token=0x600C9D1 RVA=0xA93750");
        }

        [Token(Token = "0x600C9D2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "205")]
        public void SendLoadMetrics(int onlineAffiliation, int metricsType, int metricsValue, string locationName, bool isPMC)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9D2 token=0x600C9D2 RVA=0x6C2000");
        }

        [Token(Token = "0x600C9D3")]
        [Address(RVA = "0xA937F0", Offset = "0xA921F0", VA = "0x180A937F0", Slot = "179")]
        public Task<IResult> ApplyCustomization(IEnumerable<AvailableCustomization> customizations)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9D3 token=0x600C9D3 RVA=0xA937F0");
        }

        [Token(Token = "0x600C9D4")]
        [Address(RVA = "0xA938C0", Offset = "0xA922C0", VA = "0x180A938C0", Slot = "44")]
        public AreaInfo[] GetHideoutAreasInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9D4 token=0x600C9D4 RVA=0xA938C0");
        }

        [Token(Token = "0x600C9D5")]
        [Address(RVA = "0xA93CD0", Offset = "0xA926D0", VA = "0x180A93CD0", Slot = "45")]
        public Task<UnparsedData> GetAreaTemplatesUnparsed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9D5 token=0x600C9D5 RVA=0xA93CD0");
        }

        [Token(Token = "0x600C9D6")]
        [Address(RVA = "0xA93D60", Offset = "0xA92760", VA = "0x180A93D60", Slot = "46")]
        public Task<HideoutSettings> GetHideoutSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9D6 token=0x600C9D6 RVA=0xA93D60");
        }

        [Token(Token = "0x600C9D7")]
        [Address(RVA = "0xA93DF0", Offset = "0xA927F0", VA = "0x180A93DF0", Slot = "47")]
        public Task<ProductionSchemesCollection> GetProductionRecipes()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9D7 token=0x600C9D7 RVA=0xA93DF0");
        }

        [Token(Token = "0x600C9D8")]
        [Address(RVA = "0xA93FE0", Offset = "0xA929E0", VA = "0x180A93FE0", Slot = "76")]
        public Task<QteData[]> GetAreasQte()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9D8 token=0x600C9D8 RVA=0xA93FE0");
        }

        [Token(Token = "0x600C9D9")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "69")]
        public int GetHideoutShootingRangeScore()
        {
            // Reimplemented token=0x0600C9D9 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 0;
        }

        [Token(Token = "0x600C9DA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "70")]
        public void SetHideoutShootingRangeScore(int value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9DA token=0x600C9DA RVA=0x6C2000");
        }

        [Token(Token = "0x600C9DB")]
        [Address(RVA = "0xA941D0", Offset = "0xA92BD0", VA = "0x180A941D0", Slot = "48")]
        public Task<IResult> HideoutProductionCancel(string recipeId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9DB token=0x600C9DB RVA=0xA941D0");
        }

        [Token(Token = "0x600C9DC")]
        [Address(RVA = "0xA942A0", Offset = "0xA92CA0", VA = "0x180A942A0", Slot = "49")]
        public Task<IResult> HideoutProductionReset(string recipeId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9DC token=0x600C9DC RVA=0xA942A0");
        }

        [Token(Token = "0x600C9DD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "50")]
        public void StartSingleProduction(string schemeId, IEnumerable<ItemToHandover> items, IEnumerable<ItemToHandover> tools)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9DD token=0x600C9DD RVA=0x6C2000");
        }

        [Token(Token = "0x600C9DE")]
        [Address(RVA = "0xA94370", Offset = "0xA92D70", VA = "0x180A94370", Slot = "51")]
        public Task<IResult> StartScavCaseProduction(string schemeId, IEnumerable<ItemToHandover> items, IEnumerable<ItemToHandover> tools)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9DE token=0x600C9DE RVA=0xA94370");
        }

        [Token(Token = "0x600C9DF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "52")]
        public void StartContinuousProduction(string schemeId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9DF token=0x600C9DF RVA=0x6C2000");
        }

        [Token(Token = "0x600C9E0")]
        [Address(RVA = "0xA943D0", Offset = "0xA92DD0", VA = "0x180A943D0", Slot = "53")]
        public Task<IResult> StartCultistsProduction()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9E0 token=0x600C9E0 RVA=0xA943D0");
        }

        [Token(Token = "0x600C9E1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "54")]
        public void FinishCultistsProduction(string schemeId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9E1 token=0x600C9E1 RVA=0x6C2000");
        }

        [Token(Token = "0x600C9E2")]
        [Address(RVA = "0xA94430", Offset = "0xA92E30", VA = "0x180A94430", Slot = "55")]
        public Task<IResult> UpgradeZone(int areaType, IEnumerable<HideoutItemReference> items)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9E2 token=0x600C9E2 RVA=0xA94430");
        }

        [Token(Token = "0x600C9E3")]
        [Address(RVA = "0xA94490", Offset = "0xA92E90", VA = "0x180A94490", Slot = "56")]
        public Task<IResult> CompleteUpgradeZone(int areaType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9E3 token=0x600C9E3 RVA=0xA94490");
        }

        [Token(Token = "0x600C9E4")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "57")]
        public Dictionary<string, ImprovementData> GetHideoutImprovements()
        {
            // Reimplemented token=0x0600C9E4 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }

        [Token(Token = "0x600C9E5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "58")]
        public void StartImprovement(string id, EAreaType areaType, IEnumerable<ItemToHandover> items)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9E5 token=0x600C9E5 RVA=0x6C2000");
        }

        [Token(Token = "0x600C9E6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "59")]
        public void PutItemsInAreaSlots(EAreaType areaType, Dictionary<int, HideoutItemReference> items, Callback onComplete)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9E6 token=0x600C9E6 RVA=0x6C2000");
        }

        [Token(Token = "0x600C9E7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "60")]
        public void ToggleArea(EAreaType areaType, bool enabled)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9E7 token=0x600C9E7 RVA=0x6C2000");
        }

        [Token(Token = "0x600C9E8")]
        [Address(RVA = "0xA944F0", Offset = "0xA92EF0", VA = "0x180A944F0", Slot = "61")]
        public Task<IResult> TakeHideoutProduction(string recipeId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9E8 token=0x600C9E8 RVA=0xA944F0");
        }

        [Token(Token = "0x600C9E9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "62")]
        public void TakeItemsFromAreaSlots(EAreaType areaType, int[] slots, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9E9 token=0x600C9E9 RVA=0x6C2000");
        }

        [Token(Token = "0x600C9EA")]
        [Address(RVA = "0xA94550", Offset = "0xA92F50", VA = "0x180A94550", Slot = "63")]
        public Task<IResult> TakeItemsFromAreaSlotsAsync(EAreaType areaType, int[] slots)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9EA token=0x600C9EA RVA=0xA94550");
        }

        [Token(Token = "0x600C9EB")]
        [Address(RVA = "0xA945B0", Offset = "0xA92FB0", VA = "0x180A945B0", Slot = "285")]
        public Task<Result<SteamFriendsResponse>> SyncPlatformFriends(ELinkedPlatform platform)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9EB token=0x600C9EB RVA=0xA945B0");
        }

        [Token(Token = "0x600C9EC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "64")]
        public void RestoreHealth(HealthTreatmentData treatmentData, List<ItemToHandover> cost, string traderId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9EC token=0x600C9EC RVA=0x6C2000");
        }

        [Token(Token = "0x600C9ED")]
        [Address(RVA = "0xA94720", Offset = "0xA93120", VA = "0x180A94720", Slot = "176")]
        public Task<IResult> Logout()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9ED token=0x600C9ED RVA=0xA94720");
        }

        [Token(Token = "0x600C9EE")]
        [Address(RVA = "0xA94780", Offset = "0xA93180", VA = "0x180A94780", Slot = "222")]
        private Task EFT_002EIClientSession_002EDestroy()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9EE token=0x600C9EE RVA=0xA94780");
        }

        [Token(Token = "0x600C9EF")]
        [Address(RVA = "0xA947E0", Offset = "0xA931E0", VA = "0x180A947E0", Slot = "65")]
        public Task<CheckVersionData> CheckVersion()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9EF token=0x600C9EF RVA=0xA947E0");
        }

        [Token(Token = "0x600C9F0")]
        [Address(RVA = "0xA94870", Offset = "0xA93270", VA = "0x180A94870", Slot = "221")]
        public void SendReport(EReportType reportType, string profileId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9F0 token=0x600C9F0 RVA=0xA94870");
        }

        [Token(Token = "0x600C9F1")]
        [Address(RVA = "0xA948E0", Offset = "0xA932E0", VA = "0x180A948E0", Slot = "288")]
        public void ReportNickname(string aId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9F1 token=0x600C9F1 RVA=0xA948E0");
        }

        [Token(Token = "0x600C9F2")]
        [Address(RVA = "0xA94920", Offset = "0xA93320", VA = "0x180A94920", Slot = "232")]
        public Task<Result<TraderAssortment>> GetTraderAssortment(string traderId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9F2 token=0x600C9F2 RVA=0xA94920");
        }

        [Token(Token = "0x600C9F3")]
        [Address(RVA = "0xA94AA0", Offset = "0xA934A0", VA = "0x180A94AA0")]
        public Task<Result<Dictionary<string, double>>> GetTraderMarketPrices(string traderId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9F3 token=0x600C9F3 RVA=0xA94AA0");
        }

        [Token(Token = "0x600C9F4")]
        [Address(RVA = "0xA950A0", Offset = "0xA93AA0", VA = "0x180A950A0", Slot = "233")]
        public Task<Result<SupplyData>> GetSupplyData(string traderId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9F4 token=0x600C9F4 RVA=0xA950A0");
        }

        [Token(Token = "0x600C9F5")]
        [Address(RVA = "0xA95340", Offset = "0xA93D40", VA = "0x180A95340", Slot = "235")]
        public Task<IResult> SellAllFromSavage(string playerId, string petId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9F5 token=0x600C9F5 RVA=0xA95340");
        }

        [Token(Token = "0x600C9F6")]
        [Address(RVA = "0xA95380", Offset = "0xA93D80", VA = "0x180A95380", Slot = "236")]
        public void BuyCustomizationWear(string offer, IEnumerable<ItemToHandover> items, Callback onFinished)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9F6 token=0x600C9F6 RVA=0xA95380");
        }

        [Token(Token = "0x600C9F7")]
        [Address(RVA = "0xA953C0", Offset = "0xA93DC0", VA = "0x180A953C0", Slot = "237")]
        public Task<IResult> ConfirmPurchase(string traderId, string itemId, int count, int schemeId, TradingItemReference[] items)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9F7 token=0x600C9F7 RVA=0xA953C0");
        }

        [Token(Token = "0x600C9F8")]
        [Address(RVA = "0xA95400", Offset = "0xA93E00", VA = "0x180A95400", Slot = "234")]
        public void ConfirmSell(string traderId, TradingItemReference[] items, int price, Callback onFinished)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9F8 token=0x600C9F8 RVA=0xA95400");
        }

        [Token(Token = "0x600C9F9")]
        [Address(RVA = "0xA95440", Offset = "0xA93E40", VA = "0x180A95440", Slot = "245")]
        public void GetOffers(string traderId, string side, Callback<CustomizationOffer[]> onFinished)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9F9 token=0x600C9F9 RVA=0xA95440");
        }

        [Token(Token = "0x600C9FA")]
        [Address(RVA = "0xA95480", Offset = "0xA93E80", VA = "0x180A95480", Slot = "66")]
        public Task<LocalSettings> LocalRaidStarted(LocalRaidSettings settings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9FA token=0x600C9FA RVA=0xA95480");
        }

        [Token(Token = "0x600C9FB")]
        [Address(RVA = "0xA954C0", Offset = "0xA93EC0", VA = "0x180A954C0", Slot = "67")]
        public Task LocalRaidEnded(
            LocalRaidSettings settings,
            SessionResult results,
            FlatItem[] lostInsuredItems,
            Dictionary<string, FlatItem[]> transferItems
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9FB token=0x600C9FB RVA=0xA954C0");
        }

        [Token(Token = "0x600C9FC")]
        [Address(RVA = "0xA95560", Offset = "0xA93F60", VA = "0x180A95560", Slot = "119")]
        public Task<IResult> SendRaidSettings(RaidSettings raidSettings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9FC token=0x600C9FC RVA=0xA95560");
        }

        [Token(Token = "0x600C9FD")]
        [Address(RVA = "0xA955A0", Offset = "0xA93FA0", VA = "0x180A955A0", Slot = "75")]
        public Task<RaidSettings> ReceiveCoopRaidSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9FD token=0x600C9FD RVA=0xA955A0");
        }

        [Token(Token = "0x600C9FE")]
        [Address(RVA = "0xA95630", Offset = "0xA94030", VA = "0x180A95630", Slot = "77")]
        public void WorkoutEnded(IEnumerable<bool> qtesResult, string qteId, string accountId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9FE token=0x600C9FE RVA=0xA95630");
        }

        [Token(Token = "0x600C9FF")]
        [Address(RVA = "0xA95670", Offset = "0xA94070", VA = "0x180A95670", Slot = "295")]
        private Task<IEnumerable<AchievementTemplate>> EFT_002EIQuestSession_002ERequestAchievementsTemplates(bool withCompleted)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C9FF token=0x600C9FF RVA=0xA95670");
        }

        [Token(Token = "0x600CA00")]
        [Address(RVA = "0xA956B0", Offset = "0xA940B0", VA = "0x180A956B0", Slot = "296")]
        private Task<Dictionary<MongoID, float>> EFT_002EIQuestSession_002ERequestAchievementsGlobalProgress()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA00 token=0x600CA00 RVA=0xA956B0");
        }

        [Token(Token = "0x600CA01")]
        [Address(RVA = "0xA956F0", Offset = "0xA940F0", VA = "0x180A956F0", Slot = "297")]
        private Task<List<QuestTemplate>> EFT_002EIQuestSession_002EGetQuestsByCompletableItem(MongoID completableItemTemplateId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA01 token=0x600CA01 RVA=0xA956F0");
        }

        [Token(Token = "0x600CA02")]
        [Address(RVA = "0xA95730", Offset = "0xA94130", VA = "0x180A95730", Slot = "79")]
        public Task<SurveyData> RequestSurvey()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA02 token=0x600CA02 RVA=0xA95730");
        }

        [Token(Token = "0x600CA03")]
        [Address(RVA = "0xA95770", Offset = "0xA94170", VA = "0x180A95770", Slot = "80")]
        public void MarkSurveyAsViewed(int surveyId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA03 token=0x600CA03 RVA=0xA95770");
        }

        [Token(Token = "0x600CA04")]
        [Address(RVA = "0xA957B0", Offset = "0xA941B0", VA = "0x180A957B0", Slot = "81")]
        public void SendSurveyResult(SurveyAnswersData answerData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA04 token=0x600CA04 RVA=0xA957B0");
        }

        [Token(Token = "0x600CA05")]
        [Address(RVA = "0xA957F0", Offset = "0xA941F0", VA = "0x180A957F0", Slot = "85")]
        public Task<IResult> ObtainPrestige(PrestigeObtainData[] prestigeObtainData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA05 token=0x600CA05 RVA=0xA957F0");
        }

        [Token(Token = "0x600CA06")]
        [Address(RVA = "0xA95880", Offset = "0xA94280", VA = "0x180A95880", Slot = "86")]
        public Task<IResult> ObtainFinalReward(string endingId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA06 token=0x600CA06 RVA=0xA95880");
        }

        [Token(Token = "0x600CA07")]
        [Address(RVA = "0xA95950", Offset = "0xA94350", VA = "0x180A95950", Slot = "87")]
        public void SetDisplayedEnding(string endingId, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA07 token=0x600CA07 RVA=0xA95950");
        }

        [Token(Token = "0x600CA08")]
        [Address(RVA = "0xA95AA0", Offset = "0xA944A0", VA = "0x180A95AA0", Slot = "88")]
        public Task<ActiveSeasonResponse> GetSeasonalRewards()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA08 token=0x600CA08 RVA=0xA95AA0");
        }

        [Token(Token = "0x600CA09")]
        [Address(RVA = "0xA95B50", Offset = "0xA94550", VA = "0x180A95B50", Slot = "89")]
        public Task<GlobalConfiguration.BattlePassConfig> GetBattlePassData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA09 token=0x600CA09 RVA=0xA95B50");
        }

        [Token(Token = "0x600CA0A")]
        [Address(RVA = "0xA95BE0", Offset = "0xA945E0", VA = "0x180A95BE0", Slot = "90")]
        public Task<IResult> ObtainSeasonalReward(MongoID seasonalRewardConfigId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA0A token=0x600CA0A RVA=0xA95BE0");
        }

        [Token(Token = "0x600CA0B")]
        [Address(RVA = "0xA95CB0", Offset = "0xA946B0", VA = "0x180A95CB0", Slot = "95")]
        public Task<Result<TraderDialogsDTO>> GetBaseTraderDialogs()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA0B token=0x600CA0B RVA=0xA95CB0");
        }

        [Token(Token = "0x600CA0C")]
        [Address(RVA = "0xA95D60", Offset = "0xA94760", VA = "0x180A95D60", Slot = "96")]
        public Task<Result<TraderDialogTemplate>> DownloadQuestTraderDialog(MongoID dialogId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA0C token=0x600CA0C RVA=0xA95D60");
        }

        [Token(Token = "0x600CA0D")]
        public Task<T> LoadProfiles<T>()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA0D token=0x600CA0D RVA=unavailable");
        }

        [Token(Token = "0x600CA0E")]
        [Address(RVA = "0xA95E10", Offset = "0xA94810", VA = "0x180A95E10", Slot = "98")]
        public void SetProfiles(ProfileDescriptor[] profilesData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA0E token=0x600CA0E RVA=0xA95E10");
        }

        [Token(Token = "0x600CA0F")]
        public Task<T> LoadGlobalConfig<T>()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA0F token=0x600CA0F RVA=unavailable");
        }

        [Token(Token = "0x600CA10")]
        public Task<T> GetTraderSettings<T>()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA10 token=0x600CA10 RVA=unavailable");
        }

        [Token(Token = "0x600CA11")]
        public Task<T> GetPrestigeSettings<T>()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA11 token=0x600CA11 RVA=unavailable");
        }

        [Token(Token = "0x600CA12")]
        public Task<T> GetMainQuestSettings<T>()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA12 token=0x600CA12 RVA=unavailable");
        }

        [Token(Token = "0x600CA13")]
        public Task<T> GetQuestNoteTemplate<T>()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA13 token=0x600CA13 RVA=unavailable");
        }

        [Token(Token = "0x600CA14")]
        public Task<T> GetProfileVariables<T>()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA14 token=0x600CA14 RVA=unavailable");
        }

        [Token(Token = "0x600CA15")]
        public Task<T> GetSeasonalPerks<T>()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA15 token=0x600CA15 RVA=unavailable");
        }

        [Token(Token = "0x600CA17")]
        [Address(RVA = "0xA95E50", Offset = "0xA94850", VA = "0x180A95E50", Slot = "110")]
        public Task<SeasonsRankInfo[]> GetSeasonalLeaguesRanks()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA17 token=0x600CA17 RVA=0xA95E50");
        }

        [Token(Token = "0x600CA18")]
        [Address(RVA = "0xA95EE0", Offset = "0xA948E0", VA = "0x180A95EE0", Slot = "111")]
        public Task<SeasonsRanksPlayerState> GetSeasonalLeaguesState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA18 token=0x600CA18 RVA=0xA95EE0");
        }

        [Token(Token = "0x600CA19")]
        [Address(RVA = "0xA95F70", Offset = "0xA94970", VA = "0x180A95F70", Slot = "112")]
        public Task<SeasonsLeaderboardInfo> GetSeasonalLeaderboardInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA19 token=0x600CA19 RVA=0xA95F70");
        }

        [Token(Token = "0x600CA1A")]
        [Address(RVA = "0xA96000", Offset = "0xA94A00", VA = "0x180A96000", Slot = "113")]
        public Task<IResult> ConfirmSeasonalLeaguesRankEnd()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA1A token=0x600CA1A RVA=0xA96000");
        }

        [Token(Token = "0x600CA1B")]
        [Address(RVA = "0xA960D0", Offset = "0xA94AD0", VA = "0x180A960D0", Slot = "114")]
        public Task<IResult> ClaimSeasonalLeaguesRankReward()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA1B token=0x600CA1B RVA=0xA960D0");
        }

        [Token(Token = "0x600CA1C")]
        [Address(RVA = "0xA961A0", Offset = "0xA94BA0", VA = "0x180A961A0", Slot = "91")]
        public Task GetFinals()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA1C token=0x600CA1C RVA=0xA961A0");
        }

        [Token(Token = "0x600CA1D")]
        [Address(RVA = "0xA96240", Offset = "0xA94C40", VA = "0x180A96240", Slot = "92")]
        public Task GetFinalLocalization(string _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA1D token=0x600CA1D RVA=0xA96240");
        }

        [Token(Token = "0x600CA1E")]
        [Address(RVA = "0xA962E0", Offset = "0xA94CE0", VA = "0x180A962E0", Slot = "302")]
        public Task LoadMainMenuLocale([Optional] string locale)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA1E token=0x600CA1E RVA=0xA962E0");
        }

        [Token(Token = "0x600CA1F")]
        [Address(RVA = "0xA96380", Offset = "0xA94D80", VA = "0x180A96380", Slot = "303")]
        public Task LoadLocale([Optional] string locale)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA1F token=0x600CA1F RVA=0xA96380");
        }

        [Token(Token = "0x600CA20")]
        [Address(RVA = "0xA96420", Offset = "0xA94E20", VA = "0x180A96420", Slot = "93")]
        public Task<Result<Dictionary<MongoID, SubtitleParams[]>>> GetTapesSubtitlesData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA20 token=0x600CA20 RVA=0xA96420");
        }

        [Token(Token = "0x600CA21")]
        [Address(RVA = "0xA964D0", Offset = "0xA94ED0", VA = "0x180A964D0", Slot = "94")]
        public Task<Result<Dictionary<MongoID, SubtitleParams[]>>> GetCutscenesSubtitlesData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA21 token=0x600CA21 RVA=0xA964D0");
        }

        [Token(Token = "0x600CA22")]
        [Address(RVA = "0xA96580", Offset = "0xA94F80", VA = "0x180A96580", Slot = "78")]
        public void SetFavoriteItems(IEnumerable<MongoID> items, [Optional] Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA22 token=0x600CA22 RVA=0xA96580");
        }

        [Token(Token = "0x600CA23")]
        [Address(RVA = "0xA965C0", Offset = "0xA94FC0", VA = "0x180A965C0", Slot = "82")]
        public Task<HideoutCustomizationOffersCollection> GetHideoutCustomizationOffers()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA23 token=0x600CA23 RVA=0xA965C0");
        }

        [Token(Token = "0x600CA24")]
        [Address(RVA = "0xA96600", Offset = "0xA95000", VA = "0x180A96600", Slot = "83")]
        public void SetHideoutCustomizationItem(MongoID offerId, [Optional] Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA24 token=0x600CA24 RVA=0xA96600");
        }

        [Token(Token = "0x600CA25")]
        [Address(RVA = "0xA96640", Offset = "0xA95040", VA = "0x180A96640", Slot = "84")]
        public void SetHideoutMannequinPose(Dictionary<string, MongoID> poses, [Optional] Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA25 token=0x600CA25 RVA=0xA96640");
        }

        [Token(Token = "0x600CA26")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "208")]
        public void StopKeepAlive()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA26 token=0x600CA26 RVA=0x6C2000");
        }

        [Token(Token = "0x600CA27")]
        [Address(RVA = "0xA96680", Offset = "0xA95080", VA = "0x180A96680", Slot = "71")]
        public void ConfigureLobbyRelatedParameters(ClientSettingsConfig config)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA27 token=0x600CA27 RVA=0xA96680");
        }

        [Token(Token = "0x600CA28")]
        [Address(RVA = "0xA966C0", Offset = "0xA950C0", VA = "0x180A966C0", Slot = "230")]
        public Task<StartTutorialInfo> GetTutorialInfo(bool skipTutorial = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA28 token=0x600CA28 RVA=0xA966C0");
        }

        [Token(Token = "0x600CA29")]
        [Address(RVA = "0xA96780", Offset = "0xA95180", VA = "0x180A96780", Slot = "72")]
        public Task<IssueTokenResponse> IssueWSToken()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA29 token=0x600CA29 RVA=0xA96780");
        }

        [Token(Token = "0x600CA2A")]
        [Address(RVA = "0xA967C0", Offset = "0xA951C0", VA = "0x180A967C0", Slot = "73")]
        public Task EstablishWSConnection()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA2A token=0x600CA2A RVA=0xA967C0");
        }

        [Token(Token = "0x600CA2E")]
        [Address(RVA = "0xA96A40", Offset = "0xA95440", VA = "0x180A96A40", Slot = "74")]
        public Task<string> GetValidWSToken()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA2E token=0x600CA2E RVA=0xA96A40");
        }

        [Token(Token = "0x600CA2F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "299")]
        private void EFT_002EIQuestSession_002EAddQuestNote(string questId, MongoID conditionId, MongoID noteId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA2F token=0x600CA2F RVA=0x6C2000");
        }

        [Token(Token = "0x600CA30")]
        [Address(RVA = "0xA96A80", Offset = "0xA95480", VA = "0x180A96A80", Slot = "105")]
        public Task<Result<ExpansionsAccessData>> GetExpansionsAccessData(string body)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA30 token=0x600CA30 RVA=0xA96A80");
        }

        [Token(Token = "0x600CA31")]
        [Address(RVA = "0xA96AC0", Offset = "0xA954C0", VA = "0x180A96AC0", Slot = "106")]
        public Task<Result<ExpansionsPlayerData>> GetExpansionsPlayerData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA31 token=0x600CA31 RVA=0xA96AC0");
        }

        [Token(Token = "0x600CA32")]
        [Address(RVA = "0xA96B00", Offset = "0xA95500", VA = "0x180A96B00", Slot = "107")]
        public Task<IResult> SendTransactionSignRequest(string transactionId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA32 token=0x600CA32 RVA=0xA96B00");
        }

        [Token(Token = "0x600CA33")]
        [Address(RVA = "0xA96B40", Offset = "0xA95540", VA = "0x180A96B40")]
        [CompilerGenerated]
        private bool _003Cget_ProfileOfPet_003Eb__91_0(Profile p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA33 token=0x600CA33 RVA=0xA96B40");
        }

        [Token(Token = "0x600CA34")]
        [Address(RVA = "0xA96CC0", Offset = "0xA956C0", VA = "0x180A96CC0")]
        [CompilerGenerated]
        private bool _003Cget_ActiveProfileStatus_003Eb__97_0(ProfileStatus t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA34 token=0x600CA34 RVA=0xA96CC0");
        }
    }

    [Token(Token = "0x400B68B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly string _ipAddress;

    [Token(Token = "0x400B68C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly int _port;

    [Token(Token = "0x400B68D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private readonly float _simulatedDelay;

    [Token(Token = "0x400B68E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly bool _loadTemplatesFromBackend;

    [Token(Token = "0x400B68F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private ClientBackendSessionEmulator _session;

    [Token(Token = "0x400B690")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private BackendStatus Status__BackingField;

    [Token(Token = "0x17001D45")]
    public BackendStatus Status
    {
        [Token(Token = "0x600C8D2")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0", Slot = "21")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C8D2 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Status__BackingField;
        }
        [Token(Token = "0x600C8D3")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600C8D3 nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Status__BackingField = value;
        }
    }

    [Token(Token = "0x17001D46")]
    public ClientBackendSessionEmulator Session
    {
        [Token(Token = "0x600C8D4")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600C8D4 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._session;
        }
        [Token(Token = "0x600C8D5")]
        [Address(RVA = "0xA8AD00", Offset = "0xA89700", VA = "0x180A8AD00")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8D5 token=0x600C8D5 RVA=0xA8AD00"); }
    }

    [Token(Token = "0x17001D47")]
    public ITradingSession TradingSession
    {
        [Token(Token = "0x600C8D6")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8D6 token=0x600C8D6 RVA=0x7246A0"); }
        [Token(Token = "0x600C8D7")]
        [Address(RVA = "0xA8ADC0", Offset = "0xA897C0", VA = "0x180A8ADC0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8D7 token=0x600C8D7 RVA=0xA8ADC0"); }
    }

    [Token(Token = "0x600C8D0")]
    [Address(RVA = "0xA8ABD0", Offset = "0xA895D0", VA = "0x180A8ABD0")]
    internal static ClientBackEndEmulator Create(string ipAddress = "localhost", int port = 7777, bool loadTemplatesFromBackend = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8D0 token=0x600C8D0 RVA=0xA8ABD0");
    }

    [Token(Token = "0x600C8D1")]
    [Address(RVA = "0xA8AC90", Offset = "0xA89690", VA = "0x180A8AC90")]
    private ClientBackEndEmulator(string ipAddress, int port, bool loadTemplatesFromBackend = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8D1 token=0x600C8D1 RVA=0xA8AC90");
    }

    [Token(Token = "0x600C8D8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8D8 token=0x600C8D8 RVA=0x6C2000");
    }

    [Token(Token = "0x600C8D9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void FlushOperationQueue(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8D9 token=0x600C8D9 RVA=0x6C2000");
    }

    [Token(Token = "0x600C8DA")]
    [Address(RVA = "0xA8AE80", Offset = "0xA89880", VA = "0x180A8AE80")]
    public Task<IResult> FlushOperationQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8DA token=0x600C8DA RVA=0xA8AE80");
    }

    [Token(Token = "0x600C8DB")]
    [Address(RVA = "0xA8AEE0", Offset = "0xA898E0", VA = "0x180A8AEE0", Slot = "6")]
    public Task<EGameMode> GetGameMode(EGameMode? sessionMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8DB token=0x600C8DB RVA=0xA8AEE0");
    }

    [Token(Token = "0x600C8DC")]
    [Address(RVA = "0xA8AF20", Offset = "0xA89920", VA = "0x180A8AF20", Slot = "7")]
    public Task<CharacterSelectionDataResponse> GetCharacters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8DC token=0x600C8DC RVA=0xA8AF20");
    }

    [Token(Token = "0x600C8DD")]
    [Address(RVA = "0xA8AFE0", Offset = "0xA899E0", VA = "0x180A8AFE0", Slot = "8")]
    public Task<SeasonalPerksData> GetSeasonalPerks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8DD token=0x600C8DD RVA=0xA8AFE0");
    }

    [Token(Token = "0x600C8DE")]
    [Address(RVA = "0xA8B0A0", Offset = "0xA89AA0", VA = "0x180A8B0A0", Slot = "9")]
    public Task<ExtensionsSettings> GetExpansionsSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8DE token=0x600C8DE RVA=0xA8B0A0");
    }

    [Token(Token = "0x600C8DF")]
    [Address(RVA = "0xA8B160", Offset = "0xA89B60", VA = "0x180A8B160", Slot = "10")]
    public Task<ItemTemplates> GetTemplates(ItemTemplates returnInCaseOfCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8DF token=0x600C8DF RVA=0xA8B160");
    }

    [Token(Token = "0x600C8E0")]
    [Address(RVA = "0xA8B1A0", Offset = "0xA89BA0", VA = "0x180A8B1A0", Slot = "11")]
    public void RegisterDevice(string email, string activateCode, Callback onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8E0 token=0x600C8E0 RVA=0xA8B1A0");
    }

    [Token(Token = "0x600C8E1")]
    [Address(RVA = "0xA8B220", Offset = "0xA89C20", VA = "0x180A8B220", Slot = "5")]
    public Task<ClientBackendSessionEmulator> CreateClientSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8E1 token=0x600C8E1 RVA=0xA8B220");
    }

    [Token(Token = "0x600C8E2")]
    [Address(RVA = "0xA8B260", Offset = "0xA89C60", VA = "0x180A8B260", Slot = "12")]
    public Task RegenerateToken()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8E2 token=0x600C8E2 RVA=0xA8B260");
    }

    [Token(Token = "0x600C8E3")]
    [Address(RVA = "0xA8B2A0", Offset = "0xA89CA0", VA = "0x180A8B2A0", Slot = "13")]
    public Task ValidateVersion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8E3 token=0x600C8E3 RVA=0xA8B2A0");
    }

    [Token(Token = "0x600C8E4")]
    [Address(RVA = "0xA8B2E0", Offset = "0xA89CE0", VA = "0x180A8B2E0", Slot = "14")]
    public Task<Result<ClientLoginResult>> Login(string login, string password)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8E4 token=0x600C8E4 RVA=0xA8B2E0");
    }

    [Token(Token = "0x600C8E5")]
    public static void LoadFromFile<T>(string fileName, Callback<T> onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8E5 token=0x600C8E5 RVA=unavailable");
    }

    [Token(Token = "0x600C8E6")]
    private static void LoadFromBackend<T>(string url, Callback<T> onFinished)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8E6 token=0x600C8E6 RVA=unavailable");
    }

    [Token(Token = "0x600C8E7")]
    [Address(RVA = "0xA8B6E0", Offset = "0xA8A0E0", VA = "0x180A8B6E0", Slot = "15")]
    public Task<BackendMenuLocale> GetMainMenuLocalization(string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8E7 token=0x600C8E7 RVA=0xA8B6E0");
    }

    [Token(Token = "0x600C8E8")]
    [Address(RVA = "0xA8B810", Offset = "0xA8A210", VA = "0x180A8B810", Slot = "16")]
    public Task<Dictionary<string, string>> GetLocalization(string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8E8 token=0x600C8E8 RVA=0xA8B810");
    }

    [Token(Token = "0x600C8E9")]
    [Address(RVA = "0xA8B9E0", Offset = "0xA8A3E0", VA = "0x180A8B9E0", Slot = "22")]
    public Task LoadMainMenuLocale([Optional] string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8E9 token=0x600C8E9 RVA=0xA8B9E0");
    }

    [Token(Token = "0x600C8EA")]
    [Address(RVA = "0xA8BA80", Offset = "0xA8A480", VA = "0x180A8BA80", Slot = "23")]
    public Task LoadLocale([Optional] string locale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8EA token=0x600C8EA RVA=0xA8BA80");
    }

    [Token(Token = "0x600C8EB")]
    [Address(RVA = "0xA8BB20", Offset = "0xA8A520", VA = "0x180A8BB20", Slot = "17")]
    public Task<Dictionary<string, string>> GetAvailableLanguages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8EB token=0x600C8EB RVA=0xA8BB20");
    }

    [Token(Token = "0x600C8EC")]
    [Address(RVA = "0xA8BC30", Offset = "0xA8A630", VA = "0x180A8BC30", Slot = "18")]
    public Task Logout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8EC token=0x600C8EC RVA=0xA8BC30");
    }

    [Token(Token = "0x600C8ED")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    public void EnableDiagnostics(bool webDiagnosticsEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8ED token=0x600C8ED RVA=0x6C2000");
    }

    [Token(Token = "0x600C8EE")]
    [Address(RVA = "0xA8BD40", Offset = "0xA8A740", VA = "0x180A8BD40", Slot = "19")]
    public Task Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C8EE token=0x600C8EE RVA=0xA8BD40");
    }
}
