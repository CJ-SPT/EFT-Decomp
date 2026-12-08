// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000674")]
public class BotPersonalStats
{
    [Token(Token = "0x4002729")]
    public const float DIST1 = 13f;

    [Token(Token = "0x400272A")]
    public const float DIST2 = 27f;

    [Token(Token = "0x400272B")]
    public const float DIST3 = 43f;

    [Token(Token = "0x400272C")]
    public const float DIST4 = 60f;

    [Token(Token = "0x400272D")]
    public const float DIST5 = 86f;

    [Token(Token = "0x400272E")]
    public const float DIST6 = 120f;

    [Token(Token = "0x400272F")]
    public const float DIST7 = 160f;

    [Token(Token = "0x4002730")]
    private const string NULL_ID = "Null_id";

    [Token(Token = "0x4002731")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static float[] DISTANCES;

    [Token(Token = "0x4002732")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    public static int STAT_INDEX;

    [Token(Token = "0x4002733")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public float LifeTime;

    [Token(Token = "0x4002734")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    public int CoverPointsTaken;

    [Token(Token = "0x4002735")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public bool IsDead;

    [Token(Token = "0x4002736")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    public float TotaTimeInCover;

    [Token(Token = "0x4002737")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public float middleGrendaThrowDist;

    [Token(Token = "0x4002738")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    public float MiddleTimeInCover;

    [Token(Token = "0x4002739")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public string WeaponType;

    [Token(Token = "0x400273A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public string Zone;

    [Token(Token = "0x400273B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public string MySide;

    [Token(Token = "0x400273C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public string ProfileId;

    [Token(Token = "0x400273D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public string Difficulty;

    [Token(Token = "0x400273E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public float TotalDamage;

    [Token(Token = "0x400273F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    public float BornTime;

    [Token(Token = "0x4002740")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public int HaveGrenadesStart;

    [Token(Token = "0x4002741")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    public int GrenadeTrowed;

    [Token(Token = "0x4002742")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public int KilledByGrenade;

    [Token(Token = "0x4002743")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public Dictionary<string, TargetStats> targetStats;

    [Token(Token = "0x4002744")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public Dictionary<string, TargetStats> HitsGain;

    [Token(Token = "0x4002745")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public Dictionary<string, KillInfo> Frags;

    [Token(Token = "0x4002746")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public Dictionary<BotStandByType, float> StandByTimes;

    [Token(Token = "0x4002747")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public GainSightStat gainSightStats;

    [Token(Token = "0x4002748")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public AimingStats AimingStats;

    [Token(Token = "0x4002749")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private float TimeComeToCover;

    [Token(Token = "0x400274A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private BotOwner _owner;

    [Token(Token = "0x400274B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private bool isWritten;

    [Token(Token = "0x400274C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    private float curStandByTime;

    [Token(Token = "0x400274D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    public string WildType;

    [Token(Token = "0x400274E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private Action<string, DamageInfo> m_OnKillTarget;

    [Token(Token = "0x400274F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Action<IPlayer, DamageInfo, EBodyPart> m_OnHitTarget;

    [Token(Token = "0x4002750")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private bool isEnable;

    [Token(Token = "0x1700083A")]
    public bool IsEnable
    {
        [Token(Token = "0x60030E8")]
        [Address(RVA = "0x171B860", Offset = "0x171A260", VA = "0x18171B860")]
        get
        {
            // Reimplemented token=0x060030E8 nativeRVA=0x171B860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.isEnable;
        }
    }

    [Token(Token = "0x1400006D")]
    public event Action<string, DamageInfo> OnKillTarget
    {
        [Token(Token = "0x60030E4")]
        [Address(RVA = "0x1BC0F50", Offset = "0x1BBF950", VA = "0x181BC0F50")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030E4 token=0x60030E4 RVA=0x1BC0F50"); }
        [Token(Token = "0x60030E5")]
        [Address(RVA = "0x1BC1070", Offset = "0x1BBFA70", VA = "0x181BC1070")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030E5 token=0x60030E5 RVA=0x1BC1070"); }
    }

    [Token(Token = "0x1400006E")]
    public event Action<IPlayer, DamageInfo, EBodyPart> OnHitTarget
    {
        [Token(Token = "0x60030E6")]
        [Address(RVA = "0x1BC1190", Offset = "0x1BBFB90", VA = "0x181BC1190")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030E6 token=0x60030E6 RVA=0x1BC1190"); }
        [Token(Token = "0x60030E7")]
        [Address(RVA = "0x1BC12B0", Offset = "0x1BBFCB0", VA = "0x181BC12B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030E7 token=0x60030E7 RVA=0x1BC12B0"); }
    }

    [Token(Token = "0x60030E3")]
    [Address(RVA = "0x1BC0E50", Offset = "0x1BBF850", VA = "0x181BC0E50")]
    public static int GetIndex(float d)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030E3 token=0x60030E3 RVA=0x1BC0E50");
    }

    [Token(Token = "0x60030E9")]
    [Address(RVA = "0x1BC13D0", Offset = "0x1BBFDD0", VA = "0x181BC13D0")]
    public void Init(BotOwner owner, string Zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030E9 token=0x60030E9 RVA=0x1BC13D0");
    }

    [Token(Token = "0x60030EA")]
    [Address(RVA = "0x1BC1C90", Offset = "0x1BC0690", VA = "0x181BC1C90")]
    public void Enable(bool val = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030EA token=0x60030EA RVA=0x1BC1C90");
    }

    [Token(Token = "0x60030EB")]
    [Address(RVA = "0x1BC1E30", Offset = "0x1BC0830", VA = "0x181BC1E30")]
    public void SetWeapon(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030EB token=0x60030EB RVA=0x1BC1E30");
    }

    [Token(Token = "0x60030EC")]
    [Address(RVA = "0x1BC1F70", Offset = "0x1BC0970", VA = "0x181BC1F70")]
    public int GetShootByTarget(EnemyInfo person)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030EC token=0x60030EC RVA=0x1BC1F70");
    }

    [Token(Token = "0x60030ED")]
    [Address(RVA = "0x1BC2030", Offset = "0x1BC0A30", VA = "0x181BC2030")]
    public void ShootToTarget(EnemyInfo person, [Optional] Vector3? pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030ED token=0x60030ED RVA=0x1BC2030");
    }

    [Token(Token = "0x60030EE")]
    [Address(RVA = "0x1BC2480", Offset = "0x1BC0E80", VA = "0x181BC2480")]
    public void KillTarget(string killer, DamageInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030EE token=0x60030EE RVA=0x1BC2480");
    }

    [Token(Token = "0x60030EF")]
    [Address(RVA = "0x1BC26D0", Offset = "0x1BC10D0", VA = "0x181BC26D0")]
    public void HitTarget(IPlayer person, DamageInfo damageInfo, EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030EF token=0x60030EF RVA=0x1BC26D0");
    }

    [Token(Token = "0x60030F0")]
    [Address(RVA = "0x1BC3060", Offset = "0x1BC1A60", VA = "0x181BC3060")]
    public void GrendateThrow(Vector3? trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030F0 token=0x60030F0 RVA=0x1BC3060");
    }

    [Token(Token = "0x60030F1")]
    [Address(RVA = "0x1BC3190", Offset = "0x1BC1B90", VA = "0x181BC3190")]
    public void Death(EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030F1 token=0x60030F1 RVA=0x1BC3190");
    }

    [Token(Token = "0x60030F2")]
    [Address(RVA = "0x1BC3230", Offset = "0x1BC1C30", VA = "0x181BC3230")]
    public void CoverTaken()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030F2 token=0x60030F2 RVA=0x1BC3230");
    }

    [Token(Token = "0x60030F3")]
    [Address(RVA = "0x1BC3290", Offset = "0x1BC1C90", VA = "0x181BC3290")]
    public void LeaveCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030F3 token=0x60030F3 RVA=0x1BC3290");
    }

    [Token(Token = "0x60030F4")]
    [Address(RVA = "0x1BC3320", Offset = "0x1BC1D20", VA = "0x181BC3320")]
    public void GetHit(DamageInfo damageInfo, EBodyPart bodyType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030F4 token=0x60030F4 RVA=0x1BC3320");
    }

    [Token(Token = "0x60030F5")]
    [Address(RVA = "0x1BC3CD0", Offset = "0x1BC26D0", VA = "0x181BC3CD0")]
    public void AddGetVision(float distanceToEnemy, float visibilityK)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030F5 token=0x60030F5 RVA=0x1BC3CD0");
    }

    [Token(Token = "0x60030F6")]
    [Address(RVA = "0x1BC3DE0", Offset = "0x1BC27E0", VA = "0x181BC3DE0")]
    public void Aim(Vector3 to, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030F6 token=0x60030F6 RVA=0x1BC3DE0");
    }

    [Token(Token = "0x60030F7")]
    [Address(RVA = "0x1BC40B0", Offset = "0x1BC2AB0", VA = "0x181BC40B0")]
    public void SetStandByState(BotStandByType prevByType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030F7 token=0x60030F7 RVA=0x1BC40B0");
    }

    [Token(Token = "0x60030F8")]
    [Address(RVA = "0x1BC4210", Offset = "0x1BC2C10", VA = "0x181BC4210")]
    private void WriteToFile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030F8 token=0x60030F8 RVA=0x1BC4210");
    }

    [Token(Token = "0x60030F9")]
    [Address(RVA = "0x1BC4360", Offset = "0x1BC2D60", VA = "0x181BC4360")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030F9 token=0x60030F9 RVA=0x1BC4360");
    }

    [Token(Token = "0x60030FA")]
    [Address(RVA = "0x1BC45A0", Offset = "0x1BC2FA0", VA = "0x181BC45A0")]
    public BotPersonalStats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030FA token=0x60030FA RVA=0x1BC45A0");
    }

    [Token(Token = "0x60030FB")]
    [Address(RVA = "0x1BC4910", Offset = "0x1BC3310", VA = "0x181BC4910")]
    static BotPersonalStats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060030FB token=0x60030FB RVA=0x1BC4910");
    }
}
