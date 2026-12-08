// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200023C")]
public class DebugTrainStarter : MonoBehaviour, IPhysicsTrigger
{
    [Token(Token = "0x4000BAC")]
    [FieldOffset(Offset = "0x20")]
    public bool TrainComeAction;

    [Token(Token = "0x4000BAD")]
    [FieldOffset(Offset = "0x28")]
    public GameObject GameObject;

    [Token(Token = "0x4000BAE")]
    [FieldOffset(Offset = "0x30")]
    public GameObject TrainEffect;

    [Token(Token = "0x4000BAF")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x17000346")]
    public string Description
    {
        [Token(Token = "0x6000CB6")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000CB6 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x6000CB7")]
    [Address(RVA = "0x1FF9540", Offset = "0x1FF7F40", VA = "0x181FF9540")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CB7 token=0x6000CB7 RVA=0x1FF9540");
    }

    [Token(Token = "0x6000CB8")]
    [Address(RVA = "0x1FF95C0", Offset = "0x1FF7FC0", VA = "0x181FF95C0", Slot = "4")]
    public void OnTriggerEnter(Collider other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CB8 token=0x6000CB8 RVA=0x1FF95C0");
    }

    [Token(Token = "0x6000CB9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CB9 token=0x6000CB9 RVA=0x6C2000");
    }

    [Token(Token = "0x6000CBA")]
    [Address(RVA = "0xC5CA40", Offset = "0xC5B440", VA = "0x180C5CA40")]
    public DebugTrainStarter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CBA token=0x6000CBA RVA=0xC5CA40");
    }

    [Token(Token = "0x6000CBB")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CBB token=0x6000CBB RVA=0x8209B0");
    }

    [Token(Token = "0x6000CBC")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CBC token=0x6000CBC RVA=0x820A50");
    }
}
