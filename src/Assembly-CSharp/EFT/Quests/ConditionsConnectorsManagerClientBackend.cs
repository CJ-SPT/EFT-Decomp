// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Hideout;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x200428B")]
public abstract class ConditionsConnectorsManagerClientBackend<TConditional> : ConditionsConnectorsManagerClient<TConditional>
    where TConditional : IConditional
{
    [Token(Token = "0x200428C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x40157DA")]
        [FieldOffset(Offset = "0x0")]
        public ConditionHideoutArea condition;

        [Token(Token = "0x40157DB")]
        [FieldOffset(Offset = "0x0")]
        public ConditionsConnectorsManagerClientBackend<TConditional> _003C_003E4__this;

        [Token(Token = "0x40157DC")]
        [FieldOffset(Offset = "0x0")]
        public HideoutRepresentation hideout;

        [Token(Token = "0x40157DD")]
        [FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x40157DE")]
        [FieldOffset(Offset = "0x0")]
        public EQuestStatus status;

        [Token(Token = "0x40157DF")]
        [FieldOffset(Offset = "0x0")]
        public Func<AreaInfo, bool> _003C_003E9__4;

        [Token(Token = "0x6019437")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019437 token=0x6019437 RVA=unavailable");
        }

        [Token(Token = "0x6019438")]
        internal bool _003CConnectConditionHideoutArea_003Eb__0(AreaInfo area)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019438 token=0x6019438 RVA=unavailable");
        }

        [Token(Token = "0x6019439")]
        internal double _003CConnectConditionHideoutArea_003Eb__1(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019439 token=0x6019439 RVA=unavailable");
        }

        [Token(Token = "0x601943A")]
        internal bool _003CConnectConditionHideoutArea_003Eb__4(AreaInfo area)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601943A token=0x601943A RVA=unavailable");
        }

        [Token(Token = "0x601943B")]
        internal void _003CConnectConditionHideoutArea_003Eb__2(ConditionProgressChecker _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601943B token=0x601943B RVA=unavailable");
        }

        [Token(Token = "0x601943C")]
        internal void _003CConnectConditionHideoutArea_003Eg__OnAreaLevelChanged_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601943C token=0x601943C RVA=unavailable");
        }
    }

    [Token(Token = "0x40157D8")]
    [FieldOffset(Offset = "0x0")]
    private readonly bool _isPveOffline;

    [Token(Token = "0x40157D9")]
    [FieldOffset(Offset = "0x0")]
    private readonly bool _inRaid;

    [Token(Token = "0x6019431")]
    protected ConditionsConnectorsManagerClientBackend(
        Profile profile,
        InventoryController inventoryController,
        QuestBook questBook,
        IQuestSession session,
        bool inRaid
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019431 token=0x6019431 RVA=unavailable");
    }

    [Token(Token = "0x6019432")]
    public override EPlayerItems GetPlayerItemSource(ConditionItem condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019432 token=0x6019432 RVA=unavailable");
    }

    [Token(Token = "0x6019433")]
    protected override void InvokeConditionsConnector(TConditional conditional, EQuestStatus status, Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019433 token=0x6019433 RVA=unavailable");
    }

    [Token(Token = "0x6019434")]
    private void ConnectConditionHideoutArea(TConditional conditional, EQuestStatus status, ConditionHideoutArea condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019434 token=0x6019434 RVA=unavailable");
    }

    [Token(Token = "0x6019435")]
    public override void SetConditionCurrentValue(
        Profile profile,
        TConditional conditional,
        Condition condition,
        double value,
        bool notify = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019435 token=0x6019435 RVA=unavailable");
    }

    [Token(Token = "0x6019436")]
    protected override int GetFindItemConditionCount(TConditional quest, ConditionFindItem condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019436 token=0x6019436 RVA=unavailable");
    }
}
