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
using EFT.UI.Tutorial;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E89")]
public sealed class MatchmakerBannersPanel : UIElement
{
    [Token(Token = "0x2003E8A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x401439F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BannerPageToggle bannerToggle;

        [Token(Token = "0x40143A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MatchmakerBannersPanel _003C_003E4__this;

        [Token(Token = "0x40143A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BannerWithToggle currentBanner;

        [Token(Token = "0x6017CD5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CD5 token=0x6017CD5 RVA=0x6C2000");
        }

        [Token(Token = "0x6017CD6")]
        [Address(RVA = "0x1823620", Offset = "0x1822020", VA = "0x181823620")]
        internal void _003CCreateBanner_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CD6 token=0x6017CD6 RVA=0x1823620");
        }

        [Token(Token = "0x6017CD7")]
        [Address(RVA = "0x18237A0", Offset = "0x18221A0", VA = "0x1818237A0")]
        internal void _003CCreateBanner_003Eg__BannerToggleClickHandler_007C1(bool visible)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CD7 token=0x6017CD7 RVA=0x18237A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E8B")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x40143A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40143A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40143A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerBannersPanel _003C_003E4__this;

        [Token(Token = "0x40143A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LocationSettings.Location location;

        [Token(Token = "0x40143A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ProfileStats stats;

        [Token(Token = "0x40143A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ESideType side;

        [Token(Token = "0x40143A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public IImageLoader textureLoader;

        [Token(Token = "0x40143A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private CancellationToken _003Ctoken_003E5__2;

        [Token(Token = "0x40143AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private LocationSettings.Location.LocationBanner[] _003C_003E7__wrap2;

        [Token(Token = "0x40143AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private int _003C_003E7__wrap3;

        [Token(Token = "0x40143AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017CD8")]
        [Address(RVA = "0x18238E0", Offset = "0x18222E0", VA = "0x1818238E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CD8 token=0x6017CD8 RVA=0x18238E0");
        }

        [Token(Token = "0x6017CD9")]
        [Address(RVA = "0x18241B0", Offset = "0x1822BB0", VA = "0x1818241B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CD9 token=0x6017CD9 RVA=0x18241B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E8C")]
    [CompilerGenerated]
    private struct _003CTryCreateBanner_003Ed__22 : IAsyncStateMachine
    {
        [Token(Token = "0x40143AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40143AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40143AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken token;

        [Token(Token = "0x40143B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LocationSettings.Location.LocationBanner banner;

        [Token(Token = "0x40143B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IImageLoader textureLoader;

        [Token(Token = "0x40143B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public MatchmakerBannersPanel _003C_003E4__this;

        [Token(Token = "0x40143B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Sprite> _003C_003Eu__1;

        [Token(Token = "0x6017CDA")]
        [Address(RVA = "0x1824210", Offset = "0x1822C10", VA = "0x181824210", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CDA token=0x6017CDA RVA=0x1824210");
        }

        [Token(Token = "0x6017CDB")]
        [Address(RVA = "0x1824650", Offset = "0x1823050", VA = "0x181824650", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CDB token=0x6017CDB RVA=0x1824650");
        }
    }

    [Token(Token = "0x401438D")]
    private const float BANNER_SWITCH_TIME = 10f;

    [Token(Token = "0x401438E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public KeyBannerGenerator KeyBannerGenerator;

    [Token(Token = "0x401438F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ToggleGroup _toggleGroup;

    [Token(Token = "0x4014390")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private MatchmakerBanner _bannerImageTemplate;

    [Token(Token = "0x4014391")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private BannerPageToggle _bannerPageTemplate;

    [Token(Token = "0x4014392")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Sprite _savageSprite;

    [Token(Token = "0x4014393")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private CustomTextMeshProUGUI _bannerHeader;

    [Token(Token = "0x4014394")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CustomTextMeshProUGUI _bannerDescription;

    [Token(Token = "0x4014395")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private RectTransform _bannerPagesPlaceholder;

    [Token(Token = "0x4014396")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private RectTransform _bannerImagesPlaceholder;

    [Token(Token = "0x4014397")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private readonly List<BannerWithToggle> _locationBanners;

    [Token(Token = "0x4014398")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private readonly Queue<MatchmakerBanner> _bannerPool;

    [Token(Token = "0x4014399")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private readonly Queue<BannerPageToggle> _togglePool;

    [Token(Token = "0x401439A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private KeyBindingBannerView _keyBindingView;

    [Token(Token = "0x401439B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private bool _stopSwitch;

    [Token(Token = "0x401439C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private double _time;

    [Token(Token = "0x401439D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private int _currentSelectedBanner;

    [Token(Token = "0x401439E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xEC")]
    private bool _skipFirstDone;

    [Token(Token = "0x17003C0F")]
    private int NextIndex
    {
        [Token(Token = "0x6017CC6")]
        [Address(RVA = "0x1821050", Offset = "0x181FA50", VA = "0x181821050")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CC6 token=0x6017CC6 RVA=0x1821050"); }
    }

    [Token(Token = "0x6017CC7")]
    [Address(RVA = "0x18210B0", Offset = "0x181FAB0", VA = "0x1818210B0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CC7 token=0x6017CC7 RVA=0x18210B0");
    }

    [Token(Token = "0x6017CC8")]
    [Address(RVA = "0x1821210", Offset = "0x181FC10", VA = "0x181821210")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__21))]
    public Task Show(LocationSettings.Location location, ESideType side, ProfileStats stats, IImageLoader textureLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CC8 token=0x6017CC8 RVA=0x1821210");
    }

    [Token(Token = "0x6017CC9")]
    [Address(RVA = "0x18214E0", Offset = "0x181FEE0", VA = "0x1818214E0")]
    [AsyncStateMachine(typeof(_003CTryCreateBanner_003Ed__22))]
    private Task TryCreateBanner(LocationSettings.Location.LocationBanner banner, IImageLoader textureLoader, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CC9 token=0x6017CC9 RVA=0x18214E0");
    }

    [Token(Token = "0x6017CCA")]
    [Address(RVA = "0x18217B0", Offset = "0x18201B0", VA = "0x1818217B0")]
    private BannerWithToggle CreateBanner(string bannerName, string description, Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CCA token=0x6017CCA RVA=0x18217B0");
    }

    [Token(Token = "0x6017CCB")]
    [Address(RVA = "0x18221B0", Offset = "0x1820BB0", VA = "0x1818221B0")]
    private void SelectBanner(BannerWithToggle bannerWithToggle, bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CCB token=0x6017CCB RVA=0x18221B0");
    }

    [Token(Token = "0x6017CCC")]
    [Address(RVA = "0x1822650", Offset = "0x1821050", VA = "0x181822650")]
    private MatchmakerBanner GetBanner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CCC token=0x6017CCC RVA=0x1822650");
    }

    [Token(Token = "0x6017CCD")]
    [Address(RVA = "0x1822710", Offset = "0x1821110", VA = "0x181822710")]
    private BannerPageToggle GetToggle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CCD token=0x6017CCD RVA=0x1822710");
    }

    [Token(Token = "0x6017CCE")]
    [Address(RVA = "0x18227E0", Offset = "0x18211E0", VA = "0x1818227E0")]
    private void ReturnAllToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CCE token=0x6017CCE RVA=0x18227E0");
    }

    [Token(Token = "0x6017CCF")]
    [Address(RVA = "0x18229A0", Offset = "0x18213A0", VA = "0x1818229A0")]
    private void ReturnToPool(BannerWithToggle bannerWithToggle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CCF token=0x6017CCF RVA=0x18229A0");
    }

    [Token(Token = "0x6017CD0")]
    [Address(RVA = "0x1822D30", Offset = "0x1821730", VA = "0x181822D30")]
    private void AddKeyBindingBanner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CD0 token=0x6017CD0 RVA=0x1822D30");
    }

    [Token(Token = "0x6017CD1")]
    [Address(RVA = "0x18230A0", Offset = "0x1821AA0", VA = "0x1818230A0")]
    private void AddSavageBanner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CD1 token=0x6017CD1 RVA=0x18230A0");
    }

    [Token(Token = "0x6017CD2")]
    [Address(RVA = "0x1823140", Offset = "0x1821B40", VA = "0x181823140")]
    private void DetachKeyBindingView(MatchmakerBanner banner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CD2 token=0x6017CD2 RVA=0x1823140");
    }

    [Token(Token = "0x6017CD3")]
    [Address(RVA = "0x18232D0", Offset = "0x1821CD0", VA = "0x1818232D0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CD3 token=0x6017CD3 RVA=0x18232D0");
    }

    [Token(Token = "0x6017CD4")]
    [Address(RVA = "0x1823410", Offset = "0x1821E10", VA = "0x181823410")]
    public MatchmakerBannersPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CD4 token=0x6017CD4 RVA=0x1823410");
    }
}
