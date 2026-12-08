// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003AFC")]
public sealed class NotesTaskDescriptionShort : UIElement
{
    [Token(Token = "0x2003AFD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0<TConditional, TController>
        where TConditional : Conditional<TConditional>
        where TController : ConditionalController<TConditional>
    {
        [Token(Token = "0x4013096")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NotesTaskDescriptionShort _003C_003E4__this;

        [Token(Token = "0x4013097")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x60167AD")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167AD token=0x60167AD RVA=unavailable");
        }

        [Token(Token = "0x60167AE")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167AE token=0x60167AE RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003AFE")]
    [CompilerGenerated]
    private struct _003CLoadSprite_003Ed__13<TConditional> : IAsyncStateMachine
        where TConditional : Conditional<TConditional>
    {
        [Token(Token = "0x4013098")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013099")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401309A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TConditional conditional;

        [Token(Token = "0x401309B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IImageLoader session;

        [Token(Token = "0x401309C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x401309D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public NotesTaskDescriptionShort _003C_003E4__this;

        [Token(Token = "0x401309E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60167AF")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167AF token=0x60167AF RVA=unavailable");
        }

        [Token(Token = "0x60167B0")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167B0 token=0x60167B0 RVA=unavailable");
        }
    }

    [Token(Token = "0x401308C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _description;

    [Token(Token = "0x401308D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x401308E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _image;

    [Token(Token = "0x401308F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private IConditionalObjectivesView _objectivesView;

    [Token(Token = "0x4013090")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _initialsContainer;

    [Token(Token = "0x4013091")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _rewardsContainer;

    [Token(Token = "0x4013092")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _rewardsInfoContainer;

    [Token(Token = "0x4013093")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _rewardListPrefab;

    [Token(Token = "0x4013094")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4013095")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private RichTextMarkWrapper _descriptionMarkWrapper;

    [Token(Token = "0x601679F")]
    public void Show<TConditional, TController>(
        TConditional conditional,
        InventoryController inventoryController,
        TController conditionalController,
        IImageLoader session
    )
        where TConditional : Conditional<TConditional>
        where TController : ConditionalController<TConditional>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601679F token=0x601679F RVA=unavailable");
    }

    [Token(Token = "0x60167A0")]
    private void ShowDescription<TConditional>(
        TConditional conditional,
        ConditionalController<TConditional> conditionalController,
        IImageLoader session
    )
        where TConditional : Conditional<TConditional>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167A0 token=0x60167A0 RVA=unavailable");
    }

    [Token(Token = "0x60167A1")]
    [Address(RVA = "0x1668680", Offset = "0x1667080", VA = "0x181668680")]
    public void SetMask(HashSet<string> mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167A1 token=0x60167A1 RVA=0x1668680");
    }

    [Token(Token = "0x60167A2")]
    [AsyncStateMachine(typeof(_003CLoadSprite_003Ed__13<>))]
    private Task LoadSprite<TConditional>(TConditional conditional, IImageLoader session, CancellationToken cancellationToken)
        where TConditional : Conditional<TConditional>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167A2 token=0x60167A2 RVA=unavailable");
    }

    [Token(Token = "0x60167A3")]
    private bool HasRewardsContent<TConditional>(TConditional conditional)
        where TConditional : Conditional<TConditional>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167A3 token=0x60167A3 RVA=unavailable");
    }

    [Token(Token = "0x60167A4")]
    private bool HasRewards<TConditional>(TConditional conditional, EQuestStatus status)
        where TConditional : Conditional<TConditional>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167A4 token=0x60167A4 RVA=unavailable");
    }

    [Token(Token = "0x60167A5")]
    private void ShowInitialBlock<TConditional>(TConditional conditional, bool show)
        where TConditional : Conditional<TConditional>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167A5 token=0x60167A5 RVA=unavailable");
    }

    [Token(Token = "0x60167A6")]
    private void ShowRewardsBlock<TConditional>(TConditional conditional, bool show)
        where TConditional : Conditional<TConditional>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167A6 token=0x60167A6 RVA=unavailable");
    }

    [Token(Token = "0x60167A7")]
    [Address(RVA = "0x16686A0", Offset = "0x16670A0", VA = "0x1816686A0")]
    private void ClearRewardContainer(GameObject container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167A7 token=0x60167A7 RVA=0x16686A0");
    }

    [Token(Token = "0x60167A8")]
    [Address(RVA = "0x1668790", Offset = "0x1667190", VA = "0x181668790")]
    private void ShowRewardList(GameObject container, string title, IReadOnlyList<QuestReward> rewards, bool showUnknown)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167A8 token=0x60167A8 RVA=0x1668790");
    }

    [Token(Token = "0x60167A9")]
    [Address(RVA = "0x1668940", Offset = "0x1667340", VA = "0x181668940")]
    private static IReadOnlyList<QuestReward> GetStatusRewards(
        Dictionary<EQuestStatus, IReadOnlyList<QuestReward>> rewardsByStatus,
        EQuestStatus status
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167A9 token=0x60167A9 RVA=0x1668940");
    }

    [Token(Token = "0x60167AA")]
    private static IReadOnlyList<QuestReward> GetRewardsInfo<TConditional>(TConditional conditional)
        where TConditional : Conditional<TConditional>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167AA token=0x60167AA RVA=unavailable");
    }

    [Token(Token = "0x60167AB")]
    [Address(RVA = "0x1668A00", Offset = "0x1667400", VA = "0x181668A00", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167AB token=0x60167AB RVA=0x1668A00");
    }

    [Token(Token = "0x60167AC")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public NotesTaskDescriptionShort()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167AC token=0x60167AC RVA=0xBD6320");
    }
}
