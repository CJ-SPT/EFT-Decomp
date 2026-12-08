// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x200115B")]
public sealed class FastSoundObstructionCalculator : SoundObstructionCalculator
{
    [Token(Token = "0x4006A6C")]
    [FieldOffset(Offset = "0x28")]
    private float _obstructionEffect;

    [Token(Token = "0x600728B")]
    [Address(RVA = "0x21E6980", Offset = "0x21E5380", VA = "0x1821E6980")]
    public FastSoundObstructionCalculator(SpatialAudioSystem audioSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600728B token=0x600728B RVA=0x21E6980");
    }

    [Token(Token = "0x600728C")]
    [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "8")]
    public override float GetScore()
    {
        // Reimplemented token=0x0600728C nativeRVA=0x8BCB50.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._obstructionEffect;
    }

    [Token(Token = "0x600728D")]
    [Address(RVA = "0x21E6990", Offset = "0x21E5390", VA = "0x1821E6990", Slot = "9")]
    public override float CalculateScore(Vector3 listenerPosition, AudioSourceContainer sourceContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600728D token=0x600728D RVA=0x21E6990");
    }

    [Token(Token = "0x600728E")]
    [Address(RVA = "0x21E7180", Offset = "0x21E5B80", VA = "0x1821E7180")]
    private float ObstructionCast(Vector3 origin, Vector3 end)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600728E token=0x600728E RVA=0x21E7180");
    }

    [Token(Token = "0x600728F")]
    [Address(RVA = "0x21E7260", Offset = "0x21E5C60", VA = "0x1821E7260", Slot = "14")]
    protected override void OnDispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600728F token=0x600728F RVA=0x21E7260");
    }
}
