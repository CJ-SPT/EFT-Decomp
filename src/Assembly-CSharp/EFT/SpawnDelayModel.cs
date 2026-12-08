// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200188A")]
public abstract class SpawnDelayModel<T> : ISpawnDelayModel
    where T : SpawnDelayModel<T>
{
    [Token(Token = "0x4009208")]
    [FieldOffset(Offset = "0x0")]
    protected readonly string CauseStack;

    [Token(Token = "0x4009209")]
    [FieldOffset(Offset = "0x0")]
    public readonly Action<T> ContinuationCallback;

    [Token(Token = "0x400920A")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly int Count__BackingField;

    [Token(Token = "0x400920B")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly BotCreationData Data__BackingField;

    [Token(Token = "0x400920C")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly bool CanBeRemoved__BackingField;

    [Token(Token = "0x400920D")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly float CreatedTime__BackingField;

    [Token(Token = "0x400920E")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private float LastCheckTime__BackingField;

    [Token(Token = "0x400920F")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private SpawnDelaysService.ERemoveDelayReason RemoveReason__BackingField;

    [Token(Token = "0x170017FE")]
    public int Count
    {
        [Token(Token = "0x6009C83")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C83 token=0x6009C83 RVA=unavailable"); }
    }

    [Token(Token = "0x170017FF")]
    public BotCreationData Data
    {
        [Token(Token = "0x6009C84")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C84 token=0x6009C84 RVA=unavailable"); }
    }

    [Token(Token = "0x17001800")]
    public bool CanBeRemoved
    {
        [Token(Token = "0x6009C85")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C85 token=0x6009C85 RVA=unavailable"); }
    }

    [Token(Token = "0x17001801")]
    public float CreatedTime
    {
        [Token(Token = "0x6009C86")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C86 token=0x6009C86 RVA=unavailable"); }
    }

    [Token(Token = "0x17001802")]
    public float LastCheckTime
    {
        [Token(Token = "0x6009C87")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C87 token=0x6009C87 RVA=unavailable"); }
        [Token(Token = "0x6009C88")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C88 token=0x6009C88 RVA=unavailable"); }
    }

    [Token(Token = "0x17001803")]
    public SpawnDelaysService.ERemoveDelayReason RemoveReason
    {
        [Token(Token = "0x6009C89")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C89 token=0x6009C89 RVA=unavailable"); }
        [Token(Token = "0x6009C8A")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C8A token=0x6009C8A RVA=unavailable"); }
    }

    [Token(Token = "0x6009C8B")]
    protected SpawnDelayModel(int count, BotCreationData creationData, Action<T> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C8B token=0x6009C8B RVA=unavailable");
    }

    [Token(Token = "0x6009C8C")]
    public void OnDelayFinished()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C8C token=0x6009C8C RVA=unavailable");
    }

    [Token(Token = "0x6009C8D")]
    public abstract string ZoneName();

    [Token(Token = "0x6009C8E")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C8E token=0x6009C8E RVA=unavailable");
    }
}
