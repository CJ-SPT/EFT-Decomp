// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.DistantShadowsStructure;
using UnityEngine;

namespace RenderStackStructure.ImpostorsStructure;

[Token(Token = "0x20001C3")]
[DisallowMultipleComponent]
[RequireComponent(typeof(LODGroup))]
[AddComponentMenu("RenderStack/Impostor")]
public sealed class Impostor : RenderStackObject<Impostor, IImpostors>, IDistantShadowProxy
{
    [Token(Token = "0x4000D8D")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private ImpostorType _type;

    [Token(Token = "0x1700055E")]
    public ImpostorType Type
    {
        [Token(Token = "0x6000CAF")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000CAF nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._type;
        }
    }

    [Token(Token = "0x1700055F")]
    public LODGroup LodGroup
    {
        [Token(Token = "0x6000CB0")]
        [Address(RVA = "0x4B21A00", Offset = "0x4B20400", VA = "0x184B21A00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CB0 token=0x6000CB0 RVA=0x4B21A00"); }
    }

    [Token(Token = "0x17000560")]
    private bool RenderStackStructure_002EDistantShadowsStructure_002EIDistantShadowProxy_002EIsActive
    {
        [Token(Token = "0x6000CB1")]
        [Address(RVA = "0x4B21A40", Offset = "0x4B20440", VA = "0x184B21A40", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CB1 token=0x6000CB1 RVA=0x4B21A40"); }
    }

    [Token(Token = "0x6000CB2")]
    [Address(RVA = "0x4B21B50", Offset = "0x4B20550", VA = "0x184B21B50")]
    public Impostor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CB2 token=0x6000CB2 RVA=0x4B21B50");
    }
}
