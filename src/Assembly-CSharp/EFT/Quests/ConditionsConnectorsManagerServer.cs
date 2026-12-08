// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004205")]
public abstract class ConditionsConnectorsManagerServer<TConditional> : ConditionsConnectorsManager<TConditional>
    where TConditional : IConditional
{
    [Token(Token = "0x601919D")]
    protected ConditionsConnectorsManagerServer(Profile profile, InventoryController inventoryController, QuestBook questBook)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601919D token=0x601919D RVA=unavailable");
    }

    [Token(Token = "0x601919E")]
    public override EPlayerItems GetPlayerItemSource(ConditionItem condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601919E token=0x601919E RVA=unavailable");
    }

    [Token(Token = "0x601919F")]
    public override void SetConditionCurrentValue(
        Profile profile,
        TConditional conditional,
        Condition condition,
        double value,
        bool notify = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601919F token=0x601919F RVA=unavailable");
    }
}
