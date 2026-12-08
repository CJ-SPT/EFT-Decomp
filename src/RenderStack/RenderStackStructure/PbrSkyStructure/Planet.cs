// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Serializable]
[Token(Token = "0x200019C")]
public class Planet
{
    [Token(Token = "0x4000C77")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private float _latitude;

    [Token(Token = "0x4000C78")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private float _longitude;

    [Token(Token = "0x4000C79")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private float _utc;

    [Token(Token = "0x170004B7")]
    public float Latitude
    {
        [Token(Token = "0x6000B30")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        get
        {
            // Reimplemented token=0x06000B30 nativeRVA=0x7262B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._latitude;
        }
    }

    [Token(Token = "0x170004B8")]
    public float Longitude
    {
        [Token(Token = "0x6000B31")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        get
        {
            // Reimplemented token=0x06000B31 nativeRVA=0xA52A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._longitude;
        }
    }

    [Token(Token = "0x170004B9")]
    public float Utc
    {
        [Token(Token = "0x6000B32")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x06000B32 nativeRVA=0x8B9A90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._utc;
        }
    }

    [Token(Token = "0x6000B33")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Planet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B33 token=0x6000B33 RVA=0x6C2000");
    }
}
