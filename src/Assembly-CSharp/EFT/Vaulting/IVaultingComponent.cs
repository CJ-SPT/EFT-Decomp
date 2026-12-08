// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Vaulting;

[Token(Token = "0x2002848")]
public interface IVaultingComponent
{
    [Token(Token = "0x600FBEA")]
    void DoVaultingTick();

    [Token(Token = "0x600FBEB")]
    bool TryVaulting();

    [Token(Token = "0x600FBEC")]
    bool CanDamageLegs(EVaultingStrategy strategy);

    [Token(Token = "0x600FBED")]
    bool CanDamageLeftHand(EVaultingStrategy strategy);

    [Token(Token = "0x600FBEE")]
    bool CanDamageRightHand(EVaultingStrategy strategy);
}
