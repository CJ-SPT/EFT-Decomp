// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Diz.Skinning;

[Token(Token = "0x20013C8")]
public abstract class AbstractSkin : MonoBehaviour
{
    [Token(Token = "0x40078D8")]
    [FieldOffset(Offset = "0x20")]
    protected Action _unsubscribe;

    [Token(Token = "0x170012D6")]
    public abstract SkinnedMeshRenderer SkinnedMeshRenderer
    {
        [Token(Token = "0x6008055")]
        get;
    }

    [Token(Token = "0x6008053")]
    public abstract void ApplySkin();

    [Token(Token = "0x6008054")]
    public abstract void Unskin();

    [Token(Token = "0x6008056")]
    [Address(RVA = "0x232BEF0", Offset = "0x232A8F0", VA = "0x18232BEF0")]
    protected void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008056 token=0x6008056 RVA=0x232BEF0");
    }

    [Token(Token = "0x6008057")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected AbstractSkin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008057 token=0x6008057 RVA=0x6C3700");
    }
}
