// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x200114C")]
public sealed class PropagationVolumesManager : Singleton<PropagationVolumesManager>
{
    [Serializable]
    [Token(Token = "0x200114D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4006A17")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4006A18")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BetterPropagationVolume, string> _003C_003E9__24_0;

        [Token(Token = "0x4006A19")]
        [FieldOffset(Offset = "0x10")]
        public static Func<BetterPropagationVolume, string> _003C_003E9__24_1;

        [Token(Token = "0x600722F")]
        [Address(RVA = "0x21E17D0", Offset = "0x21E01D0", VA = "0x1821E17D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600722F token=0x600722F RVA=0x21E17D0");
        }

        [Token(Token = "0x6007230")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007230 token=0x6007230 RVA=0x6C2000");
        }

        [Token(Token = "0x6007231")]
        [Address(RVA = "0x21E1870", Offset = "0x21E0270", VA = "0x1821E1870")]
        internal string _003CLogMissingColliderInVolume_003Eb__24_0(BetterPropagationVolume x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007231 token=0x6007231 RVA=0x21E1870");
        }

        [Token(Token = "0x6007232")]
        [Address(RVA = "0x21E1960", Offset = "0x21E0360", VA = "0x1821E1960")]
        internal string _003CLogMissingColliderInVolume_003Eb__24_1(BetterPropagationVolume x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007232 token=0x6007232 RVA=0x21E1960");
        }
    }

