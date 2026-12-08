// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EB0")]
internal class GUIProgressBar
{
    [Token(Token = "0x4005B02")]
    [FieldOffset(Offset = "0x10")]
    private Texture _backGround;

    [Token(Token = "0x4005B03")]
    [FieldOffset(Offset = "0x18")]
    private Texture _foreGround;

    [Token(Token = "0x4005B04")]
    [FieldOffset(Offset = "0x20")]
    private float _value;

    [Token(Token = "0x4005B05")]
    [FieldOffset(Offset = "0x24")]
    private Rect _screenPos;

    [Token(Token = "0x4005B06")]
    [FieldOffset(Offset = "0x34")]
    private Rect _backGroundRect;

    [Token(Token = "0x4005B07")]
    [FieldOffset(Offset = "0x44")]
    private Rect _foreGroundRect;

    [Token(Token = "0x4005B08")]
    [FieldOffset(Offset = "0x54")]
    private Rect _foreGroundUv;

    [Token(Token = "0x4005B09")]
    [FieldOffset(Offset = "0x64")]
    private Vector2 _scale;

    [Token(Token = "0x17000F6F")]
    public Texture BackGround
    {
        [Token(Token = "0x60063EA")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x060063EA nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._backGround;
        }
        [Token(Token = "0x60063EB")]
        [Address(RVA = "0x2070870", Offset = "0x206F270", VA = "0x182070870")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063EB token=0x60063EB RVA=0x2070870"); }
    }

    [Token(Token = "0x17000F70")]
    public Texture ForeGround
    {
        [Token(Token = "0x60063EC")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060063EC nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._foreGround;
        }
        [Token(Token = "0x60063ED")]
        [Address(RVA = "0x20709F0", Offset = "0x206F3F0", VA = "0x1820709F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063ED token=0x60063ED RVA=0x20709F0"); }
    }

    [Token(Token = "0x17000F71")]
    public float Value
    {
        [Token(Token = "0x60063EE")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        get
        {
            // Reimplemented token=0x060063EE nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._value;
        }
        [Token(Token = "0x60063EF")]
        [Address(RVA = "0x2070B70", Offset = "0x206F570", VA = "0x182070B70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063EF token=0x60063EF RVA=0x2070B70"); }
    }

    [Token(Token = "0x60063F0")]
    [Address(RVA = "0x2070BF0", Offset = "0x206F5F0", VA = "0x182070BF0")]
    public GUIProgressBar(Texture backGround, Texture foreGround, Vector2 scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063F0 token=0x60063F0 RVA=0x2070BF0");
    }

    [Token(Token = "0x60063F1")]
    [Address(RVA = "0x2070DC0", Offset = "0x206F7C0", VA = "0x182070DC0")]
    private void UpdateSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063F1 token=0x60063F1 RVA=0x2070DC0");
    }

    [Token(Token = "0x60063F2")]
    [Address(RVA = "0x2070E60", Offset = "0x206F860", VA = "0x182070E60")]
    private void Culc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063F2 token=0x60063F2 RVA=0x2070E60");
    }

    [Token(Token = "0x60063F3")]
    [Address(RVA = "0x2070FE0", Offset = "0x206F9E0", VA = "0x182070FE0")]
    public void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063F3 token=0x60063F3 RVA=0x2070FE0");
    }
}
