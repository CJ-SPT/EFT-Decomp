// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000215")]
public class BotZoneDebugLines
{
    [Token(Token = "0x40009F0")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private string _label;

    [Token(Token = "0x40009F1")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private List<Vector3> lineA;

    [Token(Token = "0x40009F2")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<Vector3> lineB;

    [Token(Token = "0x40009F3")]
    [FieldOffset(Offset = "0x28")]
    public int Count;

    [Token(Token = "0x170002B6")]
    public string Label
    {
        [Token(Token = "0x6000B8D")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06000B8D nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._label;
        }
    }

    [Token(Token = "0x6000B8E")]
    [Address(RVA = "0x1FE2C10", Offset = "0x1FE1610", VA = "0x181FE2C10")]
    public BotZoneDebugLines(string label)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B8E token=0x6000B8E RVA=0x1FE2C10");
    }

    [Token(Token = "0x6000B8F")]
    [Address(RVA = "0x1FE2DC0", Offset = "0x1FE17C0", VA = "0x181FE2DC0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B8F token=0x6000B8F RVA=0x1FE2DC0");
    }

    [Token(Token = "0x6000B90")]
    [Address(RVA = "0x1FE2E20", Offset = "0x1FE1820", VA = "0x181FE2E20")]
    public void AddLine(Vector3 a, Vector3 b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B90 token=0x6000B90 RVA=0x1FE2E20");
    }

    [Token(Token = "0x6000B91")]
    [Address(RVA = "0x1FE2F80", Offset = "0x1FE1980", VA = "0x181FE2F80")]
    public void Draw(bool isDraw, Color color, Vector3 offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B91 token=0x6000B91 RVA=0x1FE2F80");
    }
}
