// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200012E")]
public class CoverPointDefenceInfo
{
    [Token(Token = "0x4000720")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private float _defenceLevel;

    [Token(Token = "0x4000721")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private int distanceCheckSum;

    [Token(Token = "0x1700021D")]
    public float DefenceLevel
    {
        [Token(Token = "0x60007C5")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        get
        {
            // Reimplemented token=0x060007C5 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._defenceLevel;
        }
    }

    [Token(Token = "0x1700021E")]
    public int DangerCoeff
    {
        [Token(Token = "0x60007C6")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        get
        {
            // Reimplemented token=0x060007C6 nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.distanceCheckSum;
        }
    }

    [Token(Token = "0x60007C7")]
    [Address(RVA = "0x1B589F0", Offset = "0x1B573F0", VA = "0x181B589F0")]
    public CoverPointDefenceInfo(int defLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007C7 token=0x60007C7 RVA=0x1B589F0");
    }

    [Token(Token = "0x60007C8")]
    [Address(RVA = "0x1B58A10", Offset = "0x1B57410", VA = "0x181B58A10")]
    public CoverPointDefenceInfo(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007C8 token=0x60007C8 RVA=0x1B58A10");
    }

    [Token(Token = "0x60007C9")]
    [Address(RVA = "0x1B58DD0", Offset = "0x1B577D0", VA = "0x181B58DD0")]
    public void OverrideData(float defenceLevel, int dangerCoeff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007C9 token=0x60007C9 RVA=0x1B58DD0");
    }

    [Token(Token = "0x60007CA")]
    [Address(RVA = "0x1B58DE0", Offset = "0x1B577E0", VA = "0x181B58DE0")]
    public bool IsSafe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007CA token=0x60007CA RVA=0x1B58DE0");
    }

    [Token(Token = "0x60007CB")]
    [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
    public void SetDefenceLevel(float deffCoeff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007CB token=0x60007CB RVA=0x7262C0");
    }
}
