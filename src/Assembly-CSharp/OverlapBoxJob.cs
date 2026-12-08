// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;

[Token(Token = "0x20008B3")]
public struct OverlapBoxJob : IJobParallelFor
{
    [Token(Token = "0x20008B4")]
    public sealed class OverlapBoxJobParameters
    {
        [Token(Token = "0x400328D")]
        [FieldOffset(Offset = "0x10")]
        public int Count;

        [Token(Token = "0x400328E")]
        [FieldOffset(Offset = "0x18")]
        public BoxOverlapCommand[] Commands;

        [Token(Token = "0x400328F")]
        [FieldOffset(Offset = "0x20")]
        public OBBTrigger[] Triggers;

        [Token(Token = "0x4003290")]
        [FieldOffset(Offset = "0x28")]
        public int[] Result;

        [Token(Token = "0x6003D4D")]
        [Address(RVA = "0x1CFA850", Offset = "0x1CF9250", VA = "0x181CFA850")]
        public OverlapBoxJobParameters()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D4D token=0x6003D4D RVA=0x1CFA850");
        }
    }

    [Token(Token = "0x400328B")]
    [FieldOffset(Offset = "0x0")]
    public static readonly OverlapBoxJobParameters[] JobParams;

    [Token(Token = "0x400328C")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public int Index;

    [Token(Token = "0x6003D49")]
    [Address(RVA = "0x1CFA200", Offset = "0x1CF8C00", VA = "0x181CFA200")]
    public int GetExecutionLength()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D49 token=0x6003D49 RVA=0x1CFA200");
    }

    [Token(Token = "0x6003D4A")]
    [Address(RVA = "0x1CFA280", Offset = "0x1CF8C80", VA = "0x181CFA280", Slot = "4")]
    public void Execute(int executeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D4A token=0x6003D4A RVA=0x1CFA280");
    }

    [Token(Token = "0x6003D4B")]
    [Address(RVA = "0x1CFA310", Offset = "0x1CF8D10", VA = "0x181CFA310")]
    private void Process(OverlapBoxJobParameters pars, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D4B token=0x6003D4B RVA=0x1CFA310");
    }

    [Token(Token = "0x6003D4C")]
    [Address(RVA = "0x1CFA790", Offset = "0x1CF9190", VA = "0x181CFA790")]
    static OverlapBoxJob()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003D4C token=0x6003D4C RVA=0x1CFA790");
    }
}
