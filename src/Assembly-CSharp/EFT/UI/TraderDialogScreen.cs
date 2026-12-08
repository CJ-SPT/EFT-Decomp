// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Ballistics;
using EFT.Dialogs;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20036B1")]
public sealed class TraderDialogScreen : BaseDialogScreen<TraderDialogScreen.TraderDialogScreenController, TraderDialogScreen>
{
    [Token(Token = "0x20036B2")]
    public sealed class TraderDialogScreenController : EftDialogScreenController<TraderDialogScreenController, TraderDialogScreen>
    {
        [Token(Token = "0x401181F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public readonly Profile Profile;

        [Token(Token = "0x4011820")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly string TraderId;

        [Token(Token = "0x4011821")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public readonly QuestController QuestController;

        [Token(Token = "0x4011822")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public readonly InventoryController InventoryController;

        [Token(Token = "0x4011823")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public readonly ITraderAnimationController AnimationController;

        [Token(Token = "0x4011824")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public readonly MongoID? DialogId;

        [Token(Token = "0x4011825")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public readonly bool RaidInteractiveDialog;

        [Token(Token = "0x170036DF")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6014F01")]
            [Address(RVA = "0xF09150", Offset = "0xF07B50", VA = "0x180F09150", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F01 token=0x6014F01 RVA=0xF09150"); }
        }

        [Token(Token = "0x170036E0")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6014F02")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F02 token=0x6014F02 RVA=0x90B070"); }
        }

        [Token(Token = "0x170036E1")]
        protected override EStateSwitcher UnrestrictedFrameRate
        {
            [Token(Token = "0x6014F03")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F03 token=0x6014F03 RVA=0xB5B000"); }
        }

        [Token(Token = "0x170036E2")]
        protected override EStateSwitcher IgnorePlayerInput
        {
            [Token(Token = "0x6014F04")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "45")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F04 token=0x6014F04 RVA=0x90B070"); }
        }

        [Token(Token = "0x6014F00")]
        [Address(RVA = "0x1443AC0", Offset = "0x14424C0", VA = "0x181443AC0")]
        public TraderDialogScreenController(
            Profile profile,
            string traderId,
            QuestController questController,
            InventoryController inventoryController,
            ITraderAnimationController animationController,
            BaseTraderDialogController dialogController,
            [Optional] MongoID? dialogId,
            bool raidInteractiveDialog = false
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F00 token=0x6014F00 RVA=0x1443AC0");
        }
    }

    [Serializable]
    [Token(Token = "0x20036B3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011826")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011827")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__10_0;

        [Token(Token = "0x6014F05")]
        [Address(RVA = "0x1443E00", Offset = "0x1442800", VA = "0x181443E00")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F05 token=0x6014F05 RVA=0x1443E00");
        }

        [Token(Token = "0x6014F06")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F06 token=0x6014F06 RVA=0x6C2000");
        }

        [Token(Token = "0x6014F07")]
        [Address(RVA = "0x1443EA0", Offset = "0x14428A0", VA = "0x181443EA0")]
        internal void _003CShow_003Eb__10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F07 token=0x6014F07 RVA=0x1443EA0");
        }
    }

    [Token(Token = "0x20036B4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4011828")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Player player;

        [Token(Token = "0x6014F08")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F08 token=0x6014F08 RVA=0x6C2000");
        }

        [Token(Token = "0x6014F09")]
        [Address(RVA = "0x1443EE0", Offset = "0x14428E0", VA = "0x181443EE0")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F09 token=0x6014F09 RVA=0x1443EE0");
        }
    }

    [Token(Token = "0x20036B5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x4011829")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IHealthController healthController;

        [Token(Token = "0x401182A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool closed;

        [Token(Token = "0x401182B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TraderDialogScreenController controller;

        [Token(Token = "0x6014F0A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F0A token=0x6014F0A RVA=0x6C2000");
        }

        [Token(Token = "0x6014F0B")]
        [Address(RVA = "0x1443FD0", Offset = "0x14429D0", VA = "0x181443FD0")]
        internal void _003CSubscribeCloseDialogOnRaidDamageOrDeath_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F0B token=0x6014F0B RVA=0x1443FD0");
        }

        [Token(Token = "0x6014F0C")]
        [Address(RVA = "0x14440E0", Offset = "0x1442AE0", VA = "0x1814440E0")]
        internal void _003CSubscribeCloseDialogOnRaidDamageOrDeath_003Eg__OnDied_007C1(EDamageType _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F0C token=0x6014F0C RVA=0x14440E0");
        }

        [Token(Token = "0x6014F0D")]
        [Address(RVA = "0x14440F0", Offset = "0x1442AF0", VA = "0x1814440F0")]
        internal void _003CSubscribeCloseDialogOnRaidDamageOrDeath_003Eg__OnDamageTaken_007C2(EBodyPart _, float damage, DamageInfo info)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F0D token=0x6014F0D RVA=0x14440F0");
        }

        [Token(Token = "0x6014F0E")]
        [Address(RVA = "0x1444210", Offset = "0x1442C10", VA = "0x181444210")]
        internal void _003CSubscribeCloseDialogOnRaidDamageOrDeath_003Eg__UnsubscribeAndClose_007C4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F0E token=0x6014F0E RVA=0x1444210");
        }
    }

    [Token(Token = "0x4011818")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TraderDialogWindow _dialogWindow;

    [Token(Token = "0x4011819")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private Profile _profile;

    [Token(Token = "0x401181A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private MongoID _traderId;

    [Token(Token = "0x401181B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private QuestController _questController;

    [Token(Token = "0x401181C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private InventoryController _inventoryController;

    [Token(Token = "0x401181D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private ITraderAnimationController _animationController;

    [Token(Token = "0x401181E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private MongoID? _dialogId;

    [Token(Token = "0x170036DE")]
    protected override bool CanSkipAnimation
    {
        [Token(Token = "0x6014EF5")]
        [Address(RVA = "0x1442570", Offset = "0x1440F70", VA = "0x181442570", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EF5 token=0x6014EF5 RVA=0x1442570"); }
    }

    [Token(Token = "0x6014EF6")]
    [Address(RVA = "0x14426A0", Offset = "0x14410A0", VA = "0x1814426A0", Slot = "25")]
    public override void Show(TraderDialogScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EF6 token=0x6014EF6 RVA=0x14426A0");
    }

    [Token(Token = "0x6014EF7")]
    [Address(RVA = "0x1443030", Offset = "0x1441A30", VA = "0x181443030")]
    private void InitDialog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EF7 token=0x6014EF7 RVA=0x1443030");
    }

    [Token(Token = "0x6014EF8")]
    [Address(RVA = "0x1443210", Offset = "0x1441C10", VA = "0x181443210")]
    private void SubscribeCloseDialogOnRaidDamageOrDeath(TraderDialogScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EF8 token=0x6014EF8 RVA=0x1443210");
    }

    [Token(Token = "0x6014EF9")]
    [Address(RVA = "0x1443540", Offset = "0x1441F40", VA = "0x181443540")]
    private void ActionFinishedHandler(DialogAction action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EF9 token=0x6014EF9 RVA=0x1443540");
    }

    [Token(Token = "0x6014EFA")]
    [Address(RVA = "0x14435E0", Offset = "0x1441FE0", VA = "0x1814435E0")]
    private void HandlePurchaseService(DialogAction action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EFA token=0x6014EFA RVA=0x14435E0");
    }

    [Token(Token = "0x6014EFB")]
    [Address(RVA = "0x1443870", Offset = "0x1442270", VA = "0x181443870")]
    private void HandleQuitAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EFB token=0x6014EFB RVA=0x1443870");
    }

    [Token(Token = "0x6014EFC")]
    [Address(RVA = "0x14438C0", Offset = "0x14422C0", VA = "0x1814438C0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EFC token=0x6014EFC RVA=0x14438C0");
    }

    [Token(Token = "0x6014EFD")]
    [Address(RVA = "0x1443920", Offset = "0x1442320", VA = "0x181443920")]
    public TraderDialogScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EFD token=0x6014EFD RVA=0x1443920");
    }

    [Token(Token = "0x6014EFE")]
    [Address(RVA = "0x1443960", Offset = "0x1442360", VA = "0x181443960")]
    [CompilerGenerated]
    private void _003CInitDialog_003Eb__11_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EFE token=0x6014EFE RVA=0x1443960");
    }

    [Token(Token = "0x6014EFF")]
    [Address(RVA = "0x1443A00", Offset = "0x1442400", VA = "0x181443A00")]
    [CompilerGenerated]
    internal static bool _003CSubscribeCloseDialogOnRaidDamageOrDeath_003Eg__CheckDamageTypeForClosure_007C12_3(DamageInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EFF token=0x6014EFF RVA=0x1443A00");
    }
}
