// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Quests;

[Token(Token = "0x2004171")]
public abstract class ConditionalBook<TConditional> : BindableList<TConditional>, IDisposable
    where TConditional : IConditional
{
    [Token(Token = "0x2004172")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4015456")]
        [FieldOffset(Offset = "0x0")]
        public string id;

        [Token(Token = "0x6018F2A")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F2A token=0x6018F2A RVA=unavailable");
        }

        [Token(Token = "0x6018F2B")]
        internal bool _003CGetConditional_003Eb__0(TConditional conditional)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F2B token=0x6018F2B RVA=unavailable");
        }
    }

    [Token(Token = "0x2004173")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x4015457")]
        [FieldOffset(Offset = "0x0")]
        public int id;

        [Token(Token = "0x6018F2C")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F2C token=0x6018F2C RVA=unavailable");
        }

        [Token(Token = "0x6018F2D")]
        internal bool _003CGetConditional_003Eb__0(TConditional conditional)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F2D token=0x6018F2D RVA=unavailable");
        }
    }

    [Token(Token = "0x4015453")]
    [FieldOffset(Offset = "0x0")]
    protected readonly string ProfileId;

    [Token(Token = "0x4015454")]
    [FieldOffset(Offset = "0x0")]
    protected readonly EPlayerSide ProfileSide;

    [Token(Token = "0x4015455")]
    [FieldOffset(Offset = "0x0")]
    protected readonly Dictionary<MongoID, TaskConditionCounter> ConditionCounters;

    [Token(Token = "0x6018F21")]
    protected ConditionalBook(string profileId, EPlayerSide profileSide, Dictionary<MongoID, TaskConditionCounter> conditionCounters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F21 token=0x6018F21 RVA=unavailable");
    }

    [Token(Token = "0x6018F22")]
    public abstract void LoadAll();

    [Token(Token = "0x6018F23")]
    public abstract void RemoveConditionalsWithoutTemplate();

    [Token(Token = "0x6018F24")]
    [CanBeNull]
    public TConditional GetConditional(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F24 token=0x6018F24 RVA=unavailable");
    }

    [Token(Token = "0x6018F25")]
    [CanBeNull]
    public TConditional GetConditional(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F25 token=0x6018F25 RVA=unavailable");
    }

    [Token(Token = "0x6018F26")]
    public void ResetNullableConditions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F26 token=0x6018F26 RVA=unavailable");
    }

    [Token(Token = "0x6018F27")]
    public void TestConditions(int valueToAdd, params ConditionCheck[] checks)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F27 token=0x6018F27 RVA=unavailable");
    }

    [Token(Token = "0x6018F28")]
    public void TestGroupProgressConditions(int valueToAdd, params ConditionCheck[] checks)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018F28 token=0x6018F28 RVA=unavailable");
    }

    [Token(Token = "0x6018F29")]
    public abstract void Dispose();
}
