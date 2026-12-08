// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BED")]
public class SpeedLimiter
{
    [Serializable]
    [Token(Token = "0x2001BEE")]
    public struct PlayerStateLimits
    {
        [Token(Token = "0x400A358")]
        [FieldOffset(Offset = "0x0")]
        public float MinSpeed;

        [Token(Token = "0x400A359")]
        [FieldOffset(Offset = "0x4")]
        public float MaxSpeed;

        [Token(Token = "0x600B970")]
        [Address(RVA = "0x8AEBF0", Offset = "0x8AD5F0", VA = "0x1808AEBF0")]
        public void Serialize(NetworkWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B970 token=0x600B970 RVA=0x8AEBF0");
        }

        [Token(Token = "0x600B971")]
        [Address(RVA = "0x8AECD0", Offset = "0x8AD6D0", VA = "0x1808AECD0")]
        public void Deserialize(NetworkReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B971 token=0x600B971 RVA=0x8AECD0");
        }
    }

    [Serializable]
    [Token(Token = "0x2001BEF")]
    public class Config
    {
        [Token(Token = "0x400A35A")]
        [FieldOffset(Offset = "0x10")]
        public PlayerStateLimits DefaultPlayerStateLimits;

        [Token(Token = "0x400A35B")]
        [FieldOffset(Offset = "0x18")]
        public Dictionary<EPlayerState, PlayerStateLimits> PlayerStateLimits;

        [Token(Token = "0x600B972")]
        [Address(RVA = "0x8AED60", Offset = "0x8AD760", VA = "0x1808AED60")]
        public void Serialize(NetworkWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B972 token=0x600B972 RVA=0x8AED60");
        }

        [Token(Token = "0x600B973")]
        [Address(RVA = "0x8AEDA0", Offset = "0x8AD7A0", VA = "0x1808AEDA0")]
        public void Deserialize(NetworkReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B973 token=0x600B973 RVA=0x8AEDA0");
        }

        [Token(Token = "0x600B974")]
        [Address(RVA = "0x8AEE40", Offset = "0x8AD840", VA = "0x1808AEE40")]
        public Config()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B974 token=0x600B974 RVA=0x8AEE40");
        }
    }

    [Token(Token = "0x400A350")]
    [FieldOffset(Offset = "0x0")]
    private static readonly PlayerStateLimits _runSpeedLimit;

    [Token(Token = "0x400A351")]
    [FieldOffset(Offset = "0x8")]
    private static readonly PlayerStateLimits _sprintSpeedLimit;

    [Token(Token = "0x400A352")]
    [FieldOffset(Offset = "0x10")]
    private static readonly PlayerStateLimits _idleSpeedLimit;

    [Token(Token = "0x400A353")]
    [FieldOffset(Offset = "0x18")]
    public static readonly Config DefaultSpeedLimits;

    [Token(Token = "0x400A354")]
    [FieldOffset(Offset = "0x10")]
    private Config _config;

    [Token(Token = "0x400A355")]
    [FieldOffset(Offset = "0x18")]
    private int _maxStrengthLevel;

    [Token(Token = "0x400A356")]
    [FieldOffset(Offset = "0x1C")]
    private float _speed;

    [Token(Token = "0x400A357")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<float> m_OnSpeedChanged;

    [Token(Token = "0x17001BE8")]
    public float Speed
    {
        [Token(Token = "0x600B963")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
        get
        {
            // Reimplemented token=0x0600B963 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._speed;
        }
        [Token(Token = "0x600B964")]
        [Address(RVA = "0x8ADD20", Offset = "0x8AC720", VA = "0x1808ADD20")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B964 token=0x600B964 RVA=0x8ADD20"); }
    }

    [Token(Token = "0x14000212")]
    public event Action<float> OnSpeedChanged
    {
        [Token(Token = "0x600B965")]
        [Address(RVA = "0x8ADD70", Offset = "0x8AC770", VA = "0x1808ADD70")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B965 token=0x600B965 RVA=0x8ADD70"); }
        [Token(Token = "0x600B966")]
        [Address(RVA = "0x8ADE80", Offset = "0x8AC880", VA = "0x1808ADE80")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B966 token=0x600B966 RVA=0x8ADE80"); }
    }

    [Token(Token = "0x600B967")]
    [Address(RVA = "0x8ADF90", Offset = "0x8AC990", VA = "0x1808ADF90")]
    public SpeedLimiter(Config config, int maxStrengthLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B967 token=0x600B967 RVA=0x8ADF90");
    }

    [Token(Token = "0x600B968")]
    [Address(RVA = "0x8ADFF0", Offset = "0x8AC9F0", VA = "0x1808ADFF0")]
    private PlayerStateLimits GetPlayerStateConfig(EPlayerState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B968 token=0x600B968 RVA=0x8ADFF0");
    }

    [Token(Token = "0x600B969")]
    [Address(RVA = "0x8AE0D0", Offset = "0x8ACAD0", VA = "0x1808AE0D0")]
    protected float GetSpeed(EPlayerState state, int strengthLevel, float walkSpeedLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B969 token=0x600B969 RVA=0x8AE0D0");
    }

    [Token(Token = "0x600B96A")]
    [Address(RVA = "0x8AE2B0", Offset = "0x8ACCB0", VA = "0x1808AE2B0", Slot = "4")]
    public virtual void Update(EPlayerState state, int strengthLevel, float walkSpeedLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B96A token=0x600B96A RVA=0x8AE2B0");
    }

    [Token(Token = "0x600B96B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public virtual void Update(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B96B token=0x600B96B RVA=0x6C2000");
    }

    [Token(Token = "0x600B96C")]
    [Address(RVA = "0x8AE310", Offset = "0x8ACD10", VA = "0x1808AE310")]
    public static float CalculateDistance(Vector3 from, Vector3 to, bool skipY = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B96C token=0x600B96C RVA=0x8AE310");
    }

    [Token(Token = "0x600B96D")]
    [Address(RVA = "0x8AE3F0", Offset = "0x8ACDF0", VA = "0x1808AE3F0")]
    public static float CalculateSqrDistance(Vector3 from, Vector3 to, bool skipY = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B96D token=0x600B96D RVA=0x8AE3F0");
    }

    [Token(Token = "0x600B96E")]
    [Address(RVA = "0x8AE450", Offset = "0x8ACE50", VA = "0x1808AE450")]
    public static float CalculateSpeed(float distance, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B96E token=0x600B96E RVA=0x8AE450");
    }

    [Token(Token = "0x600B96F")]
    [Address(RVA = "0x8AE4A0", Offset = "0x8ACEA0", VA = "0x1808AE4A0")]
    static SpeedLimiter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B96F token=0x600B96F RVA=0x8AE4A0");
    }
}
