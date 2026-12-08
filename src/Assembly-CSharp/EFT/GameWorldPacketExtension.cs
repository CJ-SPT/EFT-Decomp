// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.Interactive;
using EFT.MovingPlatforms;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001748")]
public static class GameWorldPacketExtension
{
    [Token(Token = "0x2001749")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4008B31")]
        [FieldOffset(Offset = "0x0")]
        public static BitStreamExtension.SerializeDelegate<UpdateExfiltrationPointPacket> _003C0_003E__SerializePacket;

        [Token(Token = "0x4008B32")]
        [FieldOffset(Offset = "0x8")]
        public static BitStreamExtension.DeserializeDelegate<UpdateExfiltrationPointPacket> _003C1_003E__DeserializeUpdateExfiltrationPointPacket;

        [Token(Token = "0x4008B33")]
        [FieldOffset(Offset = "0x10")]
        public static BitStreamExtension.SerializeDelegate<LampChangeStatePacket> _003C2_003E__SerializePacket;

        [Token(Token = "0x4008B34")]
        [FieldOffset(Offset = "0x18")]
        public static BitStreamExtension.DeserializeDelegate<LampChangeStatePacket> _003C3_003E__DeserializeLampChangeStatePacket;

        [Token(Token = "0x4008B35")]
        [FieldOffset(Offset = "0x20")]
        public static BitStreamExtension.SerializeDelegate<WindowHitPacket> _003C4_003E__SerializePacket;

        [Token(Token = "0x4008B36")]
        [FieldOffset(Offset = "0x28")]
        public static BitStreamExtension.DeserializeDelegate<WindowHitPacket> _003C5_003E__DeserializeWindowHitPacket;
    }

    [Token(Token = "0x4008B2C")]
    public const int LOW_PRIORITY_LIMIT = 5;

    [Token(Token = "0x4008B2D")]
    private const int MAX_GRENADE_COUNT_FOR_SYNC = 32;

    [Token(Token = "0x4008B2E")]
    private const int MAX_ARTILLERY_COUNT_FOR_SYNC = 32;

    [Token(Token = "0x4008B2F")]
    private const int MAX_LOOT_COUNT_FOR_SYNC = 64;

    [Token(Token = "0x4008B30")]
    private const int _maxCorpseCountForSync = 32;

    [Token(Token = "0x60097F1")]
    [Address(RVA = "0x251CEE0", Offset = "0x251B8E0", VA = "0x18251CEE0")]
    public static void UpdatePriority(ref GameWorldPacket packet, GameWorldPacket previousPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097F1 token=0x60097F1 RVA=0x251CEE0");
    }

