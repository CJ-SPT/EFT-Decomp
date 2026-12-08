// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Unity.Jobs;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B08")]
public class ObservedPlayerMessageReceiver : IDisposable
{
    [Token(Token = "0x400EE16")]
    [FieldOffset(Offset = "0x10")]
    public float lastWorldTime;

    [Token(Token = "0x400EE17")]
    [FieldOffset(Offset = "0x14")]
    public int lastRemoteFrame;

    [Token(Token = "0x400EE18")]
    [FieldOffset(Offset = "0x18")]
    private readonly ObservedPlayerControllers _observedPlayerControllers;

    [Token(Token = "0x400EE19")]
    [FieldOffset(Offset = "0x20")]
    private readonly ByteSegmentRingBuffer _snapshotMessageBuffer;

    [Token(Token = "0x400EE1A")]
    [FieldOffset(Offset = "0x28")]
    private readonly ByteSegmentRingBuffer _commandsMessageBuffer;

    [Token(Token = "0x400EE1B")]
    [FieldOffset(Offset = "0x30")]
    private int _snapshotsProcessedCount;

    [Token(Token = "0x400EE1C")]
    [FieldOffset(Offset = "0x34")]
    private int _commandsProcessedCount;

    [Token(Token = "0x400EE1D")]
    [FieldOffset(Offset = "0x38")]
    private JobHandle _processHandle;

    [Token(Token = "0x400EE1E")]
    [FieldOffset(Offset = "0x48")]
    public readonly ObservedPlayerModel[] Models;

    [Token(Token = "0x400EE1F")]
    [FieldOffset(Offset = "0x50")]
    private bool _isDisposed;

    [Token(Token = "0x6010CDD")]
    [Address(RVA = "0xFC5CE0", Offset = "0xFC46E0", VA = "0x180FC5CE0")]
    public ObservedPlayerMessageReceiver(ObservedPlayerControllers observedPlayerControllers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CDD token=0x6010CDD RVA=0xFC5CE0");
    }

    [Token(Token = "0x6010CDE")]
    [Address(RVA = "0xFC5F10", Offset = "0xFC4910", VA = "0x180FC5F10")]
    public void OnSpawnObservedPlayer(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CDE token=0x6010CDE RVA=0xFC5F10");
    }

    [Token(Token = "0x6010CDF")]
    [Address(RVA = "0xFC60A0", Offset = "0xFC4AA0", VA = "0x180FC60A0")]
    public void OnSpawnObservedPlayers(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CDF token=0x6010CDF RVA=0xFC60A0");
    }

    [Token(Token = "0x6010CE0")]
    [Address(RVA = "0xFC6390", Offset = "0xFC4D90", VA = "0x180FC6390")]
    public void OnChangeFramerate(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CE0 token=0x6010CE0 RVA=0xFC6390");
    }

    [Token(Token = "0x6010CE1")]
    [Address(RVA = "0xFC6790", Offset = "0xFC5190", VA = "0x180FC6790")]
    public void OnSnapshotObservedPlayers(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CE1 token=0x6010CE1 RVA=0xFC6790");
    }

    [Token(Token = "0x6010CE2")]
    [Address(RVA = "0xFC6930", Offset = "0xFC5330", VA = "0x180FC6930")]
    public void OnCommandsObservedPlayers(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CE2 token=0x6010CE2 RVA=0xFC6930");
    }

    [Token(Token = "0x6010CE3")]
    [Address(RVA = "0xFC6C10", Offset = "0xFC5610", VA = "0x180FC6C10")]
    public void OnSpectatorCommandsObservedPlayers(NetworkMessage networkMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CE3 token=0x6010CE3 RVA=0xFC6C10");
    }

    [Token(Token = "0x6010CE4")]
    [Address(RVA = "0xFC70F0", Offset = "0xFC5AF0", VA = "0x180FC70F0")]
    private void SpawnObservedPlayer(int id, ArraySegment<byte> segment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CE4 token=0x6010CE4 RVA=0xFC70F0");
    }

    [Token(Token = "0x6010CE5")]
    [Address(RVA = "0xFC73E0", Offset = "0xFC5DE0", VA = "0x180FC73E0")]
    private void SpawnObservedPlayer(int id, ObservedPlayerSpawnMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CE5 token=0x6010CE5 RVA=0xFC73E0");
    }

    [Token(Token = "0x6010CE6")]
    [Address(RVA = "0xFC7560", Offset = "0xFC5F60", VA = "0x180FC7560")]
    public void RemoveObservedController(ObservedPlayerController controller, float remoteTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CE6 token=0x6010CE6 RVA=0xFC7560");
    }

    [Token(Token = "0x6010CE7")]
    [Address(RVA = "0xFC75F0", Offset = "0xFC5FF0", VA = "0x180FC75F0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CE7 token=0x6010CE7 RVA=0xFC75F0");
    }

    [Token(Token = "0x6010CE8")]
    [Address(RVA = "0xFC7E80", Offset = "0xFC6880", VA = "0x180FC7E80")]
    public void ManualLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CE8 token=0x6010CE8 RVA=0xFC7E80");
    }

    [Token(Token = "0x6010CE9")]
    [Address(RVA = "0xFC8900", Offset = "0xFC7300", VA = "0x180FC8900", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CE9 token=0x6010CE9 RVA=0xFC8900");
    }
}
