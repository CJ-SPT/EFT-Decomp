// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting;

[Token(Token = "0x2002854")]
public interface IVaultingContext
{
    [Token(Token = "0x1700255C")]
    bool IsGrounded
    {
        [Token(Token = "0x600FC43")]
        get;
    }

    [Token(Token = "0x1700255D")]
    bool IsSprintEnabled
    {
        [Token(Token = "0x600FC44")]
        get;
    }

    [Token(Token = "0x1700255E")]
    bool DisablesVaultingByObstacles
    {
        [Token(Token = "0x600FC45")]
        get;
    }

    [Token(Token = "0x1700255F")]
    Vector3 MovementDirection
    {
        [Token(Token = "0x600FC46")]
        get;
    }

    [Token(Token = "0x17002560")]
    Vector3 PlayerRealForward
    {
        [Token(Token = "0x600FC47")]
        get;
    }

    [Token(Token = "0x17002561")]
    Transform VaultingGridRoot
    {
        [Token(Token = "0x600FC48")]
        get;
    }

    [Token(Token = "0x600FC49")]
    Vector3 VelocityProjectionOnRealForward();

    [Token(Token = "0x600FC4A")]
    void PlayerAnimatorSetObstacleLength(float length);

    [Token(Token = "0x600FC4B")]
    void PlayerAnimatorSetObstacleHeight(float height);

    [Token(Token = "0x600FC4C")]
    float PlayerAnimatorGetObstacleLength();

    [Token(Token = "0x600FC4D")]
    float PlayerAnimatorGetObstacleHeight();

    [Token(Token = "0x600FC4E")]
    void PlayerAnimatorSetIsVaulting(bool isVaulting);

    [Token(Token = "0x600FC4F")]
    bool PlayerAnimatorGetIsVaulting();

    [Token(Token = "0x600FC50")]
    void PlayerAnimatorSetDoVault(bool doVault);

    [Token(Token = "0x600FC51")]
    void PlayerAnimatorSetDoClimb(bool doClimb);

    [Token(Token = "0x600FC52")]
    void PlayerAnimatorSetBehindObstacleRatio(float height);

    [Token(Token = "0x600FC53")]
    void PlayerAnimatorSetAbsoluteForwardVelocity(float absoluteForwardVelocity);

    [Token(Token = "0x600FC54")]
    bool IsAnimatorInTransitionState(int layer);

    [Token(Token = "0x600FC55")]
    bool PlayerAnimatorIsJumpSetted();

    [Token(Token = "0x600FC56")]
    void UpdateVaultingSpeedLimit();
}
