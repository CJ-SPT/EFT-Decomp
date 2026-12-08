// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Unity.Mathematics;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A7D")]
public sealed class ObservedPlayerBatchTorsoReaction
{
    [Token(Token = "0x2002A7E")]
    public static class Shared
    {
        [Token(Token = "0x400EA9E")]
        public const float FORCE_DIVIDER = 2.4f;

        [Token(Token = "0x400EA9F")]
        public const float LATERAL_TO_DEGREES = 0.5f;

        [Token(Token = "0x400EAA0")]
        public const float MAX_COMBINED_SPINE_EULER = 6f;

        [Token(Token = "0x400EAA1")]
        public const float SETTLE_EPSILON = 0.02f;

        [Token(Token = "0x400EAA2")]
        public const float SPINE1_SHARE = 0.5f;

        [Token(Token = "0x400EAA3")]
        public const float SPINE1_ACTIVATION_EPSILON = 0.01f;

        [Token(Token = "0x400EAA4")]
        public const float HIT_WEAPON_COUNTER_SCALE = 2f;

        [Token(Token = "0x400EAA5")]
        public const float RECOIL_WEAPON_COUNTER_SCALE = 1.15f;

        [Token(Token = "0x400EAA6")]
        public const float WEAPON_POSITIONAL_RECOIL_SCALE = 0.4f;

        [Token(Token = "0x400EAA7")]
        public const float WEAPON_POSITIONAL_RECOIL_MAX = 0.028f;

        [Token(Token = "0x400EAA8")]
        public const float MAX_PELVIS_OFFSET_METERS = 0.035f;

        [Token(Token = "0x400EAA9")]
        public const float MAX_PELVIS_DOWN_METERS = 0.0125f;

        [Token(Token = "0x400EAAA")]
        public const float PELVIS_LATERAL_SCALE = 0.35f;

        [Token(Token = "0x400EAAB")]
        public const float PELVIS_SETTLE_EPSILON = 0.0004f;

        [Token(Token = "0x400EAAC")]
        public const float PELVIS_METERS_TO_PITCH_DEGREES = 50f;
    }

    [Token(Token = "0x2002A7F")]
    private static class Hit
    {
        [Token(Token = "0x400EAAD")]
        public const float DECAY_SPEED = 6f;

        [Token(Token = "0x400EAAE")]
        public const float DISPLAY_SMOOTH_TIME = 0.06f;

        [Token(Token = "0x400EAAF")]
        public const float FORCE_TO_DEGREES = 5.5f;

        [Token(Token = "0x400EAB0")]
        public const float MAX_CHANNEL_EULER = 6.5f;

        [Token(Token = "0x400EAB1")]
        public const float PELVIS_FORCE_TO_METERS = 0.03f;

        [Token(Token = "0x400EAB2")]
        public const float PELVIS_DECAY_SPEED = 6f;

        [Token(Token = "0x400EAB3")]
        public const float PELVIS_DISPLAY_SMOOTH_TIME = 0.06f;

