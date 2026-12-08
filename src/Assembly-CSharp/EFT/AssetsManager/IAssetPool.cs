// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Diz.Jobs;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.AssetsManager;

[Token(Token = "0x2004127")]
public interface IAssetPool : IDisposable
{
    [Token(Token = "0x17003DCD")]
    ResourceKey ResourceKey
    {
        [Token(Token = "0x6018D3F")]
        get;
    }

    [Token(Token = "0x17003DCE")]
    bool IsDisposed
    {
        [Token(Token = "0x6018D41")]
        get;
    }

    [Token(Token = "0x17003DCF")]
    PoolContainerObject ParentObject
    {
        [Token(Token = "0x6018D42")]
        get;
    }

    [Token(Token = "0x17003DD0")]
    int CurrentPoolSize
    {
        [Token(Token = "0x6018D44")]
        get;
    }

    [Token(Token = "0x17003DD1")]
    int FuturePoolSize
    {
        [Token(Token = "0x6018D45")]
        get;
    }

    [Token(Token = "0x17003DD2")]
    int TotalCreatedObjectsCount
    {
        [Token(Token = "0x6018D46")]
        get;
    }

    [Token(Token = "0x17003DD3")]
    string PoolShortName
    {
        [Token(Token = "0x6018D47")]
        get;
    }

    [Token(Token = "0x17003DD4")]
    ResourceTypeInfo ResourceType
    {
        [Token(Token = "0x6018D48")]
        get;
    }

    [Token(Token = "0x17003DD5")]
    bool IsWillBeDestroyedByParent
    {
        [Token(Token = "0x6018D4B")]
        get;
    }

    [Token(Token = "0x6018D3E")]
    void Push(AssetPoolObject poolObject);

    [Token(Token = "0x6018D40")]
    GameObject PopOrCreate(bool poolShouldNotBeEmpty = false);

    [Token(Token = "0x6018D43")]
    Task ExpandPool(int objectsCoun, YieldDelegate yield, [Optional] CancellationToken cancellationToken, string reason = "");

    [Token(Token = "0x6018D49")]
    void QuickDispose();

    [Token(Token = "0x6018D4A")]
    void ReturnPoolObjects();
}
