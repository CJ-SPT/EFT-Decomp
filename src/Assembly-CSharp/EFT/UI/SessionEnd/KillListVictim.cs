// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Hideout;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.SessionEnd;

[Token(Token = "0x2003D93")]
public sealed class KillListVictim : UIElement
{
    [Serializable]
    [Token(Token = "0x2003D94")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013E15")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013E16")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string> _003C_003E9__17_0;

        [Token(Token = "0x6017666")]
        [Address(RVA = "0x17C0E20", Offset = "0x17BF820", VA = "0x1817C0E20")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017666 token=0x6017666 RVA=0x17C0E20");
        }

        [Token(Token = "0x6017667")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017667 token=0x6017667 RVA=0x6C2000");
        }

        [Token(Token = "0x6017668")]
        [Address(RVA = "0x17C0EC0", Offset = "0x17BF8C0", VA = "0x1817C0EC0")]
        internal string _003CAwake_003Eb__17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017668 token=0x6017668 RVA=0x17C0EC0");
        }
    }

    [Token(Token = "0x4013E04")]
    private const string HEADSHOT = "Headshot";

    [Token(Token = "0x4013E05")]
    private const string REGULAR_KILL = "Killed";

    [Token(Token = "0x4013E06")]
    private const string UNKNOWN_WEAPON = "Unknown weapon";

    [Token(Token = "0x4013E07")]
    private const string PMC = "Pmc";

    [Token(Token = "0x4013E08")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _number;

    [Token(Token = "0x4013E09")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _locationName;

    [Token(Token = "0x4013E0A")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CustomTextMeshProUGUI _timestamp;

    [Token(Token = "0x4013E0B")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private CustomTextMeshProUGUI _name;

    [Token(Token = "0x4013E0C")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private CustomTextMeshProUGUI _level;

    [Token(Token = "0x4013E0D")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private CustomTextMeshProUGUI _faction;

    [Token(Token = "0x4013E0E")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CustomTextMeshProUGUI _status;

    [Token(Token = "0x4013E0F")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private ComplementaryButton _showProfileButton;

    [Token(Token = "0x4013E10")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private ReportPanel _reportPanel;

    [Token(Token = "0x4013E11")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _separator;

    [Token(Token = "0x4013E12")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Color _pmcColor;

    [Token(Token = "0x4013E13")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Color _scavColor;

    [Token(Token = "0x4013E14")]
    [FieldOffset(Offset = "0xE0")]
    private string _accountId;

    [Token(Token = "0x6017662")]
    [Address(RVA = "0x17C0140", Offset = "0x17BEB40", VA = "0x1817C0140")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017662 token=0x6017662 RVA=0x17C0140");
    }

    [Token(Token = "0x6017663")]
    [Address(RVA = "0x17C02B0", Offset = "0x17BECB0", VA = "0x1817C02B0")]
    public void Show(VictimStats victim, bool knownName, int number, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017663 token=0x6017663 RVA=0x17C02B0");
    }

    [Token(Token = "0x6017664")]
    [Address(RVA = "0x17C0D10", Offset = "0x17BF710", VA = "0x1817C0D10")]
    private void ShowPlayerProfile(bool _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017664 token=0x6017664 RVA=0x17C0D10");
    }

    [Token(Token = "0x6017665")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public KillListVictim()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017665 token=0x6017665 RVA=0xBD6320");
    }
}
