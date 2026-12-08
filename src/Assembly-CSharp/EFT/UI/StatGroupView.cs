// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI.SessionEnd;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003AB5")]
public sealed class StatGroupView : UIElement
{
    [Serializable]
    [Token(Token = "0x2003AB6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012F30")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012F31")]
        [FieldOffset(Offset = "0x8")]
        public static Action<ProfileStats.StatInfo, StatItemView> _003C_003E9__5_0;

        [Token(Token = "0x6016680")]
        [Address(RVA = "0x1650920", Offset = "0x164F320", VA = "0x181650920")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016680 token=0x6016680 RVA=0x1650920");
        }

        [Token(Token = "0x6016681")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016681 token=0x6016681 RVA=0x6C2000");
        }

        [Token(Token = "0x6016682")]
        [Address(RVA = "0x16509C0", Offset = "0x164F3C0", VA = "0x1816509C0")]
        internal void _003CShow_003Eb__5_0(ProfileStats.StatInfo statItem, StatItemView statItemView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016682 token=0x6016682 RVA=0x16509C0");
        }
    }

    [Token(Token = "0x4012F2B")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _headerGameObject;

    [Token(Token = "0x4012F2C")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _caption;

    [Token(Token = "0x4012F2D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4012F2E")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Transform _itemsContainer;

    [Token(Token = "0x4012F2F")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private StatItemView _statItemViewTemplate;

    [Token(Token = "0x601667E")]
    [Address(RVA = "0x1650520", Offset = "0x164EF20", VA = "0x181650520")]
    public void Show(SessionResultStatistics.StatGroup statGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601667E token=0x601667E RVA=0x1650520");
    }

    [Token(Token = "0x601667F")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public StatGroupView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601667F token=0x601667F RVA=0xBD6320");
    }
}
