// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT.UI.Gestures;

[Token(Token = "0x2003F97")]
public class GestureCommands : Dictionary<ECommand, int>
{
    [Token(Token = "0x40149FF")]
    [FieldOffset(Offset = "0x50")]
    private readonly Dictionary<ECommand, string> _names;

    [Token(Token = "0x4014A00")]
    [FieldOffset(Offset = "0x0")]
    private static readonly HashSet<EInteraction> _availablePlayerGestures;

    [Token(Token = "0x6018421")]
    [Address(RVA = "0x18E0660", Offset = "0x18DF060", VA = "0x1818E0660")]
    public GestureCommands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018421 token=0x6018421 RVA=0x18E0660");
    }

    [Token(Token = "0x6018422")]
    [Address(RVA = "0x18E0750", Offset = "0x18DF150", VA = "0x1818E0750")]
    public IReadOnlyDictionary<ECommand, string> GetCommandNames()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018422 token=0x6018422 RVA=0x18E0750");
    }

    [Token(Token = "0x6018423")]
    [Address(RVA = "0x18E09C0", Offset = "0x18DF3C0", VA = "0x1818E09C0")]
    public static bool IsPlayerGesture(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018423 token=0x6018423 RVA=0x18E09C0");
    }

    [Token(Token = "0x6018424")]
    [Address(RVA = "0x18E0A50", Offset = "0x18DF450", VA = "0x1818E0A50")]
    public static bool IsPlayerGesture(EInteraction gesture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018424 token=0x6018424 RVA=0x18E0A50");
    }

    [Token(Token = "0x6018425")]
    [Address(RVA = "0x18E0AE0", Offset = "0x18DF4E0", VA = "0x1818E0AE0")]
    public static string GetCommandName(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018425 token=0x6018425 RVA=0x18E0AE0");
    }

    [Token(Token = "0x6018426")]
    [Address(RVA = "0x18E0BE0", Offset = "0x18DF5E0", VA = "0x1818E0BE0")]
    public bool Equals(GestureCommands another)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018426 token=0x6018426 RVA=0x18E0BE0");
    }

    [Token(Token = "0x6018427")]
    [Address(RVA = "0x18E0E40", Offset = "0x18DF840", VA = "0x1818E0E40")]
    public GestureCommands Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018427 token=0x6018427 RVA=0x18E0E40");
    }

    [Token(Token = "0x6018428")]
    [Address(RVA = "0x18E1090", Offset = "0x18DFA90", VA = "0x1818E1090")]
    static GestureCommands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018428 token=0x6018428 RVA=0x18E1090");
    }
}
