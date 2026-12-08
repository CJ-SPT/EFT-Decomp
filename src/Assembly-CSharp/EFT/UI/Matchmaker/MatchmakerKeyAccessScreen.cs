// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using EFT.UI.WeaponModding;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E96")]
public sealed class MatchmakerKeyAccessScreen : MatchmakerEftScreen<KeyAccessScreenController, MatchmakerKeyAccessScreen>
{
    [Serializable]
    [Token(Token = "0x2003E97")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40143FF")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014400")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<string, int>, string> _003C_003E9__14_0;

        [Token(Token = "0x6017D19")]
        [Address(RVA = "0x182A250", Offset = "0x1828C50", VA = "0x18182A250")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D19 token=0x6017D19 RVA=0x182A250");
        }

        [Token(Token = "0x6017D1A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D1A token=0x6017D1A RVA=0x6C2000");
        }

        [Token(Token = "0x6017D1B")]
        [Address(RVA = "0x182A2F0", Offset = "0x1828CF0", VA = "0x18182A2F0")]
        internal string _003CShow_003Eb__14_0(KeyValuePair<string, int> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D1B token=0x6017D1B RVA=0x182A2F0");
        }
    }

    [Token(Token = "0x40143F4")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x40143F5")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _previewPanel;

    [Token(Token = "0x40143F6")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private WeaponPreview _preview;

    [Token(Token = "0x40143F7")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private CameraImage _previewImage;

    [Token(Token = "0x40143F8")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private float _autoRotationSpeed;

    [Token(Token = "0x40143F9")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject _noKeycardPanel;

    [Token(Token = "0x40143FA")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TMP_Text _warningText;

    [Token(Token = "0x40143FB")]
    [FieldOffset(Offset = "0xE8")]
    private bool _isManualRotating;

    [Token(Token = "0x40143FC")]
    [FieldOffset(Offset = "0xE9")]
    private bool _autoRotationOn;

    [Token(Token = "0x40143FD")]
    [FieldOffset(Offset = "0xF0")]
    private Item _defaultKey;

    [Token(Token = "0x40143FE")]
    [FieldOffset(Offset = "0xF8")]
    private int _defaultRequiredCount;

    [Token(Token = "0x6017D0C")]
    [Address(RVA = "0x1829510", Offset = "0x1827F10", VA = "0x181829510")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D0C token=0x6017D0C RVA=0x1829510");
    }

    [Token(Token = "0x6017D0D")]
    [Address(RVA = "0x1829780", Offset = "0x1828180", VA = "0x181829780")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D0D token=0x6017D0D RVA=0x1829780");
    }

    [Token(Token = "0x6017D0E")]
    [Address(RVA = "0x18297F0", Offset = "0x18281F0", VA = "0x1818297F0", Slot = "25")]
    public override void Show(KeyAccessScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D0E token=0x6017D0E RVA=0x18297F0");
    }

    [Token(Token = "0x6017D0F")]
    [Address(RVA = "0x1829860", Offset = "0x1828260", VA = "0x181829860")]
    private void Show(InventoryController itemController, IReadOnlyDictionary<string, int> requiredKeyCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D0F token=0x6017D0F RVA=0x1829860");
    }

    [Token(Token = "0x6017D10")]
    [Address(RVA = "0x1829E00", Offset = "0x1828800", VA = "0x181829E00")]
    private void RefreshItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D10 token=0x6017D10 RVA=0x1829E00");
    }

    [Token(Token = "0x6017D11")]
    [Address(RVA = "0x1829FD0", Offset = "0x18289D0", VA = "0x181829FD0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D11 token=0x6017D11 RVA=0x1829FD0");
    }

    [Token(Token = "0x6017D12")]
    [Address(RVA = "0x182A050", Offset = "0x1828A50", VA = "0x18182A050", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D12 token=0x6017D12 RVA=0x182A050");
    }

    [Token(Token = "0x6017D13")]
    [Address(RVA = "0x182A0E0", Offset = "0x1828AE0", VA = "0x18182A0E0")]
    private void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D13 token=0x6017D13 RVA=0x182A0E0");
    }

    [Token(Token = "0x6017D14")]
    [Address(RVA = "0x182A0F0", Offset = "0x1828AF0", VA = "0x18182A0F0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D14 token=0x6017D14 RVA=0x182A0F0");
    }

    [Token(Token = "0x6017D15")]
    [Address(RVA = "0x182A1A0", Offset = "0x1828BA0", VA = "0x18182A1A0")]
    public MatchmakerKeyAccessScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D15 token=0x6017D15 RVA=0x182A1A0");
    }

    [Token(Token = "0x6017D16")]
    [Address(RVA = "0x182A1F0", Offset = "0x1828BF0", VA = "0x18182A1F0")]
    [CompilerGenerated]
    private void _003CStart_003Eb__11_0(PointerEventData pointerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D16 token=0x6017D16 RVA=0x182A1F0");
    }

    [Token(Token = "0x6017D17")]
    [Address(RVA = "0x182A0E0", Offset = "0x1828AE0", VA = "0x18182A0E0")]
    [CompilerGenerated]
    private void _003CStart_003Eb__11_1(PointerEventData pointerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D17 token=0x6017D17 RVA=0x182A0E0");
    }

    [Token(Token = "0x6017D18")]
    [Address(RVA = "0x182A200", Offset = "0x1828C00", VA = "0x18182A200")]
    [CompilerGenerated]
    private void _003CStart_003Eb__11_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D18 token=0x6017D18 RVA=0x182A200");
    }
}
