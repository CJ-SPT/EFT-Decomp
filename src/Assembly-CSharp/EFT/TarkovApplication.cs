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
using ChatShared;
using Comfort.Common;
using Diz.DependencyManager;
using Diz.Jobs;
using Diz.LanguageExtensions;
using Diz.Resources;
using EFT.Achievements;
using EFT.AnimationSequencePlayer;
using EFT.AssetsManager;
using EFT.Communications;
using EFT.Counters;
using EFT.Customization;
using EFT.Dialogs;
using EFT.Expansions;
using EFT.HandBook;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.Interactive;
using EFT.PlayerIcons;
using EFT.Quests;
using EFT.SeasonalPerks;
using EFT.Settings;
using EFT.Settings.Game;
using EFT.Trading;
using EFT.UI;
using EFT.UI.Matchmaker;
using EFT.Utilities;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EFT;

[Token(Token = "0x2001D90")]
public sealed class TarkovApplication : CommonClientApplication<IEftSession>, IRaidCounter
{
    [Token(Token = "0x2001D91")]
    public sealed class HideoutController
    {
        [Token(Token = "0x2001D92")]
        public sealed class HideoutEntrance
        {
            [Token(Token = "0x2001D93")]
            [CompilerGenerated]
            private sealed class _003C_003Ec__DisplayClass6_0
            {
                [Token(Token = "0x400AD88")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
                public EFT.Hideout.HideoutDialogEntryPoint dialogEntryPoint;

                [Token(Token = "0x600C336")]
                [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
                public _003C_003Ec__DisplayClass6_0()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C336 token=0x600C336 RVA=0x6C2000");
                }

                [Token(Token = "0x600C337")]
                [Address(RVA = "0x9A2F90", Offset = "0x9A1990", VA = "0x1809A2F90")]
                internal bool _003CHideoutSelectedHandler_003Eb__0(EFT.Interactive.HideoutDialogEntryPoint dialogueInitiator)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C337 token=0x600C337 RVA=0x9A2F90");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001D94")]
            [CompilerGenerated]
            private struct _003CEnter_003Ed__5 : IAsyncStateMachine
            {
                [Token(Token = "0x400AD89")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AD8A")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AD8B")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public HideoutEntrance _003C_003E4__this;

