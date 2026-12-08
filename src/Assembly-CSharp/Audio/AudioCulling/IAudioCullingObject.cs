// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AudioCulling;

[Token(Token = "0x200122E")]
public interface IAudioCullingObject
{
    [Token(Token = "0x17001213")]
    EAudibleState CurrentAudibleState
    {
        [Token(Token = "0x60076FE")]
        get;
    }

    [Token(Token = "0x17001214")]
    Vector3 CurrentPosition
    {
        [Token(Token = "0x60076FF")]
        get;
    }

    [Token(Token = "0x17001215")]
    float SqrMaxDistance
    {
        [Token(Token = "0x6007700")]
        get;
    }

    [Token(Token = "0x14000139")]
    event Action<EAudibleState> AudibleStateChanged;

    [Token(Token = "0x6007703")]
    void ChangeAudibleState(EAudibleState state);
}