    [Token(Token = "0x60097F2")]
    [Address(RVA = "0x251D390", Offset = "0x251BD90", VA = "0x18251D390")]
    private static bool IsCritical(this IReadOnlyList<GrenadeSyncPacket> list)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097F2 token=0x60097F2 RVA=0x251D390");
    }

    [Token(Token = "0x60097F3")]
    [Address(RVA = "0x251D490", Offset = "0x251BE90", VA = "0x18251D490")]
    private static bool IsCritical(this IReadOnlyList<CorpseSyncPacket> list)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097F3 token=0x60097F3 RVA=0x251D490");
    }

    [Token(Token = "0x60097F4")]
    [Address(RVA = "0x251D600", Offset = "0x251C000", VA = "0x18251D600")]
    private static bool IsCritical(this IReadOnlyList<LootSyncPacket> list)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097F4 token=0x60097F4 RVA=0x251D600");
    }

    [Token(Token = "0x60097F5")]
    [Address(RVA = "0x251D6D0", Offset = "0x251C0D0", VA = "0x18251D6D0")]
    public static void SerializePacket(this IBitWriterStream writer, ref GameWorldPacket packet, GameWorld gameWorld)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097F5 token=0x60097F5 RVA=0x251D6D0");
    }

    [Token(Token = "0x60097F6")]
    [Address(RVA = "0x251D960", Offset = "0x251C360", VA = "0x18251D960")]
    public static GameWorldPacket DeserializeGameWorldPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097F6 token=0x60097F6 RVA=0x251D960");
    }

    [Token(Token = "0x60097F7")]
    [Address(RVA = "0x251E260", Offset = "0x251CC60", VA = "0x18251E260")]
    private static void SerializePacket(this IBitWriterStream writer, ref InteractiveObjectsStatusPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097F7 token=0x60097F7 RVA=0x251E260");
    }

    [Token(Token = "0x60097F8")]
    [Address(RVA = "0x251E3B0", Offset = "0x251CDB0", VA = "0x18251E3B0")]
    private static InteractiveObjectsStatusPacket? DeserializeInteractiveObjectsStatusPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097F8 token=0x60097F8 RVA=0x251E3B0");
    }

    [Token(Token = "0x60097F9")]
    [Address(RVA = "0x251E740", Offset = "0x251D140", VA = "0x18251E740")]
    private static void SerializePacket(this IBitWriterStream writer, ref UpdateExfiltrationPointPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097F9 token=0x60097F9 RVA=0x251E740");
    }

    [Token(Token = "0x60097FA")]
    [Address(RVA = "0x251ED20", Offset = "0x251D720", VA = "0x18251ED20")]
    private static UpdateExfiltrationPointPacket? DeserializeUpdateExfiltrationPointPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097FA token=0x60097FA RVA=0x251ED20");
    }

    [Token(Token = "0x60097FB")]
    [Address(RVA = "0x251F410", Offset = "0x251DE10", VA = "0x18251F410")]
    private static void SerializePacket(this IBitWriterStream writer, ref LampChangeStatePacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097FB token=0x60097FB RVA=0x251F410");
    }

    [Token(Token = "0x60097FC")]
    [Address(RVA = "0x251F720", Offset = "0x251E120", VA = "0x18251F720")]
    private static LampChangeStatePacket? DeserializeLampChangeStatePacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097FC token=0x60097FC RVA=0x251F720");
    }

    [Token(Token = "0x60097FD")]
    [Address(RVA = "0x251FB80", Offset = "0x251E580", VA = "0x18251FB80")]
    private static void SerializePacket(this IBitWriterStream writer, ref WindowHitPacket? packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097FD token=0x60097FD RVA=0x251FB80");
    }

    [Token(Token = "0x60097FE")]
    [Address(RVA = "0x251FF00", Offset = "0x251E900", VA = "0x18251FF00")]
    private static WindowHitPacket? DeserializeWindowHitPacket(this IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097FE token=0x60097FE RVA=0x251FF00");
    }

    [Token(Token = "0x60097FF")]
    [Address(RVA = "0x2520370", Offset = "0x251ED70", VA = "0x182520370")]
    private static void SerializePackets(this IBitWriterStream writer, List<LootSyncPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060097FF token=0x60097FF RVA=0x2520370");
    }

    [Token(Token = "0x6009800")]
    [Address(RVA = "0x2520610", Offset = "0x251F010", VA = "0x182520610")]
    private static void DeserializeLootSyncPackets(this IBitReaderStream reader, List<LootSyncPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009800 token=0x6009800 RVA=0x2520610");
    }

    [Token(Token = "0x6009801")]
    [Address(RVA = "0x25208B0", Offset = "0x251F2B0", VA = "0x1825208B0")]
    private static void SerializePackets(this IBitWriterStream writer, List<CorpseSyncPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009801 token=0x6009801 RVA=0x25208B0");
    }

    [Token(Token = "0x6009802")]
    [Address(RVA = "0x2520C90", Offset = "0x251F690", VA = "0x182520C90")]
    private static void DeserializeCorpseSyncPackets(this IBitReaderStream reader, List<CorpseSyncPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009802 token=0x6009802 RVA=0x2520C90");
    }

    [Token(Token = "0x6009803")]
    [Address(RVA = "0x2521000", Offset = "0x251FA00", VA = "0x182521000")]
    private static void SerializePackets(this IBitWriterStream writer, List<GrenadeSyncPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009803 token=0x6009803 RVA=0x2521000");
    }

    [Token(Token = "0x6009804")]
    [Address(RVA = "0x25212B0", Offset = "0x251FCB0", VA = "0x1825212B0")]
    private static void DeserializeGrenadeSyncPackets(this IBitReaderStream reader, List<GrenadeSyncPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009804 token=0x6009804 RVA=0x25212B0");
    }

    [Token(Token = "0x6009805")]
    [Address(RVA = "0x2521500", Offset = "0x251FF00", VA = "0x182521500")]
    public static void SerializePackets(this IBitWriterStream writer, List<ArtilleryProjectileSyncPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009805 token=0x6009805 RVA=0x2521500");
    }

    [Token(Token = "0x6009806")]
    [Address(RVA = "0x2521850", Offset = "0x2520250", VA = "0x182521850")]
    public static void DeserializeArtillerySyncPackets(this IBitReaderStream reader, List<ArtilleryProjectileSyncPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009806 token=0x6009806 RVA=0x2521850");
    }

    [Token(Token = "0x6009807")]
    [Address(RVA = "0x2521B10", Offset = "0x2520510", VA = "0x182521B10")]
    private static bool FindArtillerySyncPacket(
        List<ArtilleryProjectileSyncPacket> packets,
        int id,
        out ArtilleryProjectileSyncPacket found
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009807 token=0x6009807 RVA=0x2521B10");
    }

    [Token(Token = "0x6009808")]
    [Address(RVA = "0x2521BF0", Offset = "0x25205F0", VA = "0x182521BF0")]
    private static void SerializePackets(
        this IBitWriterStream writer,
        List<PlatformSyncPacket> packets,
        MovingPlatform.NetworkAdapter[] platformAdapters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009808 token=0x6009808 RVA=0x2521BF0");
    }

    [Token(Token = "0x6009809")]
    [Address(RVA = "0x2521FC0", Offset = "0x25209C0", VA = "0x182521FC0")]
    private static void DeserializePackets(this IBitReaderStream reader, List<PlatformSyncPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009809 token=0x6009809 RVA=0x2521FC0");
    }

    [Token(Token = "0x600980A")]
    [Address(RVA = "0x2522260", Offset = "0x2520C60", VA = "0x182522260")]
    private static void SerializePackets(this IBitWriterStream writer, List<BorderZonePacket> packets, BorderZone[] borderZones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600980A token=0x600980A RVA=0x2522260");
    }

    [Token(Token = "0x600980B")]
    [Address(RVA = "0x2522660", Offset = "0x2521060", VA = "0x182522660")]
    private static void DeserializePackets(this IBitReaderStream reader, List<BorderZonePacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600980B token=0x600980B RVA=0x2522660");
    }

    [Token(Token = "0x600980C")]
    [Address(RVA = "0x2522A70", Offset = "0x2521470", VA = "0x182522A70")]
    private static void Serialize(this IBitStream stream, List<SynchronizableObjectPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600980C token=0x600980C RVA=0x2522A70");
    }
}
