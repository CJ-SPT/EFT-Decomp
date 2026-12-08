// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B46")]
public class AGSMachineryBones : MonoBehaviour
{
    [Token(Token = "0x40043B0")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Transform _target;

    [Token(Token = "0x40043B1")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Transform _lever;

    [Token(Token = "0x40043B2")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Transform _verticalPart;

    [Token(Token = "0x40043B3")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Transform _scope;

    [Token(Token = "0x17000C58")]
    public Transform Target
    {
        [Token(Token = "0x6004FF9")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06004FF9 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._target;
        }
    }

    [Token(Token = "0x17000C59")]
    public Transform Lever
    {
        [Token(Token = "0x6004FFA")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06004FFA nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lever;
        }
    }

    [Token(Token = "0x17000C5A")]
    public Transform VerticalPart
    {
        [Token(Token = "0x6004FFB")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06004FFB nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._verticalPart;
        }
    }

    [Token(Token = "0x17000C5B")]
    public Transform Scope
    {
        [Token(Token = "0x6004FFC")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06004FFC nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._scope;
        }
    }

    [Token(Token = "0x6004FFD")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public AGSMachineryBones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004FFD token=0x6004FFD RVA=0x6C3700");
    }
}
