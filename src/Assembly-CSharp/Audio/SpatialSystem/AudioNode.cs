// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Mathematics;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001150")]
public readonly struct AudioNode
{
    [Token(Token = "0x2001151")]
    public enum ENodeType
    {
        [Token(Token = "0x4006A30")]
        Emitter,

        [Token(Token = "0x4006A31")]
        Portal,

        [Token(Token = "0x4006A32")]
        Listener,
    }

    [Token(Token = "0x4006A26")]
    [FieldOffset(Offset = "0x0")]
    public readonly ENodeType Type;

    [Token(Token = "0x4006A27")]
    [FieldOffset(Offset = "0x4")]
    public readonly float3 Position;

    [Token(Token = "0x4006A28")]
    [FieldOffset(Offset = "0x10")]
    public readonly float PortalClosureLevel;

    [Token(Token = "0x4006A29")]
    [FieldOffset(Offset = "0x14")]
    public readonly float PortalTraversalMaxCost;

    [Token(Token = "0x4006A2A")]
    [FieldOffset(Offset = "0x18")]
    public readonly float PortalDepth;

    [Token(Token = "0x4006A2B")]
    [FieldOffset(Offset = "0x1C")]
    public readonly float FrontRoomWallOcclusion;

    [Token(Token = "0x4006A2C")]
    [FieldOffset(Offset = "0x20")]
    public readonly float BackRoomWallOcclusion;

    [Token(Token = "0x4006A2D")]
    [FieldOffset(Offset = "0x24")]
    public readonly bool IsFrontRoomOutdoor;

    [Token(Token = "0x4006A2E")]
    [FieldOffset(Offset = "0x25")]
    public readonly bool IsBackRoomOutdoor;

    [Token(Token = "0x600724E")]
    [Address(RVA = "0x21E2C90", Offset = "0x21E1690", VA = "0x1821E2C90")]
    public AudioNode(
        ENodeType type,
        float3 position,
        float portalClosureLevel = 0f,
        float portalTraversalMaxCost = 0f,
        float portalDepth = 0f,
        float frontRoomWallOcclusion = 1f,
        float backRoomWallOcclusion = 1f,
        bool isFrontRoomOutdoor = false,
        bool isBackRoomOutdoor = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600724E token=0x600724E RVA=0x21E2C90");
    }

    [Token(Token = "0x600724F")]
    [Address(RVA = "0x21E2CF0", Offset = "0x21E16F0", VA = "0x1821E2CF0")]
    public AudioNode Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600724F token=0x600724F RVA=0x21E2CF0");
    }
}
