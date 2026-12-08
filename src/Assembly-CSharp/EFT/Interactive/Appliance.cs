// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Hideout;
using Il2CppDummyDll;
using Sirenix.Serialization;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035FF")]
public class Appliance : InteractableObject, ISerializationCallbackReceiver, ISupportsPrefabSerialization
{
    [Token(Token = "0x4011497")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private List<IInteractiveAmbianceObject> _ambianceObjects;

    [Token(Token = "0x4011498")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private string _objectId;

    [Token(Token = "0x4011499")]
    [FieldOffset(Offset = "0x68")]
    private bool _enabled;

    [Token(Token = "0x401149A")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    [HideInInspector]
    private SerializationData _serializationData;

    [Token(Token = "0x17003645")]
    public string ObjectId
    {
        [Token(Token = "0x6014B70")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06014B70 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._objectId;
        }
    }

    [Token(Token = "0x17003646")]
    public bool Enabled
    {
        [Token(Token = "0x6014B71")]
        [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0")]
        get
        {
            // Reimplemented token=0x06014B71 nativeRVA=0x714AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x17003647")]
    private SerializationData Sirenix_002ESerialization_002EISupportsPrefabSerialization_002ESerializationData
    {
        [Token(Token = "0x6014B76")]
        [Address(RVA = "0x13D1BE0", Offset = "0x13D05E0", VA = "0x1813D1BE0", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B76 token=0x6014B76 RVA=0x13D1BE0"); }
        [Token(Token = "0x6014B77")]
        [Address(RVA = "0x13D1C10", Offset = "0x13D0610", VA = "0x1813D1C10", Slot = "23")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B77 token=0x6014B77 RVA=0x13D1C10"); }
    }

    [Token(Token = "0x6014B72")]
    [Address(RVA = "0x13D17B0", Offset = "0x13D01B0", VA = "0x1813D17B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B72 token=0x6014B72 RVA=0x13D17B0");
    }

    [Token(Token = "0x6014B73")]
    [Address(RVA = "0x13D1950", Offset = "0x13D0350", VA = "0x1813D1950")]
    public void TurnOn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B73 token=0x6014B73 RVA=0x13D1950");
    }

    [Token(Token = "0x6014B74")]
    [Address(RVA = "0x13D1960", Offset = "0x13D0360", VA = "0x1813D1960")]
    public void TurnOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B74 token=0x6014B74 RVA=0x13D1960");
    }

    [Token(Token = "0x6014B75")]
    [Address(RVA = "0x13D1970", Offset = "0x13D0370", VA = "0x1813D1970")]
    private void SetActive(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B75 token=0x6014B75 RVA=0x13D1970");
    }

    [Token(Token = "0x6014B78")]
    [Address(RVA = "0x13D1C90", Offset = "0x13D0690", VA = "0x1813D1C90", Slot = "21")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B78 token=0x6014B78 RVA=0x13D1C90");
    }

    [Token(Token = "0x6014B79")]
    [Address(RVA = "0x13D1CF0", Offset = "0x13D06F0", VA = "0x1813D1CF0", Slot = "20")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B79 token=0x6014B79 RVA=0x13D1CF0");
    }

    [Token(Token = "0x6014B7A")]
    [Address(RVA = "0x13D1D50", Offset = "0x13D0750", VA = "0x1813D1D50")]
    public Appliance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B7A token=0x6014B7A RVA=0x13D1D50");
    }
}
