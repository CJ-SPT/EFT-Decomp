// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Water;

[Token(Token = "0x2002230")]
public sealed class WaterDrawer
{
    [Token(Token = "0x2002231")]
    private readonly struct Entry
    {
        [Token(Token = "0x400C4AE")]
        [FieldOffset(Offset = "0x0")]
        public readonly IWaterRenderer Renderer;

        [Token(Token = "0x400C4AF")]
        [FieldOffset(Offset = "0x8")]
        public readonly CommandBufferManager CommandBufferManager;

        [Token(Token = "0x600DC21")]
        [Address(RVA = "0x6F8190", Offset = "0x6F6B90", VA = "0x1806F8190")]
        public Entry(IWaterRenderer renderer, CommandBufferManager manager)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC21 token=0x600DC21 RVA=0x6F8190");
        }
    }

    [Token(Token = "0x400C4AD")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<Entry> _entries;

    [Token(Token = "0x17001F84")]
    public bool IsValid
    {
        [Token(Token = "0x600DC1B")]
        [Address(RVA = "0xBF90E0", Offset = "0xBF7AE0", VA = "0x180BF90E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC1B token=0x600DC1B RVA=0xBF90E0"); }
    }

    [Token(Token = "0x600DC1C")]
    [Address(RVA = "0xBF9130", Offset = "0xBF7B30", VA = "0x180BF9130")]
    public bool TryAdd(IWaterRenderer renderer, CommandBufferManager cmdManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC1C token=0x600DC1C RVA=0xBF9130");
    }

    [Token(Token = "0x600DC1D")]
    [Address(RVA = "0xBF9260", Offset = "0xBF7C60", VA = "0x180BF9260")]
    public void Execute(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC1D token=0x600DC1D RVA=0xBF9260");
    }

    [Token(Token = "0x600DC1E")]
    [Address(RVA = "0xBF9460", Offset = "0xBF7E60", VA = "0x180BF9460")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC1E token=0x600DC1E RVA=0xBF9460");
    }

    [Token(Token = "0x600DC1F")]
    [Address(RVA = "0xBF9670", Offset = "0xBF8070", VA = "0x180BF9670")]
    public void SetDrawingResults(IReadOnlyList<WaterDrawingResults> cullResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC1F token=0x600DC1F RVA=0xBF9670");
    }

    [Token(Token = "0x600DC20")]
    [Address(RVA = "0xBF9770", Offset = "0xBF8170", VA = "0x180BF9770")]
    public WaterDrawer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC20 token=0x600DC20 RVA=0xBF9770");
    }
}
