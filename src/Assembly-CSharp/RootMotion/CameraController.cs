// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion;

[Token(Token = "0x20014A5")]
public class CameraController : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20014A6")]
    public enum UpdateMode
    {
        [Token(Token = "0x4007D6D")]
        Update,

        [Token(Token = "0x4007D6E")]
        FixedUpdate,

        [Token(Token = "0x4007D6F")]
        LateUpdate,
    }

    [Token(Token = "0x4007D52")]
    [FieldOffset(Offset = "0x20")]
    public Transform target;

    [Token(Token = "0x4007D53")]
    [FieldOffset(Offset = "0x28")]
    public UpdateMode updateMode;

    [Token(Token = "0x4007D54")]
    [FieldOffset(Offset = "0x2C")]
    public bool lockCursor;

    [Token(Token = "0x4007D55")]
    [FieldOffset(Offset = "0x2D")]
    public bool smoothFollow;

    [Token(Token = "0x4007D56")]
    [FieldOffset(Offset = "0x30")]
    public float followSpeed;

    [Token(Token = "0x4007D57")]
    [FieldOffset(Offset = "0x34")]
    public float distance;

    [Token(Token = "0x4007D58")]
    [FieldOffset(Offset = "0x38")]
    public float minDistance;

    [Token(Token = "0x4007D59")]
    [FieldOffset(Offset = "0x3C")]
    public float maxDistance;

    [Token(Token = "0x4007D5A")]
    [FieldOffset(Offset = "0x40")]
    public float zoomSpeed;

    [Token(Token = "0x4007D5B")]
    [FieldOffset(Offset = "0x44")]
    public float zoomSensitivity;

    [Token(Token = "0x4007D5C")]
    [FieldOffset(Offset = "0x48")]
    public float rotationSensitivity;

    [Token(Token = "0x4007D5D")]
    [FieldOffset(Offset = "0x4C")]
    public float yMinLimit;

    [Token(Token = "0x4007D5E")]
    [FieldOffset(Offset = "0x50")]
    public float yMaxLimit;

    [Token(Token = "0x4007D5F")]
    [FieldOffset(Offset = "0x54")]
    public Vector3 offset;

    [Token(Token = "0x4007D60")]
    [FieldOffset(Offset = "0x60")]
    public bool rotateAlways;

    [Token(Token = "0x4007D61")]
    [FieldOffset(Offset = "0x61")]
    public bool rotateOnLeftButton;

    [Token(Token = "0x4007D62")]
    [FieldOffset(Offset = "0x62")]
    public bool rotateOnRightButton;

    [Token(Token = "0x4007D63")]
    [FieldOffset(Offset = "0x63")]
    public bool rotateOnMiddleButton;

    [Token(Token = "0x4007D64")]
    [FieldOffset(Offset = "0x64")]
    [CompilerGenerated]
    private float x__BackingField;

    [Token(Token = "0x4007D65")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private float y__BackingField;

    [Token(Token = "0x4007D66")]
    [FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private float distanceTarget__BackingField;

    [Token(Token = "0x4007D67")]
    [FieldOffset(Offset = "0x70")]
    private Vector3 targetDistance;

    [Token(Token = "0x4007D68")]
    [FieldOffset(Offset = "0x7C")]
    private Vector3 position;

    [Token(Token = "0x4007D69")]
    [FieldOffset(Offset = "0x88")]
    private Quaternion rotation;

    [Token(Token = "0x4007D6A")]
    [FieldOffset(Offset = "0x98")]
    private Vector3 smoothPosition;

    [Token(Token = "0x4007D6B")]
    [FieldOffset(Offset = "0xA8")]
    private Camera cam;

    [Token(Token = "0x170013A2")]
    public float x
    {
        [Token(Token = "0x60084F7")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060084F7 nativeRVA=0x78D420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.x__BackingField;
        }
        [Token(Token = "0x60084F8")]
        [Address(RVA = "0xFBB7E0", Offset = "0xFBA1E0", VA = "0x180FBB7E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060084F8 nativeRVA=0xFBB7E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.x__BackingField = value;
        }
    }

    [Token(Token = "0x170013A3")]
    public float y
    {
        [Token(Token = "0x60084F9")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060084F9 nativeRVA=0xBE6AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.y__BackingField;
        }
        [Token(Token = "0x60084FA")]
        [Address(RVA = "0xFBB7F0", Offset = "0xFBA1F0", VA = "0x180FBB7F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060084FA nativeRVA=0xFBB7F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.y__BackingField = value;
        }
    }

    [Token(Token = "0x170013A4")]
    public float distanceTarget
    {
        [Token(Token = "0x60084FB")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060084FB nativeRVA=0xBE6AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.distanceTarget__BackingField;
        }
        [Token(Token = "0x60084FC")]
        [Address(RVA = "0xFBB800", Offset = "0xFBA200", VA = "0x180FBB800")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060084FC nativeRVA=0xFBB800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.distanceTarget__BackingField = value;
        }
    }

    [Token(Token = "0x170013A5")]
    private float zoomAdd
    {
        [Token(Token = "0x6008504")]
        [Address(RVA = "0x2376910", Offset = "0x2375310", VA = "0x182376910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008504 token=0x6008504 RVA=0x2376910"); }
    }

    [Token(Token = "0x60084FD")]
    [Address(RVA = "0x2375A10", Offset = "0x2374410", VA = "0x182375A10", Slot = "4")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084FD token=0x60084FD RVA=0x2375A10");
    }

    [Token(Token = "0x60084FE")]
    [Address(RVA = "0x2375BC0", Offset = "0x23745C0", VA = "0x182375BC0", Slot = "5")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084FE token=0x60084FE RVA=0x2375BC0");
    }

    [Token(Token = "0x60084FF")]
    [Address(RVA = "0x2375C30", Offset = "0x2374630", VA = "0x182375C30", Slot = "6")]
    protected virtual void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060084FF token=0x60084FF RVA=0x2375C30");
    }

    [Token(Token = "0x6008500")]
    [Address(RVA = "0x2375CA0", Offset = "0x23746A0", VA = "0x182375CA0", Slot = "7")]
    protected virtual void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008500 token=0x6008500 RVA=0x2375CA0");
    }

    [Token(Token = "0x6008501")]
    [Address(RVA = "0x2375D10", Offset = "0x2374710", VA = "0x182375D10")]
    public void UpdateInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008501 token=0x6008501 RVA=0x2375D10");
    }

    [Token(Token = "0x6008502")]
    [Address(RVA = "0x2375F80", Offset = "0x2374980", VA = "0x182375F80")]
    public void UpdateTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008502 token=0x6008502 RVA=0x2375F80");
    }

    [Token(Token = "0x6008503")]
    [Address(RVA = "0x2375FE0", Offset = "0x23749E0", VA = "0x182375FE0")]
    public void UpdateTransform(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008503 token=0x6008503 RVA=0x2375FE0");
    }

    [Token(Token = "0x6008505")]
    [Address(RVA = "0x2376980", Offset = "0x2375380", VA = "0x182376980")]
    private float ClampAngle(float angle, float min, float max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008505 token=0x6008505 RVA=0x2376980");
    }

    [Token(Token = "0x6008506")]
    [Address(RVA = "0x23769C0", Offset = "0x23753C0", VA = "0x1823769C0")]
    public CameraController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008506 token=0x6008506 RVA=0x23769C0");
    }
}
