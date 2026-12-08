// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.WeaponMounting;

[Token(Token = "0x200282B")]
public interface IMountingMovementSettings
{
    [Token(Token = "0x170024CF")]
    float MaxVerticalMountAngle
    {
        [Token(Token = "0x600FACB")]
        get;
        [Token(Token = "0x600FACC")]
        set;
    }

    [Token(Token = "0x170024D0")]
    Vector2 PitchLimitVertical
    {
        [Token(Token = "0x600FACD")]
        get;
        [Token(Token = "0x600FACE")]
        set;
    }

    [Token(Token = "0x170024D1")]
    Vector2 PitchLimitHorizontal
    {
        [Token(Token = "0x600FACF")]
        get;
        [Token(Token = "0x600FAD0")]
        set;
    }

    [Token(Token = "0x170024D2")]
    Vector2 PitchLimitHorizontalBipod
    {
        [Token(Token = "0x600FAD1")]
        get;
        [Token(Token = "0x600FAD2")]
        set;
    }

    [Token(Token = "0x170024D3")]
    float MaxApproachTime
    {
        [Token(Token = "0x600FAD3")]
        get;
        [Token(Token = "0x600FAD4")]
        set;
    }

    [Token(Token = "0x170024D4")]
    float MinApproachTime
    {
        [Token(Token = "0x600FAD5")]
        get;
        [Token(Token = "0x600FAD6")]
        set;
    }

    [Token(Token = "0x170024D5")]
    float ExitTime
    {
        [Token(Token = "0x600FAD7")]
        get;
        [Token(Token = "0x600FAD8")]
        set;
    }

    [Token(Token = "0x170024D6")]
    float RotationSpeedClamp
    {
        [Token(Token = "0x600FAD9")]
        get;
        [Token(Token = "0x600FADA")]
        set;
    }

    [Token(Token = "0x170024D7")]
    float SensitivityMultiplier
    {
        [Token(Token = "0x600FADB")]
        get;
        [Token(Token = "0x600FADC")]
        set;
    }

    [Token(Token = "0x170024D8")]
    float TiltPositionOffset
    {
        [Token(Token = "0x600FADD")]
        get;
    }

    [Token(Token = "0x170024D9")]
    float ApproachTimeDeltaAngleModifier
    {
        [Token(Token = "0x600FADE")]
        get;
        [Token(Token = "0x600FADF")]
        set;
    }

    [Token(Token = "0x170024DA")]
    float MaxPitchLimitExcess
    {
        [Token(Token = "0x600FAE0")]
        get;
        [Token(Token = "0x600FAE1")]
        set;
    }

    [Token(Token = "0x170024DB")]
    float MaxYawLimitExcess
    {
        [Token(Token = "0x600FAE2")]
        get;
        [Token(Token = "0x600FAE3")]
        set;
    }

    [Token(Token = "0x170024DC")]
    float MountingCameraSpeed
    {
        [Token(Token = "0x600FAE4")]
        get;
        [Token(Token = "0x600FAE5")]
        set;
    }

    [Token(Token = "0x170024DD")]
    float MountingSwayFactorModifier
    {
        [Token(Token = "0x600FAE6")]
        get;
        [Token(Token = "0x600FAE7")]
        set;
    }
}
