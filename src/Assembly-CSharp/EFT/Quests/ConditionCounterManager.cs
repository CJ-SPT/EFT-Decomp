// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Quests;

[Serializable]
[Token(Token = "0x20041A6")]
public sealed class ConditionCounterManager
{
    [Token(Token = "0x20041A7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x40154DD")]
        [FieldOffset(Offset = "0x10")]
        public TaskConditionCounter counter;

        [Token(Token = "0x6019037")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019037 token=0x6019037 RVA=0x6C2000");
        }

        [Token(Token = "0x6019038")]
        [Address(RVA = "0x19D9970", Offset = "0x19D8370", VA = "0x1819D9970")]
        internal bool _003CLoad_003Eb__0(TaskConditionCounter x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019038 token=0x6019038 RVA=0x19D9970");
        }
    }

    [Token(Token = "0x20041A8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x40154DE")]
        [FieldOffset(Offset = "0x10")]
        public MongoID id;

        [Token(Token = "0x6019039")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019039 token=0x6019039 RVA=0x6C2000");
        }

        [Token(Token = "0x601903A")]
        [Address(RVA = "0x19D9A70", Offset = "0x19D8470", VA = "0x1819D9A70")]
        internal bool _003CGetCounter_003Eb__0(TaskConditionCounter counter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601903A token=0x601903A RVA=0x19D9A70");
        }
    }

    [Token(Token = "0x40154D9")]
    [FieldOffset(Offset = "0x10")]
    private readonly IConditional _conditional;

    [Token(Token = "0x40154DA")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<MongoID, TaskConditionCounter> _profileCounters;

    [Token(Token = "0x40154DB")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<TaskConditionCounter> _counters;

    [Token(Token = "0x40154DC")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<TaskConditionCounter> _matchedCountersScratch;

    [Token(Token = "0x601902D")]
    [Address(RVA = "0x19D8110", Offset = "0x19D6B10", VA = "0x1819D8110")]
    public ConditionCounterManager(IConditional conditional, Dictionary<MongoID, TaskConditionCounter> profileCounters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601902D token=0x601902D RVA=0x19D8110");
    }

    [Token(Token = "0x601902E")]
    [Address(RVA = "0x19D8310", Offset = "0x19D6D10", VA = "0x1819D8310")]
    public void LoadConditionCounters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601902E token=0x601902E RVA=0x19D8310");
    }

    [Token(Token = "0x601902F")]
    [Address(RVA = "0x19D8810", Offset = "0x19D7210", VA = "0x1819D8810")]
    private void Load(IEnumerable<ConditionCounterCreator> templates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601902F token=0x601902F RVA=0x19D8810");
    }

    [Token(Token = "0x6019030")]
    [Address(RVA = "0x19D8C20", Offset = "0x19D7620", VA = "0x1819D8C20")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019030 token=0x6019030 RVA=0x19D8C20");
    }

    [Token(Token = "0x6019031")]
    [Address(RVA = "0x19D8F10", Offset = "0x19D7910", VA = "0x1819D8F10")]
    [CanBeNull]
    public TaskConditionCounter GetCounter(MongoID id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019031 token=0x6019031 RVA=0x19D8F10");
    }

    [Token(Token = "0x6019032")]
    [Address(RVA = "0x19D9040", Offset = "0x19D7A40", VA = "0x1819D9040")]
    private void CollectCounters(ConditionCheck[] checks, bool excludeNonGroupProgress, List<TaskConditionCounter> results)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019032 token=0x6019032 RVA=0x19D9040");
    }

    [Token(Token = "0x6019033")]
    [Address(RVA = "0x19D91F0", Offset = "0x19D7BF0", VA = "0x1819D91F0")]
    public void Test(int valueToAdd, params ConditionCheck[] checks)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019033 token=0x6019033 RVA=0x19D91F0");
    }

    [Token(Token = "0x6019034")]
    [Address(RVA = "0x19D92F0", Offset = "0x19D7CF0", VA = "0x1819D92F0")]
    public void TestFromGroupPartyMember(int valueToAdd, params ConditionCheck[] checks)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019034 token=0x6019034 RVA=0x19D92F0");
    }

    [Token(Token = "0x6019035")]
    [Address(RVA = "0x19D93F0", Offset = "0x19D7DF0", VA = "0x1819D93F0")]
    private static void Test(int valueToAdd, TaskConditionCounter counter, ConditionCheck[] checks)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019035 token=0x6019035 RVA=0x19D93F0");
    }

    [Token(Token = "0x6019036")]
    [Address(RVA = "0x19D9560", Offset = "0x19D7F60", VA = "0x1819D9560")]
    public void ResetNullableConditions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019036 token=0x6019036 RVA=0x19D9560");
    }
}
