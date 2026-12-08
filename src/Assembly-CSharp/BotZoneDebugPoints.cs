// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000218")]
public class BotZoneDebugPoints
{
    [Token(Token = "0x40009FD")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private string _label;

    [Token(Token = "0x40009FE")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private List<Vector3> Points;

    [Token(Token = "0x40009FF")]
    [FieldOffset(Offset = "0x20")]
    public int Count;

    [Token(Token = "0x170002BA")]
    public string Label
    {
        [Token(Token = "0x6000B9D")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06000B9D nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._label;
        }
    }

    [Token(Token = "0x6000B9E")]
    [Address(RVA = "0x1FE41D0", Offset = "0x1FE2BD0", VA = "0x181FE41D0")]
    public BotZoneDebugPoints(string label)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B9E token=0x6000B9E RVA=0x1FE41D0");
    }

    [Token(Token = "0x6000B9F")]
    [Address(RVA = "0x1FE42F0", Offset = "0x1FE2CF0", VA = "0x181FE42F0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B9F token=0x6000B9F RVA=0x1FE42F0");
    }

    [Token(Token = "0x6000BA0")]
    [Address(RVA = "0x1FE4340", Offset = "0x1FE2D40", VA = "0x181FE4340")]
    public void AddPoint(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BA0 token=0x6000BA0 RVA=0x1FE4340");
    }

    [Token(Token = "0x6000BA1")]
    [Address(RVA = "0x1FE4410", Offset = "0x1FE2E10", VA = "0x181FE4410")]
    public void Draw(bool isDraw, Color color, Vector3 offset, float radius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BA1 token=0x6000BA1 RVA=0x1FE4410");
    }
}
