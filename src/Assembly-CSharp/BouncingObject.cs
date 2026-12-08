// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20008A5")]
public class BouncingObject : MonoBehaviour
{
    [Token(Token = "0x20008A6")]
    private struct Jump
    {
        [Token(Token = "0x400323D")]
        [FieldOffset(Offset = "0x0")]
        public int index;

        [Token(Token = "0x400323E")]
        [FieldOffset(Offset = "0x4")]
        public Vector3 beginPoint;

        [Token(Token = "0x400323F")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 startVelocity;

        [Token(Token = "0x4003240")]
        [FieldOffset(Offset = "0x1C")]
        public Vector3 acceleration;

        [Token(Token = "0x4003241")]
        [FieldOffset(Offset = "0x28")]
        public float endTime;

        [Token(Token = "0x4003242")]
        [FieldOffset(Offset = "0x2C")]
        public float currentTime;

        [Token(Token = "0x4003243")]
        [FieldOffset(Offset = "0x30")]
        public Vector3 currentPoint;

        [Token(Token = "0x4003244")]
        [FieldOffset(Offset = "0x3C")]
        public Vector3 currentVelocity;

        [Token(Token = "0x4003245")]
        [FieldOffset(Offset = "0x48")]
        public Vector3 nextJumpDirection;

        [Token(Token = "0x4003246")]
        [FieldOffset(Offset = "0x54")]
        public bool useBezier;

        [Token(Token = "0x4003247")]
        [FieldOffset(Offset = "0x58")]
        public Vector3 bezierRaisePoint;

        [Token(Token = "0x4003248")]
        [FieldOffset(Offset = "0x64")]
        public float bezierStartTime;

        [Token(Token = "0x4003249")]
        [FieldOffset(Offset = "0x68")]
        public Vector3 bezierStartPoint;

        [Token(Token = "0x400324A")]
        [FieldOffset(Offset = "0x74")]
        public Vector3 bezierEndPoint;

        [Token(Token = "0x400324B")]
        [FieldOffset(Offset = "0x80")]
        public Collider hitCollider;

        [Token(Token = "0x400324C")]
        private const float _bezierRaisePercent = 0.3f;

        [Token(Token = "0x6003D16")]
        [Address(RVA = "0x1CF58B0", Offset = "0x1CF42B0", VA = "0x181CF58B0")]
        public void Init(int index, Vector3 beginPoint, Vector3 startVelocity, Vector3 acceleration)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D16 token=0x6003D16 RVA=0x1CF58B0");
        }

        [Token(Token = "0x6003D17")]
        [Address(RVA = "0x1CF58F0", Offset = "0x1CF42F0", VA = "0x181CF58F0")]
        public void SetUseBezier(float bezierStartTime, Vector3 startPoint, Vector3 endPoint, float distance)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D17 token=0x6003D17 RVA=0x1CF58F0");
        }

        [Token(Token = "0x6003D18")]
        [Address(RVA = "0x1CF5A30", Offset = "0x1CF4430", VA = "0x181CF5A30")]
        public void SetUseBezier(float bezierStartTime, Vector3 startPoint, Vector3 bezierRaisePoint, Vector3 endPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D18 token=0x6003D18 RVA=0x1CF5A30");
        }

