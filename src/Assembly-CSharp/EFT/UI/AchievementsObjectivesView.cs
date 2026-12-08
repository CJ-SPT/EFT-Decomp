// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Achievements;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B6B")]
public sealed class AchievementsObjectivesView : ConditionalObjectivesView<AchievementObjectiveView>
{
    [Token(Token = "0x2003B6C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x40132B9")]
        [FieldOffset(Offset = "0x10")]
        public ConditionCollection conditions;

        [Token(Token = "0x40132BA")]
        [FieldOffset(Offset = "0x18")]
        public AchievementsObjectivesView _003C_003E4__this;

        [Token(Token = "0x6016999")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016999 token=0x6016999 RVA=0x6C2000");
        }

        [Token(Token = "0x601699A")]
        [Address(RVA = "0x1693A90", Offset = "0x1692490", VA = "0x181693A90")]
        internal bool _003CCreateViewList_003Eb__0(Condition x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601699A token=0x601699A RVA=0x1693A90");
        }

        [Token(Token = "0x601699B")]
        [Address(RVA = "0x1693B50", Offset = "0x1692550", VA = "0x181693B50")]
        internal void _003CCreateViewList_003Eb__1(Condition condition, AchievementObjectiveView view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601699B token=0x601699B RVA=0x1693B50");
        }
    }

    [Token(Token = "0x40132B6")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private AchievementObjectiveView _objectivePrefab;

    [Token(Token = "0x40132B7")]
    [FieldOffset(Offset = "0xA8")]
    private AchievementsController _achievementsController;

    [Token(Token = "0x40132B8")]
    [FieldOffset(Offset = "0xB0")]
    private Achievement _achievement;

    [Token(Token = "0x6016996")]
    public override void Show<TConditional>(
        ConditionalController<TConditional> controller,
        ItemController itemController,
        ConditionCollection conditions,
        IConditional conditional
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016996 token=0x6016996 RVA=unavailable");
    }

    [Token(Token = "0x6016997")]
    [Address(RVA = "0x1693740", Offset = "0x1692140", VA = "0x181693740", Slot = "21")]
    protected override void CreateViewList(ConditionCollection conditions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016997 token=0x6016997 RVA=0x1693740");
    }

    [Token(Token = "0x6016998")]
    [Address(RVA = "0x1693A50", Offset = "0x1692450", VA = "0x181693A50")]
    public AchievementsObjectivesView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016998 token=0x6016998 RVA=0x1693A50");
    }
}
