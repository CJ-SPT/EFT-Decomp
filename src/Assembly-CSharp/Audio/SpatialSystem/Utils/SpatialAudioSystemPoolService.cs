// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem.Data;
using Audio.SpatialSystem.SpatialAudioCalculator;
using Il2CppDummyDll;

namespace Audio.SpatialSystem.Utils;

[Token(Token = "0x20011AF")]
public class SpatialAudioSystemPoolService
{
    [Token(Token = "0x20011B0")]
    private sealed class PoolInfo
    {
        [Token(Token = "0x4006C54")]
        [FieldOffset(Offset = "0x10")]
        public int size;

        [Token(Token = "0x4006C55")]
        [FieldOffset(Offset = "0x18")]
        public Func<object> creator;

        [Token(Token = "0x4006C56")]
        [FieldOffset(Offset = "0x20")]
        public Action<object> resetter;

        [Token(Token = "0x4006C57")]
        [FieldOffset(Offset = "0x28")]
        public Action<object> disposer;

        [Token(Token = "0x4006C58")]
        [FieldOffset(Offset = "0x30")]
        public Action<object> returner;

        [Token(Token = "0x6007549")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PoolInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007549 token=0x6007549 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20011B1")]
    private sealed class PendingReturn
    {
        [Token(Token = "0x4006C59")]
        [FieldOffset(Offset = "0x10")]
        public object Calculator;

        [Token(Token = "0x4006C5A")]
        [FieldOffset(Offset = "0x18")]
        public PoolInfo Info;

        [Token(Token = "0x600754A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PendingReturn()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600754A token=0x600754A RVA=0x6C2000");
        }

        [Token(Token = "0x600754B")]
        [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
        public void Initialize(object calculator, PoolInfo info)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600754B token=0x600754B RVA=0x6FF8D0");
        }

        [Token(Token = "0x600754C")]
        [Address(RVA = "0x2216EB0", Offset = "0x22158B0", VA = "0x182216EB0")]
        public void Clear()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600754C token=0x600754C RVA=0x2216EB0");
        }

        [Token(Token = "0x600754D")]
        [Address(RVA = "0x2216F60", Offset = "0x2215960", VA = "0x182216F60")]
        public bool TryFinalize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600754D token=0x600754D RVA=0x2216F60");
        }
    }

    [Serializable]
    [Token(Token = "0x20011B2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4006C5B")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4006C5C")]
        [FieldOffset(Offset = "0x8")]
        public static Func<PendingReturn> _003C_003E9__2_0;

        [Token(Token = "0x4006C5D")]
        [FieldOffset(Offset = "0x10")]
        public static Action<PendingReturn> _003C_003E9__2_1;

        [Token(Token = "0x600754E")]
        [Address(RVA = "0x2217230", Offset = "0x2215C30", VA = "0x182217230")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600754E token=0x600754E RVA=0x2217230");
        }

        [Token(Token = "0x600754F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600754F token=0x600754F RVA=0x6C2000");
        }

        [Token(Token = "0x6007550")]
        [Address(RVA = "0x22172D0", Offset = "0x2215CD0", VA = "0x1822172D0")]
        internal PendingReturn _003C_002Ector_003Eb__2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007550 token=0x6007550 RVA=0x22172D0");
        }