        [Token(Token = "0x6003D19")]
        [Address(RVA = "0x1CF5A70", Offset = "0x1CF4470", VA = "0x181CF5A70")]
        public Vector3 CalculateVelocity(float time)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D19 token=0x6003D19 RVA=0x1CF5A70");
        }

        [Token(Token = "0x6003D1A")]
        [Address(RVA = "0x1CF5AC0", Offset = "0x1CF44C0", VA = "0x181CF5AC0")]
        public Vector3 CalculatePoint(float time, Vector3 currentVelocity)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D1A token=0x6003D1A RVA=0x1CF5AC0");
        }

        [Token(Token = "0x6003D1B")]
        [Address(RVA = "0x1CF5B90", Offset = "0x1CF4590", VA = "0x181CF5B90")]
        public bool Update(ref float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D1B token=0x6003D1B RVA=0x1CF5B90");
        }
    }

    [Token(Token = "0x400322E")]
    [FieldOffset(Offset = "0x20")]
    private float _deltaTimeStep;

    [Token(Token = "0x400322F")]
    [FieldOffset(Offset = "0x24")]
    private LayerMask _castMask;

    [Token(Token = "0x4003230")]
    [FieldOffset(Offset = "0x28")]
    private RaycastHit[] _raycastHits;

    [Token(Token = "0x4003231")]
    [FieldOffset(Offset = "0x30")]
    private int _maxCastCount;

    [Token(Token = "0x4003232")]
    [FieldOffset(Offset = "0x38")]
    private Jump _currentJump;

    [Token(Token = "0x4003233")]
    [FieldOffset(Offset = "0xC0")]
    private float _playMult;

    [Token(Token = "0x4003234")]
    [FieldOffset(Offset = "0xC4")]
    private float _randomReboundSpread;

    [Token(Token = "0x4003235")]
    [FieldOffset(Offset = "0xC8")]
    private float _bounceSpeedMult;

    [Token(Token = "0x4003236")]
    [FieldOffset(Offset = "0xCC")]
    private float _radius;

    [Token(Token = "0x4003237")]
    [FieldOffset(Offset = "0xD0")]
    private int _frameDelta;

    [Token(Token = "0x4003238")]
    private const int MIN_FRAME_DELTA = 3;

    [Token(Token = "0x4003239")]
    [FieldOffset(Offset = "0xD4")]
    private bool _showDebug;

    [Token(Token = "0x400323A")]
    [FieldOffset(Offset = "0xD8")]
    private Vector3 _acceleration;

    [Token(Token = "0x400323B")]
    [FieldOffset(Offset = "0xE4")]
    [CompilerGenerated]
    private bool Finished__BackingField;

    [Token(Token = "0x400323C")]
    [FieldOffset(Offset = "0xE8")]
    private Vector3 _lastPosition;

    [Token(Token = "0x170009D6")]
    public bool Finished
    {
        [Token(Token = "0x6003D09")]
        [Address(RVA = "0x1CF4400", Offset = "0x1CF2E00", VA = "0x181CF4400")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003D09 nativeRVA=0x1CF4400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Finished__BackingField;
        }
        [Token(Token = "0x6003D0A")]
        [Address(RVA = "0x1CF4410", Offset = "0x1CF2E10", VA = "0x181CF4410")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06003D0A nativeRVA=0x1CF4410.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Finished__BackingField = value;
        }
    }

    [Token(Token = "0x170009D7")]
    public float VelocitySqrMagnitude
    {
        [Token(Token = "0x6003D0B")]
        [Address(RVA = "0x1CF4420", Offset = "0x1CF2E20", VA = "0x181CF4420")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D0B token=0x6003D0B RVA=0x1CF4420"); }
    }

    [Token(Token = "0x6003D0C")]
    [Address(RVA = "0x1CF4450", Offset = "0x1CF2E50", VA = "0x181CF4450")]
    public void Init(
        Vector3 beginPoint,
        Vector3 velocity,
        float radius,
        float playMult,
        LayerMask castMask,
        int maxCastCount,
        float deltaTimeStep,
        float randomReboundSpread,
        float bounceSpeedMult,
        bool showDebug
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D0C token=0x6003D0C RVA=0x1CF4450");
    }

    [Token(Token = "0x6003D0D")]
    [Address(RVA = "0x1CF46E0", Offset = "0x1CF30E0", VA = "0x181CF46E0")]
    private Jump CreateJump(int index, Vector3 beginPoint, Vector3 velocity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D0D token=0x6003D0D RVA=0x1CF46E0");
    }

    [Token(Token = "0x6003D0E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Conditional("UNITY_EDITOR")]
    private void DebugDrawTrajectory(Jump jump, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D0E token=0x6003D0E RVA=0x6C2000");
    }

    [Token(Token = "0x6003D0F")]
    [Address(RVA = "0x1CF4D40", Offset = "0x1CF3740", VA = "0x181CF4D40")]
    private void Process(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D0F token=0x6003D0F RVA=0x1CF4D40");
    }

    [Token(Token = "0x6003D10")]
    [Address(RVA = "0x1CF5200", Offset = "0x1CF3C00", VA = "0x181CF5200", Slot = "4")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D10 token=0x6003D10 RVA=0x1CF5200");
    }

    [Token(Token = "0x6003D11")]
    [Address(RVA = "0x1CF5320", Offset = "0x1CF3D20", VA = "0x181CF5320")]
    private bool Raycast(Vector3 point, Vector3 direction, float maxDistance, out RaycastHit hit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D11 token=0x6003D11 RVA=0x1CF5320");
    }

    [Token(Token = "0x6003D12")]
    [Address(RVA = "0x1CF5620", Offset = "0x1CF4020", VA = "0x181CF5620", Slot = "5")]
    protected virtual void OnDone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D12 token=0x6003D12 RVA=0x1CF5620");
    }

    [Token(Token = "0x6003D13")]
    [Address(RVA = "0x1CF56B0", Offset = "0x1CF40B0", VA = "0x181CF56B0", Slot = "6")]
    protected virtual void OnBounce(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D13 token=0x6003D13 RVA=0x1CF56B0");
    }

    [Token(Token = "0x6003D14")]
    [Address(RVA = "0x1CF5730", Offset = "0x1CF4130", VA = "0x181CF5730")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D14 token=0x6003D14 RVA=0x1CF5730");
    }

    [Token(Token = "0x6003D15")]
    [Address(RVA = "0x861020", Offset = "0x85FA20", VA = "0x180861020")]
    public BouncingObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D15 token=0x6003D15 RVA=0x861020");
    }
}
