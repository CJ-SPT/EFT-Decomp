// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Audio.Vehicles;

[Token(Token = "0x20010F0")]
public interface IVehicleSoundContext
{
    [Token(Token = "0x6006F77")]
    void SetSpatialBlend(float spatialBlend);

    [Token(Token = "0x6006F78")]
    void SetBaseVolume(float volume);

    [Token(Token = "0x6006F79")]
    void SetMaxSpeed(float speed);

    [Token(Token = "0x6006F7A")]
    void UpdateSpeed(float speed, float dt);

    [Token(Token = "0x6006F7B")]
    void SetPriority(int priority);
}
