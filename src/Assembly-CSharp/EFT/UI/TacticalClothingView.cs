// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.DependencyManager;
using EFT.Achievements;
using EFT.Customization;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Trading;
using EFT.Utilities;
using Il2CppDummyDll;
using JsonType;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003BDF")]
public sealed class TacticalClothingView : ServiceView
{
    [Token(Token = "0x2003BE0")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x401358F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action _003C0_003E__ShowApparelTooltip;

        [Token(Token = "0x4013590")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C1_003E__CloseTooltip;
    }

    [Serializable]
    [Token(Token = "0x2003BE1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013591")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013592")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<TacticalClothingSideToggle, bool> _003C_003E9__45_2;

        [Token(Token = "0x4013593")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Action _003C_003E9__49_0;

        [Token(Token = "0x4013594")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<ClothingItem.FullOffer, string> _003C_003E9__56_0;

        [Token(Token = "0x6016CBA")]
        [Address(RVA = "0x16D92D0", Offset = "0x16D7CD0", VA = "0x1816D92D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CBA token=0x6016CBA RVA=0x16D92D0");
        }

        [Token(Token = "0x6016CBB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CBB token=0x6016CBB RVA=0x6C2000");
        }

        [Token(Token = "0x6016CBC")]
        [Address(RVA = "0x16D9370", Offset = "0x16D7D70", VA = "0x1816D9370")]
        internal bool _003CSetupPlayerSideToggles_003Eb__45_2(TacticalClothingSideToggle x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CBC token=0x6016CBC RVA=0x16D9370");
        }

        [Token(Token = "0x6016CBD")]
        [Address(RVA = "0x16D9390", Offset = "0x16D7D90", VA = "0x1816D9390")]
        internal void _003CSetupVisitStoreButton_003Eb__49_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CBD token=0x6016CBD RVA=0x16D9390");
        }

        [Token(Token = "0x6016CBE")]
        [Address(RVA = "0x16D9400", Offset = "0x16D7E00", VA = "0x1816D9400")]
        internal string _003CShowOffers_003Eb__56_0(ClothingItem.FullOffer _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CBE token=0x6016CBE RVA=0x16D9400");
        }
    }

    [Token(Token = "0x2003BE2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass45_0
    {
        [Token(Token = "0x4013595")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EPlayerSide side;

        [Token(Token = "0x4013596")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public bool allowAllSides;

        [Token(Token = "0x4013597")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EMemberCategory memberCategory;

        [Token(Token = "0x4013598")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TacticalClothingView _003C_003E4__this;

        [Token(Token = "0x6016CBF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass45_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CBF token=0x6016CBF RVA=0x6C2000");
        }

        [Token(Token = "0x6016CC0")]
        [Address(RVA = "0x16D9430", Offset = "0x16D7E30", VA = "0x1816D9430")]
        internal void _003CSetupPlayerSideToggles_003Eg__SetupToggle_007C0(TacticalClothingSideToggle toggle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CC0 token=0x6016CC0 RVA=0x16D9430");
        }

        [Token(Token = "0x6016CC1")]
        [Address(RVA = "0x16D9770", Offset = "0x16D8170", VA = "0x1816D9770")]
        internal void _003CSetupPlayerSideToggles_003Eg__ToggleValueChangeHandler_007C1(TacticalClothingSideToggle sender)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CC1 token=0x6016CC1 RVA=0x16D9770");
        }
    }

    [Token(Token = "0x2003BE3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass49_0
    {
        [Token(Token = "0x4013599")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ExtensionsSettings extensionsSettings;

        [Token(Token = "0x401359A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TacticalClothingView _003C_003E4__this;

        [Token(Token = "0x6016CC2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass49_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CC2 token=0x6016CC2 RVA=0x6C2000");
        }

        [Token(Token = "0x6016CC3")]
        [Address(RVA = "0x16D9B00", Offset = "0x16D8500", VA = "0x1816D9B00")]
        internal void _003CSetupVisitStoreButton_003Eg__VisitStoreHandler_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CC3 token=0x6016CC3 RVA=0x16D9B00");
        }
    }

    [Token(Token = "0x2003BE4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass55_0
    {
        [Token(Token = "0x401359B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TacticalClothingView _003C_003E4__this;

        [Token(Token = "0x401359C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TaskCompletionSource<bool> showPreviewSource;

        [Token(Token = "0x401359D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action _003C_003E9__1;

        [Token(Token = "0x6016CC4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass55_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CC4 token=0x6016CC4 RVA=0x6C2000");
        }

        [Token(Token = "0x6016CC5")]
        [Address(RVA = "0x16D9D10", Offset = "0x16D8710", VA = "0x1816D9D10")]
        internal void _003CShowPreview_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CC5 token=0x6016CC5 RVA=0x16D9D10");
        }

        [Token(Token = "0x6016CC6")]
        [Address(RVA = "0x16D9FF0", Offset = "0x16D89F0", VA = "0x1816D9FF0")]
        internal void _003CShowPreview_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CC6 token=0x6016CC6 RVA=0x16D9FF0");
        }
    }

    [Token(Token = "0x2003BE5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass58_0
    {
        [Token(Token = "0x401359E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int requestIndex;

        [Token(Token = "0x401359F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TacticalClothingView _003C_003E4__this;

        [Token(Token = "0x6016CC7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass58_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CC7 token=0x6016CC7 RVA=0x6C2000");
        }

        [Token(Token = "0x6016CC8")]
        [Address(RVA = "0x16DA0A0", Offset = "0x16D8AA0", VA = "0x1816DA0A0")]
        internal void _003CLoadBundles_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CC8 token=0x6016CC8 RVA=0x16DA0A0");
        }
    }

    [Token(Token = "0x2003BE6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass58_1
    {
        [Token(Token = "0x40135A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string currentBodyPath;

        [Token(Token = "0x40135A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string currentFeetPath;

        [Token(Token = "0x40135A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _003C_003Ec__DisplayClass58_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6016CC9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass58_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CC9 token=0x6016CC9 RVA=0x6C2000");
        }

        [Token(Token = "0x6016CCA")]
        [Address(RVA = "0x16DA4D0", Offset = "0x16D8ED0", VA = "0x1816DA4D0")]
        internal void _003CLoadBundles_003Eb__1(ClothingItem.FullOffer offer, ClothingItem bodyPartView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CCA token=0x6016CCA RVA=0x16DA4D0");
        }

        [Token(Token = "0x6016CCB")]
        [Address(RVA = "0x16DA510", Offset = "0x16D8F10", VA = "0x1816DA510")]
        internal void _003CLoadBundles_003Eb__2(ClothingItem.FullOffer offer, ClothingItem bodyPartView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CCB token=0x6016CCB RVA=0x16DA510");
        }
    }

    [Token(Token = "0x2003BE7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass59_0
    {
        [Token(Token = "0x40135A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TacticalClothingView _003C_003E4__this;

        [Token(Token = "0x40135A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EBodyModelPart bodyPart;

        [Token(Token = "0x6016CCC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass59_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CCC token=0x6016CCC RVA=0x6C2000");
        }

        [Token(Token = "0x6016CCD")]
        [Address(RVA = "0x16DA560", Offset = "0x16D8F60", VA = "0x1816DA560")]
        internal void _003CInitClothBundle_003Eb__0(ClothingItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CCD token=0x6016CCD RVA=0x16DA560");
        }

        [Token(Token = "0x6016CCE")]
        [Address(RVA = "0x16DA630", Offset = "0x16D9030", VA = "0x1816DA630")]
        internal void _003CInitClothBundle_003Eb__1(ClothingItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CCE token=0x6016CCE RVA=0x16DA630");
        }
    }

    [Token(Token = "0x2003BE8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass63_0
    {
        [Token(Token = "0x40135A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TacticalClothingView _003C_003E4__this;

        [Token(Token = "0x40135A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string offerId;

        [Token(Token = "0x40135A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClothingItem clothing;

        [Token(Token = "0x40135A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public List<ItemToHandover> reqItems;

        [Token(Token = "0x6016CCF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass63_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CCF token=0x6016CCF RVA=0x6C2000");
        }

        [Token(Token = "0x6016CD0")]
        [Address(RVA = "0x16DA660", Offset = "0x16D9060", VA = "0x1816DA660")]
        internal void _003CBuyOffer_003Eb__0(IResult response)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CD0 token=0x6016CD0 RVA=0x16DA660");
        }

        [Token(Token = "0x6016CD1")]
        [Address(RVA = "0x16DA930", Offset = "0x16D9330", VA = "0x1816DA930")]
        internal void _003CBuyOffer_003Eg__PreUpdateStashItems_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CD1 token=0x6016CD1 RVA=0x16DA930");
        }
    }

    [Token(Token = "0x2003BE9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass63_1
    {
        [Token(Token = "0x40135A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemRequirements itemRequirement;

        [Token(Token = "0x6016CD2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass63_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CD2 token=0x6016CD2 RVA=0x6C2000");
        }

        [Token(Token = "0x6016CD3")]
        [Address(RVA = "0x16DAC70", Offset = "0x16D9670", VA = "0x1816DAC70")]
        internal bool _003CBuyOffer_003Eb__2(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CD3 token=0x6016CD3 RVA=0x16DAC70");
        }
    }

    [Token(Token = "0x2003BEA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass63_2
    {
        [Token(Token = "0x40135AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemToHandover item;

        [Token(Token = "0x6016CD4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass63_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CD4 token=0x6016CD4 RVA=0x6C2000");
        }

        [Token(Token = "0x6016CD5")]
        [Address(RVA = "0xD16780", Offset = "0xD15180", VA = "0x180D16780")]
        internal bool _003CBuyOffer_003Eb__3(Item stashItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CD5 token=0x6016CD5 RVA=0xD16780");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BEB")]
    [CompilerGenerated]
    private struct _003CEquipItem_003Ed__68 : IAsyncStateMachine
    {
        [Token(Token = "0x40135AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40135AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40135AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TacticalClothingView _003C_003E4__this;

        [Token(Token = "0x40135AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EBodyModelPart bodyPart;

        [Token(Token = "0x40135AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ClothingItem clothing;

        [Token(Token = "0x40135B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016CD6")]
        [Address(RVA = "0x16DADB0", Offset = "0x16D97B0", VA = "0x1816DADB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CD6 token=0x6016CD6 RVA=0x16DADB0");
        }

        [Token(Token = "0x6016CD7")]
        [Address(RVA = "0x16DB380", Offset = "0x16D9D80", VA = "0x1816DB380", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CD7 token=0x6016CD7 RVA=0x16DB380");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BEC")]
    [CompilerGenerated]
    private struct _003CGetOffers_003Ed__57 : IAsyncStateMachine
    {
        [Token(Token = "0x40135B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40135B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<CustomizationOffer[]> _003C_003Et__builder;

        [Token(Token = "0x40135B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TacticalClothingView _003C_003E4__this;

        [Token(Token = "0x40135B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Trader trader;

        [Token(Token = "0x40135B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<CustomizationOffer[]> _003C_003Eu__1;

        [Token(Token = "0x6016CD8")]
        [Address(RVA = "0x16DB3E0", Offset = "0x16D9DE0", VA = "0x1816DB3E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CD8 token=0x6016CD8 RVA=0x16DB3E0");
        }

        [Token(Token = "0x6016CD9")]
        [Address(RVA = "0x16DB8C0", Offset = "0x16DA2C0", VA = "0x1816DB8C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CD9 token=0x6016CD9 RVA=0x16DB8C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BED")]
    [CompilerGenerated]
    private struct _003COnEquip_003Ed__62 : IAsyncStateMachine
    {
        [Token(Token = "0x40135B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40135B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40135B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClothingItem clothing;

        [Token(Token = "0x40135B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TacticalClothingView _003C_003E4__this;

        [Token(Token = "0x40135BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public EBodyModelPart bodyPart;

        [Token(Token = "0x40135BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x40135BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6016CDA")]
        [Address(RVA = "0x16DB930", Offset = "0x16DA330", VA = "0x1816DB930", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CDA token=0x6016CDA RVA=0x16DB930");
        }

        [Token(Token = "0x6016CDB")]
        [Address(RVA = "0x16DC000", Offset = "0x16DAA00", VA = "0x1816DC000", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CDB token=0x6016CDB RVA=0x16DC000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BEE")]
    [CompilerGenerated]
    private struct _003COnTestFit_003Ed__70 : IAsyncStateMachine
    {
        [Token(Token = "0x40135BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40135BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40135BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TacticalClothingView _003C_003E4__this;

        [Token(Token = "0x40135C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public EBodyModelPart bodyPart;

        [Token(Token = "0x40135C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ClothingItem item;

        [Token(Token = "0x40135C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016CDC")]
        [Address(RVA = "0x16DC060", Offset = "0x16DAA60", VA = "0x1816DC060", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CDC token=0x6016CDC RVA=0x16DC060");
        }

        [Token(Token = "0x6016CDD")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CDD token=0x6016CDD RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003BEF")]
    [CompilerGenerated]
    private struct _003CShowOffers_003Ed__56 : IAsyncStateMachine
    {
        [Token(Token = "0x40135C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40135C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40135C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TacticalClothingView _003C_003E4__this;

        [Token(Token = "0x40135C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Trader trader;

        [Token(Token = "0x40135C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003CrequestIndex_003E5__2;

        [Token(Token = "0x40135C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<CustomizationOffer[]> _003C_003Eu__1;

        [Token(Token = "0x6016CDE")]
        [Address(RVA = "0x16DC6F0", Offset = "0x16DB0F0", VA = "0x1816DC6F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CDE token=0x6016CDE RVA=0x16DC6F0");
        }

        [Token(Token = "0x6016CDF")]
        [Address(RVA = "0x16DD1B0", Offset = "0x16DBBB0", VA = "0x1816DD1B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CDF token=0x6016CDF RVA=0x16DD1B0");
        }
    }

    [Token(Token = "0x4013569")]
    private const string SIDE_TOGGLES_STATE_KEY = "Customization/SideToggles";

    [Token(Token = "0x401356A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private PlayerModelView _playerModelView;

    [Token(Token = "0x401356B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RectTransform _upperBodyList;

    [Token(Token = "0x401356C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _lowerBodyList;

    [Token(Token = "0x401356D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ClothingItem _clothingItemTemplate;

    [Token(Token = "0x401356E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private XCoordRotation _rotator;

    [Token(Token = "0x401356F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private DragTrigger _dragTrigger;

    [Token(Token = "0x4013570")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TextMeshProUGUI _sideTitle;

    [Token(Token = "0x4013571")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private HoverTrigger _previewHoverArea;

    [Token(Token = "0x4013572")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private ServicesListView _servicesListView;

    [Token(Token = "0x4013573")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUiButtonNewStyle _visitStoreButton;

    [Token(Token = "0x4013574")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DropDownBox _filterOffersDropdown;

    [Token(Token = "0x4013575")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private List<TacticalClothingSideToggle> _sideToggles;

    [Token(Token = "0x4013576")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private readonly Dictionary<EBodyModelPart, ClothingItem> _currentPreview;

    [Token(Token = "0x4013577")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private readonly Dictionary<EBodyModelPart, ClothingItem> _currentEquipped;

    [Token(Token = "0x4013578")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private readonly Dictionary<EBodyModelPart, ClothingItem.FullOffer[]> _bodyParts;

    [Token(Token = "0x4013579")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private Trader _trader;

    [Token(Token = "0x401357A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private Profile _profile;

    [Token(Token = "0x401357B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private InventoryController _inventoryController;

    [Token(Token = "0x401357C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private QuestBook _quests;

    [Token(Token = "0x401357D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private AchievementsBook _achievements;

    [Token(Token = "0x401357E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private Stash _userStashGrid;

    [Token(Token = "0x401357F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private readonly List<Item> _stashItems;

    [Token(Token = "0x4013580")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private List<ClothingItem> _views;

    [Token(Token = "0x4013581")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private DependencyGraph<Diz.Resources.IEasyBundle>.Token _bundles;

    [Token(Token = "0x4013582")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private CustomizationSolver _solver;

    [Token(Token = "0x4013583")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private CustomizationSuite _currentUpperBodySuite;

    [Token(Token = "0x4013584")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private CustomizationSuite _currentLowerBodySuite;

    [Token(Token = "0x4013585")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private ItemUiContext _context;

    [Token(Token = "0x4013586")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private bool _isOverPlayerModel;

    [Token(Token = "0x4013587")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x154")]
    private int _currentEnterIndex;

    [Token(Token = "0x4013588")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private bool _fullyEquipped;

    [Token(Token = "0x4013589")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private Profile _emptyProfile;

    [Token(Token = "0x401358A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private Profile _fullProfile;

    [Token(Token = "0x401358B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private Task _showPreviewTask;

    [Token(Token = "0x401358C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private DialogWindowContext _clothingWindowContext;

    [Token(Token = "0x401358D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private HashSet<EPlayerSide> _sideFilter;

    [Token(Token = "0x401358E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private readonly HashSet<string> _pendingPurchases;

    [Token(Token = "0x17003A12")]
    private Profile CurrentProfile
    {
        [Token(Token = "0x6016C8F")]
        [Address(RVA = "0x16D2D90", Offset = "0x16D1790", VA = "0x1816D2D90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C8F token=0x6016C8F RVA=0x16D2D90"); }
    }

    [Token(Token = "0x17003A13")]
    private Task ShowPreviewTask
    {
        [Token(Token = "0x6016C90")]
        [Address(RVA = "0x16D2DB0", Offset = "0x16D17B0", VA = "0x1816D2DB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C90 token=0x6016C90 RVA=0x16D2DB0"); }
    }

    [Token(Token = "0x6016C91")]
    [Address(RVA = "0x16D2E10", Offset = "0x16D1810", VA = "0x1816D2E10", Slot = "20")]
    public override void Show(
        Trader trader,
        Profile profile,
        InventoryController inventoryController,
        OfflineHealthController healthController,
        QuestBook quests,
        AchievementsBook achievements,
        ItemUiContext context,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C91 token=0x6016C91 RVA=0x16D2E10");
    }

    [Token(Token = "0x6016C92")]
    [Address(RVA = "0x16D38D0", Offset = "0x16D22D0", VA = "0x1816D38D0")]
    private void AvailableCustomizationsChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C92 token=0x6016C92 RVA=0x16D38D0");
    }

    [Token(Token = "0x6016C93")]
    [Address(RVA = "0x16D38F0", Offset = "0x16D22F0", VA = "0x1816D38F0")]
    private void SetupDropdownFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C93 token=0x6016C93 RVA=0x16D38F0");
    }

    [Token(Token = "0x6016C94")]
    [Address(RVA = "0x16D3B60", Offset = "0x16D2560", VA = "0x1816D3B60")]
    private void SetupPlayerSideToggles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C94 token=0x6016C94 RVA=0x16D3B60");
    }

    [Token(Token = "0x6016C95")]
    [Address(RVA = "0x16D3E30", Offset = "0x16D2830", VA = "0x1816D3E30")]
    private void SaveTogglesState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C95 token=0x6016C95 RVA=0x16D3E30");
    }

    [Token(Token = "0x6016C96")]
    [Address(RVA = "0x16D4000", Offset = "0x16D2A00", VA = "0x1816D4000")]
    private bool IsToggleActiveOnShow(EPlayerSide toggleSide, EPlayerSide playerSide, bool allowAllSides)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C96 token=0x6016C96 RVA=0x16D4000");
    }

    [Token(Token = "0x6016C97")]
    [Address(RVA = "0x16D4160", Offset = "0x16D2B60", VA = "0x1816D4160")]
    private void ValidateFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C97 token=0x6016C97 RVA=0x16D4160");
    }

    [Token(Token = "0x6016C98")]
    [Address(RVA = "0x16D4530", Offset = "0x16D2F30", VA = "0x1816D4530")]
    private void SetupVisitStoreButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C98 token=0x6016C98 RVA=0x16D4530");
    }

    [Token(Token = "0x6016C99")]
    [Address(RVA = "0x16D4BF0", Offset = "0x16D35F0", VA = "0x1816D4BF0")]
    private void ItemRefreshedHandler(RefreshItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C99 token=0x6016C99 RVA=0x16D4BF0");
    }

    [Token(Token = "0x6016C9A")]
    [Address(RVA = "0x16D4C00", Offset = "0x16D3600", VA = "0x1816D4C00")]
    private void ItemRemovedHandler(RemoveItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C9A token=0x6016C9A RVA=0x16D4C00");
    }

    [Token(Token = "0x6016C9B")]
    [Address(RVA = "0x16D4C00", Offset = "0x16D3600", VA = "0x1816D4C00")]
    private void ItemAddedHandler(AddItemEventArgs obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C9B token=0x6016C9B RVA=0x16D4C00");
    }

    [Token(Token = "0x6016C9C")]
    [Address(RVA = "0x16D4C30", Offset = "0x16D3630", VA = "0x1816D4C30")]
    private void UpdateStashItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C9C token=0x6016C9C RVA=0x16D4C30");
    }

    [Token(Token = "0x6016C9D")]
    [Address(RVA = "0x16D4CD0", Offset = "0x16D36D0", VA = "0x1816D4CD0", Slot = "19")]
    public override bool CheckAvailable(Trader trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C9D token=0x6016C9D RVA=0x16D4CD0");
    }

    [Token(Token = "0x6016C9E")]
    [Address(RVA = "0x16D4D00", Offset = "0x16D3700", VA = "0x1816D4D00")]
    private void ShowPreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C9E token=0x6016C9E RVA=0x16D4D00");
    }

    [Token(Token = "0x6016C9F")]
    [Address(RVA = "0x16D5000", Offset = "0x16D3A00", VA = "0x1816D5000")]
    [AsyncStateMachine(typeof(_003CShowOffers_003Ed__56))]
    private Task ShowOffers(Trader trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C9F token=0x6016C9F RVA=0x16D5000");
    }

    [Token(Token = "0x6016CA0")]
    [Address(RVA = "0x16D5210", Offset = "0x16D3C10", VA = "0x1816D5210")]
    [AsyncStateMachine(typeof(_003CGetOffers_003Ed__57))]
    private Task<CustomizationOffer[]> GetOffers(Trader trader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CA0 token=0x6016CA0 RVA=0x16D5210");
    }

    [Token(Token = "0x6016CA1")]
    [Address(RVA = "0x16D53F0", Offset = "0x16D3DF0", VA = "0x1816D53F0")]
    private void LoadBundles(IEnumerable<string> clothing, int requestIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CA1 token=0x6016CA1 RVA=0x16D53F0");
    }

    [Token(Token = "0x6016CA2")]
    [Address(RVA = "0x16D5710", Offset = "0x16D4110", VA = "0x1816D5710")]
    private void InitClothBundle(ClothingItem.FullOffer offer, ClothingItem bodyPartView, EBodyModelPart bodyPart, string bundlePath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CA2 token=0x6016CA2 RVA=0x16D5710");
    }

    [Token(Token = "0x6016CA3")]
    [Address(RVA = "0x16D5B20", Offset = "0x16D4520", VA = "0x1816D5B20")]
    private ClothingItem.EClothingItemState GetState(ClothingItem clothingItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CA3 token=0x6016CA3 RVA=0x16D5B20");
    }

    [Token(Token = "0x6016CA4")]
    [Address(RVA = "0x16D5D60", Offset = "0x16D4760", VA = "0x1816D5D60")]
    private bool GetPreviewState(ClothingItem clothingItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CA4 token=0x6016CA4 RVA=0x16D5D60");
    }

    [Token(Token = "0x6016CA5")]
    [Address(RVA = "0x16D6090", Offset = "0x16D4A90", VA = "0x1816D6090")]
    [AsyncStateMachine(typeof(_003COnEquip_003Ed__62))]
    private Task OnEquip(EBodyModelPart bodyPart, ClothingItem clothing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CA5 token=0x6016CA5 RVA=0x16D6090");
    }

    [Token(Token = "0x6016CA6")]
    [Address(RVA = "0x16D62C0", Offset = "0x16D4CC0", VA = "0x1816D62C0")]
    private void BuyOffer(ClothingItem clothing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CA6 token=0x6016CA6 RVA=0x16D62C0");
    }

    [Token(Token = "0x6016CA7")]
    [Address(RVA = "0x16D6B30", Offset = "0x16D5530", VA = "0x1816D6B30")]
    private bool IsPurchasePending(ClothingItem clothing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CA7 token=0x6016CA7 RVA=0x16D6B30");
    }

    [Token(Token = "0x6016CA8")]
    [Address(RVA = "0x16D6BB0", Offset = "0x16D55B0", VA = "0x1816D6BB0")]
    private void UpdateViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CA8 token=0x6016CA8 RVA=0x16D6BB0");
    }

    [Token(Token = "0x6016CA9")]
    [Address(RVA = "0x16D6DC0", Offset = "0x16D57C0", VA = "0x1816D6DC0")]
    private void UpdateView(ClothingItem view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CA9 token=0x6016CA9 RVA=0x16D6DC0");
    }

    [Token(Token = "0x6016CAA")]
    [Address(RVA = "0x16D6E70", Offset = "0x16D5870", VA = "0x1816D6E70")]
    private bool RequirementsSatisfied(ClothingItem.FullOffer offer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CAA token=0x6016CAA RVA=0x16D6E70");
    }

    [Token(Token = "0x6016CAB")]
    [Address(RVA = "0x16D7690", Offset = "0x16D6090", VA = "0x1816D7690")]
    [AsyncStateMachine(typeof(_003CEquipItem_003Ed__68))]
    private Task EquipItem(EBodyModelPart bodyPart, ClothingItem clothing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CAB token=0x6016CAB RVA=0x16D7690");
    }

    [Token(Token = "0x6016CAC")]
    [Address(RVA = "0x16D78B0", Offset = "0x16D62B0", VA = "0x1816D78B0")]
    private bool TryDeselectOldView(
        IReadOnlyDictionary<EBodyModelPart, ClothingItem> views,
        EBodyModelPart bodyPart,
        ClothingItem newClothingItem
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CAC token=0x6016CAC RVA=0x16D78B0");
    }

    [Token(Token = "0x6016CAD")]
    [Address(RVA = "0x16D8080", Offset = "0x16D6A80", VA = "0x1816D8080")]
    [AsyncStateMachine(typeof(_003COnTestFit_003Ed__70))]
    private void OnTestFit(EBodyModelPart bodyPart, ClothingItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CAD token=0x6016CAD RVA=0x16D8080");
    }

    [Token(Token = "0x6016CAE")]
    [Address(RVA = "0x16D82C0", Offset = "0x16D6CC0", VA = "0x1816D82C0")]
    private void PlayEquipSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CAE token=0x6016CAE RVA=0x16D82C0");
    }

    [Token(Token = "0x6016CAF")]
    [Address(RVA = "0x16D8340", Offset = "0x16D6D40", VA = "0x1816D8340")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CAF token=0x6016CAF RVA=0x16D8340");
    }

    [Token(Token = "0x6016CB0")]
    [Address(RVA = "0x16D83E0", Offset = "0x16D6DE0", VA = "0x1816D83E0")]
    private void UpdateCustomization(EBodyModelPart bodyPart, string customizationId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CB0 token=0x6016CB0 RVA=0x16D83E0");
    }

    [Token(Token = "0x6016CB1")]
    [Address(RVA = "0x16D8590", Offset = "0x16D6F90", VA = "0x1816D8590")]
    private void UpdatePreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CB1 token=0x6016CB1 RVA=0x16D8590");
    }

    [Token(Token = "0x6016CB2")]
    [Address(RVA = "0x16D85D0", Offset = "0x16D6FD0", VA = "0x1816D85D0")]
    private void OnDrag(PointerEventData pointerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CB2 token=0x6016CB2 RVA=0x16D85D0");
    }

    [Token(Token = "0x6016CB3")]
    [Address(RVA = "0x16D8690", Offset = "0x16D7090", VA = "0x1816D8690")]
    private void SendEquippedItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CB3 token=0x6016CB3 RVA=0x16D8690");
    }

    [Token(Token = "0x6016CB4")]
    [Address(RVA = "0x16D8A60", Offset = "0x16D7460", VA = "0x1816D8A60", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CB4 token=0x6016CB4 RVA=0x16D8A60");
    }

    [Token(Token = "0x6016CB5")]
    [Address(RVA = "0x16D8E10", Offset = "0x16D7810", VA = "0x1816D8E10")]
    public TacticalClothingView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CB5 token=0x6016CB5 RVA=0x16D8E10");
    }

    [Token(Token = "0x6016CB6")]
    [Address(RVA = "0x16D9270", Offset = "0x16D7C70", VA = "0x1816D9270")]
    [CompilerGenerated]
    private void _003CShow_003Eb__42_0(PointerEventData _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CB6 token=0x6016CB6 RVA=0x16D9270");
    }

    [Token(Token = "0x6016CB7")]
    [Address(RVA = "0x16D9280", Offset = "0x16D7C80", VA = "0x1816D9280")]
    [CompilerGenerated]
    private void _003CShow_003Eb__42_1(PointerEventData _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CB7 token=0x6016CB7 RVA=0x16D9280");
    }

    [Token(Token = "0x6016CB8")]
    [Address(RVA = "0x16D9290", Offset = "0x16D7C90", VA = "0x1816D9290")]
    [CompilerGenerated]
    private void _003CSetupDropdownFilter_003Eb__44_0(int _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CB8 token=0x6016CB8 RVA=0x16D9290");
    }

    [Token(Token = "0x6016CB9")]
    [Address(RVA = "0x16D92A0", Offset = "0x16D7CA0", VA = "0x1816D92A0")]
    [CompilerGenerated]
    internal static void _003CIsToggleActiveOnShow_003Eg__IntToSides_007C47_0(int value, out bool bear, out bool usec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016CB9 token=0x6016CB9 RVA=0x16D92A0");
    }
}
