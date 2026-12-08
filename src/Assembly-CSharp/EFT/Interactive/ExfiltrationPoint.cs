// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Ballistics;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20034F3")]
public class ExfiltrationPoint : MonoBehaviour, IPhysicsTrigger, IInteractive
{
    [Token(Token = "0x20034F4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass53_0
    {
        [Token(Token = "0x4010F5E")]
        [FieldOffset(Offset = "0x10")]
        public string profileId;

        [Token(Token = "0x60144DD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass53_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144DD token=0x60144DD RVA=0x6C2000");
        }

        [Token(Token = "0x60144DE")]
        [Address(RVA = "0x1355F90", Offset = "0x1354990", VA = "0x181355F90")]
        internal string _003CGetTips_003Eb__0(ExfiltrationRequirement x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144DE token=0x60144DE RVA=0x1355F90");
        }
    }

    [Token(Token = "0x20034F5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass64_0
    {
        [Token(Token = "0x4010F5F")]
        [FieldOffset(Offset = "0x10")]
        public int playerId;

        [Token(Token = "0x60144DF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass64_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144DF token=0x60144DF RVA=0x6C2000");
        }

        [Token(Token = "0x60144E0")]
        [Address(RVA = "0x1355FD0", Offset = "0x13549D0", VA = "0x181355FD0")]
        internal bool _003COnItemTransferred_003Eb__0(IPlayer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144E0 token=0x60144E0 RVA=0x1355FD0");
        }
    }

    [Token(Token = "0x20034F6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass74_0
    {
        [Token(Token = "0x4010F60")]
        [FieldOffset(Offset = "0x10")]
        public Player player;

        [Token(Token = "0x4010F61")]
        [FieldOffset(Offset = "0x18")]
        public ExfiltrationPoint _003C_003E4__this;

        [Token(Token = "0x60144E1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass74_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144E1 token=0x60144E1 RVA=0x6C2000");
        }

        [Token(Token = "0x60144E2")]
        [Address(RVA = "0x1356030", Offset = "0x1354A30", VA = "0x181356030")]
        internal bool _003CUnmetRequirements_003Eb__0(ExfiltrationRequirement x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144E2 token=0x60144E2 RVA=0x1356030");
        }
    }

    [Token(Token = "0x4010F43")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private MongoID Id__BackingField;

    [Token(Token = "0x4010F44")]
    [FieldOffset(Offset = "0x38")]
    public Collider ExtendedCollider;

    [Token(Token = "0x4010F45")]
    [FieldOffset(Offset = "0x40")]
    public Switch Switch;

    [Token(Token = "0x4010F46")]
    [FieldOffset(Offset = "0x48")]
    private string _currentTip;

    [Token(Token = "0x4010F47")]
    [FieldOffset(Offset = "0x50")]
    protected readonly List<string> _playersMetAllRequirements;

    [Token(Token = "0x4010F48")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private EExfiltrationStatus _status;

    [Token(Token = "0x4010F49")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x4010F4A")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private float FenceRep__BackingField;

    [Token(Token = "0x4010F4B")]
    [FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private int CharismaLevel__BackingField;

    [Token(Token = "0x4010F4C")]
    [FieldOffset(Offset = "0x70")]
    public float ExfiltrationStartTime;

    [Token(Token = "0x4010F4D")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action<ExfiltrationPoint, EExfiltrationStatus> m_OnStatusChanged;

    [Token(Token = "0x4010F4E")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<ExfiltrationPoint, EExfiltrationStatus> m_OnStatusChangedForPlaybleObject;

    [Token(Token = "0x4010F4F")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _root;

    [NonSerialized]
    [Token(Token = "0x4010F50")]
    [FieldOffset(Offset = "0x90")]
    public readonly List<int> QueuedPlayers;

    [Token(Token = "0x4010F51")]
    [FieldOffset(Offset = "0x98")]
    public ExitTriggerSettings Settings;

    [Token(Token = "0x4010F52")]
    [FieldOffset(Offset = "0xA0")]
    public ExfiltrationRequirement[] Requirements;

    [Token(Token = "0x4010F53")]
    [FieldOffset(Offset = "0xA8")]
    public Action<ExfiltrationPoint, Player> OnStartExtraction;

    [Token(Token = "0x4010F54")]
    [FieldOffset(Offset = "0xB0")]
    public Action<ExfiltrationPoint, Player> OnCancelExtraction;

    [Token(Token = "0x4010F55")]
    [FieldOffset(Offset = "0xB8")]
    public readonly BindableList<Player> Entered;

    [Token(Token = "0x4010F56")]
    [FieldOffset(Offset = "0xC0")]
    public string[] EligibleEntryPoints;

    [Token(Token = "0x4010F57")]
    [FieldOffset(Offset = "0xC8")]
    public bool Reusable;

    [Token(Token = "0x4010F58")]
    [FieldOffset(Offset = "0xC9")]
    [SerializeField]
    private bool _strictExfiltrationPrice;

    [Token(Token = "0x4010F59")]
    [FieldOffset(Offset = "0xD0")]
    private BoxCollider _collider;

    [Token(Token = "0x4010F5A")]
    [FieldOffset(Offset = "0xD8")]
    private Coroutine _maxTimeCoroutine;

    [Token(Token = "0x4010F5B")]
    [FieldOffset(Offset = "0xE0")]
    private Coroutine _minTimeCoroutine;

    [Token(Token = "0x4010F5C")]
    [FieldOffset(Offset = "0xE8")]
    private List<Switch> _switches;

    [Token(Token = "0x4010F5D")]
    [FieldOffset(Offset = "0xF0")]
    protected bool _authorityToChangeStatusExternally;

    [Token(Token = "0x17003507")]
    public MongoID Id
    {
        [Token(Token = "0x60144A9")]
        [Address(RVA = "0x129F5D0", Offset = "0x129DFD0", VA = "0x18129F5D0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144A9 token=0x60144A9 RVA=0x129F5D0"); }
        [Token(Token = "0x60144AA")]
        [Address(RVA = "0x129F5F0", Offset = "0x129DFF0", VA = "0x18129F5F0")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144AA token=0x60144AA RVA=0x129F5F0"); }
    }

    [Token(Token = "0x17003508")]
    public string Description
    {
        [Token(Token = "0x60144AB")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060144AB nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x17003509")]
    public float FenceRep
    {
        [Token(Token = "0x60144AC")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060144AC nativeRVA=0xBE6AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FenceRep__BackingField;
        }
        [Token(Token = "0x60144AD")]
        [Address(RVA = "0xFBB7F0", Offset = "0xFBA1F0", VA = "0x180FBB7F0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x060144AD nativeRVA=0xFBB7F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FenceRep__BackingField = value;
        }
    }

    [Token(Token = "0x1700350A")]
    public int CharismaLevel
    {
        [Token(Token = "0x60144AE")]
        [Address(RVA = "0xCC4400", Offset = "0xCC2E00", VA = "0x180CC4400")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060144AE nativeRVA=0xCC4400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CharismaLevel__BackingField;
        }
        [Token(Token = "0x60144AF")]
        [Address(RVA = "0x1350550", Offset = "0x134EF50", VA = "0x181350550")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x060144AF nativeRVA=0x1350550.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CharismaLevel__BackingField = value;
        }
    }

    [Token(Token = "0x1700350B")]
    public virtual EExfiltrationStatus Status
    {
        [Token(Token = "0x60144B0")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910", Slot = "9")]
        get
        {
            // Reimplemented token=0x060144B0 nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._status;
        }
        [Token(Token = "0x60144B1")]
        [Address(RVA = "0x1350560", Offset = "0x134EF60", VA = "0x181350560", Slot = "10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144B1 token=0x60144B1 RVA=0x1350560"); }
    }

    [Token(Token = "0x1700350C")]
    public TransferItemRequirement TransferItemRequirement
    {
        [Token(Token = "0x60144B2")]
        [Address(RVA = "0x1350B90", Offset = "0x134F590", VA = "0x181350B90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144B2 token=0x60144B2 RVA=0x1350B90"); }
    }

    [Token(Token = "0x1700350D")]
    public bool HasRequirements
    {
        [Token(Token = "0x60144B8")]
        [Address(RVA = "0x13510F0", Offset = "0x134FAF0", VA = "0x1813510F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144B8 token=0x60144B8 RVA=0x13510F0"); }
    }

    [Token(Token = "0x1700350E")]
    public bool StrictExfiltrationPrice
    {
        [Token(Token = "0x60144B9")]
        [Address(RVA = "0x1351140", Offset = "0x134FB40", VA = "0x181351140")]
        get
        {
            // Reimplemented token=0x060144B9 nativeRVA=0x1351140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._strictExfiltrationPrice;
        }
    }

    [Token(Token = "0x14000419")]
    public event Action<ExfiltrationPoint, EExfiltrationStatus> OnStatusChanged
    {
        [Token(Token = "0x60144B3")]
        [Address(RVA = "0x1350C00", Offset = "0x134F600", VA = "0x181350C00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144B3 token=0x60144B3 RVA=0x1350C00"); }
        [Token(Token = "0x60144B4")]
        [Address(RVA = "0x1350D10", Offset = "0x134F710", VA = "0x181350D10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144B4 token=0x60144B4 RVA=0x1350D10"); }
    }

    [Token(Token = "0x1400041A")]
    public event Action<ExfiltrationPoint, EExfiltrationStatus> OnStatusChangedForPlaybleObject
    {
        [Token(Token = "0x60144B5")]
        [Address(RVA = "0x1350E20", Offset = "0x134F820", VA = "0x181350E20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144B5 token=0x60144B5 RVA=0x1350E20"); }
        [Token(Token = "0x60144B6")]
        [Address(RVA = "0x1350F40", Offset = "0x134F940", VA = "0x181350F40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144B6 token=0x60144B6 RVA=0x1350F40"); }
    }

    [Token(Token = "0x60144B7")]
    [Address(RVA = "0x1351060", Offset = "0x134FA60", VA = "0x181351060")]
    public float GetRemainingExfiltrationTime(float pastTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144B7 token=0x60144B7 RVA=0x1351060");
    }

    [Token(Token = "0x60144BA")]
    [Address(RVA = "0x1351150", Offset = "0x134FB50", VA = "0x181351150")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144BA token=0x60144BA RVA=0x1351150");
    }

    [Token(Token = "0x60144BB")]
    [Address(RVA = "0x1351510", Offset = "0x134FF10", VA = "0x181351510")]
    public string[] GetTips(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144BB token=0x60144BB RVA=0x1351510");
    }

    [Token(Token = "0x60144BC")]
    [Address(RVA = "0x13517E0", Offset = "0x13501E0", VA = "0x1813517E0", Slot = "11")]
    public virtual bool InfiltrationMatch(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144BC token=0x60144BC RVA=0x13517E0");
    }

    [Token(Token = "0x60144BD")]
    [Address(RVA = "0x1351890", Offset = "0x1350290", VA = "0x181351890")]
    public int ResolveTransferPaymentCount(IPlayer player, int requirementCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144BD token=0x60144BD RVA=0x1351890");
    }

    [Token(Token = "0x60144BE")]
    [Address(RVA = "0x1351A20", Offset = "0x1350420", VA = "0x181351A20", Slot = "12")]
    public virtual void LoadSettings(MongoID exfilId, BackendExitTriggerSettings settings, bool authority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144BE token=0x60144BE RVA=0x1351A20");
    }

    [Token(Token = "0x60144BF")]
    [Address(RVA = "0x1352340", Offset = "0x1350D40", VA = "0x181352340")]
    protected void OnPlayerExit(Player obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144BF token=0x60144BF RVA=0x1352340");
    }

    [Token(Token = "0x60144C0")]
    [Address(RVA = "0x13523D0", Offset = "0x1350DD0", VA = "0x1813523D0")]
    protected void OnPlayerEnter(Player obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144C0 token=0x60144C0 RVA=0x13523D0");
    }

    [Token(Token = "0x60144C1")]
    [Address(RVA = "0x1352460", Offset = "0x1350E60", VA = "0x181352460")]
    public void SetInitialStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144C1 token=0x60144C1 RVA=0x1352460");
    }

    [Token(Token = "0x60144C2")]
    [Address(RVA = "0x1352510", Offset = "0x1350F10", VA = "0x181352510")]
    protected void ChainSubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144C2 token=0x60144C2 RVA=0x1352510");
    }

    [Token(Token = "0x60144C3")]
    [Address(RVA = "0x1352A50", Offset = "0x1351450", VA = "0x181352A50")]
    private void ChainUnsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144C3 token=0x60144C3 RVA=0x1352A50");
    }

    [Token(Token = "0x60144C4")]
    [Address(RVA = "0x1352C10", Offset = "0x1351610", VA = "0x181352C10")]
    private void ChainStateChanged(WorldInteractiveObject arg1, EDoorState arg2, EDoorState arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144C4 token=0x60144C4 RVA=0x1352C10");
    }

    [Token(Token = "0x60144C5")]
    [Address(RVA = "0x1352EC0", Offset = "0x13518C0", VA = "0x181352EC0", Slot = "13")]
    public virtual void OnItemTransferred(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144C5 token=0x60144C5 RVA=0x1352EC0");
    }

    [Token(Token = "0x60144C6")]
    [Address(RVA = "0x13532B0", Offset = "0x1351CB0", VA = "0x1813532B0")]
    public void OnItemTransferred(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144C6 token=0x60144C6 RVA=0x13532B0");
    }

    [Token(Token = "0x60144C7")]
    [Address(RVA = "0x13534E0", Offset = "0x1351EE0", VA = "0x1813534E0")]
    private void RemoveTransferPlayer(IPlayer iPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144C7 token=0x60144C7 RVA=0x13534E0");
    }

    [Token(Token = "0x60144C8")]
    [Address(RVA = "0x13539B0", Offset = "0x13523B0", VA = "0x1813539B0")]
    public void CooperationPlayerDied(Player player, IPlayer lastAgressor, DamageInfo damage, EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144C8 token=0x60144C8 RVA=0x13539B0");
    }

    [Token(Token = "0x60144C9")]
    [Address(RVA = "0x1353A40", Offset = "0x1352440", VA = "0x181353A40")]
    public void Enable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144C9 token=0x60144C9 RVA=0x1353A40");
    }

    [Token(Token = "0x60144CA")]
    [Address(RVA = "0x1353B60", Offset = "0x1352560", VA = "0x181353B60")]
    private void DisableAllSwitches()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144CA token=0x60144CA RVA=0x1353B60");
    }

    [Token(Token = "0x60144CB")]
    [Address(RVA = "0x1353CE0", Offset = "0x13526E0", VA = "0x181353CE0")]
    public void Disable(EExfiltrationStatus prevStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144CB token=0x60144CB RVA=0x1353CE0");
    }

    [Token(Token = "0x60144CC")]
    [Address(RVA = "0x1353EB0", Offset = "0x13528B0", VA = "0x181353EB0")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144CC token=0x60144CC RVA=0x1353EB0");
    }

    [Token(Token = "0x60144CD")]
    [Address(RVA = "0x13540F0", Offset = "0x1352AF0", VA = "0x1813540F0")]
    public void DisableInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144CD token=0x60144CD RVA=0x13540F0");
    }

    [Token(Token = "0x60144CE")]
    [Address(RVA = "0x13542F0", Offset = "0x1352CF0", VA = "0x1813542F0")]
    public void EnableInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144CE token=0x60144CE RVA=0x13542F0");
    }

    [Token(Token = "0x60144CF")]
    [Address(RVA = "0x1354510", Offset = "0x1352F10", VA = "0x181354510")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144CF token=0x60144CF RVA=0x1354510");
    }

    [Token(Token = "0x60144D0")]
    [Address(RVA = "0x1354620", Offset = "0x1353020", VA = "0x181354620")]
    public IEnumerable<ExfiltrationRequirement> UnmetRequirements(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144D0 token=0x60144D0 RVA=0x1354620");
    }

    [Token(Token = "0x60144D1")]
    [Address(RVA = "0x1354860", Offset = "0x1353260", VA = "0x181354860")]
    public IEnumerable<ExfiltrationRequirement> UnmetRequirements(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144D1 token=0x60144D1 RVA=0x1354860");
    }

    [Token(Token = "0x60144D2")]
    [Address(RVA = "0x1354A40", Offset = "0x1353440", VA = "0x181354A40", Slot = "14")]
    public virtual void Proceed(Player player, bool manuallyStarted = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144D2 token=0x60144D2 RVA=0x1354A40");
    }

    [Token(Token = "0x60144D3")]
    [Address(RVA = "0x1354E40", Offset = "0x1353840", VA = "0x181354E40", Slot = "4")]
    private void IPhysicsTrigger_002EOnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144D3 token=0x60144D3 RVA=0x1354E40");
    }

    [Token(Token = "0x60144D4")]
    [Address(RVA = "0x1355140", Offset = "0x1353B40", VA = "0x181355140", Slot = "5")]
    private void IPhysicsTrigger_002EOnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144D4 token=0x60144D4 RVA=0x1355140");
    }

    [Token(Token = "0x60144D5")]
    [Address(RVA = "0x13553C0", Offset = "0x1353DC0", VA = "0x1813553C0")]
    public bool HasMetRequirements(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144D5 token=0x60144D5 RVA=0x13553C0");
    }

    [Token(Token = "0x60144D6")]
    [Address(RVA = "0x1355420", Offset = "0x1353E20", VA = "0x181355420")]
    public void ExternalSetStatus(EExfiltrationStatus targetStatus, string signature = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144D6 token=0x60144D6 RVA=0x1355420");
    }

    [Token(Token = "0x60144D7")]
    [Address(RVA = "0x1355640", Offset = "0x1354040", VA = "0x181355640")]
    public void SetStatusLogged(EExfiltrationStatus targetStatus, string signature = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144D7 token=0x60144D7 RVA=0x1355640");
    }

    [Token(Token = "0x60144D8")]
    [Address(RVA = "0x1355860", Offset = "0x1354260", VA = "0x181355860")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144D8 token=0x60144D8 RVA=0x1355860");
    }

    [Token(Token = "0x60144D9")]
    [Address(RVA = "0x1355970", Offset = "0x1354370", VA = "0x181355970")]
    public ExfiltrationPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144D9 token=0x60144D9 RVA=0x1355970");
    }

    [Token(Token = "0x60144DA")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144DA token=0x60144DA RVA=0x8209B0");
    }

    [Token(Token = "0x60144DB")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144DB token=0x60144DB RVA=0x820A50");
    }

    [Token(Token = "0x60144DC")]
    [Address(RVA = "0x1355DF0", Offset = "0x13547F0", VA = "0x181355DF0")]
    [CompilerGenerated]
    private ExfiltrationRequirement _003CLoadSettings_003Eb__56_0(ExfiltrationRequirement x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144DC token=0x60144DC RVA=0x1355DF0");
    }
}
