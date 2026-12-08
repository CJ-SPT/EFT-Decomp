// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Game.Spawning;

[Token(Token = "0x2003261")]
public static class SpawnSystemFactory
{
    [Serializable]
    [Token(Token = "0x2003262")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40104FE")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40104FF")]
        [FieldOffset(Offset = "0x8")]
        public static Func<float> _003C_003E9__2_0;

        [Token(Token = "0x60131EF")]
        [Address(RVA = "0x1211DB0", Offset = "0x12107B0", VA = "0x181211DB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131EF token=0x60131EF RVA=0x1211DB0");
        }

        [Token(Token = "0x60131F0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131F0 token=0x60131F0 RVA=0x6C2000");
        }

        [Token(Token = "0x60131F1")]
        [Address(RVA = "0x1211E50", Offset = "0x1210850", VA = "0x181211E50")]
        internal float _003CCreateSpawnSystem_003Eb__2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131F1 token=0x60131F1 RVA=0x1211E50");
        }
    }

    [Token(Token = "0x60131EC")]
    [Address(RVA = "0x1211990", Offset = "0x1210390", VA = "0x181211990")]
    [NotNull]
    public static ISpawnSystem CreateSpawnSystem(
        SpawnSystemSettings settings,
        [NotNull] Func<float> time,
        [NotNull] IPlayersCollection players,
        [NotNull] IBotZoneCollection zones,
        [NotNull] ISpawnPointsCollection spawnPoints
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131EC token=0x60131EC RVA=0x1211990");
    }

    [Token(Token = "0x60131ED")]
    [Address(RVA = "0x1211A50", Offset = "0x1210450", VA = "0x181211A50")]
    [NotNull]
    public static ISpawnSystem CreateSpawnSystem(
        [NotNull] Func<float> time,
        [NotNull] IPlayersCollection players,
        [NotNull] IBotZoneCollection zones,
        [NotNull] ISpawnPointsCollection spawnPoints
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131ED token=0x60131ED RVA=0x1211A50");
    }

    [Token(Token = "0x60131EE")]
    [Address(RVA = "0x1211B70", Offset = "0x1210570", VA = "0x181211B70")]
    [NotNull]
    public static ISpawnSystem CreateSpawnSystem(
        [NotNull] IPlayersCollection players,
        [NotNull] IBotZoneCollection zones,
        [NotNull] ISpawnPointsCollection spawnPoints
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131EE token=0x60131EE RVA=0x1211B70");
    }
}
