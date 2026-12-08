// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000800")]
public abstract class ABotProfileCreator : IBotProfileCreator
{
    [Token(Token = "0x2000801")]
    public delegate Task<Profile[]> ProfileLoader(List<CountTypeBotWave> data, EProfilesAskingStat stat);

    [Serializable]
    [Token(Token = "0x2000802")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4002EE2")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4002EE3")]
        [FieldOffset(Offset = "0x8")]
        public static Func<CountTypeBotWave, int> _003C_003E9__5_0;

        [Token(Token = "0x4002EE4")]
        [FieldOffset(Offset = "0x10")]
        public static Func<CountTypeBotWave, int> _003C_003E9__5_2;

        [Token(Token = "0x4002EE5")]
        [FieldOffset(Offset = "0x18")]
        public static Func<CountTypeBotWave, int> _003C_003E9__5_1;

        [Token(Token = "0x60038D0")]
        [Address(RVA = "0x1C8A5B0", Offset = "0x1C88FB0", VA = "0x181C8A5B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038D0 token=0x60038D0 RVA=0x1C8A5B0");
        }

        [Token(Token = "0x60038D1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038D1 token=0x60038D1 RVA=0x6C2000");
        }

        [Token(Token = "0x60038D2")]
        [Address(RVA = "0xAB4E10", Offset = "0xAB3810", VA = "0x180AB4E10")]
        internal int _003CDelemiterCountBotTypes_003Eb__5_0(CountTypeBotWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038D2 token=0x60038D2 RVA=0xAB4E10");
        }

        [Token(Token = "0x60038D3")]
        [Address(RVA = "0xAB4E10", Offset = "0xAB3810", VA = "0x180AB4E10")]
        internal int _003CDelemiterCountBotTypes_003Eb__5_2(CountTypeBotWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038D3 token=0x60038D3 RVA=0xAB4E10");
        }

        [Token(Token = "0x60038D4")]
        [Address(RVA = "0xAB4E10", Offset = "0xAB3810", VA = "0x180AB4E10")]
        internal int _003CDelemiterCountBotTypes_003Eb__5_1(CountTypeBotWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038D4 token=0x60038D4 RVA=0xAB4E10");
        }
    }

    [Token(Token = "0x4002EDF")]
    public const int BACKEND_MAX = 100;

    [Token(Token = "0x4002EE0")]
    [FieldOffset(Offset = "0x10")]
    protected List<Profile> _simpleProfiles;

    [Token(Token = "0x4002EE1")]
    [FieldOffset(Offset = "0x18")]
    protected bool _startPfoilesLoaded;

    [Token(Token = "0x17000956")]
    public bool StartProfilesLoaded
    {
        [Token(Token = "0x60038C5")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "5")]
        get
        {
            // Reimplemented token=0x060038C5 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._startPfoilesLoaded;
        }
    }

    [Token(Token = "0x17000957")]
    public abstract int BundlesLoading
    {
        [Token(Token = "0x60038C6")]
        get;
    }

    [Token(Token = "0x60038C1")]
    [Address(RVA = "0x1C88B80", Offset = "0x1C87580", VA = "0x181C88B80")]
    public TwoDimensionalDictionary<WildSpawnType, BotDifficulty, IntContainer> CurCacheddProfilesCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038C1 token=0x60038C1 RVA=0x1C88B80");
    }

    [Token(Token = "0x60038C2")]
    [Address(RVA = "0x1C88F50", Offset = "0x1C87950", VA = "0x181C88F50")]
    public static List<List<CountTypeBotWave>> DelemiterCountBotTypes(List<CountTypeBotWave> listWaves)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038C2 token=0x60038C2 RVA=0x1C88F50");
    }

    [Token(Token = "0x60038C3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public virtual void CreateProfile(
        EPlayerSide side,
        WildSpawnType type,
        BotDifficulty botDifficulty,
        Action<Profile> callback,
        bool withDelete
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038C3 token=0x60038C3 RVA=0x6C2000");
    }

    [Token(Token = "0x60038C4")]
    [Address(RVA = "0x1C89D40", Offset = "0x1C88740", VA = "0x181C89D40", Slot = "10")]
    public virtual Task<Profile> CreateProfile(BotCreationData data, CancellationToken cancellationToken, bool withDelete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038C4 token=0x60038C4 RVA=0x1C89D40");
    }

    [Token(Token = "0x60038C7")]
    [Address(RVA = "0x1C89D80", Offset = "0x1C88780", VA = "0x181C89D80", Slot = "12")]
    public virtual void FillBackupProfilesData(DebugBotProfilesStructContainer resultCache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038C7 token=0x60038C7 RVA=0x1C89D80");
    }

    [Token(Token = "0x60038C8")]
    public abstract void AddToTargetBackup(BotDifficulty difficulty, WildSpawnType role, int count);

    [Token(Token = "0x60038C9")]
    [Address(RVA = "0x1C8A1C0", Offset = "0x1C88BC0", VA = "0x181C8A1C0")]
    public Profile GetNewProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038C9 token=0x60038C9 RVA=0x1C8A1C0");
    }

    [Token(Token = "0x60038CA")]
    [Address(RVA = "0x1C8A280", Offset = "0x1C88C80", VA = "0x181C8A280", Slot = "14")]
    protected virtual Profile GetNewProfile(BotCreationData data, bool withDelete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038CA token=0x60038CA RVA=0x1C8A280");
    }

    [Token(Token = "0x60038CB")]
    [Address(RVA = "0x1C8A310", Offset = "0x1C88D10", VA = "0x181C8A310")]
    protected ABotProfileCreator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038CB token=0x60038CB RVA=0x1C8A310");
    }
}
