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
using UnityEngine;

[Token(Token = "0x2000BBE")]
public sealed class BotCreatorClient : IBotCreator
{
    [Serializable]
    [Token(Token = "0x2000BBF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400465E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400465F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Renderer, bool> _003C_003E9__21_0;

        [Token(Token = "0x6005336")]
        [Address(RVA = "0x1EB72B0", Offset = "0x1EB5CB0", VA = "0x181EB72B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005336 token=0x6005336 RVA=0x1EB72B0");
        }

        [Token(Token = "0x6005337")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005337 token=0x6005337 RVA=0x6C2000");
        }

        [Token(Token = "0x6005338")]
        [Address(RVA = "0x7E4870", Offset = "0x7E3270", VA = "0x1807E4870")]
        internal bool _003CStoreBotRenderers_003Eb__21_0(Renderer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005338 token=0x6005338 RVA=0x7E4870");
        }
    }

    [Token(Token = "0x2000BC0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x4004660")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotCreationData data;

        [Token(Token = "0x4004661")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BotCreatorClient _003C_003E4__this;

        [Token(Token = "0x4004662")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotZone zone;

        [Token(Token = "0x4004663")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action<BotOwner> callback;

        [Token(Token = "0x4004664")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Func<BotOwner, BotZone, BotSpawnBossAndGroupParams, BotsGroup> groupAction;

        [Token(Token = "0x4004665")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BotSpawnBossAndGroupParams groupParams;

        [Token(Token = "0x6005339")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005339 token=0x6005339 RVA=0x6C2000");
        }

        [Token(Token = "0x600533A")]
        [Address(RVA = "0x1EB7350", Offset = "0x1EB5D50", VA = "0x181EB7350")]
        internal void _003CActivateBot_003Eb__0(BotOwner bot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600533A token=0x600533A RVA=0x1EB7350");
        }
    }

    [Token(Token = "0x2000BC1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x4004666")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotCreatorClient _003C_003E4__this;

        [Token(Token = "0x4004667")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BotZone zone;

        [Token(Token = "0x4004668")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action<BotOwner> callback;

        [Token(Token = "0x4004669")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Func<BotOwner, BotZone, BotSpawnBossAndGroupParams, BotsGroup> groupAction;

        [Token(Token = "0x400466A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BotSpawnBossAndGroupParams shallBeGroup;

        [Token(Token = "0x600533B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600533B token=0x600533B RVA=0x6C2000");
        }

        [Token(Token = "0x600533C")]
        [Address(RVA = "0x1EB7410", Offset = "0x1EB5E10", VA = "0x181EB7410")]
        internal void _003CActivateBot_003Eb__0(BotOwner bot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600533C token=0x600533C RVA=0x1EB7410");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BC2")]
    [CompilerGenerated]
    private struct _003CActivateBot_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x400466B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400466C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400466D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotCreationData data;

        [Token(Token = "0x400466E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotCreatorClient _003C_003E4__this;

        [Token(Token = "0x400466F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BotZone zone;

        [Token(Token = "0x4004670")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Action<BotOwner> callback;

        [Token(Token = "0x4004671")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Func<BotOwner, BotZone, BotSpawnBossAndGroupParams, BotsGroup> groupAction;

        [Token(Token = "0x4004672")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public BotSpawnBossAndGroupParams groupParams;

        [Token(Token = "0x4004673")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4004674")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600533D")]
        [Address(RVA = "0x1EB7460", Offset = "0x1EB5E60", VA = "0x181EB7460", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600533D token=0x600533D RVA=0x1EB7460");
        }

        [Token(Token = "0x600533E")]
        [Address(RVA = "0x1EB7980", Offset = "0x1EB6380", VA = "0x181EB7980", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600533E token=0x600533E RVA=0x1EB7980");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BC3")]
    [CompilerGenerated]
    private struct _003CCreateBot_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x4004675")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004676")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4004677")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotCreatorClient _003C_003E4__this;

        [Token(Token = "0x4004678")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile profile;

        [Token(Token = "0x4004679")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public PositionNote bornInfo;

        [Token(Token = "0x400467A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400467B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public bool isLocalGame;

        [Token(Token = "0x400467C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Action<BotOwner> callback;

        [Token(Token = "0x400467D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<LocalPlayer> _003C_003Eu__1;

        [Token(Token = "0x600533F")]
        [Address(RVA = "0x1EB79E0", Offset = "0x1EB63E0", VA = "0x181EB79E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600533F token=0x600533F RVA=0x1EB79E0");
        }

        [Token(Token = "0x6005340")]
        [Address(RVA = "0x1EB8020", Offset = "0x1EB6A20", VA = "0x181EB8020", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005340 token=0x6005340 RVA=0x1EB8020");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BC4")]
    [CompilerGenerated]
    private struct _003CGenerateProfile_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x400467E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400467F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Profile> _003C_003Et__builder;

        [Token(Token = "0x4004680")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotCreatorClient _003C_003E4__this;

        [Token(Token = "0x4004681")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotCreationData data;

        [Token(Token = "0x4004682")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4004683")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public bool withDelete;

        [Token(Token = "0x4004684")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private int _003Cdelta_003E5__2;

        [Token(Token = "0x4004685")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Profile> _003C_003Eu__1;

        [Token(Token = "0x6005341")]
        [Address(RVA = "0x1EB8080", Offset = "0x1EB6A80", VA = "0x181EB8080", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005341 token=0x6005341 RVA=0x1EB8080");
        }

        [Token(Token = "0x6005342")]
        [Address(RVA = "0x1EB8380", Offset = "0x1EB6D80", VA = "0x181EB8380", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005342 token=0x6005342 RVA=0x1EB8380");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BC5")]
    [CompilerGenerated]
    private struct _003CSpawnBot_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x4004686")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004687")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4004688")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotCreationData data;

        [Token(Token = "0x4004689")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotSpawnBossAndGroupParams shallBeGroup;

        [Token(Token = "0x400468A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400468B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BotCreatorClient _003C_003E4__this;

        [Token(Token = "0x400468C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Action<BotOwner> callback;

        [Token(Token = "0x400468D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private List<Profile>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x400468E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6005343")]
        [Address(RVA = "0x1EB83F0", Offset = "0x1EB6DF0", VA = "0x181EB83F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005343 token=0x6005343 RVA=0x1EB83F0");
        }

        [Token(Token = "0x6005344")]
        [Address(RVA = "0x1EB8A30", Offset = "0x1EB7430", VA = "0x181EB8A30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005344 token=0x6005344 RVA=0x1EB8A30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BC6")]
    [CompilerGenerated]
    private struct _003CSpawnBot_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x400468F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004690")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4004691")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Profile profile;

        [Token(Token = "0x4004692")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotSpawnBossAndGroupParams shallBeGroup;

        [Token(Token = "0x4004693")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BotCreatorClient _003C_003E4__this;

        [Token(Token = "0x4004694")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public PositionNote position;

        [Token(Token = "0x4004695")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Action<BotOwner> callback;

        [Token(Token = "0x4004696")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4004697")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6005345")]
        [Address(RVA = "0x1EB8A90", Offset = "0x1EB7490", VA = "0x181EB8A90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005345 token=0x6005345 RVA=0x1EB8A90");
        }

        [Token(Token = "0x6005346")]
        [Address(RVA = "0x1EB8DB0", Offset = "0x1EB77B0", VA = "0x181EB8DB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005346 token=0x6005346 RVA=0x1EB8DB0");
        }
    }

    [Token(Token = "0x4004659")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly IBotGame _game;

    [Token(Token = "0x400465A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly IBotProfileCreator _creatorProfile;

    [Token(Token = "0x400465B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly Func<GameWorld, Profile, Vector3, Task<LocalPlayer>> _playerCreator;

    [Token(Token = "0x400465C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Dictionary<Player, List<Renderer>> _botRenders;

    [Token(Token = "0x400465D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private int BotsLoading__BackingField;

    [Token(Token = "0x17000CD8")]
    public int BotsLoading
    {
        [Token(Token = "0x6005329")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005329 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotsLoading__BackingField;
        }
        [Token(Token = "0x600532A")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600532A nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BotsLoading__BackingField = value;
        }
    }

    [Token(Token = "0x17000CD9")]
    public bool StartProfilesLoaded
    {
        [Token(Token = "0x600532B")]
        [Address(RVA = "0x1EB5EB0", Offset = "0x1EB48B0", VA = "0x181EB5EB0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600532B token=0x600532B RVA=0x1EB5EB0"); }
    }

    [Token(Token = "0x17000CDA")]
    public int BundlesLoading
    {
        [Token(Token = "0x600532C")]
        [Address(RVA = "0x1EB5F00", Offset = "0x1EB4900", VA = "0x181EB5F00", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600532C token=0x600532C RVA=0x1EB5F00"); }
    }

    [Token(Token = "0x6005326")]
    [Address(RVA = "0x1EB56C0", Offset = "0x1EB40C0", VA = "0x181EB56C0")]
    public BotCreatorClient(
        IBotGame game,
        IBotProfileCreator profileCreator,
        Func<GameWorld, Profile, Vector3, Task<LocalPlayer>> playerCreator
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005326 token=0x6005326 RVA=0x1EB56C0");
    }

    [Token(Token = "0x6005327")]
    [Address(RVA = "0x1EB58B0", Offset = "0x1EB42B0", VA = "0x181EB58B0")]
    [AsyncStateMachine(typeof(_003CSpawnBot_003Ed__5))]
    private Task SpawnBot(
        BotCreationData data,
        BotSpawnBossAndGroupParams shallBeGroup,
        Action<BotOwner> callback,
        CancellationToken cancellationToken,
        bool withDelete
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005327 token=0x6005327 RVA=0x1EB58B0");
    }

    [Token(Token = "0x6005328")]
    [Address(RVA = "0x1EB5B80", Offset = "0x1EB4580", VA = "0x181EB5B80")]
    [AsyncStateMachine(typeof(_003CSpawnBot_003Ed__6))]
    private Task SpawnBot(
        Profile profile,
        PositionNote position,
        BotSpawnBossAndGroupParams shallBeGroup,
        Action<BotOwner> callback,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005328 token=0x6005328 RVA=0x1EB5B80");
    }

    [Token(Token = "0x600532D")]
    [Address(RVA = "0x1EB5F50", Offset = "0x1EB4950", VA = "0x181EB5F50")]
    [AsyncStateMachine(typeof(_003CCreateBot_003Ed__15))]
    private Task CreateBot(
        Profile profile,
        PositionNote bornInfo,
        Action<BotOwner> callback,
        bool isLocalGame,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600532D token=0x600532D RVA=0x1EB5F50");
    }

    [Token(Token = "0x600532E")]
    [Address(RVA = "0x1EB6280", Offset = "0x1EB4C80", VA = "0x181EB6280", Slot = "8")]
    [AsyncStateMachine(typeof(_003CActivateBot_003Ed__16))]
    public Task ActivateBot(
        BotCreationData data,
        BotZone zone,
        BotSpawnBossAndGroupParams groupParams,
        Func<BotOwner, BotZone, BotSpawnBossAndGroupParams, BotsGroup> groupAction,
        Action<BotOwner> callback,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600532E token=0x600532E RVA=0x1EB6280");
    }

    [Token(Token = "0x600532F")]
    [Address(RVA = "0x1EB6600", Offset = "0x1EB5000", VA = "0x181EB6600", Slot = "9")]
    public Task ActivateBot(
        Profile profile,
        PositionNote position,
        BotZone zone,
        BotSpawnBossAndGroupParams shallBeGroup,
        Func<BotOwner, BotZone, BotSpawnBossAndGroupParams, BotsGroup> groupAction,
        Action<BotOwner> callback,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600532F token=0x600532F RVA=0x1EB6600");
    }

    [Token(Token = "0x6005330")]
    [Address(RVA = "0x1EB6870", Offset = "0x1EB5270", VA = "0x181EB6870", Slot = "10")]
    public void FillBackupProfilesData(DebugBotProfilesStructContainer resultCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005330 token=0x6005330 RVA=0x1EB6870");
    }

    [Token(Token = "0x6005331")]
    [Address(RVA = "0x1EB68D0", Offset = "0x1EB52D0", VA = "0x181EB68D0", Slot = "11")]
    public void AddToTargetBackup(BotDifficulty difficulty, WildSpawnType role, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005331 token=0x6005331 RVA=0x1EB68D0");
    }

    [Token(Token = "0x6005332")]
    [Address(RVA = "0x1EB6950", Offset = "0x1EB5350", VA = "0x181EB6950")]
    private void ActivationFaze(
        BotZone zone,
        BotOwner bot,
        Action<BotOwner> callback,
        Func<BotOwner, BotZone, BotSpawnBossAndGroupParams, BotsGroup> groupAction,
        BotSpawnBossAndGroupParams bossAndGroup
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005332 token=0x6005332 RVA=0x1EB6950");
    }

    [Token(Token = "0x6005333")]
    [Address(RVA = "0x1EB6C00", Offset = "0x1EB5600", VA = "0x181EB6C00")]
    private void StoreBotRenderers(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005333 token=0x6005333 RVA=0x1EB6C00");
    }

    [Token(Token = "0x6005334")]
    [Address(RVA = "0x1EB6E70", Offset = "0x1EB5870", VA = "0x181EB6E70")]
    private void SwitchBotVisual(BotOwner owner, bool @switch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005334 token=0x6005334 RVA=0x1EB6E70");
    }

    [Token(Token = "0x6005335")]
    [Address(RVA = "0x1EB7050", Offset = "0x1EB5A50", VA = "0x181EB7050", Slot = "7")]
    [AsyncStateMachine(typeof(_003CGenerateProfile_003Ed__23))]
    public Task<Profile> GenerateProfile(BotCreationData data, CancellationToken cancellationToken, bool withDelete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005335 token=0x6005335 RVA=0x1EB7050");
    }
}
