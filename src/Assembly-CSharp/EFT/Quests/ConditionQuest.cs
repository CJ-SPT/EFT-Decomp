// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x20041CD")]
[Obfuscation(Exclude = true)]
public sealed class ConditionQuest : ConditionOneTarget
{
    [Token(Token = "0x4015529")]
    [FieldOffset(Offset = "0xE8")]
    [JsonProperty("status")]
    public EQuestStatus[] statuses;

    [Token(Token = "0x401552A")]
    [FieldOffset(Offset = "0xF0")]
    [JsonProperty("isFinisher")]
    public bool isFinisher;

    [Token(Token = "0x401552B")]
    [FieldOffset(Offset = "0xF4")]
    public int availableAfter;

    [Token(Token = "0x17003E9B")]
    public override float value
    {
        [Token(Token = "0x601909A")]
        [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601909A token=0x601909A RVA=0x6C37D0"); }
    }

    [Token(Token = "0x6019099")]
    [Address(RVA = "0x19DD720", Offset = "0x19DC120", VA = "0x1819DD720", Slot = "15")]
    protected override List<object> IdentityFields()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019099 token=0x6019099 RVA=0x19DD720");
    }

    [Token(Token = "0x601909B")]
    [Address(RVA = "0x19D0F40", Offset = "0x19CF940", VA = "0x1819D0F40")]
    public ConditionQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601909B token=0x601909B RVA=0x19D0F40");
    }
}
