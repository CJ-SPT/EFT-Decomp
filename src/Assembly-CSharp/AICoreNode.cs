// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x2000109")]
public abstract class AICoreNode<T> : AICoreNode
    where T : CoreActionResultParams
{
    [Token(Token = "0x60006C4")]
    protected AICoreNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C4 token=0x60006C4 RVA=unavailable");
    }

    [Token(Token = "0x60006C5")]
    public virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C5 token=0x60006C5 RVA=unavailable");
    }

    [Token(Token = "0x60006C6")]
    public abstract void UpdateNodeByBrain(T data);

    [Token(Token = "0x60006C7")]
    public override void UpdateNodeByMain(CoreActionResultParams lastResultData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C7 token=0x60006C7 RVA=unavailable");
    }
}

[Token(Token = "0x200010A")]
public abstract class AICoreNode
{
    [Token(Token = "0x60006C8")]
    public abstract void UpdateNodeByMain(CoreActionResultParams lastResultData);

    [Token(Token = "0x60006C9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C9 token=0x60006C9 RVA=0x6C2000");
    }

    [Token(Token = "0x60006CA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected AICoreNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006CA token=0x60006CA RVA=0x6C2000");
    }
}
