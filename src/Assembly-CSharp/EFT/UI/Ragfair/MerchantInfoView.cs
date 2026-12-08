// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004045")]
public sealed class MerchantInfoView : UIElement
{
    [Token(Token = "0x2004046")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x4014DD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public RagFair ragfair;

        [Token(Token = "0x4014DD7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MerchantInfoView _003C_003E4__this;

        [Token(Token = "0x6018811")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018811 token=0x6018811 RVA=0x6C2000");
        }

        [Token(Token = "0x6018812")]
        [Address(RVA = "0x193DBB0", Offset = "0x193C5B0", VA = "0x18193DBB0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018812 token=0x6018812 RVA=0x193DBB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004047")]
    [CompilerGenerated]
    private struct _003CUpdateAvatar_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x4014DD8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014DD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014DDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MerchantInfoView _003C_003E4__this;

        [Token(Token = "0x4014DDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string path;

        [Token(Token = "0x4014DDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4014DDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Sprite> _003C_003Eu__1;

        [Token(Token = "0x6018813")]
        [Address(RVA = "0x193DC50", Offset = "0x193C650", VA = "0x18193DC50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018813 token=0x6018813 RVA=0x193DC50");
        }

        [Token(Token = "0x6018814")]
        [Address(RVA = "0x193E1A0", Offset = "0x193CBA0", VA = "0x18193E1A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018814 token=0x6018814 RVA=0x193E1A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004048")]
    [CompilerGenerated]
    private struct _003CUpdateAvatar_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x4014DDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014DDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014DE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Profile.TraderInfo traderInfo;

        [Token(Token = "0x4014DE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MerchantInfoView _003C_003E4__this;

        [Token(Token = "0x4014DE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6018815")]
        [Address(RVA = "0x193E200", Offset = "0x193CC00", VA = "0x18193E200", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018815 token=0x6018815 RVA=0x193E200");
        }

        [Token(Token = "0x6018816")]
        [Address(RVA = "0x193E4C0", Offset = "0x193CEC0", VA = "0x18193E4C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018816 token=0x6018816 RVA=0x193E4C0");
        }
    }

    [Token(Token = "0x4014DCB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Image _avatar;

    [Token(Token = "0x4014DCC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x4014DCD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Sprite _defaultAvatar;

    [Token(Token = "0x4014DCE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ChatSpecialIcon _specialIcon;

    [Token(Token = "0x4014DCF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private RankPanel _rankPanel;

    [Token(Token = "0x4014DD0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _reputationIcon;

    [Token(Token = "0x4014DD1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _standingIcon;

    [Token(Token = "0x4014DD2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TextMeshProUGUI _merchantName;

    [Token(Token = "0x4014DD3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI _merchantReputation;

    [Token(Token = "0x4014DD4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _positiveReputation;

    [Token(Token = "0x4014DD5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _negativeReputation;

    [Token(Token = "0x17003D38")]
    private Color32 DefaultTextColor
    {
        [Token(Token = "0x6018807")]
        [Address(RVA = "0x193CA50", Offset = "0x193B450", VA = "0x18193CA50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018807 token=0x6018807 RVA=0x193CA50"); }
    }

    [Token(Token = "0x17003D39")]
    private Color32 NegativeTextColor
    {
        [Token(Token = "0x6018808")]
        [Address(RVA = "0x193CA60", Offset = "0x193B460", VA = "0x18193CA60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018808 token=0x6018808 RVA=0x193CA60"); }
    }

    [Token(Token = "0x6018809")]
    [Address(RVA = "0x193CA70", Offset = "0x193B470", VA = "0x18193CA70")]
    public void Show(RagFair ragfair, Offer.Merchant merchant, bool isMyOffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018809 token=0x6018809 RVA=0x193CA70");
    }

    [Token(Token = "0x601880A")]
    [Address(RVA = "0x193CFC0", Offset = "0x193B9C0", VA = "0x18193CFC0")]
    private void SetRating(float rating, bool isRatingGrowing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601880A token=0x601880A RVA=0x193CFC0");
    }

    [Token(Token = "0x601880B")]
    [Address(RVA = "0x193D190", Offset = "0x193BB90", VA = "0x18193D190")]
    public void Show([CanBeNull] Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601880B token=0x601880B RVA=0x193D190");
    }

    [Token(Token = "0x601880C")]
    [Address(RVA = "0x193D550", Offset = "0x193BF50", VA = "0x18193D550")]
    [AsyncStateMachine(typeof(_003CUpdateAvatar_003Ed__18))]
    private Task UpdateAvatar(string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601880C token=0x601880C RVA=0x193D550");
    }

    [Token(Token = "0x601880D")]
    [Address(RVA = "0x193D760", Offset = "0x193C160", VA = "0x18193D760")]
    [AsyncStateMachine(typeof(_003CUpdateAvatar_003Ed__19))]
    private Task UpdateAvatar(Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601880D token=0x601880D RVA=0x193D760");
    }

    [Token(Token = "0x601880E")]
    [Address(RVA = "0x193D960", Offset = "0x193C360", VA = "0x18193D960")]
    private void SetAvatarLoaderVisibility(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601880E token=0x601880E RVA=0x193D960");
    }

    [Token(Token = "0x601880F")]
    [Address(RVA = "0x17F4470", Offset = "0x17F2E70", VA = "0x1817F4470")]
    public void SetExpandedStatus(bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601880F token=0x601880F RVA=0x17F4470");
    }

    [Token(Token = "0x6018810")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MerchantInfoView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018810 token=0x6018810 RVA=0xBD6320");
    }
}
