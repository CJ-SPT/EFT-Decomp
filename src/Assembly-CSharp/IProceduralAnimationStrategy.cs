// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT;
using EFT.Animations;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;

[Token(Token = "0x2000B83")]
public interface IProceduralAnimationStrategy
{
    [Token(Token = "0x60051A8")]
    void ApplyCameraTransformations(ProceduralWeaponAnimation pwa, float dt);

    [Token(Token = "0x60051A9")]
    void ProcessEffectors(ProceduralWeaponAnimation pwa, float deltaTime, int nFixedFrames = 1);

    [Token(Token = "0x60051AA")]
    void ApplyTransformations(ProceduralWeaponAnimation pwa, float dt, bool overrideWeaponTransformParameters);

    [Token(Token = "0x60051AB")]
    void LateTransformations(ProceduralWeaponAnimation pwa, float dt);

    [Token(Token = "0x60051AC")]
    void ApplyFovAdjustments(ProceduralWeaponAnimation proceduralWeaponAnimation, Player player);

    [Token(Token = "0x60051AD")]
    void ResetFovAdjustments(ProceduralWeaponAnimation proceduralWeaponAnimation, Player player);

    [Token(Token = "0x60051AE")]
    void ApplyFovAdjustments(ProceduralWeaponAnimation proceduralWeaponAnimation, ObservedPlayerView player);

    [Token(Token = "0x60051AF")]
    void ResetFovAdjustments(ProceduralWeaponAnimation proceduralWeaponAnimation, ObservedPlayerView player);

    [Token(Token = "0x60051B0")]
    void OpticCalibration(ProceduralWeaponAnimation proceduralWeaponAnimation, bool calibrate);

    [Token(Token = "0x60051B1")]
    float UpdatePossibleTilt(
        ProceduralWeaponAnimation proceduralWeaponAnimation,
        float smoothedCharacterMovementSpeed,
        float smoothedPoseLevel
    );
}
