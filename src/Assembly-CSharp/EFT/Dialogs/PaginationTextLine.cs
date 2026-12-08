// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x2003404")]
public sealed class PaginationTextLine : TraderDialogTextLine
{
    [Token(Token = "0x4010AA0")]
    [FieldOffset(Offset = "0x40")]
    private readonly Action _onExecute;

    [Token(Token = "0x6013BCD")]
    [Address(RVA = "0x1295D60", Offset = "0x1294760", VA = "0x181295D60")]
    public PaginationTextLine(
        DialogLineTemplate template,
        IDialogContext dialogContext,
        DialogLineTextConstructor lineTextConstructor,
        Action onExecute
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BCD token=0x6013BCD RVA=0x1295D60");
    }

    [Token(Token = "0x6013BCE")]
    [Address(RVA = "0xEB6930", Offset = "0xEB5330", VA = "0x180EB6930", Slot = "7")]
    protected override void ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BCE token=0x6013BCE RVA=0xEB6930");
    }

    [Token(Token = "0x6013BCF")]
    [Address(RVA = "0x1295DD0", Offset = "0x12947D0", VA = "0x181295DD0")]
    public static BaseTraderDialogLine Create(
        BaseTraderDialogController dialogController,
        string textLocaleKey,
        DialogLineTemplate.EDialogLineIconType icon,
        Action onExecute
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BCF token=0x6013BCF RVA=0x1295DD0");
    }
}
