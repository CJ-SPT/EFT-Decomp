// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003981")]
public class LocationButton : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x2003982")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x4012859")]
        [FieldOffset(Offset = "0x10")]
        public LocationButton _003C_003E4__this;

        [Token(Token = "0x401285A")]
        [FieldOffset(Offset = "0x18")]
        public LocationSettings.Location location;

        [Token(Token = "0x6015FD1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FD1 token=0x6015FD1 RVA=0x6C2000");
        }

        [Token(Token = "0x6015FD2")]
        [Address(RVA = "0x15BE660", Offset = "0x15BD060", VA = "0x1815BE660")]
        internal void _003CShow_003Eb__0(bool isOn)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FD2 token=0x6015FD2 RVA=0x15BE660");
        }
    }

    [Token(Token = "0x4012847")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _infoPanel;

    [Token(Token = "0x4012848")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _infoText;

    [Token(Token = "0x4012849")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _secretBorder;

    [Token(Token = "0x401284A")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _lockedIcon;

    [Token(Token = "0x401284B")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _overloadedIcon;

    [Token(Token = "0x401284C")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _availableIcon;

    [Token(Token = "0x401284D")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _newIcon;

    [Token(Token = "0x401284E")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _bossIcon;

    [Token(Token = "0x401284F")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private UISpawnableToggle _spawnableToggle;

    [Token(Token = "0x4012850")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private ZombieEventLocationInfectionInfo _halloweenInfectionInfo;

    [Token(Token = "0x4012851")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Image _iconImage;

    [Token(Token = "0x4012852")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Color _specialColor;

    [Token(Token = "0x4012853")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Color _defaultColor;

    [Token(Token = "0x4012854")]
    [FieldOffset(Offset = "0xE8")]
    private Action<LocationSettings.Location> _onSelected;

    [Token(Token = "0x4012855")]
    [FieldOffset(Offset = "0xF0")]
    private LocationBlockedForPlayersTooltip _tooltip;

    [Token(Token = "0x4012856")]
    [FieldOffset(Offset = "0xF8")]
    private List<GroupPlayer> _lockedForPlayersList;

    [Token(Token = "0x4012857")]
    [FieldOffset(Offset = "0x100")]
    private string _playerAccountId;

    [Token(Token = "0x4012858")]
    [FieldOffset(Offset = "0x108")]
    private readonly ZombieEventLocationInfectionController _infectionController;

    [Token(Token = "0x17003902")]
    public ZombieEventLocationInfectionInfo HalloweenInfectionInfo
    {
        [Token(Token = "0x6015FCA")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        get
        {
            // Reimplemented token=0x06015FCA nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._halloweenInfectionInfo;
        }
    }

    [Token(Token = "0x6015FCB")]
    [Address(RVA = "0x15BD790", Offset = "0x15BC190", VA = "0x1815BD790")]
    public void Show(
        LocationSettings.Location location,
        LocationSettings locationSettings,
        ESideType chosenSideType,
        bool onAtStart,
        int playerLevel,
        bool isOverloaded,
        bool isNew,
        Action<LocationSettings.Location> onSelected,
        bool special,
        bool showBoss,
        List<GroupPlayer> lockedForPlayersList,
        string playerAccountId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FCB token=0x6015FCB RVA=0x15BD790");
    }

    [Token(Token = "0x6015FCC")]
    [Address(RVA = "0x15BE1C0", Offset = "0x15BCBC0", VA = "0x1815BE1C0")]
    private static string GetUnavailableText(bool locationIsLocked, bool unavailableByQuest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FCC token=0x6015FCC RVA=0x15BE1C0");
    }

    [Token(Token = "0x6015FCD")]
    [Address(RVA = "0x15BE2C0", Offset = "0x15BCCC0", VA = "0x1815BE2C0")]
    public void Select(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FCD token=0x6015FCD RVA=0x15BE2C0");
    }

    [Token(Token = "0x6015FCE")]
    [Address(RVA = "0x15BE320", Offset = "0x15BCD20", VA = "0x1815BE320", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FCE token=0x6015FCE RVA=0x15BE320");
    }

    [Token(Token = "0x6015FCF")]
    [Address(RVA = "0x15BE4A0", Offset = "0x15BCEA0", VA = "0x1815BE4A0", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FCF token=0x6015FCF RVA=0x15BE4A0");
    }

    [Token(Token = "0x6015FD0")]
    [Address(RVA = "0x15BE5C0", Offset = "0x15BCFC0", VA = "0x1815BE5C0")]
    public LocationButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FD0 token=0x6015FD0 RVA=0x15BE5C0");
    }
}
