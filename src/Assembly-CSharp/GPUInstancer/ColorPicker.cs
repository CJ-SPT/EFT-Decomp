// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x200130C")]
public class ColorPicker : MonoBehaviour
{
    [Token(Token = "0x200130D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x40073F1")]
        [FieldOffset(Offset = "0x10")]
        public Texture2D satvalTex;

        [Token(Token = "0x40073F2")]
        [FieldOffset(Offset = "0x18")]
        public Color[] satvalColors;

        [Token(Token = "0x40073F3")]
        [FieldOffset(Offset = "0x20")]
        public float Hue;

        [Token(Token = "0x40073F4")]
        [FieldOffset(Offset = "0x28")]
        public Color[] hueColors;

        [Token(Token = "0x40073F5")]
        [FieldOffset(Offset = "0x30")]
        public Action resetSatValTexture;

        [Token(Token = "0x40073F6")]
        [FieldOffset(Offset = "0x38")]
        public float Saturation;

        [Token(Token = "0x40073F7")]
        [FieldOffset(Offset = "0x3C")]
        public float Value;

        [Token(Token = "0x40073F8")]
        [FieldOffset(Offset = "0x40")]
        public GameObject result;

        [Token(Token = "0x40073F9")]
        [FieldOffset(Offset = "0x48")]
        public ColorPicker _003C_003E4__this;

        [Token(Token = "0x40073FA")]
        [FieldOffset(Offset = "0x50")]
        public GameObject hueGO;

        [Token(Token = "0x40073FB")]
        [FieldOffset(Offset = "0x58")]
        public Action dragH;

        [Token(Token = "0x40073FC")]
        [FieldOffset(Offset = "0x60")]
        public GameObject satvalGO;

        [Token(Token = "0x40073FD")]
        [FieldOffset(Offset = "0x68")]
        public Action dragSV;

        [Token(Token = "0x40073FE")]
        [FieldOffset(Offset = "0x70")]
        public Vector2 hueSz;

        [Token(Token = "0x40073FF")]
        [FieldOffset(Offset = "0x78")]
        public Action applyHue;

        [Token(Token = "0x4007400")]
        [FieldOffset(Offset = "0x80")]
        public Action applySaturationValue;

        [Token(Token = "0x4007401")]
        [FieldOffset(Offset = "0x88")]
        public GameObject hueKnob;

        [Token(Token = "0x4007402")]
        [FieldOffset(Offset = "0x90")]
        public Action idle;

        [Token(Token = "0x4007403")]
        [FieldOffset(Offset = "0x98")]
        public Vector2 satvalSz;

        [Token(Token = "0x4007404")]
        [FieldOffset(Offset = "0xA0")]
        public GameObject satvalKnob;

        [Token(Token = "0x6007BB2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BB2 token=0x6007BB2 RVA=0x6C2000");
        }

