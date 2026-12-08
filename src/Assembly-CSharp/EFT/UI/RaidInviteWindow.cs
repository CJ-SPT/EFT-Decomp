// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Matchmaker;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003CD1")]
public sealed class RaidInviteWindow : DialogWindow<DialogWindowContext>
{
    [Serializable]
    [Token(Token = "0x2003CD2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013A57")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013A58")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<string, int>, string> _003C_003E9__16_0;

        [Token(Token = "0x60171FD")]
        [Address(RVA = "0x176F5E0", Offset = "0x176DFE0", VA = "0x18176F5E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171FD token=0x60171FD RVA=0x176F5E0");
        }

        [Token(Token = "0x60171FE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171FE token=0x60171FE RVA=0x6C2000");
        }

        [Token(Token = "0x60171FF")]
        [Address(RVA = "0x176F680", Offset = "0x176E080", VA = "0x18176F680")]
        internal string _003CTryGetAccessToLocation_003Eb__16_0(KeyValuePair<string, int> item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171FF token=0x60171FF RVA=0x176F680");
        }
    }

    [Token(Token = "0x4013A4C")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TextMeshProUGUI _description;

    [Token(Token = "0x4013A4D")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TextMeshProUGUI _locationName;

    [Token(Token = "0x4013A4E")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private LocationConditionsPanel _locationConditionsPanel;

    [Token(Token = "0x4013A4F")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GameObject _footer;

    [Token(Token = "0x4013A50")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Image _redLight;

    [Token(Token = "0x4013A51")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private TextMeshProUGUI _footerText;

    [Token(Token = "0x4013A52")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private GameObject[] _questItemsNotificationObjects;

    [Token(Token = "0x4013A53")]
    [FieldOffset(Offset = "0x118")]
    private ChatSpecialIconSettings _iconsSettings;

    [Token(Token = "0x4013A54")]
    [FieldOffset(Offset = "0x120")]
    private RaidSettings _raidSettings;

    [Token(Token = "0x4013A55")]
    [FieldOffset(Offset = "0x128")]
    private OfflineInventoryController _inventoryController;

    [Token(Token = "0x4013A56")]
    [FieldOffset(Offset = "0x130")]
    private EGameMode _gameMode;

    [Token(Token = "0x60171F3")]
    [Address(RVA = "0x176E6C0", Offset = "0x176D0C0", VA = "0x18176E6C0")]
    public DialogWindowContext Show(
        IMatchmakerSession<RaidSettings> session,
        GroupPlayer player,
        RaidSettings raidSettings,
        OfflineInventoryController inventoryController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171F3 token=0x60171F3 RVA=0x176E6C0");
    }

    [Token(Token = "0x60171F4")]
    [Address(RVA = "0x176EE30", Offset = "0x176D830", VA = "0x18176EE30")]
    private bool IsLocationAvailable(IEnumerable<string> unlockedLocations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171F4 token=0x60171F4 RVA=0x176EE30");
    }

    [Token(Token = "0x60171F5")]
    [Address(RVA = "0x176EEB0", Offset = "0x176D8B0", VA = "0x18176EEB0")]
    private bool NeedUnloadQuestItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171F5 token=0x60171F5 RVA=0x176EEB0");
    }

    [Token(Token = "0x60171F6")]
    [Address(RVA = "0x176EF20", Offset = "0x176D920", VA = "0x18176EF20")]
    private void ToggleQuestsItemsFooter(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171F6 token=0x60171F6 RVA=0x176EF20");
    }

    [Token(Token = "0x60171F7")]
    [Address(RVA = "0x176F060", Offset = "0x176DA60", VA = "0x18176F060")]
    private void ToggleAccessFooter(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171F7 token=0x60171F7 RVA=0x176F060");
    }

    [Token(Token = "0x60171F8")]
    [Address(RVA = "0x176F0C0", Offset = "0x176DAC0", VA = "0x18176F0C0")]
    private bool TryGetAccessToLocation(out string names, int profileLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171F8 token=0x60171F8 RVA=0x176F0C0");
    }

    [Token(Token = "0x60171F9")]
    [Address(RVA = "0x176F4C0", Offset = "0x176DEC0", VA = "0x18176F4C0")]
    private bool HasAnyValidAccessRequirement(IEnumerable<Item> inventoryItems, IReadOnlyDictionary<string, int> accessKeyCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171F9 token=0x60171F9 RVA=0x176F4C0");
    }

    [Token(Token = "0x60171FA")]
    [Address(RVA = "0x142C8A0", Offset = "0x142B2A0", VA = "0x18142C8A0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171FA token=0x60171FA RVA=0x142C8A0");
    }

    [Token(Token = "0x60171FB")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171FB token=0x60171FB RVA=0x90B070");
    }

    [Token(Token = "0x60171FC")]
    [Address(RVA = "0x176F5A0", Offset = "0x176DFA0", VA = "0x18176F5A0")]
    public RaidInviteWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060171FC token=0x60171FC RVA=0x176F5A0");
    }
}
