// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.AssetsManager;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001AF6")]
[DisallowMultipleComponent]
public sealed class BodyDetailTrauma : MonoBehaviour, IPoolComponent
{
    [Serializable]
    [Token(Token = "0x2001AF7")]
    public sealed class DetailTraumaSlotSetup
    {
        [Token(Token = "0x4009D9D")]
        [FieldOffset(Offset = "0x10")]
        public EDetailTraumaSlot Slot;

        [Token(Token = "0x4009D9E")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip(
            "Colliders defining this trauma region. A hit on or inside any of them counts for this slot. A custom volume that must not participate in hit detection should be a trigger, not use the HitCollider layer, and have no BodyPartCollider."
        )]
        public Collider[] Colliders;

        [Token(Token = "0x4009D9F")]
        [FieldOffset(Offset = "0x20")]
        [Tooltip("0 means a single hit is enough to advance the trauma stage.")]
        public float Threshold;

        [Token(Token = "0x4009DA0")]
        [FieldOffset(Offset = "0x24")]
        public int MaxStage;

        [Token(Token = "0x17001A97")]
        public bool IsArmed
        {
            [Token(Token = "0x600B139")]
            [Address(RVA = "0x820A60", Offset = "0x81F460", VA = "0x180820A60")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B139 token=0x600B139 RVA=0x820A60"); }
        }

        [Token(Token = "0x17001A98")]
        private bool HasVolume
        {
            [Token(Token = "0x600B13A")]
            [Address(RVA = "0x820BA0", Offset = "0x81F5A0", VA = "0x180820BA0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B13A token=0x600B13A RVA=0x820BA0"); }
        }

        [Token(Token = "0x600B13B")]
        [Address(RVA = "0x820CC0", Offset = "0x81F6C0", VA = "0x180820CC0")]
        private static bool HasAny(Collider[] colliders)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B13B token=0x600B13B RVA=0x820CC0");
        }

