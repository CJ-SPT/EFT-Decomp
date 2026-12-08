// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Animations;
using EFT.Animations.NewRecoil;
using EFT.Animations.Recoil;
using EFT.InventoryLogic;
using FitstPersonAnimations.WeaponAnimation.Effectors.Recoil;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000B7B")]
public class ShotEffector : IEffector
{
    [Serializable]
    [Token(Token = "0x2000B7C")]
    public class RecoilShotVal
    {
        [Token(Token = "0x40044F0")]
        [FieldOffset(Offset = "0x10")]
        public ComponentType FromAxis;

        [Token(Token = "0x40044F1")]
        [FieldOffset(Offset = "0x14")]
        public Target ProcessType;

        [Token(Token = "0x40044F2")]
        [FieldOffset(Offset = "0x18")]
        public ComponentType ToAxis;

        [Token(Token = "0x40044F3")]
        [FieldOffset(Offset = "0x1C")]
        public float IntensityMultiplicator;

        [Token(Token = "0x40044F4")]
        [FieldOffset(Offset = "0x20")]
        private IRecoilShotEffect _recoilShotEffectTarget;

        [Token(Token = "0x40044F5")]
        [FieldOffset(Offset = "0x28")]
        private int _component;

        [Token(Token = "0x40044F6")]
        [FieldOffset(Offset = "0x2C")]
        private int _from;

        [Token(Token = "0x6005180")]
        [Address(RVA = "0x1E94780", Offset = "0x1E93180", VA = "0x181E94780")]
        public void Initialize(IRecoilShotEffect recoilShotEffect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005180 token=0x6005180 RVA=0x1E94780");
        }

        [Token(Token = "0x6005181")]
        [Address(RVA = "0x1E947F0", Offset = "0x1E931F0", VA = "0x181E947F0")]
        public void Process(Vector3 rnd)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005181 token=0x6005181 RVA=0x1E947F0");
        }

        [Token(Token = "0x6005182")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public RecoilShotVal()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005182 token=0x6005182 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40044E5")]
    [FieldOffset(Offset = "0x10")]
    public RecoilPipelineType RecoilPipeline;

    [Token(Token = "0x40044E6")]
    [FieldOffset(Offset = "0x18")]
    public OldRecoilShotEffect OldShotRecoil;

    [Token(Token = "0x40044E7")]
    [FieldOffset(Offset = "0x20")]
    public NewRecoilShotEffect NewShotRecoil;

    [Token(Token = "0x40044E8")]
    [FieldOffset(Offset = "0x28")]
    private IRecoilShotEffect _currentRecoilEffect;

    [Token(Token = "0x40044E9")]
    [FieldOffset(Offset = "0x30")]
    private Player.FirearmController _firearmController;

    [Token(Token = "0x40044EA")]
    private const float RECOIL_SUPPRESSION_FACTOR = 0.1f;

    [Token(Token = "0x40044EB")]
    [FieldOffset(Offset = "0x38")]
    private IWeapon _weapon;

    [Token(Token = "0x40044EC")]
    [FieldOffset(Offset = "0x40")]
    private Weapon _mainWeaponInHands;

    [Token(Token = "0x40044ED")]
    [FieldOffset(Offset = "0x48")]
    private GlobalConfiguration.AimingConfiguration _aimingConfig;

    [Token(Token = "0x40044EE")]
    [FieldOffset(Offset = "0x50")]
    private SkillManager.WeaponBuffsInfo _buffs;

    [Token(Token = "0x40044EF")]
    [FieldOffset(Offset = "0x58")]
    private int _pose;

    [Token(Token = "0x17000C9E")]
    public IRecoilShotEffect CurrentRecoilEffect
    {
        [Token(Token = "0x6005170")]
        [Address(RVA = "0x1E93620", Offset = "0x1E92020", VA = "0x181E93620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005170 token=0x6005170 RVA=0x1E93620"); }
        [Token(Token = "0x6005171")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005171 token=0x6005171 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17000C9F")]
    private GlobalConfiguration.AimingConfiguration AimingConfig
    {
        [Token(Token = "0x6005172")]
        [Address(RVA = "0x1E93740", Offset = "0x1E92140", VA = "0x181E93740")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005172 token=0x6005172 RVA=0x1E93740"); }
    }

    [Token(Token = "0x17000CA0")]
    public int Pose
    {
        [Token(Token = "0x6005173")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        get
        {
            // Reimplemented token=0x06005173 nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pose;
        }
        [Token(Token = "0x6005174")]
        [Address(RVA = "0x1E93820", Offset = "0x1E92220", VA = "0x181E93820")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005174 token=0x6005174 RVA=0x1E93820"); }
    }

    [Token(Token = "0x6005175")]
    [Address(RVA = "0xEE44C0", Offset = "0xEE2EC0", VA = "0x180EE44C0")]
    public float ConvertFromTaxanomy(float f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005175 token=0x6005175 RVA=0xEE44C0");
    }

    [Token(Token = "0x6005176")]
    [Address(RVA = "0x1E939F0", Offset = "0x1E923F0", VA = "0x181E939F0", Slot = "4")]
    public void Initialize(PlayerSpring playerSpring)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005176 token=0x6005176 RVA=0x1E939F0");
    }

    [Token(Token = "0x6005177")]
    [Address(RVA = "0x1E93C10", Offset = "0x1E92610", VA = "0x181E93C10", Slot = "5")]
    public void Process(float str = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005177 token=0x6005177 RVA=0x1E93C10");
    }

    [Token(Token = "0x6005178")]
    [Address(RVA = "0x1E93C80", Offset = "0x1E92680", VA = "0x181E93C80")]
    internal void SubscribeToWeapon(
        IWeapon activeWeapon,
        SkillManager.WeaponBuffsInfo buffInfo,
        Weapon mainWeaponInHands,
        Player.FirearmController firearms
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005178 token=0x6005178 RVA=0x1E93C80");
    }

    [Token(Token = "0x6005179")]
    [Address(RVA = "0x1E94100", Offset = "0x1E92B00", VA = "0x181E94100")]
    private float RecoilDelta()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005179 token=0x6005179 RVA=0x1E94100");
    }

    [Token(Token = "0x600517A")]
    [Address(RVA = "0x1E941A0", Offset = "0x1E92BA0", VA = "0x181E941A0")]
    public void OnWeaponParametersChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600517A token=0x600517A RVA=0x1E941A0");
    }

    [Token(Token = "0x600517B")]
    [Address(RVA = "0x1E943D0", Offset = "0x1E92DD0", VA = "0x181E943D0", Slot = "6")]
    public string DebugOutput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600517B token=0x600517B RVA=0x1E943D0");
    }

    [Token(Token = "0x600517C")]
    [Address(RVA = "0x1E94410", Offset = "0x1E92E10", VA = "0x181E94410")]
    public void SetOldRecoilMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600517C token=0x600517C RVA=0x1E94410");
    }

    [Token(Token = "0x600517D")]
    [Address(RVA = "0x1E94490", Offset = "0x1E92E90", VA = "0x181E94490")]
    public void SetNewRecoilMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600517D token=0x600517D RVA=0x1E94490");
    }

    [Token(Token = "0x600517E")]
    [Address(RVA = "0x1E94510", Offset = "0x1E92F10", VA = "0x181E94510")]
    public void CalculateRecoilParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600517E token=0x600517E RVA=0x1E94510");
    }

    [Token(Token = "0x600517F")]
    [Address(RVA = "0x1E946D0", Offset = "0x1E930D0", VA = "0x181E946D0")]
    public ShotEffector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600517F token=0x600517F RVA=0x1E946D0");
    }
}
