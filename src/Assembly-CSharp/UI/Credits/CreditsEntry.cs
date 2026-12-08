// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace UI.Credits;

[Token(Token = "0x2000FF7")]
public sealed class CreditsEntry
{
    [Token(Token = "0x4006360")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string Section__BackingField;

    [Token(Token = "0x4006361")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private ECreditsEntryType Type__BackingField;

    [Token(Token = "0x4006362")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string Grade__BackingField;

    [Token(Token = "0x4006363")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private string Names__BackingField;

    [Token(Token = "0x17001065")]
    public string Section
    {
        [Token(Token = "0x6006B44")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006B44 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Section__BackingField;
        }
        [Token(Token = "0x6006B45")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B45 token=0x6006B45 RVA=0x700780"); }
    }

    [Token(Token = "0x17001066")]
    public ECreditsEntryType Type
    {
        [Token(Token = "0x6006B46")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006B46 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Type__BackingField;
        }
        [Token(Token = "0x6006B47")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06006B47 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Type__BackingField = value;
        }
    }

    [Token(Token = "0x17001067")]
    public string Grade
    {
        [Token(Token = "0x6006B48")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006B48 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Grade__BackingField;
        }
        [Token(Token = "0x6006B49")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B49 token=0x6006B49 RVA=0x710A20"); }
    }

    [Token(Token = "0x17001068")]
    public string Names
    {
        [Token(Token = "0x6006B4A")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006B4A nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Names__BackingField;
        }
        [Token(Token = "0x6006B4B")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B4B token=0x6006B4B RVA=0x7246B0"); }
    }

    [Token(Token = "0x6006B4C")]
    [Address(RVA = "0x116EF80", Offset = "0x116D980", VA = "0x18116EF80")]
    public CreditsEntry(string section, ECreditsEntryType type, [Optional] string grade, [Optional] string names)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B4C token=0x6006B4C RVA=0x116EF80");
    }
}
