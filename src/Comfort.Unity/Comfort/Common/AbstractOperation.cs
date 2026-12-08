// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Comfort.Common;

[Token(Token = "0x20000D6")]
public abstract class AbstractOperation : IOperation, IEnumerator
{
    [Token(Token = "0x40001E6")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action m__E000;

    [Token(Token = "0x40001E7")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action m__E001;

    [Token(Token = "0x40001E8")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m__E002;

    [Token(Token = "0x17000060")]
    public abstract bool Completed
    {
        [Token(Token = "0x60003E9")]
        get;
    }

    [Token(Token = "0x17000061")]
    public abstract bool Succeed
    {
        [Token(Token = "0x60003EA")]
        get;
        [Token(Token = "0x60003EB")]
        protected set;
    }

    [Token(Token = "0x17000062")]
    public abstract bool Failed
    {
        [Token(Token = "0x60003EC")]
        get;
    }

    [Token(Token = "0x17000063")]
    public abstract string Error
    {
        [Token(Token = "0x60003ED")]
        get;
        [Token(Token = "0x60003EE")]
        protected set;
    }

    [Token(Token = "0x17000064")]
    private object System_002ECollections_002EIEnumerator_002ECurrent
    {
        [Token(Token = "0x60003EF")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003EF token=0x60003EF RVA=0x6C36F0"); }
    }

    [Token(Token = "0x14000013")]
    private event Action _E000
    {
        [Token(Token = "0x60003F2")]
        [Address(RVA = "0x27A3400", Offset = "0x27A1E00", VA = "0x1827A3400")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F2 token=0x60003F2 RVA=0x27A3400"); }
        [Token(Token = "0x60003F3")]
        [Address(RVA = "0x27A35D0", Offset = "0x27A1FD0", VA = "0x1827A35D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F3 token=0x60003F3 RVA=0x27A35D0"); }
    }

    [Token(Token = "0x14000014")]
    private event Action _E001
    {
        [Token(Token = "0x60003F4")]
        [Address(RVA = "0x27A3790", Offset = "0x27A2190", VA = "0x1827A3790")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F4 token=0x60003F4 RVA=0x27A3790"); }
        [Token(Token = "0x60003F5")]
        [Address(RVA = "0x27A3960", Offset = "0x27A2360", VA = "0x1827A3960")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F5 token=0x60003F5 RVA=0x27A3960"); }
    }

    [Token(Token = "0x14000015")]
    private event Action _E002
    {
        [Token(Token = "0x60003F6")]
        [Address(RVA = "0x27A3B20", Offset = "0x27A2520", VA = "0x1827A3B20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F6 token=0x60003F6 RVA=0x27A3B20"); }
        [Token(Token = "0x60003F7")]
        [Address(RVA = "0x27A3CF0", Offset = "0x27A26F0", VA = "0x1827A3CF0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F7 token=0x60003F7 RVA=0x27A3CF0"); }
    }

    [Token(Token = "0x14000016")]
    public event Action CompletedEvent
    {
        [Token(Token = "0x60003F8")]
        [Address(RVA = "0x27A3EB0", Offset = "0x27A28B0", VA = "0x1827A3EB0", Slot = "8")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F8 token=0x60003F8 RVA=0x27A3EB0"); }
        [Token(Token = "0x60003F9")]
        [Address(RVA = "0x27A3F10", Offset = "0x27A2910", VA = "0x1827A3F10", Slot = "9")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F9 token=0x60003F9 RVA=0x27A3F10"); }
    }

    [Token(Token = "0x14000017")]
    public event Action SucceedEvent
    {
        [Token(Token = "0x60003FA")]
        [Address(RVA = "0x27A3F20", Offset = "0x27A2920", VA = "0x1827A3F20", Slot = "10")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FA token=0x60003FA RVA=0x27A3F20"); }
        [Token(Token = "0x60003FB")]
        [Address(RVA = "0x27A3F80", Offset = "0x27A2980", VA = "0x1827A3F80", Slot = "11")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FB token=0x60003FB RVA=0x27A3F80"); }
    }

    [Token(Token = "0x14000018")]
    public event Action FailedEvent
    {
        [Token(Token = "0x60003FC")]
        [Address(RVA = "0x27A3F90", Offset = "0x27A2990", VA = "0x1827A3F90", Slot = "12")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FC token=0x60003FC RVA=0x27A3F90"); }
        [Token(Token = "0x60003FD")]
        [Address(RVA = "0x27A3FF0", Offset = "0x27A29F0", VA = "0x1827A3FF0", Slot = "13")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FD token=0x60003FD RVA=0x27A3FF0"); }
    }

    [Token(Token = "0x60003F0")]
    [Address(RVA = "0x27A33D0", Offset = "0x27A1DD0", VA = "0x1827A33D0", Slot = "14")]
    private bool System_002ECollections_002EIEnumerator_002EMoveNext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F0 token=0x60003F0 RVA=0x27A33D0");
    }

    [Token(Token = "0x60003F1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    private void System_002ECollections_002EIEnumerator_002EReset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003F1 token=0x60003F1 RVA=0x6C2000");
    }

    [Token(Token = "0x60003FE")]
    [Address(RVA = "0x27A4000", Offset = "0x27A2A00", VA = "0x1827A4000")]
    protected void RaiseCompletedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FE token=0x60003FE RVA=0x27A4000");
    }

    [Token(Token = "0x60003FF")]
    [Address(RVA = "0x27A4020", Offset = "0x27A2A20", VA = "0x1827A4020")]
    protected void RaiseSucceedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003FF token=0x60003FF RVA=0x27A4020");
    }

    [Token(Token = "0x6000400")]
    [Address(RVA = "0x27A4040", Offset = "0x27A2A40", VA = "0x1827A4040")]
    protected void RaiseFailedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000400 token=0x6000400 RVA=0x27A4040");
    }

    [Token(Token = "0x6000401")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected AbstractOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000401 token=0x6000401 RVA=0x6C2000");
    }
}
