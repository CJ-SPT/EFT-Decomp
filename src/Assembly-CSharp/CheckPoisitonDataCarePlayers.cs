// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Text;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000840")]
public class CheckPoisitonDataCarePlayers
{
    [Token(Token = "0x2000841")]
    public class CheckPlayerCarePlayers
    {
        [Token(Token = "0x4002FCF")]
        [FieldOffset(Offset = "0x10")]
        private readonly int playerId;

        [Token(Token = "0x4002FD0")]
        [FieldOffset(Offset = "0x14")]
        private readonly Vector3 playerPosition;

        [Token(Token = "0x4002FD1")]
        [FieldOffset(Offset = "0x20")]
        private readonly ISpawnPointCollider spawnPointCollider;

        [Token(Token = "0x4002FD2")]
        [FieldOffset(Offset = "0x28")]
        private readonly bool contain;

        [Token(Token = "0x6003A9C")]
        [Address(RVA = "0x1CA66A0", Offset = "0x1CA50A0", VA = "0x181CA66A0")]
        public CheckPlayerCarePlayers(int playerId, Vector3 playerPosition, ISpawnPointCollider spawnPointCollider, bool contain)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A9C token=0x6003A9C RVA=0x1CA66A0");
        }

        [Token(Token = "0x6003A9D")]
        [Address(RVA = "0x1CA6720", Offset = "0x1CA5120", VA = "0x181CA6720")]
        public StringBuilder Debug()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A9D token=0x6003A9D RVA=0x1CA6720");
        }
    }

    [Token(Token = "0x2000842")]
    public class CheckPlayerCareDist
    {
        [Token(Token = "0x4002FD3")]
        [FieldOffset(Offset = "0x10")]
        private readonly int playerId;

        [Token(Token = "0x4002FD4")]
        [FieldOffset(Offset = "0x14")]
        private readonly Vector3 playerPosition;

        [Token(Token = "0x4002FD5")]
        [FieldOffset(Offset = "0x20")]
        private readonly Vector3 spawnPointPosition;

        [Token(Token = "0x4002FD6")]
        [FieldOffset(Offset = "0x2C")]
        private readonly float sDist;

        [Token(Token = "0x4002FD7")]
        [FieldOffset(Offset = "0x30")]
        private readonly float distanceSqr;

        [Token(Token = "0x6003A9E")]
        [Address(RVA = "0x1CA69A0", Offset = "0x1CA53A0", VA = "0x181CA69A0")]
        public CheckPlayerCareDist(int playerId, Vector3 playerPosition, Vector3 spawnPointPosition, float sDist, float distanceSqr)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A9E token=0x6003A9E RVA=0x1CA69A0");
        }

        [Token(Token = "0x6003A9F")]
        [Address(RVA = "0x1CA69E0", Offset = "0x1CA53E0", VA = "0x181CA69E0")]
        public StringBuilder Debug()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A9F token=0x6003A9F RVA=0x1CA69E0");
        }
    }

    [Token(Token = "0x4002FCA")]
    [FieldOffset(Offset = "0x10")]
    private string _id;

    [Token(Token = "0x4002FCB")]
    [FieldOffset(Offset = "0x18")]
    private bool _carePlayersIsNull;

    [Token(Token = "0x4002FCC")]
    [FieldOffset(Offset = "0x19")]
    private bool _carePlayersIsGood;

    [Token(Token = "0x4002FCD")]
    [FieldOffset(Offset = "0x20")]
    private CheckPlayerCareDist _checkPlayerCareDist;

    [Token(Token = "0x4002FCE")]
    [FieldOffset(Offset = "0x28")]
    private CheckPlayerCarePlayers _checkPlayerCarePlayers;

    [Token(Token = "0x6003A96")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public CheckPoisitonDataCarePlayers(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A96 token=0x6003A96 RVA=0x700780");
    }

    [Token(Token = "0x6003A97")]
    [Address(RVA = "0x1CA61F0", Offset = "0x1CA4BF0", VA = "0x181CA61F0")]
    public StringBuilder DebugInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A97 token=0x6003A97 RVA=0x1CA61F0");
    }

    [Token(Token = "0x6003A98")]
    [Address(RVA = "0x1ABAC60", Offset = "0x1AB9660", VA = "0x181ABAC60")]
    public void CarePlayersIsNull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A98 token=0x6003A98 RVA=0x1ABAC60");
    }

    [Token(Token = "0x6003A99")]
    [Address(RVA = "0x1CA6480", Offset = "0x1CA4E80", VA = "0x181CA6480")]
    public void CheckPlayer(int playerId, Vector3 playerPosition, ISpawnPointCollider spawnPointCollider, bool contain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A99 token=0x6003A99 RVA=0x1CA6480");
    }

    [Token(Token = "0x6003A9A")]
    [Address(RVA = "0x1CA65B0", Offset = "0x1CA4FB0", VA = "0x181CA65B0")]
    public void CheckDist(int playerId, Vector3 playerPosition, Vector3 spawnPointPosition, float sDist, float distanceSqr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A9A token=0x6003A9A RVA=0x1CA65B0");
    }

    [Token(Token = "0x6003A9B")]
    [Address(RVA = "0x13B6D10", Offset = "0x13B5710", VA = "0x1813B6D10")]
    public void CarePlayersIsGood()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A9B token=0x6003A9B RVA=0x13B6D10");
    }
}
