// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.PrefabSettings;

[Token(Token = "0x20029AE")]
public sealed class TripwireVisual : MonoBehaviour
{
    [Token(Token = "0x400E6A2")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Transform _pivotPosition;

    [Token(Token = "0x400E6A3")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private GameObject _grenadeModel;

    [Token(Token = "0x17002773")]
    public Transform PivotPosition
    {
        [Token(Token = "0x601041E")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0601041E nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pivotPosition;
        }
    }

    [Token(Token = "0x17002774")]
    public GameObject GrenadeModel
    {
        [Token(Token = "0x601041F")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0601041F nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._grenadeModel;
        }
    }

    [Token(Token = "0x6010420")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TripwireVisual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010420 token=0x6010420 RVA=0x6C3700");
    }
}
