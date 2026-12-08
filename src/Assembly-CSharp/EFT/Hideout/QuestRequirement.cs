// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x2002670")]
public sealed class QuestRequirement : Requirement
{
    [Token(Token = "0x400D75D")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("questId")]
    public string QuestId;

    [Token(Token = "0x170022FA")]
    public override ERequirementType Type
    {
        [Token(Token = "0x600F0E2")]
        [Address(RVA = "0xDBA9E0", Offset = "0xDB93E0", VA = "0x180DBA9E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0E2 token=0x600F0E2 RVA=0xDBA9E0"); }
    }

    [Token(Token = "0x600F0E3")]
    [Address(RVA = "0xDBF3D0", Offset = "0xDBDDD0", VA = "0x180DBF3D0")]
    public bool Test(QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0E3 token=0x600F0E3 RVA=0xDBF3D0");
    }

    [Token(Token = "0x600F0E4")]
    [Address(RVA = "0xDBE1E0", Offset = "0xDBCBE0", VA = "0x180DBE1E0")]
    public QuestRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0E4 token=0x600F0E4 RVA=0xDBE1E0");
    }
}
