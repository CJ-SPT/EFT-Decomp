// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Serializable]
[Token(Token = "0x2003604")]
public class SniperWeaponView : MonoBehaviour
{
    [Token(Token = "0x40114B9")]
    [FieldOffset(Offset = "0x20")]
    [Header("Rotation Settings")]
    [SerializeField]
    private bool _enableHorizontalRotation;

    [Token(Token = "0x40114BA")]
    [FieldOffset(Offset = "0x21")]
    [SerializeField]
    private bool _enableVerticalRotation;

    [Token(Token = "0x40114BB")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private float _horizontalAvailableRotation;

    [Token(Token = "0x40114BC")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _verticalAvailableRotation;

    [Token(Token = "0x40114BD")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Transform _fireport;

    [Token(Token = "0x40114BE")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Transform _rotationObject;

    [Token(Token = "0x40114BF")]
    [FieldOffset(Offset = "0x40")]
    [Header("VFX")]
    [SerializeField]
    private FirearmsEffects _muzzleFlashEffect;

    [Token(Token = "0x40114C0")]
    [FieldOffset(Offset = "0x48")]
    private Quaternion _baseRotation;

    [Token(Token = "0x40114C1")]
    [FieldOffset(Offset = "0x58")]
    private Vector3 _baseEulerAngles;

    [Token(Token = "0x1700364C")]
    public Transform Fireport
    {
        [Token(Token = "0x6014B91")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06014B91 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fireport;
        }
    }

    [Token(Token = "0x1700364D")]
    public Vector3 Position
    {
        [Token(Token = "0x6014B95")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B95 token=0x6014B95 RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x1700364E")]
    public Quaternion Rotation
    {
        [Token(Token = "0x6014B96")]
        [Address(RVA = "0x13D59B0", Offset = "0x13D43B0", VA = "0x1813D59B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B96 token=0x6014B96 RVA=0x13D59B0"); }
    }

    [Token(Token = "0x6014B92")]
    [Address(RVA = "0x13D53E0", Offset = "0x13D3DE0", VA = "0x1813D53E0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B92 token=0x6014B92 RVA=0x13D53E0");
    }

    [Token(Token = "0x6014B93")]
    [Address(RVA = "0x13D54F0", Offset = "0x13D3EF0", VA = "0x1813D54F0")]
    public void RotateTowardsTarget(Vector3 targetPosition, Quaternion offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B93 token=0x6014B93 RVA=0x13D54F0");
    }

    [Token(Token = "0x6014B94")]
    [Address(RVA = "0x13D58B0", Offset = "0x13D42B0", VA = "0x1813D58B0")]
    public void PlayMuzzleFlash(float sqrDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B94 token=0x6014B94 RVA=0x13D58B0");
    }

    [Token(Token = "0x6014B97")]
    [Address(RVA = "0x13D5A80", Offset = "0x13D4480", VA = "0x1813D5A80")]
    public SniperWeaponView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B97 token=0x6014B97 RVA=0x13D5A80");
    }
}
