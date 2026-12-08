// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200039B")]
public class CallEnemyTargetInfo
{
    [Token(Token = "0x40012E3")]
    [FieldOffset(Offset = "0x10")]
    private Vector3? _target;

    [Token(Token = "0x40012E4")]
    [FieldOffset(Offset = "0x20")]
    private int _envId;

    [Token(Token = "0x17000545")]
    public bool HasValue
    {
        [Token(Token = "0x60017F1")]
        [Address(RVA = "0xDB29D0", Offset = "0xDB13D0", VA = "0x180DB29D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017F1 token=0x60017F1 RVA=0xDB29D0"); }
    }

    [Token(Token = "0x17000546")]
    public Vector3 Value
    {
        [Token(Token = "0x60017F2")]
        [Address(RVA = "0xDB2A10", Offset = "0xDB1410", VA = "0x180DB2A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017F2 token=0x60017F2 RVA=0xDB2A10"); }
    }

    [Token(Token = "0x17000547")]
    public int EnvId
    {
        [Token(Token = "0x60017F3")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x060017F3 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._envId;
        }
    }

    [Token(Token = "0x60017F4")]
    [Address(RVA = "0xDB2A70", Offset = "0xDB1470", VA = "0x180DB2A70")]
    public CallEnemyTargetInfo(Vector3 trg, int envId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017F4 token=0x60017F4 RVA=0xDB2A70");
    }

    [Token(Token = "0x60017F5")]
    [Address(RVA = "0xDB2AF0", Offset = "0xDB14F0", VA = "0x180DB2AF0")]
    public CallEnemyTargetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017F5 token=0x60017F5 RVA=0xDB2AF0");
    }
}
