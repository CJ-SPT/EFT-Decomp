// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000811")]
public sealed class GetProfileDataParams : IGetProfileData
{
    [Token(Token = "0x4002F4C")]
    private const float IsBossNoPlayerTime = 10f;

    [Token(Token = "0x4002F4D")]
    public const float LESS_TIME_SPAWN_SEC = 60f;

    [Token(Token = "0x4002F4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly WildSpawnType Role;

    [Token(Token = "0x4002F4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    private readonly BotDifficulty BotDifficulty;

    [Token(Token = "0x4002F50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly float _spawnTime;

    [Token(Token = "0x4002F51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private readonly bool _keepZoneOnSpawn;

    [Token(Token = "0x4002F52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly EPlayerSide? Side__BackingField;

    [Token(Token = "0x4002F53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private int _id;

    [Token(Token = "0x4002F54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static int _idSt;

    [Token(Token = "0x4002F55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private BotSpawnParams SpawnParams__BackingField;

    [Token(Token = "0x17000963")]
    public bool KeepZoneOnSpawn
    {
        [Token(Token = "0x6003921")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80", Slot = "19")]
        get
        {
            // Reimplemented token=0x06003921 nativeRVA=0x804E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._keepZoneOnSpawn;
        }
    }

    [Token(Token = "0x17000964")]
    public EPlayerSide? Side
    {
        [Token(Token = "0x6003922")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "8")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003922 token=0x6003922 RVA=0x710A10"); }
    }

    [Token(Token = "0x17000965")]
    public BotSpawnParams SpawnParams
    {
        [Token(Token = "0x600392A")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600392A nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpawnParams__BackingField;
        }
        [Token(Token = "0x600392B")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0", Slot = "11")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600392B token=0x600392B RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x6003923")]
    [Address(RVA = "0x1C956F0", Offset = "0x1C940F0", VA = "0x181C956F0")]
    public GetProfileDataParams(
        EPlayerSide side,
        WildSpawnType role,
        BotDifficulty botDifficulty,
        float spawnTime,
        [Optional] BotSpawnParams spawnParams,
        bool keepZoneOnSpawn = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003923 token=0x6003923 RVA=0x1C956F0");
    }

    [Token(Token = "0x6003924")]
    [Address(RVA = "0x1C95800", Offset = "0x1C94200", VA = "0x181C95800", Slot = "4")]
    public bool TryGetRole(out WildSpawnType role, out BotDifficulty difficulty)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003924 token=0x6003924 RVA=0x1C95800");
    }

    [Token(Token = "0x6003925")]
    [Address(RVA = "0x1C95810", Offset = "0x1C94210", VA = "0x181C95810", Slot = "5")]
    public Profile ChooseProfile(List<Profile> profiles2Select, bool withDelete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003925 token=0x6003925 RVA=0x1C95810");
    }

    [Token(Token = "0x6003926")]
    [Address(RVA = "0x1C959F0", Offset = "0x1C943F0", VA = "0x181C959F0", Slot = "6")]
    public CountTypeBotWave[] PrepareToLoadBackend(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003926 token=0x6003926 RVA=0x1C959F0");
    }

    [Token(Token = "0x6003927")]
    [Address(RVA = "0xC85400", Offset = "0xC83E00", VA = "0x180C85400", Slot = "7")]
    public bool IsValidSpawnType(WildSpawnType wildSpawnType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003927 token=0x6003927 RVA=0xC85400");
    }

    [Token(Token = "0x6003928")]
    [Address(RVA = "0x1C95B10", Offset = "0x1C94510", VA = "0x181C95B10")]
    public bool SameSide(EPlayerSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003928 token=0x6003928 RVA=0x1C95B10");
    }

    [Token(Token = "0x6003929")]
    [Address(RVA = "0x1C95B70", Offset = "0x1C94570", VA = "0x181C95B70", Slot = "9")]
    public string GetDebugLocalName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003929 token=0x6003929 RVA=0x1C95B70");
    }

    [Token(Token = "0x600392C")]
    [Address(RVA = "0x1C95E40", Offset = "0x1C94840", VA = "0x181C95E40", Slot = "12")]
    public string GetDebugData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600392C token=0x600392C RVA=0x1C95E40");
    }

    [Token(Token = "0x600392D")]
    [Address(RVA = "0x1C96130", Offset = "0x1C94B30", VA = "0x181C96130", Slot = "13")]
    public bool ShallChooseByData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600392D token=0x600392D RVA=0x1C96130");
    }

    [Token(Token = "0x600392E")]
    [Address(RVA = "0x1C96160", Offset = "0x1C94B60", VA = "0x181C96160", Slot = "15")]
    public bool IsZeroWave()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600392E token=0x600392E RVA=0x1C96160");
    }

    [Token(Token = "0x600392F")]
    [Address(RVA = "0x1C96170", Offset = "0x1C94B70", VA = "0x181C96170", Slot = "16")]
    public bool IsBossOrFollower()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600392F token=0x600392F RVA=0x1C96170");
    }

    [Token(Token = "0x6003930")]
    [Address(RVA = "0x1C961C0", Offset = "0x1C94BC0", VA = "0x181C961C0", Slot = "17")]
    public bool IsSpawnOnStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003930 token=0x6003930 RVA=0x1C961C0");
    }

    [Token(Token = "0x6003931")]
    [Address(RVA = "0x1C961E0", Offset = "0x1C94BE0", VA = "0x181C961E0", Slot = "18")]
    public bool CanAtZoneByType(BotZone botZone, BotZonesLeaveController botsControllerZonesLeaveController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003931 token=0x6003931 RVA=0x1C961E0");
    }

    [Token(Token = "0x6003932")]
    [Address(RVA = "0x1C96210", Offset = "0x1C94C10", VA = "0x181C96210")]
    public bool CanSpawnByHour(int timeHour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003932 token=0x6003932 RVA=0x1C96210");
    }

    [Token(Token = "0x6003933")]
    [Address(RVA = "0x1C96250", Offset = "0x1C94C50", VA = "0x181C96250")]
    private bool IsDayTime(int timeHour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003933 token=0x6003933 RVA=0x1C96250");
    }

    [Token(Token = "0x6003934")]
    [Address(RVA = "0x1C96260", Offset = "0x1C94C60", VA = "0x181C96260", Slot = "14")]
    public bool IsBossOrFollowerByTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003934 token=0x6003934 RVA=0x1C96260");
    }

    [Token(Token = "0x6003935")]
    [Address(RVA = "0x1C962E0", Offset = "0x1C94CE0", VA = "0x181C962E0")]
    [CompilerGenerated]
    private bool _003CChooseProfile_003Eb__15_0(Profile x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003935 token=0x6003935 RVA=0x1C962E0");
    }
}
