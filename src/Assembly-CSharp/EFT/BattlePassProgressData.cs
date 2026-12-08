// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C7C")]
[GenerateBinarySerialization]
public sealed class BattlePassProgressData
{
    [Token(Token = "0x400A68E")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("battlePassId")]
    public MongoID BattlePassId;

    [Token(Token = "0x400A68F")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("obtainedRewardIds")]
    public List<MongoID> ObtainedRewards;

    [Token(Token = "0x600BC71")]
    [Address(RVA = "0x8FD5D0", Offset = "0x8FBFD0", VA = "0x1808FD5D0")]
    public BattlePassProgressData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC71 token=0x600BC71 RVA=0x8FD5D0");
    }

    [Token(Token = "0x600BC72")]
    [Address(RVA = "0x8FD690", Offset = "0x8FC090", VA = "0x1808FD690")]
    public BattlePassProgressData(MongoID battlePassId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC72 token=0x600BC72 RVA=0x8FD690");
    }
}
