// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x20042AB")]
public sealed class QuestNotificationManager : IConditionalNotificationManager<Quest>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20042AC")]
    [CompilerGenerated]
    private struct _003CDisplayNotificationAfterSpriteLoad_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x401583D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401583E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401583F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Quest quest;

        [Token(Token = "0x4015840")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public QuestNotificationManager _003C_003E4__this;

        [Token(Token = "0x4015841")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string message;

        [Token(Token = "0x4015842")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public EUISoundType? soundType;

        [Token(Token = "0x4015843")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public bool showImmediately;

        [Token(Token = "0x4015844")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x41")]
        public bool isReward;

        [Token(Token = "0x4015845")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public EQuestStatus? status;

        [Token(Token = "0x4015846")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public IImageLoader imageLoader;

        [Token(Token = "0x4015847")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private MainQuest _003CmainQuest_003E5__2;

        [Token(Token = "0x4015848")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private QuestChapter _003Cchapter_003E5__3;

        [Token(Token = "0x4015849")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60194C0")]
        [Address(RVA = "0x1A18CF0", Offset = "0x1A176F0", VA = "0x181A18CF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194C0 token=0x60194C0 RVA=0x1A18CF0");
        }

        [Token(Token = "0x60194C1")]
        [Address(RVA = "0x1A194B0", Offset = "0x1A17EB0", VA = "0x181A194B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194C1 token=0x60194C1 RVA=0x1A194B0");
        }
    }

    [Token(Token = "0x401583A")]
    private const string MAIN_QUEST_KEY = "MainQuest";

    [Token(Token = "0x401583B")]
    private const string QUEST_CHAPTER_KEY = "QuestChapter";

    [Token(Token = "0x401583C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly IImageLoader ImageLoader__BackingField;

    [Token(Token = "0x17003F27")]
    public IImageLoader ImageLoader
    {
        [Token(Token = "0x60194B2")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060194B2 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ImageLoader__BackingField;
        }
    }

    [Token(Token = "0x60194B3")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public QuestNotificationManager(IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194B3 token=0x60194B3 RVA=0x700780");
    }

    [Token(Token = "0x60194B4")]
    [Address(RVA = "0x1A16CE0", Offset = "0x1A156E0", VA = "0x181A16CE0", Slot = "5")]
    public void NotifyConditionalStatusChanged(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194B4 token=0x60194B4 RVA=0x1A16CE0");
    }

    [Token(Token = "0x60194B5")]
    [Address(RVA = "0x1A16D30", Offset = "0x1A15730", VA = "0x181A16D30", Slot = "6")]
    public void NotifyConditionChanged(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194B5 token=0x60194B5 RVA=0x1A16D30");
    }

    [Token(Token = "0x60194B6")]
    [Address(RVA = "0x1A17000", Offset = "0x1A15A00", VA = "0x181A17000", Slot = "7")]
    public void NotifyReward(Quest quest, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194B6 token=0x60194B6 RVA=0x1A17000");
    }

    [Token(Token = "0x60194B7")]
    [Address(RVA = "0x1A176A0", Offset = "0x1A160A0", VA = "0x181A176A0")]
    private bool TryGetRewardSpriteIndex(QuestReward reward, out int spriteIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194B7 token=0x60194B7 RVA=0x1A176A0");
    }

    [Token(Token = "0x60194B8")]
    [Address(RVA = "0x1A178B0", Offset = "0x1A162B0", VA = "0x181A178B0")]
    private void DisplayMainQuestNotification(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194B8 token=0x60194B8 RVA=0x1A178B0");
    }

    [Token(Token = "0x60194B9")]
    [Address(RVA = "0x1A17CB0", Offset = "0x1A166B0", VA = "0x181A17CB0")]
    private void DisplayCommonQuestNotification(Quest quest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194B9 token=0x60194B9 RVA=0x1A17CB0");
    }

    [Token(Token = "0x60194BA")]
    [Address(RVA = "0x1A17FB0", Offset = "0x1A169B0", VA = "0x181A17FB0")]
    [AsyncStateMachine(typeof(_003CDisplayNotificationAfterSpriteLoad_003Ed__12))]
    private Task DisplayNotificationAfterSpriteLoad(
        IImageLoader imageLoader,
        Quest quest,
        string message,
        EUISoundType? soundType,
        bool showImmediately,
        bool isReward,
        [Optional] EQuestStatus? status
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194BA token=0x60194BA RVA=0x1A17FB0");
    }

    [Token(Token = "0x60194BB")]
    [Address(RVA = "0x1A182A0", Offset = "0x1A16CA0", VA = "0x181A182A0")]
    private void DisplayNotification(
        Quest quest,
        string message,
        EUISoundType? soundType,
        bool showImmediately,
        bool isReward,
        [Optional] EQuestStatus? status
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194BB token=0x60194BB RVA=0x1A182A0");
    }

    [Token(Token = "0x60194BC")]
    [Address(RVA = "0x1A18790", Offset = "0x1A17190", VA = "0x181A18790")]
    [CompilerGenerated]
    internal static bool _003CNotifyReward_003Eg__NeedHideItemName_007C8_0(QuestReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194BC token=0x60194BC RVA=0x1A18790");
    }

    [Token(Token = "0x60194BD")]
    [Address(RVA = "0x1A18820", Offset = "0x1A17220", VA = "0x181A18820")]
    [CompilerGenerated]
    private string _003CNotifyReward_003Eg__GetRewardSprite_007C8_1(QuestReward reward, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194BD token=0x60194BD RVA=0x1A18820");
    }

    [Token(Token = "0x60194BE")]
    [Address(RVA = "0x1A189D0", Offset = "0x1A173D0", VA = "0x181A189D0")]
    [CompilerGenerated]
    internal static string _003CNotifyReward_003Eg__GetValueText_007C8_2(string valueText, QuestReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194BE token=0x60194BE RVA=0x1A189D0");
    }

    [Token(Token = "0x60194BF")]
    [Address(RVA = "0x1A18B50", Offset = "0x1A17550", VA = "0x181A18B50")]
    [CompilerGenerated]
    internal static bool _003CTryGetRewardSpriteIndex_003Eg__TryGetMoneyIndex_007C9_0(Money moneyItem, out int moneyIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060194BF token=0x60194BF RVA=0x1A18B50");
    }
}
