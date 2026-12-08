// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.Demos;

[Token(Token = "0x20014C5")]
[RequireComponent(typeof(Animator))]
public class SimpleLocomotion : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20014C6")]
    public enum RotationMode
    {
        [Token(Token = "0x4007E42")]
        Smooth,

        [Token(Token = "0x4007E43")]
        Linear,
    }

    [Token(Token = "0x4007E34")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("The component that updates the camera.")]
    [SerializeField]
    private CameraController cameraController;

    [Token(Token = "0x4007E35")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Acceleration of movement.")]
    [SerializeField]
    private float accelerationTime;

    [Token(Token = "0x4007E36")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip("Turning speed.")]
    [SerializeField]
    private float turnTime;

    [Token(Token = "0x4007E37")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("If true, will run on left shift, if not will walk on left shift.")]
    [SerializeField]
    private bool walkByDefault;

    [Token(Token = "0x4007E38")]
    [FieldOffset(Offset = "0x34")]
    [Tooltip("Smooth or linear rotation.")]
    [SerializeField]
    private RotationMode rotationMode;

    [Token(Token = "0x4007E39")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Procedural motion speed (if not using root motion).")]
    [SerializeField]
    private float moveSpeed;

    [Token(Token = "0x4007E3A")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private bool isGrounded__BackingField;

    [Token(Token = "0x4007E3B")]
    [FieldOffset(Offset = "0x40")]
    private Animator animator;

    [Token(Token = "0x4007E3C")]
    [FieldOffset(Offset = "0x48")]
    private float speed;

    [Token(Token = "0x4007E3D")]
    [FieldOffset(Offset = "0x4C")]
    private float angleVel;

    [Token(Token = "0x4007E3E")]
    [FieldOffset(Offset = "0x50")]
    private float speedVel;

    [Token(Token = "0x4007E3F")]
    [FieldOffset(Offset = "0x54")]
    private Vector3 linearTargetDirection;

    [Token(Token = "0x4007E40")]
    [FieldOffset(Offset = "0x60")]
    private CharacterController characterController;

    [Token(Token = "0x170013B1")]
    public bool isGrounded
    {
        [Token(Token = "0x60085CB")]
        [Address(RVA = "0xBD7B00", Offset = "0xBD6500", VA = "0x180BD7B00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060085CB nativeRVA=0xBD7B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.isGrounded__BackingField;
        }
        [Token(Token = "0x60085CC")]
        [Address(RVA = "0xC1C790", Offset = "0xC1B190", VA = "0x180C1C790")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060085CC nativeRVA=0xC1C790.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.isGrounded__BackingField = value;
        }
    }

    [Token(Token = "0x60085CD")]
    [Address(RVA = "0x238F840", Offset = "0x238E240", VA = "0x18238F840")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085CD token=0x60085CD RVA=0x238F840");
    }

    [Token(Token = "0x60085CE")]
    [Address(RVA = "0x238F970", Offset = "0x238E370", VA = "0x18238F970")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085CE token=0x60085CE RVA=0x238F970");
    }

    [Token(Token = "0x60085CF")]
    [Address(RVA = "0x238FA60", Offset = "0x238E460", VA = "0x18238FA60")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085CF token=0x60085CF RVA=0x238FA60");
    }

    [Token(Token = "0x60085D0")]
    [Address(RVA = "0x238FAE0", Offset = "0x238E4E0", VA = "0x18238FAE0")]
    private void Rotate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085D0 token=0x60085D0 RVA=0x238FAE0");
    }

    [Token(Token = "0x60085D1")]
    [Address(RVA = "0x2390170", Offset = "0x238EB70", VA = "0x182390170")]
    private void Move()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085D1 token=0x60085D1 RVA=0x2390170");
    }

    [Token(Token = "0x60085D2")]
    [Address(RVA = "0x2390770", Offset = "0x238F170", VA = "0x182390770")]
    private Vector3 GetInputVector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085D2 token=0x60085D2 RVA=0x2390770");
    }

    [Token(Token = "0x60085D3")]
    [Address(RVA = "0x2390830", Offset = "0x238F230", VA = "0x182390830")]
    private Vector3 GetInputVectorRaw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085D3 token=0x60085D3 RVA=0x2390830");
    }

    [Token(Token = "0x60085D4")]
    [Address(RVA = "0x23908B0", Offset = "0x238F2B0", VA = "0x1823908B0")]
    public SimpleLocomotion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085D4 token=0x60085D4 RVA=0x23908B0");
    }
}
