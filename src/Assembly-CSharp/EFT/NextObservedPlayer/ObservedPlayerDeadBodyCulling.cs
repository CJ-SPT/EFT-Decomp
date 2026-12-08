// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A92")]
public class ObservedPlayerDeadBodyCulling : IDisposable
{
    [Token(Token = "0x400EB46")]
    [FieldOffset(Offset = "0x10")]
    private ObservedPlayerView _view;

    [Token(Token = "0x400EB47")]
    [FieldOffset(Offset = "0x18")]
    private ObservedCullingObject _cullingObject;

    [Token(Token = "0x400EB48")]
    [FieldOffset(Offset = "0x20")]
    private ObservedCorpse _corpse;

    [Token(Token = "0x400EB49")]
    [FieldOffset(Offset = "0x28")]
    private ObservedPlayerHandsController _handsController;

    [Token(Token = "0x400EB4A")]
    [FieldOffset(Offset = "0x30")]
    private bool _isFinallySynced;

    [Token(Token = "0x400EB4B")]
    [FieldOffset(Offset = "0x38")]
    private List<Renderer> _rendereredCahche;

    [Token(Token = "0x400EB4C")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool IsVisible__BackingField;

    [Token(Token = "0x400EB4D")]
    [FieldOffset(Offset = "0x41")]
    private bool _isVisibleNextState;

    [Token(Token = "0x17002864")]
    public bool IsVisible
    {
        [Token(Token = "0x6010A71")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A71 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsVisible__BackingField;
        }
        [Token(Token = "0x6010A72")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010A72 nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsVisible__BackingField = value;
        }
    }

    [Token(Token = "0x6010A73")]
    [Address(RVA = "0xF7DCE0", Offset = "0xF7C6E0", VA = "0x180F7DCE0")]
    public ObservedPlayerDeadBodyCulling(ObservedPlayerView view, ObservedCorpse corpse, ObservedPlayerHandsController handsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A73 token=0x6010A73 RVA=0xF7DCE0");
    }

    [Token(Token = "0x6010A74")]
    [Address(RVA = "0x8AB150", Offset = "0x8A9B50", VA = "0x1808AB150")]
    private void OnVisibilityChanged(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A74 token=0x6010A74 RVA=0x8AB150");
    }

    [Token(Token = "0x6010A75")]
    [Address(RVA = "0xF7E210", Offset = "0xF7CC10", VA = "0x180F7E210")]
    private void OnUnequipWeaponFromDeadBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A75 token=0x6010A75 RVA=0xF7E210");
    }

    [Token(Token = "0x6010A76")]
    [Address(RVA = "0xF7E220", Offset = "0xF7CC20", VA = "0x180F7E220")]
    private void ApplyVisibleState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A76 token=0x6010A76 RVA=0xF7E220");
    }

    [Token(Token = "0x6010A77")]
    [Address(RVA = "0xF7E6F0", Offset = "0xF7D0F0", VA = "0x180F7E6F0")]
    public void ManulUpdate(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A77 token=0x6010A77 RVA=0xF7E6F0");
    }

    [Token(Token = "0x6010A78")]
    [Address(RVA = "0xF7E760", Offset = "0xF7D160", VA = "0x180F7E760", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A78 token=0x6010A78 RVA=0xF7E760");
    }
}
