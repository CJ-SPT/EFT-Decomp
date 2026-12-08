// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Dialogs;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20036A3")]
public sealed class TextGameMapPanel : UIInputNode
{
    [Serializable]
    [Token(Token = "0x20036A4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40117ED")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40117EE")]
        [FieldOffset(Offset = "0x8")]
        public static Action<TextGameLocationMarker> _003C_003E9__11_1;

        [Token(Token = "0x6014EC9")]
        [Address(RVA = "0x143D2A0", Offset = "0x143BCA0", VA = "0x18143D2A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EC9 token=0x6014EC9 RVA=0x143D2A0");
        }

        [Token(Token = "0x6014ECA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ECA token=0x6014ECA RVA=0x6C2000");
        }

        [Token(Token = "0x6014ECB")]
        [Address(RVA = "0x143D340", Offset = "0x143BD40", VA = "0x18143D340")]
        internal void _003CShow_003Eb__11_1(TextGameLocationMarker marker)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ECB token=0x6014ECB RVA=0x143D340");
        }
    }

    [Token(Token = "0x40117E2")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Button _closeButton;

    [Token(Token = "0x40117E3")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _mapImage;

    [Token(Token = "0x40117E4")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private RectTransform _locationsContainer;

    [Token(Token = "0x40117E5")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextGameLocationMarker _locationTemplate;

    [Token(Token = "0x40117E6")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _playerPawn;

    [Token(Token = "0x40117E7")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Dictionary<EMapType, Sprite> _mapTemplates;

    [Token(Token = "0x40117E8")]
    [FieldOffset(Offset = "0xB0")]
    private ISaveStateStorage _saveStateStorage;

    [Token(Token = "0x40117E9")]
    [FieldOffset(Offset = "0xB8")]
    private MappedStatVariable _locationVariable;

    [Token(Token = "0x40117EA")]
    [FieldOffset(Offset = "0xC0")]
    private readonly List<TextGameLocationMarker> _locationObjects;

    [Token(Token = "0x40117EB")]
    [FieldOffset(Offset = "0xC8")]
    private ObjectPool<TextGameLocationMarker> _locationMarkersPool;

    [Token(Token = "0x40117EC")]
    [FieldOffset(Offset = "0xD0")]
    private Dictionary<int, TextGameLocationData> _locations;

    [Token(Token = "0x6014EC1")]
    [Address(RVA = "0x143C190", Offset = "0x143AB90", VA = "0x18143C190")]
    public void Show(ISaveStateStorage saveStateStorage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EC1 token=0x6014EC1 RVA=0x143C190");
    }

    [Token(Token = "0x6014EC2")]
    [Address(RVA = "0x143C600", Offset = "0x143B000", VA = "0x18143C600")]
    private void DrawMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EC2 token=0x6014EC2 RVA=0x143C600");
    }

    [Token(Token = "0x6014EC3")]
    [Address(RVA = "0x143CCF0", Offset = "0x143B6F0", VA = "0x18143CCF0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EC3 token=0x6014EC3 RVA=0x143CCF0");
    }

    [Token(Token = "0x6014EC4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EC4 token=0x6014EC4 RVA=0x6C2000");
    }

    [Token(Token = "0x6014EC5")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EC5 token=0x6014EC5 RVA=0x90B070");
    }

    [Token(Token = "0x6014EC6")]
    [Address(RVA = "0x143CDA0", Offset = "0x143B7A0", VA = "0x18143CDA0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EC6 token=0x6014EC6 RVA=0x143CDA0");
    }

    [Token(Token = "0x6014EC7")]
    [Address(RVA = "0x143D0A0", Offset = "0x143BAA0", VA = "0x18143D0A0")]
    public TextGameMapPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EC7 token=0x6014EC7 RVA=0x143D0A0");
    }

    [Token(Token = "0x6014EC8")]
    [Address(RVA = "0x143D220", Offset = "0x143BC20", VA = "0x18143D220")]
    [CompilerGenerated]
    private TextGameLocationMarker _003CShow_003Eb__11_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EC8 token=0x6014EC8 RVA=0x143D220");
    }
}
