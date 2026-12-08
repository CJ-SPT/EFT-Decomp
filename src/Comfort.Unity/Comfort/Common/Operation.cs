// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using Il2CppDummyDll;

namespace Comfort.Common;

[Token(Token = "0x20000D7")]
public class Operation : AbstractOperation
{
    [Token(Token = "0x40001E9")]
    [FieldOffset(Offset = "0x28")]
    private bool _E000;

    [Token(Token = "0x40001EA")]
    [FieldOffset(Offset = "0x30")]
    private string _E001;

    [Token(Token = "0x17000065")]
    public override bool Completed
    {
        [Token(Token = "0x6000404")]
        [Address(RVA = "0x27A4150", Offset = "0x27A2B50", VA = "0x1827A4150", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000404 token=0x6000404 RVA=0x27A4150"); }
    }

    [Token(Token = "0x17000066")]
    public override bool Succeed
    {
        [Token(Token = "0x6000405")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000405 token=0x6000405 RVA=0x90B210"); }
        [Token(Token = "0x6000406")]
        [Address(RVA = "0x27A4170", Offset = "0x27A2B70", VA = "0x1827A4170", Slot = "19")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000406 token=0x6000406 RVA=0x27A4170"); }
    }

    [Token(Token = "0x17000067")]
    public override bool Failed
    {
        [Token(Token = "0x6000407")]
        [Address(RVA = "0xA53B80", Offset = "0xA52580", VA = "0x180A53B80", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000407 token=0x6000407 RVA=0xA53B80"); }
    }

    [Token(Token = "0x17000068")]
    public override string Error
    {
        [Token(Token = "0x6000408")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000408 token=0x6000408 RVA=0x78C440"); }
        [Token(Token = "0x6000409")]
        [Address(RVA = "0x27A4220", Offset = "0x27A2C20", VA = "0x1827A4220", Slot = "22")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000409 token=0x6000409 RVA=0x27A4220"); }
    }

    [Token(Token = "0x6000402")]
    [Address(RVA = "0x27A4060", Offset = "0x27A2A60", VA = "0x1827A4060")]
    public static Operation SucceedOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000402 token=0x6000402 RVA=0x27A4060");
    }

    [Token(Token = "0x6000403")]
    [Address(RVA = "0x27A40B0", Offset = "0x27A2AB0", VA = "0x1827A40B0")]
    public static Operation FailedOperation(string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000403 token=0x6000403 RVA=0x27A40B0");
    }

    [Token(Token = "0x600040A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Operation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600040A token=0x600040A RVA=0x6C2000");
    }
}

[Token(Token = "0x20000D8")]
public class Operation<T> : AbstractOperation, IOperation<T>, IOperation, IEnumerator
{
    [Token(Token = "0x40001EB")]
    [FieldOffset(Offset = "0x0")]
    private Result<T> _E000;

    [Token(Token = "0x17000069")]
    public override bool Completed
    {
        [Token(Token = "0x600040F")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600040F token=0x600040F RVA=unavailable"); }
    }

    [Token(Token = "0x1700006A")]
    public override bool Succeed
    {
        [Token(Token = "0x6000410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000410 token=0x6000410 RVA=unavailable"); }
        [Token(Token = "0x6000411")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000411 token=0x6000411 RVA=unavailable");
        }
    }

    [Token(Token = "0x1700006B")]
    public override bool Failed
    {
        [Token(Token = "0x6000412")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000412 token=0x6000412 RVA=unavailable"); }
    }

    [Token(Token = "0x1700006C")]
    public T Result
    {
        [Token(Token = "0x6000413")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000413 token=0x6000413 RVA=unavailable"); }
        [Token(Token = "0x6000414")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000414 token=0x6000414 RVA=unavailable");
        }
    }

    [Token(Token = "0x1700006D")]
    public override string Error
    {
        [Token(Token = "0x6000415")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000415 token=0x6000415 RVA=unavailable"); }
        [Token(Token = "0x6000416")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000416 token=0x6000416 RVA=unavailable");
        }
    }

    [Token(Token = "0x600040B")]
    public Operation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600040B token=0x600040B RVA=unavailable");
    }

    [Token(Token = "0x600040C")]
    public Operation(T result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600040C token=0x600040C RVA=unavailable");
    }

    [Token(Token = "0x600040D")]
    public Operation(ref Result<T> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600040D token=0x600040D RVA=unavailable");
    }

    [Token(Token = "0x600040E")]
    public static implicit operator Result<T>(Operation<T> operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600040E token=0x600040E RVA=unavailable");
    }
}

[Token(Token = "0x20000D9")]
public class Operation<T0, T1> : AbstractOperation, IOperation<T0, T1>, IOperation, IEnumerator
{
    [Token(Token = "0x40001EC")]
    [FieldOffset(Offset = "0x0")]
    private Result<T0, T1> _E000;

    [Token(Token = "0x1700006E")]
    public override bool Completed
    {
        [Token(Token = "0x600041B")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600041B token=0x600041B RVA=unavailable"); }
    }

    [Token(Token = "0x1700006F")]
    public override bool Succeed
    {
        [Token(Token = "0x600041C")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600041C token=0x600041C RVA=unavailable"); }
        [Token(Token = "0x600041D")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600041D token=0x600041D RVA=unavailable");
        }
    }

    [Token(Token = "0x17000070")]
    public override bool Failed
    {
        [Token(Token = "0x600041E")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600041E token=0x600041E RVA=unavailable"); }
    }

    [Token(Token = "0x17000071")]
    public Result<T0, T1> Result
    {
        [Token(Token = "0x600041F")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600041F token=0x600041F RVA=unavailable"); }
        [Token(Token = "0x6000420")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000420 token=0x6000420 RVA=unavailable");
        }
    }

    [Token(Token = "0x17000072")]
    public override string Error
    {
        [Token(Token = "0x6000421")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000421 token=0x6000421 RVA=unavailable"); }
        [Token(Token = "0x6000422")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000422 token=0x6000422 RVA=unavailable");
        }
    }

    [Token(Token = "0x6000417")]
    public Operation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000417 token=0x6000417 RVA=unavailable");
    }

    [Token(Token = "0x6000418")]
    public Operation(T0 result0, T1 result1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000418 token=0x6000418 RVA=unavailable");
    }

    [Token(Token = "0x6000419")]
    public Operation(ref Result<T0, T1> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000419 token=0x6000419 RVA=unavailable");
    }

    [Token(Token = "0x600041A")]
    public static implicit operator Result<T0, T1>(Operation<T0, T1> operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600041A token=0x600041A RVA=unavailable");
    }
}

[Token(Token = "0x20000DA")]
public class Operation<T0, T1, T2> : AbstractOperation, IOperation<T0, T1, T2>, IOperation, IEnumerator
{
    [Token(Token = "0x40001ED")]
    [FieldOffset(Offset = "0x0")]
    private Result<T0, T1, T2> _E000;

    [Token(Token = "0x17000073")]
    public override bool Completed
    {
        [Token(Token = "0x6000427")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000427 token=0x6000427 RVA=unavailable"); }
    }

    [Token(Token = "0x17000074")]
    public override bool Succeed
    {
        [Token(Token = "0x6000428")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000428 token=0x6000428 RVA=unavailable"); }
        [Token(Token = "0x6000429")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000429 token=0x6000429 RVA=unavailable");
        }
    }

    [Token(Token = "0x17000075")]
    public override bool Failed
    {
        [Token(Token = "0x600042A")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600042A token=0x600042A RVA=unavailable"); }
    }

    [Token(Token = "0x17000076")]
    public Result<T0, T1, T2> Result
    {
        [Token(Token = "0x600042B")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600042B token=0x600042B RVA=unavailable"); }
        [Token(Token = "0x600042C")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600042C token=0x600042C RVA=unavailable");
        }
    }

    [Token(Token = "0x17000077")]
    public override string Error
    {
        [Token(Token = "0x600042D")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600042D token=0x600042D RVA=unavailable"); }
        [Token(Token = "0x600042E")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600042E token=0x600042E RVA=unavailable");
        }
    }

    [Token(Token = "0x6000423")]
    public Operation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000423 token=0x6000423 RVA=unavailable");
    }

    [Token(Token = "0x6000424")]
    public Operation(T0 value0, T1 value1, T2 value2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000424 token=0x6000424 RVA=unavailable");
    }

    [Token(Token = "0x6000425")]
    public Operation(ref Result<T0, T1, T2> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000425 token=0x6000425 RVA=unavailable");
    }

    [Token(Token = "0x6000426")]
    public static implicit operator Result<T0, T1, T2>(Operation<T0, T1, T2> operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000426 token=0x6000426 RVA=unavailable");
    }
}

[Token(Token = "0x20000DB")]
public class Operation<T0, T1, T2, T3> : AbstractOperation, IOperation<T0, T1, T2, T3>, IOperation, IEnumerator
{
    [Token(Token = "0x40001EE")]
    [FieldOffset(Offset = "0x0")]
    private Result<T0, T1, T2, T3> _E000;

    [Token(Token = "0x17000078")]
    public override bool Completed
    {
        [Token(Token = "0x6000433")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000433 token=0x6000433 RVA=unavailable"); }
    }

    [Token(Token = "0x17000079")]
    public override bool Succeed
    {
        [Token(Token = "0x6000434")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000434 token=0x6000434 RVA=unavailable"); }
        [Token(Token = "0x6000435")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000435 token=0x6000435 RVA=unavailable");
        }
    }

    [Token(Token = "0x1700007A")]
    public override bool Failed
    {
        [Token(Token = "0x6000436")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000436 token=0x6000436 RVA=unavailable"); }
    }

    [Token(Token = "0x1700007B")]
    public Result<T0, T1, T2, T3> Result
    {
        [Token(Token = "0x6000437")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000437 token=0x6000437 RVA=unavailable"); }
        [Token(Token = "0x6000438")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000438 token=0x6000438 RVA=unavailable");
        }
    }

    [Token(Token = "0x1700007C")]
    public override string Error
    {
        [Token(Token = "0x6000439")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000439 token=0x6000439 RVA=unavailable"); }
        [Token(Token = "0x600043A")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600043A token=0x600043A RVA=unavailable");
        }
    }

    [Token(Token = "0x600042F")]
    public Operation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600042F token=0x600042F RVA=unavailable");
    }

    [Token(Token = "0x6000430")]
    public Operation(T0 value0, T1 value1, T2 value2, T3 value3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000430 token=0x6000430 RVA=unavailable");
    }

    [Token(Token = "0x6000431")]
    public Operation(ref Result<T0, T1, T2, T3> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000431 token=0x6000431 RVA=unavailable");
    }

    [Token(Token = "0x6000432")]
    public static implicit operator Result<T0, T1, T2, T3>(Operation<T0, T1, T2, T3> operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000432 token=0x6000432 RVA=unavailable");
    }
}

[Token(Token = "0x20000DC")]
public class Operation<T0, T1, T2, T3, T4> : AbstractOperation, IOperation<T0, T1, T2, T3, T4>, IOperation, IEnumerator
{
    [Token(Token = "0x40001EF")]
    [FieldOffset(Offset = "0x0")]
    private Result<T0, T1, T2, T3, T4> _E000;

    [Token(Token = "0x1700007D")]
    public override bool Completed
    {
        [Token(Token = "0x600043F")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600043F token=0x600043F RVA=unavailable"); }
    }

    [Token(Token = "0x1700007E")]
    public override bool Succeed
    {
        [Token(Token = "0x6000440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000440 token=0x6000440 RVA=unavailable"); }
        [Token(Token = "0x6000441")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000441 token=0x6000441 RVA=unavailable");
        }
    }

    [Token(Token = "0x1700007F")]
    public override bool Failed
    {
        [Token(Token = "0x6000442")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000442 token=0x6000442 RVA=unavailable"); }
    }

    [Token(Token = "0x17000080")]
    public Result<T0, T1, T2, T3, T4> Result
    {
        [Token(Token = "0x6000443")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000443 token=0x6000443 RVA=unavailable"); }
        [Token(Token = "0x6000444")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000444 token=0x6000444 RVA=unavailable");
        }
    }

    [Token(Token = "0x17000081")]
    public override string Error
    {
        [Token(Token = "0x6000445")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000445 token=0x6000445 RVA=unavailable"); }
        [Token(Token = "0x6000446")]
        protected set
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000446 token=0x6000446 RVA=unavailable");
        }
    }

    [Token(Token = "0x600043B")]
    public Operation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600043B token=0x600043B RVA=unavailable");
    }

    [Token(Token = "0x600043C")]
    public Operation(T0 value0, T1 value1, T2 value2, T3 value3, T4 value4)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600043C token=0x600043C RVA=unavailable");
    }

    [Token(Token = "0x600043D")]
    public Operation(ref Result<T0, T1, T2, T3, T4> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600043D token=0x600043D RVA=unavailable");
    }

    [Token(Token = "0x600043E")]
    public static implicit operator Result<T0, T1, T2, T3, T4>(Operation<T0, T1, T2, T3, T4> operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600043E token=0x600043E RVA=unavailable");
    }
}
