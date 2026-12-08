// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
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

[Token(Token = "0x20037B4")]
public sealed class SeasonalPersonalPerksState : EftScreenState
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037B5")]
    [CompilerGenerated]
    private struct _003CShowState_003Ed__28 : IAsyncStateMachine
    {
        [Token(Token = "0x4011ECE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011ECF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011ED0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonalPersonalPerksState _003C_003E4__this;

        [Token(Token = "0x4011ED1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60155E7")]
        [Address(RVA = "0x14C2710", Offset = "0x14C1110", VA = "0x1814C2710", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155E7 token=0x60155E7 RVA=0x14C2710");
        }

        [Token(Token = "0x60155E8")]
        [Address(RVA = "0x14C2F50", Offset = "0x14C1950", VA = "0x1814C2F50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155E8 token=0x60155E8 RVA=0x14C2F50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037B6")]
    [CompilerGenerated]
    private struct _003CTryConfirmSelectionAsync_003Ed__29 : IAsyncStateMachine
    {
        [Token(Token = "0x4011ED2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011ED3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4011ED4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonalPersonalPerksState _003C_003E4__this;

        [Token(Token = "0x4011ED5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x60155E9")]
        [Address(RVA = "0x14C2FB0", Offset = "0x14C19B0", VA = "0x1814C2FB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155E9 token=0x60155E9 RVA=0x14C2FB0");
        }

        [Token(Token = "0x60155EA")]
        [Address(RVA = "0x14C3480", Offset = "0x14C1E80", VA = "0x1814C3480", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155EA token=0x60155EA RVA=0x14C3480");
        }
    }

    [Token(Token = "0x4011EB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Color GoodColor;

    [Token(Token = "0x4011EB8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly Color BadColor;

    [Token(Token = "0x4011EB9")]
    private const string PERSONAL_SCREEN_TITLE = "Perks/Season/Personal/Title";

    [Token(Token = "0x4011EBA")]
    private const string PERSONAL_SCREEN_DESCRIPTION = "Perks/Season/Personal/Description";

    [Token(Token = "0x4011EBB")]
    private const string PERSONAL_SCREEN_WARNING = "Perks/Season/Personal/Warning";

    [Token(Token = "0x4011EBC")]
    private const string PERSONAL_CONFIRM_TITLE = "Perks/Season/Personal/Confirm/Title";

    [Token(Token = "0x4011EBD")]
    private const string PERSONAL_CONFIRM_DESCRIPTION = "Perks/Season/Personal/Confirm/Description";

    [Token(Token = "0x4011EBE")]
    private const string PERSONAL_RESET_BUTTON = "Perks/Season/Personal/Reset";

    [Token(Token = "0x4011EBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TextMeshProUGUI _title;

    [Token(Token = "0x4011EC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextMeshProUGUI _description;

    [Token(Token = "0x4011EC1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TextMeshProUGUI _points;

    [Token(Token = "0x4011EC2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DefaultUIButton _resetButton;

    [Token(Token = "0x4011EC3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private SeasonalPersonalPerkView _perkTemplate;

    [Token(Token = "0x4011EC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Transform _negativePerksContainer;

    [Token(Token = "0x4011EC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Transform _positivePerksContainer;

    [NonSerialized]
    [Token(Token = "0x4011EC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private readonly List<PersonalPerk> _selectedPerks;

    [NonSerialized]
    [Token(Token = "0x4011EC7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private IEnumerable<PersonalPerk> _allPerks;

    [NonSerialized]
    [Token(Token = "0x4011EC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private readonly Dictionary<SeasonalPerkData, SeasonalPersonalPerkView> _perkViewIndex;

    [NonSerialized]
    [Token(Token = "0x4011EC9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private UiElementPool<SeasonalPersonalPerkView> _positivePerkViews;

    [NonSerialized]
    [Token(Token = "0x4011ECA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private UiElementPool<SeasonalPersonalPerkView> _negativePerkViews;

    [NonSerialized]
    [Token(Token = "0x4011ECB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private IImageLoader _imageLoader;

    [NonSerialized]
    [Token(Token = "0x4011ECC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private CreateProfileOperation.PreliminaryProfileData _profileData;

    [NonSerialized]
    [Token(Token = "0x4011ECD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private int _pointsBalance;

    [Token(Token = "0x170037CA")]
    public override bool ShowNextButtonWhenNotReady
    {
        [Token(Token = "0x60155D5")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "21")]
        get
        {
            // Reimplemented token=0x060155D5 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170037CB")]
    public override string NextButtonDisabledTooltip
    {
        [Token(Token = "0x60155D6")]
        [Address(RVA = "0x14C0EA0", Offset = "0x14BF8A0", VA = "0x1814C0EA0", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155D6 token=0x60155D6 RVA=0x14C0EA0"); }
    }

    [Token(Token = "0x60155D7")]
    [Address(RVA = "0x14C0F10", Offset = "0x14BF910", VA = "0x1814C0F10")]
    public void Init(IImageLoader imageLoader, CreateProfileOperation.PreliminaryProfileData profileData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155D7 token=0x60155D7 RVA=0x14C0F10");
    }

    [Token(Token = "0x60155D8")]
    [Address(RVA = "0x14C1110", Offset = "0x14BFB10", VA = "0x1814C1110", Slot = "26")]
    [AsyncStateMachine(typeof(_003CShowState_003Ed__28))]
    public override Task ShowState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155D8 token=0x60155D8 RVA=0x14C1110");
    }

    [Token(Token = "0x60155D9")]
    [Address(RVA = "0x14C12C0", Offset = "0x14BFCC0", VA = "0x1814C12C0")]
    [AsyncStateMachine(typeof(_003CTryConfirmSelectionAsync_003Ed__29))]
    public Task<bool> TryConfirmSelectionAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155D9 token=0x60155D9 RVA=0x14C12C0");
    }

    [Token(Token = "0x60155DA")]
    [Address(RVA = "0x14C1440", Offset = "0x14BFE40", VA = "0x1814C1440")]
    private void RestoreProfileSelection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155DA token=0x60155DA RVA=0x14C1440");
    }

    [Token(Token = "0x60155DB")]
    [Address(RVA = "0x14C1710", Offset = "0x14C0110", VA = "0x1814C1710")]
    private void RefreshStaticTexts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155DB token=0x60155DB RVA=0x14C1710");
    }

    [Token(Token = "0x60155DC")]
    [Address(RVA = "0x14C18A0", Offset = "0x14C02A0", VA = "0x1814C18A0")]
    public void ApplyToProfileData(CreateProfileOperation.PreliminaryProfileData profileData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155DC token=0x60155DC RVA=0x14C18A0");
    }

    [Token(Token = "0x60155DD")]
    [Address(RVA = "0x14C18D0", Offset = "0x14C02D0", VA = "0x1814C18D0")]
    private void RebuildSelectionState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155DD token=0x60155DD RVA=0x14C18D0");
    }

    [Token(Token = "0x60155DE")]
    [Address(RVA = "0x14C1A00", Offset = "0x14C0400", VA = "0x1814C1A00")]
    private void RecalculatePoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155DE token=0x60155DE RVA=0x14C1A00");
    }

    [Token(Token = "0x60155DF")]
    [Address(RVA = "0x14C1E00", Offset = "0x14C0800", VA = "0x1814C1E00")]
    private void RefreshViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155DF token=0x60155DF RVA=0x14C1E00");
    }

    [Token(Token = "0x60155E0")]
    [Address(RVA = "0x14C1FF0", Offset = "0x14C09F0", VA = "0x1814C1FF0")]
    private void TogglePerkSelection(PersonalPerk perk)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155E0 token=0x60155E0 RVA=0x14C1FF0");
    }

    [Token(Token = "0x60155E1")]
    [Address(RVA = "0x14C20A0", Offset = "0x14C0AA0", VA = "0x1814C20A0")]
    private void ResetSelection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155E1 token=0x60155E1 RVA=0x14C20A0");
    }

    [Token(Token = "0x60155E2")]
    [Address(RVA = "0x14C2150", Offset = "0x14C0B50", VA = "0x1814C2150")]
    private void ShowPerk(PersonalPerk perk)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155E2 token=0x60155E2 RVA=0x14C2150");
    }

    [Token(Token = "0x60155E3")]
    [Address(RVA = "0x14C2380", Offset = "0x14C0D80", VA = "0x1814C2380", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155E3 token=0x60155E3 RVA=0x14C2380");
    }

    [Token(Token = "0x60155E4")]
    [Address(RVA = "0x14C2460", Offset = "0x14C0E60", VA = "0x1814C2460")]
    public SeasonalPersonalPerksState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155E4 token=0x60155E4 RVA=0x14C2460");
    }

    [Token(Token = "0x60155E5")]
    [Address(RVA = "0x14C25E0", Offset = "0x14C0FE0", VA = "0x1814C25E0")]
    static SeasonalPersonalPerksState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155E5 token=0x60155E5 RVA=0x14C25E0");
    }

    [Token(Token = "0x60155E6")]
    [Address(RVA = "0x14BC6B0", Offset = "0x14BB0B0", VA = "0x1814BC6B0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155E6 token=0x60155E6 RVA=0x14BC6B0");
    }
}
