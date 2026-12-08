// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace Comfort.Common;

[Serializable]
[Token(Token = "0x2000018")]
public class SuccessfulResult : IResult
{
    [Token(Token = "0x4000013")]
    [FieldOffset(Offset = "0x0")]
    public static readonly IResult New;

    [Token(Token = "0x4000014")]
    [FieldOffset(Offset = "0x8")]
    public static readonly Task<IResult> Task;

    [Token(Token = "0x1700000E")]
    public string Error
    {
        [Token(Token = "0x6000075")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000075 token=0x6000075 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x1700000F")]
    public int ErrorCode
    {
        [Token(Token = "0x6000076")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000076 token=0x6000076 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x17000010")]
    public bool Failed
    {
        [Token(Token = "0x6000077")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000077 token=0x6000077 RVA=0x6C3680"); }
    }

    [Token(Token = "0x17000011")]
    public bool Succeed
    {
        [Token(Token = "0x6000078")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000078 token=0x6000078 RVA=0x746A10"); }
    }

    [Token(Token = "0x6000079")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SuccessfulResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000079 token=0x6000079 RVA=0x6C2000");
    }

    [Token(Token = "0x600007A")]
    [Address(RVA = "0x2772DD0", Offset = "0x27717D0", VA = "0x182772DD0")]
    static SuccessfulResult()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007A token=0x600007A RVA=0x2772DD0");
    }
}
