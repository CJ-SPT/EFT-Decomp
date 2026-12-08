// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AnimationEventSystem;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using RootMotion.FinalIK;
using UnityEngine;

[Token(Token = "0x2000C6F")]
public class MenuPlayerPoser : MonoBehaviour, IEventsConsumer
{
    [Token(Token = "0x2000C70")]
    private enum EMenuPlayerAnimationType
    {
        [Token(Token = "0x4004A60")]
        Idle,

        [Token(Token = "0x4004A61")]
        RandomAnimation,

        [Token(Token = "0x4004A62")]
        WeaponAnimation,

        [Token(Token = "0x4004A63")]
        GestureAnimation,
    }

    [Token(Token = "0x2000C71")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4004A64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action<IAnimator> _003C0_003E__TriggerLook;

        [Token(Token = "0x4004A65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action<IAnimator> _003C1_003E__TriggerCheckChamber;

        [Token(Token = "0x4004A66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Action<IAnimator> _003C2_003E__TriggerCheckAmmo;

        [Token(Token = "0x4004A67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Action<IAnimator> _003C3_003E__TriggerReload;
    }

    [Serializable]
    [Token(Token = "0x2000C72")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4004A68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4004A69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<GripPose, bool> _003C_003E9__54_0;

        [Token(Token = "0x4004A6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<GripPose, bool> _003C_003E9__54_1;

        [Token(Token = "0x4004A6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<GripPose, bool> _003C_003E9__54_3;

        [Token(Token = "0x4004A6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<GripPose, bool> _003C_003E9__54_4;

        [Token(Token = "0x4004A6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<GripPose, bool> _003C_003E9__54_5;

        [Token(Token = "0x4004A6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<GripPose, bool> _003C_003E9__54_6;

        [Token(Token = "0x4004A6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<EInteraction, bool> _003C_003E9__108_0;

        [Token(Token = "0x6005722")]
        [Address(RVA = "0x1F10010", Offset = "0x1F0EA10", VA = "0x181F10010")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005722 token=0x6005722 RVA=0x1F10010");
        }

        [Token(Token = "0x6005723")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005723 token=0x6005723 RVA=0x6C2000");
        }

        [Token(Token = "0x6005724")]
        [Address(RVA = "0x1F100B0", Offset = "0x1F0EAB0", VA = "0x181F100B0")]
        internal bool _003CUpdatePersonGrip_003Eb__54_0(GripPose x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005724 token=0x6005724 RVA=0x1F100B0");
        }

        [Token(Token = "0x6005725")]
        [Address(RVA = "0x1F100D0", Offset = "0x1F0EAD0", VA = "0x181F100D0")]
        internal bool _003CUpdatePersonGrip_003Eb__54_1(GripPose x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005725 token=0x6005725 RVA=0x1F100D0");
        }

        [Token(Token = "0x6005726")]
        [Address(RVA = "0x1F100F0", Offset = "0x1F0EAF0", VA = "0x181F100F0")]
        internal bool _003CUpdatePersonGrip_003Eb__54_3(GripPose x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005726 token=0x6005726 RVA=0x1F100F0");
        }

        [Token(Token = "0x6005727")]
        [Address(RVA = "0x1F10110", Offset = "0x1F0EB10", VA = "0x181F10110")]
        internal bool _003CUpdatePersonGrip_003Eb__54_4(GripPose x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005727 token=0x6005727 RVA=0x1F10110");
        }

        [Token(Token = "0x6005728")]
        [Address(RVA = "0x1F10130", Offset = "0x1F0EB30", VA = "0x181F10130")]
        internal bool _003CUpdatePersonGrip_003Eb__54_5(GripPose x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005728 token=0x6005728 RVA=0x1F10130");
        }

        [Token(Token = "0x6005729")]
        [Address(RVA = "0x1F10150", Offset = "0x1F0EB50", VA = "0x181F10150")]
        internal bool _003CUpdatePersonGrip_003Eb__54_6(GripPose x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005729 token=0x6005729 RVA=0x1F10150");
        }

        [Token(Token = "0x600572A")]
        [Address(RVA = "0x1F10170", Offset = "0x1F0EB70", VA = "0x181F10170")]
        internal bool _003C_002Ector_003Eb__108_0(EInteraction g)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600572A token=0x600572A RVA=0x1F10170");
        }
    }

    [Token(Token = "0x4004A3E")]
    private const int MIN_AMMO_COUNT = 2;

    [Token(Token = "0x4004A3F")]
    private const int MAX_AMMO_COUNT = 10;

    [Token(Token = "0x4004A40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public LimbIK[] Limbs;

    [Token(Token = "0x4004A41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public PlayerBones PBones;

    [Token(Token = "0x4004A42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public TwistRelax[] Twists;

    [Token(Token = "0x4004A43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public HandPoser LeftHandPoser;

    [Token(Token = "0x4004A44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public HandPoser RightHandPoser;

    [Token(Token = "0x4004A45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public GameObject BottomShadow;

    [Token(Token = "0x4004A46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private bool _initialized;

    [Token(Token = "0x4004A47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private Transform[] _markers;

    [Token(Token = "0x4004A48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly Transform[] _gripReferences;

    [Token(Token = "0x4004A49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private HandPoser[] _handPosers;

    [Token(Token = "0x4004A4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private Quaternion _ikRotation;

    [Token(Token = "0x4004A4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private Vector3 _ikPosition;

    [Token(Token = "0x4004A4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private Transform[] _elbowBends;

    [Token(Token = "0x4004A4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private IAnimator _weaponAnimator;

    [Token(Token = "0x4004A4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private int _randomAnimationsCount;

    [Token(Token = "0x4004A4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    private bool _patrolDelayed;

    [Token(Token = "0x4004A50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA5")]
    private bool _canReload;

    [Token(Token = "0x4004A51")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA6")]
    private bool _canCheckChamber;

    [Token(Token = "0x4004A52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private int _ammoToLoad;

    [Token(Token = "0x4004A53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    private int _weaponAnimationType;

    [Token(Token = "0x4004A54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private EInteraction _gestureAnimationType;

    [Token(Token = "0x4004A55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private AnimationEventsEmitter _animEventEmitter;

    [Token(Token = "0x4004A56")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private List<IEventsConsumer> _eventConsumers;

    [Token(Token = "0x4004A57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private IWeaponGripPose[] _grips;

    [Token(Token = "0x4004A58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private GripBlender _blender;

    [Token(Token = "0x4004A59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Player.ValueBlender _crutchBlender;

    [Token(Token = "0x4004A5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private List<EInteraction> _gestures;

    [Token(Token = "0x4004A5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private List<(int Parameter, Action<IAnimator> AnimateAction)> _weaponAnimations;

    [Token(Token = "0x4004A5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool _animate;

    [Token(Token = "0x4004A5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF1")]
    private bool _enableWeaponPatrol;

    [Token(Token = "0x4004A5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private Animator PlayerAnimatorController__BackingField;

    [Token(Token = "0x17000D4A")]
    public Animator PlayerAnimatorController
    {
        [Token(Token = "0x60056D8")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060056D8 nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerAnimatorController__BackingField;
        }
        [Token(Token = "0x60056D9")]
        [Address(RVA = "0x722FB0", Offset = "0x7219B0", VA = "0x180722FB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056D9 token=0x60056D9 RVA=0x722FB0"); }
    }

    [Token(Token = "0x17000D4B")]
    private bool Patrol
    {
        [Token(Token = "0x60056DA")]
        [Address(RVA = "0x1F0B670", Offset = "0x1F0A070", VA = "0x181F0B670")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056DA token=0x60056DA RVA=0x1F0B670"); }
    }

    [Token(Token = "0x17000D4C")]
    private static int RandomAmmoCount
    {
        [Token(Token = "0x60056DB")]
        [Address(RVA = "0x1F0B7B0", Offset = "0x1F0A1B0", VA = "0x181F0B7B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056DB token=0x60056DB RVA=0x1F0B7B0"); }
    }

    [Token(Token = "0x60056DC")]
    [Address(RVA = "0x1F0B800", Offset = "0x1F0A200", VA = "0x181F0B800")]
    public void Init(Animator playerAnimatorController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056DC token=0x60056DC RVA=0x1F0B800");
    }

    [Token(Token = "0x60056DD")]
    [Address(RVA = "0x1F0BAB0", Offset = "0x1F0A4B0", VA = "0x181F0BAB0")]
    public void SetWeaponPatrol(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056DD token=0x60056DD RVA=0x1F0BAB0");
    }

    [Token(Token = "0x60056DE")]
    [Address(RVA = "0x1F0BB60", Offset = "0x1F0A560", VA = "0x181F0BB60")]
    public void ChangeWeapon(
        [CanBeNull] AnimationEventsEmitter eventsEmitter,
        [CanBeNull] IAnimator animator,
        [CanBeNull] TransformLinks links,
        bool canReload,
        bool canCheckChamber,
        bool animate = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056DE token=0x60056DE RVA=0x1F0BB60");
    }

    [Token(Token = "0x60056DF")]
    [Address(RVA = "0x1F0C7D0", Offset = "0x1F0B1D0", VA = "0x181F0C7D0")]
    public void OnWeaponOperationStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056DF token=0x60056DF RVA=0x1F0C7D0");
    }

    [Token(Token = "0x60056E0")]
    [Address(RVA = "0x1F0C990", Offset = "0x1F0B390", VA = "0x181F0C990")]
    public void OnWeaponOperationEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056E0 token=0x60056E0 RVA=0x1F0C990");
    }

    [Token(Token = "0x60056E1")]
    [Address(RVA = "0x1F0CA20", Offset = "0x1F0B420", VA = "0x181F0CA20")]
    public void ForceWeaponIdleState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056E1 token=0x60056E1 RVA=0x1F0CA20");
    }

    [Token(Token = "0x60056E2")]
    [Address(RVA = "0x1F0CA90", Offset = "0x1F0B490", VA = "0x181F0CA90")]
    public void OnRandomizeAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056E2 token=0x60056E2 RVA=0x1F0CA90");
    }

    [Token(Token = "0x60056E3")]
    [Address(RVA = "0x1F0CD70", Offset = "0x1F0B770", VA = "0x181F0CD70")]
    private void TurnOffLights()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056E3 token=0x60056E3 RVA=0x1F0CD70");
    }

    [Token(Token = "0x60056E4")]
    [Address(RVA = "0x1F0CEB0", Offset = "0x1F0B8B0", VA = "0x181F0CEB0")]
    private void StartHandsAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056E4 token=0x60056E4 RVA=0x1F0CEB0");
    }

    [Token(Token = "0x60056E5")]
    [Address(RVA = "0x1F0CF80", Offset = "0x1F0B980", VA = "0x181F0CF80")]
    private void Gesture(EInteraction index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056E5 token=0x60056E5 RVA=0x1F0CF80");
    }

    [Token(Token = "0x60056E6")]
    [Address(RVA = "0x1F0D210", Offset = "0x1F0BC10", VA = "0x181F0D210")]
    private void OneAmmoLoaded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056E6 token=0x60056E6 RVA=0x1F0D210");
    }

    [Token(Token = "0x60056E7")]
    [Address(RVA = "0x1F0D3A0", Offset = "0x1F0BDA0", VA = "0x181F0D3A0")]
    private void OnWeaponIdleStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056E7 token=0x60056E7 RVA=0x1F0D3A0");
    }

    [Token(Token = "0x60056E8")]
    [Address(RVA = "0x1F0D440", Offset = "0x1F0BE40", VA = "0x181F0D440")]
    private void AnimatorEventHandler(int functionNameHash, AnimationEventParameter parameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056E8 token=0x60056E8 RVA=0x1F0D440");
    }

    [Token(Token = "0x60056E9")]
    [Address(RVA = "0x1F0D4C0", Offset = "0x1F0BEC0", VA = "0x181F0D4C0")]
    private void UpdatePersonGrip([Optional] TransformLinks transforms)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056E9 token=0x60056E9 RVA=0x1F0D4C0");
    }

    [Token(Token = "0x60056EA")]
    [Address(RVA = "0x1F0E610", Offset = "0x1F0D010", VA = "0x181F0E610")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056EA token=0x60056EA RVA=0x1F0E610");
    }

    [Token(Token = "0x60056EB")]
    [Address(RVA = "0x1F0F6F0", Offset = "0x1F0E0F0", VA = "0x181F0F6F0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056EB token=0x60056EB RVA=0x1F0F6F0");
    }

    [Token(Token = "0x60056EC")]
    [Address(RVA = "0x1F0F700", Offset = "0x1F0E100", VA = "0x181F0F700")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056EC token=0x60056EC RVA=0x1F0F700");
    }

    [Token(Token = "0x60056ED")]
    [Address(RVA = "0x1F0F7A0", Offset = "0x1F0E1A0", VA = "0x181F0F7A0", Slot = "4")]
    private void IEventsConsumer_002EOnAddAmmoInChamber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056ED token=0x60056ED RVA=0x1F0F7A0");
    }

    [Token(Token = "0x60056EE")]
    [Address(RVA = "0x1F0F7A0", Offset = "0x1F0E1A0", VA = "0x181F0F7A0", Slot = "5")]
    private void IEventsConsumer_002EOnAddAmmoInMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056EE token=0x60056EE RVA=0x1F0F7A0");
    }

    [Token(Token = "0x60056EF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    private void IEventsConsumer_002EOnArm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056EF token=0x60056EF RVA=0x6C2000");
    }

    [Token(Token = "0x60056F0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    private void IEventsConsumer_002EOnCook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056F0 token=0x60056F0 RVA=0x6C2000");
    }

    [Token(Token = "0x60056F1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    private void IEventsConsumer_002EOnDelAmmoChamber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056F1 token=0x60056F1 RVA=0x6C2000");
    }

    [Token(Token = "0x60056F2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    private void IEventsConsumer_002EOnDelAmmoFromMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056F2 token=0x60056F2 RVA=0x6C2000");
    }

    [Token(Token = "0x60056F3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    private void IEventsConsumer_002EOnDisarm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056F3 token=0x60056F3 RVA=0x6C2000");
    }

    [Token(Token = "0x60056F4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    private void IEventsConsumer_002EOnFireEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056F4 token=0x60056F4 RVA=0x6C2000");
    }

    [Token(Token = "0x60056F5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    private void IEventsConsumer_002EOnFiringBullet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056F5 token=0x60056F5 RVA=0x6C2000");
    }

    [Token(Token = "0x60056F6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    private void IEventsConsumer_002EOnFoldOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056F6 token=0x60056F6 RVA=0x6C2000");
    }

    [Token(Token = "0x60056F7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    private void IEventsConsumer_002EOnFoldOn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056F7 token=0x60056F7 RVA=0x6C2000");
    }

    [Token(Token = "0x60056F8")]
    [Address(RVA = "0x1F0D3A0", Offset = "0x1F0BDA0", VA = "0x181F0D3A0", Slot = "15")]
    private void IEventsConsumer_002EOnIdleStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056F8 token=0x60056F8 RVA=0x1F0D3A0");
    }

    [Token(Token = "0x60056F9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "18")]
    private void IEventsConsumer_002EOnMagHide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056F9 token=0x60056F9 RVA=0x6C2000");
    }

    [Token(Token = "0x60056FA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    private void IEventsConsumer_002EOnMagIn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056FA token=0x60056FA RVA=0x6C2000");
    }

    [Token(Token = "0x60056FB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    private void IEventsConsumer_002EOnMagOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056FB token=0x60056FB RVA=0x6C2000");
    }

    [Token(Token = "0x60056FC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    private void IEventsConsumer_002EOnMagShow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056FC token=0x60056FC RVA=0x6C2000");
    }

    [Token(Token = "0x60056FD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    private void IEventsConsumer_002EOnMessageName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056FD token=0x60056FD RVA=0x6C2000");
    }

    [Token(Token = "0x60056FE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    private void IEventsConsumer_002EOnMalfunctionOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056FE token=0x60056FE RVA=0x6C2000");
    }

    [Token(Token = "0x60056FF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
    private void IEventsConsumer_002EOnModChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060056FF token=0x60056FF RVA=0x6C2000");
    }

    [Token(Token = "0x6005700")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    private void IEventsConsumer_002EOnOffBoltCatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005700 token=0x6005700 RVA=0x6C2000");
    }

    [Token(Token = "0x6005701")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "26")]
    private void IEventsConsumer_002EOnOnBoltCatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005701 token=0x6005701 RVA=0x6C2000");
    }

    [Token(Token = "0x6005702")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "27")]
    private void IEventsConsumer_002EOnPutMagToRig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005702 token=0x6005702 RVA=0x6C2000");
    }

    [Token(Token = "0x6005703")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "28")]
    private void IEventsConsumer_002EOnRemoveShell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005703 token=0x6005703 RVA=0x6C2000");
    }

    [Token(Token = "0x6005704")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "29")]
    private void IEventsConsumer_002EOnReplaceSecondMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005704 token=0x6005704 RVA=0x6C2000");
    }

    [Token(Token = "0x6005705")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "30")]
    private void IEventsConsumer_002EOnShellEject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005705 token=0x6005705 RVA=0x6C2000");
    }

    [Token(Token = "0x6005706")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "31")]
    private void IEventsConsumer_002EOnShowAmmo(bool BoolParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005706 token=0x6005706 RVA=0x6C2000");
    }

    [Token(Token = "0x6005707")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "34")]
    private void IEventsConsumer_002EOnSound(string StringParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005707 token=0x6005707 RVA=0x6C2000");
    }

    [Token(Token = "0x6005708")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "35")]
    private void IEventsConsumer_002EOnSoundAtPoint(string StringParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005708 token=0x6005708 RVA=0x6C2000");
    }

    [Token(Token = "0x6005709")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "36")]
    private void IEventsConsumer_002EOnStartUtilityOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005709 token=0x6005709 RVA=0x6C2000");
    }

    [Token(Token = "0x600570A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "37")]
    private void IEventsConsumer_002EOnThirdAction(int IntParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600570A token=0x600570A RVA=0x6C2000");
    }

    [Token(Token = "0x600570B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "39")]
    private void IEventsConsumer_002EOnUseSecondMagForReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600570B token=0x600570B RVA=0x6C2000");
    }

    [Token(Token = "0x600570C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "40")]
    private void IEventsConsumer_002EOnWeapIn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600570C token=0x600570C RVA=0x6C2000");
    }

    [Token(Token = "0x600570D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "41")]
    private void IEventsConsumer_002EOnWeapOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600570D token=0x600570D RVA=0x6C2000");
    }

    [Token(Token = "0x600570E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    private void IEventsConsumer_002EOnLauncherAppeared()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600570E token=0x600570E RVA=0x6C2000");
    }

    [Token(Token = "0x600570F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "17")]
    private void IEventsConsumer_002EOnLauncherDisappeared()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600570F token=0x600570F RVA=0x6C2000");
    }

    [Token(Token = "0x6005710")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "32")]
    private void IEventsConsumer_002EOnShowMag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005710 token=0x6005710 RVA=0x6C2000");
    }

    [Token(Token = "0x6005711")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "33")]
    private void IEventsConsumer_002EOnSliderOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005711 token=0x6005711 RVA=0x6C2000");
    }

    [Token(Token = "0x6005712")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "38")]
    private void IEventsConsumer_002EOnUseProp(bool BoolParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005712 token=0x6005712 RVA=0x6C2000");
    }

    [Token(Token = "0x6005713")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "42")]
    private void IEventsConsumer_002EOnBackpackDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005713 token=0x6005713 RVA=0x6C2000");
    }

    [Token(Token = "0x6005714")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    private void IEventsConsumer_002EOnComboPlanning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005714 token=0x6005714 RVA=0x6C2000");
    }

    [Token(Token = "0x6005715")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "44")]
    private void IEventsConsumer_002EOnCurrentAnimStateEnded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005715 token=0x6005715 RVA=0x6C2000");
    }

    [Token(Token = "0x6005716")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "45")]
    private void IEventsConsumer_002EOnSetActiveObject(int objectID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005716 token=0x6005716 RVA=0x6C2000");
    }

    [Token(Token = "0x6005717")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "46")]
    private void IEventsConsumer_002EOnDeactivateObject(int objectID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005717 token=0x6005717 RVA=0x6C2000");
    }

    [Token(Token = "0x6005718")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "50")]
    private void IEventsConsumer_002EOutUse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005718 token=0x6005718 RVA=0x6C2000");
    }

    [Token(Token = "0x6005719")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "47")]
    public void ReloadTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005719 token=0x6005719 RVA=0x6C2000");
    }

    [Token(Token = "0x600571A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "48")]
    public void BipodOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600571A token=0x600571A RVA=0x6C2000");
    }

    [Token(Token = "0x600571B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "49")]
    public void BipodClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600571B token=0x600571B RVA=0x6C2000");
    }

    [Token(Token = "0x600571C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "51")]
    public void AimReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600571C token=0x600571C RVA=0x6C2000");
    }

    [Token(Token = "0x600571D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "52")]
    public void IdleReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600571D token=0x600571D RVA=0x6C2000");
    }

    [Token(Token = "0x600571E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "53")]
    public void DropWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600571E token=0x600571E RVA=0x6C2000");
    }

    [Token(Token = "0x600571F")]
    [Address(RVA = "0x1F0F7B0", Offset = "0x1F0E1B0", VA = "0x181F0F7B0")]
    public MenuPlayerPoser()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600571F token=0x600571F RVA=0x1F0F7B0");
    }

    [Token(Token = "0x6005720")]
    [Address(RVA = "0x1F0FFC0", Offset = "0x1F0E9C0", VA = "0x181F0FFC0")]
    [CompilerGenerated]
    private int _003CUpdatePersonGrip_003Eb__54_2(GripPose x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005720 token=0x6005720 RVA=0x1F0FFC0");
    }

    [Token(Token = "0x6005721")]
    [Address(RVA = "0x1F0FFC0", Offset = "0x1F0E9C0", VA = "0x181F0FFC0")]
    [CompilerGenerated]
    private int _003CUpdatePersonGrip_003Eb__54_7(GripPose x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005721 token=0x6005721 RVA=0x1F0FFC0");
    }
}
