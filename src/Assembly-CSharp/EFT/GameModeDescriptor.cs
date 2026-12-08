// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x20017FC")]
public sealed class GameModeDescriptor
{
    [Token(Token = "0x400906C")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly EGameMode GameMode__BackingField;

    [Token(Token = "0x400906D")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private bool IsProfileSelected__BackingField;

    [Token(Token = "0x1700176D")]
    [JsonProperty("gameMode")]
    public EGameMode GameMode
    {
        [Token(Token = "0x60099DB")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060099DB nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameMode__BackingField;
        }
    }

    [Token(Token = "0x1700176E")]
    public bool IsProfileSelected
    {
        [Token(Token = "0x60099DC")]
        [Address(RVA = "0xBFB2E0", Offset = "0xBF9CE0", VA = "0x180BFB2E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060099DC nativeRVA=0xBFB2E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsProfileSelected__BackingField;
        }
        [Token(Token = "0x60099DD")]
        [Address(RVA = "0xBFB2F0", Offset = "0xBF9CF0", VA = "0x180BFB2F0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060099DD nativeRVA=0xBFB2F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsProfileSelected__BackingField = value;
        }
    }

    [Token(Token = "0x1700176F")]
    public bool IsPve
    {
        [Token(Token = "0x60099DF")]
        [Address(RVA = "0x2538200", Offset = "0x2536C00", VA = "0x182538200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099DF token=0x60099DF RVA=0x2538200"); }
    }

    [Token(Token = "0x17001770")]
    public bool IsPvp
    {
        [Token(Token = "0x60099E0")]
        [Address(RVA = "0x2538210", Offset = "0x2536C10", VA = "0x182538210")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099E0 token=0x60099E0 RVA=0x2538210"); }
    }

    [Token(Token = "0x17001771")]
    public bool IsSeasonal
    {
        [Token(Token = "0x60099E1")]
        [Address(RVA = "0x2538230", Offset = "0x2536C30", VA = "0x182538230")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099E1 token=0x60099E1 RVA=0x2538230"); }
    }

    [Token(Token = "0x17001772")]
    public bool IsPrestigeAvailable
    {
        [Token(Token = "0x60099E2")]
        [Address(RVA = "0x2538240", Offset = "0x2536C40", VA = "0x182538240")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099E2 token=0x60099E2 RVA=0x2538240"); }
    }

    [Token(Token = "0x60099DE")]
    [Address(RVA = "0x24FA7A0", Offset = "0x24F91A0", VA = "0x1824FA7A0")]
    [JsonConstructor]
    public GameModeDescriptor(EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099DE token=0x60099DE RVA=0x24FA7A0");
    }

    [Token(Token = "0x60099E3")]
    [Address(RVA = "0x2538250", Offset = "0x2536C50", VA = "0x182538250")]
    public bool TryGetGameModeSwitchTarget(out EGameMode targetGameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099E3 token=0x60099E3 RVA=0x2538250");
    }

    [Token(Token = "0x60099E4")]
    [Address(RVA = "0x2538270", Offset = "0x2536C70", VA = "0x182538270")]
    public static string GetGameModeLabel(EGameMode gameMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060099E4 token=0x60099E4 RVA=0x2538270");
    }
}
