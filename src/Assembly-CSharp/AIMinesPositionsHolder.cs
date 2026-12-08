// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000269")]
public class AIMinesPositionsHolder : MonoBehaviour
{
    [Token(Token = "0x4000C85")]
    [FieldOffset(Offset = "0x20")]
    public List<AIMinePoint> Mines;

    [Token(Token = "0x4000C86")]
    [FieldOffset(Offset = "0x28")]
    private List<AIMinePoint> _minesSimple;

    [Token(Token = "0x4000C87")]
    [FieldOffset(Offset = "0x30")]
    private List<AIMinePoint> _minesPrewarm;

    [Token(Token = "0x170003BA")]
    public List<AIMinePoint> MinesSimple
    {
        [Token(Token = "0x6000E07")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000E07 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._minesSimple;
        }
    }

    [Token(Token = "0x170003BB")]
    public List<AIMinePoint> MinesForRewarm
    {
        [Token(Token = "0x6000E08")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000E08 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._minesPrewarm;
        }
    }

    [Token(Token = "0x6000E09")]
    [Address(RVA = "0x215C360", Offset = "0x215AD60", VA = "0x18215C360")]
    public void InGameRestore(AICoversData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E09 token=0x6000E09 RVA=0x215C360");
    }

    [Token(Token = "0x6000E0A")]
    [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
    public void SetMines(List<AIMinePoint> minePoints)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E0A token=0x6000E0A RVA=0x710A20");
    }

    [Token(Token = "0x6000E0B")]
    [Address(RVA = "0x215C6D0", Offset = "0x215B0D0", VA = "0x18215C6D0")]
    public AIMinesPositionsHolder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E0B token=0x6000E0B RVA=0x215C6D0");
    }
}
