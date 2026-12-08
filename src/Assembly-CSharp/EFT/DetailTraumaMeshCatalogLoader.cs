// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.DependencyManager;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x200210B")]
internal sealed class DetailTraumaMeshCatalogLoader : IDisposable
{
    [Token(Token = "0x400BF44")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<Action<DetailTraumaMeshCatalog>> _ready;

    [Token(Token = "0x400BF45")]
    [FieldOffset(Offset = "0x18")]
    private DependencyGraph<Diz.Resources.IEasyBundle>.Token _token;

    [Token(Token = "0x400BF46")]
    [FieldOffset(Offset = "0x20")]
    private bool _loading;

    [Token(Token = "0x400BF47")]
    [FieldOffset(Offset = "0x21")]
    private bool _disposed;

    [Token(Token = "0x400BF48")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private DetailTraumaMeshCatalog Catalog__BackingField;

    [Token(Token = "0x17001EA3")]
    public DetailTraumaMeshCatalog Catalog
    {
        [Token(Token = "0x600D593")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D593 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Catalog__BackingField;
        }
        [Token(Token = "0x600D594")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D594 token=0x600D594 RVA=0x7246B0"); }
    }

    [Token(Token = "0x600D595")]
    [Address(RVA = "0xB6CFF0", Offset = "0xB6B9F0", VA = "0x180B6CFF0")]
    public void Ensure(Action<DetailTraumaMeshCatalog> onReady)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D595 token=0x600D595 RVA=0xB6CFF0");
    }

    [Token(Token = "0x600D596")]
    [Address(RVA = "0xB6D2F0", Offset = "0xB6BCF0", VA = "0x180B6D2F0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D596 token=0x600D596 RVA=0xB6D2F0");
    }

    [Token(Token = "0x600D597")]
    [Address(RVA = "0xB6D430", Offset = "0xB6BE30", VA = "0x180B6D430")]
    private void Finish(DetailTraumaMeshCatalog catalog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D597 token=0x600D597 RVA=0xB6D430");
    }

    [Token(Token = "0x600D598")]
    [Address(RVA = "0xB6D580", Offset = "0xB6BF80", VA = "0x180B6D580")]
    public DetailTraumaMeshCatalogLoader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D598 token=0x600D598 RVA=0xB6D580");
    }

    [Token(Token = "0x600D599")]
    [Address(RVA = "0xB6D640", Offset = "0xB6C040", VA = "0x180B6D640")]
    [CompilerGenerated]
    private void _003CEnsure_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D599 token=0x600D599 RVA=0xB6D640");
    }
}