    [Token(Token = "0x200114E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x4006A1A")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 firstPos;

        [Token(Token = "0x4006A1B")]
        [FieldOffset(Offset = "0x1C")]
        public Vector3 secondPos;

        [Token(Token = "0x6007233")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007233 token=0x6007233 RVA=0x6C2000");
        }

        [Token(Token = "0x6007234")]
        [Address(RVA = "0x21E1A50", Offset = "0x21E0450", VA = "0x1821E1A50")]
        internal bool _003CIsPositionsInDifferentVolume_003Eb__0(BetterPropagationVolume volume)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007234 token=0x6007234 RVA=0x21E1A50");
        }
    }

    [Token(Token = "0x4006A10")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<BetterPropagationVolume> _volumes;

    [Token(Token = "0x4006A11")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<BetterPropagationVolume> _isolatedVolumes;

    [Token(Token = "0x4006A12")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<BetterPropagationVolume> _volumesBuffer;

    [Token(Token = "0x4006A13")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<BetterPropagationVolume> _volumesExtraBuffer;

    [Token(Token = "0x4006A14")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<BetterPropagationVolume> _playerRooms;

    [Token(Token = "0x4006A15")]
    [FieldOffset(Offset = "0x0")]
    private static bool _loggedCollider;

    [Token(Token = "0x4006A16")]
    [FieldOffset(Offset = "0x38")]
    private BetterPropagationGroups _propagationTree;

    [Token(Token = "0x600721C")]
    [Address(RVA = "0x21DEE40", Offset = "0x21DD840", VA = "0x1821DEE40")]
    [CanBeNull]
    public BetterPropagationVolume GetPlayerCurrentPropagationVolume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600721C token=0x600721C RVA=0x21DEE40");
    }

    [Token(Token = "0x600721D")]
    [Address(RVA = "0x21DF0A0", Offset = "0x21DDAA0", VA = "0x1821DF0A0")]
    public void AddPlayerCurrentPropagationVolume(BetterPropagationVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600721D token=0x600721D RVA=0x21DF0A0");
    }

    [Token(Token = "0x600721E")]
    [Address(RVA = "0x21DF1A0", Offset = "0x21DDBA0", VA = "0x1821DF1A0")]
    public void RemovePlayerCurrentVolume(BetterPropagationVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600721E token=0x600721E RVA=0x21DF1A0");
    }

    [Token(Token = "0x600721F")]
    [Address(RVA = "0x21DF220", Offset = "0x21DDC20", VA = "0x1821DF220")]
    public void RegisterVolume(BetterPropagationVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600721F token=0x600721F RVA=0x21DF220");
    }

    [Token(Token = "0x6007220")]
    [Address(RVA = "0x21DF290", Offset = "0x21DDC90", VA = "0x1821DF290")]
    public void RemoveVolume(BetterPropagationVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007220 token=0x6007220 RVA=0x21DF290");
    }

    [Token(Token = "0x6007221")]
    [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
    public void RegisterGroup(BetterPropagationGroups group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007221 token=0x6007221 RVA=0x72C160");
    }

    [Token(Token = "0x6007222")]
    [Address(RVA = "0x21DF310", Offset = "0x21DDD10", VA = "0x1821DF310")]
    public bool IsPlayersInDifferentVolumes(Player listenerPlayer, Player sourcePlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007222 token=0x6007222 RVA=0x21DF310");
    }

    [Token(Token = "0x6007223")]
    [Address(RVA = "0x21DF3A0", Offset = "0x21DDDA0", VA = "0x1821DF3A0")]
    private bool IsVolumesDifferent(List<BetterPropagationVolume> listenerVolumes, List<BetterPropagationVolume> sourceVolumes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007223 token=0x6007223 RVA=0x21DF3A0");
    }

    [Token(Token = "0x6007224")]
    [Address(RVA = "0x21DF580", Offset = "0x21DDF80", VA = "0x1821DF580")]
    public bool IsPositionsInDifferentVolume(Vector3 firstPos, Vector3 secondPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007224 token=0x6007224 RVA=0x21DF580");
    }

    [Token(Token = "0x6007225")]
    [Address(RVA = "0x21DF680", Offset = "0x21DE080", VA = "0x1821DF680")]
    public bool IsPlayerAndSourceInSameVolume(Vector3 sourcePos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007225 token=0x6007225 RVA=0x21DF680");
    }

    [Token(Token = "0x6007226")]
    [Address(RVA = "0x21DF6E0", Offset = "0x21DE0E0", VA = "0x1821DF6E0")]
    [CanBeNull]
    public BetterPropagationVolume GetVolumeByPosition(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007226 token=0x6007226 RVA=0x21DF6E0");
    }

    [Token(Token = "0x6007227")]
    [Address(RVA = "0x21DFA40", Offset = "0x21DE440", VA = "0x1821DFA40")]
    public List<BetterPropagationVolume> GetVolumesByPosition(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007227 token=0x6007227 RVA=0x21DFA40");
    }

    [Token(Token = "0x6007228")]
    [Address(RVA = "0x21DFE50", Offset = "0x21DE850", VA = "0x1821DFE50")]
    private void ValidatePropagationVolumes(Vector3 position, List<BetterPropagationVolume> volumesBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007228 token=0x6007228 RVA=0x21DFE50");
    }

    [Token(Token = "0x6007229")]
    [Address(RVA = "0x21E0100", Offset = "0x21DEB00", VA = "0x1821E0100")]
    private void ValidatePropagationVolumesConnections(Vector3 position, BetterPropagationVolume propagationVolume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007229 token=0x6007229 RVA=0x21E0100");
    }

    [Token(Token = "0x600722A")]
    [Address(RVA = "0x21E03A0", Offset = "0x21DEDA0", VA = "0x1821E03A0")]
    private void ValidateIsolatedPropagationVolumes(Vector3 position, List<BetterPropagationVolume> volumesBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600722A token=0x600722A RVA=0x21E03A0");
    }

    [Token(Token = "0x600722B")]
    [Address(RVA = "0x21E0640", Offset = "0x21DF040", VA = "0x1821E0640")]
    public List<BetterPropagationVolume> GetAdjustedAndIsolatedVolumes(Vector3 position, List<BetterPropagationVolume> volumesBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600722B token=0x600722B RVA=0x21E0640");
    }

    [Token(Token = "0x600722C")]
    [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
    public List<BetterPropagationVolume> GetIsolatedVolumes()
    {
        // Reimplemented token=0x0600722C nativeRVA=0x765DD0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._isolatedVolumes;
    }

    [Token(Token = "0x600722D")]
    [Address(RVA = "0x21E09D0", Offset = "0x21DF3D0", VA = "0x1821E09D0")]
    private void LogMissingColliderInVolume(string errorCaption, BetterPropagationVolume vol, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600722D token=0x600722D RVA=0x21E09D0");
    }

    [Token(Token = "0x600722E")]
    [Address(RVA = "0x21E1400", Offset = "0x21DFE00", VA = "0x1821E1400")]
    public PropagationVolumesManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600722E token=0x600722E RVA=0x21E1400");
    }
}
