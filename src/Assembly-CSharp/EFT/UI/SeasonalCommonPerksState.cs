// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.SeasonalPerks;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20037AC")]
public sealed class SeasonalCommonPerksState : EftScreenState
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037AD")]
    [CompilerGenerated]
    private struct _003CHideState_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4011E73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011E74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011E75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonalCommonPerksState _003C_003E4__this;

        [Token(Token = "0x4011E76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60155BB")]
        [Address(RVA = "0x14BDDA0", Offset = "0x14BC7A0", VA = "0x1814BDDA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155BB token=0x60155BB RVA=0x14BDDA0");
        }

        [Token(Token = "0x60155BC")]
        [Address(RVA = "0x14BE080", Offset = "0x14BCA80", VA = "0x1814BE080", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155BC token=0x60155BC RVA=0x14BE080");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037AE")]
    [CompilerGenerated]
    private struct _003CShowState_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x4011E77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011E78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011E79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonalCommonPerksState _003C_003E4__this;

        [Token(Token = "0x4011E7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60155BD")]
        [Address(RVA = "0x14BE0E0", Offset = "0x14BCAE0", VA = "0x1814BE0E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155BD token=0x60155BD RVA=0x14BE0E0");
        }

        [Token(Token = "0x60155BE")]
        [Address(RVA = "0x14BE3F0", Offset = "0x14BCDF0", VA = "0x1814BE3F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155BE token=0x60155BE RVA=0x14BE3F0");
        }
    }

    [Token(Token = "0x4011E69")]
    private const string COMMON_SCREEN_TITLE = "Perks/Season/Common/Title";

    [Token(Token = "0x4011E6A")]
    private const string COMMON_SCREEN_DESCRIPTION = "Perks/Season/Common/Description";

    [Token(Token = "0x4011E6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TextMeshProUGUI _title;

    [Token(Token = "0x4011E6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextMeshProUGUI _description;

    [Token(Token = "0x4011E6D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private SeasonalCommonPerkView _perkTemplate;

    [Token(Token = "0x4011E6E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Transform _perksContainer;

    [Token(Token = "0x4011E6F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private StreamingVideoPlayer _videoPlayer;

    [NonSerialized]
    [Token(Token = "0x4011E70")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private readonly List<SeasonalCommonPerkView> _perkViews;

    [NonSerialized]
    [Token(Token = "0x4011E71")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private IEnumerable<CommonPerk> _commonPerks;

    [NonSerialized]
    [Token(Token = "0x4011E72")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private IImageLoader _imageLoader;

    [Token(Token = "0x60155B3")]
    [Address(RVA = "0x14BD130", Offset = "0x14BBB30", VA = "0x1814BD130")]
    public void Init(IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155B3 token=0x60155B3 RVA=0x14BD130");
    }

    [Token(Token = "0x60155B4")]
    [Address(RVA = "0x14BD440", Offset = "0x14BBE40", VA = "0x1814BD440", Slot = "26")]
    [AsyncStateMachine(typeof(_003CShowState_003Ed__11))]
    public override Task ShowState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155B4 token=0x60155B4 RVA=0x14BD440");
    }

    [Token(Token = "0x60155B5")]
    [Address(RVA = "0x14BD5F0", Offset = "0x14BBFF0", VA = "0x1814BD5F0", Slot = "27")]
    [AsyncStateMachine(typeof(_003CHideState_003Ed__12))]
    public override Task HideState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155B5 token=0x60155B5 RVA=0x14BD5F0");
    }

    [Token(Token = "0x60155B6")]
    [Address(RVA = "0x14BD7A0", Offset = "0x14BC1A0", VA = "0x1814BD7A0")]
    private void RefreshTextsAndViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155B6 token=0x60155B6 RVA=0x14BD7A0");
    }

    [Token(Token = "0x60155B7")]
    [Address(RVA = "0x14BDB50", Offset = "0x14BC550", VA = "0x1814BDB50")]
    private void EnsureViewsCount(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155B7 token=0x60155B7 RVA=0x14BDB50");
    }

    [Token(Token = "0x60155B8")]
    [Address(RVA = "0x14BDCC0", Offset = "0x14BC6C0", VA = "0x1814BDCC0")]
    public SeasonalCommonPerksState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155B8 token=0x60155B8 RVA=0x14BDCC0");
    }

    [Token(Token = "0x60155B9")]
    [Address(RVA = "0x14BC6B0", Offset = "0x14BB0B0", VA = "0x1814BC6B0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155B9 token=0x60155B9 RVA=0x14BC6B0");
    }

    [Token(Token = "0x60155BA")]
    [Address(RVA = "0x14BDD90", Offset = "0x14BC790", VA = "0x1814BDD90")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155BA token=0x60155BA RVA=0x14BDD90");
    }
}
