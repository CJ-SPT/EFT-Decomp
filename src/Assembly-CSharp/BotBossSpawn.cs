// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using EFT;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x20007BB")]
public class BotBossSpawn
{
    [Token(Token = "0x20007BC")]
    public class BossSpawnProcess
    {
        [Token(Token = "0x4002D5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly BossLocationSpawn Wave;

        [Token(Token = "0x4002D60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public readonly BotZone BotZone;

        [Token(Token = "0x4002D61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public readonly ISpawnPoint PotentialSpawnPoint;

        [Token(Token = "0x60036F8")]
        [Address(RVA = "0x8E6B80", Offset = "0x8E5580", VA = "0x1808E6B80")]
        public BossSpawnProcess(BossLocationSpawn wave, BotZone botZone, ISpawnPoint bossPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036F8 token=0x60036F8 RVA=0x8E6B80");
        }
    }

    [Serializable]
    [Token(Token = "0x20007BD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4002D62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4002D63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<BotZone, bool> _003C_003E9__16_0;

        [Token(Token = "0x4002D64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<BotZone, bool> _003C_003E9__16_1;

        [Token(Token = "0x4002D65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<BotZone, bool> _003C_003E9__16_2;

        [Token(Token = "0x4002D66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<BotZone, string> _003C_003E9__21_0;

        [Token(Token = "0x60036F9")]
        [Address(RVA = "0x1C57BD0", Offset = "0x1C565D0", VA = "0x181C57BD0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036F9 token=0x60036F9 RVA=0x1C57BD0");
        }

        [Token(Token = "0x60036FA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036FA token=0x60036FA RVA=0x6C2000");
        }

        [Token(Token = "0x60036FB")]
        [Address(RVA = "0x1C57C70", Offset = "0x1C56670", VA = "0x181C57C70")]
        internal bool _003C_002Ector_003Eb__16_0(BotZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036FB token=0x60036FB RVA=0x1C57C70");
        }

        [Token(Token = "0x60036FC")]
        [Address(RVA = "0x1C57CA0", Offset = "0x1C566A0", VA = "0x181C57CA0")]
        internal bool _003C_002Ector_003Eb__16_1(BotZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036FC token=0x60036FC RVA=0x1C57CA0");
        }

        [Token(Token = "0x60036FD")]
        [Address(RVA = "0x1C57CC0", Offset = "0x1C566C0", VA = "0x181C57CC0")]
        internal bool _003C_002Ector_003Eb__16_2(BotZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036FD token=0x60036FD RVA=0x1C57CC0");
        }

        [Token(Token = "0x60036FE")]
        [Address(RVA = "0x10197E0", Offset = "0x10181E0", VA = "0x1810197E0")]
        internal string _003CTrySpawn_003Eb__21_0(BotZone zone)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036FE token=0x60036FE RVA=0x10197E0");
        }
    }

    [Token(Token = "0x20007BE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x4002D67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotBossSpawn _003C_003E4__this;

        [Token(Token = "0x4002D68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BossSpawnProcess spawnProcessData;

        [Token(Token = "0x4002D69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotCreationData creationData;

        [Token(Token = "0x4002D6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotZone botZone;

        [Token(Token = "0x4002D6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int followersCount;

        [Token(Token = "0x4002D6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BotSpawnParams spawnParams;

        [Token(Token = "0x4002D6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public BossLocationSpawn wave;

        [Token(Token = "0x4002D6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public EPlayerSide side;

        [Token(Token = "0x4002D6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public List<ISpawnPoint> openedPositions;

        [Token(Token = "0x60036FF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036FF token=0x60036FF RVA=0x6C2000");
        }

        [Token(Token = "0x6003700")]
        [Address(RVA = "0x1C57CE0", Offset = "0x1C566E0", VA = "0x181C57CE0")]
        internal void _003CSpawnBossAndFollowers_003Eb__0(BotOwner owner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003700 token=0x6003700 RVA=0x1C57CE0");
        }

        [Token(Token = "0x6003701")]
        [Address(RVA = "0x1C57EA0", Offset = "0x1C568A0", VA = "0x181C57EA0")]
        internal void _003CSpawnBossAndFollowers_003Eg__OnBossSpawn_007C1(BotOwner botBoss)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003701 token=0x6003701 RVA=0x1C57EA0");
        }
    }

    [Token(Token = "0x20007BF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_1
    {
        [Token(Token = "0x4002D70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotOwner owner;

        [Token(Token = "0x4002D71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass24_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6003702")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003702 token=0x6003702 RVA=0x6C2000");
        }

        [Token(Token = "0x6003703")]
        [Address(RVA = "0x1C58300", Offset = "0x1C56D00", VA = "0x181C58300")]
        internal void _003CSpawnBossAndFollowers_003Eg__BotStateChange_007C2(EBotState state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003703 token=0x6003703 RVA=0x1C58300");
        }
    }

    [Token(Token = "0x20007C0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_2
    {
        [Token(Token = "0x4002D72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotOwner botBoss;

        [Token(Token = "0x4002D73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass24_0 CS_0024_003C_003E8__locals2;

        [Token(Token = "0x6003704")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003704 token=0x6003704 RVA=0x6C2000");
        }

        [Token(Token = "0x6003705")]
        [Address(RVA = "0x1C584E0", Offset = "0x1C56EE0", VA = "0x181C584E0")]
        internal void _003CSpawnBossAndFollowers_003Eg__BotStateChange_007C3(EBotState state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003705 token=0x6003705 RVA=0x1C584E0");
        }
    }

    [Token(Token = "0x20007C1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x4002D74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public GetProfileDataParams data;

        [Token(Token = "0x4002D75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int followers;

        [Token(Token = "0x4002D76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action<BotOwner> callback;

        [Token(Token = "0x6003706")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003706 token=0x6003706 RVA=0x6C2000");
        }

        [Token(Token = "0x6003707")]
        [Address(RVA = "0x1C587B0", Offset = "0x1C571B0", VA = "0x181C587B0")]
        internal void _003CSpawnBossMain_003Eb__0(BotOwner ownerBoss)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003707 token=0x6003707 RVA=0x1C587B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20007C2")]
    [CompilerGenerated]
    private struct _003CSpawn_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x4002D77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002D78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4002D79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BossLocationSpawn wave;

        [Token(Token = "0x4002D7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotBossSpawn _003C_003E4__this;

        [Token(Token = "0x4002D7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BotCreationData data;

        [Token(Token = "0x4002D7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BotSpawnParams spawnParams;

        [Token(Token = "0x4002D7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private BotDifficulty _003Cdifficulty_003E5__2;

        [Token(Token = "0x4002D7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        private int _003CfollowersCount_003E5__3;

        [Token(Token = "0x4002D7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private bool _003CcanSpawnByMax_003E5__4;

        [Token(Token = "0x4002D80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<BotCreationData> _003C_003Eu__1;

        [Token(Token = "0x6003708")]
        [Address(RVA = "0x1C58830", Offset = "0x1C57230", VA = "0x181C58830", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003708 token=0x6003708 RVA=0x1C58830");
        }

        [Token(Token = "0x6003709")]
        [Address(RVA = "0x1C59290", Offset = "0x1C57C90", VA = "0x181C59290", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003709 token=0x6003709 RVA=0x1C59290");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20007C3")]
    [CompilerGenerated]
    private struct _003CSpawnBossAndFollowers_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x4002D81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002D82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4002D83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotBossSpawn _003C_003E4__this;

        [Token(Token = "0x4002D84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotCreationData creationData;

        [Token(Token = "0x4002D85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BotZone botZone;

        [Token(Token = "0x4002D86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public int followersCount;

        [Token(Token = "0x4002D87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public BotSpawnParams spawnParams;

        [Token(Token = "0x4002D88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public BossLocationSpawn wave;

        [Token(Token = "0x4002D89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public List<ISpawnPoint> openedPositions;

        [Token(Token = "0x4002D8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private _003C_003Ec__DisplayClass24_0 _003C_003E8__1;

        [Token(Token = "0x4002D8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600370A")]
        [Address(RVA = "0x1C592F0", Offset = "0x1C57CF0", VA = "0x181C592F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600370A token=0x600370A RVA=0x1C592F0");
        }

        [Token(Token = "0x600370B")]
        [Address(RVA = "0x1C5A3B0", Offset = "0x1C58DB0", VA = "0x181C5A3B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600370B token=0x600370B RVA=0x1C5A3B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20007C4")]
    [CompilerGenerated]
    private struct _003CSpawnBossMain_003Ed__28 : IAsyncStateMachine
    {
        [Token(Token = "0x4002D8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002D8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4002D8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GetProfileDataParams data;

        [Token(Token = "0x4002D8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int followers;

        [Token(Token = "0x4002D90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action<BotOwner> callback;

        [Token(Token = "0x4002D91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ISpawnPoint point;

        [Token(Token = "0x4002D92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public BotBossSpawn _003C_003E4__this;

        [Token(Token = "0x4002D93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public BotZone ss;

        [Token(Token = "0x4002D94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public BotCreationData creationData;

        [Token(Token = "0x600370C")]
        [Address(RVA = "0x1C5A410", Offset = "0x1C58E10", VA = "0x181C5A410", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600370C token=0x600370C RVA=0x1C5A410");
        }

        [Token(Token = "0x600370D")]
        [Address(RVA = "0x1C5A6D0", Offset = "0x1C590D0", VA = "0x181C5A6D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600370D token=0x600370D RVA=0x1C5A6D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20007C5")]
    [CompilerGenerated]
    private struct _003CSpawnBossSupports_003Ed__26 : IAsyncStateMachine
    {
        [Token(Token = "0x4002D95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002D96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4002D97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BossLocationSpawn wave;

        [Token(Token = "0x4002D98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int followersCount;

        [Token(Token = "0x4002D99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BotBossSpawn _003C_003E4__this;

        [Token(Token = "0x4002D9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BotCreationData bossCreationData;

        [Token(Token = "0x4002D9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public BotZone zone;

        [Token(Token = "0x4002D9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public EPlayerSide side;

        [Token(Token = "0x4002D9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public BotSpawnParams spawnParams;

        [Token(Token = "0x4002D9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public List<ISpawnPoint> pointsToSpawn;

        [Token(Token = "0x4002D9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public bool forceSpawn;

        [Token(Token = "0x4002DA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter<BotCreationData> _003C_003Eu__1;

        [Token(Token = "0x600370E")]
        [Address(RVA = "0x1C5A730", Offset = "0x1C59130", VA = "0x181C5A730", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600370E token=0x600370E RVA=0x1C5A730");
        }

        [Token(Token = "0x600370F")]
        [Address(RVA = "0x1C5AD40", Offset = "0x1C59740", VA = "0x181C5AD40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600370F token=0x600370F RVA=0x1C5AD40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20007C6")]
    [CompilerGenerated]
    private struct _003CSpawnEscort_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x4002DA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002DA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4002DA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BossLocationSpawn wave;

        [Token(Token = "0x4002DA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public List<ISpawnPoint> pointsToSpawn;

        [Token(Token = "0x4002DA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public List<BossLocationSpawnSubData> escorts;

        [Token(Token = "0x4002DA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public EPlayerSide side;

        [Token(Token = "0x4002DA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public BotSpawnParams spawnParams;

        [Token(Token = "0x4002DA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public BotBossSpawn _003C_003E4__this;

        [Token(Token = "0x4002DA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public BotZone zone;

        [Token(Token = "0x4002DAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public bool forceSpawn;

        [Token(Token = "0x4002DAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private List<BossLocationSpawnSubData>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x4002DAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private List<ISpawnPoint> _003CpointForType_003E5__3;

        [Token(Token = "0x4002DAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private TaskAwaiter<BotCreationData> _003C_003Eu__1;

        [Token(Token = "0x4002DAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x6003710")]
        [Address(RVA = "0x1C5ADA0", Offset = "0x1C597A0", VA = "0x181C5ADA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003710 token=0x6003710 RVA=0x1C5ADA0");
        }

        [Token(Token = "0x6003711")]
        [Address(RVA = "0x1C5BC10", Offset = "0x1C5A610", VA = "0x181C5BC10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003711 token=0x6003711 RVA=0x1C5BC10");
        }
    }

    [Token(Token = "0x4002D50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public readonly List<BotZone> AvailableZonesPmc;

    [Token(Token = "0x4002D51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public readonly List<BotZone> AvailableZonesSeason01;

    [Token(Token = "0x4002D52")]
    private const float DELAY_BOSS_CHECK_TIME = 20f;

    [Token(Token = "0x4002D53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly List<BossSpawnProcess> _spawnProcess;

    [Token(Token = "0x4002D54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly BotSpawner _spawner;

    [Token(Token = "0x4002D55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly ISpawnSystem _spawnSystem;

    [Token(Token = "0x4002D56")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly List<BotZone> _availableZones;

    [Token(Token = "0x4002D57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly BotZone[] _allZones;

    [Token(Token = "0x4002D58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly SpawnDelaysService _spawnDelaysService;

    [Token(Token = "0x4002D59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly List<WildSpawnType> _noneSectantBossList;

    [Token(Token = "0x4002D5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly List<WildSpawnType> _sectantsList;

    [Token(Token = "0x4002D5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private float _lastTimeSpawnedBoss;

    [Token(Token = "0x4002D5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private WildSpawnType _lastBossSpan;

    [Token(Token = "0x4002D5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private BotZone _lastZone;

    [Token(Token = "0x4002D5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly IBotCreator _botCreator;

    [Token(Token = "0x60036EB")]
    [Address(RVA = "0x1C535F0", Offset = "0x1C51FF0", VA = "0x181C535F0")]
    public BotBossSpawn(
        ISpawnSystem spawnSystem,
        BotSpawner spawner,
        IBotCreator botCreator,
        BotZone[] allZones,
        SpawnDelaysService spawnDelaysService
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036EB token=0x60036EB RVA=0x1C535F0");
    }

    [Token(Token = "0x60036EC")]
    [Address(RVA = "0x1C54330", Offset = "0x1C52D30", VA = "0x181C54330")]
    public void InitBossSpawnDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036EC token=0x60036EC RVA=0x1C54330");
    }

    [Token(Token = "0x60036ED")]
    [Address(RVA = "0x1C543F0", Offset = "0x1C52DF0", VA = "0x181C543F0")]
    [AsyncStateMachine(typeof(_003CSpawn_003Ed__18))]
    public Task Spawn([CanBeNull] BossLocationSpawn wave, BotSpawnParams spawnParams, [Optional] [CanBeNull] BotCreationData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036ED token=0x60036ED RVA=0x1C543F0");
    }

    [Token(Token = "0x60036EE")]
    [Address(RVA = "0x1C546D0", Offset = "0x1C530D0", VA = "0x181C546D0")]
    private void DelayBossSpawn(BossLocationSpawn wave, BotSpawnParams spawnParams, BotCreationData creationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036EE token=0x60036EE RVA=0x1C546D0");
    }

    [Token(Token = "0x60036EF")]
    [Address(RVA = "0x1C54890", Offset = "0x1C53290", VA = "0x181C54890")]
    private void CheckSpawnAfterDelay(BossSpawnDelayModel spawnDelayModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036EF token=0x60036EF RVA=0x1C54890");
    }

    [Token(Token = "0x60036F0")]
    [Address(RVA = "0x1C549F0", Offset = "0x1C533F0", VA = "0x181C549F0")]
    private bool TrySpawn(
        BossLocationSpawn wave,
        BotSpawnParams spawnParams,
        BotDifficulty difficulty,
        int followersCount,
        BotCreationData creationData,
        List<BossSpawnProcess> spawnProcess
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036F0 token=0x60036F0 RVA=0x1C549F0");
    }

    [Token(Token = "0x60036F1")]
    [Address(RVA = "0x1C560D0", Offset = "0x1C54AD0", VA = "0x181C560D0")]
    private void LogBossSpawnZoneSelectionError(
        string reason,
        BossLocationSpawn wave,
        bool isPmcBot,
        IReadOnlyList<BotZone> botZones,
        IReadOnlyList<BotZone> shuffled
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036F1 token=0x60036F1 RVA=0x1C560D0");
    }

    [Token(Token = "0x60036F2")]
    [Address(RVA = "0x1C56820", Offset = "0x1C55220", VA = "0x181C56820")]
    private static void AppendZonesTo(StringBuilder sb, string key, IReadOnlyList<BotZone> zones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036F2 token=0x60036F2 RVA=0x1C56820");
    }

    [Token(Token = "0x60036F3")]
    [Address(RVA = "0x1C56B60", Offset = "0x1C55560", VA = "0x181C56B60")]
    [AsyncStateMachine(typeof(_003CSpawnBossAndFollowers_003Ed__24))]
    private Task SpawnBossAndFollowers(
        BotCreationData creationData,
        BossLocationSpawn wave,
        BotSpawnParams spawnParams,
        int followersCount,
        BotZone botZone,
        List<ISpawnPoint> openedPositions
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036F3 token=0x60036F3 RVA=0x1C56B60");
    }

    [Token(Token = "0x60036F4")]
    [Address(RVA = "0x1C56EE0", Offset = "0x1C558E0", VA = "0x181C56EE0")]
    private bool GroupContaisnBossNonEqual(BotsGroup botsGroup, List<WildSpawnType> ignoreRoles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036F4 token=0x60036F4 RVA=0x1C56EE0");
    }

    [Token(Token = "0x60036F5")]
    [Address(RVA = "0x1C57140", Offset = "0x1C55B40", VA = "0x181C57140")]
    [AsyncStateMachine(typeof(_003CSpawnBossSupports_003Ed__26))]
    private Task SpawnBossSupports(
        BotCreationData bossCreationData,
        BotZone zone,
        int followersCount,
        BotSpawnParams spawnParams,
        BossLocationSpawn wave,
        EPlayerSide side,
        List<ISpawnPoint> pointsToSpawn,
        bool forceSpawn
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036F5 token=0x60036F5 RVA=0x1C57140");
    }

    [Token(Token = "0x60036F6")]
    [Address(RVA = "0x1C574D0", Offset = "0x1C55ED0", VA = "0x181C574D0")]
    [AsyncStateMachine(typeof(_003CSpawnEscort_003Ed__27))]
    private Task SpawnEscort(
        BotCreationData creationData,
        BotZone zone,
        EPlayerSide side,
        BossLocationSpawn wave,
        List<BossLocationSpawnSubData> escorts,
        BotSpawnParams spawnParams,
        List<ISpawnPoint> pointsToSpawn,
        bool forceSpawn
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036F6 token=0x60036F6 RVA=0x1C574D0");
    }

    [Token(Token = "0x60036F7")]
    [Address(RVA = "0x1C57850", Offset = "0x1C56250", VA = "0x181C57850")]
    [AsyncStateMachine(typeof(_003CSpawnBossMain_003Ed__28))]
    private Task SpawnBossMain(
        BotCreationData creationData,
        ISpawnPoint point,
        BotZone ss,
        int followers,
        GetProfileDataParams data,
        Action<BotOwner> callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036F7 token=0x60036F7 RVA=0x1C57850");
    }
}
