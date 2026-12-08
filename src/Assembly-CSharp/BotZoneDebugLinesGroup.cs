// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000216")]
public class BotZoneDebugLinesGroup
{
    [Token(Token = "0x2000217")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x40009FC")]
        [FieldOffset(Offset = "0x10")]
        public string label;

        [Token(Token = "0x6000B9B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B9B token=0x6000B9B RVA=0x6C2000");
        }

        [Token(Token = "0x6000B9C")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CAddLine_003Eb__0(BotZoneDebugLines p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B9C token=0x6000B9C RVA=0x966AF0");
        }
    }

    [Token(Token = "0x40009F4")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private string _label;

    [Token(Token = "0x40009F5")]
    [FieldOffset(Offset = "0x18")]
    public bool IsDraw;

    [Token(Token = "0x40009F6")]
    [FieldOffset(Offset = "0x1C")]
    public Color Color;

    [Token(Token = "0x40009F7")]
    [FieldOffset(Offset = "0x2C")]
    public Vector3 Offset;

    [Token(Token = "0x40009F8")]
    [FieldOffset(Offset = "0x38")]
    private List<Color> _colors;

    [Token(Token = "0x40009F9")]
    [FieldOffset(Offset = "0x0")]
    private static int _colorIndex;

    [Token(Token = "0x40009FA")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private List<BotZoneDebugLines> _lines;

    [Token(Token = "0x40009FB")]
    [FieldOffset(Offset = "0x48")]
    public int ActiveLinesIndex;

    [Token(Token = "0x170002B7")]
    public string Label
    {
        [Token(Token = "0x6000B92")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06000B92 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._label;
        }
    }

    [Token(Token = "0x170002B8")]
    public List<BotZoneDebugLines> Lines
    {
        [Token(Token = "0x6000B93")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000B93 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lines;
        }
    }

    [Token(Token = "0x170002B9")]
    public BotZoneDebugLines List
    {
        [Token(Token = "0x6000B94")]
        [Address(RVA = "0x1FE31C0", Offset = "0x1FE1BC0", VA = "0x181FE31C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B94 token=0x6000B94 RVA=0x1FE31C0"); }
    }

    [Token(Token = "0x6000B95")]
    [Address(RVA = "0x1FE3250", Offset = "0x1FE1C50", VA = "0x181FE3250")]
    public BotZoneDebugLinesGroup(string label)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B95 token=0x6000B95 RVA=0x1FE3250");
    }

    [Token(Token = "0x6000B96")]
    [Address(RVA = "0x1FE38B0", Offset = "0x1FE22B0", VA = "0x181FE38B0")]
    public string[] GetElementsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B96 token=0x6000B96 RVA=0x1FE38B0");
    }

    [Token(Token = "0x6000B97")]
    [Address(RVA = "0x1FE3B70", Offset = "0x1FE2570", VA = "0x181FE3B70")]
    private Color NextColor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B97 token=0x6000B97 RVA=0x1FE3B70");
    }

    [Token(Token = "0x6000B98")]
    [Address(RVA = "0x1FE3C40", Offset = "0x1FE2640", VA = "0x181FE3C40")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B98 token=0x6000B98 RVA=0x1FE3C40");
    }

    [Token(Token = "0x6000B99")]
    [Address(RVA = "0x1FE3C80", Offset = "0x1FE2680", VA = "0x181FE3C80")]
    public void AddLine(string label, Vector3 pointA, Vector3 pointB)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B99 token=0x6000B99 RVA=0x1FE3C80");
    }

    [Token(Token = "0x6000B9A")]
    [Address(RVA = "0x1FE4100", Offset = "0x1FE2B00", VA = "0x181FE4100")]
    public void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B9A token=0x6000B9A RVA=0x1FE4100");
    }
}
