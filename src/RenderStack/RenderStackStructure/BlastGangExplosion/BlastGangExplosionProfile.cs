// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.BlastGangExplosion;

[Token(Token = "0x200036C")]
[CreateAssetMenu(menuName = "RenderStack/Features/BlastGang Explosion")]
public sealed class BlastGangExplosionProfile : FeatureProfile<BlastGangExplosion>
{
    [Token(Token = "0x40016ED")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x17000877")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6001715")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06001715 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x6001716")]
    [Address(RVA = "0x4A5A550", Offset = "0x4A58F50", VA = "0x184A5A550", Slot = "5")]
    protected override BlastGangExplosion CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001716 token=0x6001716 RVA=0x4A5A550");
    }

    [Token(Token = "0x6001717")]
    [Address(RVA = "0x4A5A760", Offset = "0x4A59160", VA = "0x184A5A760")]
    public BlastGangExplosionProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001717 token=0x6001717 RVA=0x4A5A760");
    }
}
