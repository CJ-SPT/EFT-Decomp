// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.Vehicle;
using Il2CppDummyDll;

[Token(Token = "0x2000854")]
public interface IMoveByPath
{
    [Token(Token = "0x1700097F")]
    PathConfig CurrentPathConfig
    {
        [Token(Token = "0x6003B0E")]
        get;
        [Token(Token = "0x6003B0F")]
        set;
    }

    [Token(Token = "0x17000980")]
    MoveByPathType MoveByPathType
    {
        [Token(Token = "0x6003B10")]
        get;
        [Token(Token = "0x6003B11")]
        set;
    }

    [Token(Token = "0x6003B12")]
    void Initialization(MapPathConfig mapPathsConfig);

    [Token(Token = "0x6003B13")]
    void SpawnInPoint(int index);

    [Token(Token = "0x6003B14")]
    void MoveEnable();

    [Token(Token = "0x6003B15")]
    void MoveDisable();

    [Token(Token = "0x6003B16")]
    void MoveToDestination(string destinationID);

    [Token(Token = "0x6003B17")]
    void MovePauseOn(float pauseDuration);

    [Token(Token = "0x6003B18")]
    void MovePauseOff();

    [Token(Token = "0x6003B19")]
    void MoveProcess();

    [Token(Token = "0x6003B1A")]
    void PauseProcess();

    [Token(Token = "0x6003B1B")]
    void Reset();
}
