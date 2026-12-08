// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.WeaponDecalsStructure;

[Token(Token = "0x20000E1")]
[CreateAssetMenu(menuName = "RenderStack/Features/Weapon Decals")]
public sealed class WeaponDecalsProfile : FeatureProfile<WeaponDecals>
{
    [Token(Token = "0x40006EA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x40006EB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x170002A6")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x600061F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600061F nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x170002A7")]
    public Material Material
    {
        [Token(Token = "0x6000620")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000620 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x6000621")]
    [Address(RVA = "0x4AB4F80", Offset = "0x4AB3980", VA = "0x184AB4F80", Slot = "5")]
    protected override WeaponDecals CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000621 token=0x6000621 RVA=0x4AB4F80");
    }

    [Token(Token = "0x6000622")]
    [Address(RVA = "0x4AB4FE0", Offset = "0x4AB39E0", VA = "0x184AB4FE0")]
    public WeaponDecalsProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000622 token=0x6000622 RVA=0x4AB4FE0");
    }
}
