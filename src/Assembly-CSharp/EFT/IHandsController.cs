// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Comfort.Common;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B05")]
public interface IHandsController
{
    [Token(Token = "0x17001AA2")]
    Item Item
    {
        [Token(Token = "0x600B163")]
        get;
    }

    [Token(Token = "0x17001AA3")]
    bool Destroyed
    {
        [Token(Token = "0x600B164")]
        get;
    }

    [Token(Token = "0x17001AA4")]
    bool IsAiming
    {
        [Token(Token = "0x600B165")]
        get;
    }

    [Token(Token = "0x17001AA5")]
    float AimingSensitivity
    {
        [Token(Token = "0x600B166")]
        get;
    }

    [Token(Token = "0x17001AA6")]
    TransformLinks HandsHierarchy
    {
        [Token(Token = "0x600B167")]
        get;
    }

    [Token(Token = "0x17001AA7")]
    FirearmsAnimator FirearmsAnimator
    {
        [Token(Token = "0x600B168")]
        get;
    }

    [Token(Token = "0x600B169")]
    bool CanExecute(IInventoryOperation operation);

    [Token(Token = "0x600B16A")]
    void Execute(IInventoryOperation operation, Callback callback);

    [Token(Token = "0x600B16B")]
    void Pickup(bool p);

    [Token(Token = "0x600B16C")]
    bool SupportPickup();

    [Token(Token = "0x600B16D")]
    void Interact(bool isInteracting, int actionIndex);

    [Token(Token = "0x600B16E")]
    void Loot(bool b);

    [Token(Token = "0x600B16F")]
    bool CanRemove();

    [Token(Token = "0x600B170")]
    bool IsHandsProcessing();

    [Token(Token = "0x600B171")]
    bool IsPlacingBeacon();

    [Token(Token = "0x600B172")]
    bool CanInteract();

    [Token(Token = "0x600B173")]
    bool IsInInteraction();

    [Token(Token = "0x600B174")]
    bool IsInInteractionStrictCheck();

    [Token(Token = "0x600B175")]
    float GetAnimatorFloatParam(int hash);

    [Token(Token = "0x600B176")]
    void ManualLateUpdate(float deltaTime);

    [Token(Token = "0x600B177")]
    void SetInventoryOpened(bool opened);

    [Token(Token = "0x600B178")]
    void OnPlayerDead();

    [Token(Token = "0x600B179")]
    void OnGameSessionEnd();

    [Token(Token = "0x600B17A")]
    void Destroy();

    [Token(Token = "0x600B17B")]
    void ShowGesture(EInteraction gesture);

    [Token(Token = "0x600B17C")]
    void BlindFire(int b);

    [Token(Token = "0x600B17D")]
    bool InCanNotBeInterruptedOperation();
}
