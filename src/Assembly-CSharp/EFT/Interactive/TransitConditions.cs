// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Utilities;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Serializable]
[Token(Token = "0x2003518")]
public sealed class TransitConditions
{
    [Token(Token = "0x4010FA7")]
    [FieldOffset(Offset = "0x10")]
    public bool NeedTimeWindowCondition;

    [Token(Token = "0x4010FA8")]
    [FieldOffset(Offset = "0x14")]
    public int StartHour;

    [Token(Token = "0x4010FA9")]
    [FieldOffset(Offset = "0x18")]
    public int EndHour;

    [Token(Token = "0x4010FAA")]
    [FieldOffset(Offset = "0x20")]
    public string TimeTipKey;

    [Token(Token = "0x4010FAB")]
    [FieldOffset(Offset = "0x28")]
    public bool NeedConditionalItemCondition;

    [Token(Token = "0x4010FAC")]
    [FieldOffset(Offset = "0x30")]
    public string FirstItemID;

    [Token(Token = "0x4010FAD")]
    [FieldOffset(Offset = "0x38")]
    public string SecondItemID;

    [Token(Token = "0x4010FAE")]
    [FieldOffset(Offset = "0x40")]
    public string ConditionalTipKey;

    [Token(Token = "0x4010FAF")]
    [FieldOffset(Offset = "0x48")]
    public bool NeedConfirmWindowCondition;

    [Token(Token = "0x4010FB0")]
    [FieldOffset(Offset = "0x50")]
    public string ConfirmWindowTipKey;

    [Token(Token = "0x4010FB1")]
    [FieldOffset(Offset = "0x58")]
    public bool CanPassParties;

    [Token(Token = "0x4010FB2")]
    [FieldOffset(Offset = "0x60")]
    public string CanPassPartiesTip;

    [Token(Token = "0x4010FB3")]
    [FieldOffset(Offset = "0x68")]
    public bool NeedQuestRequirement;

    [Token(Token = "0x4010FB4")]
    [FieldOffset(Offset = "0x70")]
    public GlobalsArray<string> QuestTemplateIds;

    [Token(Token = "0x4010FB5")]
    [FieldOffset(Offset = "0x78")]
    public string QuestRequirementTipKey;

    [Token(Token = "0x601455A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TransitConditions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601455A token=0x601455A RVA=0x6C2000");
    }
}
