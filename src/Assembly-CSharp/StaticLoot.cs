// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000990")]
public class StaticLoot : MonoBehaviour, IStaticLoot
{
    [Token(Token = "0x4003813")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _id;

    [Token(Token = "0x17000AFB")]
    public string Id
    {
        [Token(Token = "0x6004517")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x06004517 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._id;
        }
    }

    [Token(Token = "0x6004518")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public StaticLoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004518 token=0x6004518 RVA=0x6C3700");
    }
}
