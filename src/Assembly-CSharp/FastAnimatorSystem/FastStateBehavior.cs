// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013E7")]
public class FastStateBehavior
{
    [Token(Token = "0x4007929")]
    [FieldOffset(Offset = "0x10")]
    private AbstractState _abstractState;

    [Token(Token = "0x170012F5")]
    public AbstractState AbstractState
    {
        [Token(Token = "0x6008100")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06008100 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._abstractState;
        }
    }

    [Token(Token = "0x60080FF")]
    public static TFastAnimatorBehavior Create<TFastAnimatorBehavior>(AbstractState state)
        where TFastAnimatorBehavior : FastStateBehavior, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080FF token=0x60080FF RVA=unavailable");
    }

    [Token(Token = "0x6008101")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected FastStateBehavior()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008101 token=0x6008101 RVA=0x6C2000");
    }

    [Token(Token = "0x6008102")]
    [Address(RVA = "0x2331820", Offset = "0x2330220", VA = "0x182331820", Slot = "4")]
    public virtual FastStateBehavior Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008102 token=0x6008102 RVA=0x2331820");
    }

    [Token(Token = "0x6008103")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public virtual void Serialize(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008103 token=0x6008103 RVA=0x6C2000");
    }

    [Token(Token = "0x6008104")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public virtual void Deserialize(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008104 token=0x6008104 RVA=0x6C2000");
    }

    [Token(Token = "0x6008105")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void ResetCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008105 token=0x6008105 RVA=0x6C2000");
    }

    [Token(Token = "0x6008106")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public virtual void OnStateEnter(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008106 token=0x6008106 RVA=0x6C2000");
    }

    [Token(Token = "0x6008107")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public virtual void OnStateUpdate(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008107 token=0x6008107 RVA=0x6C2000");
    }

    [Token(Token = "0x6008108")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public virtual void OnStateExit(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008108 token=0x6008108 RVA=0x6C2000");
    }

    [Token(Token = "0x6008109")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public virtual void OnStateMove(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008109 token=0x6008109 RVA=0x6C2000");
    }
}
