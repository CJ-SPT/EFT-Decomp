// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameRandoms;

[Token(Token = "0x200362D")]
public interface IRandom
{
    [Token(Token = "0x6014C4C")]
    Quaternion GetRandomRotation(int random);

    [Token(Token = "0x6014C4D")]
    float GetRandomFloat(int random);

    [Token(Token = "0x6014C4E")]
    Vector3 GetRandomDirection(int random);

    [Token(Token = "0x6014C4F")]
    float GetNormalDistributedRandomFloat(int random, float mean, float stdDiviation);
}
