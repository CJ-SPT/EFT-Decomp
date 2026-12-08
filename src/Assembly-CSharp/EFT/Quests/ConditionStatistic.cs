// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using EFT.Counters;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x20041D5")]
[Obfuscation(Exclude = true)]
public sealed class ConditionStatistic : ConditionOneTarget
{
    [Token(Token = "0x4015530")]
    [FieldOffset(Offset = "0xE8")]
    private CountersCollection.Identifier _counter;

    [Token(Token = "0x4015531")]
    [FieldOffset(Offset = "0xF0")]
    private CounterTag? _counterTag;

    [Token(Token = "0x4015532")]
    [FieldOffset(Offset = "0xF8")]
    public bool byTag;

    [Token(Token = "0x17003E9F")]
    [JsonIgnore]
    public CountersCollection.Identifier Counter
    {
        [Token(Token = "0x60190AB")]
        [Address(RVA = "0x19DF790", Offset = "0x19DE190", VA = "0x1819DF790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190AB token=0x60190AB RVA=0x19DF790"); }
    }

    [Token(Token = "0x17003EA0")]
    [JsonIgnore]
    public CounterTag CounterTag
    {
        [Token(Token = "0x60190AC")]
        [Address(RVA = "0x19DF930", Offset = "0x19DE330", VA = "0x1819DF930")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190AC token=0x60190AC RVA=0x19DF930"); }
    }

    [Token(Token = "0x60190AD")]
    [Address(RVA = "0x19D0F40", Offset = "0x19CF940", VA = "0x1819D0F40")]
    public ConditionStatistic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060190AD token=0x60190AD RVA=0x19D0F40");
    }
}
