// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Interactive;

[Token(Token = "0x200356F")]
public class LootableContainer : WorldInteractiveObject, IStaticLoot
{
    [Token(Token = "0x2003570")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40111D3")]
        [FieldOffset(Offset = "0x0")]
        public static Func<LootPointNode, ExtendedNodeReference> _003C0_003E__CreateReferenceTree;
    }

    [Serializable]
    [Token(Token = "0x2003571")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40111D4")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40111D5")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Keyframe, bool> _003C_003E9__35_0;

        [Token(Token = "0x601480F")]
        [Address(RVA = "0x1394200", Offset = "0x1392C00", VA = "0x181394200")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601480F token=0x601480F RVA=0x1394200");
        }

        [Token(Token = "0x6014810")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014810 token=0x6014810 RVA=0x6C2000");
        }

        [Token(Token = "0x6014811")]
        [Address(RVA = "0x13942A0", Offset = "0x1392CA0", VA = "0x1813942A0")]
        internal bool _003CSmoothDoorOpenCoroutine_003Eb__35_0(Keyframe k)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014811 token=0x6014811 RVA=0x13942A0");
        }
    }

    [Token(Token = "0x2003572")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x40111D6")]
        [FieldOffset(Offset = "0x10")]
        public InteractionResult interactionResult;

        [Token(Token = "0x40111D7")]
        [FieldOffset(Offset = "0x18")]
        public LootableContainer _003C_003E4__this;

        [Token(Token = "0x6014812")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014812 token=0x6014812 RVA=0x6C2000");
        }

        [Token(Token = "0x6014813")]
        [Address(RVA = "0x13942B0", Offset = "0x1392CB0", VA = "0x1813942B0")]
        internal void _003CInteract_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014813 token=0x6014813 RVA=0x13942B0");
        }
    }

    [Token(Token = "0x2003573")]
    [CompilerGenerated]
    private sealed class _003CSmoothDoorOpenCoroutine_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40111D8")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40111D9")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40111DA")]
        [FieldOffset(Offset = "0x20")]
        public LootableContainer _003C_003E4__this;

        [Token(Token = "0x40111DB")]
        [FieldOffset(Offset = "0x28")]
        public EDoorState state;

        [Token(Token = "0x40111DC")]
        [FieldOffset(Offset = "0x2C")]
        public float speed;

        [Token(Token = "0x40111DD")]
        [FieldOffset(Offset = "0x30")]
        private float _003Cangle_003E5__2;

        [Token(Token = "0x40111DE")]
        [FieldOffset(Offset = "0x34")]
        private float _003CinitialAngle_003E5__3;

        [Token(Token = "0x40111DF")]
        [FieldOffset(Offset = "0x38")]
        private float _003Ctime_003E5__4;

        [Token(Token = "0x40111E0")]
        [FieldOffset(Offset = "0x3C")]
        private float _003CdeltaAngle_003E5__5;

        [Token(Token = "0x17003592")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6014817")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014817 token=0x6014817 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003593")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014819")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014819 token=0x6014819 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014814")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSmoothDoorOpenCoroutine_003Ed__35(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014814 token=0x6014814 RVA=0x6C2010");
        }

        [Token(Token = "0x6014815")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014815 token=0x6014815 RVA=0x6C2000");
        }

        [Token(Token = "0x6014816")]
        [Address(RVA = "0x13943E0", Offset = "0x1392DE0", VA = "0x1813943E0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014816 token=0x6014816 RVA=0x13943E0");
        }

        [Token(Token = "0x6014818")]
        [Address(RVA = "0x1394C60", Offset = "0x1393660", VA = "0x181394C60", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014818 token=0x6014818 RVA=0x1394C60");
        }
    }

    [Token(Token = "0x40111C2")]
    [FieldOffset(Offset = "0x198")]
    [SerializeField]
    public ItemController ItemOwner;

    [Token(Token = "0x40111C3")]
    [FieldOffset(Offset = "0x1A0")]
    public string Template;

    [Token(Token = "0x40111C4")]
    [FieldOffset(Offset = "0x1A8")]
    public Vector3 ClosedPosition;

    [Token(Token = "0x40111C5")]
    [FieldOffset(Offset = "0x1B4")]
    public Vector3 OpenPosition;

    [Token(Token = "0x40111C6")]
    [FieldOffset(Offset = "0x1C0")]
    public string LootableContainersGroupId;

    [Token(Token = "0x40111C7")]
    [FieldOffset(Offset = "0x1C8")]
    [HideInInspector]
    public bool IsAlwaysLootable;

    [Token(Token = "0x40111C8")]
    [FieldOffset(Offset = "0x1C9")]
    [HideInInspector]
    public bool IsAlwaysSpawn;

    [Token(Token = "0x40111C9")]
    [FieldOffset(Offset = "0x1CA")]
    [HideInInspector]
    [SerializeField]
    private bool _isConverted;

    [Token(Token = "0x40111CA")]
    [FieldOffset(Offset = "0x1CC")]
    [FormerlySerializedAs("SpawnModifier")]
    public ELootableContainerSpawnType SpawnType;

    [Token(Token = "0x40111CB")]
    [FieldOffset(Offset = "0x1D0")]
    [Range(0f, 100f)]
    public byte SpawnChance;

    [Token(Token = "0x40111CC")]
    [FieldOffset(Offset = "0x1D8")]
    [ClassStateStorageIgnore]
    public List<GameObject> GameObjectsToDestroy;

    [Token(Token = "0x40111CD")]
    [FieldOffset(Offset = "0x1E0")]
    [CompilerGenerated]
    private bool IsInitialized__BackingField;

    [Token(Token = "0x40111CE")]
    [FieldOffset(Offset = "0x1E8")]
    private ExtendedNodeReference[] _trees;

    [Token(Token = "0x40111CF")]
    [FieldOffset(Offset = "0x1F0")]
    [Header("Interactions")]
    [SerializeField]
    private EInteraction _openInteraction;

    [Token(Token = "0x40111D0")]
    [FieldOffset(Offset = "0x1F1")]
    [SerializeField]
    private EInteraction _closeInteraction;

    [Token(Token = "0x40111D1")]
    [FieldOffset(Offset = "0x1F4")]
    [Space(10f)]
    public float ChanceModifier;

    [Token(Token = "0x40111D2")]
    [FieldOffset(Offset = "0x1F8")]
    [ClassStateStorageIgnore]
    public List<LootableContainerParameters> FilterExtended;

    [Token(Token = "0x1700358D")]
    public bool IsInitialized
    {
        [Token(Token = "0x60147FF")]
        [Address(RVA = "0x879D20", Offset = "0x878720", VA = "0x180879D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060147FF nativeRVA=0x879D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInitialized__BackingField;
        }
        [Token(Token = "0x6014800")]
        [Address(RVA = "0x1393070", Offset = "0x1391A70", VA = "0x181393070")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014800 nativeRVA=0x1393070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInitialized__BackingField = value;
        }
    }

    [Token(Token = "0x1700358E")]
    public ExtendedNodeReference[] Trees
    {
        [Token(Token = "0x6014801")]
        [Address(RVA = "0x1393080", Offset = "0x1391A80", VA = "0x181393080")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014801 token=0x6014801 RVA=0x1393080"); }
    }

    [Token(Token = "0x1700358F")]
    public override string TypeKey
    {
        [Token(Token = "0x6014802")]
        [Address(RVA = "0x1393310", Offset = "0x1391D10", VA = "0x181393310", Slot = "36")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014802 token=0x6014802 RVA=0x1393310"); }
    }

    [Token(Token = "0x17003590")]
    public new string Id
    {
        [Token(Token = "0x6014806")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "74")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014806 token=0x6014806 RVA=0x702D60"); }
        [Token(Token = "0x6014807")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014807 token=0x6014807 RVA=0x722970"); }
    }

    [Token(Token = "0x17003591")]
    protected override Vector2 OpenSoundVolumeRange
    {
        [Token(Token = "0x6014808")]
        [Address(RVA = "0x13936A0", Offset = "0x13920A0", VA = "0x1813936A0", Slot = "39")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014808 token=0x6014808 RVA=0x13936A0"); }
    }

    [Token(Token = "0x6014803")]
    [Address(RVA = "0x1393350", Offset = "0x1391D50", VA = "0x181393350", Slot = "60")]
    public override void Interact(InteractionResult interactionResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014803 token=0x6014803 RVA=0x1393350");
    }

    [Token(Token = "0x6014804")]
    [Address(RVA = "0x13934E0", Offset = "0x1391EE0", VA = "0x1813934E0")]
    [ContextMenu("Save OPEN position")]
    private void SaveOpenPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014804 token=0x6014804 RVA=0x13934E0");
    }

    [Token(Token = "0x6014805")]
    [Address(RVA = "0x13935C0", Offset = "0x1391FC0", VA = "0x1813935C0")]
    [ContextMenu("Save CLOSED position")]
    private void SaveShutPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014805 token=0x6014805 RVA=0x13935C0");
    }

    [Token(Token = "0x6014809")]
    [Address(RVA = "0x13936C0", Offset = "0x13920C0", VA = "0x1813936C0", Slot = "58")]
    public override InteractionParameters GetInteractionParameters(Vector3 playerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014809 token=0x6014809 RVA=0x13936C0");
    }

    [Token(Token = "0x601480A")]
    [Address(RVA = "0x1393900", Offset = "0x1392300", VA = "0x181393900")]
    public LootPointParameters AsLootPointParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601480A token=0x601480A RVA=0x1393900");
    }

    [Token(Token = "0x601480B")]
    [Address(RVA = "0x1393DA0", Offset = "0x13927A0", VA = "0x181393DA0")]
    public void Init(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601480B token=0x601480B RVA=0x1393DA0");
    }

    [Token(Token = "0x601480C")]
    [Address(RVA = "0x1393FD0", Offset = "0x13929D0", VA = "0x181393FD0", Slot = "56")]
    [IteratorStateMachine(typeof(_003CSmoothDoorOpenCoroutine_003Ed__35))]
    protected override IEnumerator SmoothDoorOpenCoroutine(EDoorState state, bool isLocalInteraction, float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601480C token=0x601480C RVA=0x1393FD0");
    }

    [Token(Token = "0x601480D")]
    [Address(RVA = "0x1394090", Offset = "0x1392A90", VA = "0x181394090", Slot = "69")]
    protected override void ProcessOcclusion(BetterSource source, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601480D token=0x601480D RVA=0x1394090");
    }

    [Token(Token = "0x601480E")]
    [Address(RVA = "0x1394180", Offset = "0x1392B80", VA = "0x181394180")]
    public LootableContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601480E token=0x601480E RVA=0x1394180");
    }
}
