// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.ObstacleCollision;

[Token(Token = "0x200297F")]
public interface IObstacleCollisionFacade
{
    [Token(Token = "0x6010230")]
    bool CanMove();

    [Token(Token = "0x6010231")]
    void RecalculateCollision(float velocityThreshold);

    [Token(Token = "0x6010232")]
    void Tick();

    [Token(Token = "0x6010233")]
    void Reset();

    [Token(Token = "0x6010234")]
    void Dispose();
}
