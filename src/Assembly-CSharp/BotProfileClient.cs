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
using Il2CppDummyDll;

[Token(Token = "0x200080A")]
public class BotProfileClient : ABotProfileCreator
{
    [Serializable]
    [Token(Token = "0x200080B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4002F25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4002F26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<SpawnWave, CountTypeBotWave> _003C_003E9__8_0;

        [Token(Token = "0x6003914")]
        [Address(RVA = "0x1C927B0", Offset = "0x1C911B0", VA = "0x181C927B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003914 token=0x6003914 RVA=0x1C927B0");
        }

        [Token(Token = "0x6003915")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003915 token=0x6003915 RVA=0x6C2000");
        }

        [Token(Token = "0x6003916")]
        [Address(RVA = "0x1C92850", Offset = "0x1C91250", VA = "0x181C92850")]
        internal CountTypeBotWave _003C_002Ector_003Eb__8_0(SpawnWave spawnWave)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003916 token=0x6003916 RVA=0x1C92850");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200080C")]
    [CompilerGenerated]
    private struct _003CCreateProfile_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x4002F27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002F28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Profile> _003C_003Et__builder;

        [Token(Token = "0x4002F29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotProfileClient _003C_003E4__this;

        [Token(Token = "0x4002F2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotCreationData data;

        [Token(Token = "0x4002F2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool withDelete;

        [Token(Token = "0x4002F2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4002F2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Profile _003Cprofile_003E5__2;

        [Token(Token = "0x4002F2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Profile> _003C_003Eu__1;

        [Token(Token = "0x4002F2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private List<CountTypeBotWave> _003Coptimized_003E5__3;

        [Token(Token = "0x4002F30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<Profile[]> _003C_003Eu__2;

        [Token(Token = "0x4002F31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__3;

        [Token(Token = "0x6003917")]
        [Address(RVA = "0x1C928C0", Offset = "0x1C912C0", VA = "0x181C928C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003917 token=0x6003917 RVA=0x1C928C0");
        }

        [Token(Token = "0x6003918")]
        [Address(RVA = "0x1C93630", Offset = "0x1C92030", VA = "0x181C93630", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003918 token=0x6003918 RVA=0x1C93630");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200080D")]
    [CompilerGenerated]
    private struct _003CFillCreationDataWithProfiles_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x4002F32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002F33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4002F34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotProfileClient _003C_003E4__this;

        [Token(Token = "0x4002F35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotCreationData data;

        [Token(Token = "0x4002F36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4002F37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Profile> _003C_003Eu__1;

        [Token(Token = "0x4002F38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private List<CountTypeBotWave> _003Coptimized_003E5__2;

        [Token(Token = "0x4002F39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Profile[]> _003C_003Eu__2;

        [Token(Token = "0x4002F3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__3;

        [Token(Token = "0x6003919")]
        [Address(RVA = "0x1C936A0", Offset = "0x1C920A0", VA = "0x181C936A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003919 token=0x6003919 RVA=0x1C936A0");
        }

        [Token(Token = "0x600391A")]
        [Address(RVA = "0x1C945B0", Offset = "0x1C92FB0", VA = "0x181C945B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600391A token=0x600391A RVA=0x1C945B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200080E")]
    [CompilerGenerated]
    private struct _003CLoadBots_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x4002F3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002F3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4002F3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotProfileClient _003C_003E4__this;

        [Token(Token = "0x4002F3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public List<CountTypeBotWave> waves;

        [Token(Token = "0x4002F3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4002F40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Profile[]> _003C_003Eu__2;

        [Token(Token = "0x600391B")]
        [Address(RVA = "0x1C94610", Offset = "0x1C93010", VA = "0x181C94610", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600391B token=0x600391B RVA=0x1C94610");
        }

        [Token(Token = "0x600391C")]
        [Address(RVA = "0x1C94A80", Offset = "0x1C93480", VA = "0x181C94A80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600391C token=0x600391C RVA=0x1C94A80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200080F")]
    [CompilerGenerated]
    private struct _003CLoadProfiles_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4002F41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002F42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Profile[]> _003C_003Et__builder;

        [Token(Token = "0x4002F43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotProfileClient _003C_003E4__this;

        [Token(Token = "0x4002F44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public List<CountTypeBotWave> waves;

        [Token(Token = "0x4002F45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Profile[]> _003C_003Eu__1;

        [Token(Token = "0x600391D")]
        [Address(RVA = "0x1C94AE0", Offset = "0x1C934E0", VA = "0x181C94AE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600391D token=0x600391D RVA=0x1C94AE0");
        }

        [Token(Token = "0x600391E")]
        [Address(RVA = "0x1C94E10", Offset = "0x1C93810", VA = "0x181C94E10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600391E token=0x600391E RVA=0x1C94E10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000810")]
    [CompilerGenerated]
    private struct _003CTryLoadBotsProfilesOnStart_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x4002F46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002F47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4002F48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotProfileClient _003C_003E4__this;

        [Token(Token = "0x4002F49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IEnumerable<CountTypeBotWave> external;

        [Token(Token = "0x4002F4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private List<List<CountTypeBotWave>>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x4002F4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600391F")]
        [Address(RVA = "0x1C94E80", Offset = "0x1C93880", VA = "0x181C94E80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600391F token=0x600391F RVA=0x1C94E80");
        }

        [Token(Token = "0x6003920")]
        [Address(RVA = "0x1C95690", Offset = "0x1C94090", VA = "0x181C95690", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003920 token=0x6003920 RVA=0x1C95690");
        }
    }

    [Token(Token = "0x4002F1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private int _loadBundlesProcess;

    [Token(Token = "0x4002F20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly IEftSession _backEndSession;

    [Token(Token = "0x4002F21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private int _profilesToLoad;

    [Token(Token = "0x4002F22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private List<CountTypeBotWave> _delayed;

    [Token(Token = "0x4002F23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private List<CountTypeBotWave> listWaves;

    [Token(Token = "0x4002F24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly BotProfileBackuploader _backupLoader;

    [Token(Token = "0x17000962")]
    public override int BundlesLoading
    {
        [Token(Token = "0x6003908")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0", Slot = "11")]
        get
        {
            // Reimplemented token=0x06003908 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._loadBundlesProcess;
        }
    }

    [Token(Token = "0x6003909")]
    [Address(RVA = "0x1C91080", Offset = "0x1C8FA80", VA = "0x181C91080")]
    public BotProfileClient(
        IEftSession backEndSession,
        SpawnWave[] waves,
        BossLocationSpawn[] bossWaves,
        [Optional] CountTypeBotWave[] nonWaves,
        bool checkProfilesLoaded = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003909 token=0x6003909 RVA=0x1C91080");
    }

    [Token(Token = "0x600390A")]
    [Address(RVA = "0x1C91970", Offset = "0x1C90370", VA = "0x181C91970")]
    private void LoadedByBackup(List<Profile> profiles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600390A token=0x600390A RVA=0x1C91970");
    }

    [Token(Token = "0x600390B")]
    [Address(RVA = "0x1C91B40", Offset = "0x1C90540", VA = "0x181C91B40")]
    [AsyncStateMachine(typeof(_003CTryLoadBotsProfilesOnStart_003Ed__10))]
    public Task TryLoadBotsProfilesOnStart([Optional] IEnumerable<CountTypeBotWave> external)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600390B token=0x600390B RVA=0x1C91B40");
    }

    [Token(Token = "0x600390C")]
    [Address(RVA = "0x1C91D50", Offset = "0x1C90750", VA = "0x181C91D50")]
    [AsyncStateMachine(typeof(_003CLoadBots_003Ed__11))]
    private Task LoadBots(List<CountTypeBotWave> waves)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600390C token=0x600390C RVA=0x1C91D50");
    }

    [Token(Token = "0x600390D")]
    [Address(RVA = "0x1C91F60", Offset = "0x1C90960", VA = "0x181C91F60")]
    [AsyncStateMachine(typeof(_003CLoadProfiles_003Ed__12))]
    private Task<Profile[]> LoadProfiles(List<CountTypeBotWave> waves, EProfilesAskingStat stat)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600390D token=0x600390D RVA=0x1C91F60");
    }

    [Token(Token = "0x600390E")]
    [Address(RVA = "0x1C92140", Offset = "0x1C90B40", VA = "0x181C92140")]
    private List<CountTypeBotWave> OptimizeBotWaves(List<CountTypeBotWave> wavesProfiles, out List<CountTypeBotWave> delayed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600390E token=0x600390E RVA=0x1C92140");
    }

    [Token(Token = "0x600390F")]
    [Address(RVA = "0x1C92160", Offset = "0x1C90B60", VA = "0x181C92160", Slot = "12")]
    public override void FillBackupProfilesData(DebugBotProfilesStructContainer resultCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600390F token=0x600390F RVA=0x1C92160");
    }

    [Token(Token = "0x6003910")]
    [Address(RVA = "0x1C92290", Offset = "0x1C90C90", VA = "0x181C92290", Slot = "13")]
    public override void AddToTargetBackup(BotDifficulty difficulty, WildSpawnType role, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003910 token=0x6003910 RVA=0x1C92290");
    }

    [Token(Token = "0x6003911")]
    [Address(RVA = "0x1C922C0", Offset = "0x1C90CC0", VA = "0x181C922C0", Slot = "10")]
    [AsyncStateMachine(typeof(_003CCreateProfile_003Ed__16))]
    public override Task<Profile> CreateProfile(BotCreationData data, CancellationToken cancellationToken, bool withDelete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003911 token=0x6003911 RVA=0x1C922C0");
    }

    [Token(Token = "0x6003912")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void CheckLoadingResult(Profile[] result, List<CountTypeBotWave> conditions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003912 token=0x6003912 RVA=0x6C2000");
    }

    [Token(Token = "0x6003913")]
    [Address(RVA = "0x1C92530", Offset = "0x1C90F30", VA = "0x181C92530")]
    [AsyncStateMachine(typeof(_003CFillCreationDataWithProfiles_003Ed__18))]
    public Task FillCreationDataWithProfiles(BotCreationData data, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003913 token=0x6003913 RVA=0x1C92530");
    }
}