        [Token(Token = "0x6010A1B")]
        [Address(RVA = "0xF76DB0", Offset = "0xF757B0", VA = "0x180F76DB0")]
        public static float GetBodyPartMultiplier(EBodyPart bodyPart)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A1B token=0x6010A1B RVA=0xF76DB0");
        }
    }

    [Token(Token = "0x2002A80")]
    private static class Recoil
    {
        [Token(Token = "0x400EAB4")]
        public const float DECAY_SPEED = 7f;

        [Token(Token = "0x400EAB5")]
        public const float DISPLAY_SMOOTH_TIME = 0.045f;

        [Token(Token = "0x400EAB6")]
        public const float ATTACK_DISPLAY_BLEND = 0.55f;

        [Token(Token = "0x400EAB7")]
        public const float FORCE_TO_DEGREES = 1.78125f;

        [Token(Token = "0x400EAB8")]
        public const float MAX_CHANNEL_EULER = 2.625f;

        [Token(Token = "0x400EAB9")]
        public const float WEAPON_FORCE_BACK_SCALE = 0.0038f;

        [Token(Token = "0x400EABA")]
        public const float WEAPON_FORCE_MIN = 0.09f;

        [Token(Token = "0x400EABB")]
        public const float WEAPON_FORCE_MAX = 1.05f;

        [Token(Token = "0x400EABC")]
        public const float PELVIS_FORCE_TO_METERS = 0.025f;

        [Token(Token = "0x400EABD")]
        public const float PELVIS_DECAY_SPEED = 4.5f;

        [Token(Token = "0x400EABE")]
        public const float PELVIS_DISPLAY_SMOOTH_TIME = 0.045f;

        [Token(Token = "0x400EABF")]
        public const float PELVIS_RETURN_HOLD_SECONDS = 0.045f;
    }

    [Token(Token = "0x2002A81")]
    private struct TorsoReactionChannel
    {
        [Token(Token = "0x400EAC0")]
        [FieldOffset(Offset = "0x0")]
        public float3 Target;

        [Token(Token = "0x400EAC1")]
        [FieldOffset(Offset = "0xC")]
        public float3 Display;

        [Token(Token = "0x400EAC2")]
        [FieldOffset(Offset = "0x18")]
        public float3 DisplayVelocity;

        [Token(Token = "0x1700284F")]
        public bool IsActive
        {
            [Token(Token = "0x6010A1C")]
            [Address(RVA = "0xF76E20", Offset = "0xF75820", VA = "0x180F76E20")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A1C token=0x6010A1C RVA=0xF76E20"); }
        }

        [Token(Token = "0x6010A1D")]
        [Address(RVA = "0xF76EA0", Offset = "0xF758A0", VA = "0x180F76EA0")]
        public bool IsAbove(float epsilon)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A1D token=0x6010A1D RVA=0xF76EA0");
        }

        [Token(Token = "0x6010A1E")]
        [Address(RVA = "0xF76F20", Offset = "0xF75920", VA = "0x180F76F20")]
        public void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A1E token=0x6010A1E RVA=0xF76F20");
        }

        [Token(Token = "0x6010A1F")]
        [Address(RVA = "0xF76FB0", Offset = "0xF759B0", VA = "0x180F76FB0")]
        public void ApplyImpulse(in float3 delta, float maxMagnitude, bool snapDisplay = true, float attackDisplayBlend = 0f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A1F token=0x6010A1F RVA=0xF76FB0");
        }

        [Token(Token = "0x6010A20")]
        [Address(RVA = "0xF771D0", Offset = "0xF75BD0", VA = "0x180F771D0")]
        public void Tick(float deltaTime, float decaySpeed, float smoothTime, float maxMagnitude)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A20 token=0x6010A20 RVA=0xF771D0");
        }
    }

    [Token(Token = "0x400EA95")]
    [FieldOffset(Offset = "0x10")]
    private TorsoReactionChannel _hit;

    [Token(Token = "0x400EA96")]
    [FieldOffset(Offset = "0x34")]
    private TorsoReactionChannel _recoil;

    [Token(Token = "0x400EA97")]
    [FieldOffset(Offset = "0x58")]
    private TorsoReactionChannel _hitPelvis;

    [Token(Token = "0x400EA98")]
    [FieldOffset(Offset = "0x7C")]
    private TorsoReactionChannel _recoilPelvis;

    [Token(Token = "0x400EA99")]
    [FieldOffset(Offset = "0xA0")]
    private float _recoilPelvisReturnHold;

    [Token(Token = "0x400EA9A")]
    [FieldOffset(Offset = "0xA4")]
    private bool _pendingSpineCleanup;

    [Token(Token = "0x400EA9B")]
    [FieldOffset(Offset = "0xA8")]
    private int _impulseFrame;

    [Token(Token = "0x400EA9C")]
    [FieldOffset(Offset = "0xAC")]
    private quaternion _spine3AnimBaseline;

    [Token(Token = "0x400EA9D")]
    [FieldOffset(Offset = "0xBC")]
    private quaternion _spine1AnimBaseline;

    [Token(Token = "0x17002849")]
    private bool HasActiveSpineReaction
    {
        [Token(Token = "0x6010A00")]
        [Address(RVA = "0xF74380", Offset = "0xF72D80", VA = "0x180F74380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A00 token=0x6010A00 RVA=0xF74380"); }
    }

    [Token(Token = "0x1700284A")]
    private bool HasActivePelvisReaction
    {
        [Token(Token = "0x6010A01")]
        [Address(RVA = "0xF743B0", Offset = "0xF72DB0", VA = "0x180F743B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A01 token=0x6010A01 RVA=0xF743B0"); }
    }

    [Token(Token = "0x1700284B")]
    private bool HasActiveReaction
    {
        [Token(Token = "0x6010A02")]
        [Address(RVA = "0xF743E0", Offset = "0xF72DE0", VA = "0x180F743E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A02 token=0x6010A02 RVA=0xF743E0"); }
    }

    [Token(Token = "0x1700284C")]
    public bool NeedsSpineReactionApply
    {
        [Token(Token = "0x6010A03")]
        [Address(RVA = "0xF74430", Offset = "0xF72E30", VA = "0x180F74430")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A03 token=0x6010A03 RVA=0xF74430"); }
    }

    [Token(Token = "0x1700284D")]
    public bool NeedsPelvisReactionApply
    {
        [Token(Token = "0x6010A04")]
        [Address(RVA = "0xF743B0", Offset = "0xF72DB0", VA = "0x180F743B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A04 token=0x6010A04 RVA=0xF743B0"); }
    }

    [Token(Token = "0x1700284E")]
    public bool NeedsReactionApply
    {
        [Token(Token = "0x6010A05")]
        [Address(RVA = "0xF74470", Offset = "0xF72E70", VA = "0x180F74470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A05 token=0x6010A05 RVA=0xF74470"); }
    }

    [Token(Token = "0x6010A06")]
    [Address(RVA = "0xF744D0", Offset = "0xF72ED0", VA = "0x180F744D0")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A06 token=0x6010A06 RVA=0xF744D0");
    }

    [Token(Token = "0x6010A07")]
    [Address(RVA = "0xF74530", Offset = "0xF72F30", VA = "0x180F74530")]
    public void ApplyShot(IWeapon weapon, Vector3 shotDirection, Transform bodyTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A07 token=0x6010A07 RVA=0xF74530");
    }

    [Token(Token = "0x6010A08")]
    [Address(RVA = "0xF74970", Offset = "0xF73370", VA = "0x180F74970")]
    public void ApplyHit(Vector3 worldForce, EBodyPart bodyPart, Transform bodyTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A08 token=0x6010A08 RVA=0xF74970");
    }

    [Token(Token = "0x6010A09")]
    [Address(RVA = "0xF74CE0", Offset = "0xF736E0", VA = "0x180F74CE0")]
    public void TickDecay(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A09 token=0x6010A09 RVA=0xF74CE0");
    }

    [Token(Token = "0x6010A0A")]
    [Address(RVA = "0xF75030", Offset = "0xF73A30", VA = "0x180F75030")]
    public float GetCombinedDisplayPitchDegrees()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A0A token=0x6010A0A RVA=0xF75030");
    }

    [Token(Token = "0x6010A0B")]
    [Address(RVA = "0xF75050", Offset = "0xF73A50", VA = "0x180F75050")]
    public bool TryGetWeaponCounterRootRotation(out Quaternion counterRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A0B token=0x6010A0B RVA=0xF75050");
    }

    [Token(Token = "0x6010A0C")]
    [Address(RVA = "0xF75290", Offset = "0xF73C90", VA = "0x180F75290")]
    public bool TryBuildFrameInput(
        PlayerBones bones,
        Transform leftThigh,
        Transform leftCalf,
        Transform leftFoot,
        Transform rightThigh,
        Transform rightCalf,
        Transform rightFoot,
        out ObservedPlayerBodyReactionFrameInput frameInput
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A0C token=0x6010A0C RVA=0xF75290");
    }

    [Token(Token = "0x6010A0D")]
    [Address(RVA = "0xF762F0", Offset = "0xF74CF0", VA = "0x180F762F0")]
    public void ConfirmSpineApplied(in float3 appliedEuler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A0D token=0x6010A0D RVA=0xF762F0");
    }

    [Token(Token = "0x6010A0E")]
    [Address(RVA = "0xF76340", Offset = "0xF74D40", VA = "0x180F76340")]
    private float3 GetDisplayEuler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A0E token=0x6010A0E RVA=0xF76340");
    }

    [Token(Token = "0x6010A0F")]
    [Address(RVA = "0xF76420", Offset = "0xF74E20", VA = "0x180F76420")]
    private float3 GetPelvisDisplayOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A0F token=0x6010A0F RVA=0xF76420");
    }

    [Token(Token = "0x6010A10")]
    [Address(RVA = "0xF76560", Offset = "0xF74F60", VA = "0x180F76560")]
    private static float3 GetChannelBendForWeaponCounter(in float3 spineDisplay, in float3 pelvisDisplay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A10 token=0x6010A10 RVA=0xF76560");
    }

    [Token(Token = "0x6010A11")]
    [Address(RVA = "0xF765C0", Offset = "0xF74FC0", VA = "0x180F765C0")]
    private void ApplyRecoilPelvisImpulse(in float3 xzDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A11 token=0x6010A11 RVA=0xF765C0");
    }

    [Token(Token = "0x6010A12")]
    [Address(RVA = "0xF766B0", Offset = "0xF750B0", VA = "0x180F766B0")]
    private void TickRecoilPelvis(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A12 token=0x6010A12 RVA=0xF766B0");
    }

    [Token(Token = "0x6010A13")]
    [Address(RVA = "0xF76870", Offset = "0xF75270", VA = "0x180F76870")]
    private static float3 FinalizeRecoilPelvisOffset(in float3 offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A13 token=0x6010A13 RVA=0xF76870");
    }

    [Token(Token = "0x6010A14")]
    [Address(RVA = "0xF769A0", Offset = "0xF753A0", VA = "0x180F769A0")]
    private void SnapIfSettled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A14 token=0x6010A14 RVA=0xF769A0");
    }

    [Token(Token = "0x6010A15")]
    [Address(RVA = "0xF76A60", Offset = "0xF75460", VA = "0x180F76A60")]
    private static float3 LocalForceToEulerDelta(in float3 localForce, float forceToDegrees)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A15 token=0x6010A15 RVA=0xF76A60");
    }

    [Token(Token = "0x6010A16")]
    [Address(RVA = "0xF76A90", Offset = "0xF75490", VA = "0x180F76A90")]
    private static float3 LocalForceToRecoilSpineEulerDelta(in float3 localForce, float forceToDegrees)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A16 token=0x6010A16 RVA=0xF76A90");
    }

    [Token(Token = "0x6010A17")]
    [Address(RVA = "0xF76AD0", Offset = "0xF754D0", VA = "0x180F76AD0")]
    private static float3 LocalForceToPelvisDelta(in float3 localForce, float forceToMeters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A17 token=0x6010A17 RVA=0xF76AD0");
    }

    [Token(Token = "0x6010A18")]
    [Address(RVA = "0xF76B10", Offset = "0xF75510", VA = "0x180F76B10")]
    private static float3 GetSpine1Euler(in float3 euler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A18 token=0x6010A18 RVA=0xF76B10");
    }

    [Token(Token = "0x6010A19")]
    [Address(RVA = "0xF76BD0", Offset = "0xF755D0", VA = "0x180F76BD0")]
    private static float3 SmoothDamp(float3 current, float3 target, ref float3 velocity, float smoothTime, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A19 token=0x6010A19 RVA=0xF76BD0");
    }

    [Token(Token = "0x6010A1A")]
    [Address(RVA = "0xF76D40", Offset = "0xF75740", VA = "0x180F76D40")]
    public ObservedPlayerBatchTorsoReaction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A1A token=0x6010A1A RVA=0xF76D40");
    }
}
