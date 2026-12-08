// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using CommonAssets.Scripts.Game;
using EFT.Bots;
using EFT.Game.Spawning;
using EFT.InputSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Insurance;
using EFT.UI.Matchmaker;
using EFT.Utilities;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;
using UnityEngine.LowLevel;

namespace EFT;

[Token(Token = "0x200202B")]
internal abstract class BaseLocalGame<TPlayerOwner> : AbstractGame, EndByExitTrigerScenario.IGame, IGame, EndByTimerScenario.IGame
    where TPlayerOwner : EftGamePlayerOwner
{
    [Token(Token = "0x200202C")]
    private class CustomUpdateTextureStreamingManager
    {
        [Token(Token = "0x600CFEB")]
        public CustomUpdateTextureStreamingManager()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFEB token=0x600CFEB RVA=unavailable");
        }
    }

    [Token(Token = "0x200202D")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400BAF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static PlayerLoopSystem.UpdateFunction _003C0_003E__CustomUpdate;
    }

    [Serializable]
    [Token(Token = "0x200202E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400BAF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400BAF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<float> _003C_003E9__61_0;

        [Token(Token = "0x400BAF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<float> _003C_003E9__61_2;

        [Token(Token = "0x400BAFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<float> _003C_003E9__61_3;

        [Token(Token = "0x400BAFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<float> _003C_003E9__67_0;

        [Token(Token = "0x400BAFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<float> _003C_003E9__67_1;

        [Token(Token = "0x400BAFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<JsonLootItem, bool> _003C_003E9__85_3;

        [Token(Token = "0x400BAFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<JsonLootItem, Item> _003C_003E9__85_0;

        [Token(Token = "0x400BAFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<Item, bool> _003C_003E9__85_1;

        [Token(Token = "0x400BB00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<Item, IEnumerable<ResourceKey>> _003C_003E9__85_2;

        [Token(Token = "0x400BB01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<LootItem, Item> _003C_003E9__93_0;

        [Token(Token = "0x400BB02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<LootableContainer, Item> _003C_003E9__93_1;

        [Token(Token = "0x400BB03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<InsuredProfileItems, string> _003C_003E9__93_2;

        [Token(Token = "0x400BB04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action _003C_003E9__95_1;

        [Token(Token = "0x600CFEC")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFEC token=0x600CFEC RVA=unavailable");
        }

        [Token(Token = "0x600CFED")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFED token=0x600CFED RVA=unavailable");
        }

        [Token(Token = "0x600CFEE")]
        internal float _003CRun_003Eb__61_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFEE token=0x600CFEE RVA=unavailable");
        }

        [Token(Token = "0x600CFEF")]
        internal float _003CRun_003Eb__61_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFEF token=0x600CFEF RVA=unavailable");
        }

        [Token(Token = "0x600CFF0")]
        internal float _003CRun_003Eb__61_3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFF0 token=0x600CFF0 RVA=unavailable");
        }

        [Token(Token = "0x600CFF1")]
        internal float _003CPlayerFactory_003Eb__67_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFF1 token=0x600CFF1 RVA=unavailable");
        }

        [Token(Token = "0x600CFF2")]
        internal float _003CPlayerFactory_003Eb__67_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFF2 token=0x600CFF2 RVA=unavailable");
        }

        [Token(Token = "0x600CFF3")]
        internal bool _003CSpawnLoot_003Eb__85_3(JsonLootItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFF3 token=0x600CFF3 RVA=unavailable");
        }

        [Token(Token = "0x600CFF4")]
        internal Item _003CSpawnLoot_003Eb__85_0(JsonLootItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFF4 token=0x600CFF4 RVA=unavailable");
        }

        [Token(Token = "0x600CFF5")]
        internal bool _003CSpawnLoot_003Eb__85_1(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFF5 token=0x600CFF5 RVA=unavailable");
        }

        [Token(Token = "0x600CFF6")]
        internal IEnumerable<ResourceKey> _003CSpawnLoot_003Eb__85_2(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFF6 token=0x600CFF6 RVA=unavailable");
        }

        [Token(Token = "0x600CFF7")]
        internal Item _003CGetLostInsuredItems_003Eb__93_0(LootItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFF7 token=0x600CFF7 RVA=unavailable");
        }

        [Token(Token = "0x600CFF8")]
        internal Item _003CGetLostInsuredItems_003Eb__93_1(LootableContainer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFF8 token=0x600CFF8 RVA=unavailable");
        }

        [Token(Token = "0x600CFF9")]
        internal string _003CGetLostInsuredItems_003Eb__93_2(InsuredProfileItems item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFF9 token=0x600CFF9 RVA=unavailable");
        }

        [Token(Token = "0x600CFFA")]
        internal void _003CGameEnd_003Eb__95_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFFA token=0x600CFFA RVA=unavailable");
        }
    }

    [Token(Token = "0x200202F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0<TGameType>
        where TGameType : BaseLocalGame<TPlayerOwner>
    {
        [Token(Token = "0x400BB05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TGameType game;

        [Token(Token = "0x400BB06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IInputTree inputTree;

        [Token(Token = "0x400BB07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public InsuranceCompany insurance;

        [Token(Token = "0x400BB08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IEftSession backEndSession;

        [Token(Token = "0x400BB09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public GameUI gameUI;

        [Token(Token = "0x400BB0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public LocationSettings.Location location;

        [Token(Token = "0x600CFFB")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFFB token=0x600CFFB RVA=unavailable");
        }

        [Token(Token = "0x600CFFC")]
        internal TPlayerOwner _003CCreate_003Eb__0(LocalPlayer player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFFC token=0x600CFFC RVA=unavailable");
        }
    }

    [Token(Token = "0x2002030")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass61_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2002031")]
        private struct _003C_003CRun_003Eb__1_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x400BB0D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400BB0E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public AsyncTaskMethodBuilder<LocalPlayer> _003C_003Et__builder;

            [Token(Token = "0x400BB0F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public _003C_003Ec__DisplayClass61_0 _003C_003E4__this;

            [Token(Token = "0x400BB10")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter<LocalPlayer> _003C_003Eu__1;

            [Token(Token = "0x600CFFF")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFFF token=0x600CFFF RVA=unavailable");
            }

            [Token(Token = "0x600D000")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D000 token=0x600D000 RVA=unavailable");
            }
        }

        [Token(Token = "0x400BB0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseLocalGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BB0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ISpawnSystem spawnSystem;

        [Token(Token = "0x600CFFD")]
        public _003C_003Ec__DisplayClass61_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFFD token=0x600CFFD RVA=unavailable");
        }

        [Token(Token = "0x600CFFE")]
        [AsyncStateMachine(typeof(BaseLocalGame<>._003C_003Ec__DisplayClass61_0._003C_003CRun_003Eb__1_003Ed))]
        internal Task<LocalPlayer> _003CRun_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFFE token=0x600CFFE RVA=unavailable");
        }
    }

    [Token(Token = "0x2002032")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass92_0
    {
        [Token(Token = "0x400BB11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseLocalGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BB12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string profileId;

        [Token(Token = "0x400BB13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ExitStatus exitStatus;

        [Token(Token = "0x400BB14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string exitName;

        [Token(Token = "0x400BB15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float delay;

        [Token(Token = "0x600D001")]
        public _003C_003Ec__DisplayClass92_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D001 token=0x600D001 RVA=unavailable");
        }

        [Token(Token = "0x600D002")]
        internal void _003CStop_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D002 token=0x600D002 RVA=unavailable");
        }
    }

    [Token(Token = "0x2002033")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass95_0
    {
        [Token(Token = "0x400BB16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseLocalGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BB17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ExitStatus exitStatus;

        [Token(Token = "0x400BB18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TimeSpan duration;

        [Token(Token = "0x600D003")]
        public _003C_003Ec__DisplayClass95_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D003 token=0x600D003 RVA=unavailable");
        }

        [Token(Token = "0x600D004")]
        internal void _003CGameEnd_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D004 token=0x600D004 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002034")]
    [CompilerGenerated]
    private struct _003CGameEnd_003Ed__95 : IAsyncStateMachine
    {
        [Token(Token = "0x400BB19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BB1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BB1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseLocalGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BB1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ExitStatus exitStatus;

        [Token(Token = "0x400BB1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string exitName;

        [Token(Token = "0x400BB1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private _003C_003Ec__DisplayClass95_0 _003C_003E8__1;

        [Token(Token = "0x400BB1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float delay;

        [Token(Token = "0x400BB20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D005")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D005 token=0x600D005 RVA=unavailable");
        }

        [Token(Token = "0x600D006")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D006 token=0x600D006 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002035")]
    [CompilerGenerated]
    private struct _003CLocalBotsControllerInitialization_003Ed__64 : IAsyncStateMachine
    {
        [Token(Token = "0x400BB21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BB22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x600D007")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D007 token=0x600D007 RVA=unavailable");
        }

        [Token(Token = "0x600D008")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D008 token=0x600D008 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002036")]
    [CompilerGenerated]
    private struct _003CLocalBotsSpawnInitialization_003Ed__63 : IAsyncStateMachine
    {
        [Token(Token = "0x400BB23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BB24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x600D009")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D009 token=0x600D009 RVA=unavailable");
        }

        [Token(Token = "0x600D00A")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D00A token=0x600D00A RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002037")]
    [CompilerGenerated]
    private struct _003CPlayerFactory_003Ed__67 : IAsyncStateMachine
    {
        [Token(Token = "0x400BB25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BB26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<LocalPlayer> _003C_003Et__builder;

        [Token(Token = "0x400BB27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Profile profile;

        [Token(Token = "0x400BB28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IEftSession session;

        [Token(Token = "0x400BB29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public GameWorld gameWorld;

        [Token(Token = "0x400BB2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int playerId;

        [Token(Token = "0x400BB2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Vector3 position;

        [Token(Token = "0x400BB2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Quaternion rotation;

        [Token(Token = "0x400BB2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseLocalGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BB2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Player.EUpdateMode armsUpdateMode;

        [Token(Token = "0x400BB2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ELocalMode localMode;

        [Token(Token = "0x400BB30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<LocalPlayer> _003C_003Eu__1;

        [Token(Token = "0x600D00B")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D00B token=0x600D00B RVA=unavailable");
        }

        [Token(Token = "0x600D00C")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D00C token=0x600D00C RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002038")]
    [CompilerGenerated]
    private struct _003CRun_003Ed__61 : IAsyncStateMachine
    {
        [Token(Token = "0x400BB31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BB32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BB33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseLocalGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BB34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BotControllerSettings botsSettings;

        [Token(Token = "0x400BB35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private LocationSettings.Location _003Clocation_003E5__2;

        [Token(Token = "0x400BB36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400BB37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap2;

        [Token(Token = "0x400BB38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<LocalPlayer> _003C_003Eu__2;

        [Token(Token = "0x600D00D")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D00D token=0x600D00D RVA=unavailable");
        }

        [Token(Token = "0x600D00E")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D00E token=0x600D00E RVA=unavailable");
        }
    }

    [Token(Token = "0x2002039")]
    [CompilerGenerated]
    private sealed class _003CSessionRun_003Ed__72 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400BB39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x400BB3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private object _003C_003E2__current;

        [Token(Token = "0x400BB3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseLocalGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BB3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action runCallback;

        [Token(Token = "0x17001E1B")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600D012")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D012 token=0x600D012 RVA=unavailable"); }
        }

        [Token(Token = "0x17001E1C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D014")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D014 token=0x600D014 RVA=unavailable"); }
        }

        [Token(Token = "0x600D00F")]
        [DebuggerHidden]
        public _003CSessionRun_003Ed__72(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D00F token=0x600D00F RVA=unavailable");
        }

        [Token(Token = "0x600D010")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D010 token=0x600D010 RVA=unavailable");
        }

        [Token(Token = "0x600D011")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D011 token=0x600D011 RVA=unavailable");
        }

        [Token(Token = "0x600D013")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D013 token=0x600D013 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200203A")]
    [CompilerGenerated]
    private struct _003CSpawnLoot_003Ed__85 : IAsyncStateMachine
    {
        [Token(Token = "0x400BB3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BB3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BB3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public LocationSettings.Location location;

        [Token(Token = "0x400BB40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BaseLocalGame<TPlayerOwner> _003C_003E4__this;

        [Token(Token = "0x400BB41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap1;

        [Token(Token = "0x400BB42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private PlayerLoopSystem _003CcurrentLoop_003E5__3;

        [Token(Token = "0x400BB43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private PlayerLoopSystem _003Cparent_003E5__4;

        [Token(Token = "0x400BB44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003Cindex_003E5__5;

        [Token(Token = "0x400BB45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private PlayerLoopSystem[] _003CoriginalSubsystems_003E5__6;

        [Token(Token = "0x400BB46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D015")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D015 token=0x600D015 RVA=unavailable");
        }

        [Token(Token = "0x600D016")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D016 token=0x600D016 RVA=unavailable");
        }
    }

    [Token(Token = "0x400BAD8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _spiritWasUsed;

    [Token(Token = "0x400BAD9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private GameDateTime GameDateTime__BackingField;

    [Token(Token = "0x400BADA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private GameWorld GameWorld__BackingField;

    [Token(Token = "0x400BADB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private LocalPlayer LocalPlayer__BackingField;

    [Token(Token = "0x400BADC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected DateTime SessionStartTime;

    [Token(Token = "0x400BADD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private GameDateTime _backendDateTime;

    [Token(Token = "0x400BADE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private GameUI _gameUI;

    [Token(Token = "0x400BADF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected IEftSession _backEnd;

    [Token(Token = "0x400BAE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private Callback<ExitStatus, TimeSpan, ClientMetrics> _callback;

    [Token(Token = "0x400BAE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private EndByExitTrigerScenario _endByExitTrigerScenario;

    [Token(Token = "0x400BAE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private EndByTimerScenario _endByTimerScenario;

    [Token(Token = "0x400BAE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private Func<Task<LocalPlayer>> _playerFactory;

    [Token(Token = "0x400BAE4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private Func<LocalPlayer, TPlayerOwner> _ownerFactory;

    [Token(Token = "0x400BAE5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected TPlayerOwner _playerOwner;

    [Token(Token = "0x400BAE6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ReleaseProfilerSpikeAnalyser _releaseProfilerSpikeAnalyser;

    [Token(Token = "0x400BAE7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ClientMetricsCollector _metricsCollector;

    [Token(Token = "0x400BAE8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected ClientMetricsEvents _metricsEvents;

    [Token(Token = "0x400BAE9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected LocalRaidSettings _raidSettings;

    [Token(Token = "0x400BAEA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private Action _removeConsoleCommand;

    [Token(Token = "0x400BAEB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private DateTime _localDateTime;

    [Token(Token = "0x400BAEC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private EDateTime _selectedDateTime;

    [Token(Token = "0x400BAED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private string _entryPoint;

    [Token(Token = "0x400BAEE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly Dictionary<string, Player> _players;

    [Token(Token = "0x400BAEF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected SpawnsLogger _spawnsLogger;

    [Token(Token = "0x400BAF0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _nextPlayerId;

    [Token(Token = "0x400BAF1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Dictionary<string, DateTime> _specialTimeResolver;

    [Token(Token = "0x400BAF2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly BotsController BotsController;

    [Token(Token = "0x400BAF3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Profile Profile__BackingField;

    [Token(Token = "0x400BAF4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private LocationSettings.Location Location__BackingField;

    [Token(Token = "0x400BAF5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_UpdateByUnity;

    [Token(Token = "0x17001E0F")]
    public GameDateTime GameDateTime
    {
        [Token(Token = "0x600CFAA")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFAA token=0x600CFAA RVA=unavailable"); }
        [Token(Token = "0x600CFAB")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFAB token=0x600CFAB RVA=unavailable"); }
    }

    [Token(Token = "0x17001E10")]
    protected GameWorld GameWorld
    {
        [Token(Token = "0x600CFAC")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFAC token=0x600CFAC RVA=unavailable"); }
        [Token(Token = "0x600CFAD")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFAD token=0x600CFAD RVA=unavailable"); }
    }

    [Token(Token = "0x17001E11")]
    protected LocalPlayer LocalPlayer
    {
        [Token(Token = "0x600CFAE")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFAE token=0x600CFAE RVA=unavailable"); }
        [Token(Token = "0x600CFAF")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFAF token=0x600CFAF RVA=unavailable"); }
    }

    [Token(Token = "0x17001E12")]
    public TPlayerOwner PlayerOwner
    {
        [Token(Token = "0x600CFB5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFB5 token=0x600CFB5 RVA=unavailable"); }
    }

    [Token(Token = "0x17001E13")]
    protected Profile Profile
    {
        [Token(Token = "0x600CFB6")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFB6 token=0x600CFB6 RVA=unavailable"); }
        [Token(Token = "0x600CFB7")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFB7 token=0x600CFB7 RVA=unavailable"); }
    }

    [Token(Token = "0x17001E14")]
    public LocationSettings.Location Location
    {
        [Token(Token = "0x600CFB8")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFB8 token=0x600CFB8 RVA=unavailable"); }
        [Token(Token = "0x600CFB9")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFB9 token=0x600CFB9 RVA=unavailable"); }
    }

    [Token(Token = "0x17001E15")]
    public override string LocationObjectId
    {
        [Token(Token = "0x600CFBA")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFBA token=0x600CFBA RVA=unavailable"); }
    }

    [Token(Token = "0x17001E16")]
    public override string LocationId
    {
        [Token(Token = "0x600CFBB")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFBB token=0x600CFBB RVA=unavailable"); }
    }

    [Token(Token = "0x17001E17")]
    protected override GameUI GameUi
    {
        [Token(Token = "0x600CFBC")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFBC token=0x600CFBC RVA=unavailable"); }
    }

    [Token(Token = "0x17001E18")]
    protected override string ProfileId
    {
        [Token(Token = "0x600CFBD")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFBD token=0x600CFBD RVA=unavailable"); }
    }

    [Token(Token = "0x17001E19")]
    protected override int RaidID
    {
        [Token(Token = "0x600CFBE")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFBE token=0x600CFBE RVA=unavailable"); }
    }

    [Token(Token = "0x17001E1A")]
    public List<Player> AllPlayers
    {
        [Token(Token = "0x600CFCD")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFCD token=0x600CFCD RVA=unavailable"); }
    }

    [Token(Token = "0x14000265")]
    public event Action UpdateByUnity
    {
        [Token(Token = "0x600CFCB")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFCB token=0x600CFCB RVA=unavailable"); }
        [Token(Token = "0x600CFCC")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFCC token=0x600CFCC RVA=unavailable"); }
    }

    [Token(Token = "0x600CFB0")]
    protected static TGameType Create<TGameType>(
        IInputTree inputTree,
        Profile profile,
        GameWorld gameWorld,
        GameDateTime backendDateTime,
        InsuranceCompany insurance,
        GameUI gameUI,
        LocationSettings.Location location,
        TimeAndWeatherSettings timeAndWeather,
        WavesSettings wavesSettings,
        EDateTime dateTime,
        Callback<ExitStatus, TimeSpan, ClientMetrics> callback,
        float fixedDeltaTime,
        EUpdateQueue updateQueue,
        IEftSession backEndSession,
        TimeSpan? sessionTime,
        ClientMetricsEvents metricsEvents,
        ClientMetricsCollector metricsCollector,
        LocalRaidSettings raidSettings
    )
        where TGameType : BaseLocalGame<TPlayerOwner>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFB0 token=0x600CFB0 RVA=unavailable");
    }

    [Token(Token = "0x600CFB1")]
    private static void ModifyBotsOnLoaction<TGameType>(LocationSettings.Location location, WavesSettings wavesSettings)
        where TGameType : BaseLocalGame<TPlayerOwner>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFB1 token=0x600CFB1 RVA=unavailable");
    }

    [Token(Token = "0x600CFB2")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFB2 token=0x600CFB2 RVA=unavailable");
    }

    [Token(Token = "0x600CFB3")]
    protected virtual void CreateSpawnLogger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFB3 token=0x600CFB3 RVA=unavailable");
    }

    [Token(Token = "0x600CFB4")]
    private void InitWeather(TimeAndWeatherSettings timeAndWeather)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFB4 token=0x600CFB4 RVA=unavailable");
    }

    [Token(Token = "0x600CFBF")]
    [AsyncStateMachine(typeof(BaseLocalGame<>._003CRun_003Ed__61))]
    internal Task Run(BotControllerSettings botsSettings, string backendUrl, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFBF token=0x600CFBF RVA=unavailable");
    }

    [Token(Token = "0x600CFC0")]
    private void UpdateShotStatistic(Item item, Ammo ammo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFC0 token=0x600CFC0 RVA=unavailable");
    }

    [Token(Token = "0x600CFC1")]
    [AsyncStateMachine(typeof(BaseLocalGame<>._003CLocalBotsSpawnInitialization_003Ed__63))]
    protected virtual Task LocalBotsSpawnInitialization()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFC1 token=0x600CFC1 RVA=unavailable");
    }

    [Token(Token = "0x600CFC2")]
    [AsyncStateMachine(typeof(BaseLocalGame<>._003CLocalBotsControllerInitialization_003Ed__64))]
    protected virtual Task LocalBotsControllerInitialization(BotControllerSettings controllerSettings, ISpawnSystem spawnSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFC2 token=0x600CFC2 RVA=unavailable");
    }

    [Token(Token = "0x600CFC3")]
    private Task PrepareSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFC3 token=0x600CFC3 RVA=unavailable");
    }

    [Token(Token = "0x600CFC4")]
    protected abstract IEnumerator InitSessionUI();

    [Token(Token = "0x600CFC5")]
    [AsyncStateMachine(typeof(BaseLocalGame<>._003CPlayerFactory_003Ed__67))]
    protected virtual Task<LocalPlayer> PlayerFactory(
        GameWorld gameWorld,
        int playerId,
        Vector3 position,
        Quaternion rotation,
        string layerName,
        string prefix,
        EPointOfView pointOfView,
        Profile profile,
        bool aiControl,
        EUpdateQueue updateQueue,
        Player.EUpdateMode armsUpdateMode,
        Player.EUpdateMode bodyUpdateMode,
        CharacterControllerSpawner.Mode characterControllerMode,
        Func<float> getSensitivity,
        Func<float> getAimingSensitivity,
        IStatisticsManager statisticsManager,
        IEftSession session,
        ELocalMode localMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFC5 token=0x600CFC5 RVA=unavailable");
    }

    [Token(Token = "0x600CFC6")]
    private void UploadLocationToCache(string backendUrl, string locationId, int variantId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFC6 token=0x600CFC6 RVA=unavailable");
    }

    [Token(Token = "0x600CFC7")]
    private Task<LocationSettings.Location> LoadLocation(string backendUrl)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFC7 token=0x600CFC7 RVA=unavailable");
    }

    [Token(Token = "0x600CFC8")]
    private void OnStatusChangedHandler(ExfiltrationPoint point, EExfiltrationStatus prevStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFC8 token=0x600CFC8 RVA=unavailable");
    }

    [Token(Token = "0x600CFC9")]
    protected virtual void LocalLeaveGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFC9 token=0x600CFC9 RVA=unavailable");
    }

    [Token(Token = "0x600CFCA")]
    [IteratorStateMachine(typeof(BaseLocalGame<>._003CSessionRun_003Ed__72))]
    protected virtual IEnumerator SessionRun(Action runCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFCA token=0x600CFCA RVA=unavailable");
    }

    [Token(Token = "0x600CFCE")]
    protected virtual void SessionRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFCE token=0x600CFCE RVA=unavailable");
    }

    [Token(Token = "0x600CFCF")]
    public void StartGameTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFCF token=0x600CFCF RVA=unavailable");
    }

    [Token(Token = "0x600CFD0")]
    protected virtual void Spawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFD0 token=0x600CFD0 RVA=unavailable");
    }

    [Token(Token = "0x600CFD1")]
    private void InitiateGameStopping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFD1 token=0x600CFD1 RVA=unavailable");
    }

    [Token(Token = "0x600CFD2")]
    private static bool ReplaceSystem<T>(ref PlayerLoopSystem system, PlayerLoopSystem replacement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFD2 token=0x600CFD2 RVA=unavailable");
    }

    [Token(Token = "0x600CFD3")]
    private static void CustomUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFD3 token=0x600CFD3 RVA=unavailable");
    }

    [Token(Token = "0x600CFD4")]
    [AsyncStateMachine(typeof(BaseLocalGame<>._003CSpawnLoot_003Ed__85))]
    private Task SpawnLoot(LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFD4 token=0x600CFD4 RVA=unavailable");
    }

    [Token(Token = "0x600CFD5")]
    private void EFT_002EEndByTimerScenario_002EIGame_002EStopGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFD5 token=0x600CFD5 RVA=unavailable");
    }

    [Token(Token = "0x600CFD6")]
    public void ItemPlaced(DroppedItem droppedItem, string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFD6 token=0x600CFD6 RVA=unavailable");
    }

    [Token(Token = "0x600CFD7")]
    public Task BotDespawn(BotOwner botOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFD7 token=0x600CFD7 RVA=unavailable");
    }

    [Token(Token = "0x600CFD8")]
    public void ItemRemoved(DroppedItem droppedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFD8 token=0x600CFD8 RVA=unavailable");
    }

    [Token(Token = "0x600CFD9")]
    private Task CommonAssets_002EScripts_002EGame_002EEndByExitTrigerScenario_002EIGame_002EStopSession(
        string profileId,
        ExitStatus exitStatus,
        string exitName
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFD9 token=0x600CFD9 RVA=unavailable");
    }

    [Token(Token = "0x600CFDA")]
    private Task CommonAssets_002EScripts_002EGame_002EEndByExitTrigerScenario_002EIGame_002EStopSession(
        int playerRaidId,
        ExitStatus exitStatus,
        string exitName
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFDA token=0x600CFDA RVA=unavailable");
    }

    [Token(Token = "0x600CFDB")]
    public virtual void Stop(string profileId, ExitStatus exitStatus, string exitName, float delay = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFDB token=0x600CFDB RVA=unavailable");
    }

    [Token(Token = "0x600CFDC")]
    private FlatItem[] GetLostInsuredItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFDC token=0x600CFDC RVA=unavailable");
    }

    [Token(Token = "0x600CFDD")]
    private Dictionary<string, FlatItem[]> GetTransferItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFDD token=0x600CFDD RVA=unavailable");
    }

    [Token(Token = "0x600CFDE")]
    [AsyncStateMachine(typeof(BaseLocalGame<>._003CGameEnd_003Ed__95))]
    private Task GameEnd(string profileId, ExitStatus exitStatus, string exitName, float delay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFDE token=0x600CFDE RVA=unavailable");
    }

    [Token(Token = "0x600CFDF")]
    protected virtual ClientMetrics CollectMetrics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFDF token=0x600CFDF RVA=unavailable");
    }

    [Token(Token = "0x600CFE0")]
    protected override void SetMatchmakerStatus(EMatchingStage stage, [Optional] float? progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFE0 token=0x600CFE0 RVA=unavailable");
    }

    [Token(Token = "0x600CFE1")]
    public virtual void CleanUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFE1 token=0x600CFE1 RVA=unavailable");
    }

    [Token(Token = "0x600CFE2")]
    protected static void CleanUp(IDictionary<string, Player> players)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFE2 token=0x600CFE2 RVA=unavailable");
    }

    [Token(Token = "0x600CFE3")]
    protected int NextPlayerId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFE3 token=0x600CFE3 RVA=unavailable");
    }

    [Token(Token = "0x600CFE4")]
    protected BaseLocalGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFE4 token=0x600CFE4 RVA=unavailable");
    }

    [Token(Token = "0x600CFE5")]
    private GameObject EFT_002EIGame_002Eget_gameObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFE5 token=0x600CFE5 RVA=unavailable");
    }

    [Token(Token = "0x600CFE6")]
    [CompilerGenerated]
    internal static Task<LocationSettings.Location> _003CLoadLocation_003Eg__Parse_007C69_0(UnparsedData unparsedData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFE6 token=0x600CFE6 RVA=unavailable");
    }

    [Token(Token = "0x600CFE7")]
    [CompilerGenerated]
    private bool _003COnStatusChangedHandler_003Eb__70_0(Player x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFE7 token=0x600CFE7 RVA=unavailable");
    }

    [Token(Token = "0x600CFE8")]
    [CompilerGenerated]
    private void _003CLocalLeaveGame_003Eb__71_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFE8 token=0x600CFE8 RVA=unavailable");
    }

    [Token(Token = "0x600CFE9")]
    [CompilerGenerated]
    private void _003CSpawn_003Eg__Action_007C80_0(EDamageType controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFE9 token=0x600CFE9 RVA=unavailable");
    }

    [Token(Token = "0x600CFEA")]
    [CompilerGenerated]
    private void _003CSpawnLoot_003Eb__85_4(InitLevelProgress p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CFEA token=0x600CFEA RVA=unavailable");
    }
}
