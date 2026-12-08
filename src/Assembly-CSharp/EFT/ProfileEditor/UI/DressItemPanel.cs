// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Customization;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.ProfileEditor.UI;

[Token(Token = "0x200248E")]
[UsedImplicitly]
public sealed class DressItemPanel : UIElement
{
    [Serializable]
    [Token(Token = "0x200248F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400CEF4")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400CEF5")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ResourceKey, bool> _003C_003E9__4_0;

        [Token(Token = "0x400CEF6")]
        [FieldOffset(Offset = "0x10")]
        public static Func<ResourceKey, string> _003C_003E9__4_1;

        [Token(Token = "0x400CEF7")]
        [FieldOffset(Offset = "0x18")]
        public static Func<ResourceKey, string> _003C_003E9__4_2;

        [Token(Token = "0x600E69F")]
        [Address(RVA = "0xCD73B0", Offset = "0xCD5DB0", VA = "0x180CD73B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E69F token=0x600E69F RVA=0xCD73B0");
        }

        [Token(Token = "0x600E6A0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6A0 token=0x600E6A0 RVA=0x6C2000");
        }

        [Token(Token = "0x600E6A1")]
        [Address(RVA = "0xCD7450", Offset = "0xCD5E50", VA = "0x180CD7450")]
        internal bool _003CShow_003Eb__4_0(ResourceKey x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6A1 token=0x600E6A1 RVA=0xCD7450");
        }

        [Token(Token = "0x600E6A2")]
        [Address(RVA = "0xCD74A0", Offset = "0xCD5EA0", VA = "0x180CD74A0")]
        internal string _003CShow_003Eb__4_1(ResourceKey x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6A2 token=0x600E6A2 RVA=0xCD74A0");
        }

        [Token(Token = "0x600E6A3")]
        [Address(RVA = "0xCD74A0", Offset = "0xCD5EA0", VA = "0x180CD74A0")]
        internal string _003CShow_003Eb__4_2(ResourceKey x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6A3 token=0x600E6A3 RVA=0xCD74A0");
        }
    }

    [Token(Token = "0x2002490")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x400CEF8")]
        [FieldOffset(Offset = "0x10")]
        public List<ResourceKey> options;

        [Token(Token = "0x400CEF9")]
        [FieldOffset(Offset = "0x18")]
        public List<ResourceKey> visible;

        [Token(Token = "0x400CEFA")]
        [FieldOffset(Offset = "0x20")]
        public string[] labels;

        [Token(Token = "0x400CEFB")]
        [FieldOffset(Offset = "0x28")]
        public DressItemPanel _003C_003E4__this;

        [Token(Token = "0x400CEFC")]
        [FieldOffset(Offset = "0x30")]
        public ResourceKey selected;

        [Token(Token = "0x400CEFD")]
        [FieldOffset(Offset = "0x38")]
        public Action<CustomizationClothing, ResourceKey> onPartChanged;

        [Token(Token = "0x600E6A4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6A4 token=0x600E6A4 RVA=0x6C2000");
        }

        [Token(Token = "0x600E6A5")]
        [Address(RVA = "0xCD7540", Offset = "0xCD5F40", VA = "0x180CD7540")]
        internal void _003CShow_003Eg__SearchFilter_007C3(string search)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6A5 token=0x600E6A5 RVA=0xCD7540");
        }

        [Token(Token = "0x600E6A6")]
        [Address(RVA = "0xCD7970", Offset = "0xCD6370", VA = "0x180CD7970")]
        internal void _003CShow_003Eg__DropdownChangeHandler_007C4(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E6A6 token=0x600E6A6 RVA=0xCD7970");
        }
    }

    [Token(Token = "0x400CEF0")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private DropDownBox _dropDown;

    [Token(Token = "0x400CEF1")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _caption;

    [Token(Token = "0x400CEF2")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private ValidationInputField inputField;

    [Token(Token = "0x400CEF3")]
    [FieldOffset(Offset = "0x88")]
    private Dictionary<ResourceKey, CustomizationClothing> _keyToItemBinding;

    [Token(Token = "0x600E69C")]
    [Address(RVA = "0xCD65A0", Offset = "0xCD4FA0", VA = "0x180CD65A0")]
    public void Show(
        EBodyModelPart part,
        ResourceKey current,
        CustomizationClothing[] clothes,
        Action<CustomizationClothing, ResourceKey> onPartChanged
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E69C token=0x600E69C RVA=0xCD65A0");
    }

    [Token(Token = "0x600E69D")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public DressItemPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E69D token=0x600E69D RVA=0xBD6320");
    }

    [Token(Token = "0x600E69E")]
    [Address(RVA = "0xCD7310", Offset = "0xCD5D10", VA = "0x180CD7310")]
    [CompilerGenerated]
    internal static string _003CShow_003Eg__GetLabel_007C4_5(string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E69E token=0x600E69E RVA=0xCD7310");
    }
}
