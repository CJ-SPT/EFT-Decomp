// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.GameTriggers;

[Token(Token = "0x2003386")]
public interface ITriggerSource
{
    [Token(Token = "0x170032B0")]
    bool IsClientAuthority
    {
        [Token(Token = "0x601388A")]
        get;
    }

    [Token(Token = "0x6013889")]
    IEnumerable<string> GetTriggers();

    [Token(Token = "0x601388B")]
    bool TryRename(string oldTriggerId, string newTriggerId);
}
