// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x2004217")]
public class ConditionProgressChecker : IDisposable
{
    [Token(Token = "0x40155EB")]
    [FieldOffset(Offset = "0x10")]
    public readonly Condition Condition;

    [Token(Token = "0x40155EC")]
    [FieldOffset(Offset = "0x18")]
    private Func<ConditionProgressChecker, double> _currentValueGetter;

    [Token(Token = "0x40155ED")]
    [FieldOffset(Offset = "0x20")]
    private bool _currentTestResult;

    [Token(Token = "0x40155EE")]
    [FieldOffset(Offset = "0x28")]
    private double? _currentValue;

    [Token(Token = "0x40155EF")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<ConditionProgressChecker> m_OnDisconnect;

    [Token(Token = "0x40155F0")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<ConditionProgressChecker> m_OnConditionChanged;

    [Token(Token = "0x40155F1")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<ConditionProgressChecker> m_OnReset;

    [Token(Token = "0x17003EA8")]
    public double CurrentValue
    {
        [Token(Token = "0x60191DB")]
        [Address(RVA = "0x19E4780", Offset = "0x19E3180", VA = "0x1819E4780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191DB token=0x60191DB RVA=0x19E4780"); }
    }

    [Token(Token = "0x17003EA9")]
    private double GetCurrentValue
    {
        [Token(Token = "0x60191DC")]
        [Address(RVA = "0x19E47E0", Offset = "0x19E31E0", VA = "0x1819E47E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191DC token=0x60191DC RVA=0x19E47E0"); }
    }

    [Token(Token = "0x1400051A")]
    public event Action<ConditionProgressChecker> OnDisconnect
    {
        [Token(Token = "0x60191D0")]
        [Address(RVA = "0x19E3FC0", Offset = "0x19E29C0", VA = "0x1819E3FC0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191D0 token=0x60191D0 RVA=0x19E3FC0"); }
        [Token(Token = "0x60191D1")]
        [Address(RVA = "0x19E40D0", Offset = "0x19E2AD0", VA = "0x1819E40D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191D1 token=0x60191D1 RVA=0x19E40D0"); }
    }

    [Token(Token = "0x1400051B")]
    public event Action<ConditionProgressChecker> OnConditionChanged
    {
        [Token(Token = "0x60191D2")]
        [Address(RVA = "0x19E41E0", Offset = "0x19E2BE0", VA = "0x1819E41E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191D2 token=0x60191D2 RVA=0x19E41E0"); }
        [Token(Token = "0x60191D3")]
        [Address(RVA = "0x19E42F0", Offset = "0x19E2CF0", VA = "0x1819E42F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191D3 token=0x60191D3 RVA=0x19E42F0"); }
    }

    [Token(Token = "0x1400051C")]
    public event Action<ConditionProgressChecker> OnReset
    {
        [Token(Token = "0x60191D4")]
        [Address(RVA = "0x19E4400", Offset = "0x19E2E00", VA = "0x1819E4400")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191D4 token=0x60191D4 RVA=0x19E4400"); }
        [Token(Token = "0x60191D5")]
        [Address(RVA = "0x19E4510", Offset = "0x19E2F10", VA = "0x1819E4510")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191D5 token=0x60191D5 RVA=0x19E4510"); }
    }

    [Token(Token = "0x60191D6")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public ConditionProgressChecker(Condition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191D6 token=0x60191D6 RVA=0x700780");
    }

    [Token(Token = "0x60191D7")]
    [Address(RVA = "0x19E4620", Offset = "0x19E3020", VA = "0x1819E4620", Slot = "5")]
    public virtual bool Test(object testValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191D7 token=0x60191D7 RVA=0x19E4620");
    }

    [Token(Token = "0x60191D8")]
    [Address(RVA = "0x19E4690", Offset = "0x19E3090", VA = "0x1819E4690")]
    protected bool Test(double testValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191D8 token=0x60191D8 RVA=0x19E4690");
    }

    [Token(Token = "0x60191D9")]
    [Address(RVA = "0x19E4760", Offset = "0x19E3160", VA = "0x1819E4760")]
    public void CallConditionChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191D9 token=0x60191D9 RVA=0x19E4760");
    }

    [Token(Token = "0x60191DA")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    public void SetCurrentValueGetter(Func<ConditionProgressChecker, double> getter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191DA token=0x60191DA RVA=0x759C30");
    }

    [Token(Token = "0x60191DD")]
    [Address(RVA = "0x19E4870", Offset = "0x19E3270", VA = "0x1819E4870")]
    public void Disconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191DD token=0x60191DD RVA=0x19E4870");
    }

    [Token(Token = "0x60191DE")]
    [Address(RVA = "0x19E49B0", Offset = "0x19E33B0", VA = "0x1819E49B0")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191DE token=0x60191DE RVA=0x19E49B0");
    }

    [Token(Token = "0x60191DF")]
    [Address(RVA = "0x19E49D0", Offset = "0x19E33D0", VA = "0x1819E49D0")]
    public bool Test()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191DF token=0x60191DF RVA=0x19E49D0");
    }

    [Token(Token = "0x60191E0")]
    [Address(RVA = "0x19E4A00", Offset = "0x19E3400", VA = "0x1819E4A00")]
    public bool IsCompleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191E0 token=0x60191E0 RVA=0x19E4A00");
    }

    [Token(Token = "0x60191E1")]
    [Address(RVA = "0x8BBBD0", Offset = "0x8BA5D0", VA = "0x1808BBBD0")]
    public bool HasGetter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191E1 token=0x60191E1 RVA=0x8BBBD0");
    }

    [Token(Token = "0x60191E2")]
    [Address(RVA = "0x19E4A70", Offset = "0x19E3470", VA = "0x1819E4A70", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191E2 token=0x60191E2 RVA=0x19E4A70");
    }

    [Token(Token = "0x60191E3")]
    [Address(RVA = "0x19E4E00", Offset = "0x19E3800", VA = "0x1819E4E00", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060191E3 token=0x60191E3 RVA=0x19E4E00");
    }
}
