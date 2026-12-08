// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Trading;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003B9B")]
[Obfuscation(Exclude = true)]
public sealed class QuestView : UIElement
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003B9C")]
    [CompilerGenerated]
    private struct _003CFinishQuestAsync_003Ed__57 : IAsyncStateMachine
    {
        [Token(Token = "0x40133DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40133E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40133E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestView _003C_003E4__this;

        [Token(Token = "0x40133E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Quest quest;

        [Token(Token = "0x40133E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6016AF7")]
        [Address(RVA = "0x16AF0E0", Offset = "0x16ADAE0", VA = "0x1816AF0E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AF7 token=0x6016AF7 RVA=0x16AF0E0");
        }

        [Token(Token = "0x6016AF8")]
        [Address(RVA = "0x16AF680", Offset = "0x16AE080", VA = "0x1816AF680", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AF8 token=0x6016AF8 RVA=0x16AF680");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003B9D")]
    [CompilerGenerated]
    private struct _003CShowChangeQuestConfirmation_003Ed__40 : IAsyncStateMachine
    {
        [Token(Token = "0x40133E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40133E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40133E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestView _003C_003E4__this;

        [Token(Token = "0x40133E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private DialogWindowContext _003Ccontext_003E5__2;

        [Token(Token = "0x40133E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Task<bool> _003CacceptTask_003E5__3;

        [Token(Token = "0x40133E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Task<bool>> _003C_003Eu__1;

        [Token(Token = "0x40133EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6016AF9")]
        [Address(RVA = "0x16AF6E0", Offset = "0x16AE0E0", VA = "0x1816AF6E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AF9 token=0x6016AF9 RVA=0x16AF6E0");
        }

        [Token(Token = "0x6016AFA")]
        [Address(RVA = "0x16B0250", Offset = "0x16AEC50", VA = "0x1816B0250", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AFA token=0x6016AFA RVA=0x16B0250");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003B9E")]
    [CompilerGenerated]
    private struct _003CStartQuest_003Ed__54 : IAsyncStateMachine
    {
        [Token(Token = "0x40133EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40133EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40133ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestView _003C_003E4__this;

        [Token(Token = "0x40133EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Quest selectedQuest;

        [Token(Token = "0x40133EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<OperationResult<QuestAcceptResult>> _003C_003Eu__1;

        [Token(Token = "0x40133F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6016AFB")]
        [Address(RVA = "0x16B02B0", Offset = "0x16AECB0", VA = "0x1816B02B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AFB token=0x6016AFB RVA=0x16B02B0");
        }

        [Token(Token = "0x6016AFC")]
        [Address(RVA = "0x16B0B60", Offset = "0x16AF560", VA = "0x1816B0B60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AFC token=0x6016AFC RVA=0x16B0B60");
        }
    }

    [Token(Token = "0x40133C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _title;

    [Token(Token = "0x40133C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _status;

    [Token(Token = "0x40133CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _rewardListPrefab;

    [Token(Token = "0x40133CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _initialsContainer;

    [Token(Token = "0x40133CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _rewardsContainer;

    [Token(Token = "0x40133CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _rewardsInfoContainer;

    [Token(Token = "0x40133CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private NotesTaskDescription _descriptionPanel;

    [Token(Token = "0x40133CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private QuestRequirementsView _requirementsBlock;

    [Token(Token = "0x40133D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private QuestObjectivesView _objectivesBlock;

    [Token(Token = "0x40133D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private SpriteMap _buttonIcons;

    [Token(Token = "0x40133D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DefaultUIButton _button;

    [Token(Token = "0x40133D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private DefaultUIButton _buttonReRoll;

    [Token(Token = "0x40133D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private MultiLineTooltip _multiLineTooltip;

    [Token(Token = "0x40133D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private QuestController _questController;

    [Token(Token = "0x40133D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private Quest _quest;

    [Token(Token = "0x40133D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private Quest _cachedQuest;

    [Token(Token = "0x40133D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private IEftSession _backendSession;

    [Token(Token = "0x40133D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private Trader _trader;

    [Token(Token = "0x40133DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private readonly BindableState<bool> _isPerformingAction;

    [Token(Token = "0x40133DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private InventoryController _inventoryController;

    [Token(Token = "0x40133DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private Dictionary<ECurrencyType, int> _moneySums;

    [Token(Token = "0x40133DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private float _charismaDiscount;

    [Token(Token = "0x40133DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private Queue<QuestTemplate> _newQuestsQueue;

    [Token(Token = "0x170039E4")]
    public string QuestId
    {
        [Token(Token = "0x6016AD0")]
        [Address(RVA = "0x16AB3A0", Offset = "0x16A9DA0", VA = "0x1816AB3A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AD0 token=0x6016AD0 RVA=0x16AB3A0"); }
    }

    [Token(Token = "0x170039E5")]
    private bool IsPerformingAction
    {
        [Token(Token = "0x6016AD1")]
        [Address(RVA = "0x16AB3F0", Offset = "0x16A9DF0", VA = "0x1816AB3F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AD1 token=0x6016AD1 RVA=0x16AB3F0"); }
        [Token(Token = "0x6016AD2")]
        [Address(RVA = "0x16AB420", Offset = "0x16A9E20", VA = "0x1816AB420")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AD2 token=0x6016AD2 RVA=0x16AB420"); }
    }

    [Token(Token = "0x6016AD3")]
    [Address(RVA = "0x16AB450", Offset = "0x16A9E50", VA = "0x1816AB450")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AD3 token=0x6016AD3 RVA=0x16AB450");
    }

    [Token(Token = "0x6016AD4")]
    [Address(RVA = "0x16AB520", Offset = "0x16A9F20", VA = "0x1816AB520")]
    public void Show(
        IEftSession backendSession,
        InventoryController inventoryController,
        QuestController questController,
        Quest quest,
        Trader trader
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AD4 token=0x6016AD4 RVA=0x16AB520");
    }

    [Token(Token = "0x6016AD5")]
    [Address(RVA = "0x16ABB40", Offset = "0x16AA540", VA = "0x1816ABB40")]
    private void OnQuestStatusChanged(Quest quest, bool notify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AD5 token=0x6016AD5 RVA=0x16ABB40");
    }

    [Token(Token = "0x6016AD6")]
    [Address(RVA = "0x16ABB50", Offset = "0x16AA550", VA = "0x1816ABB50")]
    private void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AD6 token=0x6016AD6 RVA=0x16ABB50");
    }

    [Token(Token = "0x6016AD7")]
    [Address(RVA = "0x16AC000", Offset = "0x16AAA00", VA = "0x1816AC000")]
    private bool HasRewardsContent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AD7 token=0x6016AD7 RVA=0x16AC000");
    }

    [Token(Token = "0x6016AD8")]
    [Address(RVA = "0x16AC110", Offset = "0x16AAB10", VA = "0x1816AC110")]
    private void ShowButtonBlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AD8 token=0x6016AD8 RVA=0x16AC110");
    }

    [Token(Token = "0x6016AD9")]
    [Address(RVA = "0x16AC630", Offset = "0x16AB030", VA = "0x1816AC630")]
    private bool IsChangeRequirementsSatisfied()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AD9 token=0x6016AD9 RVA=0x16AC630");
    }

    [Token(Token = "0x6016ADA")]
    [Address(RVA = "0x16AC7F0", Offset = "0x16AB1F0", VA = "0x1816AC7F0")]
    private QuestChangeRequirement QuestChangeRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ADA token=0x6016ADA RVA=0x16AC7F0");
    }

    [Token(Token = "0x6016ADB")]
    [Address(RVA = "0x16AC910", Offset = "0x16AB310", VA = "0x1816AC910")]
    private bool IsQuestChangeFree(out int freeChanges, out int maxFreeChanges)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ADB token=0x6016ADB RVA=0x16AC910");
    }

    [Token(Token = "0x6016ADC")]
    [Address(RVA = "0x16ACA50", Offset = "0x16AB450", VA = "0x1816ACA50")]
    private bool CheckChangeStandingRequirement(QuestChangeRequirement changeRequirement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ADC token=0x6016ADC RVA=0x16ACA50");
    }

    [Token(Token = "0x6016ADD")]
    [Address(RVA = "0x16ACA90", Offset = "0x16AB490", VA = "0x1816ACA90")]
    private bool CheckChangeItemsRequirement(QuestChangeCost questChangeCost)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ADD token=0x6016ADD RVA=0x16ACA90");
    }

    [Token(Token = "0x6016ADE")]
    [Address(RVA = "0x16ACAF0", Offset = "0x16AB4F0", VA = "0x1816ACAF0")]
    private int GetTotalCurrency(QuestChangeCost questChangeCost)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ADE token=0x6016ADE RVA=0x16ACAF0");
    }

    [Token(Token = "0x6016ADF")]
    [Address(RVA = "0x16ACDC0", Offset = "0x16AB7C0", VA = "0x1816ACDC0")]
    [AsyncStateMachine(typeof(_003CShowChangeQuestConfirmation_003Ed__40))]
    private Task ShowChangeQuestConfirmation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ADF token=0x6016ADF RVA=0x16ACDC0");
    }

    [Token(Token = "0x6016AE0")]
    [Address(RVA = "0x16ACF80", Offset = "0x16AB980", VA = "0x1816ACF80")]
    private void ExpireQuestLocal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AE0 token=0x6016AE0 RVA=0x16ACF80");
    }

    [Token(Token = "0x6016AE1")]
    [Address(RVA = "0x16AD050", Offset = "0x16ABA50", VA = "0x1816AD050")]
    private void ShowReRollTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AE1 token=0x6016AE1 RVA=0x16AD050");
    }

    [Token(Token = "0x6016AE2")]
    [Address(RVA = "0x16AD100", Offset = "0x16ABB00", VA = "0x1816AD100")]
    private void OnReRollButtonClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AE2 token=0x6016AE2 RVA=0x16AD100");
    }

    [Token(Token = "0x6016AE3")]
    [Address(RVA = "0x16AD350", Offset = "0x16ABD50", VA = "0x1816AD350")]
    private MultiLineInfo QuestChangePriceInfos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AE3 token=0x6016AE3 RVA=0x16AD350");
    }

    [Token(Token = "0x6016AE4")]
    [Address(RVA = "0x16AD680", Offset = "0x16AC080", VA = "0x1816AD680")]
    private int GetDiscountedPrice(int price)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AE4 token=0x6016AE4 RVA=0x16AD680");
    }

    [Token(Token = "0x6016AE5")]
    [Address(RVA = "0x16AD6A0", Offset = "0x16AC0A0", VA = "0x1816AD6A0")]
    private void ShowInitialBlock(bool show)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AE5 token=0x6016AE5 RVA=0x16AD6A0");
    }

    [Token(Token = "0x6016AE6")]
    [Address(RVA = "0x16AD8A0", Offset = "0x16AC2A0", VA = "0x1816AD8A0")]
    private void ShowRewardsBlock(bool show)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AE6 token=0x6016AE6 RVA=0x16AD8A0");
    }

    [Token(Token = "0x6016AE7")]
    [Address(RVA = "0x16ADBA0", Offset = "0x16AC5A0", VA = "0x1816ADBA0")]
    private void ClearRewardContainer(GameObject container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AE7 token=0x6016AE7 RVA=0x16ADBA0");
    }

    [Token(Token = "0x6016AE8")]
    [Address(RVA = "0x16ADC90", Offset = "0x16AC690", VA = "0x1816ADC90")]
    private void ShowRewardList(
        GameObject container,
        string title,
        IReadOnlyList<QuestReward> rewards,
        bool showUnknown,
        [Optional] string infoText
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AE8 token=0x6016AE8 RVA=0x16ADC90");
    }

    [Token(Token = "0x6016AE9")]
    [Address(RVA = "0x16ADE50", Offset = "0x16AC850", VA = "0x1816ADE50")]
    private IReadOnlyList<QuestReward> GetStatusRewards(
        Dictionary<EQuestStatus, IReadOnlyList<QuestReward>> rewardsByStatus,
        EQuestStatus status
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AE9 token=0x6016AE9 RVA=0x16ADE50");
    }

    [Token(Token = "0x6016AEA")]
    [Address(RVA = "0x16ADF10", Offset = "0x16AC910", VA = "0x1816ADF10")]
    private void ShowRequirementsBlock(bool show)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AEA token=0x6016AEA RVA=0x16ADF10");
    }

    [Token(Token = "0x6016AEB")]
    [Address(RVA = "0x16AE000", Offset = "0x16ACA00", VA = "0x1816AE000")]
    private void ShowObjectivesBlock(bool show)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AEB token=0x6016AEB RVA=0x16AE000");
    }

    [Token(Token = "0x6016AEC")]
    [Address(RVA = "0x16AE170", Offset = "0x16ACB70", VA = "0x1816AE170")]
    private void StartQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AEC token=0x6016AEC RVA=0x16AE170");
    }

    [Token(Token = "0x6016AED")]
    [Address(RVA = "0x16AE230", Offset = "0x16ACC30", VA = "0x1816AE230")]
    [AsyncStateMachine(typeof(_003CStartQuest_003Ed__54))]
    private Task StartQuest(Quest selectedQuest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AED token=0x6016AED RVA=0x16AE230");
    }

    [Token(Token = "0x6016AEE")]
    [Address(RVA = "0x16AE440", Offset = "0x16ACE40", VA = "0x1816AE440")]
    private void LinkedQuestHandler(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AEE token=0x6016AEE RVA=0x16AE440");
    }

    [Token(Token = "0x6016AEF")]
    [Address(RVA = "0x16AE5D0", Offset = "0x16ACFD0", VA = "0x1816AE5D0")]
    private void FinishQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AEF token=0x6016AEF RVA=0x16AE5D0");
    }

    [Token(Token = "0x6016AF0")]
    [Address(RVA = "0x16AE690", Offset = "0x16AD090", VA = "0x1816AE690")]
    [AsyncStateMachine(typeof(_003CFinishQuestAsync_003Ed__57))]
    private Task FinishQuestAsync(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AF0 token=0x6016AF0 RVA=0x16AE690");
    }

    [Token(Token = "0x6016AF1")]
    [Address(RVA = "0x16AE890", Offset = "0x16AD290", VA = "0x1816AE890")]
    private void ShowQuestMessage(QuestTemplate questTemplate, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AF1 token=0x6016AF1 RVA=0x16AE890");
    }

    [Token(Token = "0x6016AF2")]
    [Address(RVA = "0x16AEBA0", Offset = "0x16AD5A0", VA = "0x1816AEBA0")]
    private void ShowQuestMessagesRecursively()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AF2 token=0x6016AF2 RVA=0x16AEBA0");
    }

    [Token(Token = "0x6016AF3")]
    [Address(RVA = "0x16AECC0", Offset = "0x16AD6C0", VA = "0x1816AECC0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AF3 token=0x6016AF3 RVA=0x16AECC0");
    }

    [Token(Token = "0x6016AF4")]
    [Address(RVA = "0x16AEE80", Offset = "0x16AD880", VA = "0x1816AEE80")]
    public QuestView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AF4 token=0x6016AF4 RVA=0x16AEE80");
    }

    [Token(Token = "0x6016AF5")]
    [Address(RVA = "0x16AF0A0", Offset = "0x16ADAA0", VA = "0x1816AF0A0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__29_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AF5 token=0x6016AF5 RVA=0x16AF0A0");
    }

    [Token(Token = "0x6016AF6")]
    [Address(RVA = "0x16AF0D0", Offset = "0x16ADAD0", VA = "0x1816AF0D0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__29_1(bool _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016AF6 token=0x6016AF6 RVA=0x16AF0D0");
    }
}
