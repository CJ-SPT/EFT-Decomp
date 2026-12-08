// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.FlaresStructure.Data;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine.Jobs;

namespace RenderStackStructure.FlaresStructure;

[Token(Token = "0x2000295")]
public class LightStorage : ILightStorage
{
    [Serializable]
    [Token(Token = "0x2000296")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400116C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400116D")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<FlareLight, int>, (FlareLight, int)> _003C_003E9__20_0;

        [Token(Token = "0x600117E")]
        [Address(RVA = "0x4B65950", Offset = "0x4B64350", VA = "0x184B65950")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600117E token=0x600117E RVA=0x4B65950");
        }

        [Token(Token = "0x600117F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600117F token=0x600117F RVA=0x6C2000");
        }

        [Token(Token = "0x6001180")]
        [Address(RVA = "0x4B659F0", Offset = "0x4B643F0", VA = "0x184B659F0")]
        internal (FlareLight, int) _003CGetAll_003Eb__20_0(KeyValuePair<FlareLight, int> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001180 token=0x6001180 RVA=0x4B659F0");
        }
    }

    [Token(Token = "0x4001163")]
    private const int InterLoopBatchCount = 100;

    [Token(Token = "0x4001164")]
    private const int InitialLightCapacity = 1000;

    [Token(Token = "0x4001165")]
    [FieldOffset(Offset = "0x0")]
    private static FlareLightData _empty;

    [Token(Token = "0x4001166")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<FlareLight, int> _indexMap;

    [Token(Token = "0x4001167")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<int, FlareLight> _indexMapReversed;

    [Token(Token = "0x4001168")]
    [FieldOffset(Offset = "0x20")]
    private NativeList<FlareLightData> _lights;

    [Token(Token = "0x4001169")]
    [FieldOffset(Offset = "0x28")]
    private NativeArray<FlareLightData> _intermediateJobData;

    [Token(Token = "0x400116A")]
    [FieldOffset(Offset = "0x38")]
    private TransformAccessArray _transforms;

    [Token(Token = "0x400116B")]
    [FieldOffset(Offset = "0x40")]
    private int _counter;

    [Token(Token = "0x170006EE")]
    public int Count
    {
        [Token(Token = "0x600116F")]
        [Address(RVA = "0x4B645D0", Offset = "0x4B62FD0", VA = "0x184B645D0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600116F token=0x600116F RVA=0x4B645D0"); }
    }

    [Token(Token = "0x170006EF")]
    public int Capacity
    {
        [Token(Token = "0x6001170")]
        [Address(RVA = "0x4B64620", Offset = "0x4B63020", VA = "0x184B64620", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001170 token=0x6001170 RVA=0x4B64620"); }
    }

    [Token(Token = "0x6001171")]
    [Address(RVA = "0x4B64670", Offset = "0x4B63070", VA = "0x184B64670")]
    public LightStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001171 token=0x6001171 RVA=0x4B64670");
    }

    [Token(Token = "0x6001172")]
    [Address(RVA = "0x4B649F0", Offset = "0x4B633F0", VA = "0x184B649F0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001172 token=0x6001172 RVA=0x4B649F0");
    }

    [Token(Token = "0x6001173")]
    [Address(RVA = "0x4B64AF0", Offset = "0x4B634F0", VA = "0x184B64AF0")]
    public NativeArray<FlareLightData>.ReadOnly GetJobData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001173 token=0x6001173 RVA=0x4B64AF0");
    }

    [Token(Token = "0x6001174")]
    [Address(RVA = "0x4B64B80", Offset = "0x4B63580", VA = "0x184B64B80")]
    public void DisposeIntermediateData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001174 token=0x6001174 RVA=0x4B64B80");
    }

    [Token(Token = "0x6001175")]
    [Address(RVA = "0x4B64BE0", Offset = "0x4B635E0", VA = "0x184B64BE0")]
    public JobHandle UpdatePositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001175 token=0x6001175 RVA=0x4B64BE0");
    }

    [Token(Token = "0x6001176")]
    [Address(RVA = "0x4B64E60", Offset = "0x4B63860", VA = "0x184B64E60")]
    public int Add(FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001176 token=0x6001176 RVA=0x4B64E60");
    }

    [Token(Token = "0x6001177")]
    [Address(RVA = "0x4B65010", Offset = "0x4B63A10", VA = "0x184B65010")]
    public void Remove(FlareLight flareLight, out int removedIndex, out int replacedIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001177 token=0x6001177 RVA=0x4B65010");
    }

    [Token(Token = "0x6001178")]
    [Address(RVA = "0x4B65150", Offset = "0x4B63B50", VA = "0x184B65150")]
    public IEnumerable<(FlareLight, int)> GetAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001178 token=0x6001178 RVA=0x4B65150");
    }

    [Token(Token = "0x6001179")]
    [Address(RVA = "0x4B65330", Offset = "0x4B63D30", VA = "0x184B65330")]
    public ref FlareLightData Get(FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001179 token=0x6001179 RVA=0x4B65330");
    }

    [Token(Token = "0x600117A")]
    [Address(RVA = "0x4B65540", Offset = "0x4B63F40", VA = "0x184B65540", Slot = "6")]
    public bool Contains(FlareLight flareLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600117A token=0x600117A RVA=0x4B65540");
    }

    [Token(Token = "0x600117B")]
    [Address(RVA = "0x4B655C0", Offset = "0x4B63FC0", VA = "0x184B655C0")]
    private int AddIndex(FlareLight value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600117B token=0x600117B RVA=0x4B655C0");
    }

    [Token(Token = "0x600117C")]
    [Address(RVA = "0x4B65690", Offset = "0x4B64090", VA = "0x184B65690")]
    private void RemoveIndex(int index, out int replacedIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600117C token=0x600117C RVA=0x4B65690");
    }

    [Token(Token = "0x600117D")]
    [Address(RVA = "0x4B65850", Offset = "0x4B64250", VA = "0x184B65850")]
    private static void LogWarning(string lightName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600117D token=0x600117D RVA=0x4B65850");
    }
}
