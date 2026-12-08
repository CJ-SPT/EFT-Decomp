// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000912")]
public class SightModVisualControllers : MonoBehaviour
{
    [Token(Token = "0x40034FF")]
    [FieldOffset(Offset = "0x20")]
    private ScopePrefabCache _scopePrefabCache;

    [Token(Token = "0x4003500")]
    [FieldOffset(Offset = "0x28")]
    private ScopeZoomHandler _scopeZoomHandler;

    [Token(Token = "0x4003501")]
    [FieldOffset(Offset = "0x30")]
    private SightComponent _sightMod;

    [Token(Token = "0x17000A35")]
    public SightComponent SightMod
    {
        [Token(Token = "0x600413E")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600413E nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sightMod;
        }
        [Token(Token = "0x600413F")]
        [Address(RVA = "0x1D4D310", Offset = "0x1D4BD10", VA = "0x181D4D310")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600413F token=0x600413F RVA=0x1D4D310"); }
    }

    [Token(Token = "0x6004140")]
    [Address(RVA = "0x1D4D370", Offset = "0x1D4BD70", VA = "0x181D4D370")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004140 token=0x6004140 RVA=0x1D4D370");
    }

    [Token(Token = "0x6004141")]
    [Address(RVA = "0x1D4D380", Offset = "0x1D4BD80", VA = "0x181D4D380")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004141 token=0x6004141 RVA=0x1D4D380");
    }

    [Token(Token = "0x6004142")]
    [Address(RVA = "0x1D4D5D0", Offset = "0x1D4BFD0", VA = "0x181D4D5D0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004142 token=0x6004142 RVA=0x1D4D5D0");
    }

    [Token(Token = "0x6004143")]
    [Address(RVA = "0x1D4D6B0", Offset = "0x1D4C0B0", VA = "0x181D4D6B0")]
    public bool TryGetZoomHandler(out ScopeZoomHandler zoomHandler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004143 token=0x6004143 RVA=0x1D4D6B0");
    }

    [Token(Token = "0x6004144")]
    [Address(RVA = "0x1D4D7E0", Offset = "0x1D4C1E0", VA = "0x181D4D7E0")]
    public void UpdateSightMode(bool setupZeroModeAnyway = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004144 token=0x6004144 RVA=0x1D4D7E0");
    }

    [Token(Token = "0x6004145")]
    [Address(RVA = "0x1D4D9F0", Offset = "0x1D4C3F0", VA = "0x181D4D9F0")]
    public void ForceChangeScopeState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004145 token=0x6004145 RVA=0x1D4D9F0");
    }

    [Token(Token = "0x6004146")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SightModVisualControllers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004146 token=0x6004146 RVA=0x6C3700");
    }
}
