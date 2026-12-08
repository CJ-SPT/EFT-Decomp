// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x2003402")]
public sealed class DialogStorage
{
    [Token(Token = "0x4010A9A")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static readonly DialogStorage Instance__BackingField;

    [Token(Token = "0x4010A9B")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<MongoID, TraderDialogTemplate> _dialogTemplates;

    [Token(Token = "0x17003378")]
    public static DialogStorage Instance
    {
        [Token(Token = "0x6013BB7")]
        [Address(RVA = "0x1295150", Offset = "0x1293B50", VA = "0x181295150")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BB7 token=0x6013BB7 RVA=0x1295150"); }
    }

    [Token(Token = "0x6013BB8")]
    [Address(RVA = "0x12951B0", Offset = "0x1293BB0", VA = "0x1812951B0")]
    public void AddTemplates(IEnumerable<TraderDialogTemplate> templates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BB8 token=0x6013BB8 RVA=0x12951B0");
    }

    [Token(Token = "0x6013BB9")]
    [Address(RVA = "0x1295410", Offset = "0x1293E10", VA = "0x181295410")]
    public void AddTemplate(TraderDialogTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BB9 token=0x6013BB9 RVA=0x1295410");
    }

    [Token(Token = "0x6013BBA")]
    [Address(RVA = "0x12954B0", Offset = "0x1293EB0", VA = "0x1812954B0")]
    public TraderDialogTemplate GetTemplate(MongoID dialogId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BBA token=0x6013BBA RVA=0x12954B0");
    }

    [Token(Token = "0x6013BBB")]
    [Address(RVA = "0x1295520", Offset = "0x1293F20", VA = "0x181295520")]
    public bool TryGetTemplate(MongoID dialogId, out TraderDialogTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BBB token=0x6013BBB RVA=0x1295520");
    }

    [Token(Token = "0x6013BBC")]
    [Address(RVA = "0x12955A0", Offset = "0x1293FA0", VA = "0x1812955A0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BBC token=0x6013BBC RVA=0x12955A0");
    }

    [Token(Token = "0x6013BBD")]
    [Address(RVA = "0x12955F0", Offset = "0x1293FF0", VA = "0x1812955F0")]
    public DialogStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BBD token=0x6013BBD RVA=0x12955F0");
    }

    [Token(Token = "0x6013BBE")]
    [Address(RVA = "0x12956B0", Offset = "0x12940B0", VA = "0x1812956B0")]
    static DialogStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BBE token=0x6013BBE RVA=0x12956B0");
    }
}
