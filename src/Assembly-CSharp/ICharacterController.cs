// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000944")]
public interface ICharacterController
{
    [Token(Token = "0x17000A9B")]
    bool isEnabled
    {
        [Token(Token = "0x600431F")]
        get;
        [Token(Token = "0x6004320")]
        set;
    }

    [Token(Token = "0x17000A9C")]
    Vector3 center
    {
        [Token(Token = "0x6004321")]
        get;
        [Token(Token = "0x6004322")]
        set;
    }

    [Token(Token = "0x17000A9D")]
    CollisionFlags collisionFlags
    {
        [Token(Token = "0x6004323")]
        get;
    }

    [Token(Token = "0x17000A9E")]
    bool detectCollisions
    {
        [Token(Token = "0x6004324")]
        get;
        [Token(Token = "0x6004325")]
        set;
    }

    [Token(Token = "0x17000A9F")]
    float height
    {
        [Token(Token = "0x6004326")]
        get;
        [Token(Token = "0x6004327")]
        set;
    }

    [Token(Token = "0x17000AA0")]
    bool isGrounded
    {
        [Token(Token = "0x6004328")]
        get;
    }

    [Token(Token = "0x17000AA1")]
    float skinWidth
    {
        [Token(Token = "0x6004329")]
        get;
        [Token(Token = "0x600432A")]
        set;
    }

    [Token(Token = "0x17000AA2")]
    float radius
    {
        [Token(Token = "0x600432B")]
        get;
        [Token(Token = "0x600432C")]
        set;
    }

    [Token(Token = "0x17000AA3")]
    float slopeLimit
    {
        [Token(Token = "0x600432D")]
        get;
        [Token(Token = "0x600432E")]
        set;
    }

    [Token(Token = "0x17000AA4")]
    float stepOffset
    {
        [Token(Token = "0x600432F")]
        get;
        [Token(Token = "0x6004330")]
        set;
    }

    [Token(Token = "0x17000AA5")]
    Vector3 velocity
    {
        [Token(Token = "0x6004331")]
        get;
    }

    [Token(Token = "0x17000AA6")]
    Rigidbody attachedRigidbody
    {
        [Token(Token = "0x6004332")]
        get;
    }

    [Token(Token = "0x17000AA7")]
    Bounds bounds
    {
        [Token(Token = "0x6004333")]
        get;
    }

    [Token(Token = "0x17000AA8")]
    float contactOffset
    {
        [Token(Token = "0x6004334")]
        get;
        [Token(Token = "0x6004335")]
        set;
    }

    [Token(Token = "0x17000AA9")]
    bool ShouldStickToGround
    {
        [Token(Token = "0x600433C")]
        get;
    }

    [Token(Token = "0x17000AAA")]
    bool SupportDepenetration
    {
        [Token(Token = "0x600433D")]
        get;
    }

    [Token(Token = "0x17000AAB")]
    float SpeedLimit
    {
        [Token(Token = "0x600433F")]
        get;
        [Token(Token = "0x6004340")]
        set;
    }

    [Token(Token = "0x17000AAC")]
    bool IsSpeedLimitWasEnabledAtTheFrame
    {
        [Token(Token = "0x6004341")]
        get;
        [Token(Token = "0x6004342")]
        set;
    }

    [Token(Token = "0x140000C6")]
    event Action<float> OnHeightChanged;

    [Token(Token = "0x6004336")]
    CollisionFlags Move(Vector3 motion, float deltaTime);

    [Token(Token = "0x6004337")]
    bool SimpleMove(Vector3 motion);

    [Token(Token = "0x6004338")]
    void CopyFields(ICharacterController characterController);

    [Token(Token = "0x6004339")]
    void CopyFields(CharacterControllerFootprint footprint);

    [Token(Token = "0x600433A")]
    CharacterControllerFootprint GetFootprint();

    [Token(Token = "0x600433B")]
    Collider GetCollider();

    [Token(Token = "0x600433E")]
    void SetSteerDirection(Vector3 steerDirection);

    [Token(Token = "0x6004345")]
    void SetEnableVerticalDepenetration(bool enable);
}
