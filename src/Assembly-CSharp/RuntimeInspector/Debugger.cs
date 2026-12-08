// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RuntimeInspector;

[Token(Token = "0x2000F2F")]
public class Debugger : MonoBehaviour
{
    [Token(Token = "0x4005EBA")]
    [FieldOffset(Offset = "0x20")]
    public Color BackGroundColor;

    [Token(Token = "0x4005EBB")]
    [FieldOffset(Offset = "0x30")]
    public Color TextColor;

    [Token(Token = "0x4005EBC")]
    [FieldOffset(Offset = "0x40")]
    public Color TypeTextColor;

    [Token(Token = "0x4005EBD")]
    [FieldOffset(Offset = "0x50")]
    public Color SelectedTextColor;

    [Token(Token = "0x4005EBE")]
    [FieldOffset(Offset = "0x60")]
    public Color SelectedBackGroundColor;

    [Token(Token = "0x4005EBF")]
    [FieldOffset(Offset = "0x70")]
    public Texture2D ClassTex;

    [Token(Token = "0x4005EC0")]
    [FieldOffset(Offset = "0x78")]
    public Texture2D FieldTex;

    [Token(Token = "0x4005EC1")]
    [FieldOffset(Offset = "0x80")]
    public Texture2D MethodTex;

    [Token(Token = "0x4005EC2")]
    [FieldOffset(Offset = "0x88")]
    private Rect mainRect;

    [Token(Token = "0x4005EC3")]
    [FieldOffset(Offset = "0x98")]
    private Rect explorerRect;

    [Token(Token = "0x4005EC4")]
    [FieldOffset(Offset = "0xA8")]
    private Rect infoRect;

    [Token(Token = "0x4005EC5")]
    [FieldOffset(Offset = "0x0")]
    private static Vector2 skroll;

    [Token(Token = "0x4005EC6")]
    [FieldOffset(Offset = "0x8")]
    public static Texture2D classTex;

    [Token(Token = "0x4005EC7")]
    [FieldOffset(Offset = "0x10")]
    public static Texture2D fieldTex;

    [Token(Token = "0x4005EC8")]
    [FieldOffset(Offset = "0x18")]
    public static Texture2D methodTex;

    [Token(Token = "0x4005EC9")]
    [FieldOffset(Offset = "0x20")]
    public static GUIStyle normal;

    [Token(Token = "0x4005ECA")]
    [FieldOffset(Offset = "0x28")]
    public static GUIStyle selected;

    [Token(Token = "0x4005ECB")]
    [FieldOffset(Offset = "0x30")]
    public static GUIStyle ClassTypeStyle;

    [Token(Token = "0x4005ECC")]
    [FieldOffset(Offset = "0x38")]
    public static GUIStyle ClassTypeStyle2;

    [Token(Token = "0x4005ECD")]
    [FieldOffset(Offset = "0x40")]
    public static GUIStyle ClassTypeStyleSelected;

    [Token(Token = "0x4005ECE")]
    [FieldOffset(Offset = "0x48")]
    public static GUIStyle ColorField;

    [Token(Token = "0x4005ECF")]
    [FieldOffset(Offset = "0x50")]
    private static GUIStyle backGround;

    [Token(Token = "0x4005ED0")]
    [FieldOffset(Offset = "0x58")]
    private static bool mouseDown;

    [Token(Token = "0x4005ED1")]
    [FieldOffset(Offset = "0x60")]
    public static ViewInfo Info;

    [Token(Token = "0x4005ED2")]
    [FieldOffset(Offset = "0x68")]
    public static DWindow Explorer;

    [Token(Token = "0x4005ED3")]
    [FieldOffset(Offset = "0x70")]
    private static bool _enableViewDebugger;

    [Token(Token = "0x4005ED4")]
    [FieldOffset(Offset = "0x78")]
    private static Component[] _selectedComponents;

    [Token(Token = "0x60066B3")]
    [Address(RVA = "0x20C9C50", Offset = "0x20C8650", VA = "0x1820C9C50")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066B3 token=0x60066B3 RVA=0x20C9C50");
    }

    [Token(Token = "0x60066B4")]
    [Address(RVA = "0x20C9EA0", Offset = "0x20C88A0", VA = "0x1820C9EA0")]
    private object FindObject(string parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066B4 token=0x60066B4 RVA=0x20C9EA0");
    }

    [Token(Token = "0x60066B5")]
    [Address(RVA = "0x20CA4E0", Offset = "0x20C8EE0", VA = "0x1820CA4E0")]
    private void RunViewDebugger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066B5 token=0x60066B5 RVA=0x20CA4E0");
    }

    [Token(Token = "0x60066B6")]
    [Address(RVA = "0x20CA520", Offset = "0x20C8F20", VA = "0x1820CA520")]
    private void InitStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066B6 token=0x60066B6 RVA=0x20CA520");
    }

    [Token(Token = "0x60066B7")]
    [Address(RVA = "0x20CAFE0", Offset = "0x20C99E0", VA = "0x1820CAFE0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066B7 token=0x60066B7 RVA=0x20CAFE0");
    }

    [Token(Token = "0x60066B8")]
    [Address(RVA = "0x20CAFF0", Offset = "0x20C99F0", VA = "0x1820CAFF0")]
    public static bool LastRectClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066B8 token=0x60066B8 RVA=0x20CAFF0");
    }

    [Token(Token = "0x60066B9")]
    [Address(RVA = "0x20CB1A0", Offset = "0x20C9BA0", VA = "0x1820CB1A0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066B9 token=0x60066B9 RVA=0x20CB1A0");
    }

    [Token(Token = "0x60066BA")]
    [Address(RVA = "0x20CB580", Offset = "0x20C9F80", VA = "0x1820CB580")]
    private void OnGUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066BA token=0x60066BA RVA=0x20CB580");
    }

    [Token(Token = "0x60066BB")]
    [Address(RVA = "0x20CC5C0", Offset = "0x20CAFC0", VA = "0x1820CC5C0")]
    public static void Open(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066BB token=0x60066BB RVA=0x20CC5C0");
    }

    [Token(Token = "0x60066BC")]
    [Address(RVA = "0x20CC860", Offset = "0x20CB260", VA = "0x1820CC860")]
    public static void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066BC token=0x60066BC RVA=0x20CC860");
    }

    [Token(Token = "0x60066BD")]
    [Address(RVA = "0x20CC980", Offset = "0x20CB380", VA = "0x1820CC980")]
    private static Texture2D FillTex(Color color, int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066BD token=0x60066BD RVA=0x20CC980");
    }

    [Token(Token = "0x60066BE")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public Debugger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060066BE token=0x60066BE RVA=0x6C3700");
    }
}
