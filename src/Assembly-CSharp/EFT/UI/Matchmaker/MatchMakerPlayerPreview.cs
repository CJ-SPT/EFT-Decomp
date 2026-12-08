// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using JsonType;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E4E")]
public sealed class MatchMakerPlayerPreview : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x2003E4F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x40141E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MatchmakerPlayersController matchmaker;

        [Token(Token = "0x40141E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MatchMakerPlayerPreview _003C_003E4__this;

        [Token(Token = "0x6017B09")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B09 token=0x6017B09 RVA=0x6C2000");
        }

        [Token(Token = "0x6017B0A")]
        [Address(RVA = "0x17F8210", Offset = "0x17F6C10", VA = "0x1817F8210")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B0A token=0x6017B0A RVA=0x17F8210");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E50")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x40141E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40141E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40141E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerPlayersController matchmaker;

        [Token(Token = "0x40141E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MatchMakerPlayerPreview _003C_003E4__this;

        [Token(Token = "0x40141E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public RaidPlayer player;

        [Token(Token = "0x40141EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public RaidSettings raidSettings;

        [Token(Token = "0x40141EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public RaidGroupContextInteractions contextInteractions;

        [Token(Token = "0x6017B0B")]
        [Address(RVA = "0x17F82C0", Offset = "0x17F6CC0", VA = "0x1817F82C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B0B token=0x6017B0B RVA=0x17F82C0");
        }

        [Token(Token = "0x6017B0C")]
        [Address(RVA = "0x17F8C20", Offset = "0x17F7620", VA = "0x1817F8C20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B0C token=0x6017B0C RVA=0x17F8C20");
        }
    }

    [Token(Token = "0x40141D3")]
    private const int NICKNAME_SIZE = 20;

    [Token(Token = "0x40141D4")]
    private const int NICKNAME_SIZE_WITH_SCAV = 19;

    [Token(Token = "0x40141D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private PlayerModelView _playerModelView;

    [Token(Token = "0x40141D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _noVisualImage;

    [Token(Token = "0x40141D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RawImage _playerVisualImage;

    [Token(Token = "0x40141D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private PlayerNamePanel _namePanel;

    [Token(Token = "0x40141D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private ChatSpecialIcon _scavName;

    [Token(Token = "0x40141DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextMeshProUGUI _groupStatusField;

    [Token(Token = "0x40141DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private InteractionButtonsContainer _interactionButtons;

    [Token(Token = "0x40141DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private PlayerLevelPanel _levelPanel;

    [Token(Token = "0x40141DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private bool _isMainCharacter;

    [Token(Token = "0x40141DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private PlayerInfo _mainProfileInfo;

    [Token(Token = "0x40141DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private MatchmakerPlayersController _matchmaker;

    [Token(Token = "0x40141E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private RaidPlayer _player;

    [Token(Token = "0x40141E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private RaidGroupContextInteractions _contextInteractions;

    [Token(Token = "0x40141E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private string PlayerAid__BackingField;

    [Token(Token = "0x17003BDB")]
    public string PlayerAid
    {
        [Token(Token = "0x6017AFF")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017AFF nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerAid__BackingField;
        }
        [Token(Token = "0x6017B00")]
        [Address(RVA = "0x722DF0", Offset = "0x7217F0", VA = "0x180722DF0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B00 token=0x6017B00 RVA=0x722DF0"); }
    }

    [Token(Token = "0x6017B01")]
    [Address(RVA = "0x17F78A0", Offset = "0x17F62A0", VA = "0x1817F78A0")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__19))]
    public Task Show(
        MatchmakerPlayersController matchmaker,
        RaidSettings raidSettings,
        RaidPlayer player,
        RaidGroupContextInteractions contextInteractions
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B01 token=0x6017B01 RVA=0x17F78A0");
    }

    [Token(Token = "0x6017B02")]
    [Address(RVA = "0x17F7BD0", Offset = "0x17F65D0", VA = "0x1817F7BD0")]
    private void UpdateVisual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B02 token=0x6017B02 RVA=0x17F7BD0");
    }

    [Token(Token = "0x6017B03")]
    [Address(RVA = "0x17F7D60", Offset = "0x17F6760", VA = "0x1817F7D60")]
    private void MatchingTypeUpdateHandler(EMatchingType _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B03 token=0x6017B03 RVA=0x17F7D60");
    }

    [Token(Token = "0x6017B04")]
    [Address(RVA = "0x17F7D70", Offset = "0x17F6770", VA = "0x1817F7D70")]
    private void UpdateGroupStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B04 token=0x6017B04 RVA=0x17F7D70");
    }

    [Token(Token = "0x6017B05")]
    [Address(RVA = "0x17F8050", Offset = "0x17F6A50", VA = "0x1817F8050")]
    private void SetInteractionsActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B05 token=0x6017B05 RVA=0x17F8050");
    }

    [Token(Token = "0x6017B06")]
    [Address(RVA = "0x17F8110", Offset = "0x17F6B10", VA = "0x1817F8110", Slot = "19")]
    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B06 token=0x6017B06 RVA=0x17F8110");
    }

    [Token(Token = "0x6017B07")]
    [Address(RVA = "0x17F81A0", Offset = "0x17F6BA0", VA = "0x1817F81A0", Slot = "20")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B07 token=0x6017B07 RVA=0x17F81A0");
    }

    [Token(Token = "0x6017B08")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MatchMakerPlayerPreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B08 token=0x6017B08 RVA=0xBD6320");
    }
}
