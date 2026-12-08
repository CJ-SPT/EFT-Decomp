// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.UI.Gestures;

[Token(Token = "0x2003F95")]
public sealed class GesturesCommandsStorage
{
    [Token(Token = "0x40149F2")]
    private const string PMC_BIND_COMMANDS_NAME = "BindCommands";

    [Token(Token = "0x40149F3")]
    private const string SCAV_BIND_COMMANDS_NAME = "ScavBindCommands";

    [Token(Token = "0x40149F4")]
    [FieldOffset(Offset = "0x10")]
    public readonly EPlayerSide Side;

    [Token(Token = "0x40149F5")]
    [FieldOffset(Offset = "0x14")]
    private readonly bool _autoSave;

    [Token(Token = "0x40149F6")]
    [FieldOffset(Offset = "0x18")]
    private GestureCommands _savedGesturesCommands;

    [Token(Token = "0x40149F7")]
    [FieldOffset(Offset = "0x20")]
    private GestureCommands _actualGesturesCommands;

    [Token(Token = "0x17003CB6")]
    public bool IsChanged
    {
        [Token(Token = "0x601840A")]
        [Address(RVA = "0x18DEF70", Offset = "0x18DD970", VA = "0x1818DEF70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601840A token=0x601840A RVA=0x18DEF70"); }
    }

    [Token(Token = "0x17003CB7")]
    private string BindCommandsName
    {
        [Token(Token = "0x601840B")]
        [Address(RVA = "0x18DEFC0", Offset = "0x18DD9C0", VA = "0x1818DEFC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601840B token=0x601840B RVA=0x18DEFC0"); }
    }

    [Token(Token = "0x601840C")]
    [Address(RVA = "0x18DF020", Offset = "0x18DDA20", VA = "0x1818DF020")]
    public GesturesCommandsStorage(bool autoSave, EPlayerSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601840C token=0x601840C RVA=0x18DF020");
    }

    [Token(Token = "0x601840D")]
    [Address(RVA = "0x18DF030", Offset = "0x18DDA30", VA = "0x1818DF030")]
    public GestureCommands GetCommands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601840D token=0x601840D RVA=0x18DF030");
    }

    [Token(Token = "0x601840E")]
    [Address(RVA = "0x18DF0C0", Offset = "0x18DDAC0", VA = "0x1818DF0C0")]
    public void SetChanges(GestureCommands gesturesCommands)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601840E token=0x601840E RVA=0x18DF0C0");
    }

    [Token(Token = "0x601840F")]
    [Address(RVA = "0x18DF130", Offset = "0x18DDB30", VA = "0x1818DF130")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601840F token=0x601840F RVA=0x18DF130");
    }

    [Token(Token = "0x6018410")]
    [Address(RVA = "0x1227C40", Offset = "0x1226640", VA = "0x181227C40")]
    public void Rollback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018410 token=0x6018410 RVA=0x1227C40");
    }

    [Token(Token = "0x6018411")]
    [Address(RVA = "0x18DF1A0", Offset = "0x18DDBA0", VA = "0x1818DF1A0")]
    public void Save()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018411 token=0x6018411 RVA=0x18DF1A0");
    }

    [Token(Token = "0x6018412")]
    [Address(RVA = "0x18DF370", Offset = "0x18DDD70", VA = "0x1818DF370")]
    private static GestureCommands GetDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018412 token=0x6018412 RVA=0x18DF370");
    }

    [Token(Token = "0x6018413")]
    [Address(RVA = "0x18DF410", Offset = "0x18DDE10", VA = "0x1818DF410")]
    private GestureCommands GetSavedCommands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018413 token=0x6018413 RVA=0x18DF410");
    }
}
