// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace Comfort.Common;

[Serializable]
[Token(Token = "0x2000019")]
public class FailedResult : IResult
{
    [Token(Token = "0x4000015")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string Error__BackingField;

    [Token(Token = "0x4000016")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int ErrorCode__BackingField;

    [Token(Token = "0x17000012")]
    public Task<IResult> Task
    {
        [Token(Token = "0x600007B")]
        [Address(RVA = "0x2772F70", Offset = "0x2771970", VA = "0x182772F70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007B token=0x600007B RVA=0x2772F70"); }
    }

    [Token(Token = "0x17000013")]
    public string Error
    {
        [Token(Token = "0x600007C")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007C token=0x600007C RVA=0x747140"); }
        [Token(Token = "0x600007D")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007D token=0x600007D RVA=0x700780"); }
    }

    [Token(Token = "0x17000014")]
    public int ErrorCode
    {
        [Token(Token = "0x600007E")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0", Slot = "5")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007E token=0x600007E RVA=0x78F5F0"); }
        [Token(Token = "0x600007F")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007F token=0x600007F RVA=0x7D6760"); }
    }

    [Token(Token = "0x17000015")]
    public bool Failed
    {
        [Token(Token = "0x6000080")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000080 token=0x6000080 RVA=0x746A10"); }
    }

    [Token(Token = "0x17000016")]
    public bool Succeed
    {
        [Token(Token = "0x6000081")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000081 token=0x6000081 RVA=0x6C3680"); }
    }

    [Token(Token = "0x6000082")]
    [Address(RVA = "0xAC5950", Offset = "0xAC4350", VA = "0x180AC5950")]
    public FailedResult(string error, int errorCode = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000082 token=0x6000082 RVA=0xAC5950");
    }
}
