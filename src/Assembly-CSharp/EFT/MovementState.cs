// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x2001BE3")]
public class MovementState : BaseMovementState
{
    [Token(Token = "0x400A325")]
    [FieldOffset(Offset = "0x48")]
    protected MovementContext MovementContext;

    [Token(Token = "0x400A326")]
    [FieldOffset(Offset = "0x50")]
    public float NormalizedTime;

    [Token(Token = "0x400A327")]
    [FieldOffset(Offset = "0x54")]
    protected bool StickToGround;

    [Token(Token = "0x400A328")]
    [FieldOffset(Offset = "0x55")]
    public bool PlantMultitool;

    [Token(Token = "0x400A329")]
    [FieldOffset(Offset = "0x58")]
    public float PlantTime;

    [Token(Token = "0x400A32A")]
    [FieldOffset(Offset = "0x0")]
    public static Vector3 G;

    [Token(Token = "0x400A32B")]
    [FieldOffset(Offset = "0xC")]
    public static float G_y;

    [Token(Token = "0x400A32C")]
    [FieldOffset(Offset = "0x5C")]
    protected Vector3? Destination;

    [Token(Token = "0x400A32D")]
    [FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private Vector2 Direction__BackingField;

    [Token(Token = "0x400A32E")]
    [FieldOffset(Offset = "0x74")]
    private Vector3 _currentDownForce;

    [Token(Token = "0x400A32F")]
    [FieldOffset(Offset = "0x80")]
    private Vector3 _motionShortage;

    [Token(Token = "0x400A330")]
    [FieldOffset(Offset = "0x90")]
    private RollingMedian _sqrShortage;

    [Token(Token = "0x400A331")]
    [FieldOffset(Offset = "0x98")]
    private Vector2 _speedRotationDamp;

    [Token(Token = "0x17001BE0")]
    public Vector2 Direction
    {
        [Token(Token = "0x600B8E7")]
        [Address(RVA = "0x8A8DF0", Offset = "0x8A77F0", VA = "0x1808A8DF0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8E7 token=0x600B8E7 RVA=0x8A8DF0"); }
        [Token(Token = "0x600B8E8")]
        [Address(RVA = "0x8A8E10", Offset = "0x8A7810", VA = "0x1808A8E10")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8E8 token=0x600B8E8 RVA=0x8A8E10"); }
    }

    [Token(Token = "0x17001BE1")]
    public override bool DisableRootMotion
    {
        [Token(Token = "0x600B8ED")]
        [Address(RVA = "0x8A9120", Offset = "0x8A7B20", VA = "0x1808A9120", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8ED token=0x600B8ED RVA=0x8A9120"); }
    }

    [Token(Token = "0x17001BE2")]
    protected float FreefallTime
    {
        [Token(Token = "0x600B8F3")]
        [Address(RVA = "0x8A9AD0", Offset = "0x8A84D0", VA = "0x1808A9AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8F3 token=0x600B8F3 RVA=0x8A9AD0"); }
        [Token(Token = "0x600B8F4")]
        [Address(RVA = "0x8A9AF0", Offset = "0x8A84F0", VA = "0x1808A9AF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8F4 token=0x600B8F4 RVA=0x8A9AF0"); }
    }

    [Token(Token = "0x17001BE3")]
    public virtual bool CanLoot
    {
        [Token(Token = "0x600B8FB")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "22")]
        get
        {
            // Reimplemented token=0x0600B8FB nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x600B8E9")]
    [Address(RVA = "0x8A8E20", Offset = "0x8A7820", VA = "0x1808A8E20")]
    public MovementState(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8E9 token=0x600B8E9 RVA=0x8A8E20");
    }

    [Token(Token = "0x600B8EA")]
    [Address(RVA = "0x8A8F50", Offset = "0x8A7950", VA = "0x1808A8F50", Slot = "13")]
    public virtual void ResetInertia()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8EA token=0x600B8EA RVA=0x8A8F50");
    }

    [Token(Token = "0x600B8EB")]
    [Address(RVA = "0x8A8FB0", Offset = "0x8A79B0", VA = "0x1808A8FB0", Slot = "6")]
    public override void OnStateEnter(float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8EB token=0x600B8EB RVA=0x8A8FB0");
    }

    [Token(Token = "0x600B8EC")]
    [Address(RVA = "0x8A8FD0", Offset = "0x8A79D0", VA = "0x1808A8FD0", Slot = "8")]
    public override void OnStateMove(float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8EC token=0x600B8EC RVA=0x8A8FD0");
    }

    [Token(Token = "0x600B8EE")]
    [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140", Slot = "7")]
    public override void OnStateExit(float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8EE token=0x600B8EE RVA=0x8A9140");
    }

    [Token(Token = "0x600B8EF")]
    [Address(RVA = "0x8A9150", Offset = "0x8A7B50", VA = "0x1808A9150", Slot = "14")]
    protected virtual void ManualAnimatorMoveUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8EF token=0x600B8EF RVA=0x8A9150");
    }

    [Token(Token = "0x600B8F0")]
    [Address(RVA = "0x8A91A0", Offset = "0x8A7BA0", VA = "0x1808A91A0", Slot = "15")]
    protected virtual void ProcessRotation(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8F0 token=0x600B8F0 RVA=0x8A91A0");
    }

    [Token(Token = "0x600B8F1")]
    [Address(RVA = "0x8A95C0", Offset = "0x8A7FC0", VA = "0x1808A95C0", Slot = "16")]
    protected virtual void ProcessUpperbodyRotation(float deltaTime, bool isAi)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8F1 token=0x600B8F1 RVA=0x8A95C0");
    }

    [Token(Token = "0x600B8F2")]
    [Address(RVA = "0x8A99C0", Offset = "0x8A83C0", VA = "0x1808A99C0")]
    protected void UpdateRotationSpeed(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8F2 token=0x600B8F2 RVA=0x8A99C0");
    }

    [Token(Token = "0x600B8F5")]
    [Address(RVA = "0x8A9B10", Offset = "0x8A8510", VA = "0x1808A9B10", Slot = "17")]
    protected virtual void LimitMotion(ref Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8F5 token=0x600B8F5 RVA=0x8A9B10");
    }

    [Token(Token = "0x600B8F6")]
    [Address(RVA = "0x8A9B50", Offset = "0x8A8550", VA = "0x1808A9B50", Slot = "18")]
    protected virtual void ApplyGravity(ref Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8F6 token=0x600B8F6 RVA=0x8A9B50");
    }

    [Token(Token = "0x600B8F7")]
    [Address(RVA = "0x8A9B90", Offset = "0x8A8590", VA = "0x1808A9B90")]
    public void CalculateMotionShortage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8F7 token=0x600B8F7 RVA=0x8A9B90");
    }

    [Token(Token = "0x600B8F8")]
    [Address(RVA = "0x8A9CC0", Offset = "0x8A86C0", VA = "0x1808A9CC0", Slot = "19")]
    protected virtual void ApplyMotion(ref Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8F8 token=0x600B8F8 RVA=0x8A9CC0");
    }

    [Token(Token = "0x600B8F9")]
    [Address(RVA = "0x8A9DE0", Offset = "0x8A87E0", VA = "0x1808A9DE0", Slot = "20")]
    protected virtual void ProcessAnimatorMovement(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8F9 token=0x600B8F9 RVA=0x8A9DE0");
    }

    [Token(Token = "0x600B8FA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    protected virtual void BlendMotion(ref Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8FA token=0x600B8FA RVA=0x6C2000");
    }

    [Token(Token = "0x600B8FC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    public virtual void Move(Vector2 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8FC token=0x600B8FC RVA=0x6C2000");
    }

    [Token(Token = "0x600B8FD")]
    [Address(RVA = "0x8AA180", Offset = "0x8A8B80", VA = "0x1808AA180", Slot = "24")]
    public virtual void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8FD token=0x600B8FD RVA=0x8AA180");
    }

    [Token(Token = "0x600B8FE")]
    [Address(RVA = "0x8AA2B0", Offset = "0x8A8CB0", VA = "0x1808AA2B0")]
    public Vector3 ClampRotation(Vector3 deltaRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8FE token=0x600B8FE RVA=0x8AA2B0");
    }

    [Token(Token = "0x600B8FF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    public virtual void Loot(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8FF token=0x600B8FF RVA=0x6C2000");
    }

    [Token(Token = "0x600B900")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "26")]
    public virtual void Pickup(bool enabled, [CanBeNull] Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B900 token=0x600B900 RVA=0x6C2000");
    }

