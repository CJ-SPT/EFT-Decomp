// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003F5")]
internal sealed class Texture2DList : IDisposable
{
    [Token(Token = "0x40019BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Texture2DDescriptor _descriptor;

    [Token(Token = "0x40019BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    private readonly TextureSamplerState? _sampler;

    [Token(Token = "0x40019BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly bool _exactCapacity;

    [Token(Token = "0x40019BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly List<Texture2D> _textures;

    [Token(Token = "0x40019C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly Dictionary<Texture2D, int> _slices;

    [Token(Token = "0x40019C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly Dictionary<Texture2D, int> _refs;

    [Token(Token = "0x40019C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly HashSet<int> _dirtySlices;

    [Token(Token = "0x40019C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly Stack<int> _freeSlices;

    [Token(Token = "0x40019C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private Texture2DArray _array;

    [Token(Token = "0x40019C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private Texture2DArray _pendingArray;

    [Token(Token = "0x40019C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private int _capacity;

    [Token(Token = "0x40019C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    private int _mipLimit;

    [Token(Token = "0x40019C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private bool _mipLimitDirty;

    [Token(Token = "0x40019C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x89")]
    private bool _rebuildRequested;

    [Token(Token = "0x40019CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8A")]
    private bool _disposed;

    [Token(Token = "0x17000972")]
    public int Count
    {
        [Token(Token = "0x6001ACC")]
        [Address(RVA = "0x4A92890", Offset = "0x4A91290", VA = "0x184A92890")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ACC token=0x6001ACC RVA=0x4A92890"); }
    }

    [Token(Token = "0x17000973")]
    public Texture2DArray Array
    {
        [Token(Token = "0x6001ACD")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06001ACD nativeRVA=0x6F3AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._array;
        }
    }

    [Token(Token = "0x6001ACE")]
    [Address(RVA = "0x4A928E0", Offset = "0x4A912E0", VA = "0x184A928E0")]
    public Texture2DList(Texture2DDescriptor descriptor, [Optional] TextureSamplerState? sampler, bool exactCapacity = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ACE token=0x6001ACE RVA=0x4A928E0");
    }

    [Token(Token = "0x6001ACF")]
    [Address(RVA = "0x4A92CB0", Offset = "0x4A916B0", VA = "0x184A92CB0")]
    public int Add(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ACF token=0x6001ACF RVA=0x4A92CB0");
    }

    [Token(Token = "0x6001AD0")]
    [Address(RVA = "0x4A931E0", Offset = "0x4A91BE0", VA = "0x184A931E0")]
    public int IndexOf(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD0 token=0x6001AD0 RVA=0x4A931E0");
    }

    [Token(Token = "0x6001AD1")]
    [Address(RVA = "0x4A93240", Offset = "0x4A91C40", VA = "0x184A93240")]
    public void Invalidate(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD1 token=0x6001AD1 RVA=0x4A93240");
    }

    [Token(Token = "0x6001AD2")]
    [Address(RVA = "0x4A93330", Offset = "0x4A91D30", VA = "0x184A93330")]
    public void RemoveRef(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD2 token=0x6001AD2 RVA=0x4A93330");
    }

    [Token(Token = "0x6001AD3")]
    [Address(RVA = "0x4A93540", Offset = "0x4A91F40", VA = "0x184A93540")]
    public bool UpdateIfNeeded(bool mipSettingsChanged, out bool textureArrayChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD3 token=0x6001AD3 RVA=0x4A93540");
    }

    [Token(Token = "0x6001AD4")]
    [Address(RVA = "0x4A93880", Offset = "0x4A92280", VA = "0x184A93880", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD4 token=0x6001AD4 RVA=0x4A93880");
    }

    [Token(Token = "0x6001AD5")]
    [Address(RVA = "0x4A93A60", Offset = "0x4A92460", VA = "0x184A93A60")]
    private int SelectMipLimit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD5 token=0x6001AD5 RVA=0x4A93A60");
    }

    [Token(Token = "0x6001AD6")]
    [Address(RVA = "0x4A93DD0", Offset = "0x4A927D0", VA = "0x184A93DD0")]
    private void RebuildArray(int mipLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD6 token=0x6001AD6 RVA=0x4A93DD0");
    }

    [Token(Token = "0x6001AD7")]
    [Address(RVA = "0x4A94480", Offset = "0x4A92E80", VA = "0x184A94480")]
    private bool CanCopyFrom(Texture2DArray previous, Texture2DArray destination, int slice, int mipOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD7 token=0x6001AD7 RVA=0x4A94480");
    }

    [Token(Token = "0x6001AD8")]
    [Address(RVA = "0x4A945E0", Offset = "0x4A92FE0", VA = "0x184A945E0")]
    private static Texture2DArray CreateTextureArray(Texture2DDescriptor descriptor, int capacity, int mipLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD8 token=0x6001AD8 RVA=0x4A945E0");
    }

    [Token(Token = "0x6001AD9")]
    [Address(RVA = "0x4A94880", Offset = "0x4A93280", VA = "0x184A94880")]
    private static void CopyTextureToArray(Texture2D texture, Texture2DArray textureArray, int slice, int mipLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AD9 token=0x6001AD9 RVA=0x4A94880");
    }

    [Token(Token = "0x6001ADA")]
    [Address(RVA = "0x4A949B0", Offset = "0x4A933B0", VA = "0x184A949B0")]
    private static void Copy(GraphicsTexture source, int sourceSlice, int mipOffset, Texture2DArray destination, int destinationSlice)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ADA token=0x6001ADA RVA=0x4A949B0");
    }

    [Token(Token = "0x6001ADB")]
    [Address(RVA = "0x4A94BF0", Offset = "0x4A935F0", VA = "0x184A94BF0")]
    internal static int GetTextureMipLimit(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ADB token=0x6001ADB RVA=0x4A94BF0");
    }
}
