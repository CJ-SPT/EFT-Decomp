// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Threading;
using Il2CppDummyDll;

namespace AmplifyMotion;

[Token(Token = "0x20042EF")]
internal class WorkerThreadPool
{
    [Token(Token = "0x40159A0")]
    private const int ThreadStateQueueCapacity = 1024;

    [Token(Token = "0x40159A1")]
    [FieldOffset(Offset = "0x10")]
    internal Queue<MotionState>[] m_threadStateQueues;

    [Token(Token = "0x40159A2")]
    [FieldOffset(Offset = "0x18")]
    internal object[] m_threadStateQueueLocks;

    [Token(Token = "0x40159A3")]
    [FieldOffset(Offset = "0x20")]
    private int m_threadPoolSize;

    [Token(Token = "0x40159A4")]
    [FieldOffset(Offset = "0x28")]
    private ManualResetEvent m_threadPoolTerminateSignal;

    [Token(Token = "0x40159A5")]
    [FieldOffset(Offset = "0x30")]
    private AutoResetEvent[] m_threadPoolContinueSignals;

    [Token(Token = "0x40159A6")]
    [FieldOffset(Offset = "0x38")]
    private Thread[] m_threadPool;

    [Token(Token = "0x40159A7")]
    [FieldOffset(Offset = "0x40")]
    private bool m_threadPoolFallback;

    [Token(Token = "0x40159A8")]
    [FieldOffset(Offset = "0x48")]
    internal object m_threadPoolLock;

    [Token(Token = "0x40159A9")]
    [FieldOffset(Offset = "0x50")]
    internal int m_threadPoolIndex;

    [Token(Token = "0x60195FD")]
    [Address(RVA = "0x1A59860", Offset = "0x1A58260", VA = "0x181A59860")]
    internal void InitializeAsyncUpdateThreads(int threadCount, bool systemThreadPool)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195FD token=0x60195FD RVA=0x1A59860");
    }

    [Token(Token = "0x60195FE")]
    [Address(RVA = "0x1A5A0F0", Offset = "0x1A58AF0", VA = "0x181A5A0F0")]
    internal void FinalizeAsyncUpdateThreads()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195FE token=0x60195FE RVA=0x1A5A0F0");
    }

    [Token(Token = "0x60195FF")]
    [Address(RVA = "0x1A5A630", Offset = "0x1A59030", VA = "0x181A5A630")]
    internal void EnqueueAsyncUpdate(MotionState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195FF token=0x60195FF RVA=0x1A5A630");
    }

    [Token(Token = "0x6019600")]
    [Address(RVA = "0x1A5A8A0", Offset = "0x1A592A0", VA = "0x181A5A8A0")]
    private static void AsyncUpdateCallback(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019600 token=0x6019600 RVA=0x1A5A8A0");
    }

    [Token(Token = "0x6019601")]
    [Address(RVA = "0x1A5A930", Offset = "0x1A59330", VA = "0x181A5A930")]
    private static void AsyncUpdateThread(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019601 token=0x6019601 RVA=0x1A5A930");
    }

    [Token(Token = "0x6019602")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public WorkerThreadPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019602 token=0x6019602 RVA=0x6C2000");
    }
}
