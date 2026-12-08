// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.SynchronizableObjects;

[Token(Token = "0x20027DE")]
public sealed class TripwireInteractionTrigger : MonoBehaviour, IInteractive
{
    [Token(Token = "0x400DEF6")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private TripwireSynchronizableObject _tripwireSynchronizable;

    [Token(Token = "0x17002454")]
    public TripwireSynchronizableObject Tripwire
    {
        [Token(Token = "0x600F8D4")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600F8D4 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._tripwireSynchronizable;
        }
    }

    [Token(Token = "0x600F8D5")]
    [Address(RVA = "0xE52F20", Offset = "0xE51920", VA = "0x180E52F20")]
    public bool DistanceCheck(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8D5 token=0x600F8D5 RVA=0xE52F20");
    }

    [Token(Token = "0x600F8D6")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TripwireInteractionTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8D6 token=0x600F8D6 RVA=0x6C3700");
    }
}