        [Token(Token = "0x6007551")]
        [Address(RVA = "0x2217310", Offset = "0x2215D10", VA = "0x182217310")]
        internal void _003C_002Ector_003Eb__2_1(PendingReturn pr)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007551 token=0x6007551 RVA=0x2217310");
        }
    }

    [Serializable]
    [Token(Token = "0x20011B3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__14<TCalculator>
    {
        [Token(Token = "0x4006C5E")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__14<TCalculator> _003C_003E9;

        [Token(Token = "0x4006C5F")]
        [FieldOffset(Offset = "0x0")]
        public static Action<object> _003C_003E9__14_3;

        [Token(Token = "0x6007552")]
        static _003C_003Ec__14()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007552 token=0x6007552 RVA=unavailable");
        }

        [Token(Token = "0x6007553")]
        public _003C_003Ec__14()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007553 token=0x6007553 RVA=unavailable");
        }

        [Token(Token = "0x6007554")]
        internal void _003CRegisterPool_003Eb__14_3(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007554 token=0x6007554 RVA=unavailable");
        }
    }

    [Token(Token = "0x20011B4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0<TCalculator>
    {
        [Token(Token = "0x4006C60")]
        [FieldOffset(Offset = "0x0")]
        public PoolInfo info;

        [Token(Token = "0x6007555")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007555 token=0x6007555 RVA=unavailable");
        }

        [Token(Token = "0x6007556")]
        internal TCalculator _003CWithdrawCalculator_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007556 token=0x6007556 RVA=unavailable");
        }

        [Token(Token = "0x6007557")]
        internal void _003CWithdrawCalculator_003Eb__1(TCalculator calc)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007557 token=0x6007557 RVA=unavailable");
        }

        [Token(Token = "0x6007558")]
        internal void _003CWithdrawCalculator_003Eb__2(TCalculator calc)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007558 token=0x6007558 RVA=unavailable");
        }
    }

    [Token(Token = "0x20011B5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0<TCalculator>
    {
        [Token(Token = "0x4006C61")]
        [FieldOffset(Offset = "0x0")]
        public Func<TCalculator> creator;

        [Token(Token = "0x4006C62")]
        [FieldOffset(Offset = "0x0")]
        public Action<TCalculator> resetter;

        [Token(Token = "0x4006C63")]
        [FieldOffset(Offset = "0x0")]
        public Action<TCalculator> disposer;

        [Token(Token = "0x6007559")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007559 token=0x6007559 RVA=unavailable");
        }

        [Token(Token = "0x600755A")]
        internal object _003CRegisterPool_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600755A token=0x600755A RVA=unavailable");
        }

        [Token(Token = "0x600755B")]
        internal void _003CRegisterPool_003Eb__1(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600755B token=0x600755B RVA=unavailable");
        }

        [Token(Token = "0x600755C")]
        internal void _003CRegisterPool_003Eb__2(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600755C token=0x600755C RVA=unavailable");
        }
    }

    [Token(Token = "0x4006C4E")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<Type, PoolInfo> _poolInfos;

    [Token(Token = "0x4006C4F")]
    [FieldOffset(Offset = "0x18")]
    private readonly Queue<PendingReturn> _pendingReturns;

    [Token(Token = "0x4006C50")]
    [FieldOffset(Offset = "0x20")]
    private readonly ObjectPool<PendingReturn> _pendingReturnPool;

    [Token(Token = "0x4006C51")]
    [FieldOffset(Offset = "0x28")]
    private readonly SpatialAudioSystem _audioSystem;

    [Token(Token = "0x4006C52")]
    [FieldOffset(Offset = "0x30")]
    private readonly SpatialAudioPoolsConfig _poolsConfig;

    [Token(Token = "0x4006C53")]
    [FieldOffset(Offset = "0x38")]
    private readonly AudioOcclusionSettings _occlusionSettings;

    [Token(Token = "0x6007539")]
    [Address(RVA = "0x2215FD0", Offset = "0x22149D0", VA = "0x182215FD0")]
    public SpatialAudioSystemPoolService(
        SpatialAudioSystem audioSystem,
        SpatialAudioPoolsConfig config,
        AudioOcclusionSettings occlusionSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007539 token=0x6007539 RVA=0x2215FD0");
    }

    [Token(Token = "0x600753A")]
    [Address(RVA = "0x2216670", Offset = "0x2215070", VA = "0x182216670")]
    public void PreCreatePools()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600753A token=0x600753A RVA=0x2216670");
    }

    [Token(Token = "0x600753B")]
    public TCalculator WithdrawCalculator<TCalculator>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600753B token=0x600753B RVA=unavailable");
    }

    [Token(Token = "0x600753C")]
    public void ReturnCalculator<TCalculator>(TCalculator calculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600753C token=0x600753C RVA=unavailable");
    }

    [Token(Token = "0x600753D")]
    [Address(RVA = "0x22169D0", Offset = "0x22153D0", VA = "0x1822169D0")]
    public void UpdatePendingCalculators(int maxPerFrame = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600753D token=0x600753D RVA=0x22169D0");
    }

    [Token(Token = "0x600753E")]
    [Address(RVA = "0x2216AD0", Offset = "0x22154D0", VA = "0x182216AD0")]
    public void DisposePools()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600753E token=0x600753E RVA=0x2216AD0");
    }

    [Token(Token = "0x600753F")]
    private void RegisterPool<TCalculator>(int size, Func<TCalculator> creator, Action<TCalculator> resetter, Action<TCalculator> disposer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600753F token=0x600753F RVA=unavailable");
    }

    [Token(Token = "0x6007540")]
    [Address(RVA = "0x2216D00", Offset = "0x2215700", VA = "0x182216D00")]
    private ParallelSoundPropagationCalculator CreatePropagationCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007540 token=0x6007540 RVA=0x2216D00");
    }

    [Token(Token = "0x6007541")]
    private void ResetPropagationCalculator<TCalculator>(TCalculator calculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007541 token=0x6007541 RVA=unavailable");
    }

    [Token(Token = "0x6007542")]
    private void DisposePropagationCalculator<TCalculator>(TCalculator calculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007542 token=0x6007542 RVA=unavailable");
    }

    [Token(Token = "0x6007543")]
    [Address(RVA = "0x2216D60", Offset = "0x2215760", VA = "0x182216D60")]
    private SpatialAudioOcclusionCombinedCalculator CreateCombinedCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007543 token=0x6007543 RVA=0x2216D60");
    }

    [Token(Token = "0x6007544")]
    private void ResetCombinedCalculator<TCalculator>(TCalculator calculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007544 token=0x6007544 RVA=unavailable");
    }

    [Token(Token = "0x6007545")]
    private void DisposeCombinedCalculator<TCalculator>(TCalculator calculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007545 token=0x6007545 RVA=unavailable");
    }

    [Token(Token = "0x6007546")]
    [Address(RVA = "0x2216DD0", Offset = "0x22157D0", VA = "0x182216DD0")]
    private TransmissionCalculator CreateTransmissionCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007546 token=0x6007546 RVA=0x2216DD0");
    }

    [Token(Token = "0x6007547")]
    private void ResetTransmissionCalculator<TCalculator>(TCalculator calculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007547 token=0x6007547 RVA=unavailable");
    }

    [Token(Token = "0x6007548")]
    private void DisposeTransmissionCalculator<TCalculator>(TCalculator calculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007548 token=0x6007548 RVA=unavailable");
    }
}
