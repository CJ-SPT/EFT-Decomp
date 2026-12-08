// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Threading.Tasks;
using Il2CppDummyDll;

[Token(Token = "0x2000C27")]
public interface ISeasonsMaterial
{
    [Token(Token = "0x6005592")]
    Task LoadSummer();

    [Token(Token = "0x6005593")]
    Task LoadWinter();

    [Token(Token = "0x6005594")]
    Task LoadSpring();

    [Token(Token = "0x6005595")]
    Task LoadSpringEarly();

    [Token(Token = "0x6005596")]
    Task LoadAutumn();

    [Token(Token = "0x6005597")]
    Task LoadAutumnLate();

    [Token(Token = "0x6005598")]
    void Fix();

    [Token(Token = "0x6005599")]
    void Unload();
}
