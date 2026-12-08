// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000690")]
[RequireComponent(typeof(BoxCollider))]
public class AIPlaceInfo : MonoBehaviour, IPhysicsTrigger
{
    [Token(Token = "0x2000691")]
    [CompilerGenerated]
    private sealed class _003CCheckAllPoints_003Ed__33 : IEnumerator<int>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4002806")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4002807")]
        [FieldOffset(Offset = "0x14")]
        private int _003C_003E2__current;

        [Token(Token = "0x4002808")]
        [FieldOffset(Offset = "0x18")]
        public AIPlaceInfo _003C_003E4__this;

        [Token(Token = "0x4002809")]
        [FieldOffset(Offset = "0x20")]
        public bool shallRepeat;

        [Token(Token = "0x400280A")]
        [FieldOffset(Offset = "0x24")]
        private int _003Cindex_003E5__2;

        [Token(Token = "0x400280B")]
        [FieldOffset(Offset = "0x28")]
        private ThrowGrenadePlace _003CthrowGrenadePlace_003E5__3;

        [Token(Token = "0x400280C")]
        [FieldOffset(Offset = "0x30")]
        private EDoorState? _003ColdDoorState_003E5__4;

        [Token(Token = "0x1700084E")]
        private int System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EInt32_003E_002ECurrent
        {
            [Token(Token = "0x6003185")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003185 token=0x6003185 RVA=0x871A20"); }
        }

        [Token(Token = "0x1700084F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6003187")]
            [Address(RVA = "0x1BD2DF0", Offset = "0x1BD17F0", VA = "0x181BD2DF0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003187 token=0x6003187 RVA=0x1BD2DF0"); }
        }

        [Token(Token = "0x6003182")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCheckAllPoints_003Ed__33(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003182 token=0x6003182 RVA=0x6C2010");
        }

        [Token(Token = "0x6003183")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003183 token=0x6003183 RVA=0x6C2000");
        }

        [Token(Token = "0x6003184")]
        [Address(RVA = "0x1BD26D0", Offset = "0x1BD10D0", VA = "0x181BD26D0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003184 token=0x6003184 RVA=0x1BD26D0");
        }

        [Token(Token = "0x6003186")]
        [Address(RVA = "0x1BD2DB0", Offset = "0x1BD17B0", VA = "0x181BD2DB0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003186 token=0x6003186 RVA=0x1BD2DB0");
        }
    }

    [Token(Token = "0x40027F2")]
    [FieldOffset(Offset = "0x20")]
    public int AreaId;

    [Token(Token = "0x40027F3")]
    [FieldOffset(Offset = "0x28")]
    public string Id;

    [Token(Token = "0x40027F4")]
    [FieldOffset(Offset = "0x30")]
    public ThrowGrenadePlace[] GrenadePlaces;

    [Token(Token = "0x40027F5")]
    [FieldOffset(Offset = "0x38")]
    public BoxCollider Collider;

    [Token(Token = "0x40027F6")]
    [FieldOffset(Offset = "0x40")]
    public bool IsOnTrigger;

    [Token(Token = "0x40027F7")]
    [FieldOffset(Offset = "0x41")]
    public bool BlockGrenade;

    [Token(Token = "0x40027F8")]
    [FieldOffset(Offset = "0x42")]
    public bool IsDark;

    [Token(Token = "0x40027F9")]
    [FieldOffset(Offset = "0x43")]
    public bool IsMute;

    [Token(Token = "0x40027FA")]
    [FieldOffset(Offset = "0x44")]
    public bool IsInside;

    [Token(Token = "0x40027FB")]
    [FieldOffset(Offset = "0x45")]
    public bool AtrZone;

    [Token(Token = "0x40027FC")]
    [FieldOffset(Offset = "0x46")]
    private bool _isInited;

    [Token(Token = "0x40027FD")]
    [FieldOffset(Offset = "0x48")]
    private readonly HashSet<Player> _playersInside;

    [Token(Token = "0x40027FE")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<Player> m_OnPlayerEnter;

    [Token(Token = "0x40027FF")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<Player> m_OnPlayerExit;

    [Token(Token = "0x4002800")]
    [FieldOffset(Offset = "0x60")]
    public AIPlaceInfoLogic InfoLogicAllEnemy;

    [Token(Token = "0x4002801")]
    [FieldOffset(Offset = "0x68")]
    public ECoverPointSpecial CoversSpecial;

    [Token(Token = "0x4002802")]
    [FieldOffset(Offset = "0x70")]
    private BotsController _botsController;

    [Token(Token = "0x4002803")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x4002804")]
    [FieldOffset(Offset = "0x80")]
    public int ConnectionGroupId;

    [Token(Token = "0x4002805")]
    [FieldOffset(Offset = "0x84")]
    public bool UseAsCoverGroupId;

    [Token(Token = "0x1700084C")]
    public BotsController BotsController
    {
        [Token(Token = "0x600316B")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x0600316B nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._botsController;
        }
    }

    [Token(Token = "0x1700084D")]
    public string Description
    {
        [Token(Token = "0x600316C")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600316C nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x1400006F")]
    public event Action<Player> OnPlayerEnter
    {
        [Token(Token = "0x6003167")]
        [Address(RVA = "0x1BD0F30", Offset = "0x1BCF930", VA = "0x181BD0F30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003167 token=0x6003167 RVA=0x1BD0F30"); }
        [Token(Token = "0x6003168")]
        [Address(RVA = "0x1BD1040", Offset = "0x1BCFA40", VA = "0x181BD1040")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003168 token=0x6003168 RVA=0x1BD1040"); }
    }

    [Token(Token = "0x14000070")]
    public event Action<Player> OnPlayerExit
    {
        [Token(Token = "0x6003169")]
        [Address(RVA = "0x1BD1150", Offset = "0x1BCFB50", VA = "0x181BD1150")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003169 token=0x6003169 RVA=0x1BD1150"); }
        [Token(Token = "0x600316A")]
        [Address(RVA = "0x1BD1260", Offset = "0x1BCFC60", VA = "0x181BD1260")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600316A token=0x600316A RVA=0x1BD1260"); }
    }

    [Token(Token = "0x600316D")]
    [Address(RVA = "0x1BD1370", Offset = "0x1BCFD70", VA = "0x181BD1370")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600316D token=0x600316D RVA=0x1BD1370");
    }

    [Token(Token = "0x600316E")]
    [Address(RVA = "0x1BD1580", Offset = "0x1BCFF80", VA = "0x181BD1580")]
    public List<ThrowGrenadePlace> CheckAllStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600316E token=0x600316E RVA=0x1BD1580");
    }

    [Token(Token = "0x600316F")]
    [Address(RVA = "0x1BD16B0", Offset = "0x1BD00B0", VA = "0x181BD16B0")]
    public int GetCount(Func<Player, bool> isGood)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600316F token=0x600316F RVA=0x1BD16B0");
    }

    [Token(Token = "0x6003170")]
    [Address(RVA = "0x1BD1700", Offset = "0x1BD0100", VA = "0x181BD1700")]
    public int GetCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003170 token=0x6003170 RVA=0x1BD1700");
    }

    [Token(Token = "0x6003171")]
    [Address(RVA = "0x1BD1740", Offset = "0x1BD0140", VA = "0x181BD1740")]
    public bool IsPlayerInside(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003171 token=0x6003171 RVA=0x1BD1740");
    }

    [Token(Token = "0x6003172")]
    [Address(RVA = "0x1BD1790", Offset = "0x1BD0190", VA = "0x181BD1790")]
    [IteratorStateMachine(typeof(_003CCheckAllPoints_003Ed__33))]
    public IEnumerator<int> CheckAllPoints(bool shallRepeat)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003172 token=0x6003172 RVA=0x1BD1790");
    }

    [Token(Token = "0x6003173")]
    [Address(RVA = "0x1BD1840", Offset = "0x1BD0240", VA = "0x181BD1840")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003173 token=0x6003173 RVA=0x1BD1840");
    }

    [Token(Token = "0x6003174")]
    [Address(RVA = "0x1BD1990", Offset = "0x1BD0390", VA = "0x181BD1990")]
    public void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003174 token=0x6003174 RVA=0x1BD1990");
    }

    [Token(Token = "0x6003175")]
    [Address(RVA = "0x1BD1AD0", Offset = "0x1BD04D0", VA = "0x181BD1AD0")]
    public void Init(IEnumerable<Door> allDoors, BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003175 token=0x6003175 RVA=0x1BD1AD0");
    }

    [Token(Token = "0x6003176")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    protected virtual void InnerInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003176 token=0x6003176 RVA=0x6C2000");
    }

    [Token(Token = "0x6003177")]
    [Address(RVA = "0x1BD1CA0", Offset = "0x1BD06A0", VA = "0x181BD1CA0", Slot = "10")]
    protected virtual void OnEnterPlace(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003177 token=0x6003177 RVA=0x1BD1CA0");
    }

    [Token(Token = "0x6003178")]
    [Address(RVA = "0x1BD1EC0", Offset = "0x1BD08C0", VA = "0x181BD1EC0", Slot = "11")]
    protected virtual void OnLeavePlace(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003178 token=0x6003178 RVA=0x1BD1EC0");
    }

    [Token(Token = "0x6003179")]
    [Address(RVA = "0x1BD1F40", Offset = "0x1BD0940", VA = "0x181BD1F40", Slot = "5")]
    private void IPhysicsTrigger_002EOnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003179 token=0x6003179 RVA=0x1BD1F40");
    }

    [Token(Token = "0x600317A")]
    [Address(RVA = "0x1BD20C0", Offset = "0x1BD0AC0", VA = "0x181BD20C0", Slot = "4")]
    private void IPhysicsTrigger_002EOnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600317A token=0x600317A RVA=0x1BD20C0");
    }

    [Token(Token = "0x600317B")]
    [Address(RVA = "0x1BD2240", Offset = "0x1BD0C40", VA = "0x181BD2240")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600317B token=0x600317B RVA=0x1BD2240");
    }

    [Token(Token = "0x600317C")]
    [Address(RVA = "0x1BD23F0", Offset = "0x1BD0DF0", VA = "0x181BD23F0", Slot = "12")]
    public virtual void EditorCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600317C token=0x600317C RVA=0x1BD23F0");
    }

    [Token(Token = "0x600317D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    protected virtual void OnDestroyInner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600317D token=0x600317D RVA=0x6C2000");
    }

    [Token(Token = "0x600317E")]
    [Address(RVA = "0x1BD2500", Offset = "0x1BD0F00", VA = "0x181BD2500")]
    public bool ContainsPlayer(IPlayer enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600317E token=0x600317E RVA=0x1BD2500");
    }

    [Token(Token = "0x600317F")]
    [Address(RVA = "0x1BD2550", Offset = "0x1BD0F50", VA = "0x181BD2550")]
    public AIPlaceInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600317F token=0x600317F RVA=0x1BD2550");
    }

    [Token(Token = "0x6003180")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003180 token=0x6003180 RVA=0x8209B0");
    }

    [Token(Token = "0x6003181")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003181 token=0x6003181 RVA=0x820A50");
    }
}
