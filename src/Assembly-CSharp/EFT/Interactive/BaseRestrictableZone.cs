// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200358E")]
public abstract class BaseRestrictableZone : MonoBehaviour
{
    [Token(Token = "0x4011236")]
    [FieldOffset(Offset = "0x20")]
    protected List<Player> allPlayersInZone;

    [Token(Token = "0x4011237")]
    [FieldOffset(Offset = "0x28")]
    protected List<Player> allowedPlayers;

    [Token(Token = "0x4011238")]
    [FieldOffset(Offset = "0x30")]
    protected List<Player> unallowedPlayers;

    [Token(Token = "0x601489A")]
    public abstract bool IsAllowedPlayer(Player player);

    [Token(Token = "0x601489B")]
    protected abstract void AddPlayer(Player player);

    [Token(Token = "0x601489C")]
    protected abstract void RemovePlayer(Player player);

    [Token(Token = "0x601489D")]
    [Address(RVA = "0x139AB60", Offset = "0x1399560", VA = "0x18139AB60")]
    protected BaseRestrictableZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601489D token=0x601489D RVA=0x139AB60");
    }
}
