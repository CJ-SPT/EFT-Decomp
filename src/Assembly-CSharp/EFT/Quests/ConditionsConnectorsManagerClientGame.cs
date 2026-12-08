// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x200428D")]
public abstract class ConditionsConnectorsManagerClientGame<TConditional> : ConditionsConnectorsManagerClient<TConditional>
    where TConditional : IConditional
{
    [Token(Token = "0x200428E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x40157E2")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManagerClientGame<TConditional> _003C_003E4__this;

        [Token(Token = "0x40157E3")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x40157E4")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x40157E5")]
        [FieldOffset(Offset = "0x0")]
        public Condition condition;

        [Token(Token = "0x6019444")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019444 token=0x6019444 RVA=unavailable");
        }

        [Token(Token = "0x6019445")]
        internal double _003CConnectServerCondition_003Eb__0(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019445 token=0x6019445 RVA=unavailable");
        }
    }

    [Token(Token = "0x40157E0")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<TConditional, Dictionary<EQuestStatus, Dictionary<Condition, double>>> _conditionsCurrentValues;

    [Token(Token = "0x40157E1")]
    [FieldOffset(Offset = "0x0")]
    private readonly ConditionalBook<TConditional> _conditionalBook;

    [Token(Token = "0x601943D")]
    protected ConditionsConnectorsManagerClientGame(
        Profile profile,
        InventoryController inventoryController,
        ConditionalBook<TConditional> conditionalBook,
        QuestBook questBook,
        IQuestSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601943D token=0x601943D RVA=unavailable");
    }

    [Token(Token = "0x601943E")]
    public override EPlayerItems GetPlayerItemSource(ConditionItem condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601943E token=0x601943E RVA=unavailable");
    }

    [Token(Token = "0x601943F")]
    protected override void InvokeConditionsConnector(TConditional conditional, EQuestStatus status, Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601943F token=0x601943F RVA=unavailable");
    }

    [Token(Token = "0x6019440")]
    private void ConnectServerCondition(TConditional conditional, EQuestStatus status, Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019440 token=0x6019440 RVA=unavailable");
    }

    [Token(Token = "0x6019441")]
    private double GetConditionCurrentValue(TConditional conditional, EQuestStatus status, Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019441 token=0x6019441 RVA=unavailable");
    }

    [Token(Token = "0x6019442")]
    public void SetConditionValueFromServer(int conditionalId, EQuestStatus status, MongoID conditionId, double value, bool notify = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019442 token=0x6019442 RVA=unavailable");
    }

    [Token(Token = "0x6019443")]
    public override void SetConditionCurrentValue(
        Profile profile,
        TConditional conditional,
        Condition condition,
        double value,
        bool notify = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019443 token=0x6019443 RVA=unavailable");
    }
}
