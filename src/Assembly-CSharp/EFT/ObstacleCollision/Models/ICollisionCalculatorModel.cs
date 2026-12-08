// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.ObstacleCollision.Models;

[Token(Token = "0x2002981")]
public interface ICollisionCalculatorModel
{
    [Token(Token = "0x17002710")]
    bool CanMove
    {
        [Token(Token = "0x601023D")]
        get;
    }

    [Token(Token = "0x601023E")]
    void Recalculate(float velocityThreshold);

    [Token(Token = "0x601023F")]
    void TryUnlock();

    [Token(Token = "0x6010240")]
    void Reset();
}
