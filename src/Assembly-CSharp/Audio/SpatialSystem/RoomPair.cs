// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Mathematics;

namespace Audio.SpatialSystem;

[Serializable]
[Token(Token = "0x2001153")]
public class RoomPair : IEquatable<RoomPair>, IBinarySerializable
{
    [Serializable]
    [Token(Token = "0x2001154")]
    public struct Route : IBinarySerializable
    {
        [Token(Token = "0x4006A43")]
        [FieldOffset(Offset = "0x0")]
        public short[] PortalIDs;

        [Token(Token = "0x4006A44")]
        [FieldOffset(Offset = "0x8")]
        public float HeuristicCost;

        [Token(Token = "0x4006A45")]
        [FieldOffset(Offset = "0xC")]
        public float TraverseDistance;

        [Token(Token = "0x6007261")]
        [Address(RVA = "0x21E3620", Offset = "0x21E2020", VA = "0x1821E3620", Slot = "4")]
        public void Write(BinaryWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007261 token=0x6007261 RVA=0x21E3620");
        }

        [Token(Token = "0x6007262")]
        [Address(RVA = "0x21E3730", Offset = "0x21E2130", VA = "0x1821E3730", Slot = "5")]
        public void Read(BinaryReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007262 token=0x6007262 RVA=0x21E3730");
        }
    }

    [Serializable]
    [Token(Token = "0x2001155")]
    public struct AudioPortalData
    {
        [Token(Token = "0x4006A46")]
        [FieldOffset(Offset = "0x0")]
        public float closureLevel;

        [Token(Token = "0x4006A47")]
        [FieldOffset(Offset = "0x4")]
        public float3 center;

        [Token(Token = "0x4006A48")]
        [FieldOffset(Offset = "0x10")]
        public float traversalMaxCost;

        [Token(Token = "0x4006A49")]
        [FieldOffset(Offset = "0x14")]
        public float depth;

        [Token(Token = "0x4006A4A")]
        [FieldOffset(Offset = "0x18")]
        public float frontRoomWallOcclusion;

        [Token(Token = "0x4006A4B")]
        [FieldOffset(Offset = "0x1C")]
        public float backRoomWallOcclusion;

        [Token(Token = "0x4006A4C")]
        [FieldOffset(Offset = "0x20")]
        public bool isFrontRoomOutdoor;

        [Token(Token = "0x4006A4D")]
        [FieldOffset(Offset = "0x21")]
        public bool isBackRoomOutdoor;

        [Token(Token = "0x4006A4E")]
        [FieldOffset(Offset = "0x24")]
        public float3 portalNormal;

        [Token(Token = "0x4006A4F")]
        [FieldOffset(Offset = "0x30")]
        public float3 portalRight;

        [Token(Token = "0x4006A50")]
        [FieldOffset(Offset = "0x3C")]
        public float3 portalUp;

        [Token(Token = "0x4006A51")]
        [FieldOffset(Offset = "0x48")]
        public float2 portalHalfSize;
    }

    [Serializable]
    [Token(Token = "0x2001156")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4006A52")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4006A53")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Route, int> _003C_003E9__7_0;

        [Token(Token = "0x6007263")]
        [Address(RVA = "0x21E3970", Offset = "0x21E2370", VA = "0x1821E3970")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007263 token=0x6007263 RVA=0x21E3970");
        }

        [Token(Token = "0x6007264")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007264 token=0x6007264 RVA=0x6C2000");
        }

        [Token(Token = "0x6007265")]
        [Address(RVA = "0x21E3A10", Offset = "0x21E2410", VA = "0x1821E3A10")]
        internal int _003C_002Ector_003Eb__7_0(Route x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007265 token=0x6007265 RVA=0x21E3A10");
        }
    }

    [Token(Token = "0x4006A3D")]
    [FieldOffset(Offset = "0x10")]
    public uint ID;

    [Token(Token = "0x4006A3E")]
    [FieldOffset(Offset = "0x14")]
    public short FirstRoomID;

    [Token(Token = "0x4006A3F")]
    [FieldOffset(Offset = "0x16")]
    public short SecondRoomID;

    [Token(Token = "0x4006A40")]
    [FieldOffset(Offset = "0x18")]
    public Route[] Routes;

    [Token(Token = "0x4006A41")]
    [FieldOffset(Offset = "0x20")]
    public int TotalPortalsCount;

    [Token(Token = "0x4006A42")]
    [FieldOffset(Offset = "0x24")]
    public byte ShortestRouteLength;

    [Token(Token = "0x6007259")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RoomPair()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007259 token=0x6007259 RVA=0x6C2000");
    }

    [Token(Token = "0x600725A")]
    [Address(RVA = "0x21E2E10", Offset = "0x21E1810", VA = "0x1821E2E10")]
    public RoomPair(uint id, SpatialAudioRoom firstRoom, SpatialAudioRoom secondRoom, Route[] routes, int totalPortalsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600725A token=0x600725A RVA=0x21E2E10");
    }

    [Token(Token = "0x600725B")]
    [Address(RVA = "0x21E3160", Offset = "0x21E1B60", VA = "0x1821E3160")]
    public bool IsMatch(ISpatialAudioRoom firstRoom, ISpatialAudioRoom secondRoom, out bool isReversed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600725B token=0x600725B RVA=0x21E3160");
    }

    [Token(Token = "0x600725C")]
    [Address(RVA = "0x21E3260", Offset = "0x21E1C60", VA = "0x1821E3260", Slot = "4")]
    public bool Equals(RoomPair other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600725C token=0x600725C RVA=0x21E3260");
    }

    [Token(Token = "0x600725D")]
    [Address(RVA = "0x21E3290", Offset = "0x21E1C90", VA = "0x1821E3290", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600725D token=0x600725D RVA=0x21E3290");
    }

    [Token(Token = "0x600725E")]
    [Address(RVA = "0x21E3330", Offset = "0x21E1D30", VA = "0x1821E3330", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600725E token=0x600725E RVA=0x21E3330");
    }

    [Token(Token = "0x600725F")]
    [Address(RVA = "0x21E3360", Offset = "0x21E1D60", VA = "0x1821E3360", Slot = "5")]
    public void Write(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600725F token=0x600725F RVA=0x21E3360");
    }

    [Token(Token = "0x6007260")]
    [Address(RVA = "0x21E3490", Offset = "0x21E1E90", VA = "0x1821E3490", Slot = "6")]
    public void Read(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007260 token=0x6007260 RVA=0x21E3490");
    }
}
