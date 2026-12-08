// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20008F3")]
public class PlayerMotor : MonoBehaviour
{
    [Token(Token = "0x20008F4")]
    public static class Constants
    {
        [Token(Token = "0x400347D")]
        public const float PRONE_POSE = 0f;

        [Token(Token = "0x400347E")]
        public const float CROUCH_POSE = 0.5f;

        [Token(Token = "0x400347F")]
        public const float STAND_POSE = 1f;

        [Token(Token = "0x4003480")]
        public const float SPEED_MIN = 0f;

        [Token(Token = "0x4003481")]
        public const float SPEED_MAX = 1f;

        [Token(Token = "0x4003482")]
        public const string POSE_LEVEL_PARAM_NAME = "Level";

        [Token(Token = "0x4003483")]
        public const string DIRECTION_X_PARAM_NAME = "Direct_X";

        [Token(Token = "0x4003484")]
        public const string DIRECTION_Y_PARAM_NAME = "Direct_Y";

        [Token(Token = "0x4003485")]
        public const string SPEED_PARAM_NAME = "Speed";
    }

    [Token(Token = "0x4003474")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 LocalVelocity;

    [Token(Token = "0x4003475")]
    [FieldOffset(Offset = "0x30")]
    private RaycastHit _groundHit;

    [Token(Token = "0x4003476")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private float _checkGroundedRayDistance;

    [Token(Token = "0x4003477")]
    [FieldOffset(Offset = "0x68")]
    private Animator _animator;

    [Token(Token = "0x4003478")]
    [FieldOffset(Offset = "0x70")]
    private Vector2 _movementDirection;

    [Token(Token = "0x4003479")]
    [FieldOffset(Offset = "0x78")]
    private float _speed;

    [Token(Token = "0x400347A")]
    [FieldOffset(Offset = "0x7C")]
    private float _poseLevel;

    [Token(Token = "0x400347B")]
    [FieldOffset(Offset = "0x80")]
    private Rigidbody _rigidbody;

    [Token(Token = "0x400347C")]
    [FieldOffset(Offset = "0x88")]
    private float _rotationSpeed;

    [Token(Token = "0x17000A1E")]
    public bool IsGrounded
    {
        [Token(Token = "0x6004093")]
        [Address(RVA = "0x1D3CEC0", Offset = "0x1D3B8C0", VA = "0x181D3CEC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004093 token=0x6004093 RVA=0x1D3CEC0"); }
    }

    [Token(Token = "0x17000A1F")]
    public Vector2 MovementDirection
    {
        [Token(Token = "0x6004094")]
        [Address(RVA = "0x1D3CFA0", Offset = "0x1D3B9A0", VA = "0x181D3CFA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004094 token=0x6004094 RVA=0x1D3CFA0"); }
        [Token(Token = "0x6004095")]
        [Address(RVA = "0x1D3CFC0", Offset = "0x1D3B9C0", VA = "0x181D3CFC0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004095 token=0x6004095 RVA=0x1D3CFC0"); }
    }

    [Token(Token = "0x17000A20")]
    public float PoseLevel
    {
        [Token(Token = "0x6004096")]
        [Address(RVA = "0xBE6AF0", Offset = "0xBE54F0", VA = "0x180BE6AF0")]
        get
        {
            // Reimplemented token=0x06004096 nativeRVA=0xBE6AF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._poseLevel;
        }
        [Token(Token = "0x6004097")]
        [Address(RVA = "0x1D3D080", Offset = "0x1D3BA80", VA = "0x181D3D080")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004097 token=0x6004097 RVA=0x1D3D080"); }
    }

    [Token(Token = "0x17000A21")]
    public float Speed
    {
        [Token(Token = "0x6004098")]
        [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0")]
        get
        {
            // Reimplemented token=0x06004098 nativeRVA=0xBE6AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._speed;
        }
        [Token(Token = "0x6004099")]
        [Address(RVA = "0x1D3D100", Offset = "0x1D3BB00", VA = "0x181D3D100")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004099 token=0x6004099 RVA=0x1D3D100"); }
    }

    [Token(Token = "0x600409A")]
    [Address(RVA = "0x1D3D180", Offset = "0x1D3BB80", VA = "0x181D3D180", Slot = "4")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600409A token=0x600409A RVA=0x1D3D180");
    }

    [Token(Token = "0x600409B")]
    [Address(RVA = "0x1D3D300", Offset = "0x1D3BD00", VA = "0x181D3D300")]
    public void CheckGrounded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600409B token=0x600409B RVA=0x1D3D300");
    }

    [Token(Token = "0x600409C")]
    [Address(RVA = "0x1D3D570", Offset = "0x1D3BF70", VA = "0x181D3D570", Slot = "5")]
    public virtual void Move(Vector2 direction, float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600409C token=0x600409C RVA=0x1D3D570");
    }

    [Token(Token = "0x600409D")]
    [Address(RVA = "0x1D3D650", Offset = "0x1D3C050", VA = "0x181D3D650")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600409D token=0x600409D RVA=0x1D3D650");
    }

    [Token(Token = "0x600409E")]
    [Address(RVA = "0x1D3D660", Offset = "0x1D3C060", VA = "0x181D3D660")]
    public void SetYaw(float yaw)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600409E token=0x600409E RVA=0x1D3D660");
    }

    [Token(Token = "0x600409F")]
    [Address(RVA = "0x1D3D9B0", Offset = "0x1D3C3B0", VA = "0x181D3D9B0")]
    protected Vector3 ConvertToWorldXZCoordintaes(Vector3 vector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600409F token=0x600409F RVA=0x1D3D9B0");
    }

    [Token(Token = "0x60040A0")]
    [Address(RVA = "0x1D3DD50", Offset = "0x1D3C750", VA = "0x181D3DD50")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040A0 token=0x60040A0 RVA=0x1D3DD50");
    }

    [Token(Token = "0x60040A1")]
    [Address(RVA = "0x1D3E040", Offset = "0x1D3CA40", VA = "0x181D3E040")]
    private void OnGUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040A1 token=0x60040A1 RVA=0x1D3E040");
    }

    [Token(Token = "0x60040A2")]
    [Address(RVA = "0x1D3E2B0", Offset = "0x1D3CCB0", VA = "0x181D3E2B0")]
    public PlayerMotor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040A2 token=0x60040A2 RVA=0x1D3E2B0");
    }
}
