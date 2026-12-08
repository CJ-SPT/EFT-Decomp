// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000D3")]
public class AnimationSnatcher : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20000D4")]
    public class SnatcherPair
    {
        [Token(Token = "0x20000D5")]
        public enum ECopyMode
        {
            [Token(Token = "0x40004DB")]
            Local,

            [Token(Token = "0x40004DC")]
            World,
        }

        [Token(Token = "0x40004D1")]
        [FieldOffset(Offset = "0x10")]
        public Transform Source;

        [Token(Token = "0x40004D2")]
        [FieldOffset(Offset = "0x18")]
        public Transform Destination;

        [Token(Token = "0x40004D3")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private bool IsDuplicating__BackingField;

        [Token(Token = "0x40004D4")]
        [FieldOffset(Offset = "0x24")]
        public ECopyMode CopyMode;

        [Token(Token = "0x40004D5")]
        [FieldOffset(Offset = "0x28")]
        public EPointOfView PointOfView;

        [Token(Token = "0x40004D6")]
        [FieldOffset(Offset = "0x2C")]
        public bool RespectPointOfView;

        [Token(Token = "0x40004D7")]
        [FieldOffset(Offset = "0x30")]
        public float PositionXZWeight;

        [Token(Token = "0x40004D8")]
        [FieldOffset(Offset = "0x34")]
        public float PositionYWeight;

        [Token(Token = "0x40004D9")]
        [FieldOffset(Offset = "0x38")]
        public float RotationWeight;

        [Token(Token = "0x170001C0")]
        public virtual bool IsDuplicating
        {
            [Token(Token = "0x6000568")]
            [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06000568 nativeRVA=0x6C3750.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.IsDuplicating__BackingField;
            }
            [Token(Token = "0x6000569")]
            [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760", Slot = "5")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06000569 nativeRVA=0x6C3760.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.IsDuplicating__BackingField = value;
            }
        }

        [Token(Token = "0x600056A")]
        [Address(RVA = "0x16F48A0", Offset = "0x16F32A0", VA = "0x1816F48A0")]
        public SnatcherPair(Transform source, Transform destination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600056A token=0x600056A RVA=0x16F48A0");
        }

        [Token(Token = "0x600056B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
        public virtual void SetWeight(float xz, float y, float r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600056B token=0x600056B RVA=0x6C2000");
        }

        [Token(Token = "0x600056C")]
        [Address(RVA = "0x16F4970", Offset = "0x16F3370", VA = "0x1816F4970", Slot = "7")]
        public virtual void Process(EPointOfView pointOfView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600056C token=0x600056C RVA=0x16F4970");
        }

        [Token(Token = "0x600056D")]
        [Address(RVA = "0x16F49E0", Offset = "0x16F33E0", VA = "0x1816F49E0")]
        private void Duplicate(Transform source, Transform destination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600056D token=0x600056D RVA=0x16F49E0");
        }

        [Token(Token = "0x600056E")]
        [Address(RVA = "0x16F52C0", Offset = "0x16F3CC0", VA = "0x1816F52C0")]
        public Vector3 SeparateLerp(Vector3 v1, Vector3 v2, float weightXZ, float weightY)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600056E token=0x600056E RVA=0x16F52C0");
        }
    }

    [Serializable]
    [Token(Token = "0x20000D6")]
    public class HierarchySnatcherPair : SnatcherPair
    {
        [Token(Token = "0x40004DD")]
        [FieldOffset(Offset = "0x40")]
        public string Name;

        [Token(Token = "0x40004DE")]
        [FieldOffset(Offset = "0x48")]
        public bool ProcessOnlyChildren;

        [Token(Token = "0x40004DF")]
        [FieldOffset(Offset = "0x49")]
        public bool foldOut;

        [Token(Token = "0x40004E0")]
        [FieldOffset(Offset = "0x4A")]
        public bool _isCopyHierarchy;

        [Token(Token = "0x40004E1")]
        [FieldOffset(Offset = "0x50")]
        public string SearchPrefix;

        [Token(Token = "0x40004E2")]
        [FieldOffset(Offset = "0x58")]
        private bool _isDuplicating;

        [Token(Token = "0x40004E3")]
        [FieldOffset(Offset = "0x60")]
        public List<SnatcherPair> ChildrenPairs;

        [Token(Token = "0x170001C1")]
        public bool IsCopyHierarchy
        {
            [Token(Token = "0x600056F")]
            [Address(RVA = "0x16F5360", Offset = "0x16F3D60", VA = "0x1816F5360")]
            get
            {
                // Reimplemented token=0x0600056F nativeRVA=0x16F5360.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._isCopyHierarchy;
            }
            [Token(Token = "0x6000570")]
            [Address(RVA = "0x16F5370", Offset = "0x16F3D70", VA = "0x1816F5370")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000570 token=0x6000570 RVA=0x16F5370"); }
        }

        [Token(Token = "0x170001C2")]
        public override bool IsDuplicating
        {
            [Token(Token = "0x6000571")]
            [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910", Slot = "4")]
            get
            {
                // Reimplemented token=0x06000571 nativeRVA=0xC20910.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._isDuplicating;
            }
            [Token(Token = "0x6000572")]
            [Address(RVA = "0x16F5390", Offset = "0x16F3D90", VA = "0x1816F5390", Slot = "5")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000572 token=0x6000572 RVA=0x16F5390"); }
        }

        [Token(Token = "0x6000573")]
        [Address(RVA = "0x16F5510", Offset = "0x16F3F10", VA = "0x1816F5510", Slot = "6")]
        public override void SetWeight(float xz, float y, float r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000573 token=0x6000573 RVA=0x16F5510");
        }

        [Token(Token = "0x6000574")]
        [Address(RVA = "0x16F5600", Offset = "0x16F4000", VA = "0x1816F5600", Slot = "7")]
        public override void Process(EPointOfView pointOfView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000574 token=0x6000574 RVA=0x16F5600");
        }

        [Token(Token = "0x6000575")]
        [Address(RVA = "0x16F5740", Offset = "0x16F4140", VA = "0x1816F5740")]
        public HierarchySnatcherPair(Transform source, Transform destination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000575 token=0x6000575 RVA=0x16F5740");
        }

        [Token(Token = "0x6000576")]
        [Address(RVA = "0x16F58A0", Offset = "0x16F42A0", VA = "0x1816F58A0")]
        private void EnableHierarchyDuplication(bool enabled)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000576 token=0x6000576 RVA=0x16F58A0");
        }

        [Token(Token = "0x6000577")]
        [Address(RVA = "0x16F5DF0", Offset = "0x16F47F0", VA = "0x1816F5DF0")]
        private List<Transform> getAllChildTransforms(Transform source)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000577 token=0x6000577 RVA=0x16F5DF0");
        }
    }

    [Token(Token = "0x40004C4")]
    [FieldOffset(Offset = "0x20")]
    public List<HierarchySnatcherPair> MainPairs;

    [Token(Token = "0x40004C5")]
    [FieldOffset(Offset = "0x28")]
    public List<HierarchySnatcherPair> LeftHandPost;

    [Token(Token = "0x40004C6")]
    [FieldOffset(Offset = "0x30")]
    public List<HierarchySnatcherPair> RightHandPost;

    [Token(Token = "0x40004C7")]
    public const string PALM_LEFT_TRANSFORM = "Base HumanLPalm";

    [Token(Token = "0x40004C8")]
    public const string PALM_RIGHT_TRANSFORM = "Base HumanRPalm";

    [Token(Token = "0x40004C9")]
    public const string WEAPON_ROOT_TRANSFORM = "Weapon_root";

    [Token(Token = "0x40004CA")]
    public const string RIBCAGE_TRANSFORM_NAME = "Base HumanRibcage";

    [Token(Token = "0x40004CB")]
    public const string LEFT_ARM = "Base HumanLCollarbone";

    [Token(Token = "0x40004CC")]
    public const string RIGHT_ARM = "Base HumanRCollarbone";

    [Token(Token = "0x40004CD")]
    [FieldOffset(Offset = "0x38")]
    public Transform First;

    [Token(Token = "0x40004CE")]
    [FieldOffset(Offset = "0x40")]
    public Transform Third;

    [Token(Token = "0x40004CF")]
    [FieldOffset(Offset = "0x48")]
    public List<string> Ignore;

    [Token(Token = "0x40004D0")]
    [FieldOffset(Offset = "0x50")]
    private EPointOfView _pointOfView;

    [Token(Token = "0x600055C")]
    [Address(RVA = "0x16F2C40", Offset = "0x16F1640", VA = "0x1816F2C40")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600055C token=0x600055C RVA=0x16F2C40");
    }

    [Token(Token = "0x600055D")]
    [Address(RVA = "0x16F2CF0", Offset = "0x16F16F0", VA = "0x1816F2CF0")]
    public void Reset(Transform from, Transform to, EPointOfView pointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600055D token=0x600055D RVA=0x16F2CF0");
    }

    [Token(Token = "0x600055E")]
    [Address(RVA = "0x16F2D20", Offset = "0x16F1720", VA = "0x1816F2D20")]
    public void InitHands(Transform HandsContainerTransform, Transform bodyTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600055E token=0x600055E RVA=0x16F2D20");
    }

    [Token(Token = "0x600055F")]
    [Address(RVA = "0x16F3770", Offset = "0x16F2170", VA = "0x1816F3770")]
    public void UpdateWeaponRoot(Transform HandsContainerTransform, Transform bodyTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600055F token=0x600055F RVA=0x16F3770");
    }

    [Token(Token = "0x6000560")]
    [Address(RVA = "0x16F3A10", Offset = "0x16F2410", VA = "0x1816F3A10")]
    public Transform[] TransformToArray(Transform parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000560 token=0x6000560 RVA=0x16F3A10");
    }

    [Token(Token = "0x6000561")]
    [Address(RVA = "0x8F0E30", Offset = "0x8EF830", VA = "0x1808F0E30")]
    public void SetPointOfView(EPointOfView pointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000561 token=0x6000561 RVA=0x8F0E30");
    }

    [Token(Token = "0x6000562")]
    [Address(RVA = "0x16F3E70", Offset = "0x16F2870", VA = "0x1816F3E70")]
    public void SetWeaponSnatchingPreferences(SnatcherPair.ECopyMode mode, bool respect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000562 token=0x6000562 RVA=0x16F3E70");
    }

    [Token(Token = "0x6000563")]
    [Address(RVA = "0x16F3F40", Offset = "0x16F2940", VA = "0x1816F3F40")]
    public void SetWeaponSnatchingWeights(float xz, float y, float r)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000563 token=0x6000563 RVA=0x16F3F40");
    }

    [Token(Token = "0x6000564")]
    [Address(RVA = "0x16F4060", Offset = "0x16F2A60", VA = "0x1816F4060")]
    public void SetPalmSnatchingWeight(float left, float right)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000564 token=0x6000564 RVA=0x16F4060");
    }

    [Token(Token = "0x6000565")]
    [Address(RVA = "0x16F4240", Offset = "0x16F2C40", VA = "0x1816F4240")]
    internal void MainUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000565 token=0x6000565 RVA=0x16F4240");
    }

    [Token(Token = "0x6000566")]
    [Address(RVA = "0x16F43A0", Offset = "0x16F2DA0", VA = "0x1816F43A0")]
    internal void PostUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000566 token=0x6000566 RVA=0x16F43A0");
    }

    [Token(Token = "0x6000567")]
    [Address(RVA = "0x16F4510", Offset = "0x16F2F10", VA = "0x1816F4510")]
    public AnimationSnatcher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000567 token=0x6000567 RVA=0x16F4510");
    }
}
