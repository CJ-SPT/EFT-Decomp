// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x2001D8F")]
public class FastGameInfo
{
    [Token(Token = "0x400AD2F")]
    private const string SCENES_JSON_CONFIG_PATH = "Assets/Editor/ScenesJsonConfig.asset";

    [Token(Token = "0x400AD30")]
    [FieldOffset(Offset = "0x10")]
    private TarkovApplication _tarkovApplication;

    [Token(Token = "0x400AD31")]
    [FieldOffset(Offset = "0x18")]
    private string[] _mapsCollection;

    [Token(Token = "0x400AD32")]
    [FieldOffset(Offset = "0x20")]
    public bool IsAutoLoginEnabled;

    [Token(Token = "0x400AD33")]
    [FieldOffset(Offset = "0x21")]
    public bool UseLoginFromInspector;

    [Token(Token = "0x400AD34")]
    [FieldOffset(Offset = "0x28")]
    public string LoginForAutoLogin;

    [Token(Token = "0x400AD35")]
    [FieldOffset(Offset = "0x30")]
    [Password]
    public string PasswordForAutoLogin;

    [Token(Token = "0x400AD36")]
    [FieldOffset(Offset = "0x38")]
    [Header("Fast start enable settings")]
    public bool IsFastStartEnabled;

    [Token(Token = "0x400AD37")]
    [FieldOffset(Offset = "0x40")]
    public string FastGameMap;

    [Token(Token = "0x400AD38")]
    [FieldOffset(Offset = "0x48")]
    public bool IsLocalGame;

    [Token(Token = "0x400AD39")]
    [FieldOffset(Offset = "0x49")]
    public bool IsNoLootForLocalGame;

    [Token(Token = "0x400AD3A")]
    [FieldOffset(Offset = "0x4A")]
    public bool IsAIEnabledInLocalGame;

    [Token(Token = "0x400AD3B")]
    [FieldOffset(Offset = "0x4B")]
    public bool IsLocationGameSessionLimit;

    [Token(Token = "0x400AD3C")]
    [FieldOffset(Offset = "0x4C")]
    public bool IsCustomGameSessionLimit;

    [Token(Token = "0x400AD3D")]
    [FieldOffset(Offset = "0x50")]
    public int CustomGameSessionTimeLimit;

    [Token(Token = "0x17001CE5")]
    public string[] MapsCollection
    {
        [Token(Token = "0x600C23E")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600C23E nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._mapsCollection;
        }
        [Token(Token = "0x600C23F")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C23F token=0x600C23F RVA=0x759C30"); }
    }

    [Token(Token = "0x600C240")]
    [Address(RVA = "0x9872A0", Offset = "0x985CA0", VA = "0x1809872A0")]
    private void OnLocationTimeStateChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C240 token=0x600C240 RVA=0x9872A0");
    }

    [Token(Token = "0x600C241")]
    [Address(RVA = "0x9872B0", Offset = "0x985CB0", VA = "0x1809872B0")]
    private void OnCustomTimeStateChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C241 token=0x600C241 RVA=0x9872B0");
    }

    [Token(Token = "0x600C242")]
    [Address(RVA = "0x9872C0", Offset = "0x985CC0", VA = "0x1809872C0")]
    private static IEnumerable<EGameMode> GetAutoLoginGameModes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C242 token=0x600C242 RVA=0x9872C0");
    }

    [Token(Token = "0x600C243")]
    [Address(RVA = "0x987320", Offset = "0x985D20", VA = "0x180987320")]
    public FastGameInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C243 token=0x600C243 RVA=0x987320");
    }
}
