// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.Animations;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A3F")]
public interface IObservedPlayerStateContext
{
    [Token(Token = "0x170027ED")]
    ICharacterController CharacterController
    {
        [Token(Token = "0x60107BD")]
        get;
    }

    [Token(Token = "0x170027EE")]
    Quaternion TargetBodyRotation
    {
        [Token(Token = "0x60107C1")]
        get;
    }

    [Token(Token = "0x170027EF")]
    Vector3 BodyPosition
    {
        [Token(Token = "0x60107C2")]
        get;
    }

    [Token(Token = "0x170027F0")]
    Quaternion BodyRotation
    {
        [Token(Token = "0x60107C3")]
        get;
    }

    [Token(Token = "0x170027F1")]
    bool IsGrounded
    {
        [Token(Token = "0x60107C4")]
        get;
    }

    [Token(Token = "0x170027F2")]
    bool IsInMountedState
    {
        [Token(Token = "0x60107C5")]
        get;
    }

    [Token(Token = "0x170027F3")]
    WorldInteractiveObject InteractionDoor
    {
        [Token(Token = "0x60107CA")]
        get;
    }

    [Token(Token = "0x170027F4")]
    bool InteractionDoorResult
    {
        [Token(Token = "0x60107CB")]
        get;
    }

    [Token(Token = "0x170027F5")]
    Item InteractionDoorKey
    {
        [Token(Token = "0x60107CC")]
        get;
    }

    [Token(Token = "0x170027F6")]
    PlayerAnimator PlayerAnimator
    {
        [Token(Token = "0x60107CD")]
        get;
    }

    [Token(Token = "0x170027F7")]
    FirearmsAnimator FirearmsAnimator
    {
        [Token(Token = "0x60107CE")]
        get;
    }

    [Token(Token = "0x170027F8")]
    ProceduralWeaponAnimation ProceduralWeaponAnimation
    {
        [Token(Token = "0x60107DA")]
        get;
    }

    [Token(Token = "0x60107BE")]
    void OnStateEnter(BaseMovementState nextState);

    [Token(Token = "0x60107BF")]
    void OnStateExit(BaseMovementState state);

    [Token(Token = "0x60107C0")]
    void OnStateMove(BaseMovementState state);

    [Token(Token = "0x60107C6")]
    void SetRotation(Quaternion value);

    [Token(Token = "0x60107C7")]
    void EnableApproached(bool value);

    [Token(Token = "0x60107C8")]
    void EnableKick(bool value);

    [Token(Token = "0x60107C9")]
    void EnableKickSucceed(bool value);

    [Token(Token = "0x60107CF")]
    void CreateKeyInHand(Item key);

    [Token(Token = "0x60107D0")]
    void DestroyKeyInHand();

    [Token(Token = "0x60107D1")]
    void SetIKInteract(GripPose grip);

    [Token(Token = "0x60107D2")]
    float UpdateIKInteract();

    [Token(Token = "0x60107D3")]
    void ClearIKInteract();

    [Token(Token = "0x60107D4")]
    void EnterStationary();

    [Token(Token = "0x60107D5")]
    void UpdateStationaryWeaponPosition();

    [Token(Token = "0x60107D6")]
    void ExitFromStationary();

    [Token(Token = "0x60107D7")]
    void ObservedSetLeftStanceState(bool value);

    [Token(Token = "0x60107D8")]
    void ObservedSetAnimatorLeftStanceToCacheValue();

    [Token(Token = "0x60107D9")]
    void ObservedDisableLeftStanceAnim();
}
