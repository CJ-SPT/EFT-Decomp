// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200397A")]
[Obfuscation(Exclude = true)]
public class MapMarkerWindow : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x200397B")]
    public class ToggleData
    {
        [Token(Token = "0x4012832")]
        [FieldOffset(Offset = "0x10")]
        public MapMarkerType Type;

        [Token(Token = "0x4012833")]
        [FieldOffset(Offset = "0x18")]
        public Toggle Toggle;

        [Token(Token = "0x6015FBC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ToggleData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FBC token=0x6015FBC RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200397C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x4012834")]
        [FieldOffset(Offset = "0x10")]
        public ToggleData toggleDataSave;

        [Token(Token = "0x4012835")]
        [FieldOffset(Offset = "0x18")]
        public MapMarkerWindow _003C_003E4__this;

        [Token(Token = "0x6015FBD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FBD token=0x6015FBD RVA=0x6C2000");
        }

        [Token(Token = "0x6015FBE")]
        [Address(RVA = "0x15BCAD0", Offset = "0x15BB4D0", VA = "0x1815BCAD0")]
        internal void _003CAwake_003Eb__2(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FBE token=0x6015FBE RVA=0x15BCAD0");
        }
    }

    [Token(Token = "0x200397D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x4012836")]
        [FieldOffset(Offset = "0x10")]
        public MapMarkerType type;

        [Token(Token = "0x4012837")]
        [FieldOffset(Offset = "0x18")]
        public Func<ToggleData, bool> _003C_003E9__0;

        [Token(Token = "0x6015FBF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FBF token=0x6015FBF RVA=0x6C2000");
        }

        [Token(Token = "0x6015FC0")]
        [Address(RVA = "0xCFC900", Offset = "0xCFB300", VA = "0x180CFC900")]
        internal bool _003CSelectToggle_003Eb__0(ToggleData toggleData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FC0 token=0x6015FC0 RVA=0xCFC900");
        }
    }

    [Token(Token = "0x4012828")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private RectTransform _mainWindow;

    [Token(Token = "0x4012829")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private GameObject _captionPanel;

    [Token(Token = "0x401282A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Button _closeButton;

    [Token(Token = "0x401282B")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private DefaultUIButton _acceptButton;

    [Token(Token = "0x401282C")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private ValidationInputField _note;

    [Token(Token = "0x401282D")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private CustomTextMeshProUGUI _lettersCounter;

    [Token(Token = "0x401282E")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private ToggleData[] _toggles;

    [Token(Token = "0x401282F")]
    [FieldOffset(Offset = "0x58")]
    private Action<MapMarkerType, string> _acceptAction;

    [Token(Token = "0x4012830")]
    [FieldOffset(Offset = "0x60")]
    private Action _cancelAction;

    [Token(Token = "0x4012831")]
    [FieldOffset(Offset = "0x68")]
    private MapMarkerType _selectedType;

    [Token(Token = "0x6015FAF")]
    [Address(RVA = "0x15BBD30", Offset = "0x15BA730", VA = "0x1815BBD30")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FAF token=0x6015FAF RVA=0x15BBD30");
    }

    [Token(Token = "0x6015FB0")]
    [Address(RVA = "0x15BC1A0", Offset = "0x15BABA0", VA = "0x1815BC1A0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FB0 token=0x6015FB0 RVA=0x15BC1A0");
    }

    [Token(Token = "0x6015FB1")]
    [Address(RVA = "0x15BC260", Offset = "0x15BAC60", VA = "0x1815BC260")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FB1 token=0x6015FB1 RVA=0x15BC260");
    }

    [Token(Token = "0x6015FB2")]
    [Address(RVA = "0x15BC340", Offset = "0x15BAD40", VA = "0x1815BC340")]
    public void Show(Vector2 position, Action<MapMarkerType, string> acceptAction, Action cancelAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FB2 token=0x6015FB2 RVA=0x15BC340");
    }

    [Token(Token = "0x6015FB3")]
    [Address(RVA = "0x15BC590", Offset = "0x15BAF90", VA = "0x1815BC590")]
    public void FillWithData(MapMarker marker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FB3 token=0x6015FB3 RVA=0x15BC590");
    }

    [Token(Token = "0x6015FB4")]
    [Address(RVA = "0xBD95E0", Offset = "0xBD7FE0", VA = "0x180BD95E0")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FB4 token=0x6015FB4 RVA=0xBD95E0");
    }

    [Token(Token = "0x6015FB5")]
    [Address(RVA = "0x15BC5E0", Offset = "0x15BAFE0", VA = "0x1815BC5E0")]
    public void MarkerTypeChangedHandler(MapMarkerType type, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FB5 token=0x6015FB5 RVA=0x15BC5E0");
    }

    [Token(Token = "0x6015FB6")]
    [Address(RVA = "0x15BC5F0", Offset = "0x15BAFF0", VA = "0x1815BC5F0")]
    private void TextChangedHandler(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FB6 token=0x6015FB6 RVA=0x15BC5F0");
    }

    [Token(Token = "0x6015FB7")]
    [Address(RVA = "0x15BC600", Offset = "0x15BB000", VA = "0x1815BC600")]
    private void UpdateLettersCounter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FB7 token=0x6015FB7 RVA=0x15BC600");
    }

    [Token(Token = "0x6015FB8")]
    [Address(RVA = "0x15BC710", Offset = "0x15BB110", VA = "0x1815BC710")]
    private void SelectToggle(MapMarkerType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FB8 token=0x6015FB8 RVA=0x15BC710");
    }

    [Token(Token = "0x6015FB9")]
    [Address(RVA = "0x15BCA10", Offset = "0x15BB410", VA = "0x1815BCA10")]
    public MapMarkerWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FB9 token=0x6015FB9 RVA=0x15BCA10");
    }

    [Token(Token = "0x6015FBA")]
    [Address(RVA = "0x15BCA60", Offset = "0x15BB460", VA = "0x1815BCA60")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__11_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FBA token=0x6015FBA RVA=0x15BCA60");
    }

    [Token(Token = "0x6015FBB")]
    [Address(RVA = "0x15BCA90", Offset = "0x15BB490", VA = "0x1815BCA90")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__11_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FBB token=0x6015FBB RVA=0x15BCA90");
    }
}
