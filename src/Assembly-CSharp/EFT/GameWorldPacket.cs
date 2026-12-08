// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001739")]
public struct GameWorldPacket : IDisposable
{
    [Token(Token = "0x4008AD7")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private int PriorityCounter__BackingField;

    [Token(Token = "0x4008AD8")]
    [FieldOffset(Offset = "0x4")]
    public float RemoteTime;

    [Token(Token = "0x4008AD9")]
    [FieldOffset(Offset = "0x8")]
    public InteractiveObjectsStatusPacket? InteractiveObjectsStatusPacket;

    [Token(Token = "0x4008ADA")]
    [FieldOffset(Offset = "0x20")]
    public UpdateExfiltrationPointPacket? UpdateExfiltrationPointPacket;

    [Token(Token = "0x4008ADB")]
    [FieldOffset(Offset = "0x50")]
    public LampChangeStatePacket? LampChangeStatePacket;

    [Token(Token = "0x4008ADC")]
    [FieldOffset(Offset = "0x68")]
    public WindowHitPacket? WindowHitPacket;

    [Token(Token = "0x4008ADD")]
    [FieldOffset(Offset = "0x88")]
    public List<LootSyncPacket> LootSyncPackets;

    [Token(Token = "0x4008ADE")]
    [FieldOffset(Offset = "0x90")]
    public List<CorpseSyncPacket> CorpseSyncPackets;

    [Token(Token = "0x4008ADF")]
    [FieldOffset(Offset = "0x98")]
    public List<GrenadeSyncPacket> GrenadeSyncPackets;

    [Token(Token = "0x4008AE0")]
    [FieldOffset(Offset = "0xA0")]
    public List<ArtilleryProjectileSyncPacket> ArtilleryShellSyncPackets;

    [Token(Token = "0x4008AE1")]
    [FieldOffset(Offset = "0xA8")]
    public List<PlatformSyncPacket> PlatformSyncPackets;

    [Token(Token = "0x4008AE2")]
    [FieldOffset(Offset = "0xB0")]
    public List<BorderZonePacket> BorderZonePackets;

    [Token(Token = "0x4008AE3")]
    [FieldOffset(Offset = "0xB8")]
    public List<SynchronizableObjectPacket> SynchronizableObjectPackets;

    [Token(Token = "0x4008AE4")]
    [FieldOffset(Offset = "0xC0")]
    public List<VolumetricSystemSourceSpawnPacket> VolumetricSystemSpawnPackets;

    [Token(Token = "0x4008AE5")]
    [FieldOffset(Offset = "0xC8")]
    public List<VolumetricSystemSourceDeltaPacket> VolumetricSystemDeltaPackets;

    [Token(Token = "0x4008AE6")]
    [FieldOffset(Offset = "0xD0")]
    public List<VolumetricSystemSourceRemovePacket> VolumetricSystemRemovePackets;

    [Token(Token = "0x170016F5")]
    public int PriorityCounter
    {
        [Token(Token = "0x60097D3")]
        [Address(RVA = "0xC34760", Offset = "0xC33160", VA = "0x180C34760")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097D3 token=0x60097D3 RVA=0xC34760"); }
        [Token(Token = "0x60097D4")]
        [Address(RVA = "0x819870", Offset = "0x818270", VA = "0x180819870")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097D4 token=0x60097D4 RVA=0x819870"); }
    }

    [Token(Token = "0x170016F6")]
    public bool HasData
    {
        [Token(Token = "0x60097D5")]
        [Address(RVA = "0x2518D50", Offset = "0x2517750", VA = "0x182518D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097D5 token=0x60097D5 RVA=0x2518D50"); }
    }

    [Token(Token = "0x60097D6")]
    [Address(RVA = "0x2518F70", Offset = "0x2517970", VA = "0x182518F70")]
    public static GameWorldPacket Create()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097D6 token=0x60097D6 RVA=0x2518F70");
    }

    [Token(Token = "0x60097D7")]
    [Address(RVA = "0x2519520", Offset = "0x2517F20", VA = "0x182519520", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097D7 token=0x60097D7 RVA=0x2519520");
    }

    [Token(Token = "0x60097D8")]
    [Address(RVA = "0x2519EC0", Offset = "0x25188C0", VA = "0x182519EC0")]
    public GameWorldPacket Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097D8 token=0x60097D8 RVA=0x2519EC0");
    }
}