        [Token(Token = "0x600B13C")]
        [Address(RVA = "0x820DE0", Offset = "0x81F7E0", VA = "0x180820DE0")]
        public DetailTraumaSlotSetup()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B13C token=0x600B13C RVA=0x820DE0");
        }
    }

    [Token(Token = "0x2001AF8")]
    private sealed class DetailTraumaSlotRuntime
    {
        [Token(Token = "0x4009DA1")]
        [FieldOffset(Offset = "0x10")]
        public EDetailTraumaSlot Slot;

        [Token(Token = "0x4009DA2")]
        [FieldOffset(Offset = "0x18")]
        public Collider[] Colliders;

        [Token(Token = "0x4009DA3")]
        [FieldOffset(Offset = "0x20")]
        public float Threshold;

        [Token(Token = "0x4009DA4")]
        [FieldOffset(Offset = "0x24")]
        public int MaxStage;

        [Token(Token = "0x4009DA5")]
        [FieldOffset(Offset = "0x28")]
        public float Accumulated;

        [Token(Token = "0x4009DA6")]
        [FieldOffset(Offset = "0x2C")]
        public int Stage;

        [Token(Token = "0x600B13D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public DetailTraumaSlotRuntime()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B13D token=0x600B13D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4009D94")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private DetailTraumaSlotSetup[] _setupSlots;

    [Token(Token = "0x4009D95")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<Collider, DetailTraumaSlotRuntime> _slotsByCollider;

    [Token(Token = "0x4009D96")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<EDetailTraumaSlot, DetailTraumaSlotRuntime> _runtimeSlots;

    [Token(Token = "0x4009D97")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<DetailTraumaSlotRuntime> _pointContainmentSlots;

    [Token(Token = "0x4009D98")]
    [FieldOffset(Offset = "0x40")]
    private readonly Dictionary<EDetailTraumaSlot, byte> _visualStage;

    [Token(Token = "0x4009D99")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<Collider> _customColliders;

    [Token(Token = "0x4009D9A")]
    [FieldOffset(Offset = "0x50")]
    private IDetailTraumaMeshPresenter _meshPresenter;

    [Token(Token = "0x4009D9B")]
    [FieldOffset(Offset = "0x58")]
    private bool _customCollidersCached;

    [Token(Token = "0x4009D9C")]
    [FieldOffset(Offset = "0x59")]
    private bool _customCollidersDisabledForDeath;

    [Token(Token = "0x17001A96")]
    private IDetailTraumaMeshPresenter MeshPresenter
    {
        [Token(Token = "0x600B11E")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x0600B11E nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._meshPresenter;
        }
    }

    [Token(Token = "0x600B11F")]
    [Address(RVA = "0x81E9A0", Offset = "0x81D3A0", VA = "0x18081E9A0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B11F token=0x600B11F RVA=0x81E9A0");
    }

    [Token(Token = "0x600B120")]
    [Address(RVA = "0x81E9B0", Offset = "0x81D3B0", VA = "0x18081E9B0")]
    public void NotifyHit(Vector3 hitPoint, Collider hitCollider, float magnitude, Action<EDetailTraumaSlot, byte, Vector3> stageChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B120 token=0x600B120 RVA=0x81E9B0");
    }

    [Token(Token = "0x600B121")]
    [Address(RVA = "0x81EBC0", Offset = "0x81D5C0", VA = "0x18081EBC0")]
    public void ApplySnapshot(List<DetailTraumaStageState> stages)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B121 token=0x600B121 RVA=0x81EBC0");
    }

    [Token(Token = "0x600B122")]
    [Address(RVA = "0x81ED00", Offset = "0x81D700", VA = "0x18081ED00")]
    public void ApplyStage(EDetailTraumaSlot slot, byte stage, bool playParticles, Vector3 hitPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B122 token=0x600B122 RVA=0x81ED00");
    }

    [Token(Token = "0x600B123")]
    [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
    public void SetPresenter(IDetailTraumaMeshPresenter presenter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B123 token=0x600B123 RVA=0x7226F0");
    }

    [Token(Token = "0x600B124")]
    [Address(RVA = "0x81EEE0", Offset = "0x81D8E0", VA = "0x18081EEE0")]
    public void ReapplyVisuals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B124 token=0x600B124 RVA=0x81EEE0");
    }

    [Token(Token = "0x600B125")]
    [Address(RVA = "0x81F0E0", Offset = "0x81DAE0", VA = "0x18081F0E0")]
    public List<DetailTraumaStageState> CopyStages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B125 token=0x600B125 RVA=0x81F0E0");
    }

    [Token(Token = "0x600B126")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void OnCreatePoolRoleModel(AssetPoolObject assetPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B126 token=0x600B126 RVA=0x6C2000");
    }

    [Token(Token = "0x600B127")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void OnCreatePoolObject(AssetPoolObject assetPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B127 token=0x600B127 RVA=0x6C2000");
    }

    [Token(Token = "0x600B128")]
    [Address(RVA = "0x81F3C0", Offset = "0x81DDC0", VA = "0x18081F3C0", Slot = "6")]
    public void OnGetFromPool(AssetPoolObject assetPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B128 token=0x600B128 RVA=0x81F3C0");
    }

    [Token(Token = "0x600B129")]
    [Address(RVA = "0x81F3D0", Offset = "0x81DDD0", VA = "0x18081F3D0", Slot = "7")]
    public void OnReturnToPool(AssetPoolObject assetPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B129 token=0x600B129 RVA=0x81F3D0");
    }

    [Token(Token = "0x600B12A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void InheritRoleModelData(IPoolComponent roleModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B12A token=0x600B12A RVA=0x6C2000");
    }

    [Token(Token = "0x600B12B")]
    [Address(RVA = "0x81F3E0", Offset = "0x81DDE0", VA = "0x18081F3E0")]
    public void DisableCustomCollidersForDeath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B12B token=0x600B12B RVA=0x81F3E0");
    }

    [Token(Token = "0x600B12C")]
    [Address(RVA = "0x81F3F0", Offset = "0x81DDF0", VA = "0x18081F3F0")]
    private void ResetState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B12C token=0x600B12C RVA=0x81F3F0");
    }

    [Token(Token = "0x600B12D")]
    [Address(RVA = "0x81F470", Offset = "0x81DE70", VA = "0x18081F470")]
    private void Rebuild()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B12D token=0x600B12D RVA=0x81F470");
    }

    [Token(Token = "0x600B12E")]
    [Address(RVA = "0x81F5A0", Offset = "0x81DFA0", VA = "0x18081F5A0")]
    private void CacheCustomColliders()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B12E token=0x600B12E RVA=0x81F5A0");
    }

    [Token(Token = "0x600B12F")]
    [Address(RVA = "0x81F760", Offset = "0x81E160", VA = "0x18081F760")]
    private static bool IsCustomTraumaCollider(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B12F token=0x600B12F RVA=0x81F760");
    }

    [Token(Token = "0x600B130")]
    [Address(RVA = "0x81F8F0", Offset = "0x81E2F0", VA = "0x18081F8F0")]
    private void SetCustomCollidersEnabled(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B130 token=0x600B130 RVA=0x81F8F0");
    }

    [Token(Token = "0x600B131")]
    [Address(RVA = "0x81FAA0", Offset = "0x81E4A0", VA = "0x18081FAA0")]
    private void AddSlot(DetailTraumaSlotSetup setup, bool warnDuplicates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B131 token=0x600B131 RVA=0x81FAA0");
    }

    [Token(Token = "0x600B132")]
    [Address(RVA = "0x81FE70", Offset = "0x81E870", VA = "0x18081FE70")]
    private bool RegisterCollider(DetailTraumaSlotRuntime slot, Collider collider, bool warnDuplicates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B132 token=0x600B132 RVA=0x81FE70");
    }

    [Token(Token = "0x600B133")]
    [Address(RVA = "0x820120", Offset = "0x81EB20", VA = "0x180820120")]
    private void LogHit(
        DetailTraumaSlotRuntime slot,
        Collider hitCollider,
        bool byCollider,
        float magnitude,
        float accumulatedBefore,
        int stageBefore,
        string result
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B133 token=0x600B133 RVA=0x820120");
    }

    [Token(Token = "0x600B134")]
    [Address(RVA = "0x820220", Offset = "0x81EC20", VA = "0x180820220")]
    private static string ColliderName(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B134 token=0x600B134 RVA=0x820220");
    }

    [Token(Token = "0x600B135")]
    [Address(RVA = "0x820310", Offset = "0x81ED10", VA = "0x180820310")]
    private DetailTraumaSlotRuntime FindSlot(Vector3 hitPoint, Collider hitCollider, out bool byCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B135 token=0x600B135 RVA=0x820310");
    }

    [Token(Token = "0x600B136")]
    [Address(RVA = "0x8205D0", Offset = "0x81EFD0", VA = "0x1808205D0")]
    public BodyDetailTrauma()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B136 token=0x600B136 RVA=0x8205D0");
    }

    [Token(Token = "0x600B137")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "9")]
    private bool EFT_002EAssetsManager_002EIPoolComponent_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B137 token=0x600B137 RVA=0x8209B0");
    }

    [Token(Token = "0x600B138")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "10")]
    private void EFT_002EAssetsManager_002EIPoolComponent_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B138 token=0x600B138 RVA=0x820A50");
    }
}
