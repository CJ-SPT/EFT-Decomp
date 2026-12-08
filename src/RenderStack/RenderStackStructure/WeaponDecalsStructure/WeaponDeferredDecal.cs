// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.WeaponDecalsStructure;

[Token(Token = "0x20000E3")]
public sealed class WeaponDeferredDecal : RenderStackObject<WeaponDeferredDecal, IWeaponDecals>
{
    [Token(Token = "0x40006F2")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _isExistWtaskPlaceHighPriority;

    [Token(Token = "0x40006F3")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private int _wtaskPlacePriority;

    [Token(Token = "0x40006F4")]
    [FieldOffset(Offset = "0x28")]
    private float _number;

    [Token(Token = "0x170002A9")]
    public bool IsExistWtaskPlaceHighPriority
    {
        [Token(Token = "0x600062A")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x0600062A nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._isExistWtaskPlaceHighPriority;
        }
    }

    [Token(Token = "0x170002AA")]
    public int WtaskPlacePriority
    {
        [Token(Token = "0x600062B")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        get
        {
            // Reimplemented token=0x0600062B nativeRVA=0x70EAE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._wtaskPlacePriority;
        }
    }

    [Token(Token = "0x170002AB")]
    internal float Number
    {
        [Token(Token = "0x600062C")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x0600062C nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._number;
        }
    }

    [Token(Token = "0x170002AC")]
    internal Matrix4x4 LocalToWorldMatrix
    {
        [Token(Token = "0x600062D")]
        [Address(RVA = "0x1F5CF00", Offset = "0x1F5B900", VA = "0x181F5CF00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600062D token=0x600062D RVA=0x1F5CF00"); }
    }

    [Token(Token = "0x170002AD")]
    internal Matrix4x4 WorldToLocalMatrix
    {
        [Token(Token = "0x600062E")]
        [Address(RVA = "0x4AB5BA0", Offset = "0x4AB45A0", VA = "0x184AB5BA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600062E token=0x600062E RVA=0x4AB5BA0"); }
    }

    [Token(Token = "0x600062F")]
    [Address(RVA = "0x4AB5CA0", Offset = "0x4AB46A0", VA = "0x184AB5CA0")]
    public void SetNumber(float number)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600062F token=0x600062F RVA=0x4AB5CA0");
    }

    [Token(Token = "0x6000630")]
    [Address(RVA = "0x4AB5DD0", Offset = "0x4AB47D0", VA = "0x184AB5DD0")]
    public void ClearNumber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000630 token=0x6000630 RVA=0x4AB5DD0");
    }

    [Token(Token = "0x6000631")]
    [Address(RVA = "0x4AB5EF0", Offset = "0x4AB48F0", VA = "0x184AB5EF0")]
    public WeaponDeferredDecal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000631 token=0x6000631 RVA=0x4AB5EF0");
    }
}
