// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x200124A")]
public class LoopAmbientSoundPlayer : BaseLoopAmbientSoundPlayer
{
    [Token(Token = "0x4006F98")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private AudioClip _loopClip;

    [Token(Token = "0x60077EC")]
    [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30", Slot = "21")]
    protected override AudioClip GetClip()
    {
        // Reimplemented token=0x060077EC nativeRVA=0x722F30.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._loopClip;
    }

    [Token(Token = "0x60077ED")]
    [Address(RVA = "0x223CB20", Offset = "0x223B520", VA = "0x18223CB20")]
    public LoopAmbientSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077ED token=0x60077ED RVA=0x223CB20");
    }
}
