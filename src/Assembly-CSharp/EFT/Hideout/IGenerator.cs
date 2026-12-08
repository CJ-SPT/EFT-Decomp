// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20024D9")]
public interface IGenerator : IHideoutStart
{
    [Token(Token = "0x17002180")]
    bool IsWorking
    {
        [Token(Token = "0x600E7E4")]
        get;
    }

    [Token(Token = "0x140002AC")]
    event Action<IGenerator, bool> OnWorkingStateChanged;

    [Token(Token = "0x600E7E5")]
    bool Work(float deltaTime);

    [Token(Token = "0x600E7E6")]
    void SetSwitchedStatus(bool isOn);
}
