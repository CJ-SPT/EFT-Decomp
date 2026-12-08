// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002C6")]
public abstract class DetailBakeData : ScriptableObject, ISerializationCallbackReceiver
{
    [Token(Token = "0x4001278")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    [HideInInspector]
    private int _prototypeCount;

    [Token(Token = "0x4001279")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    [HideInInspector]
    private Bounds _bounds;

    [Token(Token = "0x400127A")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [HideInInspector]
    private byte[] _bytes;

    [Token(Token = "0x17000745")]
    public int PrototypeCount
    {
        [Token(Token = "0x60012AF")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x060012AF nativeRVA=0x78F5F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._prototypeCount;
        }
    }

    [Token(Token = "0x17000746")]
    public Bounds Bounds
    {
        [Token(Token = "0x60012B0")]
        [Address(RVA = "0x4B79F70", Offset = "0x4B78970", VA = "0x184B79F70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B0 token=0x60012B0 RVA=0x4B79F70"); }
    }

    [Token(Token = "0x17000747")]
    public bool HasPayload
    {
        [Token(Token = "0x60012B1")]
        [Address(RVA = "0x4B79F90", Offset = "0x4B78990", VA = "0x184B79F90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B1 token=0x60012B1 RVA=0x4B79F90"); }
    }

    [Token(Token = "0x17000748")]
    protected byte[] Bytes
    {
        [Token(Token = "0x60012B2")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060012B2 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bytes;
        }
    }

    [Token(Token = "0x17000749")]
    internal byte[] PayloadBytes
    {
        [Token(Token = "0x60012B3")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060012B3 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bytes;
        }
    }

    [Token(Token = "0x60012B4")]
    [Address(RVA = "0x4B79FB0", Offset = "0x4B789B0", VA = "0x184B79FB0")]
    public bool Validate(DetailCollection collection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B4 token=0x60012B4 RVA=0x4B79FB0");
    }

    [Token(Token = "0x60012B5")]
    [Address(RVA = "0x4B7A210", Offset = "0x4B78C10", VA = "0x184B7A210")]
    internal void SetPayload(int prototypeCount, Bounds bounds, byte[] bytes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B5 token=0x60012B5 RVA=0x4B7A210");
    }

    [Token(Token = "0x60012B6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void OnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B6 token=0x60012B6 RVA=0x6C2000");
    }

    [Token(Token = "0x60012B7")]
    [Address(RVA = "0xED29A0", Offset = "0xED13A0", VA = "0x180ED29A0", Slot = "5")]
    public void OnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B7 token=0x60012B7 RVA=0xED29A0");
    }

    [Token(Token = "0x60012B8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    protected virtual void OnPayloadChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B8 token=0x60012B8 RVA=0x6C2000");
    }

    [Token(Token = "0x60012B9")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    protected virtual bool ValidateData(DetailCollection collection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012B9 token=0x60012B9 RVA=0x746A10");
    }

    [Token(Token = "0x60012BA")]
    [Address(RVA = "0x4B7A320", Offset = "0x4B78D20", VA = "0x184B7A320")]
    protected DetailBakeData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012BA token=0x60012BA RVA=0x4B7A320");
    }
}
