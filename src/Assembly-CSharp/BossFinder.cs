// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20002DB")]
public class BossFinder<T> : BotData
    where T : ABossLogic
{
    [Token(Token = "0x4000EC7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private Action _callbackOnFind;

    [Token(Token = "0x4000EC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private BotsGroup _group;

    [Token(Token = "0x4000EC9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private T BossLogic__BackingField;

    [Token(Token = "0x17000430")]
    public T BossLogic
    {
        [Token(Token = "0x6001132")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001132 token=0x6001132 RVA=unavailable"); }
        [Token(Token = "0x6001133")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001133 token=0x6001133 RVA=unavailable"); }
    }

    [Token(Token = "0x6001134")]
    public BossFinder(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001134 token=0x6001134 RVA=unavailable");
    }

    [Token(Token = "0x6001135")]
    public void FindBoss([Optional] Action callbackOnFind)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001135 token=0x6001135 RVA=unavailable");
    }

    [Token(Token = "0x6001136")]
    public bool HaveLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001136 token=0x6001136 RVA=unavailable");
    }

    [Token(Token = "0x6001137")]
    private void OnBossFinded(IBossToFollow bossToFollow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001137 token=0x6001137 RVA=unavailable");
    }

    [Token(Token = "0x6001138")]
    private void SubFindBoss(IBossToFollow bossToFollow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001138 token=0x6001138 RVA=unavailable");
    }

    [Token(Token = "0x6001139")]
    private void OnBossSetted(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001139 token=0x6001139 RVA=unavailable");
    }

    [Token(Token = "0x600113A")]
    private void OnBossChange(ABossLogic obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600113A token=0x600113A RVA=unavailable");
    }

    [Token(Token = "0x600113B")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600113B token=0x600113B RVA=unavailable");
    }
}
