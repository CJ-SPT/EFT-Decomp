// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004F3")]
public class BotFindPlaceToShoot : BotData
{
    [Token(Token = "0x4001B2E")]
    [FieldOffset(Offset = "0x18")]
    private readonly float PerfectDist;

    [Token(Token = "0x4001B2F")]
    [FieldOffset(Offset = "0x1C")]
    private readonly float RadCircle;

    [Token(Token = "0x4001B30")]
    [FieldOffset(Offset = "0x20")]
    private float _nextSearch;

    [Token(Token = "0x4001B31")]
    [FieldOffset(Offset = "0x24")]
    private readonly float MinDist;

    [Token(Token = "0x4001B32")]
    [FieldOffset(Offset = "0x28")]
    private float _angToOffset;

    [Token(Token = "0x4001B33")]
    [FieldOffset(Offset = "0x2C")]
    private Vector3 _lastDir;

    [Token(Token = "0x4001B34")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<Vector3> _offsets1;

    [Token(Token = "0x4001B35")]
    [FieldOffset(Offset = "0x40")]
    private readonly float _periodCheck;

    [Token(Token = "0x4001B36")]
    [FieldOffset(Offset = "0x44")]
    private EShootPositionType _shootPositionType;

    [Token(Token = "0x4001B37")]
    [FieldOffset(Offset = "0x48")]
    private EBotFindPlaceType _findPlace;

    [Token(Token = "0x4001B38")]
    [FieldOffset(Offset = "0x4C")]
    private Vector3 _offsetWeapon;

    [Token(Token = "0x4001B39")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Vector3? LastGoodPoint__BackingField;

    [Token(Token = "0x4001B3A")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private ShootToPoint LastGoodPointShoot__BackingField;

    [Token(Token = "0x170005CB")]
    public EShootPositionType ShootPositionType
    {
        [Token(Token = "0x60024A3")]
        [Address(RVA = "0x954BF0", Offset = "0x9535F0", VA = "0x180954BF0")]
        get
        {
            // Reimplemented token=0x060024A3 nativeRVA=0x954BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._shootPositionType;
        }
    }

    [Token(Token = "0x170005CC")]
    public Vector3? LastGoodPoint
    {
        [Token(Token = "0x60024A4")]
        [Address(RVA = "0x1AAC9C0", Offset = "0x1AAB3C0", VA = "0x181AAC9C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024A4 token=0x60024A4 RVA=0x1AAC9C0"); }
        [Token(Token = "0x60024A5")]
        [Address(RVA = "0x1AAC9D0", Offset = "0x1AAB3D0", VA = "0x181AAC9D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024A5 token=0x60024A5 RVA=0x1AAC9D0"); }
    }

    [Token(Token = "0x170005CD")]
    public ShootToPoint LastGoodPointShoot
    {
        [Token(Token = "0x60024A6")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060024A6 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastGoodPointShoot__BackingField;
        }
        [Token(Token = "0x60024A7")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024A7 token=0x60024A7 RVA=0x722840"); }
    }

    [Token(Token = "0x60024A8")]
    [Address(RVA = "0x1AAC9E0", Offset = "0x1AAB3E0", VA = "0x181AAC9E0")]
    public BotFindPlaceToShoot(BotOwner owner, int dist, int minDist, float periodCheck, EBotFindPlaceType findPlace)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024A8 token=0x60024A8 RVA=0x1AAC9E0");
    }

    [Token(Token = "0x60024A9")]
    [Address(RVA = "0x1AACBE0", Offset = "0x1AAB5E0", VA = "0x181AACBE0")]
    public bool ManualUpdateSearch(ShootToPoint shootTarget, float minEnemyDist, out Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024A9 token=0x60024A9 RVA=0x1AACBE0");
    }

    [Token(Token = "0x60024AA")]
    [Address(RVA = "0x1AACD70", Offset = "0x1AAB770", VA = "0x181AACD70")]
    public void Drop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024AA token=0x60024AA RVA=0x1AACD70");
    }

    [Token(Token = "0x60024AB")]
    [Address(RVA = "0x1AACDD0", Offset = "0x1AAB7D0", VA = "0x181AACDD0")]
    public void Set(EShootPositionType positionType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024AB token=0x60024AB RVA=0x1AACDD0");
    }

    [Token(Token = "0x60024AC")]
    [Address(RVA = "0x1AACE90", Offset = "0x1AAB890", VA = "0x181AACE90")]
    public bool IsShootToThis(ShootToPoint pointToTest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024AC token=0x60024AC RVA=0x1AACE90");
    }

    [Token(Token = "0x60024AD")]
    [Address(RVA = "0x1AACF40", Offset = "0x1AAB940", VA = "0x181AACF40")]
    private void RecalcOffsets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024AD token=0x60024AD RVA=0x1AACF40");
    }

    [Token(Token = "0x60024AE")]
    [Address(RVA = "0x1AAD2A0", Offset = "0x1AABCA0", VA = "0x181AAD2A0")]
    private bool TryTestShoot(ShootToPoint shootTarget, float minEnemyDist, out Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024AE token=0x60024AE RVA=0x1AAD2A0");
    }

    [Token(Token = "0x60024AF")]
    [Address(RVA = "0x1AADAC0", Offset = "0x1AAC4C0", VA = "0x181AADAC0")]
    private bool Type2PointTest(Vector3 pointToTest, ShootToPoint shoot, out Vector3 navMeshPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024AF token=0x60024AF RVA=0x1AADAC0");
    }
}
