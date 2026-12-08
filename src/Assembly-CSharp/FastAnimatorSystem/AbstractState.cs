// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013D8")]
public abstract class AbstractState : IDisposable
{
    [Token(Token = "0x40078F0")]
    [FieldOffset(Offset = "0x10")]
    public readonly int Hash;

    [Token(Token = "0x40078F1")]
    [FieldOffset(Offset = "0x18")]
    public readonly string Name;

    [Token(Token = "0x40078F2")]
    [FieldOffset(Offset = "0x20")]
    public float AnimatorSpeed;

    [Token(Token = "0x40078F3")]
    [FieldOffset(Offset = "0x28")]
    internal FastStateBehavior[] _behaviors;

    [Token(Token = "0x170012ED")]
    public int BehaviorsCount
    {
        [Token(Token = "0x600809F")]
        [Address(RVA = "0xA97BE0", Offset = "0xA965E0", VA = "0x180A97BE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600809F token=0x600809F RVA=0xA97BE0"); }
    }

    [Token(Token = "0x600809C")]
    [Address(RVA = "0x232D430", Offset = "0x232BE30", VA = "0x18232D430")]
    protected AbstractState(string name, int hash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600809C token=0x600809C RVA=0x232D430");
    }

    [Token(Token = "0x600809D")]
    [Address(RVA = "0x232D540", Offset = "0x232BF40", VA = "0x18232D540")]
    public FastStateBehavior GetBehavior(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600809D token=0x600809D RVA=0x232D540");
    }

    [Token(Token = "0x600809E")]
    public T GetBehavior<T>()
        where T : FastStateBehavior
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600809E token=0x600809E RVA=unavailable");
    }

    [Token(Token = "0x60080A0")]
    [Address(RVA = "0x232D570", Offset = "0x232BF70", VA = "0x18232D570", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080A0 token=0x60080A0 RVA=0x232D570");
    }

    [Token(Token = "0x60080A1")]
    [Address(RVA = "0x232D630", Offset = "0x232C030", VA = "0x18232D630", Slot = "5")]
    protected virtual void Dispose(bool disposing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080A1 token=0x60080A1 RVA=0x232D630");
    }

    [Token(Token = "0x60080A2")]
    [Address(RVA = "0x232D690", Offset = "0x232C090", VA = "0x18232D690", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080A2 token=0x60080A2 RVA=0x232D690");
    }

    [Token(Token = "0x60080A3")]
    [Address(RVA = "0x232D700", Offset = "0x232C100", VA = "0x18232D700", Slot = "1")]
    ~AbstractState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080A3 token=0x60080A3 RVA=0x232D700");
    }

    [Token(Token = "0x60080A4")]
    [Address(RVA = "0x232D760", Offset = "0x232C160", VA = "0x18232D760", Slot = "6")]
    public virtual void ResetCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080A4 token=0x60080A4 RVA=0x232D760");
    }
}
