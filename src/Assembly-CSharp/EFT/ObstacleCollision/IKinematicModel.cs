// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ObstacleCollision;

[Token(Token = "0x200297D")]
public interface IKinematicModel
{
    [Token(Token = "0x1700270C")]
    Vector3 Velocity
    {
        [Token(Token = "0x6010226")]
        get;
    }

    [Token(Token = "0x1700270D")]
    Vector3 Acceleration
    {
        [Token(Token = "0x6010227")]
        get;
    }

    [Token(Token = "0x1700270E")]
    Vector3 NormalizedDirection
    {
        [Token(Token = "0x6010228")]
        get;
    }

    [Token(Token = "0x6010229")]
    void Tick();
}
