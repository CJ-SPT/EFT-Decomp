// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Tripwire;

[Token(Token = "0x200246B")]
public interface ITripwireSoundController
{
    [Token(Token = "0x600E5EF")]
    void PlayPlantSound(Vector3 startPos);

    [Token(Token = "0x600E5F0")]
    void PlayPinSound(Vector3 grenadePos);

    [Token(Token = "0x600E5F1")]
    void PlayFuzeSound(Vector3 grenadePos);

    [Token(Token = "0x600E5F2")]
    void PlayCollisionSound(Vector3 grenadePos);
}
