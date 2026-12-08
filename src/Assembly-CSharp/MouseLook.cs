// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B56")]
public class MouseLook : MonoBehaviour
{
    [Token(Token = "0x2000B57")]
    public enum InputAxisEnum
    {
        [Token(Token = "0x4004402")]
        X,

        [Token(Token = "0x4004403")]
        Y,
    }

    [Token(Token = "0x40043F8")]
    [FieldOffset(Offset = "0x20")]
    public float MaximumY;

    [Token(Token = "0x40043F9")]
    [FieldOffset(Offset = "0x24")]
    public float MinimumY;

    [Token(Token = "0x40043FA")]
    [FieldOffset(Offset = "0x28")]
    public Vector3 Axis;

    [Token(Token = "0x40043FB")]
    [FieldOffset(Offset = "0x38")]
    public Transform Root;

    [Token(Token = "0x40043FC")]
    [FieldOffset(Offset = "0x40")]
    public float SensitivityY;

    [Token(Token = "0x40043FD")]
    [FieldOffset(Offset = "0x44")]
    public InputAxisEnum InputAxis;

    [Token(Token = "0x40043FE")]
    [FieldOffset(Offset = "0x48")]
    private Quaternion _originalRotation;

    [Token(Token = "0x40043FF")]
    [FieldOffset(Offset = "0x58")]
    public bool UseLocalUpdate;

    [Token(Token = "0x4004400")]
    [FieldOffset(Offset = "0x5C")]
    private float _rotationY;

    [Token(Token = "0x17000C62")]
    public float RotationY
    {
        [Token(Token = "0x6005060")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x06005060 nativeRVA=0xBE6B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rotationY;
        }
    }

    [Token(Token = "0x6005061")]
    [Address(RVA = "0x1E868F0", Offset = "0x1E852F0", VA = "0x181E868F0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005061 token=0x6005061 RVA=0x1E868F0");
    }

    [Token(Token = "0x6005062")]
    [Address(RVA = "0x1E869E0", Offset = "0x1E853E0", VA = "0x181E869E0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005062 token=0x6005062 RVA=0x1E869E0");
    }

    [Token(Token = "0x6005063")]
    [Address(RVA = "0x1E869F0", Offset = "0x1E853F0", VA = "0x181E869F0")]
    public void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005063 token=0x6005063 RVA=0x1E869F0");
    }

    [Token(Token = "0x6005064")]
    [Address(RVA = "0x1DBB970", Offset = "0x1DBA370", VA = "0x181DBB970")]
    public static float ClampAngle(float angle, float min, float max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005064 token=0x6005064 RVA=0x1DBB970");
    }

    [Token(Token = "0x6005065")]
    [Address(RVA = "0x1E86D40", Offset = "0x1E85740", VA = "0x181E86D40")]
    public MouseLook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005065 token=0x6005065 RVA=0x1E86D40");
    }
}
