// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B0E")]
[Obfuscation(Exclude = true)]
public sealed class PocketMapMarkerManager : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
    [Serializable]
    [Token(Token = "0x2003B0F")]
    public sealed class ToggleData
    {
        [Token(Token = "0x4013103")]
        [FieldOffset(Offset = "0x10")]
        public MapMarkerType Type;

        [Token(Token = "0x4013104")]
        [FieldOffset(Offset = "0x18")]
        public Toggle Toggle;

        [Token(Token = "0x4013105")]
        [FieldOffset(Offset = "0x20")]
        public TMP_Text Label;

        [Token(Token = "0x6016809")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ToggleData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016809 token=0x6016809 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2003B10")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013106")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013107")]
        [FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__32_0;

        [Token(Token = "0x4013108")]
        [FieldOffset(Offset = "0x10")]
        public static Func<ToggleData, bool> _003C_003E9__37_1;

        [Token(Token = "0x601680A")]
        [Address(RVA = "0x1671D20", Offset = "0x1670720", VA = "0x181671D20")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601680A token=0x601680A RVA=0x1671D20");
        }

        [Token(Token = "0x601680B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601680B token=0x601680B RVA=0x6C2000");
        }

        [Token(Token = "0x601680C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CMarkerCreate_003Eb__32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601680C token=0x601680C RVA=0x6C2000");
        }

        [Token(Token = "0x601680D")]
        [Address(RVA = "0x1671DC0", Offset = "0x16707C0", VA = "0x181671DC0")]
        internal bool _003CIsMarkerTypeVisible_003Eb__37_1(ToggleData toggleData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601680D token=0x601680D RVA=0x1671DC0");
        }
    }

    [Token(Token = "0x2003B11")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x4013109")]
        [FieldOffset(Offset = "0x10")]
        public ToggleData toggleDataSave;

        [Token(Token = "0x401310A")]
        [FieldOffset(Offset = "0x18")]
        public PocketMapMarkerManager _003C_003E4__this;

        [Token(Token = "0x601680E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601680E token=0x601680E RVA=0x6C2000");
        }

        [Token(Token = "0x601680F")]
        [Address(RVA = "0x1671DF0", Offset = "0x16707F0", VA = "0x181671DF0")]
        internal void _003CAwake_003Eb__1(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601680F token=0x601680F RVA=0x1671DF0");
        }
    }

    [Token(Token = "0x2003B12")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x401310B")]
        [FieldOffset(Offset = "0x10")]
        public int x;

        [Token(Token = "0x401310C")]
        [FieldOffset(Offset = "0x14")]
        public int y;

        [Token(Token = "0x401310D")]
        [FieldOffset(Offset = "0x18")]
        public Func<PocketMapMarker, bool> _003C_003E9__0;

        [Token(Token = "0x6016810")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016810 token=0x6016810 RVA=0x6C2000");
        }

        [Token(Token = "0x6016811")]
        [Address(RVA = "0x1671E20", Offset = "0x1670820", VA = "0x181671E20")]
        internal bool _003CRemoveMarkerView_003Eb__0(PocketMapMarker mapMarker)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016811 token=0x6016811 RVA=0x1671E20");
        }
    }

    [Token(Token = "0x2003B13")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x401310E")]
        [FieldOffset(Offset = "0x10")]
        public int x;

        [Token(Token = "0x401310F")]
        [FieldOffset(Offset = "0x14")]
        public int y;

        [Token(Token = "0x6016812")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016812 token=0x6016812 RVA=0x6C2000");
        }

        [Token(Token = "0x6016813")]
        [Address(RVA = "0x1671E20", Offset = "0x1670820", VA = "0x181671E20")]
        internal bool _003CGetMarkerView_003Eb__0(PocketMapMarker mapMarker)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016813 token=0x6016813 RVA=0x1671E20");
        }
    }

    [Token(Token = "0x2003B14")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x4013110")]
        [FieldOffset(Offset = "0x10")]
        public PocketMapMarkerManager _003C_003E4__this;

        [Token(Token = "0x4013111")]
        [FieldOffset(Offset = "0x18")]
        public Vector2 position;

        [Token(Token = "0x6016814")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016814 token=0x6016814 RVA=0x6C2000");
        }

        [Token(Token = "0x6016815")]
        [Address(RVA = "0x1671E60", Offset = "0x1670860", VA = "0x181671E60")]
        internal void _003CMarkerCreate_003Eb__1(MapMarkerType type, string note)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016815 token=0x6016815 RVA=0x1671E60");
        }
    }

    [Token(Token = "0x2003B15")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass33_0
    {
        [Token(Token = "0x4013112")]
        [FieldOffset(Offset = "0x10")]
        public MapMarker marker;

        [Token(Token = "0x4013113")]
        [FieldOffset(Offset = "0x18")]
        public PocketMapMarkerManager _003C_003E4__this;

        [Token(Token = "0x6016816")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass33_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016816 token=0x6016816 RVA=0x6C2000");
        }

        [Token(Token = "0x6016817")]
        [Address(RVA = "0x1672140", Offset = "0x1670B40", VA = "0x181672140")]
        internal void _003CMarkerEdit_003Eb__0(MapMarkerType type, string note)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016817 token=0x6016817 RVA=0x1672140");
        }
    }

    [Token(Token = "0x2003B16")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass35_0
    {
        [Token(Token = "0x4013114")]
        [FieldOffset(Offset = "0x10")]
        public MapMarkerType type;

        [Token(Token = "0x6016818")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass35_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016818 token=0x6016818 RVA=0x6C2000");
        }

        [Token(Token = "0x6016819")]
        [Address(RVA = "0xCFC900", Offset = "0xCFB300", VA = "0x180CFC900")]
        internal bool _003CGetMarkersCount_003Eb__0(MapMarker marker)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016819 token=0x6016819 RVA=0xCFC900");
        }
    }

    [Token(Token = "0x2003B17")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass37_0
    {
        [Token(Token = "0x4013115")]
        [FieldOffset(Offset = "0x10")]
        public MapMarkerType type;

        [Token(Token = "0x601681A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass37_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601681A token=0x601681A RVA=0x6C2000");
        }

        [Token(Token = "0x601681B")]
        [Address(RVA = "0xCFC900", Offset = "0xCFB300", VA = "0x180CFC900")]
        internal bool _003CIsMarkerTypeVisible_003Eb__0(ToggleData toggleData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601681B token=0x601681B RVA=0xCFC900");
        }
    }

    [Token(Token = "0x40130F6")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private GameObject _markerPrefab;

    [Token(Token = "0x40130F7")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x40130F8")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private SpriteMap _spriteMap;

    [Token(Token = "0x40130F9")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private ToggleData[] _toggles;

    [Token(Token = "0x40130FA")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private TMP_Text _markersCounter;

    [Token(Token = "0x40130FB")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private CustomToggle _legendButton;

    [Token(Token = "0x40130FC")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private GameObject _legend;

    [Token(Token = "0x40130FD")]
    [FieldOffset(Offset = "0x58")]
    private MapComponent _map;

    [Token(Token = "0x40130FE")]
    [FieldOffset(Offset = "0x60")]
    private IItemOwner _mapOwner;

    [Token(Token = "0x40130FF")]
    [FieldOffset(Offset = "0x68")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4013100")]
    [FieldOffset(Offset = "0x70")]
    private MapMarkerWindow _markerWindow;

    [Token(Token = "0x4013101")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private bool Shown__BackingField;

    [Token(Token = "0x4013102")]
    [FieldOffset(Offset = "0x80")]
    private readonly List<PocketMapMarker> _markers;

    [Token(Token = "0x170039B4")]
    public bool Shown
    {
        [Token(Token = "0x60167EF")]
        [Address(RVA = "0xA8CCC0", Offset = "0xA8B6C0", VA = "0x180A8CCC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060167EF nativeRVA=0xA8CCC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Shown__BackingField;
        }
        [Token(Token = "0x60167F0")]
        [Address(RVA = "0xA8CCD0", Offset = "0xA8B6D0", VA = "0x180A8CCD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060167F0 nativeRVA=0xA8CCD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Shown__BackingField = value;
        }
    }

    [Token(Token = "0x60167F1")]
    [Address(RVA = "0x166E520", Offset = "0x166CF20", VA = "0x18166E520")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167F1 token=0x60167F1 RVA=0x166E520");
    }

    [Token(Token = "0x60167F2")]
    [Address(RVA = "0x166E8D0", Offset = "0x166D2D0", VA = "0x18166E8D0")]
    public void Show(MapComponent map, InventoryController inventoryController, MapMarkerWindow markerWindow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167F2 token=0x60167F2 RVA=0x166E8D0");
    }

    [Token(Token = "0x60167F3")]
    [Address(RVA = "0x166ED40", Offset = "0x166D740", VA = "0x18166ED40")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167F3 token=0x60167F3 RVA=0x166ED40");
    }

    [Token(Token = "0x60167F4")]
    [Address(RVA = "0x166F190", Offset = "0x166DB90", VA = "0x18166F190")]
    private void OnCreateMapMarkerEvent(CreateMapMarkerEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167F4 token=0x60167F4 RVA=0x166F190");
    }

    [Token(Token = "0x60167F5")]
    [Address(RVA = "0x166F210", Offset = "0x166DC10", VA = "0x18166F210")]
    private void OnEditMapMarkerEvent(EditMapMarkerEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167F5 token=0x60167F5 RVA=0x166F210");
    }

    [Token(Token = "0x60167F6")]
    [Address(RVA = "0x166F290", Offset = "0x166DC90", VA = "0x18166F290")]
    private void OnDeleteMapMarkerEvent(DeleteMapMarkerEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167F6 token=0x60167F6 RVA=0x166F290");
    }

    [Token(Token = "0x60167F7")]
    [Address(RVA = "0x166F370", Offset = "0x166DD70", VA = "0x18166F370")]
    private void CreateMarkerView(MapMarker marker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167F7 token=0x60167F7 RVA=0x166F370");
    }

    [Token(Token = "0x60167F8")]
    [Address(RVA = "0x166F780", Offset = "0x166E180", VA = "0x18166F780")]
    private void EditMarkerView(int x, int y, MapMarker marker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167F8 token=0x60167F8 RVA=0x166F780");
    }

    [Token(Token = "0x60167F9")]
    [Address(RVA = "0x166F9B0", Offset = "0x166E3B0", VA = "0x18166F9B0")]
    private void DiscardEditMarkerView(int x, int y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167F9 token=0x60167F9 RVA=0x166F9B0");
    }

    [Token(Token = "0x60167FA")]
    [Address(RVA = "0x166FD00", Offset = "0x166E700", VA = "0x18166FD00")]
    private void RemoveMarkerView(int x, int y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167FA token=0x60167FA RVA=0x166FD00");
    }

    [Token(Token = "0x60167FB")]
    [Address(RVA = "0x1670090", Offset = "0x166EA90", VA = "0x181670090")]
    [CanBeNull]
    private PocketMapMarker GetMarkerView(int x, int y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167FB token=0x60167FB RVA=0x1670090");
    }

    [Token(Token = "0x60167FC")]
    [Address(RVA = "0x1670180", Offset = "0x166EB80", VA = "0x181670180", Slot = "4")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167FC token=0x60167FC RVA=0x1670180");
    }

    [Token(Token = "0x60167FD")]
    [Address(RVA = "0x16703B0", Offset = "0x166EDB0", VA = "0x1816703B0")]
    private void ShowCreateContextMenu(Vector2 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167FD token=0x60167FD RVA=0x16703B0");
    }

    [Token(Token = "0x60167FE")]
    [Address(RVA = "0x16706C0", Offset = "0x166F0C0", VA = "0x1816706C0")]
    public void ShowEditContextMenu(Vector2 position, MapMarker marker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167FE token=0x60167FE RVA=0x16706C0");
    }

    [Token(Token = "0x60167FF")]
    [Address(RVA = "0x1670B20", Offset = "0x166F520", VA = "0x181670B20")]
    private void HideMarkerWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060167FF token=0x60167FF RVA=0x1670B20");
    }

    [Token(Token = "0x6016800")]
    [Address(RVA = "0x1670B50", Offset = "0x166F550", VA = "0x181670B50")]
    private void MarkerCreate(Vector2 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016800 token=0x6016800 RVA=0x1670B50");
    }

    [Token(Token = "0x6016801")]
    [Address(RVA = "0x1670F80", Offset = "0x166F980", VA = "0x181670F80")]
    private void MarkerEdit(Vector2 position, MapMarker marker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016801 token=0x6016801 RVA=0x1670F80");
    }

    [Token(Token = "0x6016802")]
    [Address(RVA = "0x16711A0", Offset = "0x166FBA0", VA = "0x1816711A0")]
    private void MarkerDelete(MapMarker marker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016802 token=0x6016802 RVA=0x16711A0");
    }

    [Token(Token = "0x6016803")]
    [Address(RVA = "0x1671300", Offset = "0x166FD00", VA = "0x181671300")]
    private int GetMarkersCount(MapMarkerType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016803 token=0x6016803 RVA=0x1671300");
    }

    [Token(Token = "0x6016804")]
    [Address(RVA = "0x16713E0", Offset = "0x166FDE0", VA = "0x1816713E0")]
    private void UpdateLegend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016804 token=0x6016804 RVA=0x16713E0");
    }

    [Token(Token = "0x6016805")]
    [Address(RVA = "0x1671790", Offset = "0x1670190", VA = "0x181671790")]
    private bool IsMarkerTypeVisible(MapMarkerType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016805 token=0x6016805 RVA=0x1671790");
    }

    [Token(Token = "0x6016806")]
    [Address(RVA = "0x16719C0", Offset = "0x16703C0", VA = "0x1816719C0")]
    private void SetMarkersVisible(MapMarkerType type, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016806 token=0x6016806 RVA=0x16719C0");
    }

    [Token(Token = "0x6016807")]
    [Address(RVA = "0x1671B60", Offset = "0x1670560", VA = "0x181671B60")]
    public PocketMapMarkerManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016807 token=0x6016807 RVA=0x1671B60");
    }

    [Token(Token = "0x6016808")]
    [Address(RVA = "0x1671C60", Offset = "0x1670660", VA = "0x181671C60")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__17_0(bool arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016808 token=0x6016808 RVA=0x1671C60");
    }
}
