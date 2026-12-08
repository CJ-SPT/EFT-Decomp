// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002CCD")]
public interface IStimulator : IHealthEffect, IInitializable, IDesirable, IStackableFromDifferentTemplates
{
    [Token(Token = "0x17002AAB")]
    IStimulatorBuff[] ActiveBuffs
    {
        [Token(Token = "0x60115A0")]
        get;
    }
}
