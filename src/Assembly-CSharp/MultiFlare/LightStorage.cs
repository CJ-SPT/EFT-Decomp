// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine.Jobs;

namespace MultiFlare;

[Token(Token = "0x2000F55")]
public class LightStorage : ILightStorage
{
    [Serializable]
    [Token(Token = "0x2000F56")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4005F74")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4005F75")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<FlareLight, int>, (FlareLight, int)> _003C_003E9__20_0;

        [Token(Token = "0x60067AE")]
        [Address(RVA = "0x20DCBE0", Offset = "0x20DB5E0", VA = "0x1820DCBE0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067AE token=0x60067AE RVA=0x20DCBE0");
        }

        [Token(Token = "0x60067AF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067AF token=0x60067AF RVA=0x6C2000");
        }

        [Token(Token = "0x60067B0")]
        [Address(RVA = "0x20DCC80", Offset = "0x20DB680", VA = "0x1820DCC80")]
        internal (FlareLight, int) _003CGetAll_003Eb__20_0(KeyValuePair<FlareLight, int> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067B0 token=0x60067B0 RVA=0x20DCC80");
        }
    }

    [Token(Token = "0x4005F6B")]
    private const int InterLoopBatchCount = 100;

    [Token(Token = "0x4005F6C")]
    private const int InitialLightCapacity = 1000;

    [Token(Token = "0x4005F6D")]
    [FieldOffset(Offset = "0x0")]
    private static FlareLightData _empty;

    [Token(Token = "0x4005F6E")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<FlareLight, int> _indexMap;

    [Token(Token = "0x4005F6F")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<int, FlareLight> _indexMapReversed;

    [Token(Token = "0x4005F70")]
    [FieldOffset(Offset = "0x20")]
    private NativeList<FlareLightData> _lights;

    [Token(Token = "0x4005F71")]
    [FieldOffset(Offset = "0x28")]
    private NativeArray<FlareLightData> _intermediateJobData;

    [Token(Token = "0x4005F72")]
    [FieldOffset(Offset = "0x38")]
    private TransformAccessArray _transforms;

    [Token(Token = "0x4005F73")]
    [FieldOffset(Offset = "0x40")]
    private int _counter;

    [Token(Token = "0x1700100A")]
    public int Count
    {
        [Token(Token = "0x600679F")]
        [Address(RVA = "0x20DB8D0", Offset = "0x20DA2D0", VA = "0x1820DB8D0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600679F token=0x600679F RVA=0x20DB8D0"); }
    }

    [Token(Token = "0x1700100B")]
    public int Capacity
    {
        [Token(Token = "0x60067A0")]
        [Address(RVA = "0x20DB920", Offset = "0x20DA320", VA = "0x1820DB920", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067A0 token=0x60067A0 RVA=0x20DB920"); }
    }

    [Token(Token = "0x60067A1")]
    [Address(RVA = "0x20DB970", Offset = "0x20DA370", VA = "0x1820DB970")]
    public LightStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067A1 token=0x60067A1 RVA=0x20DB970");
    }

    [Token(Token = "0x60067A2")]
    [Address(RVA = "0x20DBCF0", Offset = "0x20DA6F0", VA = "0x1820DBCF0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067A2 token=0x60067A2 RVA=0x20DBCF0");
    }

    [Token(Token = "0x60067A3")]
    [Address(RVA = "0x20DBD80", Offset = "0x20DA780", VA = "0x1820DBD80")]
    public NativeArray<FlareLightData>.ReadOnly GetJobData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067A3 token=0x60067A3 RVA=0x20DBD80");
    }

    [Token(Token = "0x60067A4")]
    [Address(RVA = "0x20DBE10", Offset = "0x20DA810", VA = "0x1820DBE10")]
    public void DisposeIntermediateData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067A4 token=0x60067A4 RVA=0x20DBE10");
    }

    [Token(Token = "0x60067A5")]
    [Address(RVA = "0x20DBE70", Offset = "0x20DA870", VA = "0x1820DBE70")]
    public JobHandle UpdatePositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067A5 token=0x60067A5 RVA=0x20DBE70");
    }

    [Token(Token = "0x60067A6")]
    [Address(RVA = "0x20DC0F0", Offset = "0x20DAAF0", VA = "0x1820DC0F0")]
    public int Add(FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067A6 token=0x60067A6 RVA=0x20DC0F0");
    }

    [Token(Token = "0x60067A7")]
    [Address(RVA = "0x20DC2A0", Offset = "0x20DACA0", VA = "0x1820DC2A0")]
    public void Remove(FlareLight flareLight, out int removedIndex, out int replacedIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067A7 token=0x60067A7 RVA=0x20DC2A0");
    }

    [Token(Token = "0x60067A8")]
    [Address(RVA = "0x20DC3E0", Offset = "0x20DADE0", VA = "0x1820DC3E0")]
    public IEnumerable<(FlareLight, int)> GetAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067A8 token=0x60067A8 RVA=0x20DC3E0");
    }

    [Token(Token = "0x60067A9")]
    [Address(RVA = "0x20DC5C0", Offset = "0x20DAFC0", VA = "0x1820DC5C0")]
    public ref FlareLightData Get(FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067A9 token=0x60067A9 RVA=0x20DC5C0");
    }

    [Token(Token = "0x60067AA")]
    [Address(RVA = "0x20DC7D0", Offset = "0x20DB1D0", VA = "0x1820DC7D0", Slot = "6")]
    public bool Contains(FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067AA token=0x60067AA RVA=0x20DC7D0");
    }

    [Token(Token = "0x60067AB")]
    [Address(RVA = "0x20DC850", Offset = "0x20DB250", VA = "0x1820DC850")]
    private int AddIndex(FlareLight value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067AB token=0x60067AB RVA=0x20DC850");
    }

    [Token(Token = "0x60067AC")]
    [Address(RVA = "0x20DC920", Offset = "0x20DB320", VA = "0x1820DC920")]
    private void RemoveIndex(int index, out int replacedIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067AC token=0x60067AC RVA=0x20DC920");
    }

    [Token(Token = "0x60067AD")]
    [Address(RVA = "0x20DCAE0", Offset = "0x20DB4E0", VA = "0x1820DCAE0")]
    private static void LogWarning(string lightName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060067AD token=0x60067AD RVA=0x20DCAE0");
    }
}
