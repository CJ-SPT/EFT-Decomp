// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003F2")]
internal sealed class Texture2DAtlas : IDisposable
{
    [Token(Token = "0x20003F3")]
    private readonly struct Region
    {
        [Token(Token = "0x40019B4")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private readonly int Page__BackingField;

        [Token(Token = "0x40019B5")]
        [FieldOffset(Offset = "0x4")]
        [CompilerGenerated]
        private readonly RectInt Rect__BackingField;

        [Token(Token = "0x1700096E")]
        public int Page
        {
            [Token(Token = "0x6001ABF")]
            [Address(RVA = "0xC34760", Offset = "0xC33160", VA = "0x180C34760")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ABF token=0x6001ABF RVA=0xC34760"); }
        }

        [Token(Token = "0x1700096F")]
        public RectInt Rect
        {
            [Token(Token = "0x6001AC0")]
            [Address(RVA = "0x16FE8F0", Offset = "0x16FD2F0", VA = "0x1816FE8F0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC0 token=0x6001AC0 RVA=0x16FE8F0"); }
        }

        [Token(Token = "0x6001ABE")]
        [Address(RVA = "0x32FDF70", Offset = "0x32FC970", VA = "0x1832FDF70")]
        public Region(int page, RectInt rect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ABE token=0x6001ABE RVA=0x32FDF70");
        }

        [Token(Token = "0x6001AC1")]
        [Address(RVA = "0x4A92240", Offset = "0x4A90C40", VA = "0x184A92240")]
        public bool Fits(Vector2Int size)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC1 token=0x6001AC1 RVA=0x4A92240");
        }

        [Token(Token = "0x6001AC2")]
        [Address(RVA = "0x4A92300", Offset = "0x4A90D00", VA = "0x184A92300")]
        public bool IsBetterThan(Region other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC2 token=0x6001AC2 RVA=0x4A92300");
        }

        [Token(Token = "0x6001AC3")]
        [Address(RVA = "0x4A92390", Offset = "0x4A90D90", VA = "0x184A92390")]
        public (Region, Region) Split(bool alongWidth)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AC3 token=0x6001AC3 RVA=0x4A92390");
        }
    }

    [Token(Token = "0x40019A5")]
    private const int BlockSize = 4;

    [Token(Token = "0x40019A6")]
    [FieldOffset(Offset = "0x10")]
    private readonly int _pageSize;

    [Token(Token = "0x40019A7")]
    [FieldOffset(Offset = "0x14")]
    private readonly int _minSize;

    [Token(Token = "0x40019A8")]
    [FieldOffset(Offset = "0x18")]
    private readonly int _pageMipCount;

    [Token(Token = "0x40019A9")]
    [FieldOffset(Offset = "0x1C")]
    private readonly TextureSamplerState _sampler;

    [Token(Token = "0x40019AA")]
    [FieldOffset(Offset = "0x38")]
    private readonly Dictionary<Texture2D, Region> _regions;

    [Token(Token = "0x40019AB")]
    [FieldOffset(Offset = "0x40")]
    private readonly Dictionary<Texture2D, int> _refs;

