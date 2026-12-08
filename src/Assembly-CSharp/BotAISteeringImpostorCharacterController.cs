// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000946")]
public class BotAISteeringImpostorCharacterController : ImpostorCharacterController
{
    [Token(Token = "0x40036A4")]
    [FieldOffset(Offset = "0x90")]
    private Vector3 _steerDirection;

    [Token(Token = "0x40036A5")]
    private const float INCREASAE_RAYCAST_DIST = 0.3f;

    [Token(Token = "0x17000AAD")]
    protected override float _distanceRaycast
    {
        [Token(Token = "0x6004349")]
        [Address(RVA = "0x14B9230", Offset = "0x14B7C30", VA = "0x1814B9230", Slot = "43")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004349 token=0x6004349 RVA=0x14B9230"); }
    }

    [Token(Token = "0x17000AAE")]
    public override bool ShouldStickToGround
    {
        [Token(Token = "0x600434A")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "47")]
        get
        {
            // Reimplemented token=0x0600434A nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000AAF")]
    public override bool UseAsyncMoveValidation
    {
        [Token(Token = "0x600434B")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "44")]
        get
        {
            // Reimplemented token=0x0600434B nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600434C")]
    [Address(RVA = "0x1D706C0", Offset = "0x1D6F0C0", VA = "0x181D706C0")]
    public BotAISteeringImpostorCharacterController(
        bool performMovementValidation,
        CapsuleCollider collider,
        Rigidbody rigidbody,
        IPlayer player,
        float skinWidth,
        LayerMask collisionMask
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600434C token=0x600434C RVA=0x1D706C0");
    }

    [Token(Token = "0x600434D")]
    [Address(RVA = "0x1D706D0", Offset = "0x1D6F0D0", VA = "0x181D706D0", Slot = "46")]
    public override CollisionFlags Move(Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600434D token=0x600434D RVA=0x1D706D0");
    }

    [Token(Token = "0x600434E")]
    [Address(RVA = "0x1AB2450", Offset = "0x1AB0E50", VA = "0x181AB2450", Slot = "45")]
    public override void SetSteerDirection(Vector3 steerDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600434E token=0x600434E RVA=0x1AB2450");
    }
}
