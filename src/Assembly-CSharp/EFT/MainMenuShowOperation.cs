// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using EFT.Achievements;
using EFT.Communications;
using EFT.Dialogs;
using EFT.Expansions;
using EFT.HealthSystem;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.Prestige;
using EFT.Quests;
using EFT.SeasonalRewards;
using EFT.Trading;
using EFT.UI;
using EFT.UI.Chat;
using EFT.UI.Ragfair;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001E99")]
public sealed class MainMenuShowOperation : Operation, NotifierView.IProfileChangeHandler
{
    [Serializable]
    [Token(Token = "0x2001E9A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400B345")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400B346")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<AvailableCustomization, bool> _003C_003E9__92_0;

        [Token(Token = "0x400B347")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<DialogueChatMessage, bool> _003C_003E9__125_0;

        [Token(Token = "0x400B348")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Trader, bool> _003C_003E9__136_0;

        [Token(Token = "0x400B349")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Action _003C_003E9__145_0;

        [Token(Token = "0x400B34A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Action _003C_003E9__145_1;

        [Token(Token = "0x600C667")]
        [Address(RVA = "0xA2F950", Offset = "0xA2E350", VA = "0x180A2F950")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C667 token=0x600C667 RVA=0xA2F950");
        }

        [Token(Token = "0x600C668")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C668 token=0x600C668 RVA=0x6C2000");
        }

        [Token(Token = "0x600C669")]
        [Address(RVA = "0xA2F9F0", Offset = "0xA2E3F0", VA = "0x180A2F9F0")]
        internal bool _003CHandleCustomizationUpdateRequired_003Eb__92_0(AvailableCustomization customization)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C669 token=0x600C669 RVA=0xA2F9F0");
        }

        [Token(Token = "0x600C66A")]
        [Address(RVA = "0xA2FA20", Offset = "0xA2E420", VA = "0x180A2FA20")]
        internal bool _003CShowTransferItemsScreen_003Eb__125_0(DialogueChatMessage message)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C66A token=0x600C66A RVA=0xA2FA20");
        }

        [Token(Token = "0x600C66B")]
        [Address(RVA = "0xA2FA40", Offset = "0xA2E440", VA = "0x180A2FA40")]
        internal bool _003CShowTraderScreensGroup_003Eb__136_0(Trader trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C66B token=0x600C66B RVA=0xA2FA40");
        }

        [Token(Token = "0x600C66C")]
        [Address(RVA = "0xA2FA70", Offset = "0xA2E470", VA = "0x180A2FA70")]
        internal void _003CShowMenuScreen_003Eb__145_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C66C token=0x600C66C RVA=0xA2FA70");
        }

        [Token(Token = "0x600C66D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CShowMenuScreen_003Eb__145_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C66D token=0x600C66D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001E9B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass108_0
    {
        [Token(Token = "0x400B34B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B34C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B34D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutDataLoader hideoutData;

        [Token(Token = "0x600C66E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass108_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C66E token=0x600C66E RVA=0x6C2000");
        }

        [Token(Token = "0x600C66F")]
        [Address(RVA = "0xA2FB20", Offset = "0xA2E520", VA = "0x180A2FB20")]
        internal Task _003CReinitializeProfile_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C66F token=0x600C66F RVA=0xA2FB20");
        }

        [Token(Token = "0x600C670")]
        [Address(RVA = "0xA2FB70", Offset = "0xA2E570", VA = "0x180A2FB70")]
        internal Task _003CReinitializeProfile_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C670 token=0x600C670 RVA=0xA2FB70");
        }
    }

    [Token(Token = "0x2001E9C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass121_0
    {
        [Token(Token = "0x400B34E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public InventoryScreen.LobbyInventoryScreenController lobbyInventoryScreenController;

        [Token(Token = "0x400B34F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x600C671")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass121_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C671 token=0x600C671 RVA=0x6C2000");
        }

        [Token(Token = "0x600C672")]
        [Address(RVA = "0xA2FBA0", Offset = "0xA2E5A0", VA = "0x180A2FBA0")]
        internal void _003CInventoryScreenControllerFactory_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C672 token=0x600C672 RVA=0xA2FBA0");
        }
    }

    [Token(Token = "0x2001E9D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass124_0
    {
        [Token(Token = "0x400B350")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ChatScreen chatPanel;

        [Token(Token = "0x400B351")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x600C673")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass124_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C673 token=0x600C673 RVA=0x6C2000");
        }

        [Token(Token = "0x600C674")]
        [Address(RVA = "0xA2FC40", Offset = "0xA2E640", VA = "0x180A2FC40")]
        internal void _003CShowChatPanel_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C674 token=0x600C674 RVA=0xA2FC40");
        }

        [Token(Token = "0x600C675")]
        [Address(RVA = "0xA2FDC0", Offset = "0xA2E7C0", VA = "0x180A2FDC0")]
        internal void _003CShowChatPanel_003Eb__1(IEnumerable<DialogueChatMessage> messages, DateTime? expirationTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C675 token=0x600C675 RVA=0xA2FDC0");
        }

        [Token(Token = "0x600C676")]
        [Address(RVA = "0xA2FE80", Offset = "0xA2E880", VA = "0x180A2FE80")]
        internal void _003CShowChatPanel_003Eb__2(string offerId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C676 token=0x600C676 RVA=0xA2FE80");
        }
    }

    [Token(Token = "0x2001E9E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass133_0
    {
        [Token(Token = "0x400B352")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientBackendDialogController dialogController;

        [Token(Token = "0x400B353")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B354")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MongoID traderId;

        [Token(Token = "0x600C677")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass133_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C677 token=0x600C677 RVA=0x6C2000");
        }

        [Token(Token = "0x600C678")]
        [Address(RVA = "0xA30060", Offset = "0xA2EA60", VA = "0x180A30060")]
        internal void _003CShowTraderDialogScreen_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C678 token=0x600C678 RVA=0xA30060");
        }

        [Token(Token = "0x600C679")]
        [Address(RVA = "0xA30100", Offset = "0xA2EB00", VA = "0x180A30100")]
        internal void _003CShowTraderDialogScreen_003Eg__HandleActionFinished_007C1(DialogAction dialogAction)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C679 token=0x600C679 RVA=0xA30100");
        }

        [Token(Token = "0x600C67A")]
        [Address(RVA = "0xA30390", Offset = "0xA2ED90", VA = "0x180A30390")]
        internal bool _003CShowTraderDialogScreen_003Eb__2(Trader trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C67A token=0x600C67A RVA=0xA30390");
        }
    }

    [Token(Token = "0x2001E9F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass135_0
    {
        [Token(Token = "0x400B355")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B356")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TradingScreen.TradersScreenController tradeScreenShowArguments;

        [Token(Token = "0x600C67B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass135_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C67B token=0x600C67B RVA=0x6C2000");
        }

        [Token(Token = "0x600C67C")]
        [Address(RVA = "0xA30490", Offset = "0xA2EE90", VA = "0x180A30490")]
        internal void _003CShowTradersScreen_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C67C token=0x600C67C RVA=0xA30490");
        }
    }

    [Token(Token = "0x2001EA0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass136_0
    {
        [Token(Token = "0x400B357")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TraderScreensGroup.TraderScreenController traderScreenController;

        [Token(Token = "0x400B358")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x600C67D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass136_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C67D token=0x600C67D RVA=0x6C2000");
        }

        [Token(Token = "0x600C67E")]
        [Address(RVA = "0xA305F0", Offset = "0xA2EFF0", VA = "0x180A305F0")]
        internal void _003CShowTraderScreensGroup_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C67E token=0x600C67E RVA=0xA305F0");
        }
    }

    [Token(Token = "0x2001EA1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass137_0
    {
        [Token(Token = "0x400B359")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TradingScreen.RagfairScreenController tradeScreenShowArguments;

        [Token(Token = "0x400B35A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x600C67F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass137_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C67F token=0x600C67F RVA=0x6C2000");
        }

        [Token(Token = "0x600C680")]
        [Address(RVA = "0xA30750", Offset = "0xA2F150", VA = "0x180A30750")]
        internal void _003CShowRagfairScreen_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C680 token=0x600C680 RVA=0xA30750");
        }
    }

    [Token(Token = "0x2001EA2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass143_0
    {
        [Token(Token = "0x400B35B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public FinalStatisticsScreen.FinalStatsArgs args;

        [Token(Token = "0x400B35C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x600C681")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass143_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C681 token=0x600C681 RVA=0x6C2000");
        }

        [Token(Token = "0x600C682")]
        [Address(RVA = "0xA308B0", Offset = "0xA2F2B0", VA = "0x180A308B0")]
        internal Task _003CTryShowFinalStatisticScreen_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C682 token=0x600C682 RVA=0xA308B0");
        }
    }

    [Token(Token = "0x2001EA3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass79_0
    {
        [Token(Token = "0x400B35D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string locationReward;

        [Token(Token = "0x600C683")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass79_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C683 token=0x600C683 RVA=0x6C2000");
        }

        [Token(Token = "0x600C684")]
        [Address(RVA = "0xA30AE0", Offset = "0xA2F4E0", VA = "0x180A30AE0")]
        internal bool _003CPrepareProfile_003Eb__1(KeyValuePair<string, LocationSettings.Location> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C684 token=0x600C684 RVA=0xA30AE0");
        }
    }

    [Token(Token = "0x2001EA4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass83_0
    {
        [Token(Token = "0x400B35E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public DialogInvitationMessagesStorage invitationMessagesStorage;

        [Token(Token = "0x400B35F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x600C685")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass83_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C685 token=0x600C685 RVA=0x6C2000");
        }

        [Token(Token = "0x600C686")]
        [Address(RVA = "0xA30B70", Offset = "0xA2F570", VA = "0x180A30B70")]
        internal void _003CUpdateDialogueInvitationMessages_003Eb__0(Conditional<Quest> conditional)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C686 token=0x600C686 RVA=0xA30B70");
        }

        [Token(Token = "0x600C687")]
        [Address(RVA = "0xA30C00", Offset = "0xA2F600", VA = "0x180A30C00")]
        internal void _003CUpdateDialogueInvitationMessages_003Eg__UpdateDialogueInvitationMessageData_007C2(Quest quest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C687 token=0x600C687 RVA=0xA30C00");
        }
    }

    [Token(Token = "0x2001EA5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass94_0
    {
        [Token(Token = "0x400B360")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B361")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int generation;

        [Token(Token = "0x400B362")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B363")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ScavengerInventoryScreen.ScavengerInventoryScreenController scavInventoryScreenController;

        [Token(Token = "0x400B364")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action onComplete;

        [Token(Token = "0x600C688")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass94_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C688 token=0x600C688 RVA=0x6C2000");
        }

        [Token(Token = "0x600C689")]
        [Address(RVA = "0xA31030", Offset = "0xA2FA30", VA = "0x180A31030")]
        internal void _003CPrepareScavTransfer_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C689 token=0x600C689 RVA=0xA31030");
        }

        [Token(Token = "0x600C68A")]
        [Address(RVA = "0xA310F0", Offset = "0xA2FAF0", VA = "0x180A310F0")]
        internal void _003CPrepareScavTransfer_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C68A token=0x600C68A RVA=0xA310F0");
        }
    }

    [Token(Token = "0x2001EA6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass97_0
    {
        [Token(Token = "0x400B365")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B366")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int generation;

        [Token(Token = "0x400B367")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x600C68B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass97_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C68B token=0x600C68B RVA=0x6C2000");
        }

        [Token(Token = "0x600C68C")]
        [Address(RVA = "0xA31200", Offset = "0xA2FC00", VA = "0x180A31200")]
        internal void _003CFinishScavSession_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C68C token=0x600C68C RVA=0xA31200");
        }

        [Token(Token = "0x600C68D")]
        [Address(RVA = "0xA312C0", Offset = "0xA2FCC0", VA = "0x180A312C0")]
        internal void _003CFinishScavSession_003Eb__1(Result<ProfileStatus[]> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C68D token=0x600C68D RVA=0xA312C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EA7")]
    [CompilerGenerated]
    private struct _003CCheckVersion_003Ed__75 : IAsyncStateMachine
    {
        [Token(Token = "0x400B368")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B369")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B36A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B36B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<CheckVersionData> _003C_003Eu__1;

        [Token(Token = "0x600C68E")]
        [Address(RVA = "0xA313F0", Offset = "0xA2FDF0", VA = "0x180A313F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C68E token=0x600C68E RVA=0xA313F0");
        }

        [Token(Token = "0x600C68F")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C68F token=0x600C68F RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EA8")]
    [CompilerGenerated]
    private struct _003CExecute_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x400B36C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B36D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<MainMenuShowOperation> _003C_003Et__builder;

        [Token(Token = "0x400B36E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEftSession session;

        [Token(Token = "0x400B36F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EnvironmentUI environmentUI;

        [Token(Token = "0x400B370")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public MenuUI menuUI;

        [Token(Token = "0x400B371")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CommonUI commonUI;

        [Token(Token = "0x400B372")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public PreloaderUI preloaderUI;

        [Token(Token = "0x400B373")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public RaidSettings raidSettings;

        [Token(Token = "0x400B374")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public TarkovApplication.HideoutController hideoutController;

        [Token(Token = "0x400B375")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public TarkovApplication.NarrateController narrateController;

        [Token(Token = "0x400B376")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public Action onExitPressed;

        [Token(Token = "0x400B377")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public Action onLogoutPressed;

        [Token(Token = "0x400B378")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public bool tutorial;

        [Token(Token = "0x400B379")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public Task<RepeatableQuestsRange[]> prefetchedDailyQuestsTask;

        [Token(Token = "0x400B37A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private MainMenuShowOperation _003Coperation_003E5__2;

        [Token(Token = "0x400B37B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C690")]
        [Address(RVA = "0xA318C0", Offset = "0xA302C0", VA = "0x180A318C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C690 token=0x600C690 RVA=0xA318C0");
        }

        [Token(Token = "0x600C691")]
        [Address(RVA = "0xA32810", Offset = "0xA31210", VA = "0x180A32810", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C691 token=0x600C691 RVA=0xA32810");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EA9")]
    [CompilerGenerated]
    private struct _003CFinishScavSession_003Ed__97 : IAsyncStateMachine
    {
        [Token(Token = "0x400B37C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B37D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B37E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B37F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int generation;

        [Token(Token = "0x400B380")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B381")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass97_0 _003C_003E8__1;

        [Token(Token = "0x400B382")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600C692")]
        [Address(RVA = "0xA32880", Offset = "0xA31280", VA = "0x180A32880", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C692 token=0x600C692 RVA=0xA32880");
        }

        [Token(Token = "0x600C693")]
        [Address(RVA = "0xA32FA0", Offset = "0xA319A0", VA = "0x180A32FA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C693 token=0x600C693 RVA=0xA32FA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EAA")]
    [CompilerGenerated]
    private struct _003CHandleCustomizationUpdateRequired_003Ed__92 : IAsyncStateMachine
    {
        [Token(Token = "0x400B383")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B384")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B385")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B386")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CustomizationSolver _003CcustomizationSolver_003E5__2;

        [Token(Token = "0x400B387")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private List<AvailableCustomization> _003ColdCustomizations_003E5__3;

        [Token(Token = "0x400B388")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<AvailableCustomizationsResponse> _003C_003Eu__1;

        [Token(Token = "0x600C694")]
        [Address(RVA = "0xA33000", Offset = "0xA31A00", VA = "0x180A33000", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C694 token=0x600C694 RVA=0xA33000");
        }

        [Token(Token = "0x600C695")]
        [Address(RVA = "0xA338A0", Offset = "0xA322A0", VA = "0x180A338A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C695 token=0x600C695 RVA=0xA338A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EAB")]
    [CompilerGenerated]
    private struct _003CLoadNarrateScene_003Ed__132 : IAsyncStateMachine
    {
        [Token(Token = "0x400B389")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B38A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B38B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MongoID traderId;

        [Token(Token = "0x400B38C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B38D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C696")]
        [Address(RVA = "0xA33900", Offset = "0xA32300", VA = "0x180A33900", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C696 token=0x600C696 RVA=0xA33900");
        }

        [Token(Token = "0x600C697")]
        [Address(RVA = "0xA33D10", Offset = "0xA32710", VA = "0x180A33D10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C697 token=0x600C697 RVA=0xA33D10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EAC")]
    [CompilerGenerated]
    private struct _003CLogout_003Ed__150 : IAsyncStateMachine
    {
        [Token(Token = "0x400B38E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B38F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B390")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B391")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600C698")]
        [Address(RVA = "0xA33D70", Offset = "0xA32770", VA = "0x180A33D70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C698 token=0x600C698 RVA=0xA33D70");
        }

        [Token(Token = "0x600C699")]
        [Address(RVA = "0xA34090", Offset = "0xA32A90", VA = "0x180A34090", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C699 token=0x600C699 RVA=0xA34090");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EAD")]
    [CompilerGenerated]
    private struct _003CMoveBrokenItemsToSortingTable_003Ed__84 : IAsyncStateMachine
    {
        [Token(Token = "0x400B392")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B393")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B394")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B395")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B396")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private OfflineInventoryController _003Ccontroller_003E5__2;

        [Token(Token = "0x400B397")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Grid _003CsortingTableGrid_003E5__3;

        [Token(Token = "0x400B398")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private HashSet<Item>.Enumerator _003C_003E7__wrap3;

        [Token(Token = "0x400B399")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600C69A")]
        [Address(RVA = "0xA340F0", Offset = "0xA32AF0", VA = "0x180A340F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C69A token=0x600C69A RVA=0xA340F0");
        }

        [Token(Token = "0x600C69B")]
        [Address(RVA = "0xA34D80", Offset = "0xA33780", VA = "0x180A34D80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C69B token=0x600C69B RVA=0xA34D80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EAE")]
    [CompilerGenerated]
    private struct _003COnScavTransferComplete_003Ed__95 : IAsyncStateMachine
    {
        [Token(Token = "0x400B39A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B39B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B39C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B39D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B39E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int generation;

        [Token(Token = "0x400B39F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B3A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x400B3A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__3;

        [Token(Token = "0x600C69C")]
        [Address(RVA = "0xA34DE0", Offset = "0xA337E0", VA = "0x180A34DE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C69C token=0x600C69C RVA=0xA34DE0");
        }

        [Token(Token = "0x600C69D")]
        [Address(RVA = "0xA354B0", Offset = "0xA33EB0", VA = "0x180A354B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C69D token=0x600C69D RVA=0xA354B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EAF")]
    [CompilerGenerated]
    private struct _003CPrepareProfile_003Ed__79 : IAsyncStateMachine
    {
        [Token(Token = "0x400B3A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B3A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B3A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B3A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B3A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C69E")]
        [Address(RVA = "0xA35510", Offset = "0xA33F10", VA = "0x180A35510", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C69E token=0x600C69E RVA=0xA35510");
        }

        [Token(Token = "0x600C69F")]
        [Address(RVA = "0xA37650", Offset = "0xA36050", VA = "0x180A37650", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C69F token=0x600C69F RVA=0xA37650");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EB0")]
    [CompilerGenerated]
    private struct _003CReinitializeProfile_003Ed__108 : IAsyncStateMachine
    {
        [Token(Token = "0x400B3A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B3A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B3A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B3AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B3AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass108_0 _003C_003E8__1;

        [Token(Token = "0x400B3AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public int generation;

        [Token(Token = "0x400B3AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B3AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C6A0")]
        [Address(RVA = "0xA376B0", Offset = "0xA360B0", VA = "0x180A376B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6A0 token=0x600C6A0 RVA=0xA376B0");
        }

        [Token(Token = "0x600C6A1")]
        [Address(RVA = "0xA38930", Offset = "0xA37330", VA = "0x180A38930", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6A1 token=0x600C6A1 RVA=0xA38930");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EB1")]
    [CompilerGenerated]
    private struct _003CReloadProfileCore_003Ed__107 : IAsyncStateMachine
    {
        [Token(Token = "0x400B3AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B3B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B3B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B3B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B3B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool flush;

        [Token(Token = "0x400B3B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CancellationTokenSource _003Clifetime_003E5__2;

        [Token(Token = "0x400B3B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private CancellationToken _003Ctoken_003E5__3;

        [Token(Token = "0x400B3B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B3B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x600C6A2")]
        [Address(RVA = "0xA38990", Offset = "0xA37390", VA = "0x180A38990", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6A2 token=0x600C6A2 RVA=0xA38990");
        }

        [Token(Token = "0x600C6A3")]
        [Address(RVA = "0xA39330", Offset = "0xA37D30", VA = "0x180A39330", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6A3 token=0x600C6A3 RVA=0xA39330");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EB2")]
    [CompilerGenerated]
    private struct _003CShowMenuScreen_003Ed__145 : IAsyncStateMachine
    {
        [Token(Token = "0x400B3B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B3B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400B3BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B3BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private bool _003CshowResult_003E5__2;

        [Token(Token = "0x400B3BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B3BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x400B3BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<string> _003C_003E7__wrap2;

        [Token(Token = "0x600C6A4")]
        [Address(RVA = "0xA39390", Offset = "0xA37D90", VA = "0x180A39390", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6A4 token=0x600C6A4 RVA=0xA39390");
        }

        [Token(Token = "0x600C6A5")]
        [Address(RVA = "0xA3A320", Offset = "0xA38D20", VA = "0x180A3A320", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6A5 token=0x600C6A5 RVA=0xA3A320");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EB3")]
    [CompilerGenerated]
    private struct _003CShowSeasonRankNotification_003Ed__81 : IAsyncStateMachine
    {
        [Token(Token = "0x400B3BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B3C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B3C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B3C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private SeasonsChangeRankScreen.SeasonsChangeRankScreenController _003CchangeRankScreenController_003E5__2;

        [Token(Token = "0x400B3C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B3C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C6A6")]
        [Address(RVA = "0xA3A390", Offset = "0xA38D90", VA = "0x180A3A390", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6A6 token=0x600C6A6 RVA=0xA3A390");
        }

        [Token(Token = "0x600C6A7")]
        [Address(RVA = "0xA3AA30", Offset = "0xA39430", VA = "0x180A3AA30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6A7 token=0x600C6A7 RVA=0xA3AA30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EB4")]
    [CompilerGenerated]
    private struct _003CStartNarrate_003Ed__147 : IAsyncStateMachine
    {
        [Token(Token = "0x400B3C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B3C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B3C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B3C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile.ETraderType dialogSource;

        [Token(Token = "0x400B3C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public MongoID? dialogId;

        [Token(Token = "0x400B3CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C6A8")]
        [Address(RVA = "0xA3AA90", Offset = "0xA39490", VA = "0x180A3AA90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6A8 token=0x600C6A8 RVA=0xA3AA90");
        }

        [Token(Token = "0x600C6A9")]
        [Address(RVA = "0xA3ADA0", Offset = "0xA397A0", VA = "0x180A3ADA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6A9 token=0x600C6A9 RVA=0xA3ADA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EB5")]
    [CompilerGenerated]
    private struct _003CTryOpenHideout_003Ed__116 : IAsyncStateMachine
    {
        [Token(Token = "0x400B3CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B3CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B3CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B3CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutEntryPoint hideoutEntryPoint;

        [Token(Token = "0x400B3CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600C6AA")]
        [Address(RVA = "0xA3AE00", Offset = "0xA39800", VA = "0x180A3AE00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6AA token=0x600C6AA RVA=0xA3AE00");
        }

        [Token(Token = "0x600C6AB")]
        [Address(RVA = "0xA3B3C0", Offset = "0xA39DC0", VA = "0x180A3B3C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6AB token=0x600C6AB RVA=0xA3B3C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EB6")]
    [CompilerGenerated]
    private struct _003CTryOpenMainMenu_003Ed__117 : IAsyncStateMachine
    {
        [Token(Token = "0x400B3D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B3D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B3D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B3D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600C6AC")]
        [Address(RVA = "0xA3B420", Offset = "0xA39E20", VA = "0x180A3B420", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6AC token=0x600C6AC RVA=0xA3B420");
        }

        [Token(Token = "0x600C6AD")]
        [Address(RVA = "0xA3B780", Offset = "0xA3A180", VA = "0x180A3B780", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6AD token=0x600C6AD RVA=0xA3B780");
        }
    }

    [Token(Token = "0x2001EB7")]
    [CompilerGenerated]
    private sealed class _003CUpdateHealthController_003Ed__76 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400B3D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400B3D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400B3D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x17001D0D")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600C6B1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6B1 token=0x600C6B1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001D0E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600C6B3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6B3 token=0x600C6B3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600C6AE")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CUpdateHealthController_003Ed__76(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6AE token=0x600C6AE RVA=0x6C2010");
        }

        [Token(Token = "0x600C6AF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6AF token=0x600C6AF RVA=0x6C2000");
        }

        [Token(Token = "0x600C6B0")]
        [Address(RVA = "0xA3B7E0", Offset = "0xA3A1E0", VA = "0x180A3B7E0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6B0 token=0x600C6B0 RVA=0xA3B7E0");
        }

        [Token(Token = "0x600C6B2")]
        [Address(RVA = "0xA3B950", Offset = "0xA3A350", VA = "0x180A3B950", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6B2 token=0x600C6B2 RVA=0xA3B950");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EB8")]
    [CompilerGenerated]
    private struct _003CUpdateSeasonsLeaguesInfo_003Ed__82 : IAsyncStateMachine
    {
        [Token(Token = "0x400B3D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B3D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B3D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MainMenuShowOperation _003C_003E4__this;

        [Token(Token = "0x400B3DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C6B4")]
        [Address(RVA = "0xA3B990", Offset = "0xA3A390", VA = "0x180A3B990", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6B4 token=0x600C6B4 RVA=0xA3B990");
        }

        [Token(Token = "0x600C6B5")]
        [Address(RVA = "0xA3BD80", Offset = "0xA3A780", VA = "0x180A3BD80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6B5 token=0x600C6B5 RVA=0xA3BD80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EB9")]
    [CompilerGenerated]
    private struct _003CWaitForScreen_003Ed__144 : IAsyncStateMachine
    {
        [Token(Token = "0x400B3DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B3DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B3DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public FinalStatisticsScreen.FinalStatisticController screenController;

        [Token(Token = "0x400B3DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C6B6")]
        [Address(RVA = "0xA3BDE0", Offset = "0xA3A7E0", VA = "0x180A3BDE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6B6 token=0x600C6B6 RVA=0xA3BDE0");
        }

        [Token(Token = "0x600C6B7")]
        [Address(RVA = "0xA3BF90", Offset = "0xA3A990", VA = "0x180A3BF90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6B7 token=0x600C6B7 RVA=0xA3BF90");
        }
    }

    [Token(Token = "0x400B319")]
    private const string CRITICAL_ERROR_TITLE = "Critical error";

    [Token(Token = "0x400B31A")]
    private const string CRITICAL_INVENTORY_ERROR_MESSAGE = "Inventory/CriticalErrorMessage";

    [Token(Token = "0x400B31B")]
    private const float FORCE_SHUTDOWN_DELAY = 3f;

    [Token(Token = "0x400B31C")]
    private const float CHECK_VERSION_DELAY = 30f;

    [Token(Token = "0x400B31D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Color _errorColor;

    [Token(Token = "0x400B31E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly HashSet<int> _notificationErrorCodes;

    [Token(Token = "0x400B31F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Task<RepeatableQuestsRange[]> _prefetchedDailyQuestsTask;

    [Token(Token = "0x400B320")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly IEftSession _session;

    [Token(Token = "0x400B321")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private Profile _profile;

    [Token(Token = "0x400B322")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Profile _skillsSubscribedProfile;

    [Token(Token = "0x400B323")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private ScavengerInventoryScreen.ScavengerInventoryScreenController _scavTransferScreenController;

    [Token(Token = "0x400B324")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly CommonUI _commonUI;

    [Token(Token = "0x400B325")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly PreloaderUI _preloaderUI;

    [Token(Token = "0x400B326")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly MenuUI _menuUI;

    [Token(Token = "0x400B327")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly EnvironmentUI _environmentUi;

    [Token(Token = "0x400B328")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly TarkovApplication.HideoutController _hideoutController;

    [Token(Token = "0x400B329")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly TarkovApplication.NarrateController _narrateController;

    [Token(Token = "0x400B32A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly CancellationTokenSource _lifetime;

    [Token(Token = "0x400B32B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private readonly CompositeDisposable _profileDisposables;

    [Token(Token = "0x400B32C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private Task _profileReloadTask;

    [Token(Token = "0x400B32D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private Coroutine _healthUpdateCoroutine;

    [Token(Token = "0x400B32E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private readonly Action _onLogoutPressed;

    [Token(Token = "0x400B32F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private readonly Action _onExitPressed;

    [Token(Token = "0x400B330")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private BonusController _bonusController;

    [Token(Token = "0x400B331")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private RagfairSearch _ragfairSearch;

    [Token(Token = "0x400B332")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private DateTime _lastVersionCheckTime;

    [Token(Token = "0x400B333")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private OfflineStatisticManager _healthStatisticsManager;

    [Token(Token = "0x400B334")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private double _healthUpdateTime;

    [Token(Token = "0x400B335")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private QuestControllerClientBackend _questController;

    [Token(Token = "0x400B336")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private PrestigeController _prestigeController;

    [Token(Token = "0x400B337")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private SeasonalRewardControllerClientBackend _seasonalRewardController;

    [Token(Token = "0x400B338")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private NewsHub _newsHub;

    [Token(Token = "0x400B339")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private ExpansionsPlayerInfo _expansionsPlayerInfo;

    [Token(Token = "0x400B33A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private readonly string _matchingVersion;

    [Token(Token = "0x400B33B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private readonly bool _tutorial;

    [Token(Token = "0x400B33C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x119")]
    private bool _isInited;

    [Token(Token = "0x400B33D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private Action m_ProfileReloadEndAction;

    [Token(Token = "0x400B33E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private Action m_OnCharacterSelect;

    [Token(Token = "0x400B33F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private OfflineHealthController HealthController__BackingField;

    [Token(Token = "0x400B340")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private OfflineInventoryController InventoryController__BackingField;

    [Token(Token = "0x400B341")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private MatchmakerOperation Matchmaker__BackingField;

    [Token(Token = "0x400B342")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private RaidSettings _raidSettings__BackingField;

    [Token(Token = "0x400B343")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private AchievementsController AchievementController__BackingField;

    [Token(Token = "0x400B344")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private ClientBackendDialogController DialogController__BackingField;

    [Token(Token = "0x17001D03")]
    public OfflineHealthController HealthController
    {
        [Token(Token = "0x600C601")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C601 nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HealthController__BackingField;
        }
        [Token(Token = "0x600C602")]
        [Address(RVA = "0x7232A0", Offset = "0x721CA0", VA = "0x1807232A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C602 token=0x600C602 RVA=0x7232A0"); }
    }

    [Token(Token = "0x17001D04")]
    public OfflineInventoryController InventoryController
    {
        [Token(Token = "0x600C603")]
        [Address(RVA = "0x723300", Offset = "0x721D00", VA = "0x180723300")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C603 nativeRVA=0x723300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InventoryController__BackingField;
        }
        [Token(Token = "0x600C604")]
        [Address(RVA = "0x723310", Offset = "0x721D10", VA = "0x180723310")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C604 token=0x600C604 RVA=0x723310"); }
    }

    [Token(Token = "0x17001D05")]
    public MatchmakerOperation Matchmaker
    {
        [Token(Token = "0x600C605")]
        [Address(RVA = "0x809540", Offset = "0x807F40", VA = "0x180809540")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C605 nativeRVA=0x809540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Matchmaker__BackingField;
        }
        [Token(Token = "0x600C606")]
        [Address(RVA = "0x809550", Offset = "0x807F50", VA = "0x180809550")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C606 token=0x600C606 RVA=0x809550"); }
    }

    [Token(Token = "0x17001D06")]
    private RaidSettings _raidSettings
    {
        [Token(Token = "0x600C607")]
        [Address(RVA = "0x8095B0", Offset = "0x807FB0", VA = "0x1808095B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C607 nativeRVA=0x8095B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._raidSettings__BackingField;
        }
        [Token(Token = "0x600C608")]
        [Address(RVA = "0x8095C0", Offset = "0x807FC0", VA = "0x1808095C0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C608 token=0x600C608 RVA=0x8095C0"); }
    }

    [Token(Token = "0x17001D07")]
    public QuestController QuestController
    {
        [Token(Token = "0x600C609")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C609 token=0x600C609 RVA=0x722EC0"); }
    }

    [Token(Token = "0x17001D08")]
    public AchievementsController AchievementController
    {
        [Token(Token = "0x600C60A")]
        [Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C60A nativeRVA=0x809620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AchievementController__BackingField;
        }
        [Token(Token = "0x600C60B")]
        [Address(RVA = "0x809630", Offset = "0x808030", VA = "0x180809630")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C60B token=0x600C60B RVA=0x809630"); }
    }

    [Token(Token = "0x17001D09")]
    public ClientBackendDialogController DialogController
    {
        [Token(Token = "0x600C60C")]
        [Address(RVA = "0x809690", Offset = "0x808090", VA = "0x180809690")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C60C nativeRVA=0x809690.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DialogController__BackingField;
        }
        [Token(Token = "0x600C60D")]
        [Address(RVA = "0x8096A0", Offset = "0x8080A0", VA = "0x1808096A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C60D token=0x600C60D RVA=0x8096A0"); }
    }

    [Token(Token = "0x17001D0A")]
    public string GroupId
    {
        [Token(Token = "0x600C60E")]
        [Address(RVA = "0xA25310", Offset = "0xA23D10", VA = "0x180A25310")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C60E token=0x600C60E RVA=0xA25310"); }
    }

    [Token(Token = "0x17001D0B")]
    public EMatchingType MatchingType
    {
        [Token(Token = "0x600C60F")]
        [Address(RVA = "0xA25340", Offset = "0xA23D40", VA = "0x180A25340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C60F token=0x600C60F RVA=0xA25340"); }
    }

    [Token(Token = "0x17001D0C")]
    public bool SupportsProfileReload
    {
        [Token(Token = "0x600C61C")]
        [Address(RVA = "0xA26BC0", Offset = "0xA255C0", VA = "0x180A26BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C61C token=0x600C61C RVA=0xA26BC0"); }
    }

    [Token(Token = "0x14000248")]
    public event Action ProfileReloadEndAction
    {
        [Token(Token = "0x600C5FD")]
        [Address(RVA = "0xA24F10", Offset = "0xA23910", VA = "0x180A24F10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5FD token=0x600C5FD RVA=0xA24F10"); }
        [Token(Token = "0x600C5FE")]
        [Address(RVA = "0xA25010", Offset = "0xA23A10", VA = "0x180A25010")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5FE token=0x600C5FE RVA=0xA25010"); }
    }

    [Token(Token = "0x14000249")]
    public event Action OnCharacterSelect
    {
        [Token(Token = "0x600C5FF")]
        [Address(RVA = "0xA25110", Offset = "0xA23B10", VA = "0x180A25110")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5FF token=0x600C5FF RVA=0xA25110"); }
        [Token(Token = "0x600C600")]
        [Address(RVA = "0xA25210", Offset = "0xA23C10", VA = "0x180A25210")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C600 token=0x600C600 RVA=0xA25210"); }
    }

    [Token(Token = "0x600C5FB")]
    [Address(RVA = "0xA243D0", Offset = "0xA22DD0", VA = "0x180A243D0")]
    [AsyncStateMachine(typeof(_003CExecute_003Ed__6))]
    public static Task<MainMenuShowOperation> Execute(
        IEftSession session,
        EnvironmentUI environmentUI,
        MenuUI menuUI,
        CommonUI commonUI,
        PreloaderUI preloaderUI,
        RaidSettings raidSettings,
        TarkovApplication.HideoutController hideoutController,
        TarkovApplication.NarrateController narrateController,
        Action onExitPressed,
        Action onLogoutPressed,
        [Optional] [DefaultParameterValue(false)] bool tutorial,
        [Optional] Task<RepeatableQuestsRange[]> prefetchedDailyQuestsTask
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5FB token=0x600C5FB RVA=0xA243D0");
    }

    [Token(Token = "0x600C5FC")]
    [Address(RVA = "0xA248D0", Offset = "0xA232D0", VA = "0x180A248D0")]
    private MainMenuShowOperation(
        IEftSession session,
        EnvironmentUI environmentUI,
        MenuUI menuUI,
        CommonUI commonUI,
        PreloaderUI preloaderUI,
        RaidSettings raidSettings,
        TarkovApplication.HideoutController hideoutController,
        TarkovApplication.NarrateController narrateController,
        Action onExitPressed,
        Action onLogoutPressed,
        [Optional] [DefaultParameterValue(false)] bool tutorial,
        [Optional] Task<RepeatableQuestsRange[]> prefetchedDailyQuestsTask
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5FC token=0x600C5FC RVA=0xA248D0");
    }

    [Token(Token = "0x600C610")]
    [Address(RVA = "0xA25370", Offset = "0xA23D70", VA = "0x180A25370")]
    private void ScreenChangeHandler(EEftScreenType eftScreenType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C610 token=0x600C610 RVA=0xA25370");
    }

    [Token(Token = "0x600C611")]
    [Address(RVA = "0xA25590", Offset = "0xA23F90", VA = "0x180A25590")]
    [AsyncStateMachine(typeof(_003CCheckVersion_003Ed__75))]
    private void CheckVersion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C611 token=0x600C611 RVA=0xA25590");
    }

    [Token(Token = "0x600C612")]
    [Address(RVA = "0xA25750", Offset = "0xA24150", VA = "0x180A25750")]
    [IteratorStateMachine(typeof(_003CUpdateHealthController_003Ed__76))]
    private IEnumerator UpdateHealthController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C612 token=0x600C612 RVA=0xA25750");
    }

    [Token(Token = "0x600C613")]
    [Address(RVA = "0xA257F0", Offset = "0xA241F0", VA = "0x180A257F0", Slot = "23")]
    public void OnProfileChangeApplied(ENotificationRequirements requirement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C613 token=0x600C613 RVA=0xA257F0");
    }

    [Token(Token = "0x600C614")]
    [Address(RVA = "0xA258E0", Offset = "0xA242E0", VA = "0x180A258E0")]
    public void StopHealthUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C614 token=0x600C614 RVA=0xA258E0");
    }

    [Token(Token = "0x600C615")]
    [Address(RVA = "0xA25A60", Offset = "0xA24460", VA = "0x180A25A60")]
    [AsyncStateMachine(typeof(_003CPrepareProfile_003Ed__79))]
    private Task PrepareProfile(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C615 token=0x600C615 RVA=0xA25A60");
    }

    [Token(Token = "0x600C616")]
    [Address(RVA = "0xA25C60", Offset = "0xA24660", VA = "0x180A25C60")]
    private void ActivatePreparedProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C616 token=0x600C616 RVA=0xA25C60");
    }

    [Token(Token = "0x600C617")]
    [Address(RVA = "0xA25EC0", Offset = "0xA248C0", VA = "0x180A25EC0")]
    [AsyncStateMachine(typeof(_003CShowSeasonRankNotification_003Ed__81))]
    private Task ShowSeasonRankNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C617 token=0x600C617 RVA=0xA25EC0");
    }

    [Token(Token = "0x600C618")]
    [Address(RVA = "0xA26070", Offset = "0xA24A70", VA = "0x180A26070")]
    [AsyncStateMachine(typeof(_003CUpdateSeasonsLeaguesInfo_003Ed__82))]
    private Task UpdateSeasonsLeaguesInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C618 token=0x600C618 RVA=0xA26070");
    }

    [Token(Token = "0x600C619")]
    [Address(RVA = "0xA26220", Offset = "0xA24C20", VA = "0x180A26220")]
    private void UpdateDialogueInvitationMessages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C619 token=0x600C619 RVA=0xA26220");
    }

    [Token(Token = "0x600C61A")]
    [Address(RVA = "0xA266D0", Offset = "0xA250D0", VA = "0x180A266D0")]
    [AsyncStateMachine(typeof(_003CMoveBrokenItemsToSortingTable_003Ed__84))]
    private Task MoveBrokenItemsToSortingTable(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C61A token=0x600C61A RVA=0xA266D0");
    }

    [Token(Token = "0x600C61B")]
    [Address(RVA = "0xA268F0", Offset = "0xA252F0", VA = "0x180A268F0")]
    private void NotificationReceivedHandler(Notification notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C61B token=0x600C61B RVA=0xA268F0");
    }

    [Token(Token = "0x600C61D")]
    [Address(RVA = "0xA26C20", Offset = "0xA25620", VA = "0x180A26C20")]
    public Task ReloadProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C61D token=0x600C61D RVA=0xA26C20");
    }

    [Token(Token = "0x600C61E")]
    [Address(RVA = "0xA26C30", Offset = "0xA25630", VA = "0x180A26C30")]
    public Task RecoverProfile(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C61E token=0x600C61E RVA=0xA26C30");
    }

    [Token(Token = "0x600C61F")]
    [Address(RVA = "0xA26C40", Offset = "0xA25640", VA = "0x180A26C40")]
    private bool IsScavInventoryScreenActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C61F token=0x600C61F RVA=0xA26C40");
    }

    [Token(Token = "0x600C620")]
    [Address(RVA = "0xA26C90", Offset = "0xA25690", VA = "0x180A26C90")]
    private void HandleWebPromoCodeNotification(NotificationBackendMessagePopup backendMessagePopupNotification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C620 token=0x600C620 RVA=0xA26C90");
    }

    [Token(Token = "0x600C621")]
    [Address(RVA = "0xA26E00", Offset = "0xA25800", VA = "0x180A26E00")]
    [AsyncStateMachine(typeof(_003CHandleCustomizationUpdateRequired_003Ed__92))]
    public Task HandleCustomizationUpdateRequired()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C621 token=0x600C621 RVA=0xA26E00");
    }

    [Token(Token = "0x600C622")]
    [Address(RVA = "0xA26FB0", Offset = "0xA259B0", VA = "0x180A26FB0")]
    private void SkillLevelUpHandler(BaseSkill skill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C622 token=0x600C622 RVA=0xA26FB0");
    }

    [Token(Token = "0x600C623")]
    [Address(RVA = "0xA27010", Offset = "0xA25A10", VA = "0x180A27010")]
    private ScavengerInventoryScreen.ScavengerInventoryScreenController PrepareScavTransfer(Profile mainProfile, Profile scavProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C623 token=0x600C623 RVA=0xA27010");
    }

    [Token(Token = "0x600C624")]
    [Address(RVA = "0xA27430", Offset = "0xA25E30", VA = "0x180A27430")]
    [AsyncStateMachine(typeof(_003COnScavTransferComplete_003Ed__95))]
    private Task OnScavTransferComplete(int generation, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C624 token=0x600C624 RVA=0xA27430");
    }

    [Token(Token = "0x600C625")]
    [Address(RVA = "0xA27660", Offset = "0xA26060", VA = "0x180A27660")]
    private bool CanCompleteScavTransfer(int generation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C625 token=0x600C625 RVA=0xA27660");
    }

    [Token(Token = "0x600C626")]
    [Address(RVA = "0xA27720", Offset = "0xA26120", VA = "0x180A27720")]
    [AsyncStateMachine(typeof(_003CFinishScavSession_003Ed__97))]
    private Task FinishScavSession(int generation, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C626 token=0x600C626 RVA=0xA27720");
    }

    [Token(Token = "0x600C627")]
    [Address(RVA = "0xA27950", Offset = "0xA26350", VA = "0x180A27950")]
    private bool CanSaveAsBuild(ItemPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C627 token=0x600C627 RVA=0xA27950");
    }

    [Token(Token = "0x600C628")]
    [Address(RVA = "0xA27A70", Offset = "0xA26470", VA = "0x180A27A70")]
    private void BonusChangedHandler(bool isActive, EBonusType bonusType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C628 token=0x600C628 RVA=0xA27A70");
    }

    [Token(Token = "0x600C629")]
    [Address(RVA = "0xA27AF0", Offset = "0xA264F0", VA = "0x180A27AF0")]
    public void StoreProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C629 token=0x600C629 RVA=0xA27AF0");
    }

    [Token(Token = "0x600C62A")]
    [Address(RVA = "0xA27B80", Offset = "0xA26580", VA = "0x180A27B80")]
    private void InventoryErrorHandler(int errorCode, string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C62A token=0x600C62A RVA=0xA27B80");
    }

    [Token(Token = "0x600C62B")]
    [Address(RVA = "0xA27E20", Offset = "0xA26820", VA = "0x180A27E20")]
    private void CriticalInventoryErrorHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C62B token=0x600C62B RVA=0xA27E20");
    }

    [Token(Token = "0x600C62C")]
    [Address(RVA = "0xA27F30", Offset = "0xA26930", VA = "0x180A27F30")]
    private void InventoryErrorHandler(string title, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C62C token=0x600C62C RVA=0xA27F30");
    }

    [Token(Token = "0x600C62D")]
    [Address(RVA = "0xA27FF0", Offset = "0xA269F0", VA = "0x180A27FF0")]
    private void WarningHandler(IInventoryWarning inventoryWarning)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C62D token=0x600C62D RVA=0xA27FF0");
    }

    [Token(Token = "0x600C62E")]
    [Address(RVA = "0xA282F0", Offset = "0xA26CF0", VA = "0x180A282F0")]
    private Task AfterErrorHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C62E token=0x600C62E RVA=0xA282F0");
    }

    [Token(Token = "0x600C62F")]
    [Address(RVA = "0xA28300", Offset = "0xA26D00", VA = "0x180A28300")]
    private Task StartProfileReload(CancellationToken cancellationToken, bool flush)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C62F token=0x600C62F RVA=0xA28300");
    }

    [Token(Token = "0x600C630")]
    [Address(RVA = "0xA28400", Offset = "0xA26E00", VA = "0x180A28400")]
    [AsyncStateMachine(typeof(_003CReloadProfileCore_003Ed__107))]
    private Task ReloadProfileCore(CancellationToken cancellationToken, bool flush)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C630 token=0x600C630 RVA=0xA28400");
    }

    [Token(Token = "0x600C631")]
    [Address(RVA = "0xA28630", Offset = "0xA27030", VA = "0x180A28630")]
    [AsyncStateMachine(typeof(_003CReinitializeProfile_003Ed__108))]
    private Task ReinitializeProfile(int generation, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C631 token=0x600C631 RVA=0xA28630");
    }

    [Token(Token = "0x600C632")]
    [Address(RVA = "0xA28860", Offset = "0xA27260", VA = "0x180A28860")]
    private void DisposeProfileControllers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C632 token=0x600C632 RVA=0xA28860");
    }

    [Token(Token = "0x600C633")]
    [Address(RVA = "0xA29110", Offset = "0xA27B10", VA = "0x180A29110")]
    private void SyncBonusControllerSingleton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C633 token=0x600C633 RVA=0xA29110");
    }

    [Token(Token = "0x600C634")]
    [Address(RVA = "0xA29170", Offset = "0xA27B70", VA = "0x180A29170")]
    public void ShowScreen(EMenuType screen, bool turnOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C634 token=0x600C634 RVA=0xA29170");
    }

    [Token(Token = "0x600C635")]
    [Address(RVA = "0xA29BD0", Offset = "0xA285D0", VA = "0x180A29BD0")]
    private void ShowExpansionsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C635 token=0x600C635 RVA=0xA29BD0");
    }

    [Token(Token = "0x600C636")]
    [Address(RVA = "0xA29C90", Offset = "0xA28690", VA = "0x180A29C90")]
    private void ShowNewsHubScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C636 token=0x600C636 RVA=0xA29C90");
    }

    [Token(Token = "0x600C637")]
    [Address(RVA = "0xA29E50", Offset = "0xA28850", VA = "0x180A29E50")]
    private void ShowCharacterSelectionScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C637 token=0x600C637 RVA=0xA29E50");
    }

    [Token(Token = "0x600C638")]
    [Address(RVA = "0xA29E70", Offset = "0xA28870", VA = "0x180A29E70")]
    private void ShowSeasonsHubScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C638 token=0x600C638 RVA=0xA29E70");
    }

    [Token(Token = "0x600C639")]
    [Address(RVA = "0xA29F10", Offset = "0xA28910", VA = "0x180A29F10")]
    [AsyncStateMachine(typeof(_003CTryOpenHideout_003Ed__116))]
    private Task TryOpenHideout(HideoutEntryPoint hideoutEntryPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C639 token=0x600C639 RVA=0xA29F10");
    }

    [Token(Token = "0x600C63A")]
    [Address(RVA = "0xA2A110", Offset = "0xA28B10", VA = "0x180A2A110")]
    [AsyncStateMachine(typeof(_003CTryOpenMainMenu_003Ed__117))]
    private Task TryOpenMainMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C63A token=0x600C63A RVA=0xA2A110");
    }

    [Token(Token = "0x600C63B")]
    [Address(RVA = "0xA2A2C0", Offset = "0xA28CC0", VA = "0x180A2A2C0")]
    public void OnBeingMatchedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C63B token=0x600C63B RVA=0xA2A2C0");
    }

    [Token(Token = "0x600C63C")]
    [Address(RVA = "0xA2A3D0", Offset = "0xA28DD0", VA = "0x180A2A3D0")]
    private void ToggleScreen(EEftScreenType eftScreenType, Action showAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C63C token=0x600C63C RVA=0xA2A3D0");
    }

    [Token(Token = "0x600C63D")]
    [Address(RVA = "0xA2A510", Offset = "0xA28F10", VA = "0x180A2A510")]
    private void ToggleScreen(IEnumerable<EEftScreenType> eftScreenTypes, Action showAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C63D token=0x600C63D RVA=0xA2A510");
    }

    [Token(Token = "0x600C63E")]
    [Address(RVA = "0xA2A780", Offset = "0xA29180", VA = "0x180A2A780")]
    private InventoryScreen.InventoryScreenController InventoryScreenControllerFactory(EInventoryTab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C63E token=0x600C63E RVA=0xA2A780");
    }

    [Token(Token = "0x600C63F")]
    [Address(RVA = "0xA2AC80", Offset = "0xA29680", VA = "0x180A2AC80")]
    private void ShowPlayerScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C63F token=0x600C63F RVA=0xA2AC80");
    }

    [Token(Token = "0x600C640")]
    [Address(RVA = "0xA2ACC0", Offset = "0xA296C0", VA = "0x180A2ACC0")]
    private void ShowPlayerQuestsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C640 token=0x600C640 RVA=0xA2ACC0");
    }

    [Token(Token = "0x600C641")]
    [Address(RVA = "0xA2AD00", Offset = "0xA29700", VA = "0x180A2AD00")]
    private void ShowChatPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C641 token=0x600C641 RVA=0xA2AD00");
    }

    [Token(Token = "0x600C642")]
    [Address(RVA = "0xA2B2B0", Offset = "0xA29CB0", VA = "0x180A2B2B0")]
    private void ShowTransferItemsScreen(IEnumerable<DialogueChatMessage> messages, DateTime? expirationTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C642 token=0x600C642 RVA=0xA2B2B0");
    }

    [Token(Token = "0x600C643")]
    [Address(RVA = "0xA2B620", Offset = "0xA2A020", VA = "0x180A2B620")]
    private void ShowSettingsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C643 token=0x600C643 RVA=0xA2B620");
    }

    [Token(Token = "0x600C644")]
    [Address(RVA = "0xA2B730", Offset = "0xA2A130", VA = "0x180A2B730")]
    private void ShowHandbookScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C644 token=0x600C644 RVA=0xA2B730");
    }

    [Token(Token = "0x600C645")]
    [Address(RVA = "0xA2B900", Offset = "0xA2A300", VA = "0x180A2B900")]
    private void ShowWeaponBuildScreen(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C645 token=0x600C645 RVA=0xA2B900");
    }

    [Token(Token = "0x600C646")]
    [Address(RVA = "0xA2BA50", Offset = "0xA2A450", VA = "0x180A2BA50")]
    private void RagfairSearch(RagfairSearch search)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C646 token=0x600C646 RVA=0xA2BA50");
    }

    [Token(Token = "0x600C647")]
    [Address(RVA = "0xA2BB70", Offset = "0xA2A570", VA = "0x180A2BB70")]
    private void CancellableFilterAddedHandler(CancellableFilter filter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C647 token=0x600C647 RVA=0xA2BB70");
    }

    [Token(Token = "0x600C648")]
    [Address(RVA = "0xA2BBD0", Offset = "0xA2A5D0", VA = "0x180A2BBD0")]
    private void CancellableFilterRemovedHandler(CancellableFilter filter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C648 token=0x600C648 RVA=0xA2BBD0");
    }

    [Token(Token = "0x600C649")]
    [Address(RVA = "0xA2BC60", Offset = "0xA2A660", VA = "0x180A2BC60")]
    [AsyncStateMachine(typeof(_003CLoadNarrateScene_003Ed__132))]
    public Task LoadNarrateScene(MongoID traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C649 token=0x600C649 RVA=0xA2BC60");
    }

    [Token(Token = "0x600C64A")]
    [Address(RVA = "0xA2BE80", Offset = "0xA2A880", VA = "0x180A2BE80")]
    public void ShowTraderDialogScreen(
        MongoID traderId,
        [Optional] MongoID? entryDialogId,
        [Optional] ITraderAnimationController animationController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C64A token=0x600C64A RVA=0xA2BE80");
    }

    [Token(Token = "0x600C64B")]
    [Address(RVA = "0xA2C250", Offset = "0xA2AC50", VA = "0x180A2C250")]
    private void ShowFinalStatisticsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C64B token=0x600C64B RVA=0xA2C250");
    }

    [Token(Token = "0x600C64C")]
    [Address(RVA = "0xA2C3B0", Offset = "0xA2ADB0", VA = "0x180A2C3B0")]
    private void ShowTradersScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C64C token=0x600C64C RVA=0xA2C3B0");
    }

    [Token(Token = "0x600C64D")]
    [Address(RVA = "0xA2C810", Offset = "0xA2B210", VA = "0x180A2C810")]
    private void ShowTraderScreensGroup([Optional] Trader selectedTrader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C64D token=0x600C64D RVA=0xA2C810");
    }

    [Token(Token = "0x600C64E")]
    [Address(RVA = "0xA2CDE0", Offset = "0xA2B7E0", VA = "0x180A2CDE0")]
    private void ShowRagfairScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C64E token=0x600C64E RVA=0xA2CDE0");
    }

    [Token(Token = "0x600C64F")]
    [Address(RVA = "0xA2D170", Offset = "0xA2BB70", VA = "0x180A2D170")]
    public void ShowMenuScreenSync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C64F token=0x600C64F RVA=0xA2D170");
    }

    [Token(Token = "0x600C650")]
    [Address(RVA = "0xA2D220", Offset = "0xA2BC20", VA = "0x180A2D220")]
    private void OpenHideoutAtMainPointSync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C650 token=0x600C650 RVA=0xA2D220");
    }

    [Token(Token = "0x600C651")]
    [Address(RVA = "0xA2D360", Offset = "0xA2BD60", VA = "0x180A2D360")]
    private void OpenHideoutAtAreaSync(EAreaType area)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C651 token=0x600C651 RVA=0xA2D360");
    }

    [Token(Token = "0x600C652")]
    [Address(RVA = "0xA2D4B0", Offset = "0xA2BEB0", VA = "0x180A2D4B0")]
    private void OpenHideoutAtDialogueSync(EDialogEntryPoint entryPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C652 token=0x600C652 RVA=0xA2D4B0");
    }

    [Token(Token = "0x600C653")]
    [Address(RVA = "0xA2D600", Offset = "0xA2C000", VA = "0x180A2D600")]
    private HideoutData CreateHideoutData(Profile profile, bool isGuest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C653 token=0x600C653 RVA=0xA2D600");
    }

    [Token(Token = "0x600C654")]
    [Address(RVA = "0xA2D6F0", Offset = "0xA2C0F0", VA = "0x180A2D6F0")]
    private bool TryShowFinalStatisticScreen(out Func<Task> show, out EndingElement ending)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C654 token=0x600C654 RVA=0xA2D6F0");
    }

    [Token(Token = "0x600C655")]
    [Address(RVA = "0xA2D9E0", Offset = "0xA2C3E0", VA = "0x180A2D9E0")]
    [AsyncStateMachine(typeof(_003CWaitForScreen_003Ed__144))]
    private Task WaitForScreen(FinalStatisticsScreen.FinalStatisticController screenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C655 token=0x600C655 RVA=0xA2D9E0");
    }

    [Token(Token = "0x600C656")]
    [Address(RVA = "0xA2DB90", Offset = "0xA2C590", VA = "0x180A2DB90")]
    [AsyncStateMachine(typeof(_003CShowMenuScreen_003Ed__145))]
    private Task<bool> ShowMenuScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C656 token=0x600C656 RVA=0xA2DB90");
    }

    [Token(Token = "0x600C657")]
    [Address(RVA = "0xA2DD30", Offset = "0xA2C730", VA = "0x180A2DD30")]
    private void OnDialogStart(DialogStartData dialogStart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C657 token=0x600C657 RVA=0xA2DD30");
    }

    [Token(Token = "0x600C658")]
    [Address(RVA = "0xA2DFD0", Offset = "0xA2C9D0", VA = "0x180A2DFD0")]
    [AsyncStateMachine(typeof(_003CStartNarrate_003Ed__147))]
    private Task StartNarrate(Profile.ETraderType dialogSource, MongoID? dialogId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C658 token=0x600C658 RVA=0xA2DFD0");
    }

    [Token(Token = "0x600C659")]
    [Address(RVA = "0xA2E220", Offset = "0xA2CC20", VA = "0x180A2E220")]
    private Task FinishNarrate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C659 token=0x600C659 RVA=0xA2E220");
    }

    [Token(Token = "0x600C65A")]
    [Address(RVA = "0xA2E250", Offset = "0xA2CC50", VA = "0x180A2E250")]
    public void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C65A token=0x600C65A RVA=0xA2E250");
    }

    [Token(Token = "0x600C65B")]
    [Address(RVA = "0xA2EBA0", Offset = "0xA2D5A0", VA = "0x180A2EBA0")]
    [AsyncStateMachine(typeof(_003CLogout_003Ed__150))]
    private Task Logout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C65B token=0x600C65B RVA=0xA2EBA0");
    }

    [Token(Token = "0x600C65C")]
    [Address(RVA = "0xA2ED50", Offset = "0xA2D750", VA = "0x180A2ED50")]
    private static void SendErrorNotification(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C65C token=0x600C65C RVA=0xA2ED50");
    }

    [Token(Token = "0x600C65D")]
    [Address(RVA = "0xA2EE80", Offset = "0xA2D880", VA = "0x180A2EE80")]
    static MainMenuShowOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C65D token=0x600C65D RVA=0xA2EE80");
    }

    [Token(Token = "0x600C65E")]
    [Address(RVA = "0xA2F050", Offset = "0xA2DA50", VA = "0x180A2F050")]
    [CompilerGenerated]
    private void _003CPrepareProfile_003Eb__79_0(IEnumerable<string> locations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C65E token=0x600C65E RVA=0xA2F050");
    }

    [Token(Token = "0x600C65F")]
    [Address(RVA = "0xA2F470", Offset = "0xA2DE70", VA = "0x180A2F470")]
    [CompilerGenerated]
    internal static DialogInvitationMessageData _003CUpdateDialogueInvitationMessages_003Eg__CreateDialogueInvitationMessageData_007C83_1(
        Quest quest
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C65F token=0x600C65F RVA=0xA2F470");
    }

    [Token(Token = "0x600C660")]
    [Address(RVA = "0xA2F510", Offset = "0xA2DF10", VA = "0x180A2F510")]
    [CompilerGenerated]
    private void _003CInventoryErrorHandler_003Eb__103_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C660 token=0x600C660 RVA=0xA2F510");
    }

    [Token(Token = "0x600C661")]
    [Address(RVA = "0xA2F680", Offset = "0xA2E080", VA = "0x180A2F680")]
    [CompilerGenerated]
    private void _003CShowScreen_003Eb__111_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C661 token=0x600C661 RVA=0xA2F680");
    }

    [Token(Token = "0x600C662")]
    [Address(RVA = "0xA2F7C0", Offset = "0xA2E1C0", VA = "0x180A2F7C0")]
    [CompilerGenerated]
    private void _003CShowNewsHubScreen_003Eb__113_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C662 token=0x600C662 RVA=0xA2F7C0");
    }

    [Token(Token = "0x600C663")]
    [Address(RVA = "0xA2F810", Offset = "0xA2E210", VA = "0x180A2F810")]
    [CompilerGenerated]
    private void _003CInventoryScreenControllerFactory_003Eb__121_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C663 token=0x600C663 RVA=0xA2F810");
    }

    [Token(Token = "0x600C664")]
    [Address(RVA = "0xA2F860", Offset = "0xA2E260", VA = "0x180A2F860")]
    [CompilerGenerated]
    private void _003CShowTransferItemsScreen_003Eb__125_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C664 token=0x600C664 RVA=0xA2F860");
    }

    [Token(Token = "0x600C665")]
    [Address(RVA = "0xA2F8B0", Offset = "0xA2E2B0", VA = "0x180A2F8B0")]
    [CompilerGenerated]
    private void _003CShowHandbookScreen_003Eb__127_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C665 token=0x600C665 RVA=0xA2F8B0");
    }

    [Token(Token = "0x600C666")]
    [Address(RVA = "0xA2F900", Offset = "0xA2E300", VA = "0x180A2F900")]
    [CompilerGenerated]
    private void _003CShowWeaponBuildScreen_003Eb__128_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C666 token=0x600C666 RVA=0xA2F900");
    }
}
