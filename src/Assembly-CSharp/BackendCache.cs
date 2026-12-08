// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x2000718")]
internal sealed class BackendCache : IBackendCache, IDisposable
{
    [Token(Token = "0x2000719")]
    private class CacheEntry
    {
        [Token(Token = "0x4002A57")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private string ETag__BackingField;

        [Token(Token = "0x4002A58")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private object Data__BackingField;

        [Token(Token = "0x170008A8")]
        public string ETag
        {
            [Token(Token = "0x6003435")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06003435 nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ETag__BackingField;
            }
            [Token(Token = "0x6003436")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003436 token=0x6003436 RVA=0x700780"); }
        }

        [Token(Token = "0x170008A9")]
        public object Data
        {
            [Token(Token = "0x6003437")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06003437 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Data__BackingField;
            }
            [Token(Token = "0x6003438")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003438 token=0x6003438 RVA=0x759C30"); }
        }

        [Token(Token = "0x6003439")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public CacheEntry()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003439 token=0x6003439 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4002A56")]
    [FieldOffset(Offset = "0x10")]
    private readonly ConcurrentDictionary<string, CacheEntry> _cache;

    [Token(Token = "0x6003430")]
    [Address(RVA = "0x1C1C4F0", Offset = "0x1C1AEF0", VA = "0x181C1C4F0")]
    internal BackendCache(string dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003430 token=0x6003430 RVA=0x1C1C4F0");
    }

    [Token(Token = "0x6003431")]
    [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
    private string GetKey(string cacheId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003431 token=0x6003431 RVA=0x7BF0C0");
    }

    [Token(Token = "0x6003432")]
    public void Save<T>(string cacheId, T data, string etag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003432 token=0x6003432 RVA=unavailable");
    }

    [Token(Token = "0x6003433")]
    public bool TryGet<T>(string cacheId, out T data, out string etag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003433 token=0x6003433 RVA=unavailable");
    }

    [Token(Token = "0x6003434")]
    [Address(RVA = "0x1C1C5B0", Offset = "0x1C1AFB0", VA = "0x181C1C5B0", Slot = "6")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003434 token=0x6003434 RVA=0x1C1C5B0");
    }
}
