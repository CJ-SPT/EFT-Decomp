// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20016CD")]
public interface IRocketSettings
{
    [Token(Token = "0x17001622")]
    float StartSpeed
    {
        [Token(Token = "0x60094B5")]
        get;
    }

    [Token(Token = "0x17001623")]
    float Weight
    {
        [Token(Token = "0x60094B6")]
        get;
    }

    [Token(Token = "0x17001624")]
    float Drag
    {
        [Token(Token = "0x60094B7")]
        get;
    }

    [Token(Token = "0x17001625")]
    ICollection<MeshRenderer> MeshRenderers
    {
        [Token(Token = "0x60094B8")]
        get;
    }

    [Token(Token = "0x17001626")]
    Collider SelfCollider
    {
        [Token(Token = "0x60094B9")]
        get;
    }

    [Token(Token = "0x17001627")]
    Rigidbody Rigidbody
    {
        [Token(Token = "0x60094BA")]
        get;
    }

    [Token(Token = "0x17001628")]
    Material ExplosionParticleMaterial
    {
        [Token(Token = "0x60094BB")]
        get;
    }
}
