// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Utilities;

[Token(Token = "0x20027B7")]
public class XCoordRotation : MonoBehaviour
{
    [Token(Token = "0x400DE40")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _rotationSpeed;

    [Token(Token = "0x400DE41")]
    [FieldOffset(Offset = "0x28")]
    private Transform _rotator;

    [Token(Token = "0x400DE42")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float CurrentYaw__BackingField;

    [Token(Token = "0x17002440")]
    public float CurrentYaw
    {
        [Token(Token = "0x600F83B")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F83B nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentYaw__BackingField;
        }
        [Token(Token = "0x600F83C")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F83C nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentYaw__BackingField = value;
        }
    }

    [Token(Token = "0x600F83D")]
    [Address(RVA = "0xE48190", Offset = "0xE46B90", VA = "0x180E48190")]
    public void Init(Transform model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F83D token=0x600F83D RVA=0xE48190");
    }

    [Token(Token = "0x600F83E")]
    [Address(RVA = "0xE48210", Offset = "0xE46C10", VA = "0x180E48210")]
    public void Rotate(float angle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F83E token=0x600F83E RVA=0xE48210");
    }

    [Token(Token = "0x600F83F")]
    [Address(RVA = "0xE48230", Offset = "0xE46C30", VA = "0x180E48230")]
    public void SetRotation(float yaw)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F83F token=0x600F83F RVA=0xE48230");
    }

    [Token(Token = "0x600F840")]
    [Address(RVA = "0xE48440", Offset = "0xE46E40", VA = "0x180E48440")]
    private float ClampYaw(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F840 token=0x600F840 RVA=0xE48440");
    }

    [Token(Token = "0x600F841")]
    [Address(RVA = "0xE48470", Offset = "0xE46E70", VA = "0x180E48470")]
    public XCoordRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F841 token=0x600F841 RVA=0xE48470");
    }
}
