// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Quests;

[Token(Token = "0x200425B")]
public abstract class QuestLocationObject : MonoBehaviour, IQuestObject
{
    [Token(Token = "0x40156DB")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _id;

    [Token(Token = "0x40156DC")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _questTemplateId;

    [Token(Token = "0x40156DD")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private string _conditionId;

    [Token(Token = "0x40156DE")]
    [FieldOffset(Offset = "0x38")]
    private MongoID? _conditionMongoId;

    [Token(Token = "0x40156DF")]
    [FieldOffset(Offset = "0x58")]
    protected int _netId;

    [Token(Token = "0x17003EEA")]
    public string Id
    {
        [Token(Token = "0x6019346")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x06019346 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._id;
        }
    }

    [Token(Token = "0x17003EEB")]
    public string QuestTemplateId
    {
        [Token(Token = "0x6019347")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "5")]
        get
        {
            // Reimplemented token=0x06019347 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._questTemplateId;
        }
    }

    [Token(Token = "0x17003EEC")]
    public string ConditionId
    {
        [Token(Token = "0x6019348")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "6")]
        get
        {
            // Reimplemented token=0x06019348 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._conditionId;
        }
    }

    [Token(Token = "0x17003EED")]
    public virtual int NetworkId
    {
        [Token(Token = "0x6019349")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470", Slot = "9")]
        get
        {
            // Reimplemented token=0x06019349 nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._netId;
        }
    }

    [Token(Token = "0x17003EEE")]
    public GameObject GameObject
    {
        [Token(Token = "0x601934A")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601934A token=0x601934A RVA=0x1229920"); }
    }

    [Token(Token = "0x601934B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public virtual void SetQuestObjectActiveState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601934B token=0x601934B RVA=0x6C2000");
    }

    [Token(Token = "0x601934C")]
    [Address(RVA = "0x1A00F30", Offset = "0x19FF930", VA = "0x181A00F30")]
    public bool TryGetConditionMongoId(out MongoID id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601934C token=0x601934C RVA=0x1A00F30");
    }

    [Token(Token = "0x601934D")]
    [Address(RVA = "0x1A01190", Offset = "0x19FFB90", VA = "0x181A01190")]
    public int BuildNetId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601934D token=0x601934D RVA=0x1A01190");
    }

    [Token(Token = "0x601934E")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected QuestLocationObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601934E token=0x601934E RVA=0x6C3700");
    }
}
