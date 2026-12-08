// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200174B")]
public static class GameWorldPacketPools
{
    [Token(Token = "0x4008B39")]
    [FieldOffset(Offset = "0x0")]
    public static ListPool<LootSyncPacket> LootSyncPacketsPool;

    [Token(Token = "0x4008B3A")]
    [FieldOffset(Offset = "0x8")]
    public static ListPool<CorpseSyncPacket> CorpseSyncPacketsPool;

    [Token(Token = "0x4008B3B")]
    [FieldOffset(Offset = "0x10")]
    public static ListPool<GrenadeSyncPacket> GrenadeSyncPacketsPool;

    [Token(Token = "0x4008B3C")]
    [FieldOffset(Offset = "0x18")]
    public static ListPool<ArtilleryProjectileSyncPacket> ArtilleryShellSyncPacketPool;

    [Token(Token = "0x4008B3D")]
    [FieldOffset(Offset = "0x20")]
    public static ListPool<PlatformSyncPacket> PlatformSyncPacketsPool;

    [Token(Token = "0x4008B3E")]
    [FieldOffset(Offset = "0x28")]
    public static ListPool<BorderZonePacket> BorderZonePacketsPool;

    [Token(Token = "0x4008B3F")]
    [FieldOffset(Offset = "0x30")]
    public static ListPool<SynchronizableObjectPacket> SynchronizableObjectPacketsPool;

    [Token(Token = "0x4008B40")]
    [FieldOffset(Offset = "0x38")]
    public static ListPool<VolumetricSystemSourceSpawnPacket> VolumeSpawnPacketsPool;

    [Token(Token = "0x4008B41")]
    [FieldOffset(Offset = "0x40")]
    public static ListPool<VolumetricSystemSourceDeltaPacket> VolumeDeltaPacketsPool;

    [Token(Token = "0x4008B42")]
    [FieldOffset(Offset = "0x48")]
    public static ListPool<VolumetricSystemSourceRemovePacket> VolumeRemovePacketsPool;

    [Token(Token = "0x6009813")]
    [Address(RVA = "0x25240C0", Offset = "0x2522AC0", VA = "0x1825240C0")]
    static GameWorldPacketPools()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009813 token=0x6009813 RVA=0x25240C0");
    }
}
