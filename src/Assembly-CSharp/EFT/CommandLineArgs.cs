// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D71")]
public class CommandLineArgs
{
    [Token(Token = "0x400AC67")]
    private const string SELECTED_GAME_KEY = "game";

    [Token(Token = "0x400AC68")]
    private const string SESSION_ID_KEY = "token";

    [Token(Token = "0x400AC69")]
    private const string CONFIG_KEY = "config";

    [Token(Token = "0x400AC6A")]
    public const string EFT_NAME = "eft";

    [Token(Token = "0x400AC6B")]
    public const string ARENA_NAME = "arena";

    [Token(Token = "0x400AC6C")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly string SessionId__BackingField;

    [Token(Token = "0x400AC6D")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly string EncodedLogin__BackingField;

    [Token(Token = "0x400AC6E")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly string ConfigPatch__BackingField;

    [Token(Token = "0x400AC6F")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly string SelectedGame__BackingField;

    [Token(Token = "0x17001CDF")]
    public string SessionId
    {
        [Token(Token = "0x600C1C3")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C1C3 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SessionId__BackingField;
        }
    }

    [Token(Token = "0x17001CE0")]
    public string EncodedLogin
    {
        [Token(Token = "0x600C1C4")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C1C4 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EncodedLogin__BackingField;
        }
    }

    [Token(Token = "0x17001CE1")]
    public string ConfigPatch
    {
        [Token(Token = "0x600C1C5")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C1C5 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ConfigPatch__BackingField;
        }
    }

    [Token(Token = "0x17001CE2")]
    public string SelectedGame
    {
        [Token(Token = "0x600C1C6")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C1C6 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SelectedGame__BackingField;
        }
    }

    [Token(Token = "0x600C1C7")]
    [Address(RVA = "0x97AE20", Offset = "0x979820", VA = "0x18097AE20")]
    public CommandLineArgs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1C7 token=0x600C1C7 RVA=0x97AE20");
    }
}