                [Token(Token = "0x400AD8C")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                public Action entranceFinishedCallback;

                [Token(Token = "0x400AD8D")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                public IEftSession session;

                [Token(Token = "0x400AD8E")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
                public HideoutPlayerOwner playerOwner;

                [Token(Token = "0x400AD8F")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
                public HideoutEntryPoint entryPoint;

                [Token(Token = "0x400AD90")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
                private TaskAwaiter _003C_003Eu__1;

                [Token(Token = "0x600C338")]
                [Address(RVA = "0x9A2FE0", Offset = "0x9A19E0", VA = "0x1809A2FE0", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C338 token=0x600C338 RVA=0x9A2FE0");
                }

                [Token(Token = "0x600C339")]
                [Address(RVA = "0x9A3560", Offset = "0x9A1F60", VA = "0x1809A3560", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C339 token=0x600C339 RVA=0x9A3560");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001D95")]
            [CompilerGenerated]
            private struct _003CHideoutSelectedHandler_003Ed__6 : IAsyncStateMachine
            {
                [Token(Token = "0x400AD91")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AD92")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AD93")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public EFT.Hideout.HideoutDialogEntryPoint dialogEntryPoint;

                [Token(Token = "0x400AD94")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                public HideoutEntrance _003C_003E4__this;

                [Token(Token = "0x400AD95")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                private _003C_003Ec__DisplayClass6_0 _003C_003E8__1;

                [Token(Token = "0x400AD96")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
                private EFT.Interactive.HideoutDialogEntryPoint _003CentryPoint_003E5__2;

                [Token(Token = "0x400AD97")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
                private TaskAwaiter _003C_003Eu__1;

                [Token(Token = "0x600C33A")]
                [Address(RVA = "0x9A35C0", Offset = "0x9A1FC0", VA = "0x1809A35C0", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C33A token=0x600C33A RVA=0x9A35C0");
                }

                [Token(Token = "0x600C33B")]
                [Address(RVA = "0x9A3DC0", Offset = "0x9A27C0", VA = "0x1809A3DC0", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C33B token=0x600C33B RVA=0x9A3DC0");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001D96")]
            [CompilerGenerated]
            private struct _003CHideoutSelectedHandler_003Ed__7 : IAsyncStateMachine
            {
                [Token(Token = "0x400AD98")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AD99")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AD9A")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public HideoutEntrance _003C_003E4__this;

                [Token(Token = "0x400AD9B")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                public HideoutAreaEntryPoint areaEntryPoint;

                [Token(Token = "0x400AD9C")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                private TaskAwaiter _003C_003Eu__1;

                [Token(Token = "0x600C33C")]
                [Address(RVA = "0x9A3E20", Offset = "0x9A2820", VA = "0x1809A3E20", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C33C token=0x600C33C RVA=0x9A3E20");
                }

                [Token(Token = "0x600C33D")]
                [Address(RVA = "0x9A4400", Offset = "0x9A2E00", VA = "0x1809A4400", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C33D token=0x600C33D RVA=0x9A4400");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001D97")]
            [CompilerGenerated]
            private struct _003CHideoutSelectedHandler_003Ed__8 : IAsyncStateMachine
            {
                [Token(Token = "0x400AD9D")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AD9E")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AD9F")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public HideoutData hideoutData;

                [Token(Token = "0x400ADA0")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                public HideoutEntrance _003C_003E4__this;

                [Token(Token = "0x400ADA1")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                private bool _003CresetCameraPosition_003E5__2;

                [Token(Token = "0x400ADA2")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
                private TaskAwaiter _003C_003Eu__1;

                [Token(Token = "0x600C33E")]
                [Address(RVA = "0x9A4460", Offset = "0x9A2E60", VA = "0x1809A4460", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C33E token=0x600C33E RVA=0x9A4460");
                }

                [Token(Token = "0x600C33F")]
                [Address(RVA = "0x9A4930", Offset = "0x9A3330", VA = "0x1809A4930", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C33F token=0x600C33F RVA=0x9A4930");
                }
            }

            [Token(Token = "0x400AD83")]
            private const int DIALOGUE_START_DELAY = 500;

            [Token(Token = "0x400AD84")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            private HideoutPlayerOwner _playerOwner;

            [Token(Token = "0x400AD85")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            private HideoutScreenRear.HideoutScreenController _hideoutScreenController;

            [Token(Token = "0x400AD86")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            private IEftSession _session;

            [Token(Token = "0x400AD87")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private Action _entranceFinishedCallback;

            [Token(Token = "0x600C330")]
            [Address(RVA = "0x9A20E0", Offset = "0x9A0AE0", VA = "0x1809A20E0")]
            [AsyncStateMachine(typeof(_003CEnter_003Ed__5))]
            public Task Enter(
                HideoutEntryPoint entryPoint,
                HideoutPlayerOwner playerOwner,
                IEftSession session,
                Action entranceFinishedCallback
            )
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C330 token=0x600C330 RVA=0x9A20E0");
            }

            [Token(Token = "0x600C331")]
            [Address(RVA = "0x9A2420", Offset = "0x9A0E20", VA = "0x1809A2420")]
            [AsyncStateMachine(typeof(_003CHideoutSelectedHandler_003Ed__6))]
            private Task HideoutSelectedHandler(EFT.Hideout.HideoutDialogEntryPoint dialogEntryPoint)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C331 token=0x600C331 RVA=0x9A2420");
            }

            [Token(Token = "0x600C332")]
            [Address(RVA = "0x9A2630", Offset = "0x9A1030", VA = "0x1809A2630")]
            [AsyncStateMachine(typeof(_003CHideoutSelectedHandler_003Ed__7))]
            private Task HideoutSelectedHandler(HideoutAreaEntryPoint areaEntryPoint)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C332 token=0x600C332 RVA=0x9A2630");
            }

            [Token(Token = "0x600C333")]
            [Address(RVA = "0x9A2830", Offset = "0x9A1230", VA = "0x1809A2830")]
            [AsyncStateMachine(typeof(_003CHideoutSelectedHandler_003Ed__8))]
            private Task HideoutSelectedHandler(HideoutData hideoutData)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C333 token=0x600C333 RVA=0x9A2830");
            }

            [Token(Token = "0x600C334")]
            [Address(RVA = "0x9A2A40", Offset = "0x9A1440", VA = "0x1809A2A40")]
            private void ShowHideoutScreen(HideoutPlayerOwner playerOwner, bool resetCameraPosition, string ownerName = "")
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C334 token=0x600C334 RVA=0x9A2A40");
            }

            [Token(Token = "0x600C335")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public HideoutEntrance()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C335 token=0x600C335 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x2001D98")]
        internal sealed class HideoutGameLoader
        {
            [Serializable]
            [Token(Token = "0x2001D99")]
            [CompilerGenerated]
            private sealed class _003C_003Ec
            {
                [Token(Token = "0x400ADAD")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public static readonly _003C_003Ec _003C_003E9;

                [Token(Token = "0x400ADAE")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public static Func<KeyValuePair<string, LocationSettings.Location>, bool> _003C_003E9__14_0;

                [Token(Token = "0x400ADAF")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
                public static Func<ProductionScheme, MongoID> _003C_003E9__17_0;

                [Token(Token = "0x400ADB0")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
                public static Func<MongoID, bool> _003C_003E9__17_1;

                [Token(Token = "0x400ADB1")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public static Func<string, ResourceKey> _003C_003E9__23_0;

                [Token(Token = "0x600C351")]
                [Address(RVA = "0x9A6F50", Offset = "0x9A5950", VA = "0x1809A6F50")]
                static _003C_003Ec()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C351 token=0x600C351 RVA=0x9A6F50");
                }

                [Token(Token = "0x600C352")]
                [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
                public _003C_003Ec()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C352 token=0x600C352 RVA=0x6C2000");
                }

                [Token(Token = "0x600C353")]
                [Address(RVA = "0x9A6FF0", Offset = "0x9A59F0", VA = "0x1809A6FF0")]
                internal bool _003CLoadHideout_003Eb__14_0(KeyValuePair<string, LocationSettings.Location> x)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C353 token=0x600C353 RVA=0x9A6FF0");
                }

                [Token(Token = "0x600C354")]
                [Address(RVA = "0x9A7040", Offset = "0x9A5A40", VA = "0x1809A7040")]
                internal MongoID _003CPrepareProductionSchemesBundles_003Eb__17_0(ProductionScheme scheme)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C354 token=0x600C354 RVA=0x9A7040");
                }

                [Token(Token = "0x600C355")]
                [Address(RVA = "0x9A7070", Offset = "0x9A5A70", VA = "0x1809A7070")]
                internal bool _003CPrepareProductionSchemesBundles_003Eb__17_1(MongoID id)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C355 token=0x600C355 RVA=0x9A7070");
                }

                [Token(Token = "0x600C356")]
                [Address(RVA = "0x9A7130", Offset = "0x9A5B30", VA = "0x1809A7130")]
                internal ResourceKey _003CLoadHideoutBundles_003Eb__23_0(string x)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C356 token=0x600C356 RVA=0x9A7130");
                }
            }

            [Token(Token = "0x2001D9A")]
            [CompilerGenerated]
            private sealed class _003C_003Ec__DisplayClass15_0
            {
                [Token(Token = "0x400ADB2")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
                public GameWorld gameWorldCache;

                [Token(Token = "0x600C357")]
                [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
                public _003C_003Ec__DisplayClass15_0()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C357 token=0x600C357 RVA=0x6C2000");
                }

                [Token(Token = "0x600C358")]
                [Address(RVA = "0x9A71D0", Offset = "0x9A5BD0", VA = "0x1809A71D0")]
                internal void _003CLoadMapAndDataForHideout_003Eb__0()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C358 token=0x600C358 RVA=0x9A71D0");
                }
            }

            [Token(Token = "0x2001D9B")]
            [CompilerGenerated]
            private sealed class _003C_003Ec__DisplayClass17_0
            {
                [Token(Token = "0x400ADB3")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
                public ItemFactory itemFactory;

                [Token(Token = "0x400ADB4")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
                public TaskCompletionSource<bool> source;

                [Token(Token = "0x600C359")]
                [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
                public _003C_003Ec__DisplayClass17_0()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C359 token=0x600C359 RVA=0x6C2000");
                }

                [Token(Token = "0x600C35A")]
                [Address(RVA = "0x9A7280", Offset = "0x9A5C80", VA = "0x1809A7280")]
                internal string _003CPrepareProductionSchemesBundles_003Eb__2(MongoID id)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C35A token=0x600C35A RVA=0x9A7280");
                }

                [Token(Token = "0x600C35B")]
                [Address(RVA = "0x9A7370", Offset = "0x9A5D70", VA = "0x1809A7370")]
                internal void _003CPrepareProductionSchemesBundles_003Eb__3()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C35B token=0x600C35B RVA=0x9A7370");
                }
            }

            [Token(Token = "0x2001D9C")]
            [CompilerGenerated]
            private sealed class _003C_003Ec__DisplayClass18_0
            {
                [Token(Token = "0x400ADB5")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
                public HideoutGameLoader _003C_003E4__this;

                [Token(Token = "0x400ADB6")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
                public LocationSettings.Location location;

                [Token(Token = "0x400ADB7")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public HideoutGame localGame;

                [Token(Token = "0x600C35C")]
                [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
                public _003C_003Ec__DisplayClass18_0()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C35C token=0x600C35C RVA=0x6C2000");
                }

                [Token(Token = "0x600C35D")]
                [Address(RVA = "0x9A73E0", Offset = "0x9A5DE0", VA = "0x1809A73E0")]
                internal void _003CLocalGameCreateForHideout_003Eb__1()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C35D token=0x600C35D RVA=0x9A73E0");
                }
            }

            [Token(Token = "0x2001D9D")]
            [CompilerGenerated]
            private sealed class _003C_003Ec__DisplayClass18_1
            {
                [Token(Token = "0x400ADB8")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
                public Profile originalProfile;

                [Token(Token = "0x400ADB9")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
                public Profile savageProfile;

                [Token(Token = "0x400ADBA")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass18_0 CS_0024_003C_003E8__locals1;

                [Token(Token = "0x600C35E")]
                [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
                public _003C_003Ec__DisplayClass18_1()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C35E token=0x600C35E RVA=0x6C2000");
                }

                [Token(Token = "0x600C35F")]
                [Address(RVA = "0x9A7440", Offset = "0x9A5E40", VA = "0x1809A7440")]
                internal void _003CLocalGameCreateForHideout_003Eb__0(Result<ExitStatus, TimeSpan, ClientMetrics> result)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C35F token=0x600C35F RVA=0x9A7440");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001D9E")]
            [CompilerGenerated]
            private struct _003CLoad_003Ed__13 : IAsyncStateMachine
            {
                [Token(Token = "0x400ADBB")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400ADBC")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder<Option<HideoutGame>> _003C_003Et__builder;

                [Token(Token = "0x400ADBD")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public HideoutGameLoader _003C_003E4__this;

                [Token(Token = "0x400ADBE")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<Option<HideoutGame>> _003C_003Eu__1;

                [Token(Token = "0x600C360")]
                [Address(RVA = "0x9A74C0", Offset = "0x9A5EC0", VA = "0x1809A74C0", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C360 token=0x600C360 RVA=0x9A74C0");
                }

                [Token(Token = "0x600C361")]
                [Address(RVA = "0x9A7A90", Offset = "0x9A6490", VA = "0x1809A7A90", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C361 token=0x600C361 RVA=0x9A7A90");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001D9F")]
            [CompilerGenerated]
            private struct _003CLoadHideout_003Ed__14 : IAsyncStateMachine
            {
                [Token(Token = "0x400ADBF")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400ADC0")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder<Option<HideoutGame>> _003C_003Et__builder;

                [Token(Token = "0x400ADC1")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public HideoutGameLoader _003C_003E4__this;

                [Token(Token = "0x400ADC2")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private LocationSettings.Location _003ChideoutLocation_003E5__2;

                [Token(Token = "0x400ADC3")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                private DebugTimeMeasurer.Token _003C_003E7__wrap2;

                [Token(Token = "0x400ADC4")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
                private TaskAwaiter<IResult> _003C_003Eu__1;

                [Token(Token = "0x400ADC5")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
                private TaskAwaiter<GameWorld> _003C_003Eu__2;

                [Token(Token = "0x400ADC6")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
                private TaskAwaiter<HideoutGame> _003C_003Eu__3;

                [Token(Token = "0x600C362")]
                [Address(RVA = "0x9A7B00", Offset = "0x9A6500", VA = "0x1809A7B00", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C362 token=0x600C362 RVA=0x9A7B00");
                }

                [Token(Token = "0x600C363")]
                [Address(RVA = "0x9A8C50", Offset = "0x9A7650", VA = "0x1809A8C50", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C363 token=0x600C363 RVA=0x9A8C50");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DA0")]
            [CompilerGenerated]
            private struct _003CLoadHideoutBundles_003Ed__23 : IAsyncStateMachine
            {
                [Token(Token = "0x400ADC7")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400ADC8")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400ADC9")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public HideoutGameLoader _003C_003E4__this;

                [Token(Token = "0x400ADCA")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                public YieldDelegate yield;

                [Token(Token = "0x400ADCB")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                private DebugTimeMeasurer.Token _003C_003E7__wrap1;

                [Token(Token = "0x400ADCC")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
                private TaskAwaiter _003C_003Eu__1;

                [Token(Token = "0x600C364")]
                [Address(RVA = "0x9A8CC0", Offset = "0x9A76C0", VA = "0x1809A8CC0", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C364 token=0x600C364 RVA=0x9A8CC0");
                }

                [Token(Token = "0x600C365")]
                [Address(RVA = "0x9A95A0", Offset = "0x9A7FA0", VA = "0x1809A95A0", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C365 token=0x600C365 RVA=0x9A95A0");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DA1")]
            [CompilerGenerated]
            private struct _003CLoadHideoutMap_003Ed__20 : IAsyncStateMachine
            {
                [Token(Token = "0x400ADCD")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400ADCE")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400ADCF")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public HideoutGameLoader _003C_003E4__this;

                [Token(Token = "0x400ADD0")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private int _003CtimeSliceBefore_003E5__2;

                [Token(Token = "0x400ADD1")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
                private int _003CbufferSizeBefore_003E5__3;

                [Token(Token = "0x400ADD2")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                private TaskAwaiter<ModernLoadScenesFromPreset.SceneToken> _003C_003Eu__1;

                [Token(Token = "0x600C366")]
                [Address(RVA = "0x9A9600", Offset = "0x9A8000", VA = "0x1809A9600", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C366 token=0x600C366 RVA=0x9A9600");
                }

                [Token(Token = "0x600C367")]
                [Address(RVA = "0x9A9F30", Offset = "0x9A8930", VA = "0x1809A9F30", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C367 token=0x600C367 RVA=0x9A9F30");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DA2")]
            [CompilerGenerated]
            private struct _003CLoadHideoutResources_003Ed__16 : IAsyncStateMachine
            {
                [Token(Token = "0x400ADD3")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400ADD4")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400ADD5")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public HideoutGameLoader _003C_003E4__this;

                [Token(Token = "0x400ADD6")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private DebugTimeMeasurer.Token _003C_003E7__wrap1;

                [Token(Token = "0x400ADD7")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                private TaskAwaiter _003C_003Eu__1;

                [Token(Token = "0x600C368")]
                [Address(RVA = "0x9A9F90", Offset = "0x9A8990", VA = "0x1809A9F90", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C368 token=0x600C368 RVA=0x9A9F90");
                }

                [Token(Token = "0x600C369")]
                [Address(RVA = "0x9AA9E0", Offset = "0x9A93E0", VA = "0x1809AA9E0", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C369 token=0x600C369 RVA=0x9AA9E0");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DA3")]
            [CompilerGenerated]
            private struct _003CLoadMapAndDataForHideout_003Ed__15 : IAsyncStateMachine
            {
                [Token(Token = "0x400ADD8")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400ADD9")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder<GameWorld> _003C_003Et__builder;

                [Token(Token = "0x400ADDA")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public HideoutGameLoader _003C_003E4__this;

                [Token(Token = "0x400ADDB")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private _003C_003Ec__DisplayClass15_0 _003C_003E8__1;

                [Token(Token = "0x400ADDC")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                private string _003CprofileId_003E5__2;

                [Token(Token = "0x400ADDD")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
                private GameWorld _003CgameWorld_003E5__3;

                [Token(Token = "0x400ADDE")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
                private DebugTimeMeasurer.Token _003C_003E7__wrap3;

                [Token(Token = "0x400ADDF")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
                private TaskAwaiter _003C_003Eu__1;

                [Token(Token = "0x400ADE0")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
                private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

                [Token(Token = "0x600C36A")]
                [Address(RVA = "0x9AAA40", Offset = "0x9A9440", VA = "0x1809AAA40", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C36A token=0x600C36A RVA=0x9AAA40");
                }

                [Token(Token = "0x600C36B")]
                [Address(RVA = "0x9ABC40", Offset = "0x9AA640", VA = "0x1809ABC40", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C36B token=0x600C36B RVA=0x9ABC40");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DA4")]
            [CompilerGenerated]
            private struct _003CLocalGameCreateForHideout_003Ed__18 : IAsyncStateMachine
            {
                [Token(Token = "0x400ADE1")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400ADE2")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder<HideoutGame> _003C_003Et__builder;

                [Token(Token = "0x400ADE3")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public HideoutGameLoader _003C_003E4__this;

                [Token(Token = "0x400ADE4")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                public LocationSettings.Location location;

                [Token(Token = "0x400ADE5")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                public GameWorld gameWorld;

                [Token(Token = "0x400ADE6")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
                public TimeAndWeatherSettings timeAndWeather;

                [Token(Token = "0x400ADE7")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
                private _003C_003Ec__DisplayClass18_0 _003C_003E8__1;

                [Token(Token = "0x400ADE8")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
                private TaskAwaiter _003C_003Eu__1;

                [Token(Token = "0x600C36C")]
                [Address(RVA = "0x9ABCB0", Offset = "0x9AA6B0", VA = "0x1809ABCB0", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C36C token=0x600C36C RVA=0x9ABCB0");
                }

                [Token(Token = "0x600C36D")]
                [Address(RVA = "0x9ACAB0", Offset = "0x9AB4B0", VA = "0x1809ACAB0", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C36D token=0x600C36D RVA=0x9ACAB0");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DA5")]
            [CompilerGenerated]
            private struct _003CUnloadHideout_003Ed__27 : IAsyncStateMachine
            {
                [Token(Token = "0x400ADE9")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400ADEA")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400ADEB")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public HideoutGameLoader _003C_003E4__this;

                [Token(Token = "0x400ADEC")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<Option<HideoutGame>> _003C_003Eu__1;

                [Token(Token = "0x400ADED")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                private TaskAwaiter _003C_003Eu__2;

                [Token(Token = "0x600C36E")]
                [Address(RVA = "0x9ACB20", Offset = "0x9AB520", VA = "0x1809ACB20", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C36E token=0x600C36E RVA=0x9ACB20");
                }

                [Token(Token = "0x600C36F")]
                [Address(RVA = "0x9AD6F0", Offset = "0x9AC0F0", VA = "0x1809AD6F0", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C36F token=0x600C36F RVA=0x9AD6F0");
                }
            }

            [Token(Token = "0x400ADA3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            private TarkovApplication _application;

            [Token(Token = "0x400ADA4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            private Task<Option<HideoutGame>> _loadHideoutTask;

            [Token(Token = "0x400ADA5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            private Task _loadHideoutMapTask;

            [Token(Token = "0x400ADA6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private Task _loadHideoutBundlesTask;

            [Token(Token = "0x400ADA7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private GameWorld _hideoutGameWorld;

            [Token(Token = "0x400ADA8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private LevelSettings _hideoutLevelSettings;

            [Token(Token = "0x400ADA9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private ModernLoadScenesFromPreset.SceneToken _hideoutSceneToken;

            [Token(Token = "0x400ADAA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private DependencyGraph<IEasyBundle>.Token _productionSchemesBundles;

            [Token(Token = "0x400ADAB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            public HideoutPlayerOwner _playerOwner;

            [Token(Token = "0x400ADAC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
            private readonly CompositeDisposable _unsubscriber;

            [Token(Token = "0x17001CF4")]
            public bool IsLoaded
            {
                [Token(Token = "0x600C340")]
                [Address(RVA = "0x9A4990", Offset = "0x9A3390", VA = "0x1809A4990")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C340 token=0x600C340 RVA=0x9A4990"); }
            }

            [Token(Token = "0x600C341")]
            [Address(RVA = "0x9A4A60", Offset = "0x9A3460", VA = "0x1809A4A60")]
            public HideoutGameLoader(TarkovApplication application)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C341 token=0x600C341 RVA=0x9A4A60");
            }

            [Token(Token = "0x600C342")]
            [Address(RVA = "0x9A4BB0", Offset = "0x9A35B0", VA = "0x1809A4BB0")]
            [AsyncStateMachine(typeof(_003CLoad_003Ed__13))]
            public Task<Option<HideoutGame>> Load()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C342 token=0x600C342 RVA=0x9A4BB0");
            }

            [Token(Token = "0x600C343")]
            [Address(RVA = "0x9A4D30", Offset = "0x9A3730", VA = "0x1809A4D30")]
            [AsyncStateMachine(typeof(_003CLoadHideout_003Ed__14))]
            private Task<Option<HideoutGame>> LoadHideout()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C343 token=0x600C343 RVA=0x9A4D30");
            }

            [Token(Token = "0x600C344")]
            [Address(RVA = "0x9A4ED0", Offset = "0x9A38D0", VA = "0x1809A4ED0")]
            [AsyncStateMachine(typeof(_003CLoadMapAndDataForHideout_003Ed__15))]
            private Task<GameWorld> LoadMapAndDataForHideout()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C344 token=0x600C344 RVA=0x9A4ED0");
            }

            [Token(Token = "0x600C345")]
            [Address(RVA = "0x9A5070", Offset = "0x9A3A70", VA = "0x1809A5070")]
            [AsyncStateMachine(typeof(_003CLoadHideoutResources_003Ed__16))]
            private Task LoadHideoutResources()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C345 token=0x600C345 RVA=0x9A5070");
            }

            [Token(Token = "0x600C346")]
            [Address(RVA = "0x9A5220", Offset = "0x9A3C20", VA = "0x1809A5220")]
            private Task PrepareProductionSchemesBundles()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C346 token=0x600C346 RVA=0x9A5220");
            }

            [Token(Token = "0x600C347")]
            [Address(RVA = "0x9A5880", Offset = "0x9A4280", VA = "0x1809A5880")]
            [AsyncStateMachine(typeof(_003CLocalGameCreateForHideout_003Ed__18))]
            private Task<HideoutGame> LocalGameCreateForHideout(
                GameWorld gameWorld,
                LocationSettings.Location location,
                TimeAndWeatherSettings timeAndWeather
            )
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C347 token=0x600C347 RVA=0x9A5880");
            }

            [Token(Token = "0x600C348")]
            [Address(RVA = "0x9A5B00", Offset = "0x9A4500", VA = "0x1809A5B00")]
            private void OnHideoutStart()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C348 token=0x600C348 RVA=0x9A5B00");
            }

            [Token(Token = "0x600C349")]
            [Address(RVA = "0x9A6200", Offset = "0x9A4C00", VA = "0x1809A6200")]
            [AsyncStateMachine(typeof(_003CLoadHideoutMap_003Ed__20))]
            private Task LoadHideoutMap()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C349 token=0x600C349 RVA=0x9A6200");
            }

            [Token(Token = "0x600C34A")]
            [Address(RVA = "0x9A63B0", Offset = "0x9A4DB0", VA = "0x1809A63B0")]
            public void LoadMap()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C34A token=0x600C34A RVA=0x9A63B0");
            }

            [Token(Token = "0x600C34B")]
            [Address(RVA = "0x9A64F0", Offset = "0x9A4EF0", VA = "0x1809A64F0")]
            public void LoadBundles()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C34B token=0x600C34B RVA=0x9A64F0");
            }

            [Token(Token = "0x600C34C")]
            [Address(RVA = "0x9A66E0", Offset = "0x9A50E0", VA = "0x1809A66E0")]
            [AsyncStateMachine(typeof(_003CLoadHideoutBundles_003Ed__23))]
            private Task LoadHideoutBundles(YieldDelegate yield)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C34C token=0x600C34C RVA=0x9A66E0");
            }

            [Token(Token = "0x600C34D")]
            [Address(RVA = "0x9A68F0", Offset = "0x9A52F0", VA = "0x1809A68F0")]
            public void ReInit()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C34D token=0x600C34D RVA=0x9A68F0");
            }

            [Token(Token = "0x600C34E")]
            [Address(RVA = "0x9A6A60", Offset = "0x9A5460", VA = "0x1809A6A60")]
            private void DeInit()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C34E token=0x600C34E RVA=0x9A6A60");
            }

            [Token(Token = "0x600C34F")]
            [Address(RVA = "0x9A6CE0", Offset = "0x9A56E0", VA = "0x1809A6CE0")]
            public void HideHideout()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C34F token=0x600C34F RVA=0x9A6CE0");
            }

            [Token(Token = "0x600C350")]
            [Address(RVA = "0x9A6DA0", Offset = "0x9A57A0", VA = "0x1809A6DA0")]
            [AsyncStateMachine(typeof(_003CUnloadHideout_003Ed__27))]
            public Task UnloadHideout()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C350 token=0x600C350 RVA=0x9A6DA0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DA6")]
        [CompilerGenerated]
        private struct _003CHideoutSelectedHandler_003Ed__4 : IAsyncStateMachine
        {
            [Token(Token = "0x400ADEE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400ADEF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400ADF0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public HideoutController _003C_003E4__this;

            [Token(Token = "0x400ADF1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public HideoutEntryPoint entryPoint;

            [Token(Token = "0x400ADF2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x400ADF3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter _003C_003Eu__2;

            [Token(Token = "0x600C370")]
            [Address(RVA = "0x9AD750", Offset = "0x9AC150", VA = "0x1809AD750", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C370 token=0x600C370 RVA=0x9AD750");
            }

            [Token(Token = "0x600C371")]
            [Address(RVA = "0x9ADF40", Offset = "0x9AC940", VA = "0x1809ADF40", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C371 token=0x600C371 RVA=0x9ADF40");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DA7")]
        [CompilerGenerated]
        private struct _003CTryLoadHideout_003Ed__5 : IAsyncStateMachine
        {
            [Token(Token = "0x400ADF4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400ADF5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x400ADF6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public HideoutController _003C_003E4__this;

            [Token(Token = "0x400ADF7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter<Option<HideoutGame>> _003C_003Eu__1;

            [Token(Token = "0x600C372")]
            [Address(RVA = "0x9ADFA0", Offset = "0x9AC9A0", VA = "0x1809ADFA0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C372 token=0x600C372 RVA=0x9ADFA0");
            }

            [Token(Token = "0x600C373")]
            [Address(RVA = "0x9AE4E0", Offset = "0x9ACEE0", VA = "0x1809AE4E0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C373 token=0x600C373 RVA=0x9AE4E0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DA8")]
        [CompilerGenerated]
        private struct _003CUnloadHideout_003Ed__8 : IAsyncStateMachine
        {
            [Token(Token = "0x400ADF8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400ADF9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400ADFA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public HideoutController _003C_003E4__this;

            [Token(Token = "0x400ADFB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600C374")]
            [Address(RVA = "0x9AE550", Offset = "0x9ACF50", VA = "0x1809AE550", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C374 token=0x600C374 RVA=0x9AE550");
            }

            [Token(Token = "0x600C375")]
            [Address(RVA = "0x9AE9E0", Offset = "0x9AD3E0", VA = "0x1809AE9E0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C375 token=0x600C375 RVA=0x9AE9E0");
            }
        }

        [Token(Token = "0x400AD80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly TarkovApplication _application;

        [Token(Token = "0x400AD81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly HideoutEntrance _hideoutEntrance;

        [Token(Token = "0x400AD82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly HideoutGameLoader _hideoutGameLoader;

        [Token(Token = "0x600C329")]
        [Address(RVA = "0x9A1680", Offset = "0x9A0080", VA = "0x1809A1680")]
        public HideoutController(TarkovApplication application)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C329 token=0x600C329 RVA=0x9A1680");
        }

        [Token(Token = "0x600C32A")]
        [Address(RVA = "0x9A1960", Offset = "0x9A0360", VA = "0x1809A1960")]
        [AsyncStateMachine(typeof(_003CHideoutSelectedHandler_003Ed__4))]
        public Task HideoutSelectedHandler(HideoutEntryPoint entryPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C32A token=0x600C32A RVA=0x9A1960");
        }

        [Token(Token = "0x600C32B")]
        [Address(RVA = "0x9A1B70", Offset = "0x9A0570", VA = "0x1809A1B70")]
        [AsyncStateMachine(typeof(_003CTryLoadHideout_003Ed__5))]
        private Task<bool> TryLoadHideout()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C32B token=0x600C32B RVA=0x9A1B70");
        }

        [Token(Token = "0x600C32C")]
        [Address(RVA = "0x9A1CF0", Offset = "0x9A06F0", VA = "0x1809A1CF0")]
        public void StartLoadHideoutMap()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C32C token=0x600C32C RVA=0x9A1CF0");
        }

        [Token(Token = "0x600C32D")]
        [Address(RVA = "0x9A1E40", Offset = "0x9A0840", VA = "0x1809A1E40")]
        public void StartLoadHideoutBundles()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C32D token=0x600C32D RVA=0x9A1E40");
        }

        [Token(Token = "0x600C32E")]
        [Address(RVA = "0x9A1E60", Offset = "0x9A0860", VA = "0x1809A1E60")]
        [AsyncStateMachine(typeof(_003CUnloadHideout_003Ed__8))]
        public Task UnloadHideout()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C32E token=0x600C32E RVA=0x9A1E60");
        }

        [Token(Token = "0x600C32F")]
        [Address(RVA = "0x9A2010", Offset = "0x9A0A10", VA = "0x1809A2010")]
        public void HideHideout()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C32F token=0x600C32F RVA=0x9A2010");
        }
    }

    [Token(Token = "0x2001DA9")]
    public sealed class NarrateController
    {
        [Serializable]
        [Token(Token = "0x2001DAA")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400AE05")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400AE06")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<string, ResourceKey> _003C_003E9__11_0;

            [Token(Token = "0x600C381")]
            [Address(RVA = "0x9AFC50", Offset = "0x9AE650", VA = "0x1809AFC50")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C381 token=0x600C381 RVA=0x9AFC50");
            }

            [Token(Token = "0x600C382")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C382 token=0x600C382 RVA=0x6C2000");
            }

            [Token(Token = "0x600C383")]
            [Address(RVA = "0x9AFCF0", Offset = "0x9AE6F0", VA = "0x1809AFCF0")]
            internal ResourceKey _003CLoadBundles_003Eb__11_0(string x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C383 token=0x600C383 RVA=0x9AFCF0");
            }
        }

        [Token(Token = "0x2001DAB")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass10_0
        {
            [Token(Token = "0x400AE07")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public MongoID traderId;

            [Token(Token = "0x400AE08")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public NarrateController _003C_003E4__this;

            [Token(Token = "0x400AE09")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public TaskCompletionSource finishTask;

            [Token(Token = "0x600C384")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass10_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C384 token=0x600C384 RVA=0x6C2000");
            }

            [Token(Token = "0x600C385")]
            [Address(RVA = "0x9AFD90", Offset = "0x9AE790", VA = "0x1809AFD90")]
            internal bool _003CShow_003Eb__0(Trader trader)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C385 token=0x600C385 RVA=0x9AFD90");
            }

            [Token(Token = "0x600C386")]
            [Address(RVA = "0x9AFE90", Offset = "0x9AE890", VA = "0x1809AFE90")]
            internal void _003CShow_003Eb__2()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C386 token=0x600C386 RVA=0x9AFE90");
            }

            [Token(Token = "0x600C387")]
            [Address(RVA = "0x9AFFE0", Offset = "0x9AE9E0", VA = "0x1809AFFE0")]
            internal void _003CShow_003Eg__FinishShow_007C1()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C387 token=0x600C387 RVA=0x9AFFE0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DAC")]
        [CompilerGenerated]
        private struct _003CHide_003Ed__14 : IAsyncStateMachine
        {
            [Token(Token = "0x400AE0A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AE0B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AE0C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public NarrateController _003C_003E4__this;

            [Token(Token = "0x400AE0D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public bool withError;

            [Token(Token = "0x400AE0E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600C388")]
            [Address(RVA = "0x9B0040", Offset = "0x9AEA40", VA = "0x1809B0040", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C388 token=0x600C388 RVA=0x9B0040");
            }

            [Token(Token = "0x600C389")]
            [Address(RVA = "0x9B0C80", Offset = "0x9AF680", VA = "0x1809B0C80", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C389 token=0x600C389 RVA=0x9B0C80");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DAD")]
        [CompilerGenerated]
        private struct _003CLoadBundles_003Ed__11 : IAsyncStateMachine
        {
            [Token(Token = "0x400AE0F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AE10")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AE11")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public NarrateController _003C_003E4__this;

            [Token(Token = "0x400AE12")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private DebugTimeMeasurer.Token _003C_003E7__wrap1;

            [Token(Token = "0x400AE13")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600C38A")]
            [Address(RVA = "0x9B0CE0", Offset = "0x9AF6E0", VA = "0x1809B0CE0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C38A token=0x600C38A RVA=0x9B0CE0");
            }

            [Token(Token = "0x600C38B")]
            [Address(RVA = "0x9B15B0", Offset = "0x9AFFB0", VA = "0x1809B15B0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C38B token=0x600C38B RVA=0x9B15B0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DAE")]
        [CompilerGenerated]
        private struct _003CShow_003Ed__10 : IAsyncStateMachine
        {
            [Token(Token = "0x400AE14")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AE15")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AE16")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public NarrateController _003C_003E4__this;

            [Token(Token = "0x400AE17")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public Profile.ETraderType vendor;

            [Token(Token = "0x400AE18")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

            [Token(Token = "0x400AE19")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public MongoID? dialogId;

            [Token(Token = "0x400AE1A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
            private ClientBackendDialogController _003CdialogController_003E5__2;

            [Token(Token = "0x400AE1B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x400AE1C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
            private TaskAwaiter _003C_003Eu__2;

            [Token(Token = "0x400AE1D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
            private YieldAwaitable.YieldAwaiter _003C_003Eu__3;

            [Token(Token = "0x600C38C")]
            [Address(RVA = "0x9B1610", Offset = "0x9B0010", VA = "0x1809B1610", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C38C token=0x600C38C RVA=0x9B1610");
            }

            [Token(Token = "0x600C38D")]
            [Address(RVA = "0x9B3920", Offset = "0x9B2320", VA = "0x1809B3920", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C38D token=0x600C38D RVA=0x9B3920");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DAF")]
        [CompilerGenerated]
        private struct _003CShowDialog_003Ed__12 : IAsyncStateMachine
        {
            [Token(Token = "0x400AE1E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AE1F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AE20")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public NarrateController _003C_003E4__this;

            [Token(Token = "0x400AE21")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public Profile.ETraderType source;

            [Token(Token = "0x400AE22")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public MongoID? dialogId;

            [Token(Token = "0x400AE23")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600C38E")]
            [Address(RVA = "0x9B3980", Offset = "0x9B2380", VA = "0x1809B3980", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C38E token=0x600C38E RVA=0x9B3980");
            }

            [Token(Token = "0x600C38F")]
            [Address(RVA = "0x9B3ED0", Offset = "0x9B28D0", VA = "0x1809B3ED0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C38F token=0x600C38F RVA=0x9B3ED0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DB0")]
        [CompilerGenerated]
        private struct _003CShowDialogScreen_003Ed__16 : IAsyncStateMachine
        {
            [Token(Token = "0x400AE24")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AE25")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AE26")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public Profile.ETraderType source;

            [Token(Token = "0x400AE27")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public NarrateController _003C_003E4__this;

            [Token(Token = "0x400AE28")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public NPCObject npc;

            [Token(Token = "0x400AE29")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public MongoID? dialogId;

            [Token(Token = "0x400AE2A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
            private MongoID _003CtraderId_003E5__2;

            [Token(Token = "0x400AE2B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
            private MainMenuShowOperation _003CmainMenuOperation_003E5__3;

            [Token(Token = "0x400AE2C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
            private ITraderAnimationController _003CanimationController_003E5__4;

            [Token(Token = "0x400AE2D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600C390")]
            [Address(RVA = "0x9B3F30", Offset = "0x9B2930", VA = "0x1809B3F30", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C390 token=0x600C390 RVA=0x9B3F30");
            }

            [Token(Token = "0x600C391")]
            [Address(RVA = "0x9B4710", Offset = "0x9B3110", VA = "0x1809B4710", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C391 token=0x600C391 RVA=0x9B4710");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DB1")]
        [CompilerGenerated]
        private struct _003CUnload_003Ed__15 : IAsyncStateMachine
        {
            [Token(Token = "0x400AE2E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AE2F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AE30")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public NarrateController _003C_003E4__this;

            [Token(Token = "0x400AE31")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600C392")]
            [Address(RVA = "0x9B4770", Offset = "0x9B3170", VA = "0x1809B4770", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C392 token=0x600C392 RVA=0x9B4770");
            }

            [Token(Token = "0x600C393")]
            [Address(RVA = "0x9B4C90", Offset = "0x9B3690", VA = "0x1809B4C90", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C393 token=0x600C393 RVA=0x9B4C90");
            }
        }

        [Token(Token = "0x400ADFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static VendorScenePresets Scenes;

        [Token(Token = "0x400ADFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly TarkovApplication _application;

        [Token(Token = "0x400ADFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly CompositeDisposable _unsubscriber;

        [Token(Token = "0x400ADFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private NarrateGame _game;

        [Token(Token = "0x400AE00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private NarrateGameWorld _gameWorld;

        [Token(Token = "0x400AE01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private LevelSettings _levelSettings;

        [Token(Token = "0x400AE02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private NPCObject _npcObject;

        [Token(Token = "0x400AE03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Task _loadBundlesTask;

        [Token(Token = "0x400AE04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private ClientBackendDialogController _dialogController;

        [Token(Token = "0x600C376")]
        [Address(RVA = "0x9AEA40", Offset = "0x9AD440", VA = "0x1809AEA40")]
        public NarrateController(TarkovApplication application)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C376 token=0x600C376 RVA=0x9AEA40");
        }

        [Token(Token = "0x600C377")]
        [Address(RVA = "0x9AEB90", Offset = "0x9AD590", VA = "0x1809AEB90")]
        [AsyncStateMachine(typeof(_003CShow_003Ed__10))]
        public Task Show(Profile.ETraderType vendor, MongoID? dialogId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C377 token=0x600C377 RVA=0x9AEB90");
        }

        [Token(Token = "0x600C378")]
        [Address(RVA = "0x9AEDE0", Offset = "0x9AD7E0", VA = "0x1809AEDE0")]
        [AsyncStateMachine(typeof(_003CLoadBundles_003Ed__11))]
        private Task LoadBundles()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C378 token=0x600C378 RVA=0x9AEDE0");
        }

        [Token(Token = "0x600C379")]
        [Address(RVA = "0x9AEF90", Offset = "0x9AD990", VA = "0x1809AEF90")]
        [AsyncStateMachine(typeof(_003CShowDialog_003Ed__12))]
        private Task ShowDialog(Profile.ETraderType source, MongoID? dialogId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C379 token=0x600C379 RVA=0x9AEF90");
        }

        [Token(Token = "0x600C37A")]
        [Address(RVA = "0x9AF1E0", Offset = "0x9ADBE0", VA = "0x1809AF1E0")]
        private void End()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C37A token=0x600C37A RVA=0x9AF1E0");
        }

        [Token(Token = "0x600C37B")]
        [Address(RVA = "0x9AF3F0", Offset = "0x9ADDF0", VA = "0x1809AF3F0")]
        [AsyncStateMachine(typeof(_003CHide_003Ed__14))]
        public Task Hide(bool withError = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C37B token=0x600C37B RVA=0x9AF3F0");
        }

        [Token(Token = "0x600C37C")]
        [Address(RVA = "0x9AF5B0", Offset = "0x9ADFB0", VA = "0x1809AF5B0")]
        [AsyncStateMachine(typeof(_003CUnload_003Ed__15))]
        public Task Unload()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C37C token=0x600C37C RVA=0x9AF5B0");
        }

        [Token(Token = "0x600C37D")]
        [Address(RVA = "0x9AF760", Offset = "0x9AE160", VA = "0x1809AF760")]
        [AsyncStateMachine(typeof(_003CShowDialogScreen_003Ed__16))]
        private Task ShowDialogScreen(Profile.ETraderType source, NPCObject npc, MongoID? dialogId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C37D token=0x600C37D RVA=0x9AF760");
        }

        [Token(Token = "0x600C37E")]
        [Address(RVA = "0x9AFA00", Offset = "0x9AE400", VA = "0x1809AFA00")]
        private void HandleActionFinished(DialogAction dialogAction)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C37E token=0x600C37E RVA=0x9AFA00");
        }

        [Token(Token = "0x600C37F")]
        [Address(RVA = "0x9AFAF0", Offset = "0x9AE4F0", VA = "0x1809AFAF0")]
        static NarrateController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C37F token=0x600C37F RVA=0x9AFAF0");
        }

        [Token(Token = "0x600C380")]
        [Address(RVA = "0x9AFBB0", Offset = "0x9AE5B0", VA = "0x1809AFBB0")]
        [CompilerGenerated]
        private void _003CShowDialogScreen_003Eb__16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C380 token=0x600C380 RVA=0x9AFBB0");
        }
    }

    [Token(Token = "0x2001DB2")]
    private sealed class PendingCharacterSelection
    {
        [Token(Token = "0x400AE32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string ProfileId;

        [Token(Token = "0x600C394")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PendingCharacterSelection()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C394 token=0x600C394 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001DB3")]
    private enum EPrepareGameResult
    {
        [Token(Token = "0x400AE34")]
        Success,

        [Token(Token = "0x400AE35")]
        ProfileCreationCancelled,

        [Token(Token = "0x400AE36")]
        Failed,
    }

    [Token(Token = "0x2001DB4")]
    private readonly struct CharacterSelectionBootstrapResult
    {
        [Token(Token = "0x400AE37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private readonly CharacterSelectionDataResponse Profiles__BackingField;

        [Token(Token = "0x400AE38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private readonly SeasonalPerksData SeasonalPerks__BackingField;

        [Token(Token = "0x400AE39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private readonly ExtensionsSettings ExpansionsSettings__BackingField;

        [Token(Token = "0x17001CF5")]
        public CharacterSelectionDataResponse Profiles
        {
            [Token(Token = "0x600C395")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C395 token=0x600C395 RVA=0x9B4CF0"); }
        }

        [Token(Token = "0x17001CF6")]
        public SeasonalPerksData SeasonalPerks
        {
            [Token(Token = "0x600C396")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C396 token=0x600C396 RVA=0x911A20"); }
        }

        [Token(Token = "0x17001CF7")]
        public ExtensionsSettings ExpansionsSettings
        {
            [Token(Token = "0x600C397")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C397 token=0x600C397 RVA=0x747140"); }
        }

        [Token(Token = "0x600C398")]
        [Address(RVA = "0x9B4D00", Offset = "0x9B3700", VA = "0x1809B4D00")]
        public CharacterSelectionBootstrapResult(
            CharacterSelectionDataResponse profiles,
            SeasonalPerksData seasonalPerks,
            ExtensionsSettings expansionsSettings
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C398 token=0x600C398 RVA=0x9B4D00");
        }
    }

    [Token(Token = "0x2001DB5")]
    private sealed class ItemTemplatesDataLoader
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DB6")]
        [CompilerGenerated]
        private struct _003CLoad_003Ed__1 : IAsyncStateMachine
        {
            [Token(Token = "0x400AE3B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AE3C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AE3D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public IEftSession session;

            [Token(Token = "0x400AE3E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public ItemTemplatesDataLoader _003C_003E4__this;

            [Token(Token = "0x400AE3F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public IClientBackEnd<IEftSession> clientBackEnd;

            [Token(Token = "0x400AE40")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<ItemTemplates> _003C_003Eu__1;

            [Token(Token = "0x400AE41")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private TaskAwaiter<ItemFactory> _003C_003Eu__2;

            [Token(Token = "0x600C39B")]
            [Address(RVA = "0x9B5080", Offset = "0x9B3A80", VA = "0x1809B5080", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C39B token=0x600C39B RVA=0x9B5080");
            }

            [Token(Token = "0x600C39C")]
            [Address(RVA = "0x9B5690", Offset = "0x9B4090", VA = "0x1809B5690", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C39C token=0x600C39C RVA=0x9B5690");
            }
        }

        [Token(Token = "0x400AE3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private ItemTemplates _cachedItemTemplates;

        [Token(Token = "0x600C399")]
        [Address(RVA = "0x9B4E00", Offset = "0x9B3800", VA = "0x1809B4E00")]
        [AsyncStateMachine(typeof(_003CLoad_003Ed__1))]
        public Task Load(IEftSession session, IClientBackEnd<IEftSession> clientBackEnd)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C399 token=0x600C399 RVA=0x9B4E00");
        }

        [Token(Token = "0x600C39A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ItemTemplatesDataLoader()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C39A token=0x600C39A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001DB7")]
    private sealed class CustomizationDataLoader
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DB8")]
        [CompilerGenerated]
        private struct _003CLoad_003Ed__2 : IAsyncStateMachine
        {
            [Token(Token = "0x400AE43")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AE44")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AE45")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public IClientSession session;

            [Token(Token = "0x400AE46")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public CustomizationDataLoader _003C_003E4__this;

            [Token(Token = "0x400AE47")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<Dictionary<MongoID, BaseCustomizationItem>> _003C_003Eu__1;

            [Token(Token = "0x400AE48")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<AvailableCustomizationsResponse> _003C_003Eu__2;

            [Token(Token = "0x600C3A0")]
            [Address(RVA = "0x9B5B00", Offset = "0x9B4500", VA = "0x1809B5B00", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3A0 token=0x600C3A0 RVA=0x9B5B00");
            }

            [Token(Token = "0x600C3A1")]
            [Address(RVA = "0x9B6050", Offset = "0x9B4A50", VA = "0x1809B6050", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3A1 token=0x600C3A1 RVA=0x9B6050");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DB9")]
        [CompilerGenerated]
        private struct _003CLoadTemplates_003Ed__1 : IAsyncStateMachine
        {
            [Token(Token = "0x400AE49")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AE4A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AE4B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public IClientSession session;

            [Token(Token = "0x400AE4C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public CustomizationDataLoader _003C_003E4__this;

            [Token(Token = "0x400AE4D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<Dictionary<MongoID, BaseCustomizationItem>> _003C_003Eu__1;

            [Token(Token = "0x600C3A2")]
            [Address(RVA = "0x9B60B0", Offset = "0x9B4AB0", VA = "0x1809B60B0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3A2 token=0x600C3A2 RVA=0x9B60B0");
            }

            [Token(Token = "0x600C3A3")]
            [Address(RVA = "0x9B6410", Offset = "0x9B4E10", VA = "0x1809B6410", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3A3 token=0x600C3A3 RVA=0x9B6410");
            }
        }

        [Token(Token = "0x400AE42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private Dictionary<MongoID, BaseCustomizationItem> _cachedCustomizations;

        [Token(Token = "0x600C39D")]
        [Address(RVA = "0x9B56F0", Offset = "0x9B40F0", VA = "0x1809B56F0")]
        [AsyncStateMachine(typeof(_003CLoadTemplates_003Ed__1))]
        public Task LoadTemplates(IClientSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C39D token=0x600C39D RVA=0x9B56F0");
        }

        [Token(Token = "0x600C39E")]
        [Address(RVA = "0x9B58F0", Offset = "0x9B42F0", VA = "0x1809B58F0")]
        [AsyncStateMachine(typeof(_003CLoad_003Ed__2))]
        public Task Load(IClientSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C39E token=0x600C39E RVA=0x9B58F0");
        }

        [Token(Token = "0x600C39F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public CustomizationDataLoader()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C39F token=0x600C39F RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001DBA")]
    private sealed class GlobalsDataLoader
    {
        [Token(Token = "0x2001DBB")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass13_0
        {
            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DBC")]
            private struct _003C_003CLoad_003Eg__LoadBattlePasses_007C9_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AE5D")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AE5E")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AE5F")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

                [Token(Token = "0x400AE60")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<GlobalConfiguration.BattlePassConfig> _003C_003Eu__1;

                [Token(Token = "0x600C3BC")]
                [Address(RVA = "0x9B8CA0", Offset = "0x9B76A0", VA = "0x1809B8CA0", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3BC token=0x600C3BC RVA=0x9B8CA0");
                }

                [Token(Token = "0x600C3BD")]
                [Address(RVA = "0x9B90F0", Offset = "0x9B7AF0", VA = "0x1809B90F0", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3BD token=0x600C3BD RVA=0x9B90F0");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DBD")]
            private struct _003C_003CLoad_003Eg__LoadClientSettings_007C1_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AE61")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AE62")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AE63")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

                [Token(Token = "0x400AE64")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<ClientSettingsResponse> _003C_003Eu__1;

                [Token(Token = "0x600C3BE")]
                [Address(RVA = "0x9B9150", Offset = "0x9B7B50", VA = "0x1809B9150", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3BE token=0x600C3BE RVA=0x9B9150");
                }

                [Token(Token = "0x600C3BF")]
                [Address(RVA = "0x9B94B0", Offset = "0x9B7EB0", VA = "0x1809B94B0", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3BF token=0x600C3BF RVA=0x9B94B0");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DBE")]
            private struct _003C_003CLoad_003Eg__LoadCutscenesSubtitles_007C12_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AE65")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AE66")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AE67")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

                [Token(Token = "0x400AE68")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<Result<Dictionary<MongoID, SubtitleParams[]>>> _003C_003Eu__1;

                [Token(Token = "0x600C3C0")]
                [Address(RVA = "0x9B9510", Offset = "0x9B7F10", VA = "0x1809B9510", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3C0 token=0x600C3C0 RVA=0x9B9510");
                }

                [Token(Token = "0x600C3C1")]
                [Address(RVA = "0x9B9880", Offset = "0x9B8280", VA = "0x1809B9880", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3C1 token=0x600C3C1 RVA=0x9B9880");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DBF")]
            private struct _003C_003CLoad_003Eg__LoadGlobalsConfig_007C0_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AE69")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AE6A")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AE6B")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

                [Token(Token = "0x400AE6C")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<UnparsedData> _003C_003Eu__1;

                [Token(Token = "0x600C3C2")]
                [Address(RVA = "0x9B98E0", Offset = "0x9B82E0", VA = "0x1809B98E0", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3C2 token=0x600C3C2 RVA=0x9B98E0");
                }

                [Token(Token = "0x600C3C3")]
                [Address(RVA = "0x9B9C40", Offset = "0x9B8640", VA = "0x1809B9C40", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3C3 token=0x600C3C3 RVA=0x9B9C40");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DC0")]
            private struct _003C_003CLoad_003Eg__LoadGroupProfileVariable_007C6_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AE6D")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AE6E")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AE6F")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

                [Token(Token = "0x400AE70")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<GroupProfileVariable[]> _003C_003Eu__1;

                [Token(Token = "0x600C3C4")]
                [Address(RVA = "0x9B9CA0", Offset = "0x9B86A0", VA = "0x1809B9CA0", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3C4 token=0x600C3C4 RVA=0x9B9CA0");
                }

                [Token(Token = "0x600C3C5")]
                [Address(RVA = "0x9BA110", Offset = "0x9B8B10", VA = "0x1809BA110", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3C5 token=0x600C3C5 RVA=0x9BA110");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DC1")]
            private struct _003C_003CLoad_003Eg__LoadMainQuestSettings_007C4_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AE71")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AE72")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AE73")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

                [Token(Token = "0x400AE74")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<GlobalConfiguration.MainQuestSettings> _003C_003Eu__1;

                [Token(Token = "0x600C3C6")]
                [Address(RVA = "0x9BA170", Offset = "0x9B8B70", VA = "0x1809BA170", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3C6 token=0x600C3C6 RVA=0x9BA170");
                }

                [Token(Token = "0x600C3C7")]
                [Address(RVA = "0x9BA5E0", Offset = "0x9B8FE0", VA = "0x1809BA5E0", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3C7 token=0x600C3C7 RVA=0x9BA5E0");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DC2")]
            private struct _003C_003CLoad_003Eg__LoadPrestigeSettings_007C3_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AE75")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AE76")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AE77")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

                [Token(Token = "0x400AE78")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<PrestigeSettings> _003C_003Eu__1;

                [Token(Token = "0x600C3C8")]
                [Address(RVA = "0x9BA640", Offset = "0x9B9040", VA = "0x1809BA640", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3C8 token=0x600C3C8 RVA=0x9BA640");
                }

                [Token(Token = "0x600C3C9")]
                [Address(RVA = "0x9BAAB0", Offset = "0x9B94B0", VA = "0x1809BAAB0", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3C9 token=0x600C3C9 RVA=0x9BAAB0");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DC3")]
            private struct _003C_003CLoad_003Eg__LoadQuestNoteTemplate_007C5_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AE79")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AE7A")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AE7B")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

                [Token(Token = "0x400AE7C")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<QuestNoteTemplate[]> _003C_003Eu__1;

                [Token(Token = "0x600C3CA")]
                [Address(RVA = "0x9BAB10", Offset = "0x9B9510", VA = "0x1809BAB10", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3CA token=0x600C3CA RVA=0x9BAB10");
                }

                [Token(Token = "0x600C3CB")]
                [Address(RVA = "0x9BAF80", Offset = "0x9B9980", VA = "0x1809BAF80", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3CB token=0x600C3CB RVA=0x9BAF80");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DC4")]
            private struct _003C_003CLoad_003Eg__LoadSeasonalPerks_007C7_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AE7D")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AE7E")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AE7F")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

                [Token(Token = "0x400AE80")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<SeasonalPerksData> _003C_003Eu__1;

                [Token(Token = "0x600C3CC")]
                [Address(RVA = "0x9BAFE0", Offset = "0x9B99E0", VA = "0x1809BAFE0", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3CC token=0x600C3CC RVA=0x9BAFE0");
                }

                [Token(Token = "0x600C3CD")]
                [Address(RVA = "0x9BB3F0", Offset = "0x9B9DF0", VA = "0x1809BB3F0", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3CD token=0x600C3CD RVA=0x9BB3F0");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DC5")]
            private struct _003C_003CLoad_003Eg__LoadSeasonalRewards_007C8_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AE81")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AE82")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AE83")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

                [Token(Token = "0x400AE84")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<ActiveSeasonResponse> _003C_003Eu__1;

                [Token(Token = "0x600C3CE")]
                [Address(RVA = "0x9BB450", Offset = "0x9B9E50", VA = "0x1809BB450", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3CE token=0x600C3CE RVA=0x9BB450");
                }

                [Token(Token = "0x600C3CF")]
                [Address(RVA = "0x9BB8A0", Offset = "0x9BA2A0", VA = "0x1809BB8A0", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3CF token=0x600C3CF RVA=0x9BB8A0");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DC6")]
            private struct _003C_003CLoad_003Eg__LoadTapesSubtitles_007C11_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AE85")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AE86")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AE87")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

                [Token(Token = "0x400AE88")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<Result<Dictionary<MongoID, SubtitleParams[]>>> _003C_003Eu__1;

                [Token(Token = "0x600C3D0")]
                [Address(RVA = "0x9BB900", Offset = "0x9BA300", VA = "0x1809BB900", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3D0 token=0x600C3D0 RVA=0x9BB900");
                }

                [Token(Token = "0x600C3D1")]
                [Address(RVA = "0x9BBC70", Offset = "0x9BA670", VA = "0x1809BBC70", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3D1 token=0x600C3D1 RVA=0x9BBC70");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DC7")]
            private struct _003C_003CLoad_003Eg__LoadTraderDialogs_007C10_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AE89")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AE8A")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AE8B")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

                [Token(Token = "0x400AE8C")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<Result<TraderDialogsDTO>> _003C_003Eu__1;

                [Token(Token = "0x600C3D2")]
                [Address(RVA = "0x9BBCD0", Offset = "0x9BA6D0", VA = "0x1809BBCD0", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3D2 token=0x600C3D2 RVA=0x9BBCD0");
                }

                [Token(Token = "0x600C3D3")]
                [Address(RVA = "0x9BC130", Offset = "0x9BAB30", VA = "0x1809BC130", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3D3 token=0x600C3D3 RVA=0x9BC130");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DC8")]
            private struct _003C_003CLoad_003Eg__LoadTraderSettings_007C2_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AE8D")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AE8E")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AE8F")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass13_0 _003C_003E4__this;

                [Token(Token = "0x400AE90")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<GlobalConfiguration.TraderSettings[]> _003C_003Eu__1;

                [Token(Token = "0x600C3D4")]
                [Address(RVA = "0x9BC190", Offset = "0x9BAB90", VA = "0x1809BC190", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3D4 token=0x600C3D4 RVA=0x9BC190");
                }

                [Token(Token = "0x600C3D5")]
                [Address(RVA = "0x9BC5A0", Offset = "0x9BAFA0", VA = "0x1809BC5A0", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3D5 token=0x600C3D5 RVA=0x9BC5A0");
                }
            }

            [Token(Token = "0x400AE5B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public IEftSession session;

            [Token(Token = "0x400AE5C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public GlobalsDataLoader _003C_003E4__this;

            [Token(Token = "0x600C3AE")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass13_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3AE token=0x600C3AE RVA=0x6C2000");
            }

            [Token(Token = "0x600C3AF")]
            [Address(RVA = "0x9B76B0", Offset = "0x9B60B0", VA = "0x1809B76B0")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadGlobalsConfig_007C0_003Ed))]
            internal Task _003CLoad_003Eg__LoadGlobalsConfig_007C0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3AF token=0x600C3AF RVA=0x9B76B0");
            }

            [Token(Token = "0x600C3B0")]
            [Address(RVA = "0x9B7860", Offset = "0x9B6260", VA = "0x1809B7860")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadClientSettings_007C1_003Ed))]
            internal Task _003CLoad_003Eg__LoadClientSettings_007C1()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3B0 token=0x600C3B0 RVA=0x9B7860");
            }

            [Token(Token = "0x600C3B1")]
            [Address(RVA = "0x9B7A10", Offset = "0x9B6410", VA = "0x1809B7A10")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadTraderSettings_007C2_003Ed))]
            internal Task _003CLoad_003Eg__LoadTraderSettings_007C2()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3B1 token=0x600C3B1 RVA=0x9B7A10");
            }

            [Token(Token = "0x600C3B2")]
            [Address(RVA = "0x9B7BC0", Offset = "0x9B65C0", VA = "0x1809B7BC0")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadPrestigeSettings_007C3_003Ed))]
            internal Task _003CLoad_003Eg__LoadPrestigeSettings_007C3()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3B2 token=0x600C3B2 RVA=0x9B7BC0");
            }

            [Token(Token = "0x600C3B3")]
            [Address(RVA = "0x9B7D70", Offset = "0x9B6770", VA = "0x1809B7D70")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadMainQuestSettings_007C4_003Ed))]
            internal Task _003CLoad_003Eg__LoadMainQuestSettings_007C4()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3B3 token=0x600C3B3 RVA=0x9B7D70");
            }

            [Token(Token = "0x600C3B4")]
            [Address(RVA = "0x9B7F20", Offset = "0x9B6920", VA = "0x1809B7F20")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadQuestNoteTemplate_007C5_003Ed))]
            internal Task _003CLoad_003Eg__LoadQuestNoteTemplate_007C5()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3B4 token=0x600C3B4 RVA=0x9B7F20");
            }

            [Token(Token = "0x600C3B5")]
            [Address(RVA = "0x9B80D0", Offset = "0x9B6AD0", VA = "0x1809B80D0")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadGroupProfileVariable_007C6_003Ed))]
            internal Task _003CLoad_003Eg__LoadGroupProfileVariable_007C6()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3B5 token=0x600C3B5 RVA=0x9B80D0");
            }

            [Token(Token = "0x600C3B6")]
            [Address(RVA = "0x9B8280", Offset = "0x9B6C80", VA = "0x1809B8280")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadSeasonalPerks_007C7_003Ed))]
            internal Task _003CLoad_003Eg__LoadSeasonalPerks_007C7()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3B6 token=0x600C3B6 RVA=0x9B8280");
            }

            [Token(Token = "0x600C3B7")]
            [Address(RVA = "0x9B8430", Offset = "0x9B6E30", VA = "0x1809B8430")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadSeasonalRewards_007C8_003Ed))]
            internal Task _003CLoad_003Eg__LoadSeasonalRewards_007C8()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3B7 token=0x600C3B7 RVA=0x9B8430");
            }

            [Token(Token = "0x600C3B8")]
            [Address(RVA = "0x9B85E0", Offset = "0x9B6FE0", VA = "0x1809B85E0")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadBattlePasses_007C9_003Ed))]
            internal Task _003CLoad_003Eg__LoadBattlePasses_007C9()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3B8 token=0x600C3B8 RVA=0x9B85E0");
            }

            [Token(Token = "0x600C3B9")]
            [Address(RVA = "0x9B8790", Offset = "0x9B7190", VA = "0x1809B8790")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadTraderDialogs_007C10_003Ed))]
            internal Task _003CLoad_003Eg__LoadTraderDialogs_007C10()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3B9 token=0x600C3B9 RVA=0x9B8790");
            }

            [Token(Token = "0x600C3BA")]
            [Address(RVA = "0x9B8940", Offset = "0x9B7340", VA = "0x1809B8940")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadTapesSubtitles_007C11_003Ed))]
            internal Task _003CLoad_003Eg__LoadTapesSubtitles_007C11()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3BA token=0x600C3BA RVA=0x9B8940");
            }

            [Token(Token = "0x600C3BB")]
            [Address(RVA = "0x9B8AF0", Offset = "0x9B74F0", VA = "0x1809B8AF0")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadCutscenesSubtitles_007C12_003Ed))]
            internal Task _003CLoad_003Eg__LoadCutscenesSubtitles_007C12()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3BB token=0x600C3BB RVA=0x9B8AF0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DC9")]
        [CompilerGenerated]
        private struct _003CApply_003Ed__14 : IAsyncStateMachine
        {
            [Token(Token = "0x400AE91")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AE92")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AE93")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public GlobalsDataLoader _003C_003E4__this;

            [Token(Token = "0x400AE94")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public IEftSession session;

            [Token(Token = "0x400AE95")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public IClientBackEnd<IEftSession> clientBackEnd;

            [Token(Token = "0x400AE96")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<GlobalConfigurationResponse> _003C_003Eu__1;

            [Token(Token = "0x600C3D6")]
            [Address(RVA = "0x9BC600", Offset = "0x9BB000", VA = "0x1809BC600", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3D6 token=0x600C3D6 RVA=0x9BC600");
            }

            [Token(Token = "0x600C3D7")]
            [Address(RVA = "0x9BD9F0", Offset = "0x9BC3F0", VA = "0x1809BD9F0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3D7 token=0x600C3D7 RVA=0x9BD9F0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DCA")]
        [CompilerGenerated]
        private struct _003CLoad_003Ed__13 : IAsyncStateMachine
        {
            [Token(Token = "0x400AE97")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AE98")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AE99")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public IEftSession session;

            [Token(Token = "0x400AE9A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public GlobalsDataLoader _003C_003E4__this;

            [Token(Token = "0x400AE9B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600C3D8")]
            [Address(RVA = "0x9BDA50", Offset = "0x9BC450", VA = "0x1809BDA50", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3D8 token=0x600C3D8 RVA=0x9BDA50");
            }

            [Token(Token = "0x600C3D9")]
            [Address(RVA = "0x9BF3B0", Offset = "0x9BDDB0", VA = "0x1809BF3B0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3D9 token=0x600C3D9 RVA=0x9BF3B0");
            }
        }

        [Token(Token = "0x400AE4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private UnparsedData _globalsData;

        [Token(Token = "0x400AE4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private ClientSettingsResponse _clientSettingsResponse;

        [Token(Token = "0x400AE50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private GlobalConfiguration.TraderSettings[] _traderSettings;

        [Token(Token = "0x400AE51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private PrestigeSettings _prestigeSettings;

        [Token(Token = "0x400AE52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private GlobalConfiguration.MainQuestSettings _mainQuestSettings;

        [Token(Token = "0x400AE53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private QuestNoteTemplate[] _questNoteTemplate;

        [Token(Token = "0x400AE54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private GroupProfileVariable[] _profileVariables;

        [Token(Token = "0x400AE55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private Result<TraderDialogsDTO> _traderDialogs;

        [Token(Token = "0x400AE56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private Result<Dictionary<MongoID, SubtitleParams[]>> _tapesSubtitlesData;

        [Token(Token = "0x400AE57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private Result<Dictionary<MongoID, SubtitleParams[]>> _cutscenesSubtitlesData;

        [Token(Token = "0x400AE58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private SeasonalPerksData _seasonalPerks;

        [Token(Token = "0x400AE59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private ActiveSeasonResponse _seasonalRewards;

        [Token(Token = "0x400AE5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        private GlobalConfiguration.BattlePassConfig _battlePassData;

        [Token(Token = "0x600C3A4")]
        [Address(RVA = "0x9B6470", Offset = "0x9B4E70", VA = "0x1809B6470")]
        [AsyncStateMachine(typeof(_003CLoad_003Ed__13))]
        public Task Load(IEftSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3A4 token=0x600C3A4 RVA=0x9B6470");
        }

        [Token(Token = "0x600C3A5")]
        [Address(RVA = "0x9B6670", Offset = "0x9B5070", VA = "0x1809B6670")]
        [AsyncStateMachine(typeof(_003CApply_003Ed__14))]
        public Task Apply(IEftSession session, IClientBackEnd<IEftSession> clientBackEnd)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3A5 token=0x600C3A5 RVA=0x9B6670");
        }

        [Token(Token = "0x600C3A6")]
        [Address(RVA = "0x9B68E0", Offset = "0x9B52E0", VA = "0x1809B68E0")]
        private void ApplyPrestigeIcons(IEftSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3A6 token=0x600C3A6 RVA=0x9B68E0");
        }

        [Token(Token = "0x600C3A7")]
        [Address(RVA = "0x9B6CD0", Offset = "0x9B56D0", VA = "0x1809B6CD0")]
        private void ConfigureSendRequest()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3A7 token=0x600C3A7 RVA=0x9B6CD0");
        }

        [Token(Token = "0x600C3A8")]
        [Address(RVA = "0x9B7100", Offset = "0x9B5B00", VA = "0x1809B7100")]
        private void MarkNotImportantErrors()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3A8 token=0x600C3A8 RVA=0x9B7100");
        }

        [Token(Token = "0x600C3A9")]
        [Address(RVA = "0x9B71D0", Offset = "0x9B5BD0", VA = "0x1809B71D0")]
        private void ApplyTraderDialogs()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3A9 token=0x600C3A9 RVA=0x9B71D0");
        }

        [Token(Token = "0x600C3AA")]
        [Address(RVA = "0x9B72F0", Offset = "0x9B5CF0", VA = "0x1809B72F0")]
        public void ApplyTapeSubtitles()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3AA token=0x600C3AA RVA=0x9B72F0");
        }

        [Token(Token = "0x600C3AB")]
        [Address(RVA = "0x9B7480", Offset = "0x9B5E80", VA = "0x1809B7480")]
        private void ApplyCutsceneSubtitles()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3AB token=0x600C3AB RVA=0x9B7480");
        }

        [Token(Token = "0x600C3AC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public GlobalsDataLoader()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3AC token=0x600C3AC RVA=0x6C2000");
        }

        [Token(Token = "0x600C3AD")]
        [Address(RVA = "0x9B7610", Offset = "0x9B6010", VA = "0x1809B7610")]
        [CompilerGenerated]
        private GlobalConfigurationResponse _003CApply_003Eb__14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3AD token=0x600C3AD RVA=0x9B7610");
        }
    }

    [Token(Token = "0x2001DCB")]
    private sealed class HandbookDataLoader
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DCC")]
        [CompilerGenerated]
        private struct _003CLoad_003Ed__3 : IAsyncStateMachine
        {
            [Token(Token = "0x400AE9F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AEA0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AEA1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public IEftSession session;

            [Token(Token = "0x400AEA2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public HandbookDataLoader _003C_003E4__this;

            [Token(Token = "0x400AEA3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private HandbookInfo<HandbookData> _003CsentForCache_003E5__2;

            [Token(Token = "0x400AEA4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<HandbookInfo<HandbookData>> _003C_003Eu__1;

            [Token(Token = "0x600C3DD")]
            [Address(RVA = "0x9BF990", Offset = "0x9BE390", VA = "0x1809BF990", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3DD token=0x600C3DD RVA=0x9BF990");
            }

            [Token(Token = "0x600C3DE")]
            [Address(RVA = "0x9BFE90", Offset = "0x9BE890", VA = "0x1809BFE90", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3DE token=0x600C3DE RVA=0x9BFE90");
            }
        }

        [Token(Token = "0x400AE9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static HandbookInfo<HandbookData> _lastAppliedInfo;

        [Token(Token = "0x400AE9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private HandbookInfo<HandbookData> _handbookInfo;

        [Token(Token = "0x400AE9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private bool _serverReturnedCache;

        [Token(Token = "0x600C3DA")]
        [Address(RVA = "0x9BF410", Offset = "0x9BDE10", VA = "0x1809BF410")]
        [AsyncStateMachine(typeof(_003CLoad_003Ed__3))]
        public Task Load(IEftSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3DA token=0x600C3DA RVA=0x9BF410");
        }

        [Token(Token = "0x600C3DB")]
        [Address(RVA = "0x9BF620", Offset = "0x9BE020", VA = "0x1809BF620")]
        public void Apply(IEftSession session, Profile profile)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3DB token=0x600C3DB RVA=0x9BF620");
        }

        [Token(Token = "0x600C3DC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HandbookDataLoader()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3DC token=0x600C3DC RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001DCD")]
    private sealed class ProfileDataLoader
    {
        [Token(Token = "0x2001DCE")]
        [CompilerGenerated]
        private static class _003C_003EO
        {
            [Token(Token = "0x400AEA6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static Action _003C0_003E__Quit;
        }

        [Token(Token = "0x2001DCF")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass2_0
        {
            [Token(Token = "0x400AEA7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public ProfileDataLoader _003C_003E4__this;

            [Token(Token = "0x400AEA8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public string pendingProfileId;

            [Token(Token = "0x600C3E3")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass2_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3E3 token=0x600C3E3 RVA=0x6C2000");
            }

            [Token(Token = "0x600C3E4")]
            [Address(RVA = "0x9C0670", Offset = "0x9BF070", VA = "0x1809C0670")]
            internal ProfileDescriptor[] _003CApply_003Eb__0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3E4 token=0x600C3E4 RVA=0x9C0670");
            }

            [Token(Token = "0x600C3E5")]
            [Address(RVA = "0x9C0720", Offset = "0x9BF120", VA = "0x1809C0720")]
            internal bool _003CApply_003Eb__1(Profile profile)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3E5 token=0x600C3E5 RVA=0x9C0720");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DD0")]
        [CompilerGenerated]
        private struct _003CApply_003Ed__2 : IAsyncStateMachine
        {
            [Token(Token = "0x400AEA9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AEAA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x400AEAB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public ProfileDataLoader _003C_003E4__this;

            [Token(Token = "0x400AEAC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public string pendingProfileId;

            [Token(Token = "0x400AEAD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public IEftSession session;

            [Token(Token = "0x400AEAE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public ConnectionRecovery connectionRecovery;

            [Token(Token = "0x400AEAF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            public string buildVersion;

            [Token(Token = "0x400AEB0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            public bool allowCreateProfileCancellation;

            [Token(Token = "0x400AEB1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            private _003C_003Ec__DisplayClass2_0 _003C_003E8__1;

            [Token(Token = "0x400AEB2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
            private TaskAwaiter<ProfileDescriptor[]> _003C_003Eu__1;

            [Token(Token = "0x400AEB3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
            private TaskAwaiter<bool> _003C_003Eu__2;

            [Token(Token = "0x400AEB4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
            private TaskAwaiter<SelectProfileResponse> _003C_003Eu__3;

            [Token(Token = "0x400AEB5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
            private TaskAwaiter _003C_003Eu__4;

            [Token(Token = "0x600C3E6")]
            [Address(RVA = "0x9C0780", Offset = "0x9BF180", VA = "0x1809C0780", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3E6 token=0x600C3E6 RVA=0x9C0780");
            }

            [Token(Token = "0x600C3E7")]
            [Address(RVA = "0x9C14F0", Offset = "0x9BFEF0", VA = "0x1809C14F0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3E7 token=0x600C3E7 RVA=0x9C14F0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DD1")]
        [CompilerGenerated]
        private struct _003CCreateProfile_003Ed__3 : IAsyncStateMachine
        {
            [Token(Token = "0x400AEB6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AEB7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x400AEB8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public IEftSession session;

            [Token(Token = "0x400AEB9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public bool allowCancellation;

            [Token(Token = "0x400AEBA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public ConnectionRecovery connectionRecovery;

            [Token(Token = "0x400AEBB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public string buildVersion;

            [Token(Token = "0x400AEBC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private EftCreateProfileOperation _003CcreateProfileOperation_003E5__2;

            [Token(Token = "0x400AEBD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private TaskAwaiter<EftCreateProfileOperation> _003C_003Eu__1;

            [Token(Token = "0x400AEBE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            private IDisposable _003C_003E7__wrap2;

            [Token(Token = "0x400AEBF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
            private TasksExtensions.OperationAwaiter _003C_003Eu__2;

            [Token(Token = "0x400AEC0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
            private TaskAwaiter _003C_003Eu__3;

            [Token(Token = "0x600C3E8")]
            [Address(RVA = "0x9C1560", Offset = "0x9BFF60", VA = "0x1809C1560", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3E8 token=0x600C3E8 RVA=0x9C1560");
            }

            [Token(Token = "0x600C3E9")]
            [Address(RVA = "0x9C2220", Offset = "0x9C0C20", VA = "0x1809C2220", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3E9 token=0x600C3E9 RVA=0x9C2220");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DD2")]
        [CompilerGenerated]
        private struct _003CLoad_003Ed__1 : IAsyncStateMachine
        {
            [Token(Token = "0x400AEC1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AEC2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AEC3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public IEftSession session;

            [Token(Token = "0x400AEC4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public ProfileDataLoader _003C_003E4__this;

            [Token(Token = "0x400AEC5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<UnparsedData> _003C_003Eu__1;

            [Token(Token = "0x600C3EA")]
            [Address(RVA = "0x9C2290", Offset = "0x9C0C90", VA = "0x1809C2290", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3EA token=0x600C3EA RVA=0x9C2290");
            }

            [Token(Token = "0x600C3EB")]
            [Address(RVA = "0x9C25E0", Offset = "0x9C0FE0", VA = "0x1809C25E0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3EB token=0x600C3EB RVA=0x9C25E0");
            }
        }

        [Token(Token = "0x400AEA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private UnparsedData _profilesRaw;

        [Token(Token = "0x600C3DF")]
        [Address(RVA = "0x9BFEF0", Offset = "0x9BE8F0", VA = "0x1809BFEF0")]
        [AsyncStateMachine(typeof(_003CLoad_003Ed__1))]
        public Task Load(IEftSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3DF token=0x600C3DF RVA=0x9BFEF0");
        }

        [Token(Token = "0x600C3E0")]
        [Address(RVA = "0x9C00F0", Offset = "0x9BEAF0", VA = "0x1809C00F0")]
        [AsyncStateMachine(typeof(_003CApply_003Ed__2))]
        public Task<bool> Apply(
            IEftSession session,
            ConnectionRecovery connectionRecovery,
            string buildVersion,
            [Optional] string pendingProfileId,
            bool allowCreateProfileCancellation = false
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3E0 token=0x600C3E0 RVA=0x9C00F0");
        }

        [Token(Token = "0x600C3E1")]
        [Address(RVA = "0x9C0400", Offset = "0x9BEE00", VA = "0x1809C0400")]
        [AsyncStateMachine(typeof(_003CCreateProfile_003Ed__3))]
        private Task<bool> CreateProfile(
            IEftSession session,
            ConnectionRecovery connectionRecovery,
            string buildVersion,
            bool allowCancellation
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3E1 token=0x600C3E1 RVA=0x9C0400");
        }

        [Token(Token = "0x600C3E2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ProfileDataLoader()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3E2 token=0x600C3E2 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001DD3")]
    public class QuestsDataLoader
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DD4")]
        [CompilerGenerated]
        private struct _003CLoad_003Ed__0 : IAsyncStateMachine
        {
            [Token(Token = "0x400AEC6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AEC7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AEC8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public IEftSession session;

            [Token(Token = "0x400AEC9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private Task<List<QuestTemplate>> _003CquestsTemplatesTask_003E5__2;

            [Token(Token = "0x400AECA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private Task<Dictionary<string, string[]>> _003CquestChainsTask_003E5__3;

            [Token(Token = "0x400AECB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private List<QuestTemplate> _003CquestsTemplates_003E5__4;

            [Token(Token = "0x400AECC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x400AECD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private TaskAwaiter<List<QuestTemplate>> _003C_003Eu__2;

            [Token(Token = "0x400AECE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            private TaskAwaiter<Dictionary<string, string[]>> _003C_003Eu__3;

            [Token(Token = "0x600C3EE")]
            [Address(RVA = "0x9C2800", Offset = "0x9C1200", VA = "0x1809C2800", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3EE token=0x600C3EE RVA=0x9C2800");
            }

            [Token(Token = "0x600C3EF")]
            [Address(RVA = "0x9C3350", Offset = "0x9C1D50", VA = "0x1809C3350", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3EF token=0x600C3EF RVA=0x9C3350");
            }
        }

        [Token(Token = "0x600C3EC")]
        [Address(RVA = "0x9C2640", Offset = "0x9C1040", VA = "0x1809C2640")]
        [AsyncStateMachine(typeof(_003CLoad_003Ed__0))]
        public Task Load(IEftSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3EC token=0x600C3EC RVA=0x9C2640");
        }

        [Token(Token = "0x600C3ED")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public QuestsDataLoader()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3ED token=0x600C3ED RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001DD5")]
    public class AchievementDataLoader
    {
        [Token(Token = "0x2001DD6")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass0_0
        {
            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DD7")]
            private struct _003C_003CLoad_003Eg__LoadGlobalProgress_007C0_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AED0")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AED1")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AED2")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass0_0 _003C_003E4__this;

                [Token(Token = "0x400AED3")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private AchievementsGlobalProgressStorage _003C_003E7__wrap1;

                [Token(Token = "0x400AED4")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
                private TaskAwaiter<Dictionary<MongoID, float>> _003C_003Eu__1;

                [Token(Token = "0x600C3F5")]
                [Address(RVA = "0x9C38C0", Offset = "0x9C22C0", VA = "0x1809C38C0", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3F5 token=0x600C3F5 RVA=0x9C38C0");
                }

                [Token(Token = "0x600C3F6")]
                [Address(RVA = "0x9C3DC0", Offset = "0x9C27C0", VA = "0x1809C3DC0", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3F6 token=0x600C3F6 RVA=0x9C3DC0");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DD8")]
            private struct _003C_003CLoad_003Eg__LoadTemplates_007C1_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AED5")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AED6")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AED7")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass0_0 _003C_003E4__this;

                [Token(Token = "0x400AED8")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<IEnumerable<AchievementTemplate>> _003C_003Eu__1;

                [Token(Token = "0x600C3F7")]
                [Address(RVA = "0x9C3E20", Offset = "0x9C2820", VA = "0x1809C3E20", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3F7 token=0x600C3F7 RVA=0x9C3E20");
                }

                [Token(Token = "0x600C3F8")]
                [Address(RVA = "0x9C42C0", Offset = "0x9C2CC0", VA = "0x1809C42C0", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3F8 token=0x600C3F8 RVA=0x9C42C0");
                }
            }

            [Token(Token = "0x400AECF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public IEftSession session;

            [Token(Token = "0x600C3F2")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass0_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3F2 token=0x600C3F2 RVA=0x6C2000");
            }

            [Token(Token = "0x600C3F3")]
            [Address(RVA = "0x9C3560", Offset = "0x9C1F60", VA = "0x1809C3560")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadGlobalProgress_007C0_003Ed))]
            internal Task _003CLoad_003Eg__LoadGlobalProgress_007C0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3F3 token=0x600C3F3 RVA=0x9C3560");
            }

            [Token(Token = "0x600C3F4")]
            [Address(RVA = "0x9C3710", Offset = "0x9C2110", VA = "0x1809C3710")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadTemplates_007C1_003Ed))]
            internal Task _003CLoad_003Eg__LoadTemplates_007C1()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3F4 token=0x600C3F4 RVA=0x9C3710");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DD9")]
        [CompilerGenerated]
        private struct _003CLoad_003Ed__0 : IAsyncStateMachine
        {
            [Token(Token = "0x400AED9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AEDA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AEDB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public IEftSession session;

            [Token(Token = "0x400AEDC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600C3F9")]
            [Address(RVA = "0x9C4320", Offset = "0x9C2D20", VA = "0x1809C4320", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3F9 token=0x600C3F9 RVA=0x9C4320");
            }

            [Token(Token = "0x600C3FA")]
            [Address(RVA = "0x9C4A70", Offset = "0x9C3470", VA = "0x1809C4A70", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3FA token=0x600C3FA RVA=0x9C4A70");
            }
        }

        [Token(Token = "0x600C3F0")]
        [Address(RVA = "0x9C33B0", Offset = "0x9C1DB0", VA = "0x1809C33B0")]
        [AsyncStateMachine(typeof(_003CLoad_003Ed__0))]
        public Task Load(IEftSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3F0 token=0x600C3F0 RVA=0x9C33B0");
        }

        [Token(Token = "0x600C3F1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public AchievementDataLoader()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3F1 token=0x600C3F1 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001DDA")]
    public class ChatsDataLoader
    {
        [Token(Token = "0x2001DDB")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass8_0
        {
            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DDC")]
            private struct _003C_003CLoad_003Eg__LoadDialogList_007C1_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AEE1")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AEE2")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AEE3")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass8_0 _003C_003E4__this;

                [Token(Token = "0x400AEE4")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<Result<ChatRoomInformation[]>> _003C_003Eu__1;

                [Token(Token = "0x600C404")]
                [Address(RVA = "0x9C5120", Offset = "0x9C3B20", VA = "0x1809C5120", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C404 token=0x600C404 RVA=0x9C5120");
                }

                [Token(Token = "0x600C405")]
                [Address(RVA = "0x9C5490", Offset = "0x9C3E90", VA = "0x1809C5490", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C405 token=0x600C405 RVA=0x9C5490");
                }
            }

            [StructLayout(LayoutKind.Auto)]
            [Token(Token = "0x2001DDD")]
            private struct _003C_003CLoad_003Eg__LoadFriendList_007C0_003Ed : IAsyncStateMachine
            {
                [Token(Token = "0x400AEE5")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public int _003C_003E1__state;

                [Token(Token = "0x400AEE6")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public AsyncTaskMethodBuilder _003C_003Et__builder;

                [Token(Token = "0x400AEE7")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
                public _003C_003Ec__DisplayClass8_0 _003C_003E4__this;

                [Token(Token = "0x400AEE8")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
                private TaskAwaiter<Result<ChatContacts>> _003C_003Eu__1;

                [Token(Token = "0x600C406")]
                [Address(RVA = "0x9C54F0", Offset = "0x9C3EF0", VA = "0x1809C54F0", Slot = "4")]
                private void MoveNext()
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C406 token=0x600C406 RVA=0x9C54F0");
                }

                [Token(Token = "0x600C407")]
                [Address(RVA = "0x9C5850", Offset = "0x9C4250", VA = "0x1809C5850", Slot = "5")]
                [DebuggerHidden]
                private void SetStateMachine(IAsyncStateMachine stateMachine)
                {
                    throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C407 token=0x600C407 RVA=0x9C5850");
                }
            }

            [Token(Token = "0x400AEDF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public IEftSession session;

            [Token(Token = "0x400AEE0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public ChatsDataLoader _003C_003E4__this;

            [Token(Token = "0x600C401")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass8_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C401 token=0x600C401 RVA=0x6C2000");
            }

            [Token(Token = "0x600C402")]
            [Address(RVA = "0x9C4DC0", Offset = "0x9C37C0", VA = "0x1809C4DC0")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadFriendList_007C0_003Ed))]
            internal Task _003CLoad_003Eg__LoadFriendList_007C0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C402 token=0x600C402 RVA=0x9C4DC0");
            }

            [Token(Token = "0x600C403")]
            [Address(RVA = "0x9C4F70", Offset = "0x9C3970", VA = "0x1809C4F70")]
            [AsyncStateMachine(typeof(_003C_003CLoad_003Eg__LoadDialogList_007C1_003Ed))]
            internal Task _003CLoad_003Eg__LoadDialogList_007C1()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C403 token=0x600C403 RVA=0x9C4F70");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DDE")]
        [CompilerGenerated]
        private struct _003CLoad_003Ed__8 : IAsyncStateMachine
        {
            [Token(Token = "0x400AEE9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AEEA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AEEB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public IEftSession session;

            [Token(Token = "0x400AEEC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public ChatsDataLoader _003C_003E4__this;

            [Token(Token = "0x400AEED")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private _003C_003Ec__DisplayClass8_0 _003C_003E8__1;

            [Token(Token = "0x400AEEE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600C408")]
            [Address(RVA = "0x9C58B0", Offset = "0x9C42B0", VA = "0x1809C58B0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C408 token=0x600C408 RVA=0x9C58B0");
            }

            [Token(Token = "0x600C409")]
            [Address(RVA = "0x9C6170", Offset = "0x9C4B70", VA = "0x1809C6170", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C409 token=0x600C409 RVA=0x9C6170");
            }
        }

        [Token(Token = "0x400AEDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Result<ChatContacts> ChatContacts__BackingField;

        [Token(Token = "0x400AEDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private Result<ChatRoomInformation[]> DialogList__BackingField;

        [Token(Token = "0x17001CF8")]
        public Result<ChatContacts> ChatContacts
        {
            [Token(Token = "0x600C3FB")]
            [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3FB token=0x600C3FB RVA=0x7FA000"); }
            [Token(Token = "0x600C3FC")]
            [Address(RVA = "0x9C4AD0", Offset = "0x9C34D0", VA = "0x1809C4AD0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3FC token=0x600C3FC RVA=0x9C4AD0"); }
        }

        [Token(Token = "0x17001CF9")]
        public Result<ChatRoomInformation[]> DialogList
        {
            [Token(Token = "0x600C3FD")]
            [Address(RVA = "0x90B890", Offset = "0x90A290", VA = "0x18090B890")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3FD token=0x600C3FD RVA=0x90B890"); }
            [Token(Token = "0x600C3FE")]
            [Address(RVA = "0x9C4B40", Offset = "0x9C3540", VA = "0x1809C4B40")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3FE token=0x600C3FE RVA=0x9C4B40"); }
        }

        [Token(Token = "0x600C3FF")]
        [Address(RVA = "0x9C4BB0", Offset = "0x9C35B0", VA = "0x1809C4BB0")]
        [AsyncStateMachine(typeof(_003CLoad_003Ed__8))]
        public Task Load(IEftSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C3FF token=0x600C3FF RVA=0x9C4BB0");
        }

        [Token(Token = "0x600C400")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ChatsDataLoader()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C400 token=0x600C400 RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001DDF")]
    [CompilerGenerated]
    private struct _003C_003CExitApplication_003Eg__ForceShutdown_007C230_0_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x400AEEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AEF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AEF1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C40A")]
        [Address(RVA = "0x9C61D0", Offset = "0x9C4BD0", VA = "0x1809C61D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C40A token=0x600C40A RVA=0x9C61D0");
        }

        [Token(Token = "0x600C40B")]
        [Address(RVA = "0x9C64F0", Offset = "0x9C4EF0", VA = "0x1809C64F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C40B token=0x600C40B RVA=0x9C64F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001DE0")]
    [CompilerGenerated]
    private struct _003C_003CExitApplication_003Eg__LogOut_007C230_1_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x400AEF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AEF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AEF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AEF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400AEF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x600C40C")]
        [Address(RVA = "0x9C6550", Offset = "0x9C4F50", VA = "0x1809C6550", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C40C token=0x600C40C RVA=0x9C6550");
        }

        [Token(Token = "0x600C40D")]
        [Address(RVA = "0x9C6C30", Offset = "0x9C5630", VA = "0x1809C6C30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C40D token=0x600C40D RVA=0x9C6C30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001DE1")]
    [CompilerGenerated]
    private struct _003C_003CInitIconCreators_003Eg__CreateIconCreator_007C210_3_003Ed<TCreator, TItem, TIcon> : IAsyncStateMachine
        where TCreator : IconCreatorBase<TItem, TIcon>
        where TIcon : IResourceIcon
    {
        [Token(Token = "0x400AEF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AEF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AEF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<TCreator> constructor;

        [Token(Token = "0x400AEFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x400AEFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TCreator _003CiconCreator_003E5__3;

        [Token(Token = "0x400AEFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C40E")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C40E token=0x600C40E RVA=unavailable");
        }

        [Token(Token = "0x600C40F")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C40F token=0x600C40F RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001DE2")]
    [CompilerGenerated]
    private struct _003C_003CShowSessionResult_003Eg__LoadSessionResultScene_007C276_0_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x400AEFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AEFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AEFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private IDisposable _003C_003E7__wrap1;

        [Token(Token = "0x400AF00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C410")]
        [Address(RVA = "0x9C6C90", Offset = "0x9C5690", VA = "0x1809C6C90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C410 token=0x600C410 RVA=0x9C6C90");
        }

        [Token(Token = "0x600C411")]
        [Address(RVA = "0x9C7290", Offset = "0x9C5C90", VA = "0x1809C7290", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C411 token=0x600C411 RVA=0x9C7290");
        }
    }

    [Token(Token = "0x2001DE3")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400AF01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static RequestFailHandler _003C0_003E__HandleError;

        [Token(Token = "0x400AF02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C1_003E__Quit;
    }

    [Serializable]
    [Token(Token = "0x2001DE4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400AF03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400AF04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__116_0;

        [Token(Token = "0x400AF05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<PlayerIconCreator> _003C_003E9__210_2;

        [Token(Token = "0x400AF06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<RepeatableQuestsRange, IEnumerable<RepeatableQuestTemplate>> _003C_003E9__227_1;

        [Token(Token = "0x400AF07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Action _003C_003E9__228_3;

        [Token(Token = "0x400AF08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Action _003C_003E9__229_1;

        [Token(Token = "0x400AF09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Action _003C_003E9__233_2;

        [Token(Token = "0x400AF0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<RaidPlayer, int> _003C_003E9__246_0;

        [Token(Token = "0x600C412")]
        [Address(RVA = "0x9C72F0", Offset = "0x9C5CF0", VA = "0x1809C72F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C412 token=0x600C412 RVA=0x9C72F0");
        }

        [Token(Token = "0x600C413")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C413 token=0x600C413 RVA=0x6C2000");
        }

        [Token(Token = "0x600C414")]
        [Address(RVA = "0x9C7390", Offset = "0x9C5D90", VA = "0x1809C7390")]
        internal void _003CValidateAnticheat_003Eb__116_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C414 token=0x600C414 RVA=0x9C7390");
        }

        [Token(Token = "0x600C415")]
        [Address(RVA = "0x9C7460", Offset = "0x9C5E60", VA = "0x1809C7460")]
        internal PlayerIconCreator _003CInitIconCreators_003Eb__210_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C415 token=0x600C415 RVA=0x9C7460");
        }

        [Token(Token = "0x600C416")]
        [Address(RVA = "0x9C74B0", Offset = "0x9C5EB0", VA = "0x1809C74B0")]
        internal IEnumerable<RepeatableQuestTemplate> _003CRun_003Eb__227_1(RepeatableQuestsRange questRange)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C416 token=0x600C416 RVA=0x9C74B0");
        }

        [Token(Token = "0x600C417")]
        [Address(RVA = "0x9C74D0", Offset = "0x9C5ED0", VA = "0x1809C74D0")]
        internal void _003CAppLoadReconnectScenario_003Eb__228_3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C417 token=0x600C417 RVA=0x9C74D0");
        }

        [Token(Token = "0x600C418")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CExitApplicationWithConfirm_003Eb__229_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C418 token=0x600C418 RVA=0x6C2000");
        }

        [Token(Token = "0x600C419")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CShowTimeHasComeScreen_003Eb__233_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C419 token=0x600C419 RVA=0x6C2000");
        }

        [Token(Token = "0x600C41A")]
        [Address(RVA = "0x9C76D0", Offset = "0x9C60D0", VA = "0x1809C76D0")]
        internal int _003CLocalGameMatching_003Eb__246_0(RaidPlayer p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C41A token=0x600C41A RVA=0x9C76D0");
        }
    }

    [Token(Token = "0x2001DE5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass115_0
    {
        [Token(Token = "0x400AF0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string gameMap;

        [Token(Token = "0x600C41B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass115_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C41B token=0x600C41B RVA=0x6C2000");
        }

        [Token(Token = "0x600C41C")]
        [Address(RVA = "0x9C76F0", Offset = "0x9C60F0", VA = "0x1809C76F0")]
        internal bool _003CInternalStartGame_003Eb__0(LocationSettings.Location v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C41C token=0x600C41C RVA=0x9C76F0");
        }
    }

    [Token(Token = "0x2001DE6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass132_0
    {
        [Token(Token = "0x400AF0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ErrorWindowContext context;

        [Token(Token = "0x600C41D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass132_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C41D token=0x600C41D RVA=0x6C2000");
        }

        [Token(Token = "0x600C41E")]
        [Address(RVA = "0x9C77F0", Offset = "0x9C61F0", VA = "0x1809C77F0")]
        internal void _003CShowCriticalBackendErrorDialog_003Eg__CloseHandler_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C41E token=0x600C41E RVA=0x9C77F0");
        }
    }

    [Token(Token = "0x2001DE7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass143_0
    {
        [Token(Token = "0x400AF0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool fullReload;

        [Token(Token = "0x600C41F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass143_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C41F token=0x600C41F RVA=0x6C2000");
        }

        [Token(Token = "0x600C420")]
        [Address(RVA = "0x9C78F0", Offset = "0x9C62F0", VA = "0x1809C78F0")]
        internal void _003CShowExpansionsConfirmationPopup_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C420 token=0x600C420 RVA=0x9C78F0");
        }
    }

    [Token(Token = "0x2001DE8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass160_0
    {
        [Token(Token = "0x400AF0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> completion;

        [Token(Token = "0x600C421")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass160_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C421 token=0x600C421 RVA=0x6C2000");
        }

        [Token(Token = "0x600C422")]
        [Address(RVA = "0x9C79B0", Offset = "0x9C63B0", VA = "0x1809C79B0")]
        internal void _003CShowLanguageSelection_003Eg__LanguageSelectedHandler_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C422 token=0x600C422 RVA=0x9C79B0");
        }

        [Token(Token = "0x600C423")]
        [Address(RVA = "0x9C7A10", Offset = "0x9C6410", VA = "0x1809C7A10")]
        internal void _003CShowLanguageSelection_003Eg__ScreenClosedHandler_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C423 token=0x600C423 RVA=0x9C7A10");
        }
    }

    [Token(Token = "0x2001DE9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass210_0
    {
        [Token(Token = "0x400AF10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IEasyAssets easyAssets;

        [Token(Token = "0x600C424")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass210_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C424 token=0x600C424 RVA=0x6C2000");
        }

        [Token(Token = "0x600C425")]
        [Address(RVA = "0x9C7A70", Offset = "0x9C6470", VA = "0x1809C7A70")]
        internal ItemIconCreator _003CInitIconCreators_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C425 token=0x600C425 RVA=0x9C7A70");
        }

        [Token(Token = "0x600C426")]
        [Address(RVA = "0x9C7B20", Offset = "0x9C6520", VA = "0x1809C7B20")]
        internal ClothingIconCreator _003CInitIconCreators_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C426 token=0x600C426 RVA=0x9C7B20");
        }
    }

    [Token(Token = "0x2001DEA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass224_0
    {
        [Token(Token = "0x400AF11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool isLeaving;

        [Token(Token = "0x400AF12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool isPet;

        [Token(Token = "0x400AF14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x21")]
        public bool isMatching;

        [Token(Token = "0x600C427")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass224_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C427 token=0x600C427 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001DEB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass224_1
    {
        [Token(Token = "0x400AF15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool refreshed;

        [Token(Token = "0x400AF16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass224_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600C428")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass224_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C428 token=0x600C428 RVA=0x6C2000");
        }

        [Token(Token = "0x600C429")]
        [Address(RVA = "0x9C7BF0", Offset = "0x9C65F0", VA = "0x1809C7BF0")]
        internal void _003CWaitLeaving_003Eb__0(Result<ProfileStatus[]> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C429 token=0x600C429 RVA=0x9C7BF0");
        }
    }

    [Token(Token = "0x2001DEC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass227_0
    {
        [Token(Token = "0x400AF17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ProfileStatus profileStatus;

        [Token(Token = "0x400AF18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x600C42A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass227_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C42A token=0x600C42A RVA=0x6C2000");
        }

        [Token(Token = "0x600C42B")]
        [Address(RVA = "0x9C7C30", Offset = "0x9C6630", VA = "0x1809C7C30")]
        internal bool _003CRun_003Eb__0(LocationSettings.Location loc)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C42B token=0x600C42B RVA=0x9C7C30");
        }

        [Token(Token = "0x600C42C")]
        [Address(RVA = "0x9C7CA0", Offset = "0x9C66A0", VA = "0x1809C7CA0")]
        internal void _003CRun_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C42C token=0x600C42C RVA=0x9C7CA0");
        }
    }

    [Token(Token = "0x2001DED")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass228_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DEE")]
        private struct _003C_003CAppLoadReconnectScenario_003Eb__0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x400AF1F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AF20")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncVoidMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AF21")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public _003C_003Ec__DisplayClass228_0 _003C_003E4__this;

            [Token(Token = "0x400AF22")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600C432")]
            [Address(RVA = "0x9C8480", Offset = "0x9C6E80", VA = "0x1809C8480", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C432 token=0x600C432 RVA=0x9C8480");
            }

            [Token(Token = "0x600C433")]
            [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C433 token=0x600C433 RVA=0x9C8840");
            }
        }

        [Token(Token = "0x400AF19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ProfileStatus profileStatus;

        [Token(Token = "0x400AF1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool isPet;

        [Token(Token = "0x400AF1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile savageProfile;

        [Token(Token = "0x400AF1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ReconnectionScreen.ReconnectionScreenController reconnectProcessScreenController;

        [Token(Token = "0x400AF1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Action _003C_003E9__5;

        [Token(Token = "0x600C42D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass228_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C42D token=0x600C42D RVA=0x6C2000");
        }

        [Token(Token = "0x600C42E")]
        [Address(RVA = "0x9C7D70", Offset = "0x9C6770", VA = "0x1809C7D70")]
        [AsyncStateMachine(typeof(_003C_003CAppLoadReconnectScenario_003Eb__0_003Ed))]
        internal void _003CAppLoadReconnectScenario_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C42E token=0x600C42E RVA=0x9C7D70");
        }

        [Token(Token = "0x600C42F")]
        [Address(RVA = "0x9C7F30", Offset = "0x9C6930", VA = "0x1809C7F30")]
        internal void _003CAppLoadReconnectScenario_003Eb__1(EMenuType menuType, bool selected)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C42F token=0x600C42F RVA=0x9C7F30");
        }

        [Token(Token = "0x600C430")]
        [Address(RVA = "0x9C7F90", Offset = "0x9C6990", VA = "0x1809C7F90")]
        internal void _003CAppLoadReconnectScenario_003Eg__ReconnectLeaveAction_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C430 token=0x600C430 RVA=0x9C7F90");
        }

        [Token(Token = "0x600C431")]
        [Address(RVA = "0x9C83C0", Offset = "0x9C6DC0", VA = "0x1809C83C0")]
        internal void _003CAppLoadReconnectScenario_003Eb__5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C431 token=0x600C431 RVA=0x9C83C0");
        }
    }

    [Token(Token = "0x2001DEF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass228_1
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DF0")]
        private struct _003C_003CAppLoadReconnectScenario_003Eb__4_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x400AF26")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AF27")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncVoidMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AF28")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public _003C_003Ec__DisplayClass228_1 _003C_003E4__this;

            [Token(Token = "0x400AF29")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public IResult result;

            [Token(Token = "0x400AF2A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600C436")]
            [Address(RVA = "0x9C8A70", Offset = "0x9C7470", VA = "0x1809C8A70", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C436 token=0x600C436 RVA=0x9C8A70");
            }

            [Token(Token = "0x600C437")]
            [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C437 token=0x600C437 RVA=0x9C8840");
            }
        }

        [Token(Token = "0x400AF23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Task unloadNarrate;

        [Token(Token = "0x400AF24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Task unloadHideout;

        [Token(Token = "0x400AF25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _003C_003Ec__DisplayClass228_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600C434")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass228_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C434 token=0x600C434 RVA=0x6C2000");
        }

        [Token(Token = "0x600C435")]
        [Address(RVA = "0x9C8850", Offset = "0x9C7250", VA = "0x1809C8850")]
        [AsyncStateMachine(typeof(_003C_003CAppLoadReconnectScenario_003Eb__4_003Ed))]
        internal void _003CAppLoadReconnectScenario_003Eb__4(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C435 token=0x600C435 RVA=0x9C8850");
        }
    }

    [Token(Token = "0x2001DF1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass232_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DF2")]
        private struct _003C_003CGameReconnect_003Eg__ConnectReconnectWhenWorldReady_007C1_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x400AF33")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AF34")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AF35")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public TaskCompletionSource<ClientGameWorld> ready;

            [Token(Token = "0x400AF36")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public _003C_003Ec__DisplayClass232_0 _003C_003E4__this;

            [Token(Token = "0x400AF37")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public TaskCompletionSource<bool> gate;

            [Token(Token = "0x400AF38")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private ClientGameWorld _003Cworld_003E5__2;

            [Token(Token = "0x400AF39")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private TaskAwaiter<ClientGameWorld> _003C_003Eu__1;

            [Token(Token = "0x400AF3A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private TaskAwaiter<IResult> _003C_003Eu__2;

            [Token(Token = "0x400AF3B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
            private TaskAwaiter _003C_003Eu__3;

            [Token(Token = "0x600C43B")]
            [Address(RVA = "0x9C9770", Offset = "0x9C8170", VA = "0x1809C9770", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C43B token=0x600C43B RVA=0x9C9770");
            }

            [Token(Token = "0x600C43C")]
            [Address(RVA = "0x9CA170", Offset = "0x9C8B70", VA = "0x1809CA170", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C43C token=0x600C43C RVA=0x9CA170");
            }
        }

        [Token(Token = "0x400AF2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<ClientGameWorld> worldReady;

        [Token(Token = "0x400AF2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CancellationTokenSource cancellationTokenSource;

        [Token(Token = "0x400AF2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool inTransition;

        [Token(Token = "0x400AF2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x29")]
        public bool isPet;

        [Token(Token = "0x400AF30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string profileId;

        [Token(Token = "0x400AF31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Profile savageProfile;

        [Token(Token = "0x400AF32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x600C438")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass232_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C438 token=0x600C438 RVA=0x6C2000");
        }

        [Token(Token = "0x600C439")]
        [Address(RVA = "0x9C9470", Offset = "0x9C7E70", VA = "0x1809C9470")]
        internal void _003CGameReconnect_003Eb__0(ClientGameWorld world)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C439 token=0x600C439 RVA=0x9C9470");
        }

        [Token(Token = "0x600C43A")]
        [Address(RVA = "0x9C94F0", Offset = "0x9C7EF0", VA = "0x1809C94F0")]
        [AsyncStateMachine(typeof(_003C_003CGameReconnect_003Eg__ConnectReconnectWhenWorldReady_007C1_003Ed))]
        internal Task _003CGameReconnect_003Eg__ConnectReconnectWhenWorldReady_007C1(
            TaskCompletionSource<ClientGameWorld> ready,
            TaskCompletionSource<bool> gate
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C43A token=0x600C43A RVA=0x9C94F0");
        }
    }

    [Token(Token = "0x2001DF3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass233_0
    {
        [Token(Token = "0x400AF3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool isPet;

        [Token(Token = "0x400AF3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationTokenSource cancellationToken;

        [Token(Token = "0x600C43D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass233_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C43D token=0x600C43D RVA=0x6C2000");
        }

        [Token(Token = "0x600C43E")]
        [Address(RVA = "0x9CA1D0", Offset = "0x9C8BD0", VA = "0x1809CA1D0")]
        internal void _003CShowTimeHasComeScreen_003Eg__MatchingAbortHandler_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C43E token=0x600C43E RVA=0x9CA1D0");
        }

        [Token(Token = "0x600C43F")]
        [Address(RVA = "0x9CA470", Offset = "0x9C8E70", VA = "0x1809CA470")]
        internal void _003CShowTimeHasComeScreen_003Eb__1(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C43F token=0x600C43F RVA=0x9CA470");
        }
    }

    [Token(Token = "0x2001DF4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass234_0
    {
        [Token(Token = "0x400AF3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MainMenuShowOperation menuOperation;

        [Token(Token = "0x400AF40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x600C440")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass234_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C440 token=0x600C440 RVA=0x6C2000");
        }

        [Token(Token = "0x600C441")]
        [Address(RVA = "0x9CA5E0", Offset = "0x9C8FE0", VA = "0x1809CA5E0")]
        internal Task _003CMainMenu_003Eb__3(CancellationToken token)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C441 token=0x600C441 RVA=0x9CA5E0");
        }
    }

    [Token(Token = "0x2001DF5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass241_0
    {
        [Token(Token = "0x400AF41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string matchingName;

        [Token(Token = "0x400AF43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool handled;

        [Token(Token = "0x600C442")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass241_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C442 token=0x600C442 RVA=0x6C2000");
        }

        [Token(Token = "0x600C443")]
        [Address(RVA = "0x9CA610", Offset = "0x9C9010", VA = "0x1809CA610")]
        internal void _003CHandleError_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C443 token=0x600C443 RVA=0x9CA610");
        }

        [Token(Token = "0x600C444")]
        [Address(RVA = "0x9CA6D0", Offset = "0x9C90D0", VA = "0x1809CA6D0")]
        internal bool _003CHandleError_003Eg__Handle_007C1(Exception x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C444 token=0x600C444 RVA=0x9CA6D0");
        }
    }

    [Token(Token = "0x2001DF6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass246_0
    {
        [Token(Token = "0x400AF44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CancellationTokenSource cancellationTokenSource;

        [Token(Token = "0x600C445")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass246_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C445 token=0x600C445 RVA=0x6C2000");
        }

        [Token(Token = "0x600C446")]
        [Address(RVA = "0x9CA940", Offset = "0x9C9340", VA = "0x1809CA940")]
        internal void _003CLocalGameMatching_003Eb__1(InitLevelProgress p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C446 token=0x600C446 RVA=0x9CA940");
        }

        [Token(Token = "0x600C447")]
        [Address(RVA = "0x9CAA90", Offset = "0x9C9490", VA = "0x1809CAA90")]
        internal bool _003CLocalGameMatching_003Eb__2(Exception x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C447 token=0x600C447 RVA=0x9CAA90");
        }
    }

    [Token(Token = "0x2001DF7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass247_0
    {
        [Token(Token = "0x400AF46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CancellationTokenSource cancellationTokenSource;

        [Token(Token = "0x400AF47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action _003C_003E9__2;

        [Token(Token = "0x600C448")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass247_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C448 token=0x600C448 RVA=0x6C2000");
        }

        [Token(Token = "0x600C449")]
        [Address(RVA = "0x9CAB90", Offset = "0x9C9590", VA = "0x1809CAB90")]
        internal void _003CNetworkGameMatching_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C449 token=0x600C449 RVA=0x9CAB90");
        }
    }

    [Token(Token = "0x2001DF8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass247_1
    {
        [Token(Token = "0x400AF49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<ClientGameWorld> worldReady;

        [Token(Token = "0x600C44A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass247_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C44A token=0x600C44A RVA=0x6C2000");
        }

        [Token(Token = "0x600C44B")]
        [Address(RVA = "0x9CAC50", Offset = "0x9C9650", VA = "0x1809CAC50")]
        internal void _003CNetworkGameMatching_003Eb__0(ClientGameWorld world)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C44B token=0x600C44B RVA=0x9CAC50");
        }
    }

    [Token(Token = "0x2001DF9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass247_2
    {
        [Token(Token = "0x400AF4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public AggregateException e;

        [Token(Token = "0x400AF4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass247_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600C44C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass247_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C44C token=0x600C44C RVA=0x6C2000");
        }

        [Token(Token = "0x600C44D")]
        [Address(RVA = "0x9CACD0", Offset = "0x9C96D0", VA = "0x1809CACD0")]
        internal bool _003CNetworkGameMatching_003Eb__1(Exception x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C44D token=0x600C44D RVA=0x9CACD0");
        }
    }

    [Token(Token = "0x2001DFA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass250_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DFB")]
        private struct _003C_003CLoadMapAndData_003Eg__InitializeCulling_007C1_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x400AF50")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AF51")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AF52")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass250_0 _003C_003E4__this;

            [Token(Token = "0x400AF53")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600C456")]
            [Address(RVA = "0x9CB770", Offset = "0x9CA170", VA = "0x1809CB770", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C456 token=0x600C456 RVA=0x9CB770");
            }

            [Token(Token = "0x600C457")]
            [Address(RVA = "0x9CBBF0", Offset = "0x9CA5F0", VA = "0x1809CBBF0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C457 token=0x600C457 RVA=0x9CBBF0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001DFC")]
        private struct _003C_003CLoadMapAndData_003Eg__InitializeSpatialAudio_007C2_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x400AF54")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AF55")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AF56")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass250_0 _003C_003E4__this;

            [Token(Token = "0x400AF57")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600C458")]
            [Address(RVA = "0x9CBC50", Offset = "0x9CA650", VA = "0x1809CBC50", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C458 token=0x600C458 RVA=0x9CBC50");
            }

            [Token(Token = "0x600C459")]
            [Address(RVA = "0x9CC0F0", Offset = "0x9CAAF0", VA = "0x1809CC0F0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C459 token=0x600C459 RVA=0x9CC0F0");
            }
        }

        [Token(Token = "0x400AF4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float totalCacheProgress;

        [Token(Token = "0x400AF4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400AF4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ProgressAggregator<float> cacheProgressAggregator;

        [Token(Token = "0x600C44E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass250_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C44E token=0x600C44E RVA=0x6C2000");
        }

        [Token(Token = "0x600C44F")]
        [Address(RVA = "0x9CAF90", Offset = "0x9C9990", VA = "0x1809CAF90")]
        internal void _003CLoadMapAndData_003Eb__3(InitLevelProgress pr)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C44F token=0x600C44F RVA=0x9CAF90");
        }

        [Token(Token = "0x600C450")]
        [Address(RVA = "0x9CB0E0", Offset = "0x9C9AE0", VA = "0x1809CB0E0")]
        internal void _003CLoadMapAndData_003Eb__5(float pr)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C450 token=0x600C450 RVA=0x9CB0E0");
        }

        [Token(Token = "0x600C451")]
        [Address(RVA = "0x9CB280", Offset = "0x9C9C80", VA = "0x1809CB280")]
        internal void _003CLoadMapAndData_003Eb__0(float totalProgress)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C451 token=0x600C451 RVA=0x9CB280");
        }

        [Token(Token = "0x600C452")]
        [Address(RVA = "0x9CB350", Offset = "0x9C9D50", VA = "0x1809CB350")]
        [AsyncStateMachine(typeof(_003C_003CLoadMapAndData_003Eg__InitializeCulling_007C1_003Ed))]
        internal Task _003CLoadMapAndData_003Eg__InitializeCulling_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C452 token=0x600C452 RVA=0x9CB350");
        }

        [Token(Token = "0x600C453")]
        [Address(RVA = "0x9CB500", Offset = "0x9C9F00", VA = "0x1809CB500")]
        internal void _003CLoadMapAndData_003Eb__6(float pr)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C453 token=0x600C453 RVA=0x9CB500");
        }

        [Token(Token = "0x600C454")]
        [Address(RVA = "0x9CB560", Offset = "0x9C9F60", VA = "0x1809CB560")]
        [AsyncStateMachine(typeof(_003C_003CLoadMapAndData_003Eg__InitializeSpatialAudio_007C2_003Ed))]
        internal Task _003CLoadMapAndData_003Eg__InitializeSpatialAudio_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C454 token=0x600C454 RVA=0x9CB560");
        }

        [Token(Token = "0x600C455")]
        [Address(RVA = "0x9CB710", Offset = "0x9CA110", VA = "0x1809CB710")]
        internal void _003CLoadMapAndData_003Eb__7(float pr)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C455 token=0x600C455 RVA=0x9CB710");
        }
    }

    [Token(Token = "0x2001DFD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass250_1
    {
        [Token(Token = "0x400AF58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientGameWorld gameWorldCached;

        [Token(Token = "0x600C45A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass250_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C45A token=0x600C45A RVA=0x6C2000");
        }

        [Token(Token = "0x600C45B")]
        [Address(RVA = "0x9CC150", Offset = "0x9CAB50", VA = "0x1809CC150")]
        internal void _003CLoadMapAndData_003Eb__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C45B token=0x600C45B RVA=0x9CC150");
        }
    }

    [Token(Token = "0x2001DFE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass253_0
    {
        [Token(Token = "0x400AF59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string profileId;

        [Token(Token = "0x400AF5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Profile savageProfile;

        [Token(Token = "0x400AF5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LocationSettings.Location location;

        [Token(Token = "0x600C45C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass253_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C45C token=0x600C45C RVA=0x6C2000");
        }

        [Token(Token = "0x600C45D")]
        [Address(RVA = "0x9CC280", Offset = "0x9CAC80", VA = "0x1809CC280")]
        internal void _003CNetworkGameCreate_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C45D token=0x600C45D RVA=0x9CC280");
        }
    }

    [Token(Token = "0x2001DFF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass253_1
    {
        [Token(Token = "0x400AF5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCanceledException e;

        [Token(Token = "0x400AF5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass253_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600C45E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass253_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C45E token=0x600C45E RVA=0x6C2000");
        }

        [Token(Token = "0x600C45F")]
        [Address(RVA = "0x9CC390", Offset = "0x9CAD90", VA = "0x1809CC390")]
        internal void _003CNetworkGameCreate_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C45F token=0x600C45F RVA=0x9CC390");
        }
    }

    [Token(Token = "0x2001E00")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass254_0
    {
        [Token(Token = "0x400AF5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string profileId;

        [Token(Token = "0x600C460")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass254_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C460 token=0x600C460 RVA=0x6C2000");
        }

        [Token(Token = "0x600C461")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CNetworkGameReconnectJob_003Eb__0(ProfileStatus status)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C461 token=0x600C461 RVA=0x966AF0");
        }
    }

    [Token(Token = "0x2001E01")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass255_0
    {
        [Token(Token = "0x400AF60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string profileId;

        [Token(Token = "0x600C462")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass255_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C462 token=0x600C462 RVA=0x6C2000");
        }

        [Token(Token = "0x600C463")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CNetworkGameCreateJob_003Eb__0(ProfileStatus status)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C463 token=0x600C463 RVA=0x966AF0");
        }
    }

    [Token(Token = "0x2001E02")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass256_0
    {
        [Token(Token = "0x400AF61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string profileId;

        [Token(Token = "0x400AF63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Profile savageProfile;

        [Token(Token = "0x400AF64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LocationSettings.Location location;

        [Token(Token = "0x600C464")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass256_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C464 token=0x600C464 RVA=0x6C2000");
        }

        [Token(Token = "0x600C465")]
        [Address(RVA = "0x9CC500", Offset = "0x9CAF00", VA = "0x1809CC500")]
        internal void _003CFastReconnect_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C465 token=0x600C465 RVA=0x9CC500");
        }
    }

    [Token(Token = "0x2001E03")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass257_0
    {
        [Token(Token = "0x400AF65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ClientGameWorld gameWorld;

        [Token(Token = "0x400AF67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ProfileStatus profileStatus;

        [Token(Token = "0x400AF68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile savageProfile;

        [Token(Token = "0x400AF69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x400AF6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public LocationSettings.Location location;

        [Token(Token = "0x400AF6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public EftNetworkGame game;

        [Token(Token = "0x400AF6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public NetworkGameSession session;

        [Token(Token = "0x600C466")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass257_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C466 token=0x600C466 RVA=0x6C2000");
        }

        [Token(Token = "0x600C467")]
        [Address(RVA = "0x9CC610", Offset = "0x9CB010", VA = "0x1809CC610")]
        internal void _003CNetworkGameReconnect_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C467 token=0x600C467 RVA=0x9CC610");
        }

        [Token(Token = "0x600C468")]
        [Address(RVA = "0x9CC8A0", Offset = "0x9CB2A0", VA = "0x1809CC8A0")]
        internal void _003CNetworkGameReconnect_003Eb__1(Result<ExitStatus, TimeSpan, ClientMetrics> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C468 token=0x600C468 RVA=0x9CC8A0");
        }

        [Token(Token = "0x600C469")]
        [Address(RVA = "0x9CC910", Offset = "0x9CB310", VA = "0x1809CC910")]
        internal void _003CNetworkGameReconnect_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C469 token=0x600C469 RVA=0x9CC910");
        }

        [Token(Token = "0x600C46A")]
        [Address(RVA = "0x9CC9B0", Offset = "0x9CB3B0", VA = "0x1809CC9B0")]
        internal void _003CNetworkGameReconnect_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C46A token=0x600C46A RVA=0x9CC9B0");
        }

        [Token(Token = "0x600C46B")]
        [Address(RVA = "0x9CCA10", Offset = "0x9CB410", VA = "0x1809CCA10")]
        internal void _003CNetworkGameReconnect_003Eb__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C46B token=0x600C46B RVA=0x9CCA10");
        }

        [Token(Token = "0x600C46C")]
        [Address(RVA = "0x9CCA80", Offset = "0x9CB480", VA = "0x1809CCA80")]
        internal void _003CNetworkGameReconnect_003Eb__5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C46C token=0x600C46C RVA=0x9CCA80");
        }

        [Token(Token = "0x600C46D")]
        [Address(RVA = "0x9CCB20", Offset = "0x9CB520", VA = "0x1809CCB20")]
        internal void _003CNetworkGameReconnect_003Eg__MatchingStatusFromGameChanged_007C6(EMatchingStage status, float? progress)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C46D token=0x600C46D RVA=0x9CCB20");
        }
    }

    [Token(Token = "0x2001E04")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass258_0
    {
        [Token(Token = "0x400AF6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ProfileStatus profileStatus;

        [Token(Token = "0x400AF6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Profile savageProfile;

        [Token(Token = "0x400AF70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LocationSettings.Location location;

        [Token(Token = "0x400AF71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Result<ExitStatus, TimeSpan, ClientMetrics> result;

        [Token(Token = "0x600C46E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass258_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C46E token=0x600C46E RVA=0x6C2000");
        }

        [Token(Token = "0x600C46F")]
        [Address(RVA = "0x9CCBB0", Offset = "0x9CB5B0", VA = "0x1809CCBB0")]
        internal void _003COnGameEnd_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C46F token=0x600C46F RVA=0x9CCBB0");
        }
    }

    [Token(Token = "0x2001E05")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass258_1
    {
        [Token(Token = "0x400AF72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Result<ExitStatus, TimeSpan, ClientMetrics> endedResult;

        [Token(Token = "0x400AF73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public _003C_003Ec__DisplayClass258_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x600C470")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass258_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C470 token=0x600C470 RVA=0x6C2000");
        }

        [Token(Token = "0x600C471")]
        [Address(RVA = "0x9CCC10", Offset = "0x9CB610", VA = "0x1809CCC10")]
        internal void _003COnGameEnd_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C471 token=0x600C471 RVA=0x9CCC10");
        }
    }

    [Token(Token = "0x2001E06")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass259_0
    {
        [Token(Token = "0x400AF74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ProfileStatus profileStatus;

        [Token(Token = "0x400AF76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientGameWorld gameWorld;

        [Token(Token = "0x400AF77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile savageProfile;

        [Token(Token = "0x400AF78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x400AF79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Result<ExitStatus, TimeSpan, ClientMetrics> result;

        [Token(Token = "0x400AF7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public LocationSettings.Location location;

        [Token(Token = "0x600C472")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass259_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C472 token=0x600C472 RVA=0x6C2000");
        }

        [Token(Token = "0x600C473")]
        [Address(RVA = "0x9CCC80", Offset = "0x9CB680", VA = "0x1809CCC80")]
        internal void _003CShowReconnectMessageScreen_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C473 token=0x600C473 RVA=0x9CCC80");
        }

        [Token(Token = "0x600C474")]
        [Address(RVA = "0x9CCCC0", Offset = "0x9CB6C0", VA = "0x1809CCCC0")]
        internal void _003CShowReconnectMessageScreen_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C474 token=0x600C474 RVA=0x9CCCC0");
        }
    }

    [Token(Token = "0x2001E07")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass260_0
    {
        [Token(Token = "0x400AF7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Result<ExitStatus, TimeSpan, ClientMetrics> result;

        [Token(Token = "0x400AF7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ProfileStatus profileStatus;

        [Token(Token = "0x400AF7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Profile savageProfile;

        [Token(Token = "0x400AF7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public LocationSettings.Location location;

        [Token(Token = "0x400AF80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public ClientGameWorld gameWorld;

        [Token(Token = "0x400AF81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x600C475")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass260_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C475 token=0x600C475 RVA=0x6C2000");
        }

        [Token(Token = "0x600C476")]
        [Address(RVA = "0x9CCDC0", Offset = "0x9CB7C0", VA = "0x1809CCDC0")]
        internal void _003CShowConfirmMessageScreen_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C476 token=0x600C476 RVA=0x9CCDC0");
        }

        [Token(Token = "0x600C477")]
        [Address(RVA = "0x9CD0F0", Offset = "0x9CBAF0", VA = "0x1809CD0F0")]
        internal void _003CShowConfirmMessageScreen_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C477 token=0x600C477 RVA=0x9CD0F0");
        }
    }

    [Token(Token = "0x2001E08")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass262_0
    {
        [Token(Token = "0x400AF82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ClientGameWorld gameWorld;

        [Token(Token = "0x400AF84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ProfileStatus profileStatus;

        [Token(Token = "0x400AF85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile savageProfile;

        [Token(Token = "0x400AF86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x400AF87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public LocationSettings.Location location;

        [Token(Token = "0x400AF88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public EftNetworkGame game;

        [Token(Token = "0x400AF89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public NetworkGameSession session;

        [Token(Token = "0x600C478")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass262_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C478 token=0x600C478 RVA=0x6C2000");
        }

        [Token(Token = "0x600C479")]
        [Address(RVA = "0x9CD1F0", Offset = "0x9CBBF0", VA = "0x1809CD1F0")]
        internal void _003CNetworkGameCreate_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C479 token=0x600C479 RVA=0x9CD1F0");
        }

        [Token(Token = "0x600C47A")]
        [Address(RVA = "0x9CC8A0", Offset = "0x9CB2A0", VA = "0x1809CC8A0")]
        internal void _003CNetworkGameCreate_003Eb__1(Result<ExitStatus, TimeSpan, ClientMetrics> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C47A token=0x600C47A RVA=0x9CC8A0");
        }

        [Token(Token = "0x600C47B")]
        [Address(RVA = "0x9CD3D0", Offset = "0x9CBDD0", VA = "0x1809CD3D0")]
        internal void _003CNetworkGameCreate_003Eg__GameEndCallback_007C2(Result<ExitStatus, TimeSpan, ClientMetrics> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C47B token=0x600C47B RVA=0x9CD3D0");
        }

        [Token(Token = "0x600C47C")]
        [Address(RVA = "0x9CD520", Offset = "0x9CBF20", VA = "0x1809CD520")]
        internal void _003CNetworkGameCreate_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C47C token=0x600C47C RVA=0x9CD520");
        }

        [Token(Token = "0x600C47D")]
        [Address(RVA = "0x9CD5C0", Offset = "0x9CBFC0", VA = "0x1809CD5C0")]
        internal void _003CNetworkGameCreate_003Eb__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C47D token=0x600C47D RVA=0x9CD5C0");
        }

        [Token(Token = "0x600C47E")]
        [Address(RVA = "0x9CCA10", Offset = "0x9CB410", VA = "0x1809CCA10")]
        internal void _003CNetworkGameCreate_003Eb__5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C47E token=0x600C47E RVA=0x9CCA10");
        }

        [Token(Token = "0x600C47F")]
        [Address(RVA = "0x9CD620", Offset = "0x9CC020", VA = "0x1809CD620")]
        internal void _003CNetworkGameCreate_003Eb__6()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C47F token=0x600C47F RVA=0x9CD620");
        }

        [Token(Token = "0x600C480")]
        [Address(RVA = "0x9CCB20", Offset = "0x9CB520", VA = "0x1809CCB20")]
        internal void _003CNetworkGameCreate_003Eg__MatchingStatusFromGameChanged_007C7(EMatchingStage stage, float? progress)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C480 token=0x600C480 RVA=0x9CCB20");
        }
    }

    [Token(Token = "0x2001E09")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass265_0
    {
        [Token(Token = "0x400AF8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Profile profile;

        [Token(Token = "0x400AF8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Profile savageProfile;

        [Token(Token = "0x400AF8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LocationSettings.Location location;

        [Token(Token = "0x400AF8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public LocalGame localGame;

        [Token(Token = "0x600C481")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass265_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C481 token=0x600C481 RVA=0x6C2000");
        }

        [Token(Token = "0x600C482")]
        [Address(RVA = "0x9CD6C0", Offset = "0x9CC0C0", VA = "0x1809CD6C0")]
        internal void _003CLocalGameCreate_003Eb__0(Result<ExitStatus, TimeSpan, ClientMetrics> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C482 token=0x600C482 RVA=0x9CD6C0");
        }

        [Token(Token = "0x600C483")]
        [Address(RVA = "0x9CD730", Offset = "0x9CC130", VA = "0x1809CD730")]
        internal void _003CLocalGameCreate_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C483 token=0x600C483 RVA=0x9CD730");
        }
    }

    [Token(Token = "0x2001E0A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass274_0
    {
        [Token(Token = "0x400AF8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IEftSession session;

        [Token(Token = "0x400AF90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CancellationToken token;

        [Token(Token = "0x600C484")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass274_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C484 token=0x600C484 RVA=0x6C2000");
        }

        [Token(Token = "0x600C485")]
        [Address(RVA = "0x9CD790", Offset = "0x9CC190", VA = "0x1809CD790")]
        internal Task _003CReloadProfiles_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C485 token=0x600C485 RVA=0x9CD790");
        }
    }

    [Token(Token = "0x2001E0B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass276_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2001E0C")]
        private struct _003C_003CShowSessionResult_003Eg__PreparePostRaidProfileDeferred_007C1_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x400AF95")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400AF96")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400AF97")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass276_0 _003C_003E4__this;

            [Token(Token = "0x400AF98")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public CancellationToken cancellationToken;

            [Token(Token = "0x400AF99")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x400AF9A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private DebugTimeMeasurer.Token _003C_003E7__wrap1;

            [Token(Token = "0x600C489")]
            [Address(RVA = "0x9CDA40", Offset = "0x9CC440", VA = "0x1809CDA40", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C489 token=0x600C489 RVA=0x9CDA40");
            }

            [Token(Token = "0x600C48A")]
            [Address(RVA = "0x9CE3C0", Offset = "0x9CCDC0", VA = "0x1809CE3C0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C48A token=0x600C48A RVA=0x9CE3C0");
            }
        }

        [Token(Token = "0x400AF91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CancellationToken resultLifetime;

        [Token(Token = "0x400AF93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEftSession resultSession;

        [Token(Token = "0x400AF94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ProfileStats stats;

        [Token(Token = "0x600C486")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass276_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C486 token=0x600C486 RVA=0x6C2000");
        }

        [Token(Token = "0x600C487")]
        [Address(RVA = "0x9CD7E0", Offset = "0x9CC1E0", VA = "0x1809CD7E0")]
        [AsyncStateMachine(typeof(_003C_003CShowSessionResult_003Eg__PreparePostRaidProfileDeferred_007C1_003Ed))]
        internal Task _003CShowSessionResult_003Eg__PreparePostRaidProfileDeferred_007C1(CancellationToken cancellationToken)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C487 token=0x600C487 RVA=0x9CD7E0");
        }

        [Token(Token = "0x600C488")]
        [Address(RVA = "0x9CD9F0", Offset = "0x9CC3F0", VA = "0x1809CD9F0")]
        internal Task _003CShowSessionResult_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C488 token=0x600C488 RVA=0x9CD9F0");
        }
    }

    [Token(Token = "0x2001E0D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass287_0
    {
        [Token(Token = "0x400AF9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string locationId;

        [Token(Token = "0x600C48B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass287_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C48B token=0x600C48B RVA=0x6C2000");
        }

        [Token(Token = "0x600C48C")]
        [Address(RVA = "0x9CE420", Offset = "0x9CCE20", VA = "0x1809CE420")]
        internal bool _003CTryGetLocationById_003Eb__0(LocationSettings.Location loc)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C48C token=0x600C48C RVA=0x9CE420");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E0E")]
    [CompilerGenerated]
    private struct _003CAppLoadMatchWaitScenario_003Ed__231 : IAsyncStateMachine
    {
        [Token(Token = "0x400AF9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AF9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AF9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AF9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ProfileStatus profileStatus;

        [Token(Token = "0x400AFA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C48D")]
        [Address(RVA = "0x9CE480", Offset = "0x9CCE80", VA = "0x1809CE480", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C48D token=0x600C48D RVA=0x9CE480");
        }

        [Token(Token = "0x600C48E")]
        [Address(RVA = "0x9CEAD0", Offset = "0x9CD4D0", VA = "0x1809CEAD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C48E token=0x600C48E RVA=0x9CEAD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E0F")]
    [CompilerGenerated]
    private struct _003CAwaitGameOverSaveStatusAsync_003Ed__190 : IAsyncStateMachine
    {
        [Token(Token = "0x400AFA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AFA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AFA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AFA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C48F")]
        [Address(RVA = "0x9CEB30", Offset = "0x9CD530", VA = "0x1809CEB30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C48F token=0x600C48F RVA=0x9CEB30");
        }

        [Token(Token = "0x600C490")]
        [Address(RVA = "0x9CECE0", Offset = "0x9CD6E0", VA = "0x1809CECE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C490 token=0x600C490 RVA=0x9CECE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E10")]
    [CompilerGenerated]
    private struct _003CAwaitMenuSecondBatchPrefetchAsync_003Ed__217 : IAsyncStateMachine
    {
        [Token(Token = "0x400AFA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AFA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AFA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AFA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private IDisposable _003C_003E7__wrap1;

        [Token(Token = "0x400AFA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C491")]
        [Address(RVA = "0x9CED40", Offset = "0x9CD740", VA = "0x1809CED40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C491 token=0x600C491 RVA=0x9CED40");
        }

        [Token(Token = "0x600C492")]
        [Address(RVA = "0x9CF470", Offset = "0x9CDE70", VA = "0x1809CF470", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C492 token=0x600C492 RVA=0x9CF470");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E11")]
    [CompilerGenerated]
    private struct _003CComebackToMainMenu_003Ed__279 : IAsyncStateMachine
    {
        [Token(Token = "0x400AFAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AFAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AFAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool sendLoadStats;

        [Token(Token = "0x400AFAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AFAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool waitForGameOverSaveStatus;

        [Token(Token = "0x400AFAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskCompletionSource<bool> _003CmenuUiLoadTcs_003E5__2;

        [Token(Token = "0x400AFB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IDisposable _003C_003E7__wrap2;

        [Token(Token = "0x400AFB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400AFB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__2;

        [Token(Token = "0x400AFB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<EPrepareGameResult> _003C_003Eu__3;

        [Token(Token = "0x600C493")]
        [Address(RVA = "0x9CF4D0", Offset = "0x9CDED0", VA = "0x1809CF4D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C493 token=0x600C493 RVA=0x9CF4D0");
        }

        [Token(Token = "0x600C494")]
        [Address(RVA = "0x9D1300", Offset = "0x9CFD00", VA = "0x1809D1300", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C494 token=0x600C494 RVA=0x9D1300");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E12")]
    [CompilerGenerated]
    private struct _003CConnectWhenMatchingAndWorldReady_003Ed__248 : IAsyncStateMachine
    {
        [Token(Token = "0x400AFB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AFB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AFB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Task<MatchingData> matchingTask;

        [Token(Token = "0x400AFB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TaskCompletionSource<ClientGameWorld> worldReady;

        [Token(Token = "0x400AFB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400AFB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AFBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x400AFBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public TaskCompletionSource<bool> mapLoadGate;

        [Token(Token = "0x400AFBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private MatchingData _003Cmatching_003E5__2;

        [Token(Token = "0x400AFBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private ClientGameWorld _003CgameWorld_003E5__3;

        [Token(Token = "0x400AFBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<MatchingData> _003C_003Eu__1;

        [Token(Token = "0x400AFBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter<ClientGameWorld> _003C_003Eu__2;

        [Token(Token = "0x400AFC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<IResult> _003C_003Eu__3;

        [Token(Token = "0x400AFC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter _003C_003Eu__4;

        [Token(Token = "0x600C495")]
        [Address(RVA = "0x9D1360", Offset = "0x9CFD60", VA = "0x1809D1360", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C495 token=0x600C495 RVA=0x9D1360");
        }

        [Token(Token = "0x600C496")]
        [Address(RVA = "0x9D2000", Offset = "0x9D0A00", VA = "0x1809D2000", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C496 token=0x600C496 RVA=0x9D2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E13")]
    [CompilerGenerated]
    private struct _003CCreateBackend_003Ed__125 : IAsyncStateMachine
    {
        [Token(Token = "0x400AFC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AFC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AFC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AFC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EGameMode gameMode;

        [Token(Token = "0x400AFC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<EGameMode> _003C_003Eu__1;

        [Token(Token = "0x400AFC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C497")]
        [Address(RVA = "0x9D2060", Offset = "0x9D0A60", VA = "0x1809D2060", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C497 token=0x600C497 RVA=0x9D2060");
        }

        [Token(Token = "0x600C498")]
        [Address(RVA = "0x9D3410", Offset = "0x9D1E10", VA = "0x1809D3410", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C498 token=0x600C498 RVA=0x9D3410");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E14")]
    [CompilerGenerated]
    private struct _003CEnsureCharacterSelectionSessionAlive_003Ed__153 : IAsyncStateMachine
    {
        [Token(Token = "0x400AFC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AFC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AFCA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AFCB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<ClientSettingsResponse> _003C_003Eu__1;

        [Token(Token = "0x400AFCC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C499")]
        [Address(RVA = "0x9D3470", Offset = "0x9D1E70", VA = "0x1809D3470", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C499 token=0x600C499 RVA=0x9D3470");
        }

        [Token(Token = "0x600C49A")]
        [Address(RVA = "0x9D3AE0", Offset = "0x9D24E0", VA = "0x1809D3AE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C49A token=0x600C49A RVA=0x9D3AE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E15")]
    [CompilerGenerated]
    private struct _003CEnsureNotificationManagerAsync_003Ed__138 : IAsyncStateMachine
    {
        [Token(Token = "0x400AFCD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AFCE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AFCF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AFD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C49B")]
        [Address(RVA = "0x9D3B40", Offset = "0x9D2540", VA = "0x1809D3B40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C49B token=0x600C49B RVA=0x9D3B40");
        }

        [Token(Token = "0x600C49C")]
        [Address(RVA = "0x9D4140", Offset = "0x9D2B40", VA = "0x1809D4140", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C49C token=0x600C49C RVA=0x9D4140");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E16")]
    [CompilerGenerated]
    private struct _003CExecuteCharacterSelection_003Ed__163 : IAsyncStateMachine
    {
        [Token(Token = "0x400AFD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AFD2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400AFD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CharacterSelectionScreen.CharacterSelectionResult result;

        [Token(Token = "0x400AFD4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public bool startupFlow;

        [Token(Token = "0x400AFD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AFD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400AFD7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<EPrepareGameResult> _003C_003Eu__2;

        [Token(Token = "0x600C49D")]
        [Address(RVA = "0x9D41A0", Offset = "0x9D2BA0", VA = "0x1809D41A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C49D token=0x600C49D RVA=0x9D41A0");
        }

        [Token(Token = "0x600C49E")]
        [Address(RVA = "0x9D4A00", Offset = "0x9D3400", VA = "0x1809D4A00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C49E token=0x600C49E RVA=0x9D4A00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E17")]
    [CompilerGenerated]
    private struct _003CExitApplication_003Ed__230 : IAsyncStateMachine
    {
        [Token(Token = "0x400AFD8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AFD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AFDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AFDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400AFDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Task> _003C_003Eu__2;

        [Token(Token = "0x600C49F")]
        [Address(RVA = "0x9D4A70", Offset = "0x9D3470", VA = "0x1809D4A70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C49F token=0x600C49F RVA=0x9D4A70");
        }

        [Token(Token = "0x600C4A0")]
        [Address(RVA = "0x9D5310", Offset = "0x9D3D10", VA = "0x1809D5310", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4A0 token=0x600C4A0 RVA=0x9D5310");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E18")]
    [CompilerGenerated]
    private struct _003CFastReconnect_003Ed__256 : IAsyncStateMachine
    {
        [Token(Token = "0x400AFDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AFDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AFDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AFE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string profileId;

        [Token(Token = "0x400AFE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Profile savageProfile;

        [Token(Token = "0x400AFE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public LocationSettings.Location location;

        [Token(Token = "0x400AFE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x400AFE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ClientGameWorld gameWorld;

        [Token(Token = "0x400AFE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private _003C_003Ec__DisplayClass256_0 _003C_003E8__1;

        [Token(Token = "0x400AFE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public TimeSpan raidPastTime;

        [Token(Token = "0x400AFE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4A1")]
        [Address(RVA = "0x9D5370", Offset = "0x9D3D70", VA = "0x1809D5370", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4A1 token=0x600C4A1 RVA=0x9D5370");
        }

        [Token(Token = "0x600C4A2")]
        [Address(RVA = "0x9D5BB0", Offset = "0x9D45B0", VA = "0x1809D5BB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4A2 token=0x600C4A2 RVA=0x9D5BB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E19")]
    [CompilerGenerated]
    private struct _003CFastReconnect_003Ed__261 : IAsyncStateMachine
    {
        [Token(Token = "0x400AFE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AFE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AFEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AFEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ProfileStatus profileStatus;

        [Token(Token = "0x400AFEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Profile savageProfile;

        [Token(Token = "0x400AFED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ClientGameWorld gameWorld;

        [Token(Token = "0x400AFEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x400AFEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4A3")]
        [Address(RVA = "0x9D5C10", Offset = "0x9D4610", VA = "0x1809D5C10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4A3 token=0x600C4A3 RVA=0x9D5C10");
        }

        [Token(Token = "0x600C4A4")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4A4 token=0x600C4A4 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E1A")]
    [CompilerGenerated]
    private struct _003CGamePrepare_003Ed__251 : IAsyncStateMachine
    {
        [Token(Token = "0x400AFF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AFF1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400AFF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool isRaid;

        [Token(Token = "0x400AFF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AFF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x400AFF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400AFF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C4A5")]
        [Address(RVA = "0x9D6100", Offset = "0x9D4B00", VA = "0x1809D6100", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4A5 token=0x600C4A5 RVA=0x9D6100");
        }

        [Token(Token = "0x600C4A6")]
        [Address(RVA = "0x9D6B50", Offset = "0x9D5550", VA = "0x1809D6B50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4A6 token=0x600C4A6 RVA=0x9D6B50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E1B")]
    [CompilerGenerated]
    private struct _003CGameReconnect_003Ed__232 : IAsyncStateMachine
    {
        [Token(Token = "0x400AFF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AFF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AFF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400AFFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool inTransition;

        [Token(Token = "0x400AFFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x29")]
        public bool isPet;

        [Token(Token = "0x400AFFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string profileId;

        [Token(Token = "0x400AFFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Profile savageProfile;

        [Token(Token = "0x400AFFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public bool canEscape;

        [Token(Token = "0x400AFFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private _003C_003Ec__DisplayClass232_0 _003C_003E8__1;

        [Token(Token = "0x400B000")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskCompletionSource<bool> _003CmapLoadGate_003E5__2;

        [Token(Token = "0x400B001")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private Task _003CearlyConnect_003E5__3;

        [Token(Token = "0x400B002")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<ClientGameWorld> _003C_003Eu__1;

        [Token(Token = "0x400B003")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C4A7")]
        [Address(RVA = "0x9D6BC0", Offset = "0x9D55C0", VA = "0x1809D6BC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4A7 token=0x600C4A7 RVA=0x9D6BC0");
        }

        [Token(Token = "0x600C4A8")]
        [Address(RVA = "0x9D7E00", Offset = "0x9D6800", VA = "0x1809D7E00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4A8 token=0x600C4A8 RVA=0x9D7E00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E1C")]
    [CompilerGenerated]
    private struct _003CHandleExpansionsNotificationAsync_003Ed__142 : IAsyncStateMachine
    {
        [Token(Token = "0x400B004")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B005")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B006")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NotificationExpansions expansionsNotification;

        [Token(Token = "0x400B007")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B008")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private ExpansionsShopNotificationEffects _003Ceffects_003E5__2;

        [Token(Token = "0x400B009")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4A9")]
        [Address(RVA = "0x9D7E60", Offset = "0x9D6860", VA = "0x1809D7E60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4A9 token=0x600C4A9 RVA=0x9D7E60");
        }

        [Token(Token = "0x600C4AA")]
        [Address(RVA = "0x9D82E0", Offset = "0x9D6CE0", VA = "0x1809D82E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4AA token=0x600C4AA RVA=0x9D82E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E1D")]
    [CompilerGenerated]
    private struct _003CInitIconCreators_003Ed__210 : IAsyncStateMachine
    {
        [Token(Token = "0x400B00A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B00B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B00C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4AB")]
        [Address(RVA = "0x9D8340", Offset = "0x9D6D40", VA = "0x1809D8340", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4AB token=0x600C4AB RVA=0x9D8340");
        }

        [Token(Token = "0x600C4AC")]
        [Address(RVA = "0x9D8A20", Offset = "0x9D7420", VA = "0x1809D8A20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4AC token=0x600C4AC RVA=0x9D8A20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E1E")]
    [CompilerGenerated]
    private struct _003CInitPreloaderUI_003Ed__137 : IAsyncStateMachine
    {
        [Token(Token = "0x400B00D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B00E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B00F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B010")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private LoadSceneOperation _003Coperation_003E5__2;

        [Token(Token = "0x400B011")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private LoadSceneOperation _003CpreloaderUiSceneLoading_003E5__3;

        [Token(Token = "0x400B012")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4AD")]
        [Address(RVA = "0x9D8A80", Offset = "0x9D7480", VA = "0x1809D8A80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4AD token=0x600C4AD RVA=0x9D8A80");
        }

        [Token(Token = "0x600C4AE")]
        [Address(RVA = "0x9D9820", Offset = "0x9D8220", VA = "0x1809D9820", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4AE token=0x600C4AE RVA=0x9D9820");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E1F")]
    [CompilerGenerated]
    private struct _003CInternalStartGame_003Ed__115 : IAsyncStateMachine
    {
        [Token(Token = "0x400B013")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B014")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B015")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string gameMap;

        [Token(Token = "0x400B016")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B017")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool isLocalGame;

        [Token(Token = "0x400B018")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x31")]
        public bool isBotEnabled;

        [Token(Token = "0x400B019")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4AF")]
        [Address(RVA = "0x9D9880", Offset = "0x9D8280", VA = "0x1809D9880", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4AF token=0x600C4AF RVA=0x9D9880");
        }

        [Token(Token = "0x600C4B0")]
        [Address(RVA = "0x9DA0F0", Offset = "0x9D8AF0", VA = "0x1809DA0F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4B0 token=0x600C4B0 RVA=0x9DA0F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E20")]
    [CompilerGenerated]
    private struct _003CLeaveRaidAfterDisconnect_003Ed__271 : IAsyncStateMachine
    {
        [Token(Token = "0x400B01A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B01B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<ExitStatus, TimeSpan>> _003C_003Et__builder;

        [Token(Token = "0x400B01C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B01D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string profileId;

        [Token(Token = "0x400B01E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public TimeSpan fallbackPlayTime;

        [Token(Token = "0x400B01F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CountersCollection _003CcountersBefore_003E5__2;

        [Token(Token = "0x400B020")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Dictionary<ExitStatus, long> _003CexitStatusesBefore_003E5__3;

        [Token(Token = "0x400B021")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private long _003ClifeTimeBefore_003E5__4;

        [Token(Token = "0x400B022")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4B1")]
        [Address(RVA = "0x9DA150", Offset = "0x9D8B50", VA = "0x1809DA150", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4B1 token=0x600C4B1 RVA=0x9DA150");
        }

        [Token(Token = "0x600C4B2")]
        [Address(RVA = "0x9DAF10", Offset = "0x9D9910", VA = "0x1809DAF10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4B2 token=0x600C4B2 RVA=0x9DAF10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E21")]
    [CompilerGenerated]
    private struct _003CLoadAvailableLanguages_003Ed__128 : IAsyncStateMachine
    {
        [Token(Token = "0x400B023")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B024")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B025")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B026")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Dictionary<string, string>> _003C_003Eu__1;

        [Token(Token = "0x600C4B3")]
        [Address(RVA = "0x9DAF80", Offset = "0x9D9980", VA = "0x1809DAF80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4B3 token=0x600C4B3 RVA=0x9DAF80");
        }

        [Token(Token = "0x600C4B4")]
        [Address(RVA = "0x9DB380", Offset = "0x9D9D80", VA = "0x1809DB380", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4B4 token=0x600C4B4 RVA=0x9DB380");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E22")]
    [CompilerGenerated]
    private struct _003CLoadCharacterSelectionBootstrap_003Ed__155 : IAsyncStateMachine
    {
        [Token(Token = "0x400B027")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B028")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<CharacterSelectionBootstrapResult> _003C_003Et__builder;

        [Token(Token = "0x400B029")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B02A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Task<SeasonalPerksData> _003CseasonalPerksTask_003E5__2;

        [Token(Token = "0x400B02B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Task<ExtensionsSettings> _003CexpansionsSettingsTask_003E5__3;

        [Token(Token = "0x400B02C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B02D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<CharacterSelectionDataResponse> _003C_003Eu__2;

        [Token(Token = "0x400B02E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private CharacterSelectionDataResponse _003C_003E7__wrap3;

        [Token(Token = "0x400B02F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private SeasonalPerksData _003C_003E7__wrap4;

        [Token(Token = "0x400B030")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<SeasonalPerksData> _003C_003Eu__3;

        [Token(Token = "0x400B031")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<ExtensionsSettings> _003C_003Eu__4;

        [Token(Token = "0x600C4B5")]
        [Address(RVA = "0x9DB3E0", Offset = "0x9D9DE0", VA = "0x1809DB3E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4B5 token=0x600C4B5 RVA=0x9DB3E0");
        }

        [Token(Token = "0x600C4B6")]
        [Address(RVA = "0x9DC330", Offset = "0x9DAD30", VA = "0x1809DC330", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4B6 token=0x600C4B6 RVA=0x9DC330");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E23")]
    [CompilerGenerated]
    private struct _003CLoadCharacterSelectionData_003Ed__156 : IAsyncStateMachine
    {
        [Token(Token = "0x400B032")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B033")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<CharacterSelectionDataResponse> _003C_003Et__builder;

        [Token(Token = "0x400B034")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B035")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<CharacterSelectionDataResponse> _003C_003Eu__1;

        [Token(Token = "0x600C4B7")]
        [Address(RVA = "0x9DC3A0", Offset = "0x9DADA0", VA = "0x1809DC3A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4B7 token=0x600C4B7 RVA=0x9DC3A0");
        }

        [Token(Token = "0x600C4B8")]
        [Address(RVA = "0x9DC660", Offset = "0x9DB060", VA = "0x1809DC660", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4B8 token=0x600C4B8 RVA=0x9DC660");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E24")]
    [CompilerGenerated]
    private struct _003CLoadCharacterSelectionExpansionsSettings_003Ed__157 : IAsyncStateMachine
    {
        [Token(Token = "0x400B036")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B037")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<ExtensionsSettings> _003C_003Et__builder;

        [Token(Token = "0x400B038")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B039")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<ExtensionsSettings> _003C_003Eu__1;

        [Token(Token = "0x600C4B9")]
        [Address(RVA = "0x9DC6D0", Offset = "0x9DB0D0", VA = "0x1809DC6D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4B9 token=0x600C4B9 RVA=0x9DC6D0");
        }

        [Token(Token = "0x600C4BA")]
        [Address(RVA = "0x9DCB90", Offset = "0x9DB590", VA = "0x1809DCB90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4BA token=0x600C4BA RVA=0x9DCB90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E25")]
    [CompilerGenerated]
    private struct _003CLoadLocations_003Ed__222 : IAsyncStateMachine
    {
        [Token(Token = "0x400B03A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B03B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B03C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B03D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x400B03E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<GameDateTime> _003C_003Eu__1;

        [Token(Token = "0x600C4BB")]
        [Address(RVA = "0x9DCC00", Offset = "0x9DB600", VA = "0x1809DCC00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4BB token=0x600C4BB RVA=0x9DCC00");
        }

        [Token(Token = "0x600C4BC")]
        [Address(RVA = "0x9DD1A0", Offset = "0x9DBBA0", VA = "0x1809DD1A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4BC token=0x600C4BC RVA=0x9DD1A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E26")]
    [CompilerGenerated]
    private struct _003CLoadLoginScenes_003Ed__113 : IAsyncStateMachine
    {
        [Token(Token = "0x400B03F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B040")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B041")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B042")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x400B043")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4BD")]
        [Address(RVA = "0x9DD200", Offset = "0x9DBC00", VA = "0x1809DD200", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4BD token=0x600C4BD RVA=0x9DD200");
        }

        [Token(Token = "0x600C4BE")]
        [Address(RVA = "0x9DDB90", Offset = "0x9DC590", VA = "0x1809DDB90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4BE token=0x600C4BE RVA=0x9DDB90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E27")]
    [CompilerGenerated]
    private struct _003CLoadMapAndData_003Ed__250 : IAsyncStateMachine
    {
        [Token(Token = "0x400B044")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B045")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<ClientGameWorld> _003C_003Et__builder;

        [Token(Token = "0x400B046")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B047")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B048")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool isLocalGame;

        [Token(Token = "0x400B049")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ScenePresetLoadConfig scenePreset;

        [Token(Token = "0x400B04A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private _003C_003Ec__DisplayClass250_0 _003C_003E8__1;

        [Token(Token = "0x400B04B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public bool resetRaidPoolsBeforeInit;

        [Token(Token = "0x400B04C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private _003C_003Ec__DisplayClass250_1 _003C_003E8__2;

        [Token(Token = "0x400B04D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public bool canEscape;

        [Token(Token = "0x400B04E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public Action<ClientGameWorld> onGameWorldReady;

        [Token(Token = "0x400B04F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private string _003CprofileId_003E5__2;

        [Token(Token = "0x400B050")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private ClientGameWorld _003CgameWorld_003E5__3;

        [Token(Token = "0x400B051")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private int _003CtimeSliceBefore_003E5__4;

        [Token(Token = "0x400B052")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
        private int _003CbufferSizeBefore_003E5__5;

        [Token(Token = "0x400B053")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap5;

        [Token(Token = "0x400B054")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B055")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private LoadScenesFromPresetOperation _003CloadSceneOperation_003E5__7;

        [Token(Token = "0x400B056")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x400B057")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__3;

        [Token(Token = "0x400B058")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__4;

        [Token(Token = "0x600C4BF")]
        [Address(RVA = "0x9DDBF0", Offset = "0x9DC5F0", VA = "0x1809DDBF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4BF token=0x600C4BF RVA=0x9DDBF0");
        }

        [Token(Token = "0x600C4C0")]
        [Address(RVA = "0x9E0930", Offset = "0x9DF330", VA = "0x1809E0930", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4C0 token=0x600C4C0 RVA=0x9E0930");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E28")]
    [CompilerGenerated]
    private struct _003CLoadMenuSecondBatchColdAsync_003Ed__218 : IAsyncStateMachine
    {
        [Token(Token = "0x400B059")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B05A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B05B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B05C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private ChatsDataLoader _003CchatsLoader_003E5__2;

        [Token(Token = "0x400B05D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IDisposable _003C_003E7__wrap2;

        [Token(Token = "0x400B05E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4C1")]
        [Address(RVA = "0x9E09A0", Offset = "0x9DF3A0", VA = "0x1809E09A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4C1 token=0x600C4C1 RVA=0x9E09A0");
        }

        [Token(Token = "0x600C4C2")]
        [Address(RVA = "0x9E16A0", Offset = "0x9E00A0", VA = "0x1809E16A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4C2 token=0x600C4C2 RVA=0x9E16A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E29")]
    [CompilerGenerated]
    private struct _003CLoadMenuUISceneAsync_003Ed__180 : IAsyncStateMachine
    {
        [Token(Token = "0x400B05F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B060")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B061")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4C3")]
        [Address(RVA = "0x9E1700", Offset = "0x9E0100", VA = "0x1809E1700", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4C3 token=0x600C4C3 RVA=0x9E1700");
        }

        [Token(Token = "0x600C4C4")]
        [Address(RVA = "0x9E1B40", Offset = "0x9E0540", VA = "0x1809E1B40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4C4 token=0x600C4C4 RVA=0x9E1B40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E2A")]
    [CompilerGenerated]
    private struct _003CLocalGameCreate_003Ed__265 : IAsyncStateMachine
    {
        [Token(Token = "0x400B062")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B063")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B064")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B065")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x400B066")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass265_0 _003C_003E8__1;

        [Token(Token = "0x400B067")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public GameWorld gameWorld;

        [Token(Token = "0x400B068")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public TimeAndWeatherSettings timeAndWeather;

        [Token(Token = "0x400B069")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public ClientMetricsConfig metricsConfig;

        [Token(Token = "0x400B06A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x400B06B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<LocalSettings> _003C_003Eu__2;

        [Token(Token = "0x400B06C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter _003C_003Eu__3;

        [Token(Token = "0x600C4C5")]
        [Address(RVA = "0x9E1BA0", Offset = "0x9E05A0", VA = "0x1809E1BA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4C5 token=0x600C4C5 RVA=0x9E1BA0");
        }

        [Token(Token = "0x600C4C6")]
        [Address(RVA = "0x9E34F0", Offset = "0x9E1EF0", VA = "0x1809E34F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4C6 token=0x600C4C6 RVA=0x9E34F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E2B")]
    [CompilerGenerated]
    private struct _003CLocalGameMatching_003Ed__246 : IAsyncStateMachine
    {
        [Token(Token = "0x400B06D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B06E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B06F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B070")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken preparationCancellation;

        [Token(Token = "0x400B071")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool inTransition;

        [Token(Token = "0x400B072")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass246_0 _003C_003E8__1;

        [Token(Token = "0x400B073")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public TimeAndWeatherSettings timeAndWeather;

        [Token(Token = "0x400B074")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private IEftSession _003CmatchingSession_003E5__2;

        [Token(Token = "0x400B075")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private CancellationTokenRegistration _003CcancellationRegistration_003E5__3;

        [Token(Token = "0x400B076")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private MatchmakerTimeHasCome.TimeHasComeScreenController _003CscreenController_003E5__4;

        [Token(Token = "0x400B077")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private GameWorld _003CgameWorld_003E5__5;

        [Token(Token = "0x400B078")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private ClientMetricsEvents _003CmetricsEvents_003E5__6;

        [Token(Token = "0x400B079")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private Exception _003CexceptionToPropagate_003E5__7;

        [Token(Token = "0x400B07A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        private ClientMetricsConfig _003CmetricsConfig_003E5__8;

        [Token(Token = "0x400B07B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x400B07C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x400B07D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        private TaskAwaiter<ClientGameWorld> _003C_003Eu__3;

        [Token(Token = "0x400B07E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        private TaskAwaiter<ClientMetricsConfig> _003C_003Eu__4;

        [Token(Token = "0x600C4C7")]
        [Address(RVA = "0x9E3550", Offset = "0x9E1F50", VA = "0x1809E3550", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4C7 token=0x600C4C7 RVA=0x9E3550");
        }

        [Token(Token = "0x600C4C8")]
        [Address(RVA = "0x9E5CC0", Offset = "0x9E46C0", VA = "0x1809E5CC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4C8 token=0x600C4C8 RVA=0x9E5CC0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E2C")]
    [CompilerGenerated]
    private struct _003CLogout_003Ed__133 : IAsyncStateMachine
    {
        [Token(Token = "0x400B07F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B080")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B081")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B082")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Task _003CunloadNarrate_003E5__2;

        [Token(Token = "0x400B083")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Task _003CunloadHideout_003E5__3;

        [Token(Token = "0x400B084")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4C9")]
        [Address(RVA = "0x9E5D20", Offset = "0x9E4720", VA = "0x1809E5D20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4C9 token=0x600C4C9 RVA=0x9E5D20");
        }

        [Token(Token = "0x600C4CA")]
        [Address(RVA = "0x9E6300", Offset = "0x9E4D00", VA = "0x1809E6300", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4CA token=0x600C4CA RVA=0x9E6300");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E2D")]
    [CompilerGenerated]
    private struct _003CMainMenu_003Ed__234 : IAsyncStateMachine
    {
        [Token(Token = "0x400B085")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B086")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B087")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B088")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass234_0 _003C_003E8__1;

        [Token(Token = "0x400B089")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CmenuLoadCancellationToken_003E5__2;

        [Token(Token = "0x400B08A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IDisposable _003C_003E7__wrap2;

        [Token(Token = "0x400B08B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IDisposable _003C_003E7__wrap3;

        [Token(Token = "0x400B08C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x400B08D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x400B08E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap4;

        [Token(Token = "0x400B08F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<MainMenuShowOperation> _003C_003Eu__3;

        [Token(Token = "0x400B090")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__4;

        [Token(Token = "0x600C4CB")]
        [Address(RVA = "0x9E6360", Offset = "0x9E4D60", VA = "0x1809E6360", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4CB token=0x600C4CB RVA=0x9E6360");
        }

        [Token(Token = "0x600C4CC")]
        [Address(RVA = "0x9E86C0", Offset = "0x9E70C0", VA = "0x1809E86C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4CC token=0x600C4CC RVA=0x9E86C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E2E")]
    [CompilerGenerated]
    private struct _003CMainMenuLoad_003Ed__136 : IAsyncStateMachine
    {
        [Token(Token = "0x400B091")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B092")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B093")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B094")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Task _003Cresult_003E5__2;

        [Token(Token = "0x400B095")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4CD")]
        [Address(RVA = "0x9E8720", Offset = "0x9E7120", VA = "0x1809E8720", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4CD token=0x600C4CD RVA=0x9E8720");
        }

        [Token(Token = "0x600C4CE")]
        [Address(RVA = "0x9E8CE0", Offset = "0x9E76E0", VA = "0x1809E8CE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4CE token=0x600C4CE RVA=0x9E8CE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E2F")]
    [CompilerGenerated]
    private struct _003CNetworkGameCreate_003Ed__253 : IAsyncStateMachine
    {
        [Token(Token = "0x400B096")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B097")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B098")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B099")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string profileId;

        [Token(Token = "0x400B09A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Profile savageProfile;

        [Token(Token = "0x400B09B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public LocationSettings.Location location;

        [Token(Token = "0x400B09C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x400B09D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ClientGameWorld gameWorld;

        [Token(Token = "0x400B09E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Task mapLoadGate;

        [Token(Token = "0x400B09F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private _003C_003Ec__DisplayClass253_0 _003C_003E8__1;

        [Token(Token = "0x400B0A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4CF")]
        [Address(RVA = "0x9E8D40", Offset = "0x9E7740", VA = "0x1809E8D40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4CF token=0x600C4CF RVA=0x9E8D40");
        }

        [Token(Token = "0x600C4D0")]
        [Address(RVA = "0x9E9550", Offset = "0x9E7F50", VA = "0x1809E9550", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4D0 token=0x600C4D0 RVA=0x9E9550");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E30")]
    [CompilerGenerated]
    private struct _003CNetworkGameCreateJob_003Ed__255 : IAsyncStateMachine
    {
        [Token(Token = "0x400B0A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B0A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B0A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string profileId;

        [Token(Token = "0x400B0A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B0A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Profile savageProfile;

        [Token(Token = "0x400B0A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ClientGameWorld gameWorld;

        [Token(Token = "0x400B0A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x400B0A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Task mapLoadGate;

        [Token(Token = "0x400B0A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private ProfileStatus _003CprofileStatus_003E5__2;

        [Token(Token = "0x400B0AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<ClientMetricsConfig> _003C_003Eu__1;

        [Token(Token = "0x600C4D1")]
        [Address(RVA = "0x9E95F0", Offset = "0x9E7FF0", VA = "0x1809E95F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4D1 token=0x600C4D1 RVA=0x9E95F0");
        }

        [Token(Token = "0x600C4D2")]
        [Address(RVA = "0x9E9DA0", Offset = "0x9E87A0", VA = "0x1809E9DA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4D2 token=0x600C4D2 RVA=0x9E9DA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E31")]
    [CompilerGenerated]
    private struct _003CNetworkGameMatching_003Ed__247 : IAsyncStateMachine
    {
        [Token(Token = "0x400B0AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B0AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B0AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B0AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string groupId;

        [Token(Token = "0x400B0AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken preparationCancellation;

        [Token(Token = "0x400B0B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass247_0 _003C_003E8__1;

        [Token(Token = "0x400B0B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public EMatchingType type;

        [Token(Token = "0x400B0B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private _003C_003Ec__DisplayClass247_1 _003C_003E8__2;

        [Token(Token = "0x400B0B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private _003C_003Ec__DisplayClass247_2 _003C_003E8__3;

        [Token(Token = "0x400B0B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private ClientMetricsEvents _003CmetricsEvents_003E5__2;

        [Token(Token = "0x400B0B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private IEftSession _003CmatchingSession_003E5__3;

        [Token(Token = "0x400B0B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private CancellationTokenRegistration _003CcancellationRegistration_003E5__4;

        [Token(Token = "0x400B0B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private MatchmakerTimeHasCome.TimeHasComeScreenController _003CtimeHasComeScreenController_003E5__5;

        [Token(Token = "0x400B0B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private Task<MatchingData> _003CmatchingTask_003E5__6;

        [Token(Token = "0x400B0B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private Exception _003CexceptionToPropagate_003E5__7;

        [Token(Token = "0x400B0BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private bool _003CneedLeaveCleanup_003E5__8;

        [Token(Token = "0x400B0BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x400B0BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x400B0BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        private object _003C_003E7__wrap8;

        [Token(Token = "0x400B0BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        private int _003C_003E7__wrap9;

        [Token(Token = "0x400B0BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        private TaskCompletionSource<bool> _003CmapLoadGate_003E5__11;

        [Token(Token = "0x400B0C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        private Task _003CearlyConnect_003E5__12;

        [Token(Token = "0x400B0C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
        private TaskAwaiter _003C_003Eu__3;

        [Token(Token = "0x400B0C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
        private TaskAwaiter<ClientGameWorld> _003C_003Eu__4;

        [Token(Token = "0x400B0C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
        private TaskAwaiter<MatchingData> _003C_003Eu__5;

        [Token(Token = "0x400B0C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
        private Exception _003Ce_003E5__13;

        [Token(Token = "0x600C4D3")]
        [Address(RVA = "0x9E9E00", Offset = "0x9E8800", VA = "0x1809E9E00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4D3 token=0x600C4D3 RVA=0x9E9E00");
        }

        [Token(Token = "0x600C4D4")]
        [Address(RVA = "0x9ECF60", Offset = "0x9EB960", VA = "0x1809ECF60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4D4 token=0x600C4D4 RVA=0x9ECF60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E32")]
    [CompilerGenerated]
    private struct _003CNetworkGameReconnectJob_003Ed__254 : IAsyncStateMachine
    {
        [Token(Token = "0x400B0C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B0C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B0C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string profileId;

        [Token(Token = "0x400B0C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B0C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Profile savageProfile;

        [Token(Token = "0x400B0CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ClientGameWorld gameWorld;

        [Token(Token = "0x400B0CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x400B0CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private ProfileStatus _003CprofileStatus_003E5__2;

        [Token(Token = "0x400B0CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<ClientMetricsConfig> _003C_003Eu__1;

        [Token(Token = "0x600C4D5")]
        [Address(RVA = "0x9ECFC0", Offset = "0x9EB9C0", VA = "0x1809ECFC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4D5 token=0x600C4D5 RVA=0x9ECFC0");
        }

        [Token(Token = "0x600C4D6")]
        [Address(RVA = "0x9ED760", Offset = "0x9EC160", VA = "0x1809ED760", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4D6 token=0x600C4D6 RVA=0x9ED760");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E33")]
    [CompilerGenerated]
    private struct _003COnGameEnd_003Ed__258 : IAsyncStateMachine
    {
        [Token(Token = "0x400B0CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B0CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B0D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B0D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ProfileStatus profileStatus;

        [Token(Token = "0x400B0D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Profile savageProfile;

        [Token(Token = "0x400B0D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public LocationSettings.Location location;

        [Token(Token = "0x400B0D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Result<ExitStatus, TimeSpan, ClientMetrics> result;

        [Token(Token = "0x400B0D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private _003C_003Ec__DisplayClass258_0 _003C_003E8__1;

        [Token(Token = "0x400B0D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public ClientGameWorld gameWorld;

        [Token(Token = "0x400B0D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x400B0D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private bool _003CisPet_003E5__2;

        [Token(Token = "0x400B0D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
        private EProfileStatus? _003CrefreshedStatus_003E5__3;

        [Token(Token = "0x400B0DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B0DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C4D7")]
        [Address(RVA = "0x9ED7C0", Offset = "0x9EC1C0", VA = "0x1809ED7C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4D7 token=0x600C4D7 RVA=0x9ED7C0");
        }

        [Token(Token = "0x600C4D8")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4D8 token=0x600C4D8 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E34")]
    [CompilerGenerated]
    private struct _003COnGameEnd_003Ed__269 : IAsyncStateMachine
    {
        [Token(Token = "0x400B0DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B0DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B0DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B0DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Result<ExitStatus, TimeSpan, ClientMetrics> result;

        [Token(Token = "0x400B0E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public bool left;

        [Token(Token = "0x400B0E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public string profileId;

        [Token(Token = "0x400B0E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public Profile savageProfile;

        [Token(Token = "0x400B0E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public LocationSettings.Location location;

        [Token(Token = "0x400B0E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x400B0E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B0E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private TaskAwaiter<Result<ExitStatus, TimeSpan>> _003C_003Eu__2;

        [Token(Token = "0x600C4D9")]
        [Address(RVA = "0x9EF020", Offset = "0x9EDA20", VA = "0x1809EF020", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4D9 token=0x600C4D9 RVA=0x9EF020");
        }

        [Token(Token = "0x600C4DA")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4DA token=0x600C4DA RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E35")]
    [CompilerGenerated]
    private struct _003COnLogoutDone_003Ed__134 : IAsyncStateMachine
    {
        [Token(Token = "0x400B0E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B0E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B0E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B0EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Task unloadNarrateTask;

        [Token(Token = "0x400B0EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Task unloadHideoutTask;

        [Token(Token = "0x400B0EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B0ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C4DB")]
        [Address(RVA = "0x9F0550", Offset = "0x9EEF50", VA = "0x1809F0550", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4DB token=0x600C4DB RVA=0x9F0550");
        }

        [Token(Token = "0x600C4DC")]
        [Address(RVA = "0x9F0F80", Offset = "0x9EF980", VA = "0x1809F0F80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4DC token=0x600C4DC RVA=0x9F0F80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E36")]
    [CompilerGenerated]
    private struct _003COnReadyToStartMatchingAsync_003Ed__239 : IAsyncStateMachine
    {
        [Token(Token = "0x400B0EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B0EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B0F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B0F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private IEftSession _003CmatchingSession_003E5__2;

        [Token(Token = "0x400B0F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationTokenSource _003Ccancellation_003E5__3;

        [Token(Token = "0x400B0F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskCompletionSource _003Ccompletion_003E5__4;

        [Token(Token = "0x400B0F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4DD")]
        [Address(RVA = "0x9F0FE0", Offset = "0x9EF9E0", VA = "0x1809F0FE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4DD token=0x600C4DD RVA=0x9F0FE0");
        }

        [Token(Token = "0x600C4DE")]
        [Address(RVA = "0x9F2230", Offset = "0x9F0C30", VA = "0x1809F2230", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4DE token=0x600C4DE RVA=0x9F2230");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E37")]
    [CompilerGenerated]
    private struct _003COpenCharacterSelectionFromMenu_003Ed__147 : IAsyncStateMachine
    {
        [Token(Token = "0x400B0F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B0F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B0F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B0F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private ProfileLoadingScreen.ProfileLoadingScreenController _003CprofileLoadingScreenController_003E5__2;

        [Token(Token = "0x400B0F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CharacterSelectionDataResponse _003Cdata_003E5__3;

        [Token(Token = "0x400B0FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CharacterSelectionScreen.CharacterSelectionResult _003CinRaidResult_003E5__4;

        [Token(Token = "0x400B0FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private SeasonalPerksData _003CseasonalPerks_003E5__5;

        [Token(Token = "0x400B0FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private ExtensionsSettings _003CexpansionsSettings_003E5__6;

        [Token(Token = "0x400B0FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private EGameMode _003CinitialGameMode_003E5__7;

        [Token(Token = "0x400B0FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B0FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private object _003C_003E7__wrap7;

        [Token(Token = "0x400B100")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private int _003C_003E7__wrap8;

        [Token(Token = "0x400B101")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private TaskAwaiter<CharacterSelectionDataResponse> _003C_003Eu__2;

        [Token(Token = "0x400B102")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private TaskAwaiter<ExtensionsSettings> _003C_003Eu__3;

        [Token(Token = "0x400B103")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private TaskAwaiter _003C_003Eu__4;

        [Token(Token = "0x600C4DF")]
        [Address(RVA = "0x9F2290", Offset = "0x9F0C90", VA = "0x1809F2290", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4DF token=0x600C4DF RVA=0x9F2290");
        }

        [Token(Token = "0x600C4E0")]
        [Address(RVA = "0x9F3810", Offset = "0x9F2210", VA = "0x1809F3810", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4E0 token=0x600C4E0 RVA=0x9F3810");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E38")]
    [CompilerGenerated]
    private struct _003CPrefetchMenuDataPrepareOperation_003Ed__205 : IAsyncStateMachine
    {
        [Token(Token = "0x400B104")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B105")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B106")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B107")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellation;

        [Token(Token = "0x400B108")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<GameDateTime> _003C_003Eu__1;

        [Token(Token = "0x600C4E1")]
        [Address(RVA = "0x9F3870", Offset = "0x9F2270", VA = "0x1809F3870", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4E1 token=0x600C4E1 RVA=0x9F3870");
        }

        [Token(Token = "0x600C4E2")]
        [Address(RVA = "0x9F3C40", Offset = "0x9F2640", VA = "0x1809F3C40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4E2 token=0x600C4E2 RVA=0x9F3C40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E39")]
    [CompilerGenerated]
    private struct _003CPrepareData_003Ed__212 : IAsyncStateMachine
    {
        [Token(Token = "0x400B109")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B10A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B10B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B10C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003CmenuLoadCancellationToken_003E5__2;

        [Token(Token = "0x400B10D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4E3")]
        [Address(RVA = "0x9F3CA0", Offset = "0x9F26A0", VA = "0x1809F3CA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4E3 token=0x600C4E3 RVA=0x9F3CA0");
        }

        [Token(Token = "0x600C4E4")]
        [Address(RVA = "0x9F42A0", Offset = "0x9F2CA0", VA = "0x1809F42A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4E4 token=0x600C4E4 RVA=0x9F42A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E3A")]
    [CompilerGenerated]
    private struct _003CPrepareDataJob_003Ed__213 : IAsyncStateMachine
    {
        [Token(Token = "0x400B10E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B10F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B110")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B111")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken menuLoadCancellationToken;

        [Token(Token = "0x400B112")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Profile _003Cprofile_003E5__2;

        [Token(Token = "0x400B113")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4E5")]
        [Address(RVA = "0x9F4300", Offset = "0x9F2D00", VA = "0x1809F4300", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4E5 token=0x600C4E5 RVA=0x9F4300");
        }

        [Token(Token = "0x600C4E6")]
        [Address(RVA = "0x9F5560", Offset = "0x9F3F60", VA = "0x1809F5560", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4E6 token=0x600C4E6 RVA=0x9F5560");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E3B")]
    [CompilerGenerated]
    private struct _003CPrepareGame_003Ed__171 : IAsyncStateMachine
    {
        [Token(Token = "0x400B114")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B115")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<EPrepareGameResult> _003C_003Et__builder;

        [Token(Token = "0x400B116")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B117")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600C4E7")]
        [Address(RVA = "0x9F55C0", Offset = "0x9F3FC0", VA = "0x1809F55C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4E7 token=0x600C4E7 RVA=0x9F55C0");
        }

        [Token(Token = "0x600C4E8")]
        [Address(RVA = "0x9F5B10", Offset = "0x9F4510", VA = "0x1809F5B10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4E8 token=0x600C4E8 RVA=0x9F5B10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E3C")]
    [CompilerGenerated]
    private struct _003CPrepareGameJob_003Ed__209 : IAsyncStateMachine
    {
        [Token(Token = "0x400B118")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B119")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400B11A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B11B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private GlobalsDataLoader _003CglobalsLoader_003E5__2;

        [Token(Token = "0x400B11C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B11D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x400B11E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__3;

        [Token(Token = "0x400B11F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap2;

        [Token(Token = "0x400B120")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private ProfileLoadingScreen.ProfileLoadingScreenController _003Ccontroller_003E5__4;

        [Token(Token = "0x600C4E9")]
        [Address(RVA = "0x9F5B80", Offset = "0x9F4580", VA = "0x1809F5B80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4E9 token=0x600C4E9 RVA=0x9F5B80");
        }

        [Token(Token = "0x600C4EA")]
        [Address(RVA = "0x9F7CD0", Offset = "0x9F66D0", VA = "0x1809F7CD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4EA token=0x600C4EA RVA=0x9F7CD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E3D")]
    [CompilerGenerated]
    private struct _003CRecoverMenuProfile_003Ed__238 : IAsyncStateMachine
    {
        [Token(Token = "0x400B121")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B122")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B123")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B124")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B125")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public MainMenuShowOperation menuOperation;

        [Token(Token = "0x400B126")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4EB")]
        [Address(RVA = "0x9F7D40", Offset = "0x9F6740", VA = "0x1809F7D40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4EB token=0x600C4EB RVA=0x9F7D40");
        }

        [Token(Token = "0x600C4EC")]
        [Address(RVA = "0x9F8330", Offset = "0x9F6D30", VA = "0x1809F8330", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4EC token=0x600C4EC RVA=0x9F8330");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E3E")]
    [CompilerGenerated]
    private struct _003CRecoverTransitMatchingOrShowError_003Ed__244 : IAsyncStateMachine
    {
        [Token(Token = "0x400B127")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B128")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B129")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B12A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Exception e;

        [Token(Token = "0x400B12B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string matchingName;

        [Token(Token = "0x400B12C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600C4ED")]
        [Address(RVA = "0x9F8390", Offset = "0x9F6D90", VA = "0x1809F8390", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4ED token=0x600C4ED RVA=0x9F8390");
        }

        [Token(Token = "0x600C4EE")]
        [Address(RVA = "0x9F8800", Offset = "0x9F7200", VA = "0x1809F8800", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4EE token=0x600C4EE RVA=0x9F8800");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E3F")]
    [CompilerGenerated]
    private struct _003CRecreateBackend_003Ed__121 : IAsyncStateMachine
    {
        [Token(Token = "0x400B12D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B12E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B12F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B130")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EGameMode gameMode;

        [Token(Token = "0x400B131")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public bool force;

        [Token(Token = "0x400B132")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2D")]
        public bool showLoadingScreen;

        [Token(Token = "0x400B133")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<EPrepareGameResult> _003C_003Eu__1;

        [Token(Token = "0x600C4EF")]
        [Address(RVA = "0x9F8860", Offset = "0x9F7260", VA = "0x1809F8860", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4EF token=0x600C4EF RVA=0x9F8860");
        }

        [Token(Token = "0x600C4F0")]
        [Address(RVA = "0x9F8B30", Offset = "0x9F7530", VA = "0x1809F8B30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4F0 token=0x600C4F0 RVA=0x9F8B30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E40")]
    [CompilerGenerated]
    private struct _003CRecreateBackendWithResult_003Ed__122 : IAsyncStateMachine
    {
        [Token(Token = "0x400B134")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B135")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<EPrepareGameResult> _003C_003Et__builder;

        [Token(Token = "0x400B136")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B137")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EGameMode gameMode;

        [Token(Token = "0x400B138")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public bool force;

        [Token(Token = "0x400B139")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2D")]
        public bool showLoadingScreen;

        [Token(Token = "0x400B13A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B13B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<EPrepareGameResult> _003C_003Eu__2;

        [Token(Token = "0x600C4F1")]
        [Address(RVA = "0x9F8B90", Offset = "0x9F7590", VA = "0x1809F8B90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4F1 token=0x600C4F1 RVA=0x9F8B90");
        }

        [Token(Token = "0x600C4F2")]
        [Address(RVA = "0x9F9550", Offset = "0x9F7F50", VA = "0x1809F9550", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4F2 token=0x600C4F2 RVA=0x9F9550");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E41")]
    [CompilerGenerated]
    private struct _003CRecreateCurrentBackend_003Ed__123 : IAsyncStateMachine
    {
        [Token(Token = "0x400B13C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B13D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B13E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B13F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<EPrepareGameResult> _003C_003Eu__1;

        [Token(Token = "0x600C4F3")]
        [Address(RVA = "0x9F95C0", Offset = "0x9F7FC0", VA = "0x1809F95C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4F3 token=0x600C4F3 RVA=0x9F95C0");
        }

        [Token(Token = "0x600C4F4")]
        [Address(RVA = "0x9F9880", Offset = "0x9F8280", VA = "0x1809F9880", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4F4 token=0x600C4F4 RVA=0x9F9880");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E42")]
    [CompilerGenerated]
    private struct _003CRecreateCurrentBackendWithResult_003Ed__124 : IAsyncStateMachine
    {
        [Token(Token = "0x400B140")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B141")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<EPrepareGameResult> _003C_003Et__builder;

        [Token(Token = "0x400B142")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B143")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private EGameMode _003CsessionModeToSet_003E5__2;

        [Token(Token = "0x400B144")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B145")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x400B146")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<EPrepareGameResult> _003C_003Eu__3;

        [Token(Token = "0x600C4F5")]
        [Address(RVA = "0x9F98E0", Offset = "0x9F82E0", VA = "0x1809F98E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4F5 token=0x600C4F5 RVA=0x9F98E0");
        }

        [Token(Token = "0x600C4F6")]
        [Address(RVA = "0x9FA410", Offset = "0x9F8E10", VA = "0x1809FA410", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4F6 token=0x600C4F6 RVA=0x9FA410");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E43")]
    [CompilerGenerated]
    private struct _003CReloadCharacterSelection_003Ed__145 : IAsyncStateMachine
    {
        [Token(Token = "0x400B147")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B148")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B149")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B14A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool fullReload;

        [Token(Token = "0x400B14B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CharacterSelectionScreen.CharacterSelectionScreenController _003Ccontroller_003E5__2;

        [Token(Token = "0x400B14C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B14D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private CharacterSelectionScreen.CharacterSelectionScreenController _003C_003E7__wrap2;

        [Token(Token = "0x400B14E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<CharacterSelectionDataResponse> _003C_003Eu__2;

        [Token(Token = "0x600C4F7")]
        [Address(RVA = "0x9FA480", Offset = "0x9F8E80", VA = "0x1809FA480", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4F7 token=0x600C4F7 RVA=0x9FA480");
        }

        [Token(Token = "0x600C4F8")]
        [Address(RVA = "0x9FAF10", Offset = "0x9F9910", VA = "0x1809FAF10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4F8 token=0x600C4F8 RVA=0x9FAF10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E44")]
    [CompilerGenerated]
    private struct _003CReloadCharacterSelectionSession_003Ed__146 : IAsyncStateMachine
    {
        [Token(Token = "0x400B14F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B150")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B151")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B152")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CharacterSelectionScreen.CharacterSelectionScreenController controller;

        [Token(Token = "0x400B153")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private EGameMode _003CgameMode_003E5__2;

        [Token(Token = "0x400B154")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x400B155")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C4F9")]
        [Address(RVA = "0x9FAF70", Offset = "0x9F9970", VA = "0x1809FAF70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4F9 token=0x600C4F9 RVA=0x9FAF70");
        }

        [Token(Token = "0x600C4FA")]
        [Address(RVA = "0x9FBC30", Offset = "0x9FA630", VA = "0x1809FBC30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4FA token=0x600C4FA RVA=0x9FBC30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E45")]
    [CompilerGenerated]
    private struct _003CReloadProfiles_003Ed__274 : IAsyncStateMachine
    {
        [Token(Token = "0x400B156")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B157")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B158")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B159")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C4FB")]
        [Address(RVA = "0x9FBC90", Offset = "0x9FA690", VA = "0x1809FBC90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4FB token=0x600C4FB RVA=0x9FBC90");
        }

        [Token(Token = "0x600C4FC")]
        [Address(RVA = "0x9FC110", Offset = "0x9FAB10", VA = "0x1809FC110", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4FC token=0x600C4FC RVA=0x9FC110");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E46")]
    [CompilerGenerated]
    private struct _003CRequestBuildList_003Ed__221 : IAsyncStateMachine
    {
        [Token(Token = "0x400B15A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B15B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B15C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B15D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600C4FD")]
        [Address(RVA = "0x9FC170", Offset = "0x9FAB70", VA = "0x1809FC170", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4FD token=0x600C4FD RVA=0x9FC170");
        }

        [Token(Token = "0x600C4FE")]
        [Address(RVA = "0x9FC5E0", Offset = "0x9FAFE0", VA = "0x1809FC5E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4FE token=0x600C4FE RVA=0x9FC5E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E47")]
    [CompilerGenerated]
    private struct _003CRun_003Ed__227 : IAsyncStateMachine
    {
        [Token(Token = "0x400B15E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B15F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B160")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ProfileStatus profileStatus;

        [Token(Token = "0x400B161")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B162")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool isPet;

        [Token(Token = "0x400B163")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Profile profile;

        [Token(Token = "0x400B164")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private _003C_003Ec__DisplayClass227_0 _003C_003E8__1;

        [Token(Token = "0x400B165")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Profile savageProfile;

        [Token(Token = "0x400B166")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private IDisposable _003C_003E7__wrap1;

        [Token(Token = "0x400B167")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B168")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<StartTutorialInfo> _003C_003Eu__2;

        [Token(Token = "0x400B169")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter<RepeatableQuestsRange[]> _003C_003Eu__3;

        [Token(Token = "0x600C4FF")]
        [Address(RVA = "0x9FC640", Offset = "0x9FB040", VA = "0x1809FC640", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C4FF token=0x600C4FF RVA=0x9FC640");
        }

        [Token(Token = "0x600C500")]
        [Address(RVA = "0x9FEED0", Offset = "0x9FD8D0", VA = "0x1809FEED0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C500 token=0x600C500 RVA=0x9FEED0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E48")]
    [CompilerGenerated]
    private struct _003CRunCharacterSelectionFlow_003Ed__162 : IAsyncStateMachine
    {
        [Token(Token = "0x400B16A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B16B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B16C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool canGoBackToLanguage;

        [Token(Token = "0x400B16D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B16E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CharacterSelectionDataResponse data;

        [Token(Token = "0x400B16F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public bool startupFlow;

        [Token(Token = "0x400B170")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public SeasonalPerksData seasonalPerks;

        [Token(Token = "0x400B171")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ExtensionsSettings expansionsSettings;

        [Token(Token = "0x400B172")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public EGameMode? returnGameMode;

        [Token(Token = "0x400B173")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private CharacterSelectionScreen.CharacterSelectionResult _003Cresult_003E5__2;

        [Token(Token = "0x400B174")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B175")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter<CharacterSelectionScreen.CharacterSelectionResult> _003C_003Eu__2;

        [Token(Token = "0x400B176")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private TaskAwaiter<bool> _003C_003Eu__3;

        [Token(Token = "0x600C501")]
        [Address(RVA = "0x9FEF30", Offset = "0x9FD930", VA = "0x1809FEF30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C501 token=0x600C501 RVA=0x9FEF30");
        }

        [Token(Token = "0x600C502")]
        [Address(RVA = "0x9FFD90", Offset = "0x9FE790", VA = "0x1809FFD90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C502 token=0x600C502 RVA=0x9FFD90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E49")]
    [CompilerGenerated]
    private struct _003CRunDeferredRagfairWarmup_003Ed__236 : IAsyncStateMachine
    {
        [Token(Token = "0x400B177")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B178")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B179")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B17A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C503")]
        [Address(RVA = "0x9FFDF0", Offset = "0x9FE7F0", VA = "0x1809FFDF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C503 token=0x600C503 RVA=0x9FFDF0");
        }

        [Token(Token = "0x600C504")]
        [Address(RVA = "0xA002E0", Offset = "0x9FECE0", VA = "0x180A002E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C504 token=0x600C504 RVA=0xA002E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E4A")]
    [CompilerGenerated]
    private struct _003CRunInitialLobbyFlow_003Ed__150 : IAsyncStateMachine
    {
        [Token(Token = "0x400B17B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B17C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B17D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B17E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CharacterSelectionBootstrapResult _003Cbootstrap_003E5__2;

        [Token(Token = "0x400B17F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private EGameMode? _003CoverriddenGameMode_003E5__3;

        [Token(Token = "0x400B180")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private CharacterSelectionScreen.CharacterSelectionResult _003CinRaidResult_003E5__4;

        [Token(Token = "0x400B181")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B182")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter<CharacterSelectionBootstrapResult> _003C_003Eu__2;

        [Token(Token = "0x400B183")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<bool> _003C_003Eu__3;

        [Token(Token = "0x600C505")]
        [Address(RVA = "0xA00340", Offset = "0x9FED40", VA = "0x180A00340", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C505 token=0x600C505 RVA=0xA00340");
        }

        [Token(Token = "0x600C506")]
        [Address(RVA = "0xA014E0", Offset = "0x9FFEE0", VA = "0x180A014E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C506 token=0x600C506 RVA=0xA014E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E4B")]
    [CompilerGenerated]
    private struct _003CRunPostRaidAssetsUnloadAsync_003Ed__195 : IAsyncStateMachine
    {
        [Token(Token = "0x400B184")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B185")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B186")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B187")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private IDisposable _003C_003E7__wrap1;

        [Token(Token = "0x400B188")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C507")]
        [Address(RVA = "0xA01540", Offset = "0x9FFF40", VA = "0x180A01540", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C507 token=0x600C507 RVA=0xA01540");
        }

        [Token(Token = "0x600C508")]
        [Address(RVA = "0xA01A90", Offset = "0xA00490", VA = "0x180A01A90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C508 token=0x600C508 RVA=0xA01A90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E4C")]
    [CompilerGenerated]
    private struct _003CRunPostRaidMemoryPurgeAsync_003Ed__193 : IAsyncStateMachine
    {
        [Token(Token = "0x400B189")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B18A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B18B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B18C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string profilerPrefix;

        [Token(Token = "0x400B18D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C509")]
        [Address(RVA = "0xA01AF0", Offset = "0xA004F0", VA = "0x180A01AF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C509 token=0x600C509 RVA=0xA01AF0");
        }

        [Token(Token = "0x600C50A")]
        [Address(RVA = "0xA01ED0", Offset = "0xA008D0", VA = "0x180A01ED0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C50A token=0x600C50A RVA=0xA01ED0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E4D")]
    [CompilerGenerated]
    private struct _003CRunPostRaidMemoryPurgeBodyAsync_003Ed__194 : IAsyncStateMachine
    {
        [Token(Token = "0x400B18E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B18F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B190")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string profilerPrefix;

        [Token(Token = "0x400B191")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B192")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IDisposable _003C_003E7__wrap1;

        [Token(Token = "0x400B193")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C50B")]
        [Address(RVA = "0xA01F30", Offset = "0xA00930", VA = "0x180A01F30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C50B token=0x600C50B RVA=0xA01F30");
        }

        [Token(Token = "0x600C50C")]
        [Address(RVA = "0xA026E0", Offset = "0xA010E0", VA = "0x180A026E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C50C token=0x600C50C RVA=0xA026E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E4E")]
    [CompilerGenerated]
    private struct _003CRunPostRaidMenuWarmupAsync_003Ed__191 : IAsyncStateMachine
    {
        [Token(Token = "0x400B194")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B195")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B196")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B197")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C50D")]
        [Address(RVA = "0xA02740", Offset = "0xA01140", VA = "0x180A02740", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C50D token=0x600C50D RVA=0xA02740");
        }

        [Token(Token = "0x600C50E")]
        [Address(RVA = "0xA02A10", Offset = "0xA01410", VA = "0x180A02A10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C50E token=0x600C50E RVA=0xA02A10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E4F")]
    [CompilerGenerated]
    private struct _003CRunPostRaidResourceCleanupAsync_003Ed__192 : IAsyncStateMachine
    {
        [Token(Token = "0x400B198")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B199")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B19A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B19B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C50F")]
        [Address(RVA = "0xA02A70", Offset = "0xA01470", VA = "0x180A02A70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C50F token=0x600C50F RVA=0xA02A70");
        }

        [Token(Token = "0x600C510")]
        [Address(RVA = "0xA02FA0", Offset = "0xA019A0", VA = "0x180A02FA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C510 token=0x600C510 RVA=0xA02FA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E50")]
    [CompilerGenerated]
    private struct _003CRunProfiledFirstBatchNetworkLoad_003Ed__202 : IAsyncStateMachine
    {
        [Token(Token = "0x400B19C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B19D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B19E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B19F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C511")]
        [Address(RVA = "0xA03000", Offset = "0xA01A00", VA = "0x180A03000", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C511 token=0x600C511 RVA=0xA03000");
        }

        [Token(Token = "0x600C512")]
        [Address(RVA = "0xA032D0", Offset = "0xA01CD0", VA = "0x180A032D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C512 token=0x600C512 RVA=0xA032D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E51")]
    [CompilerGenerated]
    private struct _003CRunProfiledSecondBatchNetworkLoad_003Ed__203 : IAsyncStateMachine
    {
        [Token(Token = "0x400B1A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B1A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B1A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B1A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C513")]
        [Address(RVA = "0xA03330", Offset = "0xA01D30", VA = "0x180A03330", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C513 token=0x600C513 RVA=0xA03330");
        }

        [Token(Token = "0x600C514")]
        [Address(RVA = "0xA03600", Offset = "0xA02000", VA = "0x180A03600", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C514 token=0x600C514 RVA=0xA03600");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E52")]
    [CompilerGenerated]
    private struct _003CRunValidateAnticheat_003Ed__235 : IAsyncStateMachine
    {
        [Token(Token = "0x400B1A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B1A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B1A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B1A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private IDisposable _003C_003E7__wrap1;

        [Token(Token = "0x400B1A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C515")]
        [Address(RVA = "0xA03660", Offset = "0xA02060", VA = "0x180A03660", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C515 token=0x600C515 RVA=0xA03660");
        }

        [Token(Token = "0x600C516")]
        [Address(RVA = "0xA03D40", Offset = "0xA02740", VA = "0x180A03D40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C516 token=0x600C516 RVA=0xA03D40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E53")]
    [CompilerGenerated]
    private struct _003CShowCharacterSelectionScreen_003Ed__161 : IAsyncStateMachine
    {
        [Token(Token = "0x400B1A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B1AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<CharacterSelectionScreen.CharacterSelectionResult> _003C_003Et__builder;

        [Token(Token = "0x400B1AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CharacterSelectionDataResponse data;

        [Token(Token = "0x400B1AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool startupFlow;

        [Token(Token = "0x400B1AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string profileId;

        [Token(Token = "0x400B1AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public EGameMode? currentGameMode;

        [Token(Token = "0x400B1AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public SeasonalPerksData seasonalPerks;

        [Token(Token = "0x400B1B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ExtensionsSettings expansionsSettings;

        [Token(Token = "0x400B1B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public bool canGoBack;

        [Token(Token = "0x400B1B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B1B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private CharacterSelectionScreen.CharacterSelectionScreenController _003CscreenController_003E5__2;

        [Token(Token = "0x400B1B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B1B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x400B1B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private SeasonsIntroScreen.SeasonsIntroScreenController _003CintroController_003E5__3;

        [Token(Token = "0x400B1B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private TaskAwaiter<CharacterSelectionScreen.CharacterSelectionResult> _003C_003Eu__3;

        [Token(Token = "0x600C517")]
        [Address(RVA = "0xA03DA0", Offset = "0xA027A0", VA = "0x180A03DA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C517 token=0x600C517 RVA=0xA03DA0");
        }

        [Token(Token = "0x600C518")]
        [Address(RVA = "0xA04C70", Offset = "0xA03670", VA = "0x180A04C70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C518 token=0x600C518 RVA=0xA04C70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E54")]
    [CompilerGenerated]
    private struct _003CShowConfirmMessageScreen_003Ed__260 : IAsyncStateMachine
    {
        [Token(Token = "0x400B1B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B1B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B1BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Result<ExitStatus, TimeSpan, ClientMetrics> result;

        [Token(Token = "0x400B1BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B1BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ProfileStatus profileStatus;

        [Token(Token = "0x400B1BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Profile savageProfile;

        [Token(Token = "0x400B1BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public LocationSettings.Location location;

        [Token(Token = "0x400B1BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public ClientGameWorld gameWorld;

        [Token(Token = "0x400B1C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x400B1C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600C519")]
        [Address(RVA = "0xA04CE0", Offset = "0xA036E0", VA = "0x180A04CE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C519 token=0x600C519 RVA=0xA04CE0");
        }

        [Token(Token = "0x600C51A")]
        [Address(RVA = "0xA053F0", Offset = "0xA03DF0", VA = "0x180A053F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C51A token=0x600C51A RVA=0xA053F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E55")]
    [CompilerGenerated]
    private struct _003CShowLanguageSelection_003Ed__160 : IAsyncStateMachine
    {
        [Token(Token = "0x400B1C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B1C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B1C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B1C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass160_0 _003C_003E8__1;

        [Token(Token = "0x400B1C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private EftWelcomeScreen.EftWelcomeScreenController _003CscreenController_003E5__2;

        [Token(Token = "0x400B1C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private object _003C_003E7__wrap2;

        [Token(Token = "0x400B1C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private int _003C_003E7__wrap3;

        [Token(Token = "0x400B1C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600C51B")]
        [Address(RVA = "0xA05450", Offset = "0xA03E50", VA = "0x180A05450", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C51B token=0x600C51B RVA=0xA05450");
        }

        [Token(Token = "0x600C51C")]
        [Address(RVA = "0xA06130", Offset = "0xA04B30", VA = "0x180A06130", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C51C token=0x600C51C RVA=0xA06130");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E56")]
    [CompilerGenerated]
    private struct _003CShowLanguageSelectionIfNeeded_003Ed__159 : IAsyncStateMachine
    {
        [Token(Token = "0x400B1CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B1CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B1CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CharacterSelectionDataResponse profiles;

        [Token(Token = "0x400B1CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B1CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C51D")]
        [Address(RVA = "0xA06190", Offset = "0xA04B90", VA = "0x180A06190", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C51D token=0x600C51D RVA=0xA06190");
        }

        [Token(Token = "0x600C51E")]
        [Address(RVA = "0xA063A0", Offset = "0xA04DA0", VA = "0x180A063A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C51E token=0x600C51E RVA=0xA063A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E57")]
    [CompilerGenerated]
    private struct _003CShowLegacyLoginDialog_003Ed__130 : IAsyncStateMachine
    {
        [Token(Token = "0x400B1CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B1D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B1D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B1D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x400B1D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Login _003Clogin_003E5__3;

        [Token(Token = "0x400B1D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private EftLoginShowOperation _003Coperation_003E5__4;

        [Token(Token = "0x400B1D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C51F")]
        [Address(RVA = "0xA06400", Offset = "0xA04E00", VA = "0x180A06400", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C51F token=0x600C51F RVA=0xA06400");
        }

        [Token(Token = "0x600C520")]
        [Address(RVA = "0xA06C40", Offset = "0xA05640", VA = "0x180A06C40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C520 token=0x600C520 RVA=0xA06C40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E58")]
    [CompilerGenerated]
    private struct _003CShowLegacyLoginScreen_003Ed__135 : IAsyncStateMachine
    {
        [Token(Token = "0x400B1D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B1D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B1D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B1D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C521")]
        [Address(RVA = "0xA06CA0", Offset = "0xA056A0", VA = "0x180A06CA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C521 token=0x600C521 RVA=0xA06CA0");
        }

        [Token(Token = "0x600C522")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C522 token=0x600C522 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E59")]
    [CompilerGenerated]
    private struct _003CShowProfileLoadingScreen_003Ed__131 : IAsyncStateMachine
    {
        [Token(Token = "0x400B1DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B1DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B1DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600C523")]
        [Address(RVA = "0xA071E0", Offset = "0xA05BE0", VA = "0x180A071E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C523 token=0x600C523 RVA=0xA071E0");
        }

        [Token(Token = "0x600C524")]
        [Address(RVA = "0xA074D0", Offset = "0xA05ED0", VA = "0x180A074D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C524 token=0x600C524 RVA=0xA074D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E5A")]
    [CompilerGenerated]
    private struct _003CShowReconnectMessageScreen_003Ed__259 : IAsyncStateMachine
    {
        [Token(Token = "0x400B1DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B1DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B1DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B1E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ProfileStatus profileStatus;

        [Token(Token = "0x400B1E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ClientGameWorld gameWorld;

        [Token(Token = "0x400B1E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Profile savageProfile;

        [Token(Token = "0x400B1E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x400B1E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Result<ExitStatus, TimeSpan, ClientMetrics> result;

        [Token(Token = "0x400B1E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public LocationSettings.Location location;

        [Token(Token = "0x400B1E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600C525")]
        [Address(RVA = "0xA07530", Offset = "0xA05F30", VA = "0x180A07530", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C525 token=0x600C525 RVA=0xA07530");
        }

        [Token(Token = "0x600C526")]
        [Address(RVA = "0xA07C50", Offset = "0xA06650", VA = "0x180A07C50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C526 token=0x600C526 RVA=0xA07C50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E5B")]
    [CompilerGenerated]
    private struct _003CShowSessionResult_003Ed__276 : IAsyncStateMachine
    {
        [Token(Token = "0x400B1E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B1E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B1E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B1EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile savageProfile;

        [Token(Token = "0x400B1EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string profileId;

        [Token(Token = "0x400B1EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ClientMetrics clientMetrics;

        [Token(Token = "0x400B1ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public LocationSettings.Location location;

        [Token(Token = "0x400B1EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ExitStatus exitStatus;

        [Token(Token = "0x400B1EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private _003C_003Ec__DisplayClass276_0 _003C_003E8__1;

        [Token(Token = "0x400B1F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public TimeSpan exitTime;

        [Token(Token = "0x400B1F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private Profile _003CprofileSavage_003E5__2;

        [Token(Token = "0x400B1F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private Profile _003CtargetProfile_003E5__3;

        [Token(Token = "0x400B1F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap3;

        [Token(Token = "0x400B1F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private SessionResultShowOperation _003CresultOperation_003E5__5;

        [Token(Token = "0x400B1F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B1F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private IDisposable _003C_003E7__wrap5;

        [Token(Token = "0x400B1F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C527")]
        [Address(RVA = "0xA07CB0", Offset = "0xA066B0", VA = "0x180A07CB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C527 token=0x600C527 RVA=0xA07CB0");
        }

        [Token(Token = "0x600C528")]
        [Address(RVA = "0xA095F0", Offset = "0xA07FF0", VA = "0x180A095F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C528 token=0x600C528 RVA=0xA095F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E5C")]
    [CompilerGenerated]
    private struct _003CShowSessionResultOrMainMenu_003Ed__275 : IAsyncStateMachine
    {
        [Token(Token = "0x400B1F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B1F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B1FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B1FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string profileId;

        [Token(Token = "0x400B1FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Profile savageProfile;

        [Token(Token = "0x400B1FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public LocationSettings.Location location;

        [Token(Token = "0x400B1FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ExitStatus exitStatus;

        [Token(Token = "0x400B1FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public TimeSpan exitTime;

        [Token(Token = "0x400B200")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public ClientMetrics clientMetrics;

        [Token(Token = "0x400B201")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C529")]
        [Address(RVA = "0xA09700", Offset = "0xA08100", VA = "0x180A09700", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C529 token=0x600C529 RVA=0xA09700");
        }

        [Token(Token = "0x600C52A")]
        [Address(RVA = "0xA09BD0", Offset = "0xA085D0", VA = "0x180A09BD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C52A token=0x600C52A RVA=0xA09BD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E5D")]
    [CompilerGenerated]
    private struct _003CShowTransitSaveWaitScreen_003Ed__285 : IAsyncStateMachine
    {
        [Token(Token = "0x400B202")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B203")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B204")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B205")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B206")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C52B")]
        [Address(RVA = "0xA09C30", Offset = "0xA08630", VA = "0x180A09C30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C52B token=0x600C52B RVA=0xA09C30");
        }

        [Token(Token = "0x600C52C")]
        [Address(RVA = "0xA0A450", Offset = "0xA08E50", VA = "0x180A0A450", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C52C token=0x600C52C RVA=0xA0A450");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E5E")]
    [CompilerGenerated]
    private struct _003CStartOnlineTransitMatching_003Ed__284 : IAsyncStateMachine
    {
        [Token(Token = "0x400B207")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B208")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B209")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B20A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B20B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C52D")]
        [Address(RVA = "0xA0A4B0", Offset = "0xA08EB0", VA = "0x180A0A4B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C52D token=0x600C52D RVA=0xA0A4B0");
        }

        [Token(Token = "0x600C52E")]
        [Address(RVA = "0xA0BB70", Offset = "0xA0A570", VA = "0x180A0BB70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C52E token=0x600C52E RVA=0xA0BB70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E5F")]
    [CompilerGenerated]
    private struct _003CStartTask_003Ed__108 : IAsyncStateMachine
    {
        [Token(Token = "0x400B20C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B20D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B20E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B20F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C52F")]
        [Address(RVA = "0xA0BBD0", Offset = "0xA0A5D0", VA = "0x180A0BBD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C52F token=0x600C52F RVA=0xA0BBD0");
        }

        [Token(Token = "0x600C530")]
        [Address(RVA = "0xA0C170", Offset = "0xA0AB70", VA = "0x180A0C170", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C530 token=0x600C530 RVA=0xA0C170");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E60")]
    [CompilerGenerated]
    private struct _003CStartTutorial_003Ed__237 : IAsyncStateMachine
    {
        [Token(Token = "0x400B210")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B211")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B212")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B213")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool blockScreen;

        [Token(Token = "0x400B214")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x29")]
        public bool tutorialProfile;

        [Token(Token = "0x400B215")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Profile> _003C_003Eu__1;

        [Token(Token = "0x400B216")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C531")]
        [Address(RVA = "0xA0C1D0", Offset = "0xA0ABD0", VA = "0x180A0C1D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C531 token=0x600C531 RVA=0xA0C1D0");
        }

        [Token(Token = "0x600C532")]
        [Address(RVA = "0xA0C9D0", Offset = "0xA0B3D0", VA = "0x180A0C9D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C532 token=0x600C532 RVA=0xA0C9D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E61")]
    [CompilerGenerated]
    private struct _003CTryReconnectIfTransitDestStarted_003Ed__283 : IAsyncStateMachine
    {
        [Token(Token = "0x400B217")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B218")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400B219")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B21A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private bool _003CisPet_003E5__2;

        [Token(Token = "0x400B21B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x400B21C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B21D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C533")]
        [Address(RVA = "0xA0CA30", Offset = "0xA0B430", VA = "0x180A0CA30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C533 token=0x600C533 RVA=0xA0CA30");
        }

        [Token(Token = "0x600C534")]
        [Address(RVA = "0xA0D250", Offset = "0xA0BC50", VA = "0x180A0D250", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C534 token=0x600C534 RVA=0xA0D250");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E62")]
    [CompilerGenerated]
    private struct _003CTryRecoverAlreadyInMatching_003Ed__243 : IAsyncStateMachine
    {
        [Token(Token = "0x400B21E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B21F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400B220")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Exception exception;

        [Token(Token = "0x400B221")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B222")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private bool _003Crecovered_003E5__2;

        [Token(Token = "0x400B223")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C535")]
        [Address(RVA = "0xA0D2C0", Offset = "0xA0BCC0", VA = "0x180A0D2C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C535 token=0x600C535 RVA=0xA0D2C0");
        }

        [Token(Token = "0x600C536")]
        [Address(RVA = "0xA0DBD0", Offset = "0xA0C5D0", VA = "0x180A0DBD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C536 token=0x600C536 RVA=0xA0DBD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E63")]
    [CompilerGenerated]
    private struct _003CUnloadPostRaidScenesAsync_003Ed__183 : IAsyncStateMachine
    {
        [Token(Token = "0x400B224")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B225")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B226")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private List<Scene>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x400B227")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C537")]
        [Address(RVA = "0xA0DC40", Offset = "0xA0C640", VA = "0x180A0DC40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C537 token=0x600C537 RVA=0xA0DC40");
        }

        [Token(Token = "0x600C538")]
        [Address(RVA = "0xA0E380", Offset = "0xA0CD80", VA = "0x180A0E380", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C538 token=0x600C538 RVA=0xA0E380");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E64")]
    [CompilerGenerated]
    private struct _003CValidateAnticheat_003Ed__116 : IAsyncStateMachine
    {
        [Token(Token = "0x400B228")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B229")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B22A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B22B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private AnticheatValidationOperation _003CanticheatValidationOperation_003E5__2;

        [Token(Token = "0x400B22C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C539")]
        [Address(RVA = "0xA0E3E0", Offset = "0xA0CDE0", VA = "0x180A0E3E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C539 token=0x600C539 RVA=0xA0E3E0");
        }

        [Token(Token = "0x600C53A")]
        [Address(RVA = "0xA0EA90", Offset = "0xA0D490", VA = "0x180A0EA90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C53A token=0x600C53A RVA=0xA0EA90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E65")]
    [CompilerGenerated]
    private struct _003CValidateEnvironmentUI_003Ed__211 : IAsyncStateMachine
    {
        [Token(Token = "0x400B22D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B22E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B22F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B230")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private SettingsManager.SettingsWithController<GameSettingsGroup, GameSettingsController> _003CgameSettings_003E5__2;

        [Token(Token = "0x400B231")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Profile _003Cprofile_003E5__3;

        [Token(Token = "0x400B232")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B233")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C53B")]
        [Address(RVA = "0xA0EAF0", Offset = "0xA0D4F0", VA = "0x180A0EAF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C53B token=0x600C53B RVA=0xA0EAF0");
        }

        [Token(Token = "0x600C53C")]
        [Address(RVA = "0xA0F600", Offset = "0xA0E000", VA = "0x180A0F600", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C53C token=0x600C53C RVA=0xA0F600");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E66")]
    [CompilerGenerated]
    private struct _003CWaitForProfileStatus_003Ed__225 : IAsyncStateMachine
    {
        [Token(Token = "0x400B234")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B235")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B236")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B237")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EProfileStatus status;

        [Token(Token = "0x400B238")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public bool isPet;

        [Token(Token = "0x400B239")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int interval;

        [Token(Token = "0x400B23A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public int maxAttempts;

        [Token(Token = "0x400B23B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int _003Cattempts_003E5__2;

        [Token(Token = "0x400B23C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B23D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C53D")]
        [Address(RVA = "0xA0F660", Offset = "0xA0E060", VA = "0x180A0F660", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C53D token=0x600C53D RVA=0xA0F660");
        }

        [Token(Token = "0x600C53E")]
        [Address(RVA = "0xA0FCF0", Offset = "0xA0E6F0", VA = "0x180A0FCF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C53E token=0x600C53E RVA=0xA0FCF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E67")]
    [CompilerGenerated]
    private struct _003CWaitLeaving_003Ed__224 : IAsyncStateMachine
    {
        [Token(Token = "0x400B23E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B23F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B240")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TarkovApplication _003C_003E4__this;

        [Token(Token = "0x400B241")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool isMatching;

        [Token(Token = "0x400B242")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass224_0 _003C_003E8__1;

        [Token(Token = "0x400B243")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass224_1 _003C_003E8__2;

        [Token(Token = "0x400B244")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private int _003Ctimeout_003E5__2;

        [Token(Token = "0x400B245")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        private float _003Ctime_003E5__3;

        [Token(Token = "0x400B246")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C53F")]
        [Address(RVA = "0xA0FD50", Offset = "0xA0E750", VA = "0x180A0FD50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C53F token=0x600C53F RVA=0xA0FD50");
        }

        [Token(Token = "0x600C540")]
        [Address(RVA = "0xA10400", Offset = "0xA0EE00", VA = "0x180A10400", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C540 token=0x600C540 RVA=0xA10400");
        }
    }

    [Token(Token = "0x400AD3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private SplashScreenPanel _splashScreenPanel;

    [Token(Token = "0x400AD3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Camera _temporaryCamera;

    [Token(Token = "0x400AD40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    [HideInInspector]
    private GameDateTime _localGameDateTime;

    [Token(Token = "0x400AD41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [Header("Locations debug settings")]
    public bool UnlockAndShowAllLocations;

    [Token(Token = "0x400AD42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD1")]
    [SerializeField]
    private bool _customRaidSettings;

    [Token(Token = "0x400AD43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private RaidSettings _raidSettings;

    [Token(Token = "0x400AD44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    public FastGameInfo FastGameInfo_EXPERIMENTAL;

    [Token(Token = "0x400AD45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly WaitForSeconds _waitFor1Second;

    [Token(Token = "0x400AD46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private Coroutine _afkTimeoutCoroutine;

    [Token(Token = "0x400AD47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private string _cachedPhpSessionId;

    [Token(Token = "0x400AD48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private bool _startTutorial;

    [Token(Token = "0x400AD49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private MatchmakerOperation _localMatchmakerOperation;

    [Token(Token = "0x400AD4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private MatchmakerTimeHasCome.TransitTimeHasComeScreenController _transitTimeHasComeScreenController;

    [Token(Token = "0x400AD4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private bool _transitMatchingInFlight;

    [Token(Token = "0x400AD4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x111")]
    private bool _transitMatchingRecoveryInProgress;

    [Token(Token = "0x400AD4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private LocalRaidSettings _localRaidSettings;

    [Token(Token = "0x400AD4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private HideoutRepresentation _hideout;

    [Token(Token = "0x400AD4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private UIInputRoot _uiInputRoot;

    [Token(Token = "0x400AD50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private EmptyInputNode _screensNode;

    [Token(Token = "0x400AD51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private MainMenuShowOperation _menuOperation;

    [Token(Token = "0x400AD52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private ConnectionRecovery _connectionRecovery;

    [Token(Token = "0x400AD53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private IDisposable _profileRecoveryRegistration;

    [Token(Token = "0x400AD54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private CancellationTokenSource _raidPreparationCancellation;

    [Token(Token = "0x400AD55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private TaskCompletionSource _raidPreparationCompletion;

    [Token(Token = "0x400AD56")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private SettingsScreenResolver _settingsScreenResolver;

    [Token(Token = "0x400AD57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private string _messageOnLoadMenu;

    [Token(Token = "0x400AD58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private bool _isFirstTimeApplicationLoad;

    [Token(Token = "0x400AD59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x171")]
    private bool _suppressNextPrepareDataForcedGc;

    [Token(Token = "0x400AD5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private Task _menuFirstBatchPrefetchTask;

    [Token(Token = "0x400AD5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private ItemTemplatesDataLoader _prefetchedItemsLoader;

    [Token(Token = "0x400AD5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private CustomizationDataLoader _prefetchedCustomizationLoader;

    [Token(Token = "0x400AD5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private GlobalsDataLoader _prefetchedGlobalsLoader;

    [Token(Token = "0x400AD5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private Task _menuSecondBatchPrefetchTask;

    [Token(Token = "0x400AD5F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private QuestsDataLoader _prefetchedQuestsLoader;

    [Token(Token = "0x400AD60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private AchievementDataLoader _prefetchedAchievementsLoader;

    [Token(Token = "0x400AD61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private ChatsDataLoader _prefetchedChatsLoader;

    [Token(Token = "0x400AD62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private GameDateTime _prefetchedGameDateTime;

    [Token(Token = "0x400AD63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private CancellationTokenSource _menuSecondBatchCancellation;

    [Token(Token = "0x400AD64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    private Task _postRaidMenuWarmupTask;

    [Token(Token = "0x400AD65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private Task _postRaidResourceCleanupTask;

    [Token(Token = "0x400AD66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private Task<StartTutorialInfo> _prefetchedTutorialInfoTask;

    [Token(Token = "0x400AD67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private Task<RepeatableQuestsRange[]> _prefetchedDailyQuestsTask;

    [Token(Token = "0x400AD68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    private bool _postRaidUnloadGameCompleted;

    [Token(Token = "0x400AD69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    private Task _postRaidMemoryPurgeTask;

    [Token(Token = "0x400AD6A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    private bool _deferredRagfairSetupPending;

    [Token(Token = "0x400AD6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    private PendingCharacterSelection _pendingCharacterSelection;

    [Token(Token = "0x400AD6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    private bool _characterSelectionFromMenuBusy;

    [Token(Token = "0x400AD6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x209")]
    private bool _characterSelectionReloadPending;

    [Token(Token = "0x400AD6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    private CharacterSelectionScreen.CharacterSelectionScreenController _characterSelectionController;

    [Token(Token = "0x400AD6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    private CancellationTokenSource _menuLoadCts;

    [Token(Token = "0x400AD70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    private Task _menuUiLoadTask;

    [Token(Token = "0x400AD71")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    [CompilerGenerated]
    private int CurrentRaidNum__BackingField;

    [Token(Token = "0x400AD72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x22C")]
    [CompilerGenerated]
    private int CurrentTotalRaidNum__BackingField;

    [Token(Token = "0x400AD73")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    [CompilerGenerated]
    private HideoutController HideoutControllerAccess__BackingField;

    [Token(Token = "0x400AD74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    [CompilerGenerated]
    private NarrateController NarrateControllerAccess__BackingField;

    [Token(Token = "0x400AD75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    private TransitionStatus _transitionStatus;

    [Token(Token = "0x400AD76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    [CompilerGenerated]
    private int TransitHopPlayersCount__BackingField;

    [Token(Token = "0x400AD77")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    [CompilerGenerated]
    private Action m_AfterApplicationLoaded;

    [Token(Token = "0x400AD78")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    private readonly CompositeDisposable _unsubscriber;

    [Token(Token = "0x400AD79")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x278")]
    [CompilerGenerated]
    private bool GameOverSaveStatusReceived__BackingField;

    [Token(Token = "0x400AD7A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x280")]
    [CompilerGenerated]
    private RpcGameOverSaveStatusMessage GameOverSaveStatusMessage__BackingField;

    [Token(Token = "0x400AD7B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x288")]
    [CompilerGenerated]
    private bool GameOverSaveStatusFailed__BackingField;

    [Token(Token = "0x400AD7C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x290")]
    [CompilerGenerated]
    private Action<RpcGameOverSaveStatusMessage> m_GameOverSaveStatusApplied;

    [Token(Token = "0x400AD7D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x298")]
    private HandbookDataLoader _handbookLoader;

    [Token(Token = "0x400AD7E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A0")]
    private HideoutDataLoader _hideoutLoader;

    [Token(Token = "0x400AD7F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A8")]
    private ProfileDataLoader _profileLoader;

    [Token(Token = "0x17001CE6")]
    public RaidSettings CurrentRaidSettings
    {
        [Token(Token = "0x600C244")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        get
        {
            // Reimplemented token=0x0600C244 nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._raidSettings;
        }
    }

    [Token(Token = "0x17001CE7")]
    public int CurrentRaidNum
    {
        [Token(Token = "0x600C245")]
        [Address(RVA = "0x987330", Offset = "0x985D30", VA = "0x180987330", Slot = "20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C245 nativeRVA=0x987330.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentRaidNum__BackingField;
        }
        [Token(Token = "0x600C246")]
        [Address(RVA = "0x987340", Offset = "0x985D40", VA = "0x180987340")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600C246 nativeRVA=0x987340.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentRaidNum__BackingField = value;
        }
    }

    [Token(Token = "0x17001CE8")]
    public int CurrentTotalRaidNum
    {
        [Token(Token = "0x600C247")]
        [Address(RVA = "0x987350", Offset = "0x985D50", VA = "0x180987350", Slot = "21")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C247 nativeRVA=0x987350.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentTotalRaidNum__BackingField;
        }
        [Token(Token = "0x600C248")]
        [Address(RVA = "0x987360", Offset = "0x985D60", VA = "0x180987360")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600C248 nativeRVA=0x987360.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentTotalRaidNum__BackingField = value;
        }
    }

    [Token(Token = "0x17001CE9")]
    public HideoutController HideoutControllerAccess
    {
        [Token(Token = "0x600C249")]
        [Address(RVA = "0x80A150", Offset = "0x808B50", VA = "0x18080A150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C249 nativeRVA=0x80A150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HideoutControllerAccess__BackingField;
        }
        [Token(Token = "0x600C24A")]
        [Address(RVA = "0x80A160", Offset = "0x808B60", VA = "0x18080A160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C24A token=0x600C24A RVA=0x80A160"); }
    }

    [Token(Token = "0x17001CEA")]
    public NarrateController NarrateControllerAccess
    {
        [Token(Token = "0x600C24B")]
        [Address(RVA = "0x80A1C0", Offset = "0x808BC0", VA = "0x18080A1C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C24B nativeRVA=0x80A1C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NarrateControllerAccess__BackingField;
        }
        [Token(Token = "0x600C24C")]
        [Address(RVA = "0x80A1D0", Offset = "0x808BD0", VA = "0x18080A1D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C24C token=0x600C24C RVA=0x80A1D0"); }
    }

    [Token(Token = "0x17001CEB")]
    public TransitionStatus TransitionStatus
    {
        [Token(Token = "0x600C24D")]
        [Address(RVA = "0x987370", Offset = "0x985D70", VA = "0x180987370")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C24D token=0x600C24D RVA=0x987370"); }
        [Token(Token = "0x600C24E")]
        [Address(RVA = "0x987390", Offset = "0x985D90", VA = "0x180987390")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C24E token=0x600C24E RVA=0x987390"); }
    }

    [Token(Token = "0x17001CEC")]
    public int TransitHopPlayersCount
    {
        [Token(Token = "0x600C24F")]
        [Address(RVA = "0x987410", Offset = "0x985E10", VA = "0x180987410")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C24F nativeRVA=0x987410.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TransitHopPlayersCount__BackingField;
        }
        [Token(Token = "0x600C250")]
        [Address(RVA = "0x987420", Offset = "0x985E20", VA = "0x180987420")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600C250 nativeRVA=0x987420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TransitHopPlayersCount__BackingField = value;
        }
    }

    [Token(Token = "0x17001CED")]
    public bool GameOverSaveStatusReceived
    {
        [Token(Token = "0x600C253")]
        [Address(RVA = "0x987630", Offset = "0x986030", VA = "0x180987630")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C253 nativeRVA=0x987630.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameOverSaveStatusReceived__BackingField;
        }
        [Token(Token = "0x600C254")]
        [Address(RVA = "0x987640", Offset = "0x986040", VA = "0x180987640")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600C254 nativeRVA=0x987640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GameOverSaveStatusReceived__BackingField = value;
        }
    }

    [Token(Token = "0x17001CEE")]
    public RpcGameOverSaveStatusMessage GameOverSaveStatusMessage
    {
        [Token(Token = "0x600C255")]
        [Address(RVA = "0x80A5B0", Offset = "0x808FB0", VA = "0x18080A5B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C255 nativeRVA=0x80A5B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameOverSaveStatusMessage__BackingField;
        }
        [Token(Token = "0x600C256")]
        [Address(RVA = "0x80A5C0", Offset = "0x808FC0", VA = "0x18080A5C0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C256 token=0x600C256 RVA=0x80A5C0"); }
    }

    [Token(Token = "0x17001CEF")]
    public bool GameOverSaveStatusFailed
    {
        [Token(Token = "0x600C257")]
        [Address(RVA = "0x987650", Offset = "0x986050", VA = "0x180987650")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C257 nativeRVA=0x987650.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameOverSaveStatusFailed__BackingField;
        }
        [Token(Token = "0x600C258")]
        [Address(RVA = "0x987660", Offset = "0x986060", VA = "0x180987660")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600C258 nativeRVA=0x987660.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GameOverSaveStatusFailed__BackingField = value;
        }
    }

    [Token(Token = "0x17001CF0")]
    private bool ShouldReloadCharacterSelection
    {
        [Token(Token = "0x600C25B")]
        [Address(RVA = "0x9878B0", Offset = "0x9862B0", VA = "0x1809878B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C25B token=0x600C25B RVA=0x9878B0"); }
    }

    [Token(Token = "0x17001CF1")]
    private MatchmakerPlayersController Matchmaker
    {
        [Token(Token = "0x600C25C")]
        [Address(RVA = "0x9878D0", Offset = "0x9862D0", VA = "0x1809878D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C25C token=0x600C25C RVA=0x9878D0"); }
    }

    [Token(Token = "0x17001CF2")]
    private MatchmakerOperation MatchmakerOperation
    {
        [Token(Token = "0x600C25D")]
        [Address(RVA = "0x987900", Offset = "0x986300", VA = "0x180987900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C25D token=0x600C25D RVA=0x987900"); }
    }

    [Token(Token = "0x17001CF3")]
    public bool IsInMatchmakerGroup
    {
        [Token(Token = "0x600C308")]
        [Address(RVA = "0x99E5D0", Offset = "0x99CFD0", VA = "0x18099E5D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C308 token=0x600C308 RVA=0x99E5D0"); }
    }

    [Token(Token = "0x14000246")]
    public event Action AfterApplicationLoaded
    {
        [Token(Token = "0x600C251")]
        [Address(RVA = "0x987430", Offset = "0x985E30", VA = "0x180987430")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C251 token=0x600C251 RVA=0x987430"); }
        [Token(Token = "0x600C252")]
        [Address(RVA = "0x987530", Offset = "0x985F30", VA = "0x180987530")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C252 token=0x600C252 RVA=0x987530"); }
    }

    [Token(Token = "0x14000247")]
    public event Action<RpcGameOverSaveStatusMessage> GameOverSaveStatusApplied
    {
        [Token(Token = "0x600C259")]
        [Address(RVA = "0x987670", Offset = "0x986070", VA = "0x180987670")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C259 token=0x600C259 RVA=0x987670"); }
        [Token(Token = "0x600C25A")]
        [Address(RVA = "0x987790", Offset = "0x986190", VA = "0x180987790")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C25A token=0x600C25A RVA=0x987790"); }
    }

    [Token(Token = "0x600C25E")]
    [Address(RVA = "0x987C10", Offset = "0x986610", VA = "0x180987C10")]
    private void DiscardLocalMatchmaker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C25E token=0x600C25E RVA=0x987C10");
    }

    [Token(Token = "0x600C25F")]
    [Address(RVA = "0x987C90", Offset = "0x986690", VA = "0x180987C90", Slot = "15")]
    protected override bool ConfigureApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C25F token=0x600C25F RVA=0x987C90");
    }

    [Token(Token = "0x600C260")]
    [Address(RVA = "0x987EA0", Offset = "0x9868A0", VA = "0x180987EA0", Slot = "11")]
    [AsyncStateMachine(typeof(_003CStartTask_003Ed__108))]
    protected override Task StartTask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C260 token=0x600C260 RVA=0x987EA0");
    }

    [Token(Token = "0x600C261")]
    [Address(RVA = "0x988050", Offset = "0x986A50", VA = "0x180988050")]
    public void SendClientLoadTimeMetric(int onlineAffiliation, int metricsType, int metricsValue, string locationName, bool isPMC)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C261 token=0x600C261 RVA=0x988050");
    }

    [Token(Token = "0x600C262")]
    [Address(RVA = "0x988130", Offset = "0x986B30", VA = "0x180988130", Slot = "10")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C262 token=0x600C262 RVA=0x988130");
    }

    [Token(Token = "0x600C263")]
    [Address(RVA = "0x9882A0", Offset = "0x986CA0", VA = "0x1809882A0", Slot = "13")]
    protected override void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C263 token=0x600C263 RVA=0x9882A0");
    }

    [Token(Token = "0x600C264")]
    [Address(RVA = "0x988360", Offset = "0x986D60", VA = "0x180988360", Slot = "14")]
    protected override void DestroyApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C264 token=0x600C264 RVA=0x988360");
    }

    [Token(Token = "0x600C265")]
    [Address(RVA = "0x988420", Offset = "0x986E20", VA = "0x180988420", Slot = "17")]
    [AsyncStateMachine(typeof(_003CLoadLoginScenes_003Ed__113))]
    protected override Task LoadLoginScenes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C265 token=0x600C265 RVA=0x988420");
    }

    [Token(Token = "0x600C266")]
    [Address(RVA = "0x9885D0", Offset = "0x986FD0", VA = "0x1809885D0", Slot = "16")]
    protected override Task BundleCheck(string bundlePath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C266 token=0x600C266 RVA=0x9885D0");
    }

    [Token(Token = "0x600C267")]
    [Address(RVA = "0x988620", Offset = "0x987020", VA = "0x180988620")]
    [AsyncStateMachine(typeof(_003CInternalStartGame_003Ed__115))]
    public Task InternalStartGame(string gameMap, bool isLocalGame, bool isBotEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C267 token=0x600C267 RVA=0x988620");
    }

    [Token(Token = "0x600C268")]
    [Address(RVA = "0x988860", Offset = "0x987260", VA = "0x180988860")]
    [AsyncStateMachine(typeof(_003CValidateAnticheat_003Ed__116))]
    private Task ValidateAnticheat()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C268 token=0x600C268 RVA=0x988860");
    }

    [Token(Token = "0x600C269")]
    [Address(RVA = "0x988A10", Offset = "0x987410", VA = "0x180988A10", Slot = "12")]
    protected override void Init(IAssetsManager assetsManager, InputTree inputTree)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C269 token=0x600C269 RVA=0x988A10");
    }

    [Token(Token = "0x600C26A")]
    [Address(RVA = "0x988D00", Offset = "0x987700", VA = "0x180988D00")]
    private void OpenChatPanel(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C26A token=0x600C26A RVA=0x988D00");
    }

    [Token(Token = "0x600C26B")]
    [Address(RVA = "0x988D30", Offset = "0x987730", VA = "0x180988D30")]
    public void ShowFinalStatistics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C26B token=0x600C26B RVA=0x988D30");
    }

    [Token(Token = "0x600C26C")]
    [Address(RVA = "0x988D60", Offset = "0x987760", VA = "0x180988D60")]
    public void ShowMenuScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C26C token=0x600C26C RVA=0x988D60");
    }

    [Token(Token = "0x600C26D")]
    [Address(RVA = "0x988D90", Offset = "0x987790", VA = "0x180988D90")]
    [AsyncStateMachine(typeof(_003CRecreateBackend_003Ed__121))]
    public Task RecreateBackend(EGameMode gameMode, bool force = false, bool showLoadingScreen = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C26D token=0x600C26D RVA=0x988D90");
    }

    [Token(Token = "0x600C26E")]
    [Address(RVA = "0x988F70", Offset = "0x987970", VA = "0x180988F70")]
    [AsyncStateMachine(typeof(_003CRecreateBackendWithResult_003Ed__122))]
    private Task<EPrepareGameResult> RecreateBackendWithResult(EGameMode gameMode, bool force = false, bool showLoadingScreen = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C26E token=0x600C26E RVA=0x988F70");
    }

    [Token(Token = "0x600C26F")]
    [Address(RVA = "0x989130", Offset = "0x987B30", VA = "0x180989130")]
    [AsyncStateMachine(typeof(_003CRecreateCurrentBackend_003Ed__123))]
    public Task RecreateCurrentBackend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C26F token=0x600C26F RVA=0x989130");
    }

    [Token(Token = "0x600C270")]
    [Address(RVA = "0x9892E0", Offset = "0x987CE0", VA = "0x1809892E0")]
    [AsyncStateMachine(typeof(_003CRecreateCurrentBackendWithResult_003Ed__124))]
    private Task<EPrepareGameResult> RecreateCurrentBackendWithResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C270 token=0x600C270 RVA=0x9892E0");
    }

    [Token(Token = "0x600C271")]
    [Address(RVA = "0x989480", Offset = "0x987E80", VA = "0x180989480", Slot = "18")]
    [AsyncStateMachine(typeof(_003CCreateBackend_003Ed__125))]
    protected override Task CreateBackend(EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C271 token=0x600C271 RVA=0x989480");
    }

    [Token(Token = "0x600C272")]
    [Address(RVA = "0x989650", Offset = "0x988050", VA = "0x180989650", Slot = "19")]
    protected override Task LoadMainMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C272 token=0x600C272 RVA=0x989650");
    }

    [Token(Token = "0x600C273")]
    [Address(RVA = "0x989660", Offset = "0x988060", VA = "0x180989660")]
    private IClientBackEnd<IEftSession> CreateBackendInstance(bool developMode, string sessionId, EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C273 token=0x600C273 RVA=0x989660");
    }

    [Token(Token = "0x600C274")]
    [Address(RVA = "0x989950", Offset = "0x988350", VA = "0x180989950")]
    [AsyncStateMachine(typeof(_003CLoadAvailableLanguages_003Ed__128))]
    private Task LoadAvailableLanguages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C274 token=0x600C274 RVA=0x989950");
    }

    [Token(Token = "0x600C275")]
    [Address(RVA = "0x989B00", Offset = "0x988500", VA = "0x180989B00")]
    private Task LegacyLogin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C275 token=0x600C275 RVA=0x989B00");
    }

    [Token(Token = "0x600C276")]
    [Address(RVA = "0x989B60", Offset = "0x988560", VA = "0x180989B60")]
    [AsyncStateMachine(typeof(_003CShowLegacyLoginDialog_003Ed__130))]
    private Task ShowLegacyLoginDialog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C276 token=0x600C276 RVA=0x989B60");
    }

    [Token(Token = "0x600C277")]
    [Address(RVA = "0x989D20", Offset = "0x988720", VA = "0x180989D20")]
    [AsyncStateMachine(typeof(_003CShowProfileLoadingScreen_003Ed__131))]
    private Task ShowProfileLoadingScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C277 token=0x600C277 RVA=0x989D20");
    }

    [Token(Token = "0x600C278")]
    [Address(RVA = "0x989E60", Offset = "0x988860", VA = "0x180989E60")]
    private void ShowCriticalBackendErrorDialog(BackendWithCodeException exception, [Optional] string customTitle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C278 token=0x600C278 RVA=0x989E60");
    }

    [Token(Token = "0x600C279")]
    [Address(RVA = "0x98A090", Offset = "0x988A90", VA = "0x18098A090")]
    [AsyncStateMachine(typeof(_003CLogout_003Ed__133))]
    private Task Logout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C279 token=0x600C279 RVA=0x98A090");
    }

    [Token(Token = "0x600C27A")]
    [Address(RVA = "0x98A240", Offset = "0x988C40", VA = "0x18098A240")]
    [AsyncStateMachine(typeof(_003COnLogoutDone_003Ed__134))]
    private Task OnLogoutDone(Task unloadNarrateTask, Task unloadHideoutTask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C27A token=0x600C27A RVA=0x98A240");
    }

    [Token(Token = "0x600C27B")]
    [Address(RVA = "0x98A4C0", Offset = "0x988EC0", VA = "0x18098A4C0")]
    [AsyncStateMachine(typeof(_003CShowLegacyLoginScreen_003Ed__135))]
    private void ShowLegacyLoginScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C27B token=0x600C27B RVA=0x98A4C0");
    }

    [Token(Token = "0x600C27C")]
    [Address(RVA = "0x98A680", Offset = "0x989080", VA = "0x18098A680")]
    [AsyncStateMachine(typeof(_003CMainMenuLoad_003Ed__136))]
    private Task MainMenuLoad()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C27C token=0x600C27C RVA=0x98A680");
    }

    [Token(Token = "0x600C27D")]
    [Address(RVA = "0x98A830", Offset = "0x989230", VA = "0x18098A830")]
    [AsyncStateMachine(typeof(_003CInitPreloaderUI_003Ed__137))]
    private Task InitPreloaderUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C27D token=0x600C27D RVA=0x98A830");
    }

    [Token(Token = "0x600C27E")]
    [Address(RVA = "0x98A9E0", Offset = "0x9893E0", VA = "0x18098A9E0")]
    [AsyncStateMachine(typeof(_003CEnsureNotificationManagerAsync_003Ed__138))]
    private Task EnsureNotificationManagerAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C27E token=0x600C27E RVA=0x98A9E0");
    }

    [Token(Token = "0x600C27F")]
    [Address(RVA = "0x98AB90", Offset = "0x989590", VA = "0x18098AB90")]
    private void DestroyNotificationManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C27F token=0x600C27F RVA=0x98AB90");
    }

    [Token(Token = "0x600C280")]
    [Address(RVA = "0x98AD80", Offset = "0x989780", VA = "0x18098AD80")]
    private void NotificationReceivedHandler(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C280 token=0x600C280 RVA=0x98AD80");
    }

    [Token(Token = "0x600C281")]
    [Address(RVA = "0x98B380", Offset = "0x989D80", VA = "0x18098B380")]
    private void HandleExpansionsNotification(NotificationExpansions expansionsNotification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C281 token=0x600C281 RVA=0x98B380");
    }

    [Token(Token = "0x600C282")]
    [Address(RVA = "0x98B440", Offset = "0x989E40", VA = "0x18098B440")]
    [AsyncStateMachine(typeof(_003CHandleExpansionsNotificationAsync_003Ed__142))]
    private Task HandleExpansionsNotificationAsync(NotificationExpansions expansionsNotification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C282 token=0x600C282 RVA=0x98B440");
    }

    [Token(Token = "0x600C283")]
    [Address(RVA = "0x98B650", Offset = "0x98A050", VA = "0x18098B650")]
    private void ShowExpansionsConfirmationPopup(string message, string caption, bool fullReload)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C283 token=0x600C283 RVA=0x98B650");
    }

    [Token(Token = "0x600C284")]
    [Address(RVA = "0x98B900", Offset = "0x98A300", VA = "0x18098B900")]
    private Task ReloadAfterShopPurchase(bool fullReload)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C284 token=0x600C284 RVA=0x98B900");
    }

    [Token(Token = "0x600C285")]
    [Address(RVA = "0x98BBE0", Offset = "0x98A5E0", VA = "0x18098BBE0")]
    [AsyncStateMachine(typeof(_003CReloadCharacterSelection_003Ed__145))]
    private Task ReloadCharacterSelection(bool fullReload)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C285 token=0x600C285 RVA=0x98BBE0");
    }

    [Token(Token = "0x600C286")]
    [Address(RVA = "0x98BDB0", Offset = "0x98A7B0", VA = "0x18098BDB0")]
    [AsyncStateMachine(typeof(_003CReloadCharacterSelectionSession_003Ed__146))]
    private Task ReloadCharacterSelectionSession(CharacterSelectionScreen.CharacterSelectionScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C286 token=0x600C286 RVA=0x98BDB0");
    }

    [Token(Token = "0x600C287")]
    [Address(RVA = "0x98BFC0", Offset = "0x98A9C0", VA = "0x18098BFC0")]
    [AsyncStateMachine(typeof(_003COpenCharacterSelectionFromMenu_003Ed__147))]
    public Task OpenCharacterSelectionFromMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C287 token=0x600C287 RVA=0x98BFC0");
    }

    [Token(Token = "0x600C288")]
    [Address(RVA = "0x98C1A0", Offset = "0x98ABA0", VA = "0x18098C1A0")]
    private void OnOnCharacterSelect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C288 token=0x600C288 RVA=0x98C1A0");
    }

    [Token(Token = "0x600C289")]
    [Address(RVA = "0x98C410", Offset = "0x98AE10", VA = "0x18098C410")]
    private void UnsubscribeMenuOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C289 token=0x600C289 RVA=0x98C410");
    }

    [Token(Token = "0x600C28A")]
    [Address(RVA = "0x98C5D0", Offset = "0x98AFD0", VA = "0x18098C5D0")]
    [AsyncStateMachine(typeof(_003CRunInitialLobbyFlow_003Ed__150))]
    private Task RunInitialLobbyFlow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C28A token=0x600C28A RVA=0x98C5D0");
    }

    [Token(Token = "0x600C28B")]
    [Address(RVA = "0x98C7A0", Offset = "0x98B1A0", VA = "0x18098C7A0")]
    private void BindConnectionRecovery(IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C28B token=0x600C28B RVA=0x98C7A0");
    }

    [Token(Token = "0x600C28C")]
    [Address(RVA = "0x98C880", Offset = "0x98B280", VA = "0x18098C880")]
    private void DisposeConnectionRecovery()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C28C token=0x600C28C RVA=0x98C880");
    }

    [Token(Token = "0x600C28D")]
    [Address(RVA = "0x98C9F0", Offset = "0x98B3F0", VA = "0x18098C9F0")]
    [AsyncStateMachine(typeof(_003CEnsureCharacterSelectionSessionAlive_003Ed__153))]
    private Task EnsureCharacterSelectionSessionAlive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C28D token=0x600C28D RVA=0x98C9F0");
    }

    [Token(Token = "0x600C28E")]
    [Address(RVA = "0x98CBA0", Offset = "0x98B5A0", VA = "0x18098CBA0")]
    [AsyncStateMachine(typeof(_003CLoadCharacterSelectionBootstrap_003Ed__155))]
    private Task<CharacterSelectionBootstrapResult> LoadCharacterSelectionBootstrap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C28E token=0x600C28E RVA=0x98CBA0");
    }

    [Token(Token = "0x600C28F")]
    [Address(RVA = "0x98CD50", Offset = "0x98B750", VA = "0x18098CD50")]
    [AsyncStateMachine(typeof(_003CLoadCharacterSelectionData_003Ed__156))]
    private Task<CharacterSelectionDataResponse> LoadCharacterSelectionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C28F token=0x600C28F RVA=0x98CD50");
    }

    [Token(Token = "0x600C290")]
    [Address(RVA = "0x98CED0", Offset = "0x98B8D0", VA = "0x18098CED0")]
    [AsyncStateMachine(typeof(_003CLoadCharacterSelectionExpansionsSettings_003Ed__157))]
    private Task<ExtensionsSettings> LoadCharacterSelectionExpansionsSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C290 token=0x600C290 RVA=0x98CED0");
    }

    [Token(Token = "0x600C291")]
    [Address(RVA = "0x98D050", Offset = "0x98BA50", VA = "0x18098D050")]
    private static bool TryCreateInRaidCharacterSelection(
        CharacterSelectionDataResponse data,
        out CharacterSelectionScreen.CharacterSelectionResult result
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C291 token=0x600C291 RVA=0x98D050");
    }

    [Token(Token = "0x600C292")]
    [Address(RVA = "0x98D180", Offset = "0x98BB80", VA = "0x18098D180")]
    [AsyncStateMachine(typeof(_003CShowLanguageSelectionIfNeeded_003Ed__159))]
    private Task ShowLanguageSelectionIfNeeded(CharacterSelectionDataResponse profiles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C292 token=0x600C292 RVA=0x98D180");
    }

    [Token(Token = "0x600C293")]
    [Address(RVA = "0x98D380", Offset = "0x98BD80", VA = "0x18098D380")]
    [AsyncStateMachine(typeof(_003CShowLanguageSelection_003Ed__160))]
    private Task ShowLanguageSelection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C293 token=0x600C293 RVA=0x98D380");
    }

    [Token(Token = "0x600C294")]
    [Address(RVA = "0x98D540", Offset = "0x98BF40", VA = "0x18098D540")]
    [AsyncStateMachine(typeof(_003CShowCharacterSelectionScreen_003Ed__161))]
    private Task<CharacterSelectionScreen.CharacterSelectionResult> ShowCharacterSelectionScreen(
        CharacterSelectionDataResponse data,
        bool startupFlow,
        [Optional] string profileId,
        [Optional] EGameMode? currentGameMode,
        [Optional] SeasonalPerksData seasonalPerks,
        [Optional] ExtensionsSettings expansionsSettings,
        bool canGoBack = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C294 token=0x600C294 RVA=0x98D540");
    }

    [Token(Token = "0x600C295")]
    [Address(RVA = "0x98D860", Offset = "0x98C260", VA = "0x18098D860")]
    [AsyncStateMachine(typeof(_003CRunCharacterSelectionFlow_003Ed__162))]
    private Task RunCharacterSelectionFlow(
        CharacterSelectionDataResponse data,
        bool startupFlow,
        SeasonalPerksData seasonalPerks,
        ExtensionsSettings expansionsSettings,
        [Optional] EGameMode? returnGameMode,
        bool canGoBackToLanguage = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C295 token=0x600C295 RVA=0x98D860");
    }

    [Token(Token = "0x600C296")]
    [Address(RVA = "0x98DB50", Offset = "0x98C550", VA = "0x18098DB50")]
    [AsyncStateMachine(typeof(_003CExecuteCharacterSelection_003Ed__163))]
    private Task<bool> ExecuteCharacterSelection(CharacterSelectionScreen.CharacterSelectionResult result, bool startupFlow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C296 token=0x600C296 RVA=0x98DB50");
    }

    [Token(Token = "0x600C297")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
    private EGameMode? GetStartupGameModeOverride()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C297 token=0x600C297 RVA=0x6C36F0");
    }

    [Token(Token = "0x600C298")]
    [Address(RVA = "0x98DD80", Offset = "0x98C780", VA = "0x18098DD80")]
    private bool IsCurrentCharacterSelection(CharacterSelectionProfileData profileData, EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C298 token=0x600C298 RVA=0x98DD80");
    }

    [Token(Token = "0x600C299")]
    [Address(RVA = "0x98DF40", Offset = "0x98C940", VA = "0x18098DF40")]
    private void SetPendingCharacterSelection(CharacterSelectionProfileData profileData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C299 token=0x600C299 RVA=0x98DF40");
    }

    [Token(Token = "0x600C29A")]
    [Address(RVA = "0x98E070", Offset = "0x98CA70", VA = "0x18098E070")]
    private string GetPendingCharacterProfileId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C29A token=0x600C29A RVA=0x98E070");
    }

    [Token(Token = "0x600C29B")]
    [Address(RVA = "0x98E090", Offset = "0x98CA90", VA = "0x18098E090")]
    private bool HasPendingEmptyCharacterSelection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C29B token=0x600C29B RVA=0x98E090");
    }

    [Token(Token = "0x600C29C")]
    [Address(RVA = "0x98E0C0", Offset = "0x98CAC0", VA = "0x18098E0C0")]
    private void ClearPendingCharacterSelection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C29C token=0x600C29C RVA=0x98E0C0");
    }

    [Token(Token = "0x600C29D")]
    [Address(RVA = "0x98E120", Offset = "0x98CB20", VA = "0x18098E120")]
    private void EnsureObjectsFactoryCreated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C29D token=0x600C29D RVA=0x98E120");
    }

    [Token(Token = "0x600C29E")]
    [Address(RVA = "0x98E2A0", Offset = "0x98CCA0", VA = "0x18098E2A0")]
    [AsyncStateMachine(typeof(_003CPrepareGame_003Ed__171))]
    private Task<EPrepareGameResult> PrepareGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C29E token=0x600C29E RVA=0x98E2A0");
    }

    [Token(Token = "0x600C29F")]
    [Address(RVA = "0x98E420", Offset = "0x98CE20", VA = "0x18098E420")]
    private void ClearMenuFirstBatchPrefetchState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C29F token=0x600C29F RVA=0x98E420");
    }

    [Token(Token = "0x600C2A0")]
    [Address(RVA = "0x98E590", Offset = "0x98CF90", VA = "0x18098E590")]
    private void DisposeMenuSecondBatchCancellation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2A0 token=0x600C2A0 RVA=0x98E590");
    }

    [Token(Token = "0x600C2A1")]
    [Address(RVA = "0x98E680", Offset = "0x98D080", VA = "0x18098E680")]
    private void ClearMenuSecondBatchPrefetchState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2A1 token=0x600C2A1 RVA=0x98E680");
    }

    [Token(Token = "0x600C2A2")]
    [Address(RVA = "0x98E860", Offset = "0x98D260", VA = "0x18098E860")]
    private void ClearMenuNetworkPrefetchState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2A2 token=0x600C2A2 RVA=0x98E860");
    }

    [Token(Token = "0x600C2A3")]
    [Address(RVA = "0x98E880", Offset = "0x98D280", VA = "0x18098E880")]
    private void ClearPostRaidMenuWarmupState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2A3 token=0x600C2A3 RVA=0x98E880");
    }

    [Token(Token = "0x600C2A4")]
    [Address(RVA = "0x98EBE0", Offset = "0x98D5E0", VA = "0x18098EBE0")]
    private void FinishPostRaidMenuWarmup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2A4 token=0x600C2A4 RVA=0x98EBE0");
    }

    [Token(Token = "0x600C2A5")]
    [Address(RVA = "0x98ED10", Offset = "0x98D710", VA = "0x18098ED10")]
    private void InvalidateMenuLoad()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2A5 token=0x600C2A5 RVA=0x98ED10");
    }

    [Token(Token = "0x600C2A6")]
    [Address(RVA = "0x98EEA0", Offset = "0x98D8A0", VA = "0x18098EEA0")]
    private Task EnsureMenuUIReadyAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2A6 token=0x600C2A6 RVA=0x98EEA0");
    }

    [Token(Token = "0x600C2A7")]
    [Address(RVA = "0x98F110", Offset = "0x98DB10", VA = "0x18098F110")]
    [AsyncStateMachine(typeof(_003CLoadMenuUISceneAsync_003Ed__180))]
    private Task LoadMenuUISceneAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2A7 token=0x600C2A7 RVA=0x98F110");
    }

    [Token(Token = "0x600C2A8")]
    [Address(RVA = "0x98F250", Offset = "0x98DC50", VA = "0x18098F250")]
    private void DestroyMenuUIAndInvalidateMenuLoad(bool destroyImmediate = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2A8 token=0x600C2A8 RVA=0x98F250");
    }

    [Token(Token = "0x600C2A9")]
    [Address(RVA = "0x98F540", Offset = "0x98DF40", VA = "0x18098F540")]
    private static bool ShouldKeepLoadedScene(Scene scene)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2A9 token=0x600C2A9 RVA=0x98F540");
    }

    [Token(Token = "0x600C2AA")]
    [Address(RVA = "0x98F6A0", Offset = "0x98E0A0", VA = "0x18098F6A0")]
    [AsyncStateMachine(typeof(_003CUnloadPostRaidScenesAsync_003Ed__183))]
    private Task UnloadPostRaidScenesAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2AA token=0x600C2AA RVA=0x98F6A0");
    }

    [Token(Token = "0x600C2AB")]
    [Address(RVA = "0x98F7F0", Offset = "0x98E1F0", VA = "0x18098F7F0")]
    private void EnsureComebackMenuNetworkPrefetchStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2AB token=0x600C2AB RVA=0x98F7F0");
    }

    [Token(Token = "0x600C2AC")]
    [Address(RVA = "0x98FC00", Offset = "0x98E600", VA = "0x18098FC00")]
    private void GetOrStartPrefetchedDailyQuestsTask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2AC token=0x600C2AC RVA=0x98FC00");
    }

    [Token(Token = "0x600C2AD")]
    [Address(RVA = "0x98FD10", Offset = "0x98E710", VA = "0x18098FD10")]
    private Task<StartTutorialInfo> GetOrStartPrefetchedTutorialInfoTask(bool skipTutorial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2AD token=0x600C2AD RVA=0x98FD10");
    }

    [Token(Token = "0x600C2AE")]
    [Address(RVA = "0x98FEB0", Offset = "0x98E8B0", VA = "0x18098FEB0")]
    public void BeginPostRaidMenuWarmup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2AE token=0x600C2AE RVA=0x98FEB0");
    }

    [Token(Token = "0x600C2AF")]
    [Address(RVA = "0x990210", Offset = "0x98EC10", VA = "0x180990210")]
    public Task AwaitPostRaidMenuWarmupAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2AF token=0x600C2AF RVA=0x990210");
    }

    [Token(Token = "0x600C2B0")]
    [Address(RVA = "0x990280", Offset = "0x98EC80", VA = "0x180990280")]
    public Task AwaitPostRaidResourceCleanupAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2B0 token=0x600C2B0 RVA=0x990280");
    }

    [Token(Token = "0x600C2B1")]
    [Address(RVA = "0x9904B0", Offset = "0x98EEB0", VA = "0x1809904B0")]
    [AsyncStateMachine(typeof(_003CAwaitGameOverSaveStatusAsync_003Ed__190))]
    private Task AwaitGameOverSaveStatusAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2B1 token=0x600C2B1 RVA=0x9904B0");
    }

    [Token(Token = "0x600C2B2")]
    [Address(RVA = "0x990660", Offset = "0x98F060", VA = "0x180990660")]
    [AsyncStateMachine(typeof(_003CRunPostRaidMenuWarmupAsync_003Ed__191))]
    private Task RunPostRaidMenuWarmupAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2B2 token=0x600C2B2 RVA=0x990660");
    }

    [Token(Token = "0x600C2B3")]
    [Address(RVA = "0x990810", Offset = "0x98F210", VA = "0x180990810")]
    [AsyncStateMachine(typeof(_003CRunPostRaidResourceCleanupAsync_003Ed__192))]
    private Task RunPostRaidResourceCleanupAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2B3 token=0x600C2B3 RVA=0x990810");
    }

    [Token(Token = "0x600C2B4")]
    [Address(RVA = "0x9909C0", Offset = "0x98F3C0", VA = "0x1809909C0")]
    [AsyncStateMachine(typeof(_003CRunPostRaidMemoryPurgeAsync_003Ed__193))]
    private Task RunPostRaidMemoryPurgeAsync(string profilerPrefix)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2B4 token=0x600C2B4 RVA=0x9909C0");
    }

    [Token(Token = "0x600C2B5")]
    [Address(RVA = "0x990BC0", Offset = "0x98F5C0", VA = "0x180990BC0")]
    [AsyncStateMachine(typeof(_003CRunPostRaidMemoryPurgeBodyAsync_003Ed__194))]
    private Task RunPostRaidMemoryPurgeBodyAsync(string profilerPrefix)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2B5 token=0x600C2B5 RVA=0x990BC0");
    }

    [Token(Token = "0x600C2B6")]
    [Address(RVA = "0x990DD0", Offset = "0x98F7D0", VA = "0x180990DD0")]
    [AsyncStateMachine(typeof(_003CRunPostRaidAssetsUnloadAsync_003Ed__195))]
    private Task RunPostRaidAssetsUnloadAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2B6 token=0x600C2B6 RVA=0x990DD0");
    }

    [Token(Token = "0x600C2B7")]
    [Address(RVA = "0x990F80", Offset = "0x98F980", VA = "0x180990F80")]
    private AsyncOperation UnloadPostRaidUnusedAssets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2B7 token=0x600C2B7 RVA=0x990F80");
    }

    [Token(Token = "0x600C2B8")]
    [Address(RVA = "0x991140", Offset = "0x98FB40", VA = "0x180991140")]
    private static bool ShouldEmptyWorkingSet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2B8 token=0x600C2B8 RVA=0x991140");
    }

    [Token(Token = "0x600C2B9")]
    [Address(RVA = "0x991380", Offset = "0x98FD80", VA = "0x180991380")]
    public void ApplyGameOverSaveStatus(RpcGameOverSaveStatusMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2B9 token=0x600C2B9 RVA=0x991380");
    }

    [Token(Token = "0x600C2BA")]
    [Address(RVA = "0x991590", Offset = "0x98FF90", VA = "0x180991590")]
    public void ResetGameOverSaveStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2BA token=0x600C2BA RVA=0x991590");
    }

    [Token(Token = "0x600C2BB")]
    [Address(RVA = "0x991610", Offset = "0x990010", VA = "0x180991610")]
    public void FailGameOverSaveStatus(string reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2BB token=0x600C2BB RVA=0x991610");
    }

    [Token(Token = "0x600C2BC")]
    [Address(RVA = "0x9917B0", Offset = "0x9901B0", VA = "0x1809917B0")]
    private Task StartMenuFirstBatchNetworkLoad(bool skipProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2BC token=0x600C2BC RVA=0x9917B0");
    }

    [Token(Token = "0x600C2BD")]
    [Address(RVA = "0x991D90", Offset = "0x990790", VA = "0x180991D90")]
    [AsyncStateMachine(typeof(_003CRunProfiledFirstBatchNetworkLoad_003Ed__202))]
    private Task RunProfiledFirstBatchNetworkLoad()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2BD token=0x600C2BD RVA=0x991D90");
    }

    [Token(Token = "0x600C2BE")]
    [Address(RVA = "0x991F40", Offset = "0x990940", VA = "0x180991F40")]
    [AsyncStateMachine(typeof(_003CRunProfiledSecondBatchNetworkLoad_003Ed__203))]
    private Task RunProfiledSecondBatchNetworkLoad()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2BE token=0x600C2BE RVA=0x991F40");
    }

    [Token(Token = "0x600C2BF")]
    [Address(RVA = "0x9920F0", Offset = "0x990AF0", VA = "0x1809920F0")]
    private Task StartMenuSecondBatchNetworkLoad()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2BF token=0x600C2BF RVA=0x9920F0");
    }

    [Token(Token = "0x600C2C0")]
    [Address(RVA = "0x9926F0", Offset = "0x9910F0", VA = "0x1809926F0")]
    [AsyncStateMachine(typeof(_003CPrefetchMenuDataPrepareOperation_003Ed__205))]
    private Task PrefetchMenuDataPrepareOperation(CancellationToken cancellation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2C0 token=0x600C2C0 RVA=0x9926F0");
    }

    [Token(Token = "0x600C2C1")]
    [Address(RVA = "0x9928F0", Offset = "0x9912F0", VA = "0x1809928F0")]
    [AsyncStateMachine(typeof(_003CPrepareGameJob_003Ed__209))]
    private Task<bool> PrepareGameJob()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2C1 token=0x600C2C1 RVA=0x9928F0");
    }

    [Token(Token = "0x600C2C2")]
    [Address(RVA = "0x992A90", Offset = "0x991490", VA = "0x180992A90")]
    [AsyncStateMachine(typeof(_003CInitIconCreators_003Ed__210))]
    private Task InitIconCreators()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2C2 token=0x600C2C2 RVA=0x992A90");
    }

    [Token(Token = "0x600C2C3")]
    [Address(RVA = "0x992BD0", Offset = "0x9915D0", VA = "0x180992BD0")]
    [AsyncStateMachine(typeof(_003CValidateEnvironmentUI_003Ed__211))]
    private Task ValidateEnvironmentUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2C3 token=0x600C2C3 RVA=0x992BD0");
    }

    [Token(Token = "0x600C2C4")]
    [Address(RVA = "0x992D90", Offset = "0x991790", VA = "0x180992D90")]
    [AsyncStateMachine(typeof(_003CPrepareData_003Ed__212))]
    private Task PrepareData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2C4 token=0x600C2C4 RVA=0x992D90");
    }

    [Token(Token = "0x600C2C5")]
    [Address(RVA = "0x992F40", Offset = "0x991940", VA = "0x180992F40")]
    [AsyncStateMachine(typeof(_003CPrepareDataJob_003Ed__213))]
    private Task PrepareDataJob(CancellationToken menuLoadCancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2C5 token=0x600C2C5 RVA=0x992F40");
    }

    [Token(Token = "0x600C2C6")]
    [Address(RVA = "0x993150", Offset = "0x991B50", VA = "0x180993150")]
    private void ApplyPrefetchLocationsToLocalState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2C6 token=0x600C2C6 RVA=0x993150");
    }

    [Token(Token = "0x600C2C7")]
    [Address(RVA = "0x993230", Offset = "0x991C30", VA = "0x180993230")]
    private void InitMenuSocialNetwork(ChatsDataLoader chatsLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2C7 token=0x600C2C7 RVA=0x993230");
    }

    [Token(Token = "0x600C2C8")]
    [Address(RVA = "0x9933A0", Offset = "0x991DA0", VA = "0x1809933A0")]
    private void ApplyMenuSecondBatchPrefetchResults(ChatsDataLoader chatsLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2C8 token=0x600C2C8 RVA=0x9933A0");
    }

    [Token(Token = "0x600C2C9")]
    [Address(RVA = "0x9935F0", Offset = "0x991FF0", VA = "0x1809935F0")]
    [AsyncStateMachine(typeof(_003CAwaitMenuSecondBatchPrefetchAsync_003Ed__217))]
    private Task AwaitMenuSecondBatchPrefetchAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2C9 token=0x600C2C9 RVA=0x9935F0");
    }

    [Token(Token = "0x600C2CA")]
    [Address(RVA = "0x9937A0", Offset = "0x9921A0", VA = "0x1809937A0")]
    [AsyncStateMachine(typeof(_003CLoadMenuSecondBatchColdAsync_003Ed__218))]
    private Task LoadMenuSecondBatchColdAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2CA token=0x600C2CA RVA=0x9937A0");
    }

    [Token(Token = "0x600C2CB")]
    [Address(RVA = "0x993950", Offset = "0x992350", VA = "0x180993950")]
    private void InitBonusController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2CB token=0x600C2CB RVA=0x993950");
    }

    [Token(Token = "0x600C2CC")]
    [Address(RVA = "0x993A90", Offset = "0x992490", VA = "0x180993A90")]
    private bool IsLeaving(out bool isPet, bool isMatching = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2CC token=0x600C2CC RVA=0x993A90");
    }

    [Token(Token = "0x600C2CD")]
    [Address(RVA = "0x993CF0", Offset = "0x9926F0", VA = "0x180993CF0")]
    [AsyncStateMachine(typeof(_003CRequestBuildList_003Ed__221))]
    private Task RequestBuildList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2CD token=0x600C2CD RVA=0x993CF0");
    }

    [Token(Token = "0x600C2CE")]
    [Address(RVA = "0x993EA0", Offset = "0x9928A0", VA = "0x180993EA0")]
    [AsyncStateMachine(typeof(_003CLoadLocations_003Ed__222))]
    private Task LoadLocations()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2CE token=0x600C2CE RVA=0x993EA0");
    }

    [Token(Token = "0x600C2CF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void ApplyUnlockAllLocationsEditorDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2CF token=0x600C2CF RVA=0x6C2000");
    }

    [Token(Token = "0x600C2D0")]
    [Address(RVA = "0x994050", Offset = "0x992A50", VA = "0x180994050")]
    [AsyncStateMachine(typeof(_003CWaitLeaving_003Ed__224))]
    private Task WaitLeaving(bool isMatching = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2D0 token=0x600C2D0 RVA=0x994050");
    }

    [Token(Token = "0x600C2D1")]
    [Address(RVA = "0x994220", Offset = "0x992C20", VA = "0x180994220")]
    [AsyncStateMachine(typeof(_003CWaitForProfileStatus_003Ed__225))]
    private Task WaitForProfileStatus(EProfileStatus status, bool isPet, int interval = 2000, int maxAttempts = 360)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2D1 token=0x600C2D1 RVA=0x994220");
    }

    [Token(Token = "0x600C2D2")]
    [Address(RVA = "0x994410", Offset = "0x992E10", VA = "0x180994410")]
    internal void RunProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2D2 token=0x600C2D2 RVA=0x994410");
    }

    [Token(Token = "0x600C2D3")]
    [Address(RVA = "0x994730", Offset = "0x993130", VA = "0x180994730")]
    [AsyncStateMachine(typeof(_003CRun_003Ed__227))]
    private Task Run(Profile profile, ProfileStatus profileStatus, bool isPet, Profile savageProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2D3 token=0x600C2D3 RVA=0x994730");
    }

    [Token(Token = "0x600C2D4")]
    [Address(RVA = "0x994A10", Offset = "0x993410", VA = "0x180994A10")]
    private void AppLoadReconnectScenario(Profile profile, ProfileStatus profileStatus, bool isPet, Profile savageProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2D4 token=0x600C2D4 RVA=0x994A10");
    }

    [Token(Token = "0x600C2D5")]
    [Address(RVA = "0x994FA0", Offset = "0x9939A0", VA = "0x180994FA0")]
    private void ExitApplicationWithConfirm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2D5 token=0x600C2D5 RVA=0x994FA0");
    }

    [Token(Token = "0x600C2D6")]
    [Address(RVA = "0x995280", Offset = "0x993C80", VA = "0x180995280")]
    [AsyncStateMachine(typeof(_003CExitApplication_003Ed__230))]
    private Task ExitApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2D6 token=0x600C2D6 RVA=0x995280");
    }

    [Token(Token = "0x600C2D7")]
    [Address(RVA = "0x995430", Offset = "0x993E30", VA = "0x180995430")]
    [AsyncStateMachine(typeof(_003CAppLoadMatchWaitScenario_003Ed__231))]
    private Task AppLoadMatchWaitScenario(ProfileStatus profileStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2D7 token=0x600C2D7 RVA=0x995430");
    }

    [Token(Token = "0x600C2D8")]
    [Address(RVA = "0x995630", Offset = "0x994030", VA = "0x180995630")]
    [AsyncStateMachine(typeof(_003CGameReconnect_003Ed__232))]
    private Task GameReconnect(string profileId, bool isPet, Profile savageProfile, bool canEscape = true, bool inTransition = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2D8 token=0x600C2D8 RVA=0x995630");
    }

    [Token(Token = "0x600C2D9")]
    [Address(RVA = "0x9958C0", Offset = "0x9942C0", VA = "0x1809958C0")]
    private MatchmakerTimeHasCome.TimeHasComeScreenController ShowTimeHasComeScreen(
        bool isPet,
        CancellationTokenSource cancellationToken,
        bool isReconnecting = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2D9 token=0x600C2D9 RVA=0x9958C0");
    }

    [Token(Token = "0x600C2DA")]
    [Address(RVA = "0x995F90", Offset = "0x994990", VA = "0x180995F90")]
    [AsyncStateMachine(typeof(_003CMainMenu_003Ed__234))]
    private Task MainMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2DA token=0x600C2DA RVA=0x995F90");
    }

    [Token(Token = "0x600C2DB")]
    [Address(RVA = "0x996160", Offset = "0x994B60", VA = "0x180996160")]
    [AsyncStateMachine(typeof(_003CRunValidateAnticheat_003Ed__235))]
    private Task RunValidateAnticheat()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2DB token=0x600C2DB RVA=0x996160");
    }

    [Token(Token = "0x600C2DC")]
    [Address(RVA = "0x996310", Offset = "0x994D10", VA = "0x180996310")]
    [AsyncStateMachine(typeof(_003CRunDeferredRagfairWarmup_003Ed__236))]
    private Task RunDeferredRagfairWarmup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2DC token=0x600C2DC RVA=0x996310");
    }

    [Token(Token = "0x600C2DD")]
    [Address(RVA = "0x9964C0", Offset = "0x994EC0", VA = "0x1809964C0")]
    [AsyncStateMachine(typeof(_003CStartTutorial_003Ed__237))]
    private Task StartTutorial(bool blockScreen = false, bool tutorialProfile = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2DD token=0x600C2DD RVA=0x9964C0");
    }

    [Token(Token = "0x600C2DE")]
    [Address(RVA = "0x996690", Offset = "0x995090", VA = "0x180996690")]
    [AsyncStateMachine(typeof(_003CRecoverMenuProfile_003Ed__238))]
    private Task RecoverMenuProfile(MainMenuShowOperation menuOperation, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2DE token=0x600C2DE RVA=0x996690");
    }

    [Token(Token = "0x600C2DF")]
    [Address(RVA = "0x996900", Offset = "0x995300", VA = "0x180996900")]
    [AsyncStateMachine(typeof(_003COnReadyToStartMatchingAsync_003Ed__239))]
    private Task OnReadyToStartMatchingAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2DF token=0x600C2DF RVA=0x996900");
    }

    [Token(Token = "0x600C2E0")]
    [Address(RVA = "0x996AC0", Offset = "0x9954C0", VA = "0x180996AC0")]
    private void OnApplicationLoaded(bool interactiveMainMenuForColdBoot = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2E0 token=0x600C2E0 RVA=0x996AC0");
    }

    [Token(Token = "0x600C2E1")]
    [Address(RVA = "0x996B90", Offset = "0x995590", VA = "0x180996B90")]
    private void HandleError(string matchingName, Exception e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2E1 token=0x600C2E1 RVA=0x996B90");
    }

    [Token(Token = "0x600C2E2")]
    [Address(RVA = "0x997190", Offset = "0x995B90", VA = "0x180997190")]
    private static bool IsProfileAlreadyInMatching(Exception exception)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2E2 token=0x600C2E2 RVA=0x997190");
    }

    [Token(Token = "0x600C2E3")]
    [Address(RVA = "0x997480", Offset = "0x995E80", VA = "0x180997480")]
    [AsyncStateMachine(typeof(_003CTryRecoverAlreadyInMatching_003Ed__243))]
    private Task<bool> TryRecoverAlreadyInMatching(Exception exception)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2E3 token=0x600C2E3 RVA=0x997480");
    }

    [Token(Token = "0x600C2E4")]
    [Address(RVA = "0x997670", Offset = "0x996070", VA = "0x180997670")]
    [AsyncStateMachine(typeof(_003CRecoverTransitMatchingOrShowError_003Ed__244))]
    private Task RecoverTransitMatchingOrShowError(string matchingName, Exception e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2E4 token=0x600C2E4 RVA=0x997670");
    }

    [Token(Token = "0x600C2E5")]
    [Address(RVA = "0x9978E0", Offset = "0x9962E0", VA = "0x1809978E0")]
    private void OnAbortFinished(IResult result, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2E5 token=0x600C2E5 RVA=0x9978E0");
    }

    [Token(Token = "0x600C2E6")]
    [Address(RVA = "0x997A70", Offset = "0x996470", VA = "0x180997A70")]
    [AsyncStateMachine(typeof(_003CLocalGameMatching_003Ed__246))]
    private Task LocalGameMatching(
        TimeAndWeatherSettings timeAndWeather,
        [Optional] [DefaultParameterValue(false)] bool inTransition,
        [Optional] CancellationToken preparationCancellation
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2E6 token=0x600C2E6 RVA=0x997A70");
    }

    [Token(Token = "0x600C2E7")]
    [Address(RVA = "0x997CC0", Offset = "0x9966C0", VA = "0x180997CC0")]
    [AsyncStateMachine(typeof(_003CNetworkGameMatching_003Ed__247))]
    private Task NetworkGameMatching(string groupId, EMatchingType type, [Optional] CancellationToken preparationCancellation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2E7 token=0x600C2E7 RVA=0x997CC0");
    }

    [Token(Token = "0x600C2E8")]
    [Address(RVA = "0x997F50", Offset = "0x996950", VA = "0x180997F50")]
    [AsyncStateMachine(typeof(_003CConnectWhenMatchingAndWorldReady_003Ed__248))]
    private Task ConnectWhenMatchingAndWorldReady(
        Task<MatchingData> matchingTask,
        TaskCompletionSource<ClientGameWorld> worldReady,
        TaskCompletionSource<bool> mapLoadGate,
        ClientMetricsEvents metricsEvents,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2E8 token=0x600C2E8 RVA=0x997F50");
    }

    [Token(Token = "0x600C2E9")]
    [Address(RVA = "0x9982C0", Offset = "0x996CC0", VA = "0x1809982C0")]
    private static string GetLoadMetricsLocationName(LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2E9 token=0x600C2E9 RVA=0x9982C0");
    }

    [Token(Token = "0x600C2EA")]
    [Address(RVA = "0x998310", Offset = "0x996D10", VA = "0x180998310")]
    [AsyncStateMachine(typeof(_003CLoadMapAndData_003Ed__250))]
    private Task<ClientGameWorld> LoadMapAndData(
        ScenePresetLoadConfig scenePreset,
        CancellationToken cancellationToken,
        bool isLocalGame,
        [Optional] [DefaultParameterValue(true)] bool canEscape,
        [Optional] [DefaultParameterValue(false)] bool resetRaidPoolsBeforeInit,
        [Optional] Action<ClientGameWorld> onGameWorldReady
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2EA token=0x600C2EA RVA=0x998310");
    }

    [Token(Token = "0x600C2EB")]
    [Address(RVA = "0x9985F0", Offset = "0x996FF0", VA = "0x1809985F0")]
    [AsyncStateMachine(typeof(_003CGamePrepare_003Ed__251))]
    private Task<IResult> GamePrepare(bool isRaid = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2EB token=0x600C2EB RVA=0x9985F0");
    }

    [Token(Token = "0x600C2EC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void InitBotDebugTool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2EC token=0x600C2EC RVA=0x6C2000");
    }

    [Token(Token = "0x600C2ED")]
    [Address(RVA = "0x998790", Offset = "0x997190", VA = "0x180998790")]
    [AsyncStateMachine(typeof(_003CNetworkGameCreate_003Ed__253))]
    private Task NetworkGameCreate(
        string profileId,
        Profile savageProfile,
        LocationSettings.Location location,
        ClientGameWorld gameWorld,
        ClientMetricsEvents metricsEvents,
        [Optional] Task mapLoadGate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2ED token=0x600C2ED RVA=0x998790");
    }

    [Token(Token = "0x600C2EE")]
    [Address(RVA = "0x998B50", Offset = "0x997550", VA = "0x180998B50")]
    [AsyncStateMachine(typeof(_003CNetworkGameReconnectJob_003Ed__254))]
    private Task NetworkGameReconnectJob(
        string profileId,
        Profile savageProfile,
        ClientGameWorld gameWorld,
        ClientMetricsEvents metricsEvents
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2EE token=0x600C2EE RVA=0x998B50");
    }

    [Token(Token = "0x600C2EF")]
    [Address(RVA = "0x998E70", Offset = "0x997870", VA = "0x180998E70")]
    [AsyncStateMachine(typeof(_003CNetworkGameCreateJob_003Ed__255))]
    private Task NetworkGameCreateJob(
        string profileId,
        Profile savageProfile,
        ClientGameWorld gameWorld,
        ClientMetricsEvents metricsEvents,
        [Optional] Task mapLoadGate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2EF token=0x600C2EF RVA=0x998E70");
    }

    [Token(Token = "0x600C2F0")]
    [Address(RVA = "0x9991E0", Offset = "0x997BE0", VA = "0x1809991E0")]
    [AsyncStateMachine(typeof(_003CFastReconnect_003Ed__256))]
    private Task FastReconnect(
        string profileId,
        Profile savageProfile,
        LocationSettings.Location location,
        ClientGameWorld gameWorld,
        ClientMetricsEvents metricsEvents,
        TimeSpan raidPastTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2F0 token=0x600C2F0 RVA=0x9991E0");
    }

    [Token(Token = "0x600C2F1")]
    [Address(RVA = "0x999550", Offset = "0x997F50", VA = "0x180999550")]
    private void NetworkGameReconnect(
        ProfileStatus profileStatus,
        Profile savageProfile,
        ClientGameWorld gameWorld,
        ClientMetricsEvents metricsEvents,
        ClientMetricsConfig metricsConfig
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2F1 token=0x600C2F1 RVA=0x999550");
    }

    [Token(Token = "0x600C2F2")]
    [Address(RVA = "0x99A1A0", Offset = "0x998BA0", VA = "0x18099A1A0")]
    [AsyncStateMachine(typeof(_003COnGameEnd_003Ed__258))]
    private void OnGameEnd(
        Result<ExitStatus, TimeSpan, ClientMetrics> result,
        ProfileStatus profileStatus,
        ClientGameWorld gameWorld,
        Profile savageProfile,
        ClientMetricsEvents metricsEvents,
        LocationSettings.Location location
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2F2 token=0x600C2F2 RVA=0x99A1A0");
    }

    [Token(Token = "0x600C2F3")]
    [Address(RVA = "0x99A590", Offset = "0x998F90", VA = "0x18099A590")]
    [AsyncStateMachine(typeof(_003CShowReconnectMessageScreen_003Ed__259))]
    private Task ShowReconnectMessageScreen(
        Result<ExitStatus, TimeSpan, ClientMetrics> result,
        ProfileStatus profileStatus,
        ClientGameWorld gameWorld,
        Profile savageProfile,
        ClientMetricsEvents metricsEvents,
        LocationSettings.Location location
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2F3 token=0x600C2F3 RVA=0x99A590");
    }

    [Token(Token = "0x600C2F4")]
    [Address(RVA = "0x99A960", Offset = "0x999360", VA = "0x18099A960")]
    [AsyncStateMachine(typeof(_003CShowConfirmMessageScreen_003Ed__260))]
    private Task ShowConfirmMessageScreen(
        Result<ExitStatus, TimeSpan, ClientMetrics> result,
        ProfileStatus profileStatus,
        ClientGameWorld gameWorld,
        Profile savageProfile,
        ClientMetricsEvents metricsEvents,
        LocationSettings.Location location
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2F4 token=0x600C2F4 RVA=0x99A960");
    }

    [Token(Token = "0x600C2F5")]
    [Address(RVA = "0x99AD30", Offset = "0x999730", VA = "0x18099AD30")]
    [AsyncStateMachine(typeof(_003CFastReconnect_003Ed__261))]
    private void FastReconnect(
        ProfileStatus profileStatus,
        ClientGameWorld gameWorld,
        Profile savageProfile,
        ClientMetricsEvents metricsEvents
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2F5 token=0x600C2F5 RVA=0x99AD30");
    }

    [Token(Token = "0x600C2F6")]
    [Address(RVA = "0x99B060", Offset = "0x999A60", VA = "0x18099B060")]
    private void NetworkGameCreate(
        ProfileStatus profileStatus,
        Profile savageProfile,
        ClientGameWorld gameWorld,
        ClientMetricsEvents metricsEvents,
        ClientMetricsConfig metricsConfig,
        [Optional] Task mapLoadGate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2F6 token=0x600C2F6 RVA=0x99B060");
    }

    [Token(Token = "0x600C2F7")]
    [Address(RVA = "0x99BD70", Offset = "0x99A770", VA = "0x18099BD70")]
    private void SetSessionId(ProfileStatus profileStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2F7 token=0x600C2F7 RVA=0x99BD70");
    }

    [Token(Token = "0x600C2F8")]
    [Address(RVA = "0x99BEF0", Offset = "0x99A8F0", VA = "0x18099BEF0")]
    private Profile GetProfileForLocalGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2F8 token=0x600C2F8 RVA=0x99BEF0");
    }

    [Token(Token = "0x600C2F9")]
    [Address(RVA = "0x99C150", Offset = "0x99AB50", VA = "0x18099C150")]
    [AsyncStateMachine(typeof(_003CLocalGameCreate_003Ed__265))]
    private Task LocalGameCreate(
        GameWorld gameWorld,
        TimeAndWeatherSettings timeAndWeather,
        MatchmakerTimeHasCome.TimeHasComeScreenController timeHasComeScreenController,
        ClientMetricsEvents metricsEvents,
        ClientMetricsConfig metricsConfig
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2F9 token=0x600C2F9 RVA=0x99C150");
    }

    [Token(Token = "0x600C2FA")]
    [Address(RVA = "0x99C440", Offset = "0x99AE40", VA = "0x18099C440")]
    private TimeSpan LocalGameSessionTime(int defaultMinutes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2FA token=0x600C2FA RVA=0x99C440");
    }

    [Token(Token = "0x600C2FB")]
    [Address(RVA = "0x99C4E0", Offset = "0x99AEE0", VA = "0x18099C4E0")]
    private void TryUnloadGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2FB token=0x600C2FB RVA=0x99C4E0");
    }

    [Token(Token = "0x600C2FC")]
    [Address(RVA = "0x99C980", Offset = "0x99B380", VA = "0x18099C980")]
    private void FinishFailedFastReconnect(
        ProfileStatus profileStatus,
        Profile savageProfile,
        LocationSettings.Location location,
        Result<ExitStatus, TimeSpan, ClientMetrics> result
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2FC token=0x600C2FC RVA=0x99C980");
    }

    [Token(Token = "0x600C2FD")]
    [Address(RVA = "0x99CAA0", Offset = "0x99B4A0", VA = "0x18099CAA0")]
    [AsyncStateMachine(typeof(_003COnGameEnd_003Ed__269))]
    private void OnGameEnd(
        string profileId,
        Profile savageProfile,
        LocationSettings.Location location,
        Result<ExitStatus, TimeSpan, ClientMetrics> result,
        bool left = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2FD token=0x600C2FD RVA=0x99CAA0");
    }

    [Token(Token = "0x600C2FE")]
    [Address(RVA = "0x99CDE0", Offset = "0x99B7E0", VA = "0x18099CDE0")]
    private Profile GetRaidProfile(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2FE token=0x600C2FE RVA=0x99CDE0");
    }

    [Token(Token = "0x600C2FF")]
    [Address(RVA = "0x99CF40", Offset = "0x99B940", VA = "0x18099CF40")]
    [AsyncStateMachine(typeof(_003CLeaveRaidAfterDisconnect_003Ed__271))]
    private Task<Result<ExitStatus, TimeSpan>> LeaveRaidAfterDisconnect(string profileId, TimeSpan fallbackPlayTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C2FF token=0x600C2FF RVA=0x99CF40");
    }

    [Token(Token = "0x600C300")]
    [Address(RVA = "0x99D150", Offset = "0x99BB50", VA = "0x18099D150")]
    private Dictionary<ExitStatus, long> GetExitStatusCounts(CountersCollection counters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C300 token=0x600C300 RVA=0x99D150");
    }

    [Token(Token = "0x600C301")]
    [Address(RVA = "0x99D740", Offset = "0x99C140", VA = "0x18099D740")]
    private ExitStatus? FindIncreasedExitStatus(Dictionary<ExitStatus, long> before, Dictionary<ExitStatus, long> after)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C301 token=0x600C301 RVA=0x99D740");
    }

    [Token(Token = "0x600C302")]
    [Address(RVA = "0x99DB00", Offset = "0x99C500", VA = "0x18099DB00")]
    [AsyncStateMachine(typeof(_003CReloadProfiles_003Ed__274))]
    private Task ReloadProfiles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C302 token=0x600C302 RVA=0x99DB00");
    }

    [Token(Token = "0x600C303")]
    [Address(RVA = "0x99DCB0", Offset = "0x99C6B0", VA = "0x18099DCB0")]
    [AsyncStateMachine(typeof(_003CShowSessionResultOrMainMenu_003Ed__275))]
    private Task ShowSessionResultOrMainMenu(
        string profileId,
        Profile savageProfile,
        LocationSettings.Location location,
        ExitStatus exitStatus,
        TimeSpan exitTime,
        ClientMetrics clientMetrics
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C303 token=0x600C303 RVA=0x99DCB0");
    }

    [Token(Token = "0x600C304")]
    [Address(RVA = "0x99DFE0", Offset = "0x99C9E0", VA = "0x18099DFE0")]
    [AsyncStateMachine(typeof(_003CShowSessionResult_003Ed__276))]
    private Task ShowSessionResult(
        string profileId,
        Profile savageProfile,
        LocationSettings.Location location,
        ExitStatus exitStatus,
        TimeSpan exitTime,
        ClientMetrics clientMetrics
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C304 token=0x600C304 RVA=0x99DFE0");
    }

    [Token(Token = "0x600C305")]
    [Address(RVA = "0x99E320", Offset = "0x99CD20", VA = "0x18099E320")]
    private bool ShouldSkipSessionResult(LocationSettings.Location location, ExitStatus exitStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C305 token=0x600C305 RVA=0x99E320");
    }

    [Token(Token = "0x600C306")]
    [Address(RVA = "0x99E3D0", Offset = "0x99CDD0", VA = "0x18099E3D0")]
    private bool IsStayedAlive(ExitStatus exitStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C306 token=0x600C306 RVA=0x99E3D0");
    }

    [Token(Token = "0x600C307")]
    [Address(RVA = "0x99E3F0", Offset = "0x99CDF0", VA = "0x18099E3F0")]
    [AsyncStateMachine(typeof(_003CComebackToMainMenu_003Ed__279))]
    private Task ComebackToMainMenu(bool sendLoadStats = false, bool waitForGameOverSaveStatus = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C307 token=0x600C307 RVA=0x99E3F0");
    }

    [Token(Token = "0x600C309")]
    [Address(RVA = "0x99E650", Offset = "0x99D050", VA = "0x18099E650")]
    private bool IsLocalTransitHop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C309 token=0x600C309 RVA=0x99E650");
    }

    [Token(Token = "0x600C30A")]
    [Address(RVA = "0x99E9A0", Offset = "0x99D3A0", VA = "0x18099E9A0")]
    [AsyncStateMachine(typeof(_003CTryReconnectIfTransitDestStarted_003Ed__283))]
    private Task<bool> TryReconnectIfTransitDestStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C30A token=0x600C30A RVA=0x99E9A0");
    }

    [Token(Token = "0x600C30B")]
    [Address(RVA = "0x99EB30", Offset = "0x99D530", VA = "0x18099EB30")]
    [AsyncStateMachine(typeof(_003CStartOnlineTransitMatching_003Ed__284))]
    private Task StartOnlineTransitMatching()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C30B token=0x600C30B RVA=0x99EB30");
    }

    [Token(Token = "0x600C30C")]
    [Address(RVA = "0x99ECE0", Offset = "0x99D6E0", VA = "0x18099ECE0")]
    [AsyncStateMachine(typeof(_003CShowTransitSaveWaitScreen_003Ed__285))]
    private Task ShowTransitSaveWaitScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C30C token=0x600C30C RVA=0x99ECE0");
    }

    [Token(Token = "0x600C30D")]
    [Address(RVA = "0x99EE90", Offset = "0x99D890", VA = "0x18099EE90")]
    private void OnApplicationQuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C30D token=0x600C30D RVA=0x99EE90");
    }

    [Token(Token = "0x600C30E")]
    [Address(RVA = "0x99EF90", Offset = "0x99D990", VA = "0x18099EF90")]
    public bool TryGetLocationById(string locationId, out LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C30E token=0x600C30E RVA=0x99EF90");
    }

    [Token(Token = "0x600C30F")]
    [Address(RVA = "0x99F250", Offset = "0x99DC50", VA = "0x18099F250")]
    public Task TryRunPostRaidMemoryPurgeFromMenuAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C30F token=0x600C30F RVA=0x99F250");
    }

    [Token(Token = "0x600C310")]
    [Address(RVA = "0x99F350", Offset = "0x99DD50", VA = "0x18099F350")]
    public static bool Exist(out TarkovApplication tarkovApplication)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C310 token=0x600C310 RVA=0x99F350");
    }

    [Token(Token = "0x600C311")]
    [Address(RVA = "0x99F4A0", Offset = "0x99DEA0", VA = "0x18099F4A0")]
    public TarkovApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C311 token=0x600C311 RVA=0x99F4A0");
    }

    [Token(Token = "0x600C312")]
    [Address(RVA = "0x99F940", Offset = "0x99E340", VA = "0x18099F940")]
    static TarkovApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C312 token=0x600C312 RVA=0x99F940");
    }

    [Token(Token = "0x600C313")]
    [Address(RVA = "0x99F9F0", Offset = "0x99E3F0", VA = "0x18099F9F0")]
    [CompilerGenerated]
    private void _003CStartTask_003Eb__108_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C313 token=0x600C313 RVA=0x99F9F0");
    }

    [Token(Token = "0x600C314")]
    [Address(RVA = "0x99FA20", Offset = "0x99E420", VA = "0x18099FA20")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C314 token=0x600C314 RVA=0x99FA20");
    }

    [Token(Token = "0x600C315")]
    [Address(RVA = "0x99FC10", Offset = "0x99E610", VA = "0x18099FC10")]
    [CompilerGenerated]
    internal static void _003CShowCriticalBackendErrorDialog_003Eg__QitApplication_007C132_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C315 token=0x600C315 RVA=0x99FC10");
    }

    [Token(Token = "0x600C316")]
    [Address(RVA = "0x99FC60", Offset = "0x99E660", VA = "0x18099FC60")]
    [CompilerGenerated]
    private void _003CInitPreloaderUI_003Eb__137_0(EMenuType menuType, bool isOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C316 token=0x600C316 RVA=0x99FC60");
    }

    [Token(Token = "0x600C317")]
    [Address(RVA = "0x99FCA0", Offset = "0x99E6A0", VA = "0x18099FCA0")]
    [CompilerGenerated]
    private void _003CInitPreloaderUI_003Eg__Failed_007C137_1(string operationName, string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C317 token=0x600C317 RVA=0x99FCA0");
    }

    [Token(Token = "0x600C318")]
    [Address(RVA = "0x99FE90", Offset = "0x99E890", VA = "0x18099FE90")]
    [CompilerGenerated]
    private void _003CInitPreloaderUI_003Eb__137_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C318 token=0x600C318 RVA=0x99FE90");
    }

    [Token(Token = "0x600C319")]
    [AsyncStateMachine(typeof(_003C_003CInitIconCreators_003Eg__CreateIconCreator_007C210_3_003Ed<,,>))]
    [CompilerGenerated]
    internal static Task _003CInitIconCreators_003Eg__CreateIconCreator_007C210_3<TCreator, TItem, TIcon>(Func<TCreator> constructor)
        where TCreator : IconCreatorBase<TItem, TIcon>
        where TIcon : IResourceIcon
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C319 token=0x600C319 RVA=unavailable");
    }

    [Token(Token = "0x600C31A")]
    [Address(RVA = "0x99FF40", Offset = "0x99E940", VA = "0x18099FF40")]
    [CompilerGenerated]
    private void _003CPrepareData_003Eb__212_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C31A token=0x600C31A RVA=0x99FF40");
    }

    [Token(Token = "0x600C31B")]
    [Address(RVA = "0x99FFF0", Offset = "0x99E9F0", VA = "0x18099FFF0")]
    [CompilerGenerated]
    private void _003CExitApplicationWithConfirm_003Eb__229_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C31B token=0x600C31B RVA=0x99FFF0");
    }

    [Token(Token = "0x600C31C")]
    [Address(RVA = "0x9A0230", Offset = "0x99EC30", VA = "0x1809A0230")]
    [AsyncStateMachine(typeof(_003C_003CExitApplication_003Eg__ForceShutdown_007C230_0_003Ed))]
    [CompilerGenerated]
    internal static Task _003CExitApplication_003Eg__ForceShutdown_007C230_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C31C token=0x600C31C RVA=0x9A0230");
    }

    [Token(Token = "0x600C31D")]
    [Address(RVA = "0x9A0370", Offset = "0x99ED70", VA = "0x1809A0370")]
    [AsyncStateMachine(typeof(_003C_003CExitApplication_003Eg__LogOut_007C230_1_003Ed))]
    [CompilerGenerated]
    private Task _003CExitApplication_003Eg__LogOut_007C230_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C31D token=0x600C31D RVA=0x9A0370");
    }

    [Token(Token = "0x600C31E")]
    [Address(RVA = "0x9A0520", Offset = "0x99EF20", VA = "0x1809A0520")]
    [CompilerGenerated]
    private void _003CMainMenu_003Eb__234_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C31E token=0x600C31E RVA=0x9A0520");
    }

    [Token(Token = "0x600C31F")]
    [Address(RVA = "0x9A0760", Offset = "0x99F160", VA = "0x1809A0760")]
    [CompilerGenerated]
    private void _003CMainMenu_003Eg__OnGameModeToggle_007C234_0(EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C31F token=0x600C31F RVA=0x9A0760");
    }

    [Token(Token = "0x600C320")]
    [Address(RVA = "0x9A0830", Offset = "0x99F230", VA = "0x1809A0830")]
    [CompilerGenerated]
    private void _003CMainMenu_003Eg__OnReadyToStartMatching_007C234_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C320 token=0x600C320 RVA=0x9A0830");
    }

    [Token(Token = "0x600C321")]
    [Address(RVA = "0x9A0A80", Offset = "0x99F480", VA = "0x1809A0A80")]
    [CompilerGenerated]
    private void _003CMainMenu_003Eg__OnProfileReloadEnd_007C234_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C321 token=0x600C321 RVA=0x9A0A80");
    }

    [Token(Token = "0x600C322")]
    [Address(RVA = "0x9A0B70", Offset = "0x99F570", VA = "0x1809A0B70")]
    [CompilerGenerated]
    private void _003COnReadyToStartMatchingAsync_003Eb__239_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C322 token=0x600C322 RVA=0x9A0B70");
    }

    [Token(Token = "0x600C323")]
    [Address(RVA = "0x9A0C20", Offset = "0x99F620", VA = "0x1809A0C20")]
    [CompilerGenerated]
    private void _003CRecoverTransitMatchingOrShowError_003Eb__244_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C323 token=0x600C323 RVA=0x9A0C20");
    }

    [Token(Token = "0x600C324")]
    [Address(RVA = "0x9A0CE0", Offset = "0x99F6E0", VA = "0x1809A0CE0")]
    [CompilerGenerated]
    private void _003CGamePrepare_003Eb__251_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C324 token=0x600C324 RVA=0x9A0CE0");
    }

    [Token(Token = "0x600C325")]
    [Address(RVA = "0x9A0E40", Offset = "0x99F840", VA = "0x1809A0E40")]
    [CompilerGenerated]
    private void _003CShowSessionResultOrMainMenu_003Eb__275_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C325 token=0x600C325 RVA=0x9A0E40");
    }

    [Token(Token = "0x600C326")]
    [Address(RVA = "0x9A0F00", Offset = "0x99F900", VA = "0x1809A0F00")]
    [AsyncStateMachine(typeof(_003C_003CShowSessionResult_003Eg__LoadSessionResultScene_007C276_0_003Ed))]
    [CompilerGenerated]
    internal static Task _003CShowSessionResult_003Eg__LoadSessionResultScene_007C276_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C326 token=0x600C326 RVA=0x9A0F00");
    }

    [Token(Token = "0x600C327")]
    [Address(RVA = "0x9A1040", Offset = "0x99FA40", VA = "0x1809A1040")]
    [CompilerGenerated]
    internal static void _003CComebackToMainMenu_003Eg__MenuSceneLoaded_007C279_0(Scene scene, LoadSceneMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C327 token=0x600C327 RVA=0x9A1040");
    }

    [Token(Token = "0x600C328")]
    [Address(RVA = "0x9A13D0", Offset = "0x99FDD0", VA = "0x1809A13D0")]
    [CompilerGenerated]
    private void _003CComebackToMainMenu_003Eb__279_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C328 token=0x600C328 RVA=0x9A13D0");
    }
}