    [Token(Token = "0x600B901")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "27")]
    public virtual void Examine(bool enabled, [CanBeNull] Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B901 token=0x600B901 RVA=0x6C2000");
    }

    [Token(Token = "0x600B902")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "28")]
    public virtual void OnThrow(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B902 token=0x600B902 RVA=0x6C2000");
    }

    [Token(Token = "0x600B903")]
    [Address(RVA = "0x8AA410", Offset = "0x8A8E10", VA = "0x1808AA410", Slot = "29")]
    public virtual void OnReload(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B903 token=0x600B903 RVA=0x8AA410");
    }

    [Token(Token = "0x600B904")]
    [Address(RVA = "0x8AA410", Offset = "0x8A8E10", VA = "0x1808AA410", Slot = "30")]
    public virtual void OnInventory(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B904 token=0x600B904 RVA=0x8AA410");
    }

    [Token(Token = "0x600B905")]
    [Address(RVA = "0x8AA440", Offset = "0x8A8E40", VA = "0x1808AA440", Slot = "31")]
    public virtual void ChangePose(float poseDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B905 token=0x600B905 RVA=0x8AA440");
    }

    [Token(Token = "0x600B906")]
    [Address(RVA = "0x8AA470", Offset = "0x8A8E70", VA = "0x1808AA470", Slot = "32")]
    public virtual void ChangeSpeed(float speedDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B906 token=0x600B906 RVA=0x8AA470");
    }

    [Token(Token = "0x600B907")]
    [Address(RVA = "0x8AA4E0", Offset = "0x8A8EE0", VA = "0x1808AA4E0", Slot = "33")]
    public virtual void SetBlindFireAnim(float blindFire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B907 token=0x600B907 RVA=0x8AA4E0");
    }

    [Token(Token = "0x600B908")]
    [Address(RVA = "0x8AA510", Offset = "0x8A8F10", VA = "0x1808AA510", Slot = "34")]
    public virtual void SetTilt(float tilt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B908 token=0x600B908 RVA=0x8AA510");
    }

    [Token(Token = "0x600B909")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "35")]
    public virtual void Kick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B909 token=0x600B909 RVA=0x6C2000");
    }

    [Token(Token = "0x600B90A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "36")]
    public virtual void Jump()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B90A token=0x600B90A RVA=0x6C2000");
    }

    [Token(Token = "0x600B90B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "37")]
    public virtual void Vaulting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B90B token=0x600B90B RVA=0x6C2000");
    }

    [Token(Token = "0x600B90C")]
    [Address(RVA = "0x8AA780", Offset = "0x8A9180", VA = "0x1808AA780", Slot = "38")]
    public virtual void Prone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B90C token=0x600B90C RVA=0x8AA780");
    }

    [Token(Token = "0x600B90D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "39")]
    public virtual void Plant(bool enabled, bool multitool, float plantTime, Action<bool> action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B90D token=0x600B90D RVA=0x6C2000");
    }

    [Token(Token = "0x600B90E")]
    [Address(RVA = "0x8AA880", Offset = "0x8A9280", VA = "0x1808AA880", Slot = "40")]
    public virtual void EnableSprint(bool enable, bool isToggle = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B90E token=0x600B90E RVA=0x8AA880");
    }

    [Token(Token = "0x600B90F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "41")]
    public virtual void EnableBreath(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B90F token=0x600B90F RVA=0x6C2000");
    }

    [Token(Token = "0x600B910")]
    [Address(RVA = "0x8AA980", Offset = "0x8A9380", VA = "0x1808AA980")]
    public void StartDoorInteraction(WorldInteractiveObject interactive, InteractionResult interactionResult, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B910 token=0x600B910 RVA=0x8AA980");
    }

    [Token(Token = "0x600B911")]
    [Address(RVA = "0x8AA9C0", Offset = "0x8A93C0", VA = "0x1808AA9C0", Slot = "42")]
    public virtual void ExecuteDoorInteraction(
        WorldInteractiveObject interactive,
        InteractionResult interactionResult,
        [CanBeNull] Action callback,
        Player user
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B911 token=0x600B911 RVA=0x8AA9C0");
    }

    [Token(Token = "0x600B912")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    public virtual void SetStep(int step)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B912 token=0x600B912 RVA=0x6C2000");
    }

    [Token(Token = "0x600B913")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "44")]
    public virtual void Cancel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B913 token=0x600B913 RVA=0x6C2000");
    }

    [Token(Token = "0x600B914")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "45")]
    public virtual void OnInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B914 token=0x600B914 RVA=0x6C2000");
    }

    [Token(Token = "0x600B915")]
    [Address(RVA = "0x8AAB50", Offset = "0x8A9550", VA = "0x1808AAB50", Slot = "46")]
    public virtual void BlindFire(int b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B915 token=0x600B915 RVA=0x8AAB50");
    }

    [Token(Token = "0x600B916")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "47")]
    public virtual void DropStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B916 token=0x600B916 RVA=0x6C2000");
    }

    [Token(Token = "0x600B917")]
    [Address(RVA = "0x8AAB80", Offset = "0x8A9580", VA = "0x1808AAB80", Slot = "12")]
    public override void AssignAnimatorPose(AnimatorPose animatorPose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B917 token=0x600B917 RVA=0x8AAB80");
    }

    [Token(Token = "0x600B918")]
    [Address(RVA = "0x8AACC0", Offset = "0x8A96C0", VA = "0x1808AACC0")]
    static MovementState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B918 token=0x600B918 RVA=0x8AACC0");
    }
}
