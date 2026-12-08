// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT;

[Serializable]
[Token(Token = "0x20021C7")]
public sealed class TutorialHintData
{
    [Token(Token = "0x400C2BB")]
    [FieldOffset(Offset = "0x10")]
    private int? _showKey;

    [Token(Token = "0x400C2BC")]
    [FieldOffset(Offset = "0x18")]
    private int? _closeKey;

    [Token(Token = "0x400C2BD")]
    [FieldOffset(Offset = "0x20")]
    public string Key;

    [Token(Token = "0x400C2BE")]
    [FieldOffset(Offset = "0x28")]
    public int Activations;

    [Token(Token = "0x400C2BF")]
    [FieldOffset(Offset = "0x2C")]
    public bool OnlyInTrigger;

    [Token(Token = "0x400C2C0")]
    [FieldOffset(Offset = "0x2D")]
    public bool IsImportant;

    [Token(Token = "0x400C2C1")]
    [FieldOffset(Offset = "0x2E")]
    public bool IgnoreQueue;

    [Token(Token = "0x400C2C2")]
    [FieldOffset(Offset = "0x30")]
    public float Lifetime;

    [Token(Token = "0x400C2C3")]
    [FieldOffset(Offset = "0x38")]
    public List<TutorialHintLine> Lines;

    [Token(Token = "0x17001F13")]
    public int ShowKey
    {
        [Token(Token = "0x600DA3D")]
        [Address(RVA = "0xBCF720", Offset = "0xBCE120", VA = "0x180BCF720")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA3D token=0x600DA3D RVA=0xBCF720"); }
    }

    [Token(Token = "0x17001F14")]
    public int CloseKey
    {
        [Token(Token = "0x600DA3E")]
        [Address(RVA = "0xBCF810", Offset = "0xBCE210", VA = "0x180BCF810")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA3E token=0x600DA3E RVA=0xBCF810"); }
    }

    [Token(Token = "0x600DA3F")]
    [Address(RVA = "0xBCF920", Offset = "0xBCE320", VA = "0x180BCF920")]
    public bool CheckKey(int key, out bool isShowKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA3F token=0x600DA3F RVA=0xBCF920");
    }

    [Token(Token = "0x600DA40")]
    [Address(RVA = "0xBCFA70", Offset = "0xBCE470", VA = "0x180BCFA70")]
    public TutorialHintData(params TutorialHintLine[] lisnes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA40 token=0x600DA40 RVA=0xBCFA70");
    }
}
