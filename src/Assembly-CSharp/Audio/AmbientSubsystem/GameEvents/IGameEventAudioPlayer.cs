// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Audio.AmbientSubsystem.GameEvents;

[Token(Token = "0x200129B")]
public interface IGameEventAudioPlayer
{
    [Token(Token = "0x17001266")]
    bool IsRunning
    {
        [Token(Token = "0x6007999")]
        get;
    }

    [Token(Token = "0x600799A")]
    void Run();

    [Token(Token = "0x600799B")]
    void Stop();
}
