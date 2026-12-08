// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x2003371")]
public interface ITriggerEntity
{
    [Token(Token = "0x17003297")]
    IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x6013807")]
        get;
    }

    [Token(Token = "0x17003298")]
    IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x6013808")]
        get;
    }

    [Token(Token = "0x17003299")]
    bool IsClientAuthority
    {
        [Token(Token = "0x601380A")]
        get;
    }

    [Token(Token = "0x1700329A")]
    GameObject GameObject
    {
        [Token(Token = "0x601380B")]
        get;
    }

    [Token(Token = "0x6013809")]
    bool TryRenameId(string oldId, string newId);
}
