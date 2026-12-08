// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Diz.Binding;
using Diz.Skinning;
using EFT.Customization;
using EFT.GlobalEvents;
using EFT.InventoryLogic;
using EFT.Visual;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2002191")]
public class PlayerBody : MonoBehaviour
{
    [Token(Token = "0x2002192")]
    public interface ISlotModelPositionTuner
    {
        [Token(Token = "0x600D8F8")]
        void Init(GameObject prefab);
    }

    [Token(Token = "0x2002193")]
    public class SlotView
    {
        [Serializable]
        [Token(Token = "0x2002194")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400C19A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400C19B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<Item, Item, Item> _003C_003E9__27_0;

            [Token(Token = "0x400C19C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public static Action _003C_003E9__31_0;

            [Token(Token = "0x600D908")]
            [Address(RVA = "0xBB84D0", Offset = "0xBB6ED0", VA = "0x180BB84D0")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D908 token=0x600D908 RVA=0xBB84D0");
            }

            [Token(Token = "0x600D909")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D909 token=0x600D909 RVA=0x6C2000");
            }

            [Token(Token = "0x600D90A")]
            [Address(RVA = "0xBB8570", Offset = "0xBB6F70", VA = "0x180BB8570")]
            internal Item _003C_002Ector_003Eb__27_0(Item item, Item itemInHands)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D90A token=0x600D90A RVA=0xBB8570");
            }

            [Token(Token = "0x600D90B")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            internal void _003CCreateItemAsync_003Eb__31_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D90B token=0x600D90B RVA=0x6C2000");
            }
        }

        [Token(Token = "0x2002195")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass27_0
        {
            [Token(Token = "0x400C19D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public SlotView _003C_003E4__this;

            [Token(Token = "0x400C19E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public EquipmentSlot equipmentSlot;

            [Token(Token = "0x400C19F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
            public bool loadItemForce;

            [Token(Token = "0x400C1A0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public Action<Item> _003C_003E9__3;

            [Token(Token = "0x600D90C")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass27_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D90C token=0x600D90C RVA=0x6C2000");
            }

            [Token(Token = "0x600D90D")]
            [Address(RVA = "0xBB85E0", Offset = "0xBB6FE0", VA = "0x180BB85E0")]
            internal void _003C_002Ector_003Eb__1(Item item)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D90D token=0x600D90D RVA=0xBB85E0");
            }

            [Token(Token = "0x600D90E")]
            [Address(RVA = "0xBB88C0", Offset = "0xBB72C0", VA = "0x180BB88C0")]
            internal void _003C_002Ector_003Eb__3(Item child)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D90E token=0x600D90E RVA=0xBB88C0");
            }

            [Token(Token = "0x600D90F")]
            [Address(RVA = "0xBB8900", Offset = "0xBB7300", VA = "0x180BB8900")]
            internal void _003C_002Ector_003Eb__2(Item item)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D90F token=0x600D90F RVA=0xBB8900");
            }
        }

        [Token(Token = "0x2002196")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass31_0
        {
            [Token(Token = "0x400C1A1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public GameObject result;

            [Token(Token = "0x600D910")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass31_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D910 token=0x600D910 RVA=0x6C2000");
            }

            [Token(Token = "0x600D911")]
            [Address(RVA = "0xBB8A00", Offset = "0xBB7400", VA = "0x180BB8A00")]
            internal void _003CCreateItemAsync_003Eb__1()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D911 token=0x600D911 RVA=0xBB8A00");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2002197")]
        [CompilerGenerated]
        private struct _003CCreateItemAsync_003Ed__31 : IAsyncStateMachine
        {
            [Token(Token = "0x400C1A2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400C1A3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400C1A4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public SlotView _003C_003E4__this;

            [Token(Token = "0x400C1A5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public Item item;

            [Token(Token = "0x400C1A6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private _003C_003Ec__DisplayClass31_0 _003C_003E8__1;

            [Token(Token = "0x400C1A7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private CancellationToken _003CcancellationToken_003E5__2;

            [Token(Token = "0x400C1A8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x400C1A9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private TaskAwaiter<GameObject> _003C_003Eu__2;

            [Token(Token = "0x600D912")]
            [Address(RVA = "0xBB8B10", Offset = "0xBB7510", VA = "0x180BB8B10", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D912 token=0x600D912 RVA=0xBB8B10");
            }

            [Token(Token = "0x600D913")]
            [Address(RVA = "0xBB94F0", Offset = "0xBB7EF0", VA = "0x180BB94F0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D913 token=0x600D913 RVA=0xBB94F0");
            }
        }

        [Token(Token = "0x400C188")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly Slot _slot;

        [Token(Token = "0x400C189")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly PlayerBody _playerBody;

        [Token(Token = "0x400C18A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CanBeNull]
        private readonly Transform _bone;

        [Token(Token = "0x400C18B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [CanBeNull]
        private readonly Slot _backpackSlot;

        [Token(Token = "0x400C18C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [CanBeNull]
        private readonly Transform _alternativeHolsterBone;

        [Token(Token = "0x400C18D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Task LoadingJob;

        [Token(Token = "0x400C18E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Dress[] Dresses;

        [Token(Token = "0x400C18F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public readonly BindableState<Dress> MainDress;

        [Token(Token = "0x400C190")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public readonly BindableState<GameObject> ParentedModel;

        [Token(Token = "0x400C191")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private Item _item;

        [Token(Token = "0x400C192")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private GameObject _model;

        [Token(Token = "0x400C193")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private CancellationTokenSource _cancellationTokenSource;

        [Token(Token = "0x400C194")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private Action _unsubscribe;

        [Token(Token = "0x400C195")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private Action _innerUnsubscribe;

        [Token(Token = "0x400C196")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private Action _backpackBindUnsubscribe;

        [Token(Token = "0x400C197")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private Renderer[] _renderers;

        [Token(Token = "0x400C198")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private ISlotModelPositionTuner _slotModelPositionTuner;

        [Token(Token = "0x400C199")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        [CompilerGenerated]
        private EquipmentSlot EquipmentSlot__BackingField;

        [Token(Token = "0x17001EE8")]
        public GameObject Model
        {
            [Token(Token = "0x600D8F9")]
            [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
            get
            {
                // Reimplemented token=0x0600D8F9 nativeRVA=0x7227C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._model;
            }
        }

        [Token(Token = "0x17001EE9")]
        public EquipmentSlot EquipmentSlot
        {
            [Token(Token = "0x600D8FA")]
            [Address(RVA = "0xA3E400", Offset = "0xA3CE00", VA = "0x180A3E400")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600D8FA nativeRVA=0xA3E400.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.EquipmentSlot__BackingField;
            }
            [Token(Token = "0x600D8FB")]
            [Address(RVA = "0xA3E410", Offset = "0xA3CE10", VA = "0x180A3E410")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600D8FB nativeRVA=0xA3E410.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.EquipmentSlot__BackingField = value;
            }
        }

        [Token(Token = "0x17001EEA")]
        public BindableState<Item> ContainedItem
        {
            [Token(Token = "0x600D8FC")]
            [Address(RVA = "0xBB5960", Offset = "0xBB4360", VA = "0x180BB5960")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8FC token=0x600D8FC RVA=0xBB5960"); }
        }

        [Token(Token = "0x17001EEB")]
        public Renderer[] Renderers
        {
            [Token(Token = "0x600D8FD")]
            [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
            get
            {
                // Reimplemented token=0x0600D8FD nativeRVA=0x7229D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._renderers;
            }
        }

        [Token(Token = "0x600D8FE")]
        [Address(RVA = "0xBB59D0", Offset = "0xBB43D0", VA = "0x180BB59D0")]
        public SlotView(
            PlayerBody playerBody,
            Slot slot,
            [CanBeNull] Transform bone,
            EquipmentSlot equipmentSlot,
            [Optional] [CanBeNull] Slot backpackSlot,
            [Optional] [CanBeNull] Transform alternativeHolsterBone,
            bool loadItemForce = false
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8FE token=0x600D8FE RVA=0xBB59D0");
        }

        [Token(Token = "0x600D8FF")]
        [Address(RVA = "0xBB61C0", Offset = "0xBB4BC0", VA = "0x180BB61C0")]
        public void SetPositionTuner(ISlotModelPositionTuner tuner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8FF token=0x600D8FF RVA=0xBB61C0");
        }

        [Token(Token = "0x600D900")]
        [Address(RVA = "0xBB6320", Offset = "0xBB4D20", VA = "0x180BB6320")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D900 token=0x600D900 RVA=0xBB6320");
        }

        [Token(Token = "0x600D901")]
        [Address(RVA = "0xBB6440", Offset = "0xBB4E40", VA = "0x180BB6440")]
        private void LoadItem()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D901 token=0x600D901 RVA=0xBB6440");
        }

        [Token(Token = "0x600D902")]
        [Address(RVA = "0xBB64B0", Offset = "0xBB4EB0", VA = "0x180BB64B0")]
        [AsyncStateMachine(typeof(_003CCreateItemAsync_003Ed__31))]
        private Task CreateItemAsync(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D902 token=0x600D902 RVA=0xBB64B0");
        }

        [Token(Token = "0x600D903")]
        [Address(RVA = "0xBB66C0", Offset = "0xBB50C0", VA = "0x180BB66C0")]
        private void UnsubscribeFromInner()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D903 token=0x600D903 RVA=0xBB66C0");
        }

        [Token(Token = "0x600D904")]
        [Address(RVA = "0xBB67B0", Offset = "0xBB51B0", VA = "0x180BB67B0")]
        private void CancelCreating()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D904 token=0x600D904 RVA=0xBB67B0");
        }

        [Token(Token = "0x600D905")]
        [Address(RVA = "0xBB6870", Offset = "0xBB5270", VA = "0x180BB6870")]
        public void DestroyCurrentModel()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D905 token=0x600D905 RVA=0xBB6870");
        }

        [Token(Token = "0x600D906")]
        [Address(RVA = "0xBB6C90", Offset = "0xBB5690", VA = "0x180BB6C90")]
        public void ChangePositionAfterBackpackChanged()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D906 token=0x600D906 RVA=0xBB6C90");
        }

        [Token(Token = "0x600D907")]
        [Address(RVA = "0xBB6D80", Offset = "0xBB5780", VA = "0x180BB6D80")]
        private void CreateAndParent(PlayerBody playerBody, GameObject model)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D907 token=0x600D907 RVA=0xBB6D80");
        }
    }

    [Serializable]
    [Token(Token = "0x2002198")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C1AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C1AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<SlotView, bool> _003C_003E9__54_0;

        [Token(Token = "0x400C1AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<SlotView, Task> _003C_003E9__54_1;

        [Token(Token = "0x400C1AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<SlotView, bool> _003C_003E9__55_0;

        [Token(Token = "0x400C1AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<SlotView, Task> _003C_003E9__55_1;

        [Token(Token = "0x400C1AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<LoddedSkin, IEnumerable<Renderer>> _003C_003E9__56_0;

        [Token(Token = "0x400C1B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<LoddedSkin, IEnumerable<Renderer>> _003C_003E9__58_1;

        [Token(Token = "0x600D914")]
        [Address(RVA = "0xBB9550", Offset = "0xBB7F50", VA = "0x180BB9550")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D914 token=0x600D914 RVA=0xBB9550");
        }

        [Token(Token = "0x600D915")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D915 token=0x600D915 RVA=0x6C2000");
        }

        [Token(Token = "0x600D916")]
        [Address(RVA = "0xBB95F0", Offset = "0xBB7FF0", VA = "0x180BB95F0")]
        internal bool _003CInit_003Eb__54_0(SlotView x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D916 token=0x600D916 RVA=0xBB95F0");
        }

        [Token(Token = "0x600D917")]
        [Address(RVA = "0xBB9670", Offset = "0xBB8070", VA = "0x180BB9670")]
        internal Task _003CInit_003Eb__54_1(SlotView x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D917 token=0x600D917 RVA=0xBB9670");
        }

        [Token(Token = "0x600D918")]
        [Address(RVA = "0xBB95F0", Offset = "0xBB7FF0", VA = "0x180BB95F0")]
        internal bool _003CInit_003Eb__55_0(SlotView x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D918 token=0x600D918 RVA=0xBB95F0");
        }

        [Token(Token = "0x600D919")]
        [Address(RVA = "0xBB9670", Offset = "0xBB8070", VA = "0x180BB9670")]
        internal Task _003CInit_003Eb__55_1(SlotView x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D919 token=0x600D919 RVA=0xBB9670");
        }

        [Token(Token = "0x600D91A")]
        [Address(RVA = "0xBB9690", Offset = "0xBB8090", VA = "0x180BB9690")]
        internal IEnumerable<Renderer> _003CSetCustomizationSkins_003Eb__56_0(LoddedSkin x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D91A token=0x600D91A RVA=0xBB9690");
        }

        [Token(Token = "0x600D91B")]
        [Address(RVA = "0xBB9690", Offset = "0xBB8090", VA = "0x180BB9690")]
        internal IEnumerable<Renderer> _003CSetCustomizationSkin_003Eb__58_1(LoddedSkin x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D91B token=0x600D91B RVA=0xBB9690");
        }
    }

    [Token(Token = "0x2002199")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass58_0
    {
        [Token(Token = "0x400C1B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EBodyModelPart partType;

        [Token(Token = "0x400C1B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ResourceKey bundle;

        [Token(Token = "0x400C1B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayerBody _003C_003E4__this;

        [Token(Token = "0x600D91C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass58_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D91C token=0x600D91C RVA=0x6C2000");
        }

        [Token(Token = "0x600D91D")]
        [Address(RVA = "0xBB96B0", Offset = "0xBB80B0", VA = "0x180BB96B0")]
        internal void _003CSetCustomizationSkin_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D91D token=0x600D91D RVA=0xBB96B0");
        }
    }

    [Token(Token = "0x400C167")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Transform _meshTransform;

    [Token(Token = "0x400C168")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public PlayerBones PlayerBones;

    [Token(Token = "0x400C169")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private BodyDetailTrauma DetailTrauma__BackingField;

    [Token(Token = "0x400C16A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public BodyDetailTraumaMeshSwap DetailTraumaMeshSwap;

    [Token(Token = "0x400C16B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public Skeleton SkeletonRootJoint;

    [Token(Token = "0x400C16C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public Skeleton SkeletonHands;

    [Token(Token = "0x400C16D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private ResourceKey CurrentHeadKey__BackingField;

    [Token(Token = "0x400C16E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public BodyCustomization BodyCustomization;

    [Token(Token = "0x400C16F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private bool HaveHolster__BackingField;

    [Token(Token = "0x400C170")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private int _layer;

    [Token(Token = "0x400C171")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private EPlayerSide _side;

    [Token(Token = "0x400C172")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    private bool _active;

    [Token(Token = "0x400C173")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public readonly Dictionary<EBodyModelPart, LoddedSkin> BodySkins;

    [Token(Token = "0x400C174")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private PluggableBone _watches;

    [Token(Token = "0x400C175")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private BodyRenderer[] _bodyRenderers;

    [Token(Token = "0x400C176")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly List<Renderer> _bloodRendererBuffer;

    [Token(Token = "0x400C177")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private HoodedDress _hoodedDress;

    [Token(Token = "0x400C178")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public bool IsRightLegPistolHolster;

    [Token(Token = "0x400C179")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private InventoryEquipment _equipment;

    [Token(Token = "0x400C17A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private Action _unsubscribeOnDispose;

    [Token(Token = "0x400C17B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action<List<Renderer>, List<Renderer>> m_RenderersChanged;

    [Token(Token = "0x400C17C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly EquipmentSlot[] SlotNames;

    [Token(Token = "0x400C17D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    public readonly DictionaryListHydra<EquipmentSlot, SlotView> SlotViews;

    [Token(Token = "0x400C17E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private bool HasIntergratedArmor__BackingField;

    [Token(Token = "0x400C17F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC1")]
    public EClippingCustoms CustomizationClipping;

    [Token(Token = "0x400C180")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private InventoryEquipment Equipment__BackingField;

    [Token(Token = "0x400C181")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private BindableState<Item> _itemInHands;

    [Token(Token = "0x400C182")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    public BindableState<string> BodyCustomizationId;

    [Token(Token = "0x400C183")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    public BindableState<EPlayerSide> PlayerSide;

    [Token(Token = "0x400C184")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    public BindableState<EPointOfView> PointOfView;

    [Token(Token = "0x400C185")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private string _playerProfileID;

    [Token(Token = "0x400C186")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private CompositeDisposable _dispose;

    [Token(Token = "0x400C187")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private bool _isYourPlayer;

    [Token(Token = "0x17001EE2")]
    public BodyDetailTrauma DetailTrauma
    {
        [Token(Token = "0x600D8D0")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D8D0 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DetailTrauma__BackingField;
        }
        [Token(Token = "0x600D8D1")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8D1 token=0x600D8D1 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17001EE3")]
    public ResourceKey CurrentHeadKey
    {
        [Token(Token = "0x600D8D2")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D8D2 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentHeadKey__BackingField;
        }
        [Token(Token = "0x600D8D3")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8D3 token=0x600D8D3 RVA=0x7226F0"); }
    }

    [Token(Token = "0x17001EE4")]
    public bool HaveHolster
    {
        [Token(Token = "0x600D8D4")]
        [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D8D4 nativeRVA=0x8C8230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveHolster__BackingField;
        }
        [Token(Token = "0x600D8D5")]
        [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D8D5 nativeRVA=0x7A4C60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveHolster__BackingField = value;
        }
    }

    [Token(Token = "0x17001EE5")]
    public Transform MeshTransform
    {
        [Token(Token = "0x600D8D8")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600D8D8 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._meshTransform;
        }
    }

    [Token(Token = "0x17001EE6")]
    public bool HasIntergratedArmor
    {
        [Token(Token = "0x600D8D9")]
        [Address(RVA = "0xB25070", Offset = "0xB23A70", VA = "0x180B25070")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D8D9 nativeRVA=0xB25070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HasIntergratedArmor__BackingField;
        }
        [Token(Token = "0x600D8DA")]
        [Address(RVA = "0xB25080", Offset = "0xB23A80", VA = "0x180B25080")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D8DA nativeRVA=0xB25080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HasIntergratedArmor__BackingField = value;
        }
    }

    [Token(Token = "0x17001EE7")]
    public InventoryEquipment Equipment
    {
        [Token(Token = "0x600D8DB")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D8DB nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Equipment__BackingField;
        }
        [Token(Token = "0x600D8DC")]
        [Address(RVA = "0x722D20", Offset = "0x721720", VA = "0x180722D20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8DC token=0x600D8DC RVA=0x722D20"); }
    }

    [Token(Token = "0x14000282")]
    public event Action<List<Renderer>, List<Renderer>> RenderersChanged
    {
        [Token(Token = "0x600D8D6")]
        [Address(RVA = "0xBAF6C0", Offset = "0xBAE0C0", VA = "0x180BAF6C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8D6 token=0x600D8D6 RVA=0xBAF6C0"); }
        [Token(Token = "0x600D8D7")]
        [Address(RVA = "0xBAF7E0", Offset = "0xBAE1E0", VA = "0x180BAF7E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8D7 token=0x600D8D7 RVA=0xBAF7E0"); }
    }

    [Token(Token = "0x600D8DD")]
    [Address(RVA = "0xBAF900", Offset = "0xBAE300", VA = "0x180BAF900")]
    public Task Init(
        BodyCustomization customization,
        InventoryEquipment equipment,
        [CanBeNull] BindableState<Item> itemInHands,
        int layer,
        EPlayerSide playerSide,
        [Optional] [DefaultParameterValue("")] string playerProfileID,
        [Optional] Dictionary<EquipmentSlot, Transform> alternativeBones,
        bool isYourPlayer = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8DD token=0x600D8DD RVA=0xBAF900");
    }

    [Token(Token = "0x600D8DE")]
    [Address(RVA = "0xBB0BF0", Offset = "0xBAF5F0", VA = "0x180BB0BF0")]
    public Task Init(BodyCustomization customization, int layer, EPlayerSide playerSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8DE token=0x600D8DE RVA=0xBB0BF0");
    }

    [Token(Token = "0x600D8DF")]
    [Address(RVA = "0xBB10B0", Offset = "0xBAFAB0", VA = "0x180BB10B0")]
    private void SetCustomizationSkins(BodyCustomization customization, CustomizationSolver solver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8DF token=0x600D8DF RVA=0xBB10B0");
    }

    [Token(Token = "0x600D8E0")]
    [Address(RVA = "0xBB1A80", Offset = "0xBB0480", VA = "0x180BB1A80")]
    public void UpdateBodyCustomizationForObservedPlayer(bool isSpectateTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8E0 token=0x600D8E0 RVA=0xBB1A80");
    }

    [Token(Token = "0x600D8E1")]
    [Address(RVA = "0xBB1BC0", Offset = "0xBB05C0", VA = "0x180BB1BC0")]
    private void SetCustomizationSkin(PlayerCustomizationChanged playerCustomizationChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8E1 token=0x600D8E1 RVA=0xBB1BC0");
    }

    [Token(Token = "0x600D8E2")]
    [Address(RVA = "0xBB2450", Offset = "0xBB0E50", VA = "0x180BB2450")]
    private void SetWatches(WatchBundleInfo watchBundleInfo, Skeleton handsSkeleton)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8E2 token=0x600D8E2 RVA=0xBB2450");
    }

    [Token(Token = "0x600D8E3")]
    [Address(RVA = "0xBB25E0", Offset = "0xBB0FE0", VA = "0x180BB25E0")]
    public void UpdatePlayerRenders(EPointOfView pointOfView, EPlayerSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8E3 token=0x600D8E3 RVA=0xBB25E0");
    }

    [Token(Token = "0x600D8E4")]
    [Address(RVA = "0xBB2A60", Offset = "0xBB1460", VA = "0x180BB2A60")]
    public void OnSlotViewChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8E4 token=0x600D8E4 RVA=0xBB2A60");
    }

    [Token(Token = "0x600D8E5")]
    [Address(RVA = "0xBB2B40", Offset = "0xBB1540", VA = "0x180BB2B40")]
    public bool IsVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8E5 token=0x600D8E5 RVA=0xBB2B40");
    }

    [Token(Token = "0x600D8E6")]
    [Address(RVA = "0xBB2C00", Offset = "0xBB1600", VA = "0x180BB2C00")]
    public void SetSkin(KeyValuePair<EBodyModelPart, ResourceKey> part, Skeleton skeleton, bool preservePrefabHeadMesh = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8E6 token=0x600D8E6 RVA=0xBB2C00");
    }

    [Token(Token = "0x600D8E7")]
    [Address(RVA = "0xBB3040", Offset = "0xBB1A40", VA = "0x180BB3040")]
    public void ReplaceRenderers(LoddedSkin shown, List<Renderer> removed, List<Renderer> added)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8E7 token=0x600D8E7 RVA=0xBB3040");
    }

    [Token(Token = "0x600D8E8")]
    [Address(RVA = "0xBB31D0", Offset = "0xBB1BD0", VA = "0x180BB31D0")]
    private void SetForceRenderingOff(List<Renderer> renderers, bool forceOff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8E8 token=0x600D8E8 RVA=0xBB31D0");
    }

    [Token(Token = "0x600D8E9")]
    [Address(RVA = "0xBB3360", Offset = "0xBB1D60", VA = "0x180BB3360")]
    private void ReplaceBloodRenderers(List<Renderer> removed, List<Renderer> added)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8E9 token=0x600D8E9 RVA=0xBB3360");
    }

    [Token(Token = "0x600D8EA")]
    [Address(RVA = "0xBB3710", Offset = "0xBB2110", VA = "0x180BB3710")]
    private bool ContainsRenderer(List<Renderer> renderers, Renderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8EA token=0x600D8EA RVA=0xBB3710");
    }

    [Token(Token = "0x600D8EB")]
    [Address(RVA = "0xBB38C0", Offset = "0xBB22C0", VA = "0x180BB38C0")]
    public void ValidateHoodedDress(EquipmentSlot changedSlot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8EB token=0x600D8EB RVA=0xBB38C0");
    }

    [Token(Token = "0x600D8EC")]
    [Address(RVA = "0xBB38E0", Offset = "0xBB22E0", VA = "0x180BB38E0")]
    private void ValidateHoodedDress([CanBeNull] GameObject parentModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8EC token=0x600D8EC RVA=0xBB38E0");
    }

    [Token(Token = "0x600D8ED")]
    [Address(RVA = "0xBB3BD0", Offset = "0xBB25D0", VA = "0x180BB3BD0")]
    public void GetBodyRenderersNonAlloc(List<BodyRenderer> preAllocatedRenederersList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8ED token=0x600D8ED RVA=0xBB3BD0");
    }

    [Token(Token = "0x600D8EE")]
    [Address(RVA = "0xBB3F70", Offset = "0xBB2970", VA = "0x180BB3F70")]
    public void GetRenderersNonAlloc(List<Renderer> preAllocatedRenederersList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8EE token=0x600D8EE RVA=0xBB3F70");
    }

    [Token(Token = "0x600D8EF")]
    [Address(RVA = "0xBB42F0", Offset = "0xBB2CF0", VA = "0x180BB42F0")]
    public Transform GetSlotBone(EquipmentSlot slotType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8EF token=0x600D8EF RVA=0xBB42F0");
    }

    [Token(Token = "0x600D8F0")]
    [Address(RVA = "0xBB4380", Offset = "0xBB2D80", VA = "0x180BB4380")]
    public Transform GetAlternativeHolsterBone(EquipmentSlot slotType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8F0 token=0x600D8F0 RVA=0xBB4380");
    }

    [Token(Token = "0x600D8F1")]
    [Address(RVA = "0xBB4400", Offset = "0xBB2E00", VA = "0x180BB4400")]
    public void SetTemperatureForBody(float tempCelsio)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8F1 token=0x600D8F1 RVA=0xBB4400");
    }

    [Token(Token = "0x600D8F2")]
    [Address(RVA = "0xBB4550", Offset = "0xBB2F50", VA = "0x180BB4550")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8F2 token=0x600D8F2 RVA=0xBB4550");
    }

    [Token(Token = "0x600D8F3")]
    [Address(RVA = "0xBB4E10", Offset = "0xBB3810", VA = "0x180BB4E10")]
    private void OnApplicationQuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8F3 token=0x600D8F3 RVA=0xBB4E10");
    }

    [Token(Token = "0x600D8F4")]
    [Address(RVA = "0xBB4E20", Offset = "0xBB3820", VA = "0x180BB4E20")]
    public SlotView GetSlotViewByItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8F4 token=0x600D8F4 RVA=0xBB4E20");
    }

    [Token(Token = "0x600D8F5")]
    [Address(RVA = "0xBB5060", Offset = "0xBB3A60", VA = "0x180BB5060")]
    public string GetSlotViewsDebugString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8F5 token=0x600D8F5 RVA=0xBB5060");
    }

    [Token(Token = "0x600D8F6")]
    [Address(RVA = "0xBB5260", Offset = "0xBB3C60", VA = "0x180BB5260")]
    public PlayerBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8F6 token=0x600D8F6 RVA=0xBB5260");
    }

    [Token(Token = "0x600D8F7")]
    [Address(RVA = "0xBB5870", Offset = "0xBB4270", VA = "0x180BB5870")]
    static PlayerBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D8F7 token=0x600D8F7 RVA=0xBB5870");
    }
}
