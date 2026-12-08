// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200374C")]
public sealed class ChangeGameModeButton : HeroActionButton<EGameMode>
{
    [Token(Token = "0x4011BAD")]
    [FieldOffset(Offset = "0x160")]
    [SerializeField]
    private readonly Dictionary<EGameMode, HeroActionButtonData> _stateData;

    [Token(Token = "0x1700376B")]
    protected override Dictionary<EGameMode, HeroActionButtonData> StateData
    {
        [Token(Token = "0x6015325")]
        [Address(RVA = "0x809700", Offset = "0x808100", VA = "0x180809700", Slot = "32")]
        get
        {
            // Reimplemented token=0x06015325 nativeRVA=0x809700.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._stateData;
        }
    }

    [Token(Token = "0x6015326")]
    [Address(RVA = "0x148CC80", Offset = "0x148B680", VA = "0x18148CC80")]
    public void Show(EGameMode sessionMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015326 token=0x6015326 RVA=0x148CC80");
    }

    [Token(Token = "0x6015327")]
    [Address(RVA = "0x148CDC0", Offset = "0x148B7C0", VA = "0x18148CDC0")]
    private void ApplyPmcSprites(EGameMode sessionMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015327 token=0x6015327 RVA=0x148CDC0");
    }

    [Token(Token = "0x6015328")]
    [Address(RVA = "0x148CEB0", Offset = "0x148B8B0", VA = "0x18148CEB0")]
    public ChangeGameModeButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015328 token=0x6015328 RVA=0x148CEB0");
    }
}
