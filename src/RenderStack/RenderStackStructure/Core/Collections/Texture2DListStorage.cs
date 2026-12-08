// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003F6")]
internal sealed class Texture2DListStorage : IDisposable
{
    [Token(Token = "0x40019CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Dictionary<Texture2DDescriptor, Texture2DList> _lists;

    [Token(Token = "0x40019CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly List<Texture2D> _sources;

    [Token(Token = "0x40019CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly Dictionary<Texture2D, int> _sourceIds;

    [Token(Token = "0x40019CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly List<Texture2DArray> _arrays;

    [Token(Token = "0x40019CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly TextureSamplerState? _sampler;

    [Token(Token = "0x40019D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private readonly bool _exactCapacity;

    [Token(Token = "0x40019D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly List<Texture2DList> _automaticLists;

    [Token(Token = "0x40019D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly Dictionary<(Texture2DDescriptor, int), int> _groups;

    [Token(Token = "0x40019D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly List<Vector4> _bindingData;

    [Token(Token = "0x40019D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private ComputeBuffer _bindings;

    [Token(Token = "0x40019D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private int _globalMipLimit;

    [Token(Token = "0x40019D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    private bool _automaticDirty;

    [Token(Token = "0x40019D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x75")]
    private bool _disposed;

    [Token(Token = "0x40019D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private int Version__BackingField;

    [Token(Token = "0x17000974")]
    public int Count
    {
        [Token(Token = "0x6001ADC")]
        [Address(RVA = "0x4A94CB0", Offset = "0x4A936B0", VA = "0x184A94CB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ADC token=0x6001ADC RVA=0x4A94CB0"); }
    }

    [Token(Token = "0x17000975")]
    public int Version
    {
        [Token(Token = "0x6001ADD")]
        [Address(RVA = "0x927290", Offset = "0x925C90", VA = "0x180927290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001ADD nativeRVA=0x927290.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Version__BackingField;
        }
        [Token(Token = "0x6001ADE")]
        [Address(RVA = "0xBBFAF0", Offset = "0xBBE4F0", VA = "0x180BBFAF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001ADE nativeRVA=0xBBFAF0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Version__BackingField = value;
        }
    }

    [Token(Token = "0x17000976")]
    public bool IsReady
    {
        [Token(Token = "0x6001ADF")]
        [Address(RVA = "0x4A94D00", Offset = "0x4A93700", VA = "0x184A94D00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001ADF token=0x6001ADF RVA=0x4A94D00"); }
    }

    [Token(Token = "0x17000977")]
    public IReadOnlyList<Texture2DArray> Arrays
    {
        [Token(Token = "0x6001AE0")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AE0 token=0x6001AE0 RVA=0x7246A0"); }
    }

    [Token(Token = "0x17000978")]
    public ComputeBuffer Bindings
    {
        [Token(Token = "0x6001AE1")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06001AE1 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bindings;
        }
    }

    [Token(Token = "0x6001AE2")]
    [Address(RVA = "0x4A94D20", Offset = "0x4A93720", VA = "0x184A94D20")]
    public Texture2DListStorage([Optional] TextureSamplerState? sampler, bool exactCapacity = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AE2 token=0x6001AE2 RVA=0x4A94D20");
    }

    [Token(Token = "0x6001AE3")]
    [Address(RVA = "0x4A95280", Offset = "0x4A93C80", VA = "0x184A95280")]
    public int Add(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AE3 token=0x6001AE3 RVA=0x4A95280");
    }

    [Token(Token = "0x6001AE4")]
    [Address(RVA = "0x4A95530", Offset = "0x4A93F30", VA = "0x184A95530")]
    public int IndexOf(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AE4 token=0x6001AE4 RVA=0x4A95530");
    }

    [Token(Token = "0x6001AE5")]
    [Address(RVA = "0x4A955E0", Offset = "0x4A93FE0", VA = "0x184A955E0")]
    public Texture2DList Get(Texture2DDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AE5 token=0x6001AE5 RVA=0x4A955E0");
    }

    [Token(Token = "0x6001AE6")]
    [Address(RVA = "0x4A95860", Offset = "0x4A94260", VA = "0x184A95860")]
    public bool UpdateIfNeeded(out bool textureArrayChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AE6 token=0x6001AE6 RVA=0x4A95860");
    }

    [Token(Token = "0x6001AE7")]
    [Address(RVA = "0x4A95C60", Offset = "0x4A94660", VA = "0x184A95C60", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AE7 token=0x6001AE7 RVA=0x4A95C60");
    }

    [Token(Token = "0x6001AE8")]
    [Address(RVA = "0x4A95FB0", Offset = "0x4A949B0", VA = "0x184A95FB0")]
    private void UpdateAutomatic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AE8 token=0x6001AE8 RVA=0x4A95FB0");
    }

    [Token(Token = "0x6001AE9")]
    [Address(RVA = "0x4A96260", Offset = "0x4A94C60", VA = "0x184A96260")]
    private void GroupTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AE9 token=0x6001AE9 RVA=0x4A96260");
    }

    [Token(Token = "0x6001AEA")]
    [Address(RVA = "0x4A96820", Offset = "0x4A95220", VA = "0x184A96820")]
    private void DisposeAutomatic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AEA token=0x6001AEA RVA=0x4A96820");
    }

    [Token(Token = "0x6001AEB")]
    [Address(RVA = "0x4A96B40", Offset = "0x4A95540", VA = "0x184A96B40")]
    private void ThrowIfDisposed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AEB token=0x6001AEB RVA=0x4A96B40");
    }
}
