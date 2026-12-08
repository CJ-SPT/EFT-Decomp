// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Jobs;
using EFT.Achievements;
using EFT.Dialogs;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Prestige;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x200211C")]
[UsedImplicitly]
public class HideoutPlayer : LocalPlayer
{
    [Token(Token = "0x200211D")]
    private sealed class HideoutSlotObserver<T> : SlotObserver<T>
        where T : class, ITogglableComponentContainer<TogglableComponent>
    {
        [Token(Token = "0x400BF9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly Func<T, T> _togglableComponentGetter;

        [Token(Token = "0x17001EBD")]
        public override T Component
        {
            [Token(Token = "0x600D66A")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D66A token=0x600D66A RVA=unavailable"); }
        }

        [Token(Token = "0x600D66B")]
        public HideoutSlotObserver(Slot slot, Func<T, T> togglableComponentGetter, Func<T, Action, Action> subscriber)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D66B token=0x600D66B RVA=unavailable");
        }
    }

    [Token(Token = "0x200211E")]
    public sealed class HideoutNightVisionTemplate : INightVisionComponentTemplate
    {
        [Token(Token = "0x17001EBE")]
        public float Intensity
        {
            [Token(Token = "0x600D66C")]
            [Address(RVA = "0xB7BA80", Offset = "0xB7A480", VA = "0x180B7BA80", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D66C token=0x600D66C RVA=0xB7BA80"); }
        }

        [Token(Token = "0x17001EBF")]
        public NightVisionComponent.EMask Mask
        {
            [Token(Token = "0x600D66D")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "5")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D66D token=0x600D66D RVA=0x90B070"); }
        }

        [Token(Token = "0x17001EC0")]
        public float MaskSize
        {
            [Token(Token = "0x600D66E")]
            [Address(RVA = "0xB7BA90", Offset = "0xB7A490", VA = "0x180B7BA90", Slot = "6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D66E token=0x600D66E RVA=0xB7BA90"); }
        }

        [Token(Token = "0x17001EC1")]
        public float NoiseIntensity
        {
            [Token(Token = "0x600D66F")]
            [Address(RVA = "0xB7BAA0", Offset = "0xB7A4A0", VA = "0x180B7BAA0", Slot = "7")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D66F token=0x600D66F RVA=0xB7BAA0"); }
        }

        [Token(Token = "0x17001EC2")]
        public float NoiseScale
        {
            [Token(Token = "0x600D670")]
            [Address(RVA = "0xB7BAB0", Offset = "0xB7A4B0", VA = "0x180B7BAB0", Slot = "8")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D670 token=0x600D670 RVA=0xB7BAB0"); }
        }

        [Token(Token = "0x17001EC3")]
        public Color32 Color
        {
            [Token(Token = "0x600D671")]
            [Address(RVA = "0xB7BAC0", Offset = "0xB7A4C0", VA = "0x180B7BAC0", Slot = "9")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D671 token=0x600D671 RVA=0xB7BAC0"); }
        }

        [Token(Token = "0x17001EC4")]
        public float DiffuseIntensity
        {
            [Token(Token = "0x600D672")]
            [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D672 token=0x600D672 RVA=0x7D5FC0"); }
        }

        [Token(Token = "0x600D673")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HideoutNightVisionTemplate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D673 token=0x600D673 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x200211F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400BF9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400BF9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__37_0;

        [Token(Token = "0x400BF9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<ThermalVisionComponent, Action, Action> _003C_003E9__38_1;

        [Token(Token = "0x400BF9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<NightVisionComponent, Action, Action> _003C_003E9__38_3;

        [Token(Token = "0x400BFA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<FaceShieldComponent, Action, Action> _003C_003E9__38_4;

        [Token(Token = "0x400BFA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<FaceShieldComponent, Action, Action> _003C_003E9__38_5;

        [Token(Token = "0x400BFA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Action _003C_003E9__38_10;

        [Token(Token = "0x400BFA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<FaceCoverMaskComponent, Action, Action> _003C_003E9__38_7;

        [Token(Token = "0x600D674")]
        [Address(RVA = "0xB7BAD0", Offset = "0xB7A4D0", VA = "0x180B7BAD0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D674 token=0x600D674 RVA=0xB7BAD0");
        }

        [Token(Token = "0x600D675")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D675 token=0x600D675 RVA=0x6C2000");
        }

        [Token(Token = "0x600D676")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CCreate_003Eb__37_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D676 token=0x600D676 RVA=0x6C2000");
        }

        [Token(Token = "0x600D677")]
        [Address(RVA = "0x7E42E0", Offset = "0x7E2CE0", VA = "0x1807E42E0")]
        internal Action _003CCreateSlotObservers_003Eb__38_1(ThermalVisionComponent tv, Action handler)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D677 token=0x600D677 RVA=0x7E42E0");
        }

        [Token(Token = "0x600D678")]
        [Address(RVA = "0x7E42E0", Offset = "0x7E2CE0", VA = "0x1807E42E0")]
        internal Action _003CCreateSlotObservers_003Eb__38_3(NightVisionComponent nv, Action handler)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D678 token=0x600D678 RVA=0x7E42E0");
        }

        [Token(Token = "0x600D679")]
        [Address(RVA = "0xB7BB70", Offset = "0xB7A570", VA = "0x180B7BB70")]
        internal Action _003CCreateSlotObservers_003Eb__38_4(FaceShieldComponent fs, Action handler)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D679 token=0x600D679 RVA=0xB7BB70");
        }

        [Token(Token = "0x600D67A")]
        [Address(RVA = "0xB7BD20", Offset = "0xB7A720", VA = "0x180B7BD20")]
        internal Action _003CCreateSlotObservers_003Eb__38_5(FaceShieldComponent fs, Action handler)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D67A token=0x600D67A RVA=0xB7BD20");
        }

        [Token(Token = "0x600D67B")]
        [Address(RVA = "0xB7BED0", Offset = "0xB7A8D0", VA = "0x180B7BED0")]
        internal Action _003CCreateSlotObservers_003Eb__38_7(FaceCoverMaskComponent _, Action _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D67B token=0x600D67B RVA=0xB7BED0");
        }

        [Token(Token = "0x600D67C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CCreateSlotObservers_003Eb__38_10()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D67C token=0x600D67C RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002120")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_0
    {
        [Token(Token = "0x400BFA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HideoutPlayer _003C_003E4__this;

        [Token(Token = "0x400BFA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action nvUnsub;

        [Token(Token = "0x400BFA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action tvUnsub;

        [Token(Token = "0x600D67D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass38_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D67D token=0x600D67D RVA=0x6C2000");
        }

        [Token(Token = "0x600D67E")]
        [Address(RVA = "0xB7C010", Offset = "0xB7AA10", VA = "0x180B7C010")]
        internal ThermalVisionComponent _003CCreateSlotObservers_003Eb__0(ThermalVisionComponent originalThermalComponent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D67E token=0x600D67E RVA=0xB7C010");
        }

        [Token(Token = "0x600D67F")]
        [Address(RVA = "0xB7C050", Offset = "0xB7AA50", VA = "0x180B7C050")]
        internal NightVisionComponent _003CCreateSlotObservers_003Eb__2(NightVisionComponent originalNVComponent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D67F token=0x600D67F RVA=0xB7C050");
        }

        [Token(Token = "0x600D680")]
        [Address(RVA = "0xB7C0F0", Offset = "0xB7AAF0", VA = "0x180B7C0F0")]
        internal void _003CCreateSlotObservers_003Eb__6()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D680 token=0x600D680 RVA=0xB7C0F0");
        }
    }

    [Token(Token = "0x2002121")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_1
    {
        [Token(Token = "0x400BFA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action togglableSub;

        [Token(Token = "0x400BFA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action hitSub;

        [Token(Token = "0x600D681")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass38_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D681 token=0x600D681 RVA=0x6C2000");
        }

        [Token(Token = "0x600D682")]
        [Address(RVA = "0x7E4B20", Offset = "0x7E3520", VA = "0x1807E4B20")]
        internal void _003CCreateSlotObservers_003Eb__8()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D682 token=0x600D682 RVA=0x7E4B20");
        }
    }

    [Token(Token = "0x2002122")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_2
    {
        [Token(Token = "0x400BFA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action togglableSub;

        [Token(Token = "0x400BFAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action hitSub;

        [Token(Token = "0x600D683")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass38_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D683 token=0x600D683 RVA=0x6C2000");
        }

        [Token(Token = "0x600D684")]
        [Address(RVA = "0x7E4B20", Offset = "0x7E3520", VA = "0x1807E4B20")]
        internal void _003CCreateSlotObservers_003Eb__9()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D684 token=0x600D684 RVA=0x7E4B20");
        }
    }

    [Token(Token = "0x2002123")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass43_0
    {
        [Token(Token = "0x400BFAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Slot playerSlot;

        [Token(Token = "0x600D685")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass43_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D685 token=0x600D685 RVA=0x6C2000");
        }

        [Token(Token = "0x600D686")]
        [Address(RVA = "0xB7C140", Offset = "0xB7AB40", VA = "0x180B7C140")]
        internal bool _003CUpdateHideoutPlayerInventory_003Eb__1(Slot slot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D686 token=0x600D686 RVA=0xB7C140");
        }
    }

    [Token(Token = "0x2002124")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass44_0
    {
        [Token(Token = "0x400BFAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool handsAreEmpty;

        [Token(Token = "0x600D687")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass44_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D687 token=0x600D687 RVA=0x6C2000");
        }

        [Token(Token = "0x600D688")]
        [Address(RVA = "0x93BD00", Offset = "0x93A700", VA = "0x18093BD00")]
        internal void _003CReleaseShootingRangeInventory_003Eb__0(Result<IEmptyHandsController> setEmptyHandsResult)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D688 token=0x600D688 RVA=0x93BD00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002125")]
    [CompilerGenerated]
    private struct _003CCreate_003Ed__37 : IAsyncStateMachine
    {
        [Token(Token = "0x400BFAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BFAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<HideoutPlayer> _003C_003Et__builder;

        [Token(Token = "0x400BFAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Profile profile;

        [Token(Token = "0x400BFB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public GameWorld gameWorld;

        [Token(Token = "0x400BFB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int playerId;

        [Token(Token = "0x400BFB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public Vector3 position;

        [Token(Token = "0x400BFB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public EUpdateQueue updateQueue;

        [Token(Token = "0x400BFB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public EUpdateMode armsUpdateMode;

        [Token(Token = "0x400BFB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public EUpdateMode bodyUpdateMode;

        [Token(Token = "0x400BFB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public CharacterControllerSpawner.Mode characterControllerMode;

        [Token(Token = "0x400BFB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public Func<float> getSensitivity;

        [Token(Token = "0x400BFB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public Func<float> getAimingSensitivity;

        [Token(Token = "0x400BFB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public string prefix;

        [Token(Token = "0x400BFBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public bool aiControl;

        [Token(Token = "0x400BFBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public OfflineInventoryController inventoryController;

        [Token(Token = "0x400BFBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public Quaternion rotation;

        [Token(Token = "0x400BFBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public string layerName;

        [Token(Token = "0x400BFBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public EPointOfView pointOfView;

        [Token(Token = "0x400BFBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public OfflineHealthController healthController;

        [Token(Token = "0x400BFC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public IStatisticsManager statisticsManager;

        [Token(Token = "0x400BFC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public QuestController questController;

        [Token(Token = "0x400BFC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        public AchievementsController achievementsController;

        [Token(Token = "0x400BFC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        public PrestigeController prestigeController;

        [Token(Token = "0x400BFC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        public ClientDialogController dialogController;

        [Token(Token = "0x400BFC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
        private HideoutPlayer _003Cplayer_003E5__2;

        [Token(Token = "0x400BFC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D689")]
        [Address(RVA = "0xB7C1B0", Offset = "0xB7ABB0", VA = "0x180B7C1B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D689 token=0x600D689 RVA=0xB7C1B0");
        }

        [Token(Token = "0x600D68A")]
        [Address(RVA = "0xB7D090", Offset = "0xB7BA90", VA = "0x180B7D090", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D68A token=0x600D68A RVA=0xB7D090");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002126")]
    [CompilerGenerated]
    private struct _003CDebugOnlyUnsureUpdateHideoutPlayerInventoryFinished_003Ed__56 : IAsyncStateMachine
    {
        [Token(Token = "0x400BFC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BFC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BFC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutPlayer _003C_003E4__this;

        [Token(Token = "0x400BFCA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003Ci_003E5__2;

        [Token(Token = "0x400BFCB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D68B")]
        [Address(RVA = "0xB7D100", Offset = "0xB7BB00", VA = "0x180B7D100", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D68B token=0x600D68B RVA=0xB7D100");
        }

        [Token(Token = "0x600D68C")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D68C token=0x600D68C RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002127")]
    [CompilerGenerated]
    private struct _003CFastForwardFromPatrol_003Ed__46 : IAsyncStateMachine
    {
        [Token(Token = "0x400BFCC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BFCD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BFCE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutPlayer _003C_003E4__this;

        [Token(Token = "0x400BFCF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D68D")]
        [Address(RVA = "0xB7D2B0", Offset = "0xB7BCB0", VA = "0x180B7D2B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D68D token=0x600D68D RVA=0xB7D2B0");
        }

        [Token(Token = "0x600D68E")]
        [Address(RVA = "0xB7D4B0", Offset = "0xB7BEB0", VA = "0x180B7D4B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D68E token=0x600D68E RVA=0xB7D4B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002128")]
    [CompilerGenerated]
    private struct _003COnGameSessionEnd_003Ed__42 : IAsyncStateMachine
    {
        [Token(Token = "0x400BFD0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BFD1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BFD2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutPlayer _003C_003E4__this;

        [Token(Token = "0x400BFD3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ExitStatus exitStatus;

        [Token(Token = "0x400BFD4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float pastTime;

        [Token(Token = "0x400BFD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string locationId;

        [Token(Token = "0x400BFD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string exitName;

        [Token(Token = "0x400BFD7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D68F")]
        [Address(RVA = "0xB7D510", Offset = "0xB7BF10", VA = "0x180B7D510", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D68F token=0x600D68F RVA=0xB7D510");
        }

        [Token(Token = "0x600D690")]
        [Address(RVA = "0xB7DA50", Offset = "0xB7C450", VA = "0x180B7DA50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D690 token=0x600D690 RVA=0xB7DA50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002129")]
    [CompilerGenerated]
    private struct _003CReleaseShootingRangeInventory_003Ed__44 : IAsyncStateMachine
    {
        [Token(Token = "0x400BFD8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BFD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BFDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutPlayer _003C_003E4__this;

        [Token(Token = "0x400BFDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass44_0 _003C_003E8__1;

        [Token(Token = "0x400BFDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400BFDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600D691")]
        [Address(RVA = "0xB7DAB0", Offset = "0xB7C4B0", VA = "0x180B7DAB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D691 token=0x600D691 RVA=0xB7DAB0");
        }

        [Token(Token = "0x600D692")]
        [Address(RVA = "0xB7E760", Offset = "0xB7D160", VA = "0x180B7E760", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D692 token=0x600D692 RVA=0xB7E760");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200212A")]
    [CompilerGenerated]
    private struct _003CUpdateHideoutBundles_003Ed__47 : IAsyncStateMachine
    {
        [Token(Token = "0x400BFDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BFDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BFE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Profile profile;

        [Token(Token = "0x400BFE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public YieldDelegate yield;

        [Token(Token = "0x400BFE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D693")]
        [Address(RVA = "0xB7E7C0", Offset = "0xB7D1C0", VA = "0x180B7E7C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D693 token=0x600D693 RVA=0xB7E7C0");
        }

        [Token(Token = "0x600D694")]
        [Address(RVA = "0xB7EC20", Offset = "0xB7D620", VA = "0x180B7EC20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D694 token=0x600D694 RVA=0xB7EC20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200212B")]
    [CompilerGenerated]
    private struct _003CUpdateHideoutPlayerInventory_003Ed__43 : IAsyncStateMachine
    {
        [Token(Token = "0x400BFE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BFE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BFE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutPlayer _003C_003E4__this;

        [Token(Token = "0x400BFE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Item _003CbackendItemInHands_003E5__2;

        [Token(Token = "0x400BFE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400BFE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap2;

        [Token(Token = "0x400BFE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private DebugTimeMeasurer.Token _003C_003E7__wrap3;

        [Token(Token = "0x400BFEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x400BFEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private Item _003Citem_003E5__5;

        [Token(Token = "0x600D695")]
        [Address(RVA = "0xB7EC80", Offset = "0xB7D680", VA = "0x180B7EC80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D695 token=0x600D695 RVA=0xB7EC80");
        }

        [Token(Token = "0x600D696")]
        [Address(RVA = "0xB80000", Offset = "0xB7EA00", VA = "0x180B80000", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D696 token=0x600D696 RVA=0xB80000");
        }
    }

    [Token(Token = "0x400BF92")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCF0")]
    private readonly NightVisionComponent _nightVision;

    [Token(Token = "0x400BF93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCF8")]
    private bool _isInShootingRange;

    [Token(Token = "0x400BF94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD00")]
    private PlayerInventoryController _shootingRangeInventory;

    [Token(Token = "0x400BF95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD08")]
    private Action _slotObserversUnsubscriber;

    [Token(Token = "0x400BF96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD10")]
    private NightVisionComponent _lastNightVision;

    [Token(Token = "0x400BF97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD18")]
    [CompilerGenerated]
    private OfflineInventoryController OriginalInventory__BackingField;

    [Token(Token = "0x400BF98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD20")]
    [CompilerGenerated]
    private bool IsInPatrol__BackingField;

    [Token(Token = "0x400BF99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD21")]
    [CompilerGenerated]
    private bool IsUpdateHideoutPlayerInventoryInProgress__BackingField;

    [Token(Token = "0x400BF9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD28")]
    [CompilerGenerated]
    private ClientDialogController DialogController__BackingField;

    [Token(Token = "0x17001EB3")]
    public OfflineInventoryController OriginalInventory
    {
        [Token(Token = "0x600D643")]
        [Address(RVA = "0xB78A80", Offset = "0xB77480", VA = "0x180B78A80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D643 nativeRVA=0xB78A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OriginalInventory__BackingField;
        }
        [Token(Token = "0x600D644")]
        [Address(RVA = "0xB78A90", Offset = "0xB77490", VA = "0x180B78A90")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D644 token=0x600D644 RVA=0xB78A90"); }
    }

    [Token(Token = "0x17001EB4")]
    public InventoryController ShootingRangeInventory
    {
        [Token(Token = "0x600D645")]
        [Address(RVA = "0xB78AF0", Offset = "0xB774F0", VA = "0x180B78AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D645 token=0x600D645 RVA=0xB78AF0"); }
    }

    [Token(Token = "0x17001EB5")]
    public bool IsInPatrol
    {
        [Token(Token = "0x600D646")]
        [Address(RVA = "0xB78B00", Offset = "0xB77500", VA = "0x180B78B00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D646 nativeRVA=0xB78B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInPatrol__BackingField;
        }
        [Token(Token = "0x600D647")]
        [Address(RVA = "0xB78B10", Offset = "0xB77510", VA = "0x180B78B10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D647 nativeRVA=0xB78B10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInPatrol__BackingField = value;
        }
    }

    [Token(Token = "0x17001EB6")]
    public bool IsUpdateHideoutPlayerInventoryInProgress
    {
        [Token(Token = "0x600D648")]
        [Address(RVA = "0xB78B20", Offset = "0xB77520", VA = "0x180B78B20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D648 nativeRVA=0xB78B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsUpdateHideoutPlayerInventoryInProgress__BackingField;
        }
        [Token(Token = "0x600D649")]
        [Address(RVA = "0xB78B30", Offset = "0xB77530", VA = "0x180B78B30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D649 nativeRVA=0xB78B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsUpdateHideoutPlayerInventoryInProgress__BackingField = value;
        }
    }

    [Token(Token = "0x17001EB7")]
    public bool NightVisionActive
    {
        [Token(Token = "0x600D64A")]
        [Address(RVA = "0xB78B40", Offset = "0xB77540", VA = "0x180B78B40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D64A token=0x600D64A RVA=0xB78B40"); }
    }

    [Token(Token = "0x17001EB8")]
    public override EPointOfView PointOfView
    {
        [Token(Token = "0x600D64B")]
        [Address(RVA = "0xB78BD0", Offset = "0xB775D0", VA = "0x180B78BD0", Slot = "88")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D64B token=0x600D64B RVA=0xB78BD0"); }
        [Token(Token = "0x600D64C")]
        [Address(RVA = "0xB78C20", Offset = "0xB77620", VA = "0x180B78C20", Slot = "89")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D64C token=0x600D64C RVA=0xB78C20"); }
    }

    [Token(Token = "0x17001EB9")]
    public bool VisorVisibility
    {
        [Token(Token = "0x600D64D")]
        [Address(RVA = "0xB78D20", Offset = "0xB77720", VA = "0x180B78D20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D64D token=0x600D64D RVA=0xB78D20"); }
    }

    [Token(Token = "0x17001EBA")]
    public bool FaceCoverMaskVisibility
    {
        [Token(Token = "0x600D64E")]
        [Address(RVA = "0xB78E20", Offset = "0xB77820", VA = "0x180B78E20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D64E token=0x600D64E RVA=0xB78E20"); }
    }

    [Token(Token = "0x17001EBB")]
    public override InventoryController InventoryController
    {
        [Token(Token = "0x600D64F")]
        [Address(RVA = "0xB78F80", Offset = "0xB77980", VA = "0x180B78F80", Slot = "166")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D64F token=0x600D64F RVA=0xB78F80"); }
    }

    [Token(Token = "0x17001EBC")]
    public new ClientDialogController DialogController
    {
        [Token(Token = "0x600D650")]
        [Address(RVA = "0xB78FA0", Offset = "0xB779A0", VA = "0x180B78FA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D650 nativeRVA=0xB78FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DialogController__BackingField;
        }
        [Token(Token = "0x600D651")]
        [Address(RVA = "0xB78FB0", Offset = "0xB779B0", VA = "0x180B78FB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D651 token=0x600D651 RVA=0xB78FB0"); }
    }

    [Token(Token = "0x600D642")]
    [Address(RVA = "0xB789D0", Offset = "0xB773D0", VA = "0x180B789D0", Slot = "110")]
    protected override void UpdateBreathStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D642 token=0x600D642 RVA=0xB789D0");
    }

    [Token(Token = "0x600D652")]
    [Address(RVA = "0xB79010", Offset = "0xB77A10", VA = "0x180B79010")]
    [AsyncStateMachine(typeof(_003CCreate_003Ed__37))]
    public static Task<HideoutPlayer> Create(
        GameWorld gameWorld,
        int playerId,
        Vector3 position,
        Quaternion rotation,
        string layerName,
        string prefix,
        EPointOfView pointOfView,
        Profile profile,
        bool aiControl,
        EUpdateQueue updateQueue,
        EUpdateMode armsUpdateMode,
        EUpdateMode bodyUpdateMode,
        CharacterControllerSpawner.Mode characterControllerMode,
        Func<float> getSensitivity,
        Func<float> getAimingSensitivity,
        IStatisticsManager statisticsManager,
        QuestController questController,
        AchievementsController achievementsController,
        PrestigeController prestigeController,
        ClientDialogController dialogController,
        OfflineHealthController healthController,
        OfflineInventoryController inventoryController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D652 token=0x600D652 RVA=0xB79010");
    }

    [Token(Token = "0x600D653")]
    [Address(RVA = "0xB796D0", Offset = "0xB780D0", VA = "0x180B796D0", Slot = "144")]
    protected override void CreateSlotObservers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D653 token=0x600D653 RVA=0xB796D0");
    }

    [Token(Token = "0x600D654")]
    [Address(RVA = "0xB7A440", Offset = "0xB78E40", VA = "0x180B7A440")]
    private void NightVisionHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D654 token=0x600D654 RVA=0xB7A440");
    }

    [Token(Token = "0x600D655")]
    [Address(RVA = "0xB7A6A0", Offset = "0xB790A0", VA = "0x180B7A6A0")]
    private void ThermalVisionHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D655 token=0x600D655 RVA=0xB7A6A0");
    }

    [Token(Token = "0x600D656")]
    [Address(RVA = "0xB7A7E0", Offset = "0xB791E0", VA = "0x180B7A7E0")]
    public void ToggleNightVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D656 token=0x600D656 RVA=0xB7A7E0");
    }

    [Token(Token = "0x600D657")]
    [Address(RVA = "0xB7A8A0", Offset = "0xB792A0", VA = "0x180B7A8A0", Slot = "225")]
    [AsyncStateMachine(typeof(_003COnGameSessionEnd_003Ed__42))]
    public override Task OnGameSessionEnd(ExitStatus exitStatus, float pastTime, string locationId, string exitName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D657 token=0x600D657 RVA=0xB7A8A0");
    }

    [Token(Token = "0x600D658")]
    [Address(RVA = "0xB7AB40", Offset = "0xB79540", VA = "0x180B7AB40")]
    [AsyncStateMachine(typeof(_003CUpdateHideoutPlayerInventory_003Ed__43))]
    public Task UpdateHideoutPlayerInventory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D658 token=0x600D658 RVA=0xB7AB40");
    }

    [Token(Token = "0x600D659")]
    [Address(RVA = "0xB7AD00", Offset = "0xB79700", VA = "0x180B7AD00")]
    [AsyncStateMachine(typeof(_003CReleaseShootingRangeInventory_003Ed__44))]
    public Task ReleaseShootingRangeInventory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D659 token=0x600D659 RVA=0xB7AD00");
    }

    [Token(Token = "0x600D65A")]
    [Address(RVA = "0xB7AEB0", Offset = "0xB798B0", VA = "0x180B7AEB0")]
    public void SetPatrol(bool patrol)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D65A token=0x600D65A RVA=0xB7AEB0");
    }

    [Token(Token = "0x600D65B")]
    [Address(RVA = "0xB7B010", Offset = "0xB79A10", VA = "0x180B7B010")]
    [AsyncStateMachine(typeof(_003CFastForwardFromPatrol_003Ed__46))]
    private Task FastForwardFromPatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D65B token=0x600D65B RVA=0xB7B010");
    }

    [Token(Token = "0x600D65C")]
    [Address(RVA = "0xB7B1C0", Offset = "0xB79BC0", VA = "0x180B7B1C0")]
    [AsyncStateMachine(typeof(_003CUpdateHideoutBundles_003Ed__47))]
    private static Task UpdateHideoutBundles(Profile profile, YieldDelegate yield)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D65C token=0x600D65C RVA=0xB7B1C0");
    }

    [Token(Token = "0x600D65D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "228")]
    public override void ExecuteSkill(Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D65D token=0x600D65D RVA=0x6C2000");
    }

    [Token(Token = "0x600D65E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "189")]
    public override void ExecuteShotSkill(Item weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D65E token=0x600D65E RVA=0x6C2000");
    }

    [Token(Token = "0x600D65F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "137")]
    protected override void OnSkillLevelChanged(BaseSkill skill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D65F token=0x600D65F RVA=0x6C2000");
    }

    [Token(Token = "0x600D660")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "139")]
    protected override void OnWeaponMastered(Mastering masterSkill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D660 token=0x600D660 RVA=0x6C2000");
    }

    [Token(Token = "0x600D661")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "143")]
    protected override void InitVaultingComponent(bool aiControlled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D661 token=0x600D661 RVA=0x6C2000");
    }

    [Token(Token = "0x600D662")]
    [Address(RVA = "0xB7B3C0", Offset = "0xB79DC0", VA = "0x180B7B3C0", Slot = "160")]
    protected override void UpdatePhones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D662 token=0x600D662 RVA=0xB7B3C0");
    }

    [Token(Token = "0x600D663")]
    [Address(RVA = "0xB7B570", Offset = "0xB79F70", VA = "0x180B7B570")]
    public void SetHeadphonesActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D663 token=0x600D663 RVA=0xB7B570");
    }

    [Token(Token = "0x600D664")]
    [Address(RVA = "0xB7B590", Offset = "0xB79F90", VA = "0x180B7B590")]
    private void DisableHeadphones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D664 token=0x600D664 RVA=0xB7B590");
    }

    [Token(Token = "0x600D665")]
    [Address(RVA = "0xB7B620", Offset = "0xB7A020", VA = "0x180B7B620")]
    [AsyncStateMachine(typeof(_003CDebugOnlyUnsureUpdateHideoutPlayerInventoryFinished_003Ed__56))]
    [Conditional("DEBUG")]
    [Conditional("CONSOLE")]
    private void DebugOnlyUnsureUpdateHideoutPlayerInventoryFinished()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D665 token=0x600D665 RVA=0xB7B620");
    }

    [Token(Token = "0x600D666")]
    [Address(RVA = "0xB7B7E0", Offset = "0xB7A1E0", VA = "0x180B7B7E0")]
    public HideoutPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D666 token=0x600D666 RVA=0xB7B7E0");
    }

    [Token(Token = "0x600D667")]
    [Address(RVA = "0xB7B910", Offset = "0xB7A310", VA = "0x180B7B910")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(ExitStatus exitStatus, float pastTime, string locationId, string exitName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D667 token=0x600D667 RVA=0xB7B910");
    }

    [Token(Token = "0x600D668")]
    [Address(RVA = "0xB7B920", Offset = "0xB7A320", VA = "0x180B7B920")]
    [CompilerGenerated]
    private void _003CUpdateHideoutPlayerInventory_003Eb__43_0(Result<IHandsController> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D668 token=0x600D668 RVA=0xB7B920");
    }

    [Token(Token = "0x600D669")]
    [Address(RVA = "0xB7B9D0", Offset = "0xB7A3D0", VA = "0x180B7B9D0")]
    [CompilerGenerated]
    private void _003CUpdateHideoutPlayerInventory_003Eb__43_2(Result<IHandsController> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D669 token=0x600D669 RVA=0xB7B9D0");
    }
}
