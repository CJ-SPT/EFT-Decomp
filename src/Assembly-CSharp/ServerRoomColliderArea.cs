// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20006DA")]
public class ServerRoomColliderArea : MonoBehaviour, IPhysicsTriggerWithStay, IPhysicsTrigger
{
    [Token(Token = "0x4002931")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BoxCollider areaCollider;

    [Token(Token = "0x4002932")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private bool _validatePlayerCenterInside;

    [Token(Token = "0x4002933")]
    [FieldOffset(Offset = "0x30")]
    private Dictionary<int, int> _playersTriggerCounter;

    [Token(Token = "0x4002934")]
    [FieldOffset(Offset = "0x38")]
    private Dictionary<Collider, IPlayer> _playersColliders;

    [Token(Token = "0x4002935")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x4002936")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private EventHandler<AudioTriggerAreaEventArgs> m_OnTriggerArea;

    [Token(Token = "0x17000881")]
    public BoxCollider AreaCollider
    {
        [Token(Token = "0x6003309")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06003309 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.areaCollider;
        }
    }

    [Token(Token = "0x17000882")]
    public virtual string Description
    {
        [Token(Token = "0x600330A")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600330A nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x14000072")]
    public event EventHandler<AudioTriggerAreaEventArgs> OnTriggerArea
    {
        [Token(Token = "0x600330B")]
        [Address(RVA = "0x1C00A70", Offset = "0x1BFF470", VA = "0x181C00A70")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600330B token=0x600330B RVA=0x1C00A70"); }
        [Token(Token = "0x600330C")]
        [Address(RVA = "0x1C00B80", Offset = "0x1BFF580", VA = "0x181C00B80")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600330C token=0x600330C RVA=0x1C00B80"); }
    }

    [Token(Token = "0x600330D")]
    [Address(RVA = "0x1C00C90", Offset = "0x1BFF690", VA = "0x181C00C90")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600330D token=0x600330D RVA=0x1C00C90");
    }

    [Token(Token = "0x600330E")]
    [Address(RVA = "0x1C00DB0", Offset = "0x1BFF7B0", VA = "0x181C00DB0", Slot = "5")]
    public void OnTriggerEnter(Collider coll)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600330E token=0x600330E RVA=0x1C00DB0");
    }

    [Token(Token = "0x600330F")]
    [Address(RVA = "0x1C00EB0", Offset = "0x1BFF8B0", VA = "0x181C00EB0", Slot = "4")]
    private void IPhysicsTriggerWithStay_002EOnTriggerStayCustom(Collider coll, Collider triggerCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600330F token=0x600330F RVA=0x1C00EB0");
    }

    [Token(Token = "0x6003310")]
    [Address(RVA = "0x1C011D0", Offset = "0x1BFFBD0", VA = "0x181C011D0", Slot = "6")]
    public void OnTriggerExit(Collider coll)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003310 token=0x6003310 RVA=0x1C011D0");
    }

    [Token(Token = "0x6003311")]
    [Address(RVA = "0x1C014D0", Offset = "0x1BFFED0", VA = "0x181C014D0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003311 token=0x6003311 RVA=0x1C014D0");
    }

    [Token(Token = "0x6003312")]
    [Address(RVA = "0x1C01520", Offset = "0x1BFFF20", VA = "0x181C01520")]
    public void Clear(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003312 token=0x6003312 RVA=0x1C01520");
    }

    [Token(Token = "0x6003313")]
    [Address(RVA = "0x1C01580", Offset = "0x1BFFF80", VA = "0x181C01580")]
    private void ExecuteOnEnter(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003313 token=0x6003313 RVA=0x1C01580");
    }

    [Token(Token = "0x6003314")]
    [Address(RVA = "0x1C01690", Offset = "0x1C00090", VA = "0x181C01690")]
    private void ExecuteOnExit(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003314 token=0x6003314 RVA=0x1C01690");
    }

    [Token(Token = "0x6003315")]
    [Address(RVA = "0x1C017A0", Offset = "0x1C001A0", VA = "0x181C017A0")]
    public BoxCollider GetCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003315 token=0x6003315 RVA=0x1C017A0");
    }

    [Token(Token = "0x6003316")]
    [Address(RVA = "0x1C01860", Offset = "0x1C00260", VA = "0x181C01860")]
    public ServerRoomColliderArea()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003316 token=0x6003316 RVA=0x1C01860");
    }

    [Token(Token = "0x6003317")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "7")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003317 token=0x6003317 RVA=0x8209B0");
    }

    [Token(Token = "0x6003318")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "8")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003318 token=0x6003318 RVA=0x820A50");
    }
}
