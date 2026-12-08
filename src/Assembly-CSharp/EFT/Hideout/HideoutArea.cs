// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cinemachine;
using EFT.Customization;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20024DE")]
public sealed class HideoutArea : MonoBehaviour, IHideoutAreaWrapper, IInteractive
{
    [Serializable]
    [Token(Token = "0x20024DF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D01A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D01B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<Item, GameObject>, GameObject> _003C_003E9__67_0;

        [Token(Token = "0x600E817")]
        [Address(RVA = "0xCEAD30", Offset = "0xCE9730", VA = "0x180CEAD30")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E817 token=0x600E817 RVA=0xCEAD30");
        }

        [Token(Token = "0x600E818")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E818 token=0x600E818 RVA=0x6C2000");
        }

        [Token(Token = "0x600E819")]
        [Address(RVA = "0xCEADD0", Offset = "0xCE97D0", VA = "0x180CEADD0")]
        internal GameObject _003CRemoveProducedItems_003Eb__67_0(KeyValuePair<Item, GameObject> go)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E819 token=0x600E819 RVA=0xCEADD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024E0")]
    [CompilerGenerated]
    private struct _003CGetVideocardInstaller_003Ed__65 : IAsyncStateMachine
    {
        [Token(Token = "0x400D01C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D01D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<VideocardInstaller> _003C_003Et__builder;

        [Token(Token = "0x400D01E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutArea _003C_003E4__this;

        [Token(Token = "0x400D01F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private VideocardInstaller _003Cinstaller_003E5__2;

        [Token(Token = "0x400D020")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E81A")]
        [Address(RVA = "0xCEAE10", Offset = "0xCE9810", VA = "0x180CEAE10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E81A token=0x600E81A RVA=0xCEAE10");
        }

        [Token(Token = "0x600E81B")]
        [Address(RVA = "0xCEB2D0", Offset = "0xCE9CD0", VA = "0x180CEB2D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E81B token=0x600E81B RVA=0xCEB2D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024E1")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__52 : IAsyncStateMachine
    {
        [Token(Token = "0x400D021")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D022")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D023")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutArea _003C_003E4__this;

        [Token(Token = "0x400D024")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public AreaData areaData;

        [Token(Token = "0x400D025")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public HideoutCustomizationController customizationController;

        [Token(Token = "0x400D026")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public InventoryController inventoryController;

        [Token(Token = "0x400D027")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Profile profile;

        [Token(Token = "0x400D028")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<VideocardInstaller> _003C_003Eu__1;

        [Token(Token = "0x600E81C")]
        [Address(RVA = "0xCEB340", Offset = "0xCE9D40", VA = "0x180CEB340", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E81C token=0x600E81C RVA=0xCEB340");
        }

        [Token(Token = "0x600E81D")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E81D token=0x600E81D RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024E2")]
    [CompilerGenerated]
    private struct _003CInitVideocardInstaller_003Ed__66 : IAsyncStateMachine
    {
        [Token(Token = "0x400D029")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D02A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D02B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public VideocardInstaller installer;

        [Token(Token = "0x400D02C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutArea _003C_003E4__this;

        [Token(Token = "0x400D02D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private PermanentProducer _003CpermanentProducer_003E5__2;

        [Token(Token = "0x400D02E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E81E")]
        [Address(RVA = "0xCEC550", Offset = "0xCEAF50", VA = "0x180CEC550", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E81E token=0x600E81E RVA=0xCEC550");
        }

        [Token(Token = "0x600E81F")]
        [Address(RVA = "0xCECB80", Offset = "0xCEB580", VA = "0x180CECB80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E81F token=0x600E81F RVA=0xCECB80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024E3")]
    [CompilerGenerated]
    private struct _003CSetupItem_003Ed__64 : IAsyncStateMachine
    {
        [Token(Token = "0x400D02F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D030")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D031")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameObject spawnedObject;

        [Token(Token = "0x400D032")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Item item;

        [Token(Token = "0x400D033")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Rigidbody _003CspawnedRigidbody_003E5__2;

        [Token(Token = "0x400D034")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private BoxCollider _003CresultCollider_003E5__3;

        [Token(Token = "0x400D035")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E820")]
        [Address(RVA = "0xCECBE0", Offset = "0xCEB5E0", VA = "0x180CECBE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E820 token=0x600E820 RVA=0xCECBE0");
        }

        [Token(Token = "0x600E821")]
        [Address(RVA = "0xCEDCA0", Offset = "0xCEC6A0", VA = "0x180CEDCA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E821 token=0x600E821 RVA=0xCEDCA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024E4")]
    [CompilerGenerated]
    private struct _003CSpawnProducedItems_003Ed__63 : IAsyncStateMachine
    {
        [Token(Token = "0x400D036")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D037")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D038")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Item[] items;

        [Token(Token = "0x400D039")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutArea _003C_003E4__this;

        [Token(Token = "0x400D03A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private ObjectsFactory _003Cfactory_003E5__2;

        [Token(Token = "0x400D03B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private List<Task> _003Ctasks_003E5__3;

        [Token(Token = "0x400D03C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private List<GameObject> _003CspawnedObjects_003E5__4;

        [Token(Token = "0x400D03D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private Item[] _003C_003E7__wrap4;

        [Token(Token = "0x400D03E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private int _003C_003E7__wrap5;

        [Token(Token = "0x400D03F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private Item _003Citem_003E5__7;

        [Token(Token = "0x400D040")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<GameObject> _003C_003Eu__1;

        [Token(Token = "0x400D041")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600E822")]
        [Address(RVA = "0xCEDD00", Offset = "0xCEC700", VA = "0x180CEDD00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E822 token=0x600E822 RVA=0xCEDD00");
        }

        [Token(Token = "0x600E823")]
        [Address(RVA = "0xCEEA00", Offset = "0xCED400", VA = "0x180CEEA00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E823 token=0x600E823 RVA=0xCEEA00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024E5")]
    [CompilerGenerated]
    private struct _003CSwitchAreaLevels_003Ed__58 : IAsyncStateMachine
    {
        [Token(Token = "0x400D042")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D043")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D044")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutArea _003C_003E4__this;

        [Token(Token = "0x400D045")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private VideocardInstaller _003ColdInstaller_003E5__2;

        [Token(Token = "0x400D046")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<VideocardInstaller> _003C_003Eu__1;

        [Token(Token = "0x400D047")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600E824")]
        [Address(RVA = "0xCEEA60", Offset = "0xCED460", VA = "0x180CEEA60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E824 token=0x600E824 RVA=0xCEEA60");
        }

        [Token(Token = "0x600E825")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E825 token=0x600E825 RVA=0x9C8840");
        }
    }

    [Token(Token = "0x400D007")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private HideoutAreaTrigger _trigger;

    [Token(Token = "0x400D008")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Color _highlightColor;

    [Token(Token = "0x400D009")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AreaTemplate _areaTemplate;

    [Token(Token = "0x400D00A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [Space]
    [SerializeField]
    private HideoutAreaDefaultLevel _areaDefaultLevel;

    [Token(Token = "0x400D00B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private HideoutAreaLevel[] _areaLevels;

    [Token(Token = "0x400D00C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [Space]
    [SerializeField]
    private CinemachineVirtualCamera _areaCamera;

    [Token(Token = "0x400D00D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private CinemachineVirtualCamera _specialActionCamera;

    [Token(Token = "0x400D00E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Transform _areaIconPoint;

    [Token(Token = "0x400D00F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [Space]
    [SerializeField]
    private EFT.Interactive.HideoutDialogEntryPoint[] _dialogEntryPoints;

    [Token(Token = "0x400D010")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private AreaData _data;

    [Token(Token = "0x400D011")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private HideoutAreaLevel _currentLevel;

    [Token(Token = "0x400D012")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private ELightingLevel _lightingLevel;

    [Token(Token = "0x400D013")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private HideoutCustomizationController _customizationController;

    [Token(Token = "0x400D014")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly Dictionary<string, KeyValuePair<Item, GameObject>> _producedItems;

    [Token(Token = "0x400D015")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private UIParent _disposableBindings;

    [Token(Token = "0x400D016")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private VideocardInstaller _videocardInstaller;

    [Token(Token = "0x400D017")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private HideoutAreaStashController StashController__BackingField;

    [Token(Token = "0x400D018")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action m_LightLevelChanged;

    [Token(Token = "0x400D019")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private AreaLevelAudio AudioAmbiance__BackingField;

    [Token(Token = "0x17002182")]
    public HideoutAreaStashController StashController
    {
        [Token(Token = "0x600E7EC")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E7EC nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StashController__BackingField;
        }
        [Token(Token = "0x600E7ED")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7ED token=0x600E7ED RVA=0x722B60"); }
    }

    [Token(Token = "0x17002183")]
    public AreaData Data
    {
        [Token(Token = "0x600E7F0")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x0600E7F0 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._data;
        }
    }

    [Token(Token = "0x17002184")]
    public HideoutArea Area
    {
        [Token(Token = "0x600E7F1")]
        [Address(RVA = "0xCE87D0", Offset = "0xCE71D0", VA = "0x180CE87D0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7F1 token=0x600E7F1 RVA=0xCE87D0"); }
    }

    [Token(Token = "0x17002185")]
    public AreaTemplate AreaTemplate
    {
        [Token(Token = "0x600E7F2")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600E7F2 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._areaTemplate;
        }
    }

    [Token(Token = "0x17002186")]
    public HideoutAreaDefaultLevel AreaDefaultLevel
    {
        [Token(Token = "0x600E7F3")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x0600E7F3 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._areaDefaultLevel;
        }
    }

    [Token(Token = "0x17002187")]
    public HideoutAreaLevel[] AreaLevels
    {
        [Token(Token = "0x600E7F4")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x0600E7F4 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._areaLevels;
        }
    }

    [Token(Token = "0x17002188")]
    public HideoutAreaLevel CurrentLevel
    {
        [Token(Token = "0x600E7F5")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x0600E7F5 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentLevel;
        }
    }

    [Token(Token = "0x17002189")]
    public Transform HighlightTransform
    {
        [Token(Token = "0x600E7F6")]
        [Address(RVA = "0xCE87E0", Offset = "0xCE71E0", VA = "0x180CE87E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7F6 token=0x600E7F6 RVA=0xCE87E0"); }
        [Token(Token = "0x600E7F7")]
        [Address(RVA = "0xCE8800", Offset = "0xCE7200", VA = "0x180CE8800")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7F7 token=0x600E7F7 RVA=0xCE8800"); }
    }

    [Token(Token = "0x1700218A")]
    public Color HighlightColor
    {
        [Token(Token = "0x600E7F8")]
        [Address(RVA = "0xCE8870", Offset = "0xCE7270", VA = "0x180CE8870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7F8 token=0x600E7F8 RVA=0xCE8870"); }
    }

    [Token(Token = "0x1700218B")]
    public CinemachineVirtualCamera AreaCamera
    {
        [Token(Token = "0x600E7F9")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x0600E7F9 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._areaCamera;
        }
    }

    [Token(Token = "0x1700218C")]
    public CinemachineVirtualCamera SpecialActionCamera
    {
        [Token(Token = "0x600E7FA")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x0600E7FA nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._specialActionCamera;
        }
    }

    [Token(Token = "0x1700218D")]
    public Transform AreaIconPoint
    {
        [Token(Token = "0x600E7FB")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x0600E7FB nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._areaIconPoint;
        }
    }

    [Token(Token = "0x1700218E")]
    public AreaLevelAudio AudioAmbiance
    {
        [Token(Token = "0x600E7FC")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E7FC nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AudioAmbiance__BackingField;
        }
        [Token(Token = "0x600E7FD")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7FD token=0x600E7FD RVA=0x722C40"); }
    }

    [Token(Token = "0x1700218F")]
    public EFT.Interactive.HideoutDialogEntryPoint[] DialogEntryPoints
    {
        [Token(Token = "0x600E7FE")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x0600E7FE nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._dialogEntryPoints;
        }
    }

    [Token(Token = "0x140002AD")]
    public event Action LightLevelChanged
    {
        [Token(Token = "0x600E7EE")]
        [Address(RVA = "0xCE85D0", Offset = "0xCE6FD0", VA = "0x180CE85D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7EE token=0x600E7EE RVA=0xCE85D0"); }
        [Token(Token = "0x600E7EF")]
        [Address(RVA = "0xCE86D0", Offset = "0xCE70D0", VA = "0x180CE86D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7EF token=0x600E7EF RVA=0xCE86D0"); }
    }

    [Token(Token = "0x600E7FF")]
    [Address(RVA = "0xCE8880", Offset = "0xCE7280", VA = "0x180CE8880")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__52))]
    public void Init(
        AreaData areaData,
        InventoryController inventoryController,
        Profile profile,
        HideoutCustomizationController customizationController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E7FF token=0x600E7FF RVA=0xCE8880");
    }

    [Token(Token = "0x600E800")]
    [Address(RVA = "0xCE8BB0", Offset = "0xCE75B0", VA = "0x180CE8BB0")]
    private void OnHideoutCustomizationChanged(Dictionary<EHideoutCustomizationType, HideoutCustomizationItem> customizationPack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E800 token=0x600E800 RVA=0xCE8BB0");
    }

    [Token(Token = "0x600E801")]
    [Address(RVA = "0xCE8BE0", Offset = "0xCE75E0", VA = "0x180CE8BE0")]
    private void UpdateVisibility(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E801 token=0x600E801 RVA=0xCE8BE0");
    }

    [Token(Token = "0x600E802")]
    [Address(RVA = "0xCE8D50", Offset = "0xCE7750", VA = "0x180CE8D50")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E802 token=0x600E802 RVA=0xCE8D50");
    }

    [Token(Token = "0x600E803")]
    [Address(RVA = "0xCE8D90", Offset = "0xCE7790", VA = "0x180CE8D90")]
    private void UpdateAreaStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E803 token=0x600E803 RVA=0xCE8D90");
    }

    [Token(Token = "0x600E804")]
    [Address(RVA = "0xCE8E10", Offset = "0xCE7810", VA = "0x180CE8E10")]
    private void UpdateLightStatus(ELightStatus lightStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E804 token=0x600E804 RVA=0xCE8E10");
    }

    [Token(Token = "0x600E805")]
    [Address(RVA = "0xCE8E40", Offset = "0xCE7840", VA = "0x180CE8E40")]
    [AsyncStateMachine(typeof(_003CSwitchAreaLevels_003Ed__58))]
    private void SwitchAreaLevels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E805 token=0x600E805 RVA=0xCE8E40");
    }

    [Token(Token = "0x600E806")]
    [Address(RVA = "0xCE9010", Offset = "0xCE7A10", VA = "0x180CE9010")]
    private void UpdateAudioSource(AreaLevelAudio source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E806 token=0x600E806 RVA=0xCE9010");
    }

    [Token(Token = "0x600E807")]
    [Address(RVA = "0xCE92D0", Offset = "0xCE7CD0", VA = "0x180CE92D0")]
    private void AreaUpgradeHandler(bool silent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E807 token=0x600E807 RVA=0xCE92D0");
    }

    [Token(Token = "0x600E808")]
    [Address(RVA = "0xCE94C0", Offset = "0xCE7EC0", VA = "0x180CE94C0")]
    public void SetLightingLevel(ELightingLevel level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E808 token=0x600E808 RVA=0xCE94C0");
    }

    [Token(Token = "0x600E809")]
    [Address(RVA = "0xCE95D0", Offset = "0xCE7FD0", VA = "0x180CE95D0")]
    public void EnableIlluminationLevels(IReadOnlyCollection<ELightingLevel> availableLevels)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E809 token=0x600E809 RVA=0xCE95D0");
    }

    [Token(Token = "0x600E80A")]
    [Address(RVA = "0xCE9640", Offset = "0xCE8040", VA = "0x180CE9640")]
    [AsyncStateMachine(typeof(_003CSpawnProducedItems_003Ed__63))]
    public Task SpawnProducedItems(Item[] items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E80A token=0x600E80A RVA=0xCE9640");
    }

    [Token(Token = "0x600E80B")]
    [Address(RVA = "0xCE9860", Offset = "0xCE8260", VA = "0x180CE9860")]
    [AsyncStateMachine(typeof(_003CSetupItem_003Ed__64))]
    private Task SetupItem(GameObject spawnedObject, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E80B token=0x600E80B RVA=0xCE9860");
    }

    [Token(Token = "0x600E80C")]
    [Address(RVA = "0xCE9A70", Offset = "0xCE8470", VA = "0x180CE9A70")]
    [AsyncStateMachine(typeof(_003CGetVideocardInstaller_003Ed__65))]
    private Task<VideocardInstaller> GetVideocardInstaller()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E80C token=0x600E80C RVA=0xCE9A70");
    }

    [Token(Token = "0x600E80D")]
    [Address(RVA = "0xCE9BF0", Offset = "0xCE85F0", VA = "0x180CE9BF0")]
    [AsyncStateMachine(typeof(_003CInitVideocardInstaller_003Ed__66))]
    private Task InitVideocardInstaller(VideocardInstaller installer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E80D token=0x600E80D RVA=0xCE9BF0");
    }

    [Token(Token = "0x600E80E")]
    [Address(RVA = "0xCE9E00", Offset = "0xCE8800", VA = "0x180CE9E00")]
    public void RemoveProducedItems(IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E80E token=0x600E80E RVA=0xCE9E00");
    }

    [Token(Token = "0x600E80F")]
    [Address(RVA = "0xCEA380", Offset = "0xCE8D80", VA = "0x180CEA380")]
    public void AttachVideocard(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E80F token=0x600E80F RVA=0xCEA380");
    }

    [Token(Token = "0x600E810")]
    [Address(RVA = "0xCEA510", Offset = "0xCE8F10", VA = "0x180CEA510")]
    public void DetachVideocard()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E810 token=0x600E810 RVA=0xCEA510");
    }

    [Token(Token = "0x600E811")]
    [Address(RVA = "0xCEA600", Offset = "0xCE9000", VA = "0x180CEA600")]
    private void CollectDialogEntryPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E811 token=0x600E811 RVA=0xCEA600");
    }

    [Token(Token = "0x600E812")]
    [Address(RVA = "0xCEA6A0", Offset = "0xCE90A0", VA = "0x180CEA6A0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E812 token=0x600E812 RVA=0xCEA6A0");
    }

    [Token(Token = "0x600E813")]
    [Address(RVA = "0xCEA7E0", Offset = "0xCE91E0", VA = "0x180CEA7E0")]
    public HideoutArea()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E813 token=0x600E813 RVA=0xCEA7E0");
    }

    [Token(Token = "0x600E814")]
    [Address(RVA = "0xCE8E40", Offset = "0xCE7840", VA = "0x180CE8E40")]
    [CompilerGenerated]
    private void _003CInit_003Eb__52_0(bool silent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E814 token=0x600E814 RVA=0xCE8E40");
    }

    [Token(Token = "0x600E815")]
    [Address(RVA = "0xCEAA50", Offset = "0xCE9450", VA = "0x180CEAA50")]
    [CompilerGenerated]
    private void _003CInit_003Eb__52_1(bool isSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E815 token=0x600E815 RVA=0xCEAA50");
    }

    [Token(Token = "0x600E816")]
    [Address(RVA = "0xCEABB0", Offset = "0xCE95B0", VA = "0x180CEABB0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__52_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E816 token=0x600E816 RVA=0xCEABB0");
    }
}
