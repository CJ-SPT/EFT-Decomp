// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.GlobalEvents;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003549")]
public class FlareShootDetectorZone : MonoBehaviour
{
    [Token(Token = "0x40110C7")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string zoneID;

    [Token(Token = "0x40110C8")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private FlareEventType flareTypeForHandle;

    [Token(Token = "0x40110C9")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private List<PhysicsTriggerHandler> _triggerHandlers;

    [Token(Token = "0x40110CA")]
    [FieldOffset(Offset = "0x38")]
    private HashSet<string> _shotPlayerProfiles;

    [Token(Token = "0x40110CB")]
    [FieldOffset(Offset = "0x40")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x60146D3")]
    [Address(RVA = "0x137DC40", Offset = "0x137C640", VA = "0x18137DC40")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146D3 token=0x60146D3 RVA=0x137DC40");
    }

    [Token(Token = "0x60146D4")]
    [Address(RVA = "0x137DF40", Offset = "0x137C940", VA = "0x18137DF40")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146D4 token=0x60146D4 RVA=0x137DF40");
    }

    [Token(Token = "0x60146D5")]
    [Address(RVA = "0x137DFC0", Offset = "0x137C9C0", VA = "0x18137DFC0")]
    private void OnTriggerEnterHandler(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146D5 token=0x60146D5 RVA=0x137DFC0");
    }

    [Token(Token = "0x60146D6")]
    [Address(RVA = "0x137E170", Offset = "0x137CB70", VA = "0x18137E170")]
    private void OnTriggerExitHandler(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146D6 token=0x60146D6 RVA=0x137E170");
    }

    [Token(Token = "0x60146D7")]
    [Address(RVA = "0x137E320", Offset = "0x137CD20", VA = "0x18137E320")]
    private void OnFlareEventRaised(FlareSuccessEvent flareEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146D7 token=0x60146D7 RVA=0x137E320");
    }

    [Token(Token = "0x60146D8")]
    [Address(RVA = "0x137E7D0", Offset = "0x137D1D0", VA = "0x18137E7D0")]
    public FlareShootDetectorZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146D8 token=0x60146D8 RVA=0x137E7D0");
    }

    [Token(Token = "0x60146D9")]
    [Address(RVA = "0x137E960", Offset = "0x137D360", VA = "0x18137E960")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__5_0(FlareSuccessEvent flareEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146D9 token=0x60146D9 RVA=0x137E960");
    }
}
