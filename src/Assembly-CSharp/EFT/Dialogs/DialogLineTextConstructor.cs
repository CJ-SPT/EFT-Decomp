// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x20033FF")]
public sealed class DialogLineTextConstructor : DialogLineTextConstructor.IDialogLineConstructor
{
    [Token(Token = "0x2003400")]
    private interface IDialogLineConstructor
    {
        [Token(Token = "0x6013BB2")]
        string GetDialogLine();

        [Token(Token = "0x6013BB3")]
        string GetDialogLineKey();

        [Token(Token = "0x6013BB4")]
        string GetFirstPersonPhrase();
    }

    [Token(Token = "0x2003401")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x4010A99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ETraderServiceType selectedService;

        [Token(Token = "0x6013BB5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BB5 token=0x6013BB5 RVA=0x6C2000");
        }

        [Token(Token = "0x6013BB6")]
        [Address(RVA = "0x1295100", Offset = "0x1293B00", VA = "0x181295100")]
        internal bool _003CGetSubServiceDealDescription_003Eb__0(KeyValuePair<ETraderServiceType, GlobalConfiguration.ServiceData> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BB6 token=0x6013BB6 RVA=0x1295100");
        }
    }

    [Token(Token = "0x4010A93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Regex _tagRegex;

    [Token(Token = "0x4010A94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly string _lineKey;

    [Token(Token = "0x4010A95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly string _firstPersonKey;

    [Token(Token = "0x4010A96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly IDialogLineConstructor _formatTextConstructor;

    [Token(Token = "0x4010A97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly bool _isTextLocalized;

    [Token(Token = "0x4010A98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly IDialogContext _context;

    [Token(Token = "0x6013BA6")]
    [Address(RVA = "0x1293EC0", Offset = "0x12928C0", VA = "0x181293EC0")]
    public DialogLineTextConstructor(string lineKey, IDialogContext context, [Optional] string firstPersonKey, bool isTextLocalized = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BA6 token=0x6013BA6 RVA=0x1293EC0");
    }

    [Token(Token = "0x6013BA7")]
    [Address(RVA = "0x12940B0", Offset = "0x1292AB0", VA = "0x1812940B0")]
    private DialogLineTextConstructor(DialogLineTextConstructor source, DialogLineTextConstructor formatTextConstructor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BA7 token=0x6013BA7 RVA=0x12940B0");
    }

    [Token(Token = "0x6013BA8")]
    [Address(RVA = "0x1294240", Offset = "0x1292C40", VA = "0x181294240")]
    public DialogLineTextConstructor Format(DialogLineTextConstructor format)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BA8 token=0x6013BA8 RVA=0x1294240");
    }

    [Token(Token = "0x6013BA9")]
    [Address(RVA = "0x1294400", Offset = "0x1292E00", VA = "0x181294400")]
    private string ResolveTagValue(string tagName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BA9 token=0x6013BA9 RVA=0x1294400");
    }

    [Token(Token = "0x6013BAA")]
    [Address(RVA = "0x1294740", Offset = "0x1293140", VA = "0x181294740")]
    private string ResolveTags(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BAA token=0x6013BAA RVA=0x1294740");
    }

    [Token(Token = "0x6013BAB")]
    [Address(RVA = "0x12948F0", Offset = "0x12932F0", VA = "0x1812948F0", Slot = "4")]
    public string GetDialogLine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BAB token=0x6013BAB RVA=0x12948F0");
    }

    [Token(Token = "0x6013BAC")]
    [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "5")]
    public string GetDialogLineKey()
    {
        // Reimplemented token=0x06013BAC nativeRVA=0x747140.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._lineKey;
    }

    [Token(Token = "0x6013BAD")]
    [Address(RVA = "0x1294A10", Offset = "0x1293410", VA = "0x181294A10", Slot = "6")]
    public string GetFirstPersonPhrase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BAD token=0x6013BAD RVA=0x1294A10");
    }

    [Token(Token = "0x6013BAE")]
    [Address(RVA = "0x1294B30", Offset = "0x1293530", VA = "0x181294B30")]
    private static string Format(string formatString, string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BAE token=0x6013BAE RVA=0x1294B30");
    }

    [Token(Token = "0x6013BAF")]
    [Address(RVA = "0x1294C10", Offset = "0x1293610", VA = "0x181294C10")]
    private static string GetSubServiceDealDescription(IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BAF token=0x6013BAF RVA=0x1294C10");
    }

    [Token(Token = "0x6013BB0")]
    [Address(RVA = "0x1294FA0", Offset = "0x12939A0", VA = "0x181294FA0")]
    static DialogLineTextConstructor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BB0 token=0x6013BB0 RVA=0x1294FA0");
    }

    [Token(Token = "0x6013BB1")]
    [Address(RVA = "0x1295080", Offset = "0x1293A80", VA = "0x181295080")]
    [CompilerGenerated]
    private string _003CResolveTags_003Eb__11_0(Match match)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BB1 token=0x6013BB1 RVA=0x1295080");
    }
}
