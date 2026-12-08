// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.RocketLauncher.Explosion;

[Token(Token = "0x200415F")]
public interface IExplosionSettings
{
    [Token(Token = "0x17003E16")]
    IComputableUnitSettings ComputableUnitSettings
    {
        [Token(Token = "0x6018EA0")]
        get;
    }

    [Token(Token = "0x17003E17")]
    IPhysicalSettings PhysicalSettings
    {
        [Token(Token = "0x6018EA1")]
        get;
    }

    [Token(Token = "0x17003E18")]
    IVisualSettings VisualSettings
    {
        [Token(Token = "0x6018EA2")]
        get;
    }

    [Token(Token = "0x17003E19")]
    IBackBlastSettings BackBlastSettings
    {
        [Token(Token = "0x6018EA3")]
        get;
    }

    [Token(Token = "0x6018E9F")]
    void Initialize(IExplosionSettings settings);
}
