// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Diz.DependencyManager;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace Diz.Resources;

[Token(Token = "0x2000004")]
public interface IEasyBundle : ILoadable
{
    [Token(Token = "0x17000001")]
    [CanBeNull]
    Object[] Assets
    {
        [Token(Token = "0x6000003")]
        get;
    }

    [Token(Token = "0x17000002")]
    [CanBeNull]
    Object SameNameAsset
    {
        [Token(Token = "0x6000004")]
        get;
    }
}
