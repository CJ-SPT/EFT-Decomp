// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InputSystem;

[Token(Token = "0x200231A")]
public static class ECommandExtension
{
    [Token(Token = "0x400CA2A")]
    [FieldOffset(Offset = "0x0")]
    private static readonly HashSet<EGameKey> _noPressTypeSelectionKeys;

    [Token(Token = "0x400CA2B")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Dictionary<EGameKey, EPressType> _specificPressTypeKeys;

    [Token(Token = "0x400CA2C")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Dictionary<ECommand, ECommand> _associatedCommands;

    [Token(Token = "0x600E061")]
    [Address(RVA = "0xC6AE30", Offset = "0xC69830", VA = "0x180C6AE30")]
    public static EPressType GetSpecificPressType(this EGameKey gameKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E061 token=0x600E061 RVA=0xC6AE30");
    }

    [Token(Token = "0x600E062")]
    [Address(RVA = "0xC6AEC0", Offset = "0xC698C0", VA = "0x180C6AEC0")]
    public static bool IsPressTypeSpecific(this EGameKey gameKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E062 token=0x600E062 RVA=0xC6AEC0");
    }

    [Token(Token = "0x600E063")]
    [Address(RVA = "0xC6AF60", Offset = "0xC69960", VA = "0x180C6AF60")]
    public static bool IsPressTypeSelectionAllowed(this EGameKey gameKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E063 token=0x600E063 RVA=0xC6AF60");
    }

    [Token(Token = "0x600E064")]
    [Address(RVA = "0xC6AFF0", Offset = "0xC699F0", VA = "0x180C6AFF0")]
    public static bool TryGetAssociatedCommand(this ECommand command, out ECommand associatedCommand)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E064 token=0x600E064 RVA=0xC6AFF0");
    }

    [Token(Token = "0x600E065")]
    [Address(RVA = "0xC6B090", Offset = "0xC69A90", VA = "0x180C6B090")]
    public static bool IsCommand(this ECommand command, ECommand checkCommand)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E065 token=0x600E065 RVA=0xC6B090");
    }

    [Token(Token = "0x600E066")]
    [Address(RVA = "0xC6B0A0", Offset = "0xC69AA0", VA = "0x180C6B0A0")]
    public static bool IsCommand(this ECommand command, params ECommand[] checkCommands)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E066 token=0x600E066 RVA=0xC6B0A0");
    }

    [Token(Token = "0x600E067")]
    [Address(RVA = "0xC6B150", Offset = "0xC69B50", VA = "0x180C6B150")]
    static ECommandExtension()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E067 token=0x600E067 RVA=0xC6B150");
    }
}
