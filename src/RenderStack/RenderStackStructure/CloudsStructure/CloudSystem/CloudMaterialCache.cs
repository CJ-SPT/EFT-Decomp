// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.CloudsStructure.CloudSystem;

[Token(Token = "0x2000357")]
internal sealed class CloudMaterialCache
{
    [Token(Token = "0x2000358")]
    private struct HashCache
    {
        [Token(Token = "0x400165F")]
        [FieldOffset(Offset = "0x0")]
        private int _hash;

        [Token(Token = "0x4001660")]
        [FieldOffset(Offset = "0x4")]
        private bool _hasHash;

        [Token(Token = "0x600168D")]
        [Address(RVA = "0x4A529A0", Offset = "0x4A513A0", VA = "0x184A529A0")]
        public void Invalidate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600168D token=0x600168D RVA=0x4A529A0");
        }

        [Token(Token = "0x600168E")]
        [Address(RVA = "0x4A529B0", Offset = "0x4A513B0", VA = "0x184A529B0")]
        public bool Update(int hash)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600168E token=0x600168E RVA=0x4A529B0");
        }
    }

    [Token(Token = "0x400165D")]
    [FieldOffset(Offset = "0x10")]
    private HashCache _static;

    [Token(Token = "0x400165E")]
    [FieldOffset(Offset = "0x18")]
    private HashCache _flow;

    [Token(Token = "0x6001688")]
    [Address(RVA = "0x4A52430", Offset = "0x4A50E30", VA = "0x184A52430")]
    public void Invalidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001688 token=0x6001688 RVA=0x4A52430");
    }

    [Token(Token = "0x6001689")]
    [Address(RVA = "0x4A52440", Offset = "0x4A50E40", VA = "0x184A52440")]
    public bool TryUpdate(CloudsResources resources)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001689 token=0x6001689 RVA=0x4A52440");
    }

    [Token(Token = "0x600168A")]
    [Address(RVA = "0x4A52700", Offset = "0x4A51100", VA = "0x184A52700")]
    private static void ApplyStatic(CloudsResources resources)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600168A token=0x600168A RVA=0x4A52700");
    }

    [Token(Token = "0x600168B")]
    [Address(RVA = "0x4A52910", Offset = "0x4A51310", VA = "0x184A52910")]
    private static void ApplyFlow(CloudsResources resources)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600168B token=0x600168B RVA=0x4A52910");
    }

    [Token(Token = "0x600168C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CloudMaterialCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600168C token=0x600168C RVA=0x6C2000");
    }
}
