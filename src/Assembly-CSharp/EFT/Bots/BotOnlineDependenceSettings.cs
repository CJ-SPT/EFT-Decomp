// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Bots;

[Token(Token = "0x20033C1")]
public class BotOnlineDependenceSettings
{
    [Token(Token = "0x401099C")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool CanPersueAxeman__BackingField;

    [Token(Token = "0x401099D")]
    [FieldOffset(Offset = "0x11")]
    [CompilerGenerated]
    private bool IsOnline__BackingField;

    [Token(Token = "0x1700330B")]
    public bool CanPersueAxeman
    {
        [Token(Token = "0x6013A2A")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A2A nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanPersueAxeman__BackingField;
        }
        [Token(Token = "0x6013A2B")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013A2B nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanPersueAxeman__BackingField = value;
        }
    }

    [Token(Token = "0x1700330C")]
    public bool IsOnline
    {
        [Token(Token = "0x6013A2C")]
        [Address(RVA = "0xDBB600", Offset = "0xDBA000", VA = "0x180DBB600")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013A2C nativeRVA=0xDBB600.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsOnline__BackingField;
        }
        [Token(Token = "0x6013A2D")]
        [Address(RVA = "0xF0A6B0", Offset = "0xF090B0", VA = "0x180F0A6B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013A2D nativeRVA=0xF0A6B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsOnline__BackingField = value;
        }
    }

    [Token(Token = "0x6013A2E")]
    [Address(RVA = "0x127DC90", Offset = "0x127C690", VA = "0x18127DC90")]
    public BotOnlineDependenceSettings(bool online)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A2E token=0x6013A2E RVA=0x127DC90");
    }
}
