// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000819")]
public sealed class ServerDebugProfileDataParams : IGetProfileData
{
    [Token(Token = "0x4002F63")]
    [FieldOffset(Offset = "0x10")]
    private readonly WildSpawnType Type;

    [Token(Token = "0x4002F64")]
    [FieldOffset(Offset = "0x14")]
    private readonly BotDifficulty BotDifficulty;

    [Token(Token = "0x4002F65")]
    [FieldOffset(Offset = "0x18")]
    private readonly Profile _profile;

    [Token(Token = "0x4002F66")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly bool KeepZoneOnSpawn__BackingField;

    [Token(Token = "0x4002F67")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private BotSpawnParams SpawnParams__BackingField;

    [Token(Token = "0x17000973")]
    public bool KeepZoneOnSpawn
    {
        [Token(Token = "0x6003980")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "19")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003980 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.KeepZoneOnSpawn__BackingField;
        }
    }

    [Token(Token = "0x17000974")]
    public EPlayerSide? Side
    {
        [Token(Token = "0x6003988")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003988 token=0x6003988 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x17000975")]
    public BotSpawnParams SpawnParams
    {
        [Token(Token = "0x600398A")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600398A nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpawnParams__BackingField;
        }
        [Token(Token = "0x600398B")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0", Slot = "11")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600398B token=0x600398B RVA=0x7246B0"); }
    }

    [Token(Token = "0x600397C")]
    [Address(RVA = "0x1C97450", Offset = "0x1C95E50", VA = "0x181C97450")]
    public ServerDebugProfileDataParams(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600397C token=0x600397C RVA=0x1C97450");
    }

    [Token(Token = "0x600397D")]
    [Address(RVA = "0x1C95800", Offset = "0x1C94200", VA = "0x181C95800", Slot = "4")]
    public bool TryGetRole(out WildSpawnType role, out BotDifficulty difficulty)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600397D token=0x600397D RVA=0x1C95800");
    }

    [Token(Token = "0x600397E")]
    [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "5")]
    public Profile ChooseProfile(List<Profile> profiles2Select, bool withDelete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600397E token=0x600397E RVA=0x765DD0");
    }

    [Token(Token = "0x600397F")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "18")]
    public bool CanAtZoneByType(BotZone botZone, BotZonesLeaveController botsControllerZonesLeaveController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600397F token=0x600397F RVA=0x746A10");
    }

    [Token(Token = "0x6003981")]
    [Address(RVA = "0x1C975D0", Offset = "0x1C95FD0", VA = "0x181C975D0", Slot = "6")]
    public CountTypeBotWave[] PrepareToLoadBackend(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003981 token=0x6003981 RVA=0x1C975D0");
    }

    [Token(Token = "0x6003982")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
    public bool CanSpawnByHour(int timeHour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003982 token=0x6003982 RVA=0x746A10");
    }

    [Token(Token = "0x6003983")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
    public bool IsSpawnOnStart()
    {
        // Reimplemented token=0x06003983 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6003984")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool IsValidSpawnType(WildSpawnType wildSpawnType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003984 token=0x6003984 RVA=0x746A10");
    }

    [Token(Token = "0x6003985")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "15")]
    public bool IsZeroWave()
    {
        // Reimplemented token=0x06003985 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6003986")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "16")]
    public bool IsBossOrFollower()
    {
        // Reimplemented token=0x06003986 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6003987")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "14")]
    public bool IsBossOrFollowerByTime()
    {
        // Reimplemented token=0x06003987 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6003989")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "13")]
    public bool ShallChooseByData()
    {
        // Reimplemented token=0x06003989 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x600398C")]
    [Address(RVA = "0x1C97740", Offset = "0x1C96140", VA = "0x181C97740", Slot = "9")]
    public string GetDebugLocalName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600398C token=0x600398C RVA=0x1C97740");
    }

    [Token(Token = "0x600398D")]
    [Address(RVA = "0x1C977C0", Offset = "0x1C961C0", VA = "0x181C977C0", Slot = "12")]
    public string GetDebugData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600398D token=0x600398D RVA=0x1C977C0");
    }
}
