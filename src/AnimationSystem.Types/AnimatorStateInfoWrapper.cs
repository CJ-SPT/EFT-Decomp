// Reconstructed from original AnimationSystem.Types metadata and native bytes.
// Evidence: evidence/animation-types-contract.json. Unity APIs remain DLL dependencies.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000005")]
public readonly struct AnimatorStateInfoWrapper
{
    [Token(Token = "0x4000004")]
    [FieldOffset(Offset = "0x0")]
    public readonly int fullPathHash;

    [Token(Token = "0x4000005")]
    [FieldOffset(Offset = "0x4")]
    public readonly float normalizedTime;

    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x8")]
    public readonly bool loop;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0xC")]
    public readonly int shortNameHash;

    [Token(Token = "0x4000008")]
    [FieldOffset(Offset = "0x10")]
    public readonly int nameHash;

    [Token(Token = "0x4000009")]
    [FieldOffset(Offset = "0x14")]
    public readonly float length;

    [Token(Token = "0x400000A")]
    [FieldOffset(Offset = "0x18")]
    public readonly float speed;

    [Token(Token = "0x6000004")]
    [Address(RVA = "0x6C2030", Offset = "0x6C0A30", VA = "0x1806C2030")]
    public AnimatorStateInfoWrapper(
        int fullPathHash,
        float normalizedTime,
        bool loop,
        int shortNameHash,
        int nameHash,
        float length,
        float speed
    )
    {
        // Original token 0x06000004, RVA 0x6C2030: seven direct stores.
        this.fullPathHash = fullPathHash;
        this.normalizedTime = normalizedTime;
        this.loop = loop;
        this.shortNameHash = shortNameHash;
        this.nameHash = nameHash;
        this.length = length;
        this.speed = speed;
    }

    [Token(Token = "0x6000005")]
    [Address(RVA = "0x6C2060", Offset = "0x6C0A60", VA = "0x1806C2060")]
    public bool IsName(string name)
    {
        // Original token 0x06000005, RVA 0x6C2060. The engine owns hashing.
        int hash = Animator.StringToHash(name);
        return hash == fullPathHash || hash == shortNameHash || hash == nameHash;
    }
}
