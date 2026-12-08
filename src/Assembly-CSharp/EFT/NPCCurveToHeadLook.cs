// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20020B7")]
[DefaultExecutionOrder(1)]
public class NPCCurveToHeadLook : MonoBehaviour
{
    [Token(Token = "0x20020B8")]
    public enum ForwardAxis
    {
        [Token(Token = "0x400BD62")]
        PositiveX,

        [Token(Token = "0x400BD63")]
        NegativeX,

        [Token(Token = "0x400BD64")]
        PositiveY,

        [Token(Token = "0x400BD65")]
        NegativeY,

        [Token(Token = "0x400BD66")]
        PositiveZ,

        [Token(Token = "0x400BD67")]
        NegativeZ,
    }

    [Token(Token = "0x400BD58")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Animator _animator;

    [Token(Token = "0x400BD59")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Transform _headBone;

    [Token(Token = "0x400BD5A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private string _curveName;

    [Token(Token = "0x400BD5B")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Transform _targetTransform;

    [Token(Token = "0x400BD5C")]
    [FieldOffset(Offset = "0x40")]
    [Header("Rotation Settings")]
    [SerializeField]
    private ForwardAxis _forwardAxis;

    [Token(Token = "0x400BD5D")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    [Range(0f, 180f)]
    private float _maxHorizontalAngle;

    [Token(Token = "0x400BD5E")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [Range(0f, 180f)]
    private float _maxVerticalAngle;

    [Token(Token = "0x400BD5F")]
    [FieldOffset(Offset = "0x4C")]
    private int _curveHash;

    [Token(Token = "0x400BD60")]
    [FieldOffset(Offset = "0x50")]
    private Quaternion _targetRotation;

    [Token(Token = "0x600D337")]
    [Address(RVA = "0xB3A5C0", Offset = "0xB38FC0", VA = "0x180B3A5C0")]
    public void OnEnter(EftGamePlayerOwner owner, Transform cameraTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D337 token=0x600D337 RVA=0xB3A5C0");
    }

    [Token(Token = "0x600D338")]
    [Address(RVA = "0xB3A620", Offset = "0xB39020", VA = "0x180B3A620")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D338 token=0x600D338 RVA=0xB3A620");
    }

    [Token(Token = "0x600D339")]
    [Address(RVA = "0xB3A660", Offset = "0xB39060", VA = "0x180B3A660")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D339 token=0x600D339 RVA=0xB3A660");
    }

    [Token(Token = "0x600D33A")]
    [Address(RVA = "0xB3AD50", Offset = "0xB39750", VA = "0x180B3AD50")]
    private static Quaternion GetLookRotationForAxis(Vector3 direction, ForwardAxis forwardAxis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D33A token=0x600D33A RVA=0xB3AD50");
    }

    [Token(Token = "0x600D33B")]
    [Address(RVA = "0xB3B310", Offset = "0xB39D10", VA = "0x180B3B310")]
    private Quaternion ClampRotation(Quaternion rotation, Quaternion originalRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D33B token=0x600D33B RVA=0xB3B310");
    }

    [Token(Token = "0x600D33C")]
    [Address(RVA = "0xB3B5A0", Offset = "0xB39FA0", VA = "0x180B3B5A0")]
    public NPCCurveToHeadLook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D33C token=0x600D33C RVA=0xB3B5A0");
    }
}