        [Token(Token = "0x6007BB3")]
        [Address(RVA = "0x22842D0", Offset = "0x2282CD0", VA = "0x1822842D0")]
        internal void _003CSetup_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BB3 token=0x6007BB3 RVA=0x22842D0");
        }

        [Token(Token = "0x6007BB4")]
        [Address(RVA = "0x22843C0", Offset = "0x2282DC0", VA = "0x1822843C0")]
        internal void _003CSetup_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BB4 token=0x6007BB4 RVA=0x22843C0");
        }

        [Token(Token = "0x6007BB5")]
        [Address(RVA = "0x2284520", Offset = "0x2282F20", VA = "0x182284520")]
        internal void _003CSetup_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BB5 token=0x6007BB5 RVA=0x2284520");
        }

        [Token(Token = "0x6007BB6")]
        [Address(RVA = "0x22848E0", Offset = "0x22832E0", VA = "0x1822848E0")]
        internal void _003CSetup_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BB6 token=0x6007BB6 RVA=0x22848E0");
        }

        [Token(Token = "0x6007BB7")]
        [Address(RVA = "0x22849F0", Offset = "0x22833F0", VA = "0x1822849F0")]
        internal void _003CSetup_003Eb__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BB7 token=0x6007BB7 RVA=0x22849F0");
        }

        [Token(Token = "0x6007BB8")]
        [Address(RVA = "0x2284CB0", Offset = "0x22836B0", VA = "0x182284CB0")]
        internal void _003CSetup_003Eb__5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BB8 token=0x6007BB8 RVA=0x2284CB0");
        }
    }

    [Token(Token = "0x40073ED")]
    [FieldOffset(Offset = "0x20")]
    private Color _color;

    [Token(Token = "0x40073EE")]
    [FieldOffset(Offset = "0x30")]
    private Action<Color> _onValueChange;

    [Token(Token = "0x40073EF")]
    [FieldOffset(Offset = "0x38")]
    private Action _onValueChangeVoid;

    [Token(Token = "0x40073F0")]
    [FieldOffset(Offset = "0x40")]
    private Action _update;

    [Token(Token = "0x17001297")]
    public Color Color
    {
        [Token(Token = "0x6007BA5")]
        [Address(RVA = "0x1167500", Offset = "0x1165F00", VA = "0x181167500")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BA5 token=0x6007BA5 RVA=0x1167500"); }
        [Token(Token = "0x6007BA6")]
        [Address(RVA = "0x22820C0", Offset = "0x2280AC0", VA = "0x1822820C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BA6 token=0x6007BA6 RVA=0x22820C0"); }
    }

    [Token(Token = "0x6007BA7")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public void SetOnValueChangeCallback(Action<Color> onValueChange)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BA7 token=0x6007BA7 RVA=0x7D5EE0");
    }

    [Token(Token = "0x6007BA8")]
    [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
    public void SetOnValueChangeCallback(Action onValueChange)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BA8 token=0x6007BA8 RVA=0x72C160");
    }

    [Token(Token = "0x6007BA9")]
    [Address(RVA = "0x22820E0", Offset = "0x2280AE0", VA = "0x1822820E0")]
    private static void RGBToHSV(Color color, out float h, out float s, out float v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BA9 token=0x6007BA9 RVA=0x22820E0");
    }

    [Token(Token = "0x6007BAA")]
    [Address(RVA = "0x22823A0", Offset = "0x2280DA0", VA = "0x1822823A0")]
    private static bool GetLocalMouse(GameObject go, out Vector2 result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BAA token=0x6007BAA RVA=0x22823A0");
    }

    [Token(Token = "0x6007BAB")]
    [Address(RVA = "0x22828B0", Offset = "0x22812B0", VA = "0x1822828B0")]
    private static Vector2 GetWidgetSize(GameObject go)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BAB token=0x6007BAB RVA=0x22828B0");
    }

    [Token(Token = "0x6007BAC")]
    [Address(RVA = "0x2282A00", Offset = "0x2281400", VA = "0x182282A00")]
    private GameObject GO(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BAC token=0x6007BAC RVA=0x2282A00");
    }

    [Token(Token = "0x6007BAD")]
    [Address(RVA = "0x2282A90", Offset = "0x2281490", VA = "0x182282A90")]
    private void Setup(Color inputColor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BAD token=0x6007BAD RVA=0x2282A90");
    }

    [Token(Token = "0x6007BAE")]
    [Address(RVA = "0x22840A0", Offset = "0x2282AA0", VA = "0x1822840A0")]
    public void SetRandomColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BAE token=0x6007BAE RVA=0x22840A0");
    }

    [Token(Token = "0x6007BAF")]
    [Address(RVA = "0x2284250", Offset = "0x2282C50", VA = "0x182284250")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BAF token=0x6007BAF RVA=0x2284250");
    }

    [Token(Token = "0x6007BB0")]
    [Address(RVA = "0x871AA0", Offset = "0x8704A0", VA = "0x180871AA0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BB0 token=0x6007BB0 RVA=0x871AA0");
    }

    [Token(Token = "0x6007BB1")]
    [Address(RVA = "0x2284280", Offset = "0x2282C80", VA = "0x182284280")]
    public ColorPicker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BB1 token=0x6007BB1 RVA=0x2284280");
    }
}
