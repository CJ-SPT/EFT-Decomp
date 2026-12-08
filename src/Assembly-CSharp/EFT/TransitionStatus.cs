// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x20018E6")]
public struct TransitionStatus
{
    [Token(Token = "0x40093A9")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool InTransition__BackingField;

    [Token(Token = "0x40093AA")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private string Location__BackingField;

    [Token(Token = "0x40093AB")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool Training__BackingField;

    [Token(Token = "0x40093AC")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private ESideType Side__BackingField;

    [Token(Token = "0x40093AD")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private ERaidMode Mode__BackingField;

    [Token(Token = "0x40093AE")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private EDateTime Time__BackingField;

    [Token(Token = "0x17001837")]
    [JsonProperty]
    public bool InTransition
    {
        [Token(Token = "0x6009E75")]
        [Address(RVA = "0xC80F80", Offset = "0xC7F980", VA = "0x180C80F80")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E75 token=0x6009E75 RVA=0xC80F80"); }
        [Token(Token = "0x6009E76")]
        [Address(RVA = "0xF45640", Offset = "0xF44040", VA = "0x180F45640")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E76 token=0x6009E76 RVA=0xF45640"); }
    }

    [Token(Token = "0x17001838")]
    [JsonProperty]
    public string Location
    {
        [Token(Token = "0x6009E77")]
        [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E77 token=0x6009E77 RVA=0x911A20"); }
        [Token(Token = "0x6009E78")]
        [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E78 token=0x6009E78 RVA=0x911A30"); }
    }

    [Token(Token = "0x17001839")]
    [JsonProperty]
    public bool Training
    {
        [Token(Token = "0x6009E79")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E79 token=0x6009E79 RVA=0x805030"); }
        [Token(Token = "0x6009E7A")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E7A token=0x6009E7A RVA=0x805040"); }
    }

    [Token(Token = "0x1700183A")]
    [JsonProperty]
    public ESideType Side
    {
        [Token(Token = "0x6009E7B")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E7B token=0x6009E7B RVA=0x871A20"); }
        [Token(Token = "0x6009E7C")]
        [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E7C token=0x6009E7C RVA=0x871A30"); }
    }

    [Token(Token = "0x1700183B")]
    [JsonProperty]
    public ERaidMode Mode
    {
        [Token(Token = "0x6009E7D")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E7D token=0x6009E7D RVA=0x78F5F0"); }
        [Token(Token = "0x6009E7E")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E7E token=0x6009E7E RVA=0x7D6760"); }
    }

    [Token(Token = "0x1700183C")]
    [JsonProperty]
    public EDateTime Time
    {
        [Token(Token = "0x6009E7F")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E7F token=0x6009E7F RVA=0x7DDD20"); }
        [Token(Token = "0x6009E80")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E80 token=0x6009E80 RVA=0x7DDD30"); }
    }

    [Token(Token = "0x6009E81")]
    [Address(RVA = "0x2591BF0", Offset = "0x25905F0", VA = "0x182591BF0")]
    public TransitionStatus(string targetLocation, bool training, ESideType side, ERaidMode mode, EDateTime time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E81 token=0x6009E81 RVA=0x2591BF0");
    }
}
