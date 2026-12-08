// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000818")]
public sealed class LocalDebugProfileDataParams : IGetProfileData
{
    [Token(Token = "0x4002F60")]
    [FieldOffset(Offset = "0x10")]
    private readonly DebugBotProfileChooser _profileChooser;

    [Token(Token = "0x4002F61")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private readonly bool KeepZoneOnSpawn__BackingField;

    [Token(Token = "0x4002F62")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private BotSpawnParams SpawnParams__BackingField;

    [Token(Token = "0x17000970")]
    public bool KeepZoneOnSpawn
    {
        [Token(Token = "0x600396E")]
        [Address(RVA = "0xBFB2E0", Offset = "0xBF9CE0", VA = "0x180BFB2E0", Slot = "19")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600396E nativeRVA=0xBFB2E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.KeepZoneOnSpawn__BackingField;
        }
    }

    [Token(Token = "0x17000971")]
    public EPlayerSide? Side
    {
        [Token(Token = "0x6003976")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003976 token=0x6003976 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x17000972")]
    public BotSpawnParams SpawnParams
    {
        [Token(Token = "0x6003978")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003978 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpawnParams__BackingField;
        }
        [Token(Token = "0x6003979")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30", Slot = "11")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003979 token=0x6003979 RVA=0x759C30"); }
    }

    [Token(Token = "0x600396A")]
    [Address(RVA = "0x1C97170", Offset = "0x1C95B70", VA = "0x181C97170")]
    public LocalDebugProfileDataParams(DebugBotProfileChooser profileChooser)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600396A token=0x600396A RVA=0x1C97170");
    }

    [Token(Token = "0x600396B")]
    [Address(RVA = "0x1C972B0", Offset = "0x1C95CB0", VA = "0x181C972B0", Slot = "4")]
    public bool TryGetRole(out WildSpawnType role, out BotDifficulty difficulty)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600396B token=0x600396B RVA=0x1C972B0");
    }

    [Token(Token = "0x600396C")]
    [Address(RVA = "0x1C972F0", Offset = "0x1C95CF0", VA = "0x181C972F0", Slot = "5")]
    public Profile ChooseProfile(List<Profile> profiles2Select, bool withDelete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600396C token=0x600396C RVA=0x1C972F0");
    }

    [Token(Token = "0x600396D")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "18")]
    public bool CanAtZoneByType(BotZone botZone, BotZonesLeaveController botsControllerZonesLeaveController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600396D token=0x600396D RVA=0x746A10");
    }

    [Token(Token = "0x600396F")]
    [Address(RVA = "0x1C97330", Offset = "0x1C95D30", VA = "0x181C97330", Slot = "6")]
    public CountTypeBotWave[] PrepareToLoadBackend(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600396F token=0x600396F RVA=0x1C97330");
    }

    [Token(Token = "0x6003970")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool IsValidSpawnType(WildSpawnType wildSpawnType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003970 token=0x6003970 RVA=0x746A10");
    }

    [Token(Token = "0x6003971")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "16")]
    public bool IsBossOrFollower()
    {
        // Reimplemented token=0x06003971 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6003972")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
    public bool CanSpawnByHour(int timeHour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003972 token=0x6003972 RVA=0x746A10");
    }

    [Token(Token = "0x6003973")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "15")]
    public bool IsZeroWave()
    {
        // Reimplemented token=0x06003973 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6003974")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
    public bool IsSpawnOnStart()
    {
        // Reimplemented token=0x06003974 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6003975")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "14")]
    public bool IsBossOrFollowerByTime()
    {
        // Reimplemented token=0x06003975 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6003977")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "13")]
    public bool ShallChooseByData()
    {
        // Reimplemented token=0x06003977 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x600397A")]
    [Address(RVA = "0x1C97370", Offset = "0x1C95D70", VA = "0x181C97370", Slot = "9")]
    public string GetDebugLocalName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600397A token=0x600397A RVA=0x1C97370");
    }

    [Token(Token = "0x600397B")]
    [Address(RVA = "0x1C97410", Offset = "0x1C95E10", VA = "0x181C97410", Slot = "12")]
    public string GetDebugData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600397B token=0x600397B RVA=0x1C97410");
    }
}
