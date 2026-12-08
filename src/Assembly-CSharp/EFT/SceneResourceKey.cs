// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x2001D1C")]
[GenerateBinarySerialization]
public class SceneResourceKey : ResourceKey, ISceneResource
{
    [Token(Token = "0x400AAF9")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _onlyOffline;

    [Token(Token = "0x17001CAA")]
    [IgnoreBinarySerialization]
    public bool onlyOffline
    {
        [Token(Token = "0x600BFD4")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600BFD4 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._onlyOffline;
        }
        [Token(Token = "0x600BFD5")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        set
        {
            // Reimplemented token=0x0600BFD5 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._onlyOffline = value;
        }
    }

    [Token(Token = "0x600BFD6")]
    [Address(RVA = "0x953030", Offset = "0x951A30", VA = "0x180953030")]
    protected bool Equals(SceneResourceKey other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFD6 token=0x600BFD6 RVA=0x953030");
    }

    [Token(Token = "0x600BFD7")]
    [Address(RVA = "0x953080", Offset = "0x951A80", VA = "0x180953080", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFD7 token=0x600BFD7 RVA=0x953080");
    }

    [Token(Token = "0x600BFD8")]
    [Address(RVA = "0x953190", Offset = "0x951B90", VA = "0x180953190")]
    public SceneResourceKey()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFD8 token=0x600BFD8 RVA=0x953190");
    }
}
