// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200084D")]
public abstract class ISyncAble : MonoBehaviour
{
    [Token(Token = "0x4003005")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    protected uint _random;

    [Token(Token = "0x4003006")]
    [FieldOffset(Offset = "0x0")]
    private static int _iterator;

    [Token(Token = "0x4003007")]
    [FieldOffset(Offset = "0x24")]
    private uint _scenePathHash;

    [Token(Token = "0x6003AE8")]
    [Address(RVA = "0x1CAD900", Offset = "0x1CAC300", VA = "0x181CAD900")]
    public void RegenerateRandom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AE8 token=0x6003AE8 RVA=0x1CAD900");
    }

    [Token(Token = "0x6003AE9")]
    [Address(RVA = "0x1CAD920", Offset = "0x1CAC320", VA = "0x181CAD920")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AE9 token=0x6003AE9 RVA=0x1CAD920");
    }

    [Token(Token = "0x6003AEA")]
    [Address(RVA = "0x1CAD9A0", Offset = "0x1CAC3A0", VA = "0x181CAD9A0")]
    protected void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AEA token=0x6003AEA RVA=0x1CAD9A0");
    }

    [Token(Token = "0x6003AEB")]
    [Address(RVA = "0x1CAD9C0", Offset = "0x1CAC3C0", VA = "0x181CAD9C0")]
    protected uint GetScenePathHash()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AEB token=0x6003AEB RVA=0x1CAD9C0");
    }

    [Token(Token = "0x6003AEC")]
    [Address(RVA = "0x1CADA50", Offset = "0x1CAC450", VA = "0x181CADA50")]
    private uint GetRandomUInt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AEC token=0x6003AEC RVA=0x1CADA50");
    }

    [Token(Token = "0x6003AED")]
    [Address(RVA = "0x1CADC20", Offset = "0x1CAC620", VA = "0x181CADC20")]
    public ulong GetSceneId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AED token=0x6003AED RVA=0x1CADC20");
    }

    [Token(Token = "0x6003AEE")]
    public abstract void Serialize(IBitWriterStream writerStream);

    [Token(Token = "0x6003AEF")]
    public abstract void Deserialize(IBitReaderStream readerStream);

    [Token(Token = "0x6003AF0")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected ISyncAble()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AF0 token=0x6003AF0 RVA=0x6C3700");
    }
}
