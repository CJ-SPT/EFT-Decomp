// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000843")]
public class ScavsTogetherDebug
{
    [Token(Token = "0x2000844")]
    public class ScavsTogetherDebugPointCheck
    {
        [Token(Token = "0x4002FDF")]
        [FieldOffset(Offset = "0x10")]
        private readonly ISpawnPoint _spawnPoint;

        [Token(Token = "0x4002FE0")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private bool NotOccupied__BackingField;

        [Token(Token = "0x4002FE1")]
        [FieldOffset(Offset = "0x1C")]
        [CompilerGenerated]
        private float SDist__BackingField;

        [Token(Token = "0x17000979")]
        public bool NotOccupied
        {
            [Token(Token = "0x6003AA8")]
            [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06003AA8 nativeRVA=0x8BBC40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.NotOccupied__BackingField;
            }
            [Token(Token = "0x6003AA9")]
            [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06003AA9 nativeRVA=0x9624D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.NotOccupied__BackingField = value;
            }
        }

        [Token(Token = "0x1700097A")]
        public float SDist
        {
            [Token(Token = "0x6003AAA")]
            [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06003AAA nativeRVA=0x8ADD10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.SDist__BackingField;
            }
            [Token(Token = "0x6003AAB")]
            [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06003AAB nativeRVA=0xE16D00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.SDist__BackingField = value;
            }
        }

        [Token(Token = "0x6003AAC")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public ScavsTogetherDebugPointCheck(ISpawnPoint spawnPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AAC token=0x6003AAC RVA=0x700780");
        }

        [Token(Token = "0x6003AAD")]
        [Address(RVA = "0x1CA7500", Offset = "0x1CA5F00", VA = "0x181CA7500")]
        public StringBuilder DebugInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AAD token=0x6003AAD RVA=0x1CA7500");
        }
    }

    [Token(Token = "0x4002FD8")]
    [FieldOffset(Offset = "0x10")]
    public bool Inited;

    [Token(Token = "0x4002FD9")]
    [FieldOffset(Offset = "0x18")]
    private ISpawnPoint _groupPlayerIsNullISpawnPoint;

    [Token(Token = "0x4002FDA")]
    [FieldOffset(Offset = "0x20")]
    private Vector3? _groupCenter;

    [Token(Token = "0x4002FDB")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<ScavsTogetherDebugPointCheck> _pointChecks;

    [Token(Token = "0x4002FDC")]
    [FieldOffset(Offset = "0x38")]
    private ScavsTogetherDebugPointCheck _curPointToCheck;

    [Token(Token = "0x4002FDD")]
    [FieldOffset(Offset = "0x40")]
    private ISpawnPoint _closest;

    [Token(Token = "0x4002FDE")]
    [FieldOffset(Offset = "0x48")]
    private float ClosesttmpDist;

    [Token(Token = "0x6003AA0")]
    [Address(RVA = "0x1CA6D10", Offset = "0x1CA5710", VA = "0x181CA6D10")]
    public StringBuilder DebugInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AA0 token=0x6003AA0 RVA=0x1CA6D10");
    }

    [Token(Token = "0x6003AA1")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    public void GroupPlayerIsNull(ISpawnPoint spawnPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AA1 token=0x6003AA1 RVA=0x759C30");
    }

    [Token(Token = "0x6003AA2")]
    [Address(RVA = "0x1CA71C0", Offset = "0x1CA5BC0", VA = "0x181CA71C0")]
    public void SetGroupCenter(Vector3 groupCenter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AA2 token=0x6003AA2 RVA=0x1CA71C0");
    }

    [Token(Token = "0x6003AA3")]
    [Address(RVA = "0x1CA7230", Offset = "0x1CA5C30", VA = "0x181CA7230")]
    public void CheckValidPoints(ISpawnPoint validPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AA3 token=0x6003AA3 RVA=0x1CA7230");
    }

    [Token(Token = "0x6003AA4")]
    [Address(RVA = "0x1CA73A0", Offset = "0x1CA5DA0", VA = "0x181CA73A0")]
    public void CheckValidPointsIsOccupied(bool notOccupied)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AA4 token=0x6003AA4 RVA=0x1CA73A0");
    }

    [Token(Token = "0x6003AA5")]
    [Address(RVA = "0x1CA73C0", Offset = "0x1CA5DC0", VA = "0x181CA73C0")]
    public void CheckValidPointsSDist(float sDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AA5 token=0x6003AA5 RVA=0x1CA73C0");
    }

    [Token(Token = "0x6003AA6")]
    [Address(RVA = "0x1CA73E0", Offset = "0x1CA5DE0", VA = "0x181CA73E0")]
    public void SetClosest(ISpawnPoint closest, float tmpDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AA6 token=0x6003AA6 RVA=0x1CA73E0");
    }

    [Token(Token = "0x6003AA7")]
    [Address(RVA = "0x1CA7440", Offset = "0x1CA5E40", VA = "0x181CA7440")]
    public ScavsTogetherDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AA7 token=0x6003AA7 RVA=0x1CA7440");
    }
}