    [Token(Token = "0x40019AC")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<Region> _free;

    [Token(Token = "0x40019AD")]
    [FieldOffset(Offset = "0x50")]
    private readonly HashSet<Texture2D> _dirty;

    [Token(Token = "0x40019AE")]
    [FieldOffset(Offset = "0x58")]
    private Texture2DArray _array;

    [Token(Token = "0x40019AF")]
    [FieldOffset(Offset = "0x60")]
    private GraphicsFormat _format;

    [Token(Token = "0x40019B0")]
    [FieldOffset(Offset = "0x64")]
    private int _pageCount;

    [Token(Token = "0x40019B1")]
    [FieldOffset(Offset = "0x68")]
    private int _mipLimit;

    [Token(Token = "0x40019B2")]
    [FieldOffset(Offset = "0x6C")]
    private int _sourceMipLimit;

    [Token(Token = "0x40019B3")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private int MinMipLimit__BackingField;

    [Token(Token = "0x1700096C")]
    public Texture2DArray Array
    {
        [Token(Token = "0x6001AA6")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06001AA6 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._array;
        }
    }

    [Token(Token = "0x1700096D")]
    public int MinMipLimit
    {
        [Token(Token = "0x6001AA7")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001AA7 nativeRVA=0xFCDD40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.MinMipLimit__BackingField;
        }
        [Token(Token = "0x6001AA8")]
        [Address(RVA = "0xFCDD50", Offset = "0xFCC750", VA = "0x180FCDD50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06001AA8 nativeRVA=0xFCDD50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.MinMipLimit__BackingField = value;
        }
    }

    [Token(Token = "0x6001AA9")]
    [Address(RVA = "0x4A8F300", Offset = "0x4A8DD00", VA = "0x184A8F300")]
    public Texture2DAtlas(int pageSize, int minSize, TextureSamplerState sampler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA9 token=0x6001AA9 RVA=0x4A8F300");
    }

    [Token(Token = "0x6001AAA")]
    [Address(RVA = "0x4A8F6B0", Offset = "0x4A8E0B0", VA = "0x184A8F6B0")]
    public void Add(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AAA token=0x6001AAA RVA=0x4A8F6B0");
    }

    [Token(Token = "0x6001AAB")]
    [Address(RVA = "0x4A8F930", Offset = "0x4A8E330", VA = "0x184A8F930")]
    public void RemoveRef(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AAB token=0x6001AAB RVA=0x4A8F930");
    }

    [Token(Token = "0x6001AAC")]
    [Address(RVA = "0x4A8FB80", Offset = "0x4A8E580", VA = "0x184A8FB80")]
    public void Invalidate(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AAC token=0x6001AAC RVA=0x4A8FB80");
    }

    [Token(Token = "0x6001AAD")]
    [Address(RVA = "0x4A8FD20", Offset = "0x4A8E720", VA = "0x184A8FD20")]
    public Vector4 ScaleOffset(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AAD token=0x6001AAD RVA=0x4A8FD20");
    }

    [Token(Token = "0x6001AAE")]
    [Address(RVA = "0x4A8FEA0", Offset = "0x4A8E8A0", VA = "0x184A8FEA0")]
    public int Page(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AAE token=0x6001AAE RVA=0x4A8FEA0");
    }

    [Token(Token = "0x6001AAF")]
    [Address(RVA = "0x4A8FF40", Offset = "0x4A8E940", VA = "0x184A8FF40")]
    public bool UpdateIfNeeded(out bool textureArrayChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AAF token=0x6001AAF RVA=0x4A8FF40");
    }

    [Token(Token = "0x6001AB0")]
    [Address(RVA = "0x4A90380", Offset = "0x4A8ED80", VA = "0x184A90380", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB0 token=0x6001AB0 RVA=0x4A90380");
    }

    [Token(Token = "0x6001AB1")]
    [Address(RVA = "0x4A90430", Offset = "0x4A8EE30", VA = "0x184A90430")]
    private static Vector2Int Size(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB1 token=0x6001AB1 RVA=0x4A90430");
    }

    [Token(Token = "0x6001AB2")]
    [Address(RVA = "0x4A90480", Offset = "0x4A8EE80", VA = "0x184A90480")]
    private void Place(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB2 token=0x6001AB2 RVA=0x4A90480");
    }

    [Token(Token = "0x6001AB3")]
    [Address(RVA = "0x4A906C0", Offset = "0x4A8F0C0", VA = "0x184A906C0")]
    public void Validate(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB3 token=0x6001AB3 RVA=0x4A906C0");
    }

    [Token(Token = "0x6001AB4")]
    [Address(RVA = "0x4A908F0", Offset = "0x4A8F2F0", VA = "0x184A908F0")]
    private bool IsRegionSize(int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB4 token=0x6001AB4 RVA=0x4A908F0");
    }

    [Token(Token = "0x6001AB5")]
    [Address(RVA = "0x4A90910", Offset = "0x4A8F310", VA = "0x184A90910")]
    private Region Allocate(Vector2Int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB5 token=0x6001AB5 RVA=0x4A90910");
    }

    [Token(Token = "0x6001AB6")]
    [Address(RVA = "0x4A90C30", Offset = "0x4A8F630", VA = "0x184A90C30")]
    private int BestFree(Vector2Int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB6 token=0x6001AB6 RVA=0x4A90C30");
    }

    [Token(Token = "0x6001AB7")]
    [Address(RVA = "0x4A90EF0", Offset = "0x4A8F8F0", VA = "0x184A90EF0")]
    private Region TakeFree(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB7 token=0x6001AB7 RVA=0x4A90EF0");
    }

    [Token(Token = "0x6001AB8")]
    [Address(RVA = "0x4A90FD0", Offset = "0x4A8F9D0", VA = "0x184A90FD0")]
    private Region AddPage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB8 token=0x6001AB8 RVA=0x4A90FD0");
    }

    [Token(Token = "0x6001AB9")]
    [Address(RVA = "0x4A91010", Offset = "0x4A8FA10", VA = "0x184A91010")]
    private int GetArrayMipLimit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AB9 token=0x6001AB9 RVA=0x4A91010");
    }

    [Token(Token = "0x6001ABA")]
    [Address(RVA = "0x4A91030", Offset = "0x4A8FA30", VA = "0x184A91030")]
    private void RebuildArray(int mipLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ABA token=0x6001ABA RVA=0x4A91030");
    }

    [Token(Token = "0x6001ABB")]
    [Address(RVA = "0x4A91420", Offset = "0x4A8FE20", VA = "0x184A91420")]
    private Texture2DArray CreateArray(int mipLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ABB token=0x6001ABB RVA=0x4A91420");
    }

    [Token(Token = "0x6001ABC")]
    [Address(RVA = "0x4A91530", Offset = "0x4A8FF30", VA = "0x184A91530")]
    private static void CopyPages(Texture2DArray source, Texture2DArray destination, int mipOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ABC token=0x6001ABC RVA=0x4A91530");
    }

    [Token(Token = "0x6001ABD")]
    [Address(RVA = "0x4A916E0", Offset = "0x4A900E0", VA = "0x184A916E0")]
    private void CopyToPage(Texture2D texture, Region region)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ABD token=0x6001ABD RVA=0x4A916E0");
    }
}
