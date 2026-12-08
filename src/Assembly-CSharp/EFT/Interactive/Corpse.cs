// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.Binding;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003537")]
public class Corpse : LootItem
{
    [Serializable]
    [Token(Token = "0x2003538")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011053")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011054")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<string, MongoID> _003C_003E9__31_1;

        [Token(Token = "0x601463A")]
        [Address(RVA = "0x1370FE0", Offset = "0x136F9E0", VA = "0x181370FE0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601463A token=0x601463A RVA=0x1370FE0");
        }

        [Token(Token = "0x601463B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601463B token=0x601463B RVA=0x6C2000");
        }

        [Token(Token = "0x601463C")]
        [Address(RVA = "0x1371080", Offset = "0x136FA80", VA = "0x181371080")]
        internal MongoID _003CLoadCustomizationResources_003Eb__31_1(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601463C token=0x601463C RVA=0x1371080");
        }
    }

    [Token(Token = "0x2003539")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x4011055")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<string> customizationsData;

        [Token(Token = "0x601463D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601463D token=0x601463D RVA=0x6C2000");
        }

        [Token(Token = "0x601463E")]
        [Address(RVA = "0x1371110", Offset = "0x136FB10", VA = "0x181371110")]
        internal ResourceKey[] _003CLoadCustomizationResources_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601463E token=0x601463E RVA=0x1371110");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200353A")]
    [CompilerGenerated]
    private struct _003CInitBody_003Ed__36 : IAsyncStateMachine
    {
        [Token(Token = "0x4011056")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011057")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011058")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BodyCustomization customization;

        [Token(Token = "0x4011059")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Corpse _003C_003E4__this;

        [Token(Token = "0x401105A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool isZombieCorpse;

        [Token(Token = "0x401105B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public InventoryEquipment equipment;

        [Token(Token = "0x401105C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public EPlayerSide playerSide;

        [Token(Token = "0x401105D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601463F")]
        [Address(RVA = "0x1371370", Offset = "0x136FD70", VA = "0x181371370", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601463F token=0x601463F RVA=0x1371370");
        }

        [Token(Token = "0x6014640")]
        [Address(RVA = "0x1371D10", Offset = "0x1370710", VA = "0x181371D10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014640 token=0x6014640 RVA=0x1371D10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200353B")]
    [CompilerGenerated]
    private struct _003CLoadCustomizationResources_003Ed__31 : IAsyncStateMachine
    {
        [Token(Token = "0x401105E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401105F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011060")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public List<string> customizationsData;

        [Token(Token = "0x4011061")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<ResourceKey[]> _003C_003Eu__1;

        [Token(Token = "0x4011062")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6014641")]
        [Address(RVA = "0x1371D70", Offset = "0x1370770", VA = "0x181371D70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014641 token=0x6014641 RVA=0x1371D70");
        }

        [Token(Token = "0x6014642")]
        [Address(RVA = "0x1372490", Offset = "0x1370E90", VA = "0x181372490", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014642 token=0x6014642 RVA=0x1372490");
        }
    }

    [Token(Token = "0x4011043")]
    public const float MAX_TIME = 15f;

    [Token(Token = "0x4011044")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private RigidbodySpawner[] _rigidbodySpawners;

    [Token(Token = "0x4011045")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private CharacterJointSpawner[] _jointSpawners;

    [Token(Token = "0x4011046")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private List<PlayerRigidbodySleepHierarchy> _rigidbodySleepHierarchy;

    [Token(Token = "0x4011047")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    protected Action _itemInHandsLooted;

    [Token(Token = "0x4011048")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    public bool UnlootableCorpseOnDeath;

    [Token(Token = "0x4011049")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private BodyCustomization Customization__BackingField;

    [Token(Token = "0x401104A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private EPlayerSide Side__BackingField;

    [Token(Token = "0x401104B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private TransformSync[] _transformSyncs;

    [Token(Token = "0x401104C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    protected Transform _pelvis;

    [Token(Token = "0x401104D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private Vector3 _velocity;

    [Token(Token = "0x401104E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x17C")]
    [CompilerGenerated]
    private bool HasRagdoll__BackingField;

    [Token(Token = "0x401104F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    protected PlayerBody PlayerBody;

    [Token(Token = "0x4011050")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    public BindableState<Item> ItemInHands;

    [Token(Token = "0x4011051")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    public CorpseRagdoll Ragdoll;

    [Token(Token = "0x4011052")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    public string PlayerProfileID;

    [Token(Token = "0x17003533")]
    public BodyCustomization Customization
    {
        [Token(Token = "0x601461D")]
        [Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601461D nativeRVA=0x809620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Customization__BackingField;
        }
        [Token(Token = "0x601461E")]
        [Address(RVA = "0x809630", Offset = "0x808030", VA = "0x180809630")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601461E token=0x601461E RVA=0x809630"); }
    }

    [Token(Token = "0x17003534")]
    public EPlayerSide Side
    {
        [Token(Token = "0x601461F")]
        [Address(RVA = "0x136DE20", Offset = "0x136C820", VA = "0x18136DE20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601461F nativeRVA=0x136DE20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Side__BackingField;
        }
        [Token(Token = "0x6014620")]
        [Address(RVA = "0x136DE30", Offset = "0x136C830", VA = "0x18136DE30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014620 nativeRVA=0x136DE30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Side__BackingField = value;
        }
    }

    [Token(Token = "0x17003535")]
    public TransformSync[] TransformSyncs
    {
        [Token(Token = "0x6014621")]
        [Address(RVA = "0x136DE40", Offset = "0x136C840", VA = "0x18136DE40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014621 token=0x6014621 RVA=0x136DE40"); }
    }

    [Token(Token = "0x17003536")]
    public TransformSync[] TransformSyncsRelativeToPlatform
    {
        [Token(Token = "0x6014622")]
        [Address(RVA = "0x136DEC0", Offset = "0x136C8C0", VA = "0x18136DEC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014622 token=0x6014622 RVA=0x136DEC0"); }
    }

    [Token(Token = "0x17003537")]
    public bool HasRagdoll
    {
        [Token(Token = "0x6014623")]
        [Address(RVA = "0x136E5B0", Offset = "0x136CFB0", VA = "0x18136E5B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014623 nativeRVA=0x136E5B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HasRagdoll__BackingField;
        }
        [Token(Token = "0x6014624")]
        [Address(RVA = "0x136E5C0", Offset = "0x136CFC0", VA = "0x18136E5C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014624 nativeRVA=0x136E5C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HasRagdoll__BackingField = value;
        }
    }

    [Token(Token = "0x17003538")]
    protected virtual CollisionDetectionMode CollisionDetectionMode
    {
        [Token(Token = "0x601462E")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "33")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601462E token=0x601462E RVA=0x6C36F0"); }
    }

    [Token(Token = "0x17003539")]
    public override Transform TrackableTransform
    {
        [Token(Token = "0x6014638")]
        [Address(RVA = "0x809770", Offset = "0x808170", VA = "0x180809770", Slot = "17")]
        get
        {
            // Reimplemented token=0x06014638 nativeRVA=0x809770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pelvis;
        }
    }

    [Token(Token = "0x6014625")]
    public static T CreateCorpse<T>(
        GameObject gameObject,
        string playerProfileID,
        InventoryEquipment equipment,
        BodyCustomization customization,
        bool reinitBody,
        GameWorld gameWorld,
        EPlayerSide side,
        Vector3 velocity,
        Transform pelvis,
        BindableState<Item> itemInHands,
        bool foreStillCorpse,
        ContainerCollectionView containerCollectionView,
        [Optional] MongoID firstID
    )
        where T : Corpse
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014625 token=0x6014625 RVA=unavailable");
    }

    [Token(Token = "0x6014626")]
    public static T CreateStillCorpse<T>(GameWorld gameWorld, JsonCorpse corpseJson, MovingPlatform platform)
        where T : Corpse
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014626 token=0x6014626 RVA=unavailable");
    }

    [Token(Token = "0x6014627")]
    [Address(RVA = "0x136E5D0", Offset = "0x136CFD0", VA = "0x18136E5D0")]
    [AsyncStateMachine(typeof(_003CLoadCustomizationResources_003Ed__31))]
    private Task LoadCustomizationResources(List<string> customizationsData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014627 token=0x6014627 RVA=0x136E5D0");
    }

    [Token(Token = "0x6014628")]
    [Address(RVA = "0x136E780", Offset = "0x136D180", VA = "0x18136E780")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014628 token=0x6014628 RVA=0x136E780");
    }

    [Token(Token = "0x6014629")]
    [Address(RVA = "0x136E910", Offset = "0x136D310", VA = "0x18136E910")]
    private void TryToCreateRagdoll(bool forceStill = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014629 token=0x6014629 RVA=0x136E910");
    }

    [Token(Token = "0x601462A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "32")]
    protected virtual void OnRagdollCreated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601462A token=0x601462A RVA=0x6C2000");
    }

    [Token(Token = "0x601462B")]
    [Address(RVA = "0x136EC50", Offset = "0x136D650", VA = "0x18136EC50")]
    private void Init(
        string playerProfileID,
        InventoryEquipment equipment,
        BodyCustomization customization,
        bool reinitBody,
        GameWorld gameWorld,
        EPlayerSide side,
        Vector3 velocity,
        Transform pelvis,
        bool ragdollEnabled,
        BindableState<Item> itemInHands,
        bool foreStillCorpse,
        [Optional] ContainerCollectionView containerCollectionView,
        [Optional] MongoID firstId,
        bool isZombieCorpse = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601462B token=0x601462B RVA=0x136EC50");
    }

    [Token(Token = "0x601462C")]
    [Address(RVA = "0x136F250", Offset = "0x136DC50", VA = "0x18136F250")]
    [AsyncStateMachine(typeof(_003CInitBody_003Ed__36))]
    private Task InitBody(
        BodyCustomization customization,
        InventoryEquipment equipment,
        int layer,
        EPlayerSide playerSide,
        string playerProfileID = "",
        bool isZombieCorpse = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601462C token=0x601462C RVA=0x136F250");
    }

    [Token(Token = "0x601462D")]
    [Address(RVA = "0x136F4E0", Offset = "0x136DEE0", VA = "0x18136F4E0", Slot = "18")]
    public override void Kill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601462D token=0x601462D RVA=0x136F4E0");
    }

    [Token(Token = "0x601462F")]
    [Address(RVA = "0x809550", Offset = "0x807F50", VA = "0x180809550")]
    public void SetItemInHandsLootedCallback(Action itemInHandsLooted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601462F token=0x601462F RVA=0x809550");
    }

    [Token(Token = "0x6014630")]
    [Address(RVA = "0x136F5D0", Offset = "0x136DFD0", VA = "0x18136F5D0", Slot = "28")]
    protected override void RemoveLootItem(RemoveItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014630 token=0x6014630 RVA=0x136F5D0");
    }

    [Token(Token = "0x6014631")]
    [Address(RVA = "0x136F6E0", Offset = "0x136E0E0", VA = "0x18136F6E0")]
    private void PlayCorpseDropSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014631 token=0x6014631 RVA=0x136F6E0");
    }

    [Token(Token = "0x6014632")]
    [Address(RVA = "0x136FA80", Offset = "0x136E480", VA = "0x18136FA80", Slot = "34")]
    protected virtual bool CheckCorpseIsStill(bool sleeping, float timePass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014632 token=0x6014632 RVA=0x136FA80");
    }

    [Token(Token = "0x6014633")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    protected override void CacheComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014633 token=0x6014633 RVA=0x6C2000");
    }

    [Token(Token = "0x6014634")]
    [Address(RVA = "0x136FAA0", Offset = "0x136E4A0", VA = "0x18136FAA0")]
    private TransformSync[] GetTransformSync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014634 token=0x6014634 RVA=0x136FAA0");
    }

    [Token(Token = "0x6014635")]
    [Address(RVA = "0x136FE80", Offset = "0x136E880", VA = "0x18136FE80")]
    protected void CaptureWorldTransformSyncs(ref CorpseTransformSyncs transformSyncs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014635 token=0x6014635 RVA=0x136FE80");
    }

    [Token(Token = "0x6014636")]
    [Address(RVA = "0x1370290", Offset = "0x136EC90", VA = "0x181370290")]
    protected void ApplyWorldTransformSyncs(in CorpseTransformSyncs transformSyncs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014636 token=0x6014636 RVA=0x1370290");
    }

    [Token(Token = "0x6014637")]
    [Address(RVA = "0x13706E0", Offset = "0x136F0E0", VA = "0x1813706E0", Slot = "35")]
    protected virtual void ApplyTransformSync(TransformSync[] transformSyncs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014637 token=0x6014637 RVA=0x13706E0");
    }

    [Token(Token = "0x6014639")]
    [Address(RVA = "0x1370F90", Offset = "0x136F990", VA = "0x181370F90")]
    public Corpse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014639 token=0x6014639 RVA=0x1370F90");
    }
}
