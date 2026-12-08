// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001896")]
public abstract class BotSpawner : ITokenGetter
{
    [Serializable]
    [Token(Token = "0x2001897")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4009262")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4009263")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Player, bool> _003C_003E9__58_0;

        [Token(Token = "0x6009CFE")]
        [Address(RVA = "0x2570B00", Offset = "0x256F500", VA = "0x182570B00")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CFE token=0x6009CFE RVA=0x2570B00");
        }

        [Token(Token = "0x6009CFF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CFF token=0x6009CFF RVA=0x6C2000");
        }

        [Token(Token = "0x6009D00")]
        [Address(RVA = "0x2570BA0", Offset = "0x256F5A0", VA = "0x182570BA0")]
        internal bool _003CGetAllBossPLayers_003Eb__58_0(Player x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D00 token=0x6009D00 RVA=0x2570BA0");
        }
    }

    [Token(Token = "0x2001898")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass102_0
    {
        [Token(Token = "0x4009264")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotSpawner _003C_003E4__this;

        [Token(Token = "0x4009265")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BotCreationData data;

        [Token(Token = "0x4009266")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action<BotOwner> callback;

        [Token(Token = "0x4009267")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool shallBeGroup;

        [Token(Token = "0x4009268")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Stopwatch stopWatch;

        [Token(Token = "0x6009D01")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass102_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D01 token=0x6009D01 RVA=0x6C2000");
        }

        [Token(Token = "0x6009D02")]
        [Address(RVA = "0x2570C00", Offset = "0x256F600", VA = "0x182570C00")]
        internal void _003CActivateBotFromPool_003Eb__0(BotOwner bot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D02 token=0x6009D02 RVA=0x2570C00");
        }
    }

    [Token(Token = "0x2001899")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass60_0
    {
        [Token(Token = "0x4009269")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool canBeSnipe;

        [Token(Token = "0x6009D03")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass60_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D03 token=0x6009D03 RVA=0x6C2000");
        }

        [Token(Token = "0x6009D04")]
        [Address(RVA = "0x2570C50", Offset = "0x256F650", VA = "0x182570C50")]
        internal bool _003CGetRandomBotZone_003Eb__0(BotZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D04 token=0x6009D04 RVA=0x2570C50");
        }
    }

    [Token(Token = "0x200189A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass61_0
    {
        [Token(Token = "0x400926A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string profileId;

        [Token(Token = "0x6009D05")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass61_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D05 token=0x6009D05 RVA=0x6C2000");
        }

        [Token(Token = "0x6009D06")]
        [Address(RVA = "0x2570C80", Offset = "0x256F680", VA = "0x182570C80")]
        internal bool _003CGetBotDebugData_003Eb__0(BotOwner x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D06 token=0x6009D06 RVA=0x2570C80");
        }

        [Token(Token = "0x6009D07")]
        [Address(RVA = "0x2570CE0", Offset = "0x256F6E0", VA = "0x182570CE0")]
        internal bool _003CGetBotDebugData_003Eb__1(Player x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D07 token=0x6009D07 RVA=0x2570CE0");
        }
    }

    [Token(Token = "0x200189B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass67_0
    {
        [Token(Token = "0x400926B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SpawnWave wave;

        [Token(Token = "0x6009D08")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass67_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D08 token=0x6009D08 RVA=0x6C2000");
        }

        [Token(Token = "0x6009D09")]
        [Address(RVA = "0x2570D50", Offset = "0x256F750", VA = "0x182570D50")]
        internal bool _003CActivateBotsByWave_003Eb__0(BotZone zone)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D09 token=0x6009D09 RVA=0x2570D50");
        }
    }

    [Token(Token = "0x200189C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass79_0
    {
        [Token(Token = "0x400926C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string name;

        [Token(Token = "0x6009D0A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass79_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D0A token=0x6009D0A RVA=0x6C2000");
        }

        [Token(Token = "0x6009D0B")]
        [Address(RVA = "0x1507A10", Offset = "0x1506410", VA = "0x181507A10")]
        internal bool _003CGetZoneByName_003Eb__0(BotZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D0B token=0x6009D0B RVA=0x1507A10");
        }
    }

    [Token(Token = "0x200189D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass82_0
    {
        [Token(Token = "0x400926D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool canBeSnipe;

        [Token(Token = "0x6009D0C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass82_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D0C token=0x6009D0C RVA=0x6C2000");
        }

        [Token(Token = "0x6009D0D")]
        [Address(RVA = "0x2570C50", Offset = "0x256F650", VA = "0x182570C50")]
        internal bool _003CSpawnZones_003Eb__0(BotZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D0D token=0x6009D0D RVA=0x2570C50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200189E")]
    [CompilerGenerated]
    private struct _003CActivateBots_003Ed__99 : IAsyncStateMachine
    {
        [Token(Token = "0x400926E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400926F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009270")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotCreationData data;

        [Token(Token = "0x4009271")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public List<ISpawnPoint> spawnPoints;

        [Token(Token = "0x4009272")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BotSpawner _003C_003E4__this;

        [Token(Token = "0x4009273")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4009274")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public BotZone botZone;

        [Token(Token = "0x4009275")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Action<BotOwner> callback;

        [Token(Token = "0x4009276")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public BotSpawnBossAndGroupParams bossAndGroup;

        [Token(Token = "0x4009277")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x52")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6009D0E")]
        [Address(RVA = "0x2570DD0", Offset = "0x256F7D0", VA = "0x182570DD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D0E token=0x6009D0E RVA=0x2570DD0");
        }

        [Token(Token = "0x6009D0F")]
        [Address(RVA = "0x25715E0", Offset = "0x256FFE0", VA = "0x1825715E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D0F token=0x6009D0F RVA=0x25715E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200189F")]
    [CompilerGenerated]
    private struct _003CActivateBotsByWave_003Ed__67 : IAsyncStateMachine
    {
        [Token(Token = "0x4009278")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009279")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400927A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SpawnWave wave;

        [Token(Token = "0x400927B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotSpawner _003C_003E4__this;

        [Token(Token = "0x400927C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass67_0 _003C_003E8__1;

        [Token(Token = "0x400927D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private bool _003CisFreeSpawn_003E5__2;

        [Token(Token = "0x400927E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IGetProfileData _003Cdata_003E5__3;

        [Token(Token = "0x400927F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<BotCreationData> _003C_003Eu__1;

        [Token(Token = "0x6009D10")]
        [Address(RVA = "0x2571640", Offset = "0x2570040", VA = "0x182571640", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D10 token=0x6009D10 RVA=0x2571640");
        }

        [Token(Token = "0x6009D11")]
        [Address(RVA = "0x25724F0", Offset = "0x2570EF0", VA = "0x1825724F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D11 token=0x6009D11 RVA=0x25724F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20018A0")]
    [CompilerGenerated]
    private struct _003CActivateBotsWithoutWave_003Ed__66 : IAsyncStateMachine
    {
        [Token(Token = "0x4009280")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009281")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009282")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IGetProfileData data;

        [Token(Token = "0x4009283")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotSpawner _003C_003E4__this;

        [Token(Token = "0x4009284")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int count;

        [Token(Token = "0x4009285")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<BotCreationData> _003C_003Eu__1;

        [Token(Token = "0x6009D12")]
        [Address(RVA = "0x2572550", Offset = "0x2570F50", VA = "0x182572550", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D12 token=0x6009D12 RVA=0x2572550");
        }

        [Token(Token = "0x6009D13")]
        [Address(RVA = "0x2572880", Offset = "0x2571280", VA = "0x182572880", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D13 token=0x6009D13 RVA=0x2572880");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20018A1")]
    [CompilerGenerated]
    private struct _003CDebugSpawnAnyway_003Ed__75 : IAsyncStateMachine
    {
        [Token(Token = "0x4009286")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009287")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009288")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotSpawner _003C_003E4__this;

        [Token(Token = "0x4009289")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private BotZone _003CrndZone_003E5__2;

        [Token(Token = "0x400928A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private SpawnPointMarker _003CrndBorn_003E5__3;

        [Token(Token = "0x400928B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<BotCreationData> _003C_003Eu__1;

        [Token(Token = "0x6009D14")]
        [Address(RVA = "0x25728E0", Offset = "0x25712E0", VA = "0x1825728E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D14 token=0x6009D14 RVA=0x25728E0");
        }

        [Token(Token = "0x6009D15")]
        [Address(RVA = "0x2572FC0", Offset = "0x25719C0", VA = "0x182572FC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D15 token=0x6009D15 RVA=0x2572FC0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20018A2")]
    [CompilerGenerated]
    private struct _003CSpawnAndActivateNowDebugClient_003Ed__95 : IAsyncStateMachine
    {
        [Token(Token = "0x400928C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400928D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400928E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DebugBotProfileChooser profileType;

        [Token(Token = "0x400928F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotSpawner _003C_003E4__this;

        [Token(Token = "0x4009290")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public EPlayerSide side;

        [Token(Token = "0x4009291")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BotZone zone;

        [Token(Token = "0x4009292")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public bool ignoreConditions;

        [Token(Token = "0x4009293")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Profile> _003C_003Eu__1;

        [Token(Token = "0x4009294")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x4009295")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<BotCreationData> _003C_003Eu__3;

        [Token(Token = "0x6009D16")]
        [Address(RVA = "0x2573020", Offset = "0x2571A20", VA = "0x182573020", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D16 token=0x6009D16 RVA=0x2573020");
        }

        [Token(Token = "0x6009D17")]
        [Address(RVA = "0x2573EC0", Offset = "0x25728C0", VA = "0x182573EC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D17 token=0x6009D17 RVA=0x2573EC0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20018A3")]
    [CompilerGenerated]
    private struct _003CSpawnAndActivateNowDebugFromLocalFilesServer_003Ed__96 : IAsyncStateMachine
    {
        [Token(Token = "0x4009296")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009297")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x6009D18")]
        [Address(RVA = "0x2573F20", Offset = "0x2572920", VA = "0x182573F20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D18 token=0x6009D18 RVA=0x2573F20");
        }

        [Token(Token = "0x6009D19")]
        [Address(RVA = "0x2573FC0", Offset = "0x25729C0", VA = "0x182573FC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D19 token=0x6009D19 RVA=0x2573FC0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20018A4")]
    [CompilerGenerated]
    private struct _003CSpawnAndActivateNowDebugServer_003Ed__97 : IAsyncStateMachine
    {
        [Token(Token = "0x4009298")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009299")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400929A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WildSpawnType profileType;

        [Token(Token = "0x400929B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public BotDifficulty botDifficulty;

        [Token(Token = "0x400929C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool forcedSpawn;

        [Token(Token = "0x400929D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BotSpawner _003C_003E4__this;

        [Token(Token = "0x400929E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public EPlayerSide side;

        [Token(Token = "0x400929F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public BotZone zone;

        [Token(Token = "0x40092A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<BotCreationData> _003C_003Eu__1;

        [Token(Token = "0x6009D1A")]
        [Address(RVA = "0x2574020", Offset = "0x2572A20", VA = "0x182574020", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D1A token=0x6009D1A RVA=0x2574020");
        }

        [Token(Token = "0x6009D1B")]
        [Address(RVA = "0x2574890", Offset = "0x2573290", VA = "0x182574890", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D1B token=0x6009D1B RVA=0x2574890");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20018A5")]
    [CompilerGenerated]
    private struct _003CSpawnBotBTR_003Ed__70 : IAsyncStateMachine
    {
        [Token(Token = "0x40092A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40092A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40092A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotSpawner _003C_003E4__this;

        [Token(Token = "0x40092A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6009D1C")]
        [Address(RVA = "0x25748F0", Offset = "0x25732F0", VA = "0x1825748F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D1C token=0x6009D1C RVA=0x25748F0");
        }

        [Token(Token = "0x6009D1D")]
        [Address(RVA = "0x2574C40", Offset = "0x2573640", VA = "0x182574C40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D1D token=0x6009D1D RVA=0x2574C40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20018A6")]
    [CompilerGenerated]
    private struct _003CSpawnBotByTypeForce_003Ed__71 : IAsyncStateMachine
    {
        [Token(Token = "0x40092A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40092A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40092A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotSpawner _003C_003E4__this;

        [Token(Token = "0x40092A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public WildSpawnType botType;

        [Token(Token = "0x40092A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public BotDifficulty dif;

        [Token(Token = "0x40092AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BotSpawnParams spawnParams;

        [Token(Token = "0x40092AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public int count;

        [Token(Token = "0x40092AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private BotZone _003CbotZone_003E5__2;

        [Token(Token = "0x40092AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<BotCreationData> _003C_003Eu__1;

        [Token(Token = "0x6009D1E")]
        [Address(RVA = "0x2574CA0", Offset = "0x25736A0", VA = "0x182574CA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D1E token=0x6009D1E RVA=0x2574CA0");
        }

        [Token(Token = "0x6009D1F")]
        [Address(RVA = "0x2575130", Offset = "0x2573B30", VA = "0x182575130", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009D1F token=0x6009D1F RVA=0x2575130");
        }
    }

    [Token(Token = "0x4009246")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public readonly BotBossSpawn BossSpawner;

    [Token(Token = "0x4009247")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected readonly BotsList _bots;

    [Token(Token = "0x4009248")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    protected BotZone[] _allBotZones;

    [Token(Token = "0x4009249")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    protected HashSet<BotZone> _openedZones;

    [Token(Token = "0x400924A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    protected Dictionary<PatrolPoint, BotZone> _zonesPatrols;

    [Token(Token = "0x400924B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    protected Dictionary<PatrolPoint, BotZone> _zonesPatrolsSnipe;

    [Token(Token = "0x400924C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    protected readonly SpawnDelaysService SpawnDelaysService;

    [Token(Token = "0x400924D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    protected readonly List<Player> _allPlayers;

    [Token(Token = "0x400924E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private bool _gameEnd;

    [Token(Token = "0x400924F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x51")]
    private bool _freeForAll;

    [Token(Token = "0x4009250")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly IBotCreator _botCreator;

    [Token(Token = "0x4009251")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly DeadBodiesController _deadBodiesController;

    [Token(Token = "0x4009252")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private ISpawnSystem _spawnSystem;

    [Token(Token = "0x4009253")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private int _allBotsCount;

    [Token(Token = "0x4009254")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    private int _followersBotsCount;

    [Token(Token = "0x4009255")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private int _bossBotsCount;

    [Token(Token = "0x4009256")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    private int _inSpawnProcess;

    [Token(Token = "0x4009257")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private int _prevBotId;

    [Token(Token = "0x4009258")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly HashSet<string> _deletedPlayers;

    [Token(Token = "0x4009259")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly HashSet<string> _addedPlayers;

    [Token(Token = "0x400925A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private readonly HashSet<WildSpawnType> _blockedRoles;

    [Token(Token = "0x400925B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private readonly CancellationTokenSource _cancellationTokenSource;

    [Token(Token = "0x400925C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Action<BotOwner> m_OnBotCreated;

    [Token(Token = "0x400925D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action<BotOwner> m_OnBotRemoved;

    [Token(Token = "0x400925E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private Action<SpawnedWave> m_OnSpawnedWave;

    [Token(Token = "0x400925F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private int MaxBots__BackingField;

    [Token(Token = "0x4009260")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private readonly BotZoneGroupsDictionary Groups__BackingField;

    [Token(Token = "0x4009261")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private readonly IBotGame BotGame__BackingField;

    [Token(Token = "0x17001806")]
    public int MaxBots
    {
        [Token(Token = "0x6009CBC")]
        [Address(RVA = "0x7299B0", Offset = "0x7283B0", VA = "0x1807299B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009CBC nativeRVA=0x7299B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxBots__BackingField;
        }
        [Token(Token = "0x6009CBD")]
        [Address(RVA = "0x7299C0", Offset = "0x7283C0", VA = "0x1807299C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06009CBD nativeRVA=0x7299C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxBots__BackingField = value;
        }
    }

    [Token(Token = "0x17001807")]
    public BotZoneGroupsDictionary Groups
    {
        [Token(Token = "0x6009CBE")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009CBE nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Groups__BackingField;
        }
    }

    [Token(Token = "0x17001808")]
    public IBotGame BotGame
    {
        [Token(Token = "0x6009CBF")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009CBF nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotGame__BackingField;
        }
    }

    [Token(Token = "0x17001809")]
    public bool IsProfilesLoaded
    {
        [Token(Token = "0x6009CC0")]
        [Address(RVA = "0x2566C90", Offset = "0x2565690", VA = "0x182566C90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CC0 token=0x6009CC0 RVA=0x2566C90"); }
    }

    [Token(Token = "0x1700180A")]
    public int AllBotsWithLoaded
    {
        [Token(Token = "0x6009CC1")]
        [Address(RVA = "0x2566CE0", Offset = "0x25656E0", VA = "0x182566CE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CC1 token=0x6009CC1 RVA=0x2566CE0"); }
    }

    [Token(Token = "0x1700180B")]
    public int AliveAndLoadingBotsCount
    {
        [Token(Token = "0x6009CC2")]
        [Address(RVA = "0x2566CF0", Offset = "0x25656F0", VA = "0x182566CF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CC2 token=0x6009CC2 RVA=0x2566CF0"); }
    }

    [Token(Token = "0x1700180C")]
    public int AllBotsWithDelayed
    {
        [Token(Token = "0x6009CC3")]
        [Address(RVA = "0x2566D40", Offset = "0x2565740", VA = "0x182566D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CC3 token=0x6009CC3 RVA=0x2566D40"); }
    }

    [Token(Token = "0x1700180D")]
    public int BotsDelayed
    {
        [Token(Token = "0x6009CC4")]
        [Address(RVA = "0x2566E00", Offset = "0x2565800", VA = "0x182566E00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CC4 token=0x6009CC4 RVA=0x2566E00"); }
    }

    [Token(Token = "0x1700180E")]
    public int PlayersCount
    {
        [Token(Token = "0x6009CC5")]
        [Address(RVA = "0x2566E70", Offset = "0x2565870", VA = "0x182566E70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CC5 token=0x6009CC5 RVA=0x2566E70"); }
    }

    [Token(Token = "0x140001A3")]
    public event Action<BotOwner> OnBotCreated
    {
        [Token(Token = "0x6009CB6")]
        [Address(RVA = "0x25665D0", Offset = "0x2564FD0", VA = "0x1825665D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CB6 token=0x6009CB6 RVA=0x25665D0"); }
        [Token(Token = "0x6009CB7")]
        [Address(RVA = "0x25666F0", Offset = "0x25650F0", VA = "0x1825666F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CB7 token=0x6009CB7 RVA=0x25666F0"); }
    }

    [Token(Token = "0x140001A4")]
    public event Action<BotOwner> OnBotRemoved
    {
        [Token(Token = "0x6009CB8")]
        [Address(RVA = "0x2566810", Offset = "0x2565210", VA = "0x182566810")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CB8 token=0x6009CB8 RVA=0x2566810"); }
        [Token(Token = "0x6009CB9")]
        [Address(RVA = "0x2566930", Offset = "0x2565330", VA = "0x182566930")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CB9 token=0x6009CB9 RVA=0x2566930"); }
    }

    [Token(Token = "0x140001A5")]
    public event Action<SpawnedWave> OnSpawnedWave
    {
        [Token(Token = "0x6009CBA")]
        [Address(RVA = "0x2566A50", Offset = "0x2565450", VA = "0x182566A50")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CBA token=0x6009CBA RVA=0x2566A50"); }
        [Token(Token = "0x6009CBB")]
        [Address(RVA = "0x2566B70", Offset = "0x2565570", VA = "0x182566B70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CBB token=0x6009CBB RVA=0x2566B70"); }
    }

    [Token(Token = "0x6009CC6")]
    [Address(RVA = "0x2566EC0", Offset = "0x25658C0", VA = "0x182566EC0")]
    protected BotSpawner(
        IBotCreator botCreator,
        IBotGame game,
        BotZone[] botZones,
        BotsList bots,
        ISpawnSystem spawnSystem,
        int maxBots,
        bool freeForAll,
        Dictionary<PatrolPoint, BotZone> allZonesPatrols,
        string openZones
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CC6 token=0x6009CC6 RVA=0x2566EC0");
    }

    [Token(Token = "0x6009CC7")]
    [Address(RVA = "0x25679E0", Offset = "0x25663E0", VA = "0x1825679E0")]
    public void AddZoneToPossibleZones(BotZone zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CC7 token=0x6009CC7 RVA=0x25679E0");
    }

    [Token(Token = "0x6009CC8")]
    [Address(RVA = "0x2567CA0", Offset = "0x25666A0", VA = "0x182567CA0")]
    public void RemoveZoneToPossibleZones(BotZone zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CC8 token=0x6009CC8 RVA=0x2567CA0");
    }

    [Token(Token = "0x6009CC9")]
    [Address(RVA = "0x2567F30", Offset = "0x2566930", VA = "0x182567F30")]
    public bool CanSpawnRole(IGetProfileData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CC9 token=0x6009CC9 RVA=0x2567F30");
    }

    [Token(Token = "0x6009CCA")]
    [Address(RVA = "0x2568230", Offset = "0x2566C30", VA = "0x182568230")]
    public void SetBlockedRoles(string[] resultExcludedBosses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CCA token=0x6009CCA RVA=0x2568230");
    }

    [Token(Token = "0x6009CCB")]
    [Address(RVA = "0x25685F0", Offset = "0x2566FF0", VA = "0x1825685F0")]
    public List<Player> GetAllBossPLayers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CCB token=0x6009CCB RVA=0x25685F0");
    }

    [Token(Token = "0x6009CCC")]
    [Address(RVA = "0x25687D0", Offset = "0x25671D0", VA = "0x1825687D0")]
    public Player GetPlayer(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CCC token=0x6009CCC RVA=0x25687D0");
    }

    [Token(Token = "0x6009CCD")]
    [Address(RVA = "0x2568850", Offset = "0x2567250", VA = "0x182568850")]
    public BotZone GetRandomBotZone(bool canBeSnipe)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CCD token=0x6009CCD RVA=0x2568850");
    }

    [Token(Token = "0x6009CCE")]
    [Address(RVA = "0x2568AD0", Offset = "0x25674D0", VA = "0x182568AD0")]
    public DebugBotStruct GetBotDebugData(IPlayer currentPlayer, string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CCE token=0x6009CCE RVA=0x2568AD0");
    }

    [Token(Token = "0x6009CCF")]
    [Address(RVA = "0x25690D0", Offset = "0x2567AD0", VA = "0x1825690D0")]
    public DebugBotSpawnStruct GetDebugSpawnsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CCF token=0x6009CCF RVA=0x25690D0");
    }

    [Token(Token = "0x6009CD0")]
    [Address(RVA = "0x2569270", Offset = "0x2567C70", VA = "0x182569270")]
    public BotsGroup GetGroupAndSetEnemies(BotOwner bot, BotZone zone, BotSpawnBossAndGroupParams spawnBossGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CD0 token=0x6009CD0 RVA=0x2569270");
    }

    [Token(Token = "0x6009CD1")]
    [Address(RVA = "0x25696E0", Offset = "0x25680E0", VA = "0x1825696E0")]
    public BotsGroup CreateNewGroup(BotOwner bot, BotZone zone, bool isBossOrFollower = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CD1 token=0x6009CD1 RVA=0x25696E0");
    }

    [Token(Token = "0x6009CD2")]
    [Address(RVA = "0x2569820", Offset = "0x2568220", VA = "0x182569820")]
    public void ActivateBotsByWave(BossLocationSpawn wave)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CD2 token=0x6009CD2 RVA=0x2569820");
    }

    [Token(Token = "0x6009CD3")]
    [Address(RVA = "0x2569A30", Offset = "0x2568430", VA = "0x182569A30")]
    [AsyncStateMachine(typeof(_003CActivateBotsWithoutWave_003Ed__66))]
    public Task ActivateBotsWithoutWave(int count, IGetProfileData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CD3 token=0x6009CD3 RVA=0x2569A30");
    }

    [Token(Token = "0x6009CD4")]
    [Address(RVA = "0x2569C50", Offset = "0x2568650", VA = "0x182569C50")]
    [AsyncStateMachine(typeof(_003CActivateBotsByWave_003Ed__67))]
    public Task ActivateBotsByWave(SpawnWave wave)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CD4 token=0x6009CD4 RVA=0x2569C50");
    }

    [Token(Token = "0x6009CD5")]
    [Address(RVA = "0x2569E60", Offset = "0x2568860", VA = "0x182569E60")]
    public void CheckOnMax(int wantSpawn, out int toDelay, out int toSpawn, bool calcOnlySimpleBots = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CD5 token=0x6009CD5 RVA=0x2569E60");
    }

    [Token(Token = "0x6009CD6")]
    [Address(RVA = "0x256A4B0", Offset = "0x2568EB0", VA = "0x18256A4B0")]
    public BotZone GetClosestZone(Vector3 position, out float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CD6 token=0x6009CD6 RVA=0x256A4B0");
    }

    [Token(Token = "0x6009CD7")]
    [Address(RVA = "0x256A4F0", Offset = "0x2568EF0", VA = "0x18256A4F0")]
    [AsyncStateMachine(typeof(_003CSpawnBotBTR_003Ed__70))]
    public Task SpawnBotBTR()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CD7 token=0x6009CD7 RVA=0x256A4F0");
    }

    [Token(Token = "0x6009CD8")]
    [Address(RVA = "0x256A6A0", Offset = "0x25690A0", VA = "0x18256A6A0")]
    [AsyncStateMachine(typeof(_003CSpawnBotByTypeForce_003Ed__71))]
    public Task SpawnBotByTypeForce(int count, WildSpawnType botType, BotDifficulty dif, BotSpawnParams spawnParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CD8 token=0x6009CD8 RVA=0x256A6A0");
    }

    [Token(Token = "0x6009CD9")]
    [Address(RVA = "0x256A8E0", Offset = "0x25692E0", VA = "0x18256A8E0")]
    public SimpleBotSpawnDelayModel TryToSpawnInZoneInner(
        BotZone botZone,
        BotCreationData data,
        int count,
        bool withCheckMinMax,
        bool newWave,
        [Optional] List<ISpawnPoint> pointsToSpawn,
        bool forcedSpawn = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CD9 token=0x6009CD9 RVA=0x256A8E0");
    }

    [Token(Token = "0x6009CDA")]
    [Address(RVA = "0x256B8A0", Offset = "0x256A2A0", VA = "0x18256B8A0")]
    public void TryToSpawnInZoneAndDelay(
        BotZone botZone,
        BotCreationData data,
        bool withCheckMinMax,
        bool newWave,
        [Optional] List<ISpawnPoint> pointsToSpawn,
        bool forcedSpawn = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CDA token=0x6009CDA RVA=0x256B8A0");
    }

    [Token(Token = "0x6009CDB")]
    [Address(RVA = "0x256B980", Offset = "0x256A380", VA = "0x18256B980")]
    public void SpawnBotsInZoneOnPositions(
        List<ISpawnPoint> openedPositions,
        BotZone botZone,
        BotCreationData data,
        Action<BotOwner> callback,
        BotSpawnBossAndGroupParams bossAndGroup
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CDB token=0x6009CDB RVA=0x256B980");
    }

    [Token(Token = "0x6009CDC")]
    [Address(RVA = "0x256BAA0", Offset = "0x256A4A0", VA = "0x18256BAA0")]
    [AsyncStateMachine(typeof(_003CDebugSpawnAnyway_003Ed__75))]
    public Task DebugSpawnAnyway()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CDC token=0x6009CDC RVA=0x256BAA0");
    }

    [Token(Token = "0x6009CDD")]
    [Address(RVA = "0x256BC50", Offset = "0x256A650", VA = "0x18256BC50")]
    public List<BotOwner> GetAllBotsNearTarget(Vector3 t, float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CDD token=0x6009CDD RVA=0x256BC50");
    }

    [Token(Token = "0x6009CDE")]
    [Address(RVA = "0x256BF70", Offset = "0x256A970", VA = "0x18256BF70")]
    [CanBeNull]
    public BotOwner ClosestBotToPoint(Vector3 t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CDE token=0x6009CDE RVA=0x256BF70");
    }

    [Token(Token = "0x6009CDF")]
    [Address(RVA = "0x256C240", Offset = "0x256AC40", VA = "0x18256C240")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CDF token=0x6009CDF RVA=0x256C240");
    }

    [Token(Token = "0x6009CE0")]
    [Address(RVA = "0x256C630", Offset = "0x256B030", VA = "0x18256C630")]
    public BotZone GetZoneByName(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CE0 token=0x6009CE0 RVA=0x256C630");
    }

    [Token(Token = "0x6009CE1")]
    [Address(RVA = "0xC93B80", Offset = "0xC92580", VA = "0x180C93B80")]
    public List<BotZone> GetPmcZones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CE1 token=0x6009CE1 RVA=0xC93B80");
    }

    [Token(Token = "0x6009CE2")]
    [Address(RVA = "0xC93BA0", Offset = "0xC925A0", VA = "0x180C93BA0")]
    public List<BotZone> GetSeason01Zones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CE2 token=0x6009CE2 RVA=0xC93BA0");
    }

    [Token(Token = "0x6009CE3")]
    [Address(RVA = "0x256C750", Offset = "0x256B150", VA = "0x18256C750")]
    public IEnumerable<BotZone> SpawnZones(bool canBeSnipe)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CE3 token=0x6009CE3 RVA=0x256C750");
    }

    [Token(Token = "0x6009CE4")]
    [Address(RVA = "0x256C820", Offset = "0x256B220", VA = "0x18256C820")]
    public void BotDied(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CE4 token=0x6009CE4 RVA=0x256C820");
    }

    [Token(Token = "0x6009CE5")]
    [Address(RVA = "0x256CA40", Offset = "0x256B440", VA = "0x18256CA40")]
    public void DeletePlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CE5 token=0x6009CE5 RVA=0x256CA40");
    }

    [Token(Token = "0x6009CE6")]
    [Address(RVA = "0x256CC90", Offset = "0x256B690", VA = "0x18256CC90")]
    public void AddPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CE6 token=0x6009CE6 RVA=0x256CC90");
    }

    [Token(Token = "0x6009CE7")]
    [Address(RVA = "0x7299C0", Offset = "0x7283C0", VA = "0x1807299C0")]
    public void SetMaxBots(int maxCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CE7 token=0x6009CE7 RVA=0x7299C0");
    }

    [Token(Token = "0x6009CE8")]
    [Address(RVA = "0x256CE70", Offset = "0x256B870", VA = "0x18256CE70")]
    public void SetAllPlayersPursuitDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CE8 token=0x6009CE8 RVA=0x256CE70");
    }

    [Token(Token = "0x6009CE9")]
    [Address(RVA = "0x256D080", Offset = "0x256BA80", VA = "0x18256D080")]
    public void DebugLogsAboultRemoveEnemies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CE9 token=0x6009CE9 RVA=0x256D080");
    }

    [Token(Token = "0x6009CEA")]
    [Address(RVA = "0x256D4C0", Offset = "0x256BEC0", VA = "0x18256D4C0", Slot = "4")]
    public CancellationToken GetCancelToken()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CEA token=0x6009CEA RVA=0x256D4C0");
    }

    [Token(Token = "0x6009CEB")]
    [Address(RVA = "0x256D4F0", Offset = "0x256BEF0", VA = "0x18256D4F0")]
    public void FillProfilesData(DebugBotProfilesStructContainer resultCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CEB token=0x6009CEB RVA=0x256D4F0");
    }

    [Token(Token = "0x6009CEC")]
    [Address(RVA = "0x256D550", Offset = "0x256BF50", VA = "0x18256D550")]
    public string FullBotsCountInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CEC token=0x6009CEC RVA=0x256D550");
    }

    [Token(Token = "0x6009CED")]
    protected abstract SimpleBotSpawnDelayModel TrySpawnFreeInner(
        BotCreationData data,
        bool newWave,
        Action<SimpleBotSpawnDelayModel> checkSpawnOnFreeAfterDelay
    );

    [Token(Token = "0x6009CEE")]
    [Address(RVA = "0x256D6A0", Offset = "0x256C0A0", VA = "0x18256D6A0")]
    protected void TrySpawnFreeAndDelay(BotCreationData data, bool newWave)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CEE token=0x6009CEE RVA=0x256D6A0");
    }

    [Token(Token = "0x6009CEF")]
    [Address(RVA = "0x256D770", Offset = "0x256C170", VA = "0x18256D770")]
    protected BotZone GetClosestZone(Vector3 position, Dictionary<PatrolPoint, BotZone> testingZones, out float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CEF token=0x6009CEF RVA=0x256D770");
    }

    [Token(Token = "0x6009CF0")]
    [Address(RVA = "0x256DA00", Offset = "0x256C400", VA = "0x18256DA00")]
    [AsyncStateMachine(typeof(_003CSpawnAndActivateNowDebugClient_003Ed__95))]
    internal Task SpawnAndActivateNowDebugClient(
        EPlayerSide side,
        BotZone zone,
        DebugBotProfileChooser profileType = DebugBotProfileChooser.Random,
        bool ignoreConditions = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CF0 token=0x6009CF0 RVA=0x256DA00");
    }

    [Token(Token = "0x6009CF1")]
    [Address(RVA = "0x256DC40", Offset = "0x256C640", VA = "0x18256DC40")]
    [AsyncStateMachine(typeof(_003CSpawnAndActivateNowDebugFromLocalFilesServer_003Ed__96))]
    internal Task SpawnAndActivateNowDebugFromLocalFilesServer(
        EPlayerSide side,
        BotZone zone,
        int count,
        DebugBotProfileChooser profileType = DebugBotProfileChooser.Random,
        bool ignoreConditions = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CF1 token=0x6009CF1 RVA=0x256DC40");
    }

    [Token(Token = "0x6009CF2")]
    [Address(RVA = "0x256DD70", Offset = "0x256C770", VA = "0x18256DD70")]
    [AsyncStateMachine(typeof(_003CSpawnAndActivateNowDebugServer_003Ed__97))]
    internal Task SpawnAndActivateNowDebugServer(
        EPlayerSide side,
        BotZone zone,
        [Optional] [MetadataOffset(Offset = "0x10C2DA")] WildSpawnType profileType,
        BotDifficulty botDifficulty = BotDifficulty.normal,
        bool forcedSpawn = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CF2 token=0x6009CF2 RVA=0x256DD70");
    }

    [Token(Token = "0x6009CF3")]
    [Address(RVA = "0x256DFD0", Offset = "0x256C9D0", VA = "0x18256DFD0")]
    private HashSet<BotZone> ResetOpenZones(string openZones, BotZone[] botZones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CF3 token=0x6009CF3 RVA=0x256DFD0");
    }

    [Token(Token = "0x6009CF4")]
    [Address(RVA = "0x256E3E0", Offset = "0x256CDE0", VA = "0x18256E3E0")]
    [AsyncStateMachine(typeof(_003CActivateBots_003Ed__99))]
    private Task ActivateBots(
        List<ISpawnPoint> spawnPoints,
        BotZone botZone,
        BotCreationData data,
        Action<BotOwner> callback,
        BotSpawnBossAndGroupParams bossAndGroup,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CF4 token=0x6009CF4 RVA=0x256E3E0");
    }

    [Token(Token = "0x6009CF5")]
    [Address(RVA = "0x256E760", Offset = "0x256D160", VA = "0x18256E760")]
    private void CheckSpawnOnFreeAfterDelay(SimpleBotSpawnDelayModel delayedBotsInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CF5 token=0x6009CF5 RVA=0x256E760");
    }

    [Token(Token = "0x6009CF6")]
    [Address(RVA = "0x256ED10", Offset = "0x256D710", VA = "0x18256ED10")]
    private bool IsSame(SimpleBotSpawnDelayModel v1, SimpleBotSpawnDelayModel v2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CF6 token=0x6009CF6 RVA=0x256ED10");
    }

    [Token(Token = "0x6009CF7")]
    [Address(RVA = "0x256EE90", Offset = "0x256D890", VA = "0x18256EE90")]
    private void ActivateBotFromPool(
        BotZone zone,
        BotCreationData data,
        Action<BotOwner> callback,
        CancellationToken cancellationToken,
        BotSpawnBossAndGroupParams bossAndGroup
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CF7 token=0x6009CF7 RVA=0x256EE90");
    }

    [Token(Token = "0x6009CF8")]
    [Address(RVA = "0x256F6D0", Offset = "0x256E0D0", VA = "0x18256F6D0")]
    private void ActivateBotCallback(BotOwner bot, BotCreationData data, Action<BotOwner> callback, bool shallBeGroup, Stopwatch stopWatch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CF8 token=0x6009CF8 RVA=0x256F6D0");
    }

    [Token(Token = "0x6009CF9")]
    [Address(RVA = "0x256FDE0", Offset = "0x256E7E0", VA = "0x18256FDE0")]
    private void AfterCreation(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CF9 token=0x6009CF9 RVA=0x256FDE0");
    }

    [Token(Token = "0x6009CFA")]
    [Address(RVA = "0x2570230", Offset = "0x256EC30", VA = "0x182570230")]
    private void OnBecomeScavAttacker(AIData aiData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CFA token=0x6009CFA RVA=0x2570230");
    }

    [Token(Token = "0x6009CFB")]
    [Address(RVA = "0x2570450", Offset = "0x256EE50", VA = "0x182570450")]
    public void AddToTargetBackup(BotDifficulty difficulty, WildSpawnType role, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CFB token=0x6009CFB RVA=0x2570450");
    }

    [Token(Token = "0x6009CFC")]
    [Address(RVA = "0x25704D0", Offset = "0x256EED0", VA = "0x1825704D0")]
    public void TraceLogsOpenedZones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CFC token=0x6009CFC RVA=0x25704D0");
    }

    [Token(Token = "0x6009CFD")]
    [Address(RVA = "0x25706A0", Offset = "0x256F0A0", VA = "0x1825706A0")]
    private StringBuilder LogsByZones(Dictionary<PatrolPoint, BotZone> zones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009CFD token=0x6009CFD RVA=0x25706A0");
    }
}
