// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Settings;

[Token(Token = "0x2003D55")]
public sealed class SettingsTooltip : Tooltip
{
    [Token(Token = "0x2003D56")]
    [CompilerGenerated]
    private sealed class _003C_003CDisplay_003Eg__RebuildLayoutNextFrame_007C13_0_003Ed : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4013C9B")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4013C9C")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4013C9D")]
        [FieldOffset(Offset = "0x20")]
        public SettingsTooltip _003C_003E4__this;

        [Token(Token = "0x17003B05")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60174DB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174DB token=0x60174DB RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003B06")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60174DD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174DD token=0x60174DD RVA=0x765DD0"); }
        }

        [Token(Token = "0x60174D8")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003C_003CDisplay_003Eg__RebuildLayoutNextFrame_007C13_0_003Ed(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174D8 token=0x60174D8 RVA=0x6C2010");
        }

        [Token(Token = "0x60174D9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174D9 token=0x60174D9 RVA=0x6C2000");
        }

        [Token(Token = "0x60174DA")]
        [Address(RVA = "0x179C070", Offset = "0x179AA70", VA = "0x18179C070", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174DA token=0x60174DA RVA=0x179C070");
        }

        [Token(Token = "0x60174DC")]
        [Address(RVA = "0x179C190", Offset = "0x179AB90", VA = "0x18179C190", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174DC token=0x60174DC RVA=0x179C190");
        }
    }

    [Token(Token = "0x4013C8F")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CanvasGroup _canvas;

    [Token(Token = "0x4013C90")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TMP_Text _titleLabel;

    [Token(Token = "0x4013C91")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TMP_Text _textLabel;

    [Token(Token = "0x4013C92")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _usageRoot;

    [Token(Token = "0x4013C93")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TMP_Text _usageTextLabel;

    [Token(Token = "0x4013C94")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Image _cpuImage;

    [Token(Token = "0x4013C95")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Image _gpuImage;

    [Token(Token = "0x4013C96")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Image _ramImage;

    [Token(Token = "0x4013C97")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Color _green;

    [Token(Token = "0x4013C98")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Color _orange;

    [Token(Token = "0x4013C99")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Color _red;

    [Token(Token = "0x4013C9A")]
    [FieldOffset(Offset = "0x118")]
    private readonly Vector2 _offset;

    [Token(Token = "0x60174D1")]
    [Address(RVA = "0x179BA20", Offset = "0x179A420", VA = "0x18179BA20")]
    public void Show(SettingsTooltipData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174D1 token=0x60174D1 RVA=0x179BA20");
    }

    [Token(Token = "0x60174D2")]
    [Address(RVA = "0x179BA70", Offset = "0x179A470", VA = "0x18179BA70", Slot = "17")]
    public override void Display()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174D2 token=0x60174D2 RVA=0x179BA70");
    }

    [Token(Token = "0x60174D3")]
    [Address(RVA = "0x179BB60", Offset = "0x179A560", VA = "0x18179BB60")]
    private void SetOptionData(SettingsTooltipData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174D3 token=0x60174D3 RVA=0x179BB60");
    }

    [Token(Token = "0x60174D4")]
    [Address(RVA = "0x179BEE0", Offset = "0x179A8E0", VA = "0x18179BEE0")]
    private void ValidateUsageProperty(Image image, bool active, Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174D4 token=0x60174D4 RVA=0x179BEE0");
    }

    [Token(Token = "0x60174D5")]
    [Address(RVA = "0x179BF60", Offset = "0x179A960", VA = "0x18179BF60")]
    private Color GetUsageColor(EUsageStyle style)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174D5 token=0x60174D5 RVA=0x179BF60");
    }

    [Token(Token = "0x60174D6")]
    [Address(RVA = "0x179BFB0", Offset = "0x179A9B0", VA = "0x18179BFB0")]
    public SettingsTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174D6 token=0x60174D6 RVA=0x179BFB0");
    }

    [Token(Token = "0x60174D7")]
    [Address(RVA = "0x179BFD0", Offset = "0x179A9D0", VA = "0x18179BFD0")]
    [IteratorStateMachine(typeof(_003C_003CDisplay_003Eg__RebuildLayoutNextFrame_007C13_0_003Ed))]
    [CompilerGenerated]
    private IEnumerator _003CDisplay_003Eg__RebuildLayoutNextFrame_007C13_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174D7 token=0x60174D7 RVA=0x179BFD0");
    }
}
