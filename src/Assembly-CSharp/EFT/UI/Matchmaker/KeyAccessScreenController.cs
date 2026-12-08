// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E95")]
public sealed class KeyAccessScreenController : EftMatchmakerScreenController<KeyAccessScreenController, MatchmakerKeyAccessScreen>
{
    [Token(Token = "0x40143F2")]
    [FieldOffset(Offset = "0x78")]
    public readonly InventoryController ItemController;

    [Token(Token = "0x40143F3")]
    [FieldOffset(Offset = "0x80")]
    public readonly IReadOnlyDictionary<string, int> RequiredKeyCount;

    [Token(Token = "0x17003C18")]
    public override EEftScreenType ScreenType
    {
        [Token(Token = "0x6017D09")]
        [Address(RVA = "0xF366E0", Offset = "0xF350E0", VA = "0x180F366E0", Slot = "26")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D09 token=0x6017D09 RVA=0xF366E0"); }
    }

    [Token(Token = "0x17003C19")]
    public override bool KeyScreen
    {
        [Token(Token = "0x6017D0A")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "25")]
        get
        {
            // Reimplemented token=0x06017D0A nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6017D0B")]
    [Address(RVA = "0x1829380", Offset = "0x1827D80", VA = "0x181829380")]
    public KeyAccessScreenController(
        InventoryController itemController,
        IReadOnlyDictionary<string, int> requiredKeyCount,
        MatchmakerPlayersController matchmakerPlayersController,
        EGameMode gameMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D0B token=0x6017D0B RVA=0x1829380");
    }
}
