// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20006D5")]
public class ChristmasTreePoI : AIPlaceInfoLogic
{
    [Token(Token = "0x20006D6")]
    [CompilerGenerated]
    private sealed class _003CBotsInKhorovod_003Ed__67 : IEnumerable<BotOwner>, IEnumerable, IEnumerator<BotOwner>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4002914")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4002915")]
        [FieldOffset(Offset = "0x18")]
        private BotOwner _003C_003E2__current;

        [Token(Token = "0x4002916")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4002917")]
        [FieldOffset(Offset = "0x28")]
        public ChristmasTreePoI _003C_003E4__this;

        [Token(Token = "0x4002918")]
        [FieldOffset(Offset = "0x30")]
        private bool nearOnly;

        [Token(Token = "0x4002919")]
        [FieldOffset(Offset = "0x31")]
        public bool _003C_003E3__nearOnly;

        [Token(Token = "0x400291A")]
        [FieldOffset(Offset = "0x38")]
        private List<KhorovodPosition>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x1700087E")]
        private BotOwner System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EBotOwner_003E_002ECurrent
        {
            [Token(Token = "0x60032F6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032F6 token=0x60032F6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700087F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60032F8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032F8 token=0x60032F8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60032F2")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CBotsInKhorovod_003Ed__67(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032F2 token=0x60032F2 RVA=0x76B320");
        }

        [Token(Token = "0x60032F3")]
        [Address(RVA = "0x1BFE4F0", Offset = "0x1BFCEF0", VA = "0x181BFE4F0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032F3 token=0x60032F3 RVA=0x1BFE4F0");
        }

        [Token(Token = "0x60032F4")]
        [Address(RVA = "0x1BFE5C0", Offset = "0x1BFCFC0", VA = "0x181BFE5C0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032F4 token=0x60032F4 RVA=0x1BFE5C0");
        }

        [Token(Token = "0x60032F5")]
        [Address(RVA = "0x1BFEA00", Offset = "0x1BFD400", VA = "0x181BFEA00")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032F5 token=0x60032F5 RVA=0x1BFEA00");
        }

        [Token(Token = "0x60032F7")]
        [Address(RVA = "0x1BFEA50", Offset = "0x1BFD450", VA = "0x181BFEA50", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032F7 token=0x60032F7 RVA=0x1BFEA50");
        }

        [Token(Token = "0x60032F9")]
        [Address(RVA = "0x1BFEA90", Offset = "0x1BFD490", VA = "0x181BFEA90", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<BotOwner> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EBotOwner_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032F9 token=0x60032F9 RVA=0x1BFEA90");
        }

        [Token(Token = "0x60032FA")]
        [Address(RVA = "0x1BFEA90", Offset = "0x1BFD490", VA = "0x181BFEA90", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032FA token=0x60032FA RVA=0x1BFEA90");
        }
    }

    [Token(Token = "0x40028FF")]
    private const float GRENADE_CHECK_PERIOD = 3f;

    [Token(Token = "0x4002900")]
    private const int KHOROVOD_BOTS_LIMIT = 6;

    [Token(Token = "0x4002901")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<KhorovodPosition> points;

    [Token(Token = "0x4002902")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<KhorovodState> _khorovodStates;

    [Token(Token = "0x4002903")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private int ConnectionGroupId__BackingField;

    [Token(Token = "0x4002904")]
    [FieldOffset(Offset = "0x34")]
    private int _currentStateIndex;

    [Token(Token = "0x4002905")]
    [FieldOffset(Offset = "0x38")]
    private float _time;

    [Token(Token = "0x4002906")]
    [FieldOffset(Offset = "0x3C")]
    private float _timeFromStartKhorovodState;

    [Token(Token = "0x4002907")]
    [FieldOffset(Offset = "0x40")]
    private float _nextGrenadeCheck;

    [Token(Token = "0x4002908")]
    [FieldOffset(Offset = "0x48")]
    private List<EPhraseTrigger> _allPhrases;

    [Token(Token = "0x4002909")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _lookDirectionDelta;

    [Token(Token = "0x400290A")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private float _phrasesRecalcPeriod;

    [Token(Token = "0x400290B")]
    [FieldOffset(Offset = "0x58")]
    private int _shootingIndex;

    [Token(Token = "0x400290C")]
    [FieldOffset(Offset = "0x5C")]
    private float _prevPhraseRecalcTime;

    [Token(Token = "0x400290D")]
    [FieldOffset(Offset = "0x60")]
    private float _prevShootingSwitchIndexTime;

    [Token(Token = "0x400290E")]
    [FieldOffset(Offset = "0x64")]
    public float shootingTime;

    [Token(Token = "0x400290F")]
    [FieldOffset(Offset = "0x68")]
    [Range(1f, 3f)]
    public int shootersLimit;

    [Token(Token = "0x4002910")]
    [FieldOffset(Offset = "0x6C")]
    public int skipRateMin;

    [Token(Token = "0x4002911")]
    [FieldOffset(Offset = "0x70")]
    public int skipRateMax;

    [Token(Token = "0x4002912")]
    [FieldOffset(Offset = "0x74")]
    public int skips;

    [Token(Token = "0x4002913")]
    [FieldOffset(Offset = "0x78")]
    public int skipRateRolled;

    [Token(Token = "0x17000871")]
    public int ConnectionGroupId
    {
        [Token(Token = "0x60032CD")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060032CD nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ConnectionGroupId__BackingField;
        }
        [Token(Token = "0x60032CE")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060032CE nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ConnectionGroupId__BackingField = value;
        }
    }

    [Token(Token = "0x17000872")]
    private KhorovodState CurrentKhorovodState
    {
        [Token(Token = "0x60032CF")]
        [Address(RVA = "0x1BFA9F0", Offset = "0x1BF93F0", VA = "0x181BFA9F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032CF token=0x60032CF RVA=0x1BFA9F0"); }
    }

    [Token(Token = "0x17000873")]
    public EInteraction Gesture
    {
        [Token(Token = "0x60032D0")]
        [Address(RVA = "0x1BFAA70", Offset = "0x1BF9470", VA = "0x181BFAA70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032D0 token=0x60032D0 RVA=0x1BFAA70"); }
    }

    [Token(Token = "0x17000874")]
    public EPhraseTrigger Phrase
    {
        [Token(Token = "0x60032D1")]
        [Address(RVA = "0x1BFAB00", Offset = "0x1BF9500", VA = "0x181BFAB00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032D1 token=0x60032D1 RVA=0x1BFAB00"); }
    }

    [Token(Token = "0x17000875")]
    public bool HaveGesture
    {
        [Token(Token = "0x60032D2")]
        [Address(RVA = "0x1BFAC00", Offset = "0x1BF9600", VA = "0x181BFAC00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032D2 token=0x60032D2 RVA=0x1BFAC00"); }
    }

    [Token(Token = "0x17000876")]
    public bool RandomGesture
    {
        [Token(Token = "0x60032D3")]
        [Address(RVA = "0x1BFAC20", Offset = "0x1BF9620", VA = "0x181BFAC20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032D3 token=0x60032D3 RVA=0x1BFAC20"); }
    }

    [Token(Token = "0x17000877")]
    public bool RandomPhrase
    {
        [Token(Token = "0x60032D4")]
        [Address(RVA = "0x1BFAC40", Offset = "0x1BF9640", VA = "0x181BFAC40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032D4 token=0x60032D4 RVA=0x1BFAC40"); }
    }

    [Token(Token = "0x17000878")]
    public bool ForcedAutomaticFireMode
    {
        [Token(Token = "0x60032D5")]
        [Address(RVA = "0x1BFAC60", Offset = "0x1BF9660", VA = "0x181BFAC60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032D5 token=0x60032D5 RVA=0x1BFAC60"); }
    }

    [Token(Token = "0x17000879")]
    private float RotationVelocity
    {
        [Token(Token = "0x60032D6")]
        [Address(RVA = "0x1BFAC80", Offset = "0x1BF9680", VA = "0x181BFAC80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032D6 token=0x60032D6 RVA=0x1BFAC80"); }
    }

    [Token(Token = "0x1700087A")]
    private float Radius
    {
        [Token(Token = "0x60032D7")]
        [Address(RVA = "0x1BFACA0", Offset = "0x1BF96A0", VA = "0x181BFACA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032D7 token=0x60032D7 RVA=0x1BFACA0"); }
    }

    [Token(Token = "0x1700087B")]
    private float BotsVelocity
    {
        [Token(Token = "0x60032D8")]
        [Address(RVA = "0x1BFACC0", Offset = "0x1BF96C0", VA = "0x181BFACC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032D8 token=0x60032D8 RVA=0x1BFACC0"); }
    }

    [Token(Token = "0x1700087C")]
    private float LookHeight
    {
        [Token(Token = "0x60032D9")]
        [Address(RVA = "0x1BFACE0", Offset = "0x1BF96E0", VA = "0x181BFACE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032D9 token=0x60032D9 RVA=0x1BFACE0"); }
    }

    [Token(Token = "0x1700087D")]
    public float LookDirectionDelta
    {
        [Token(Token = "0x60032DA")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x060032DA nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lookDirectionDelta;
        }
    }

    [Token(Token = "0x60032DB")]
    [Address(RVA = "0x1BFAD00", Offset = "0x1BF9700", VA = "0x181BFAD00")]
    private void CheckRollSkips()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032DB token=0x60032DB RVA=0x1BFAD00");
    }

    [Token(Token = "0x60032DC")]
    [Address(RVA = "0x1BFAD80", Offset = "0x1BF9780", VA = "0x181BFAD80", Slot = "4")]
    public override void Init(AIPlaceInfo aiPlaceInfo, BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032DC token=0x60032DC RVA=0x1BFAD80");
    }

    [Token(Token = "0x60032DD")]
    [Address(RVA = "0x1BFB5C0", Offset = "0x1BF9FC0", VA = "0x181BFB5C0")]
    public bool HavePhrase(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032DD token=0x60032DD RVA=0x1BFB5C0");
    }

    [Token(Token = "0x60032DE")]
    [Address(RVA = "0x1BFB860", Offset = "0x1BFA260", VA = "0x181BFB860")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032DE token=0x60032DE RVA=0x1BFB860");
    }

    [Token(Token = "0x60032DF")]
    [Address(RVA = "0x1BFBB70", Offset = "0x1BFA570", VA = "0x181BFBB70")]
    private int OwnerIndex(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032DF token=0x60032DF RVA=0x1BFBB70");
    }

    [Token(Token = "0x60032E0")]
    [Address(RVA = "0x1BFBD50", Offset = "0x1BFA750", VA = "0x181BFBD50")]
    public bool Shooting(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032E0 token=0x60032E0 RVA=0x1BFBD50");
    }

    [Token(Token = "0x60032E1")]
    [Address(RVA = "0x1BFBE60", Offset = "0x1BFA860", VA = "0x181BFBE60")]
    private void CheckGrenades()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032E1 token=0x60032E1 RVA=0x1BFBE60");
    }

    [Token(Token = "0x60032E2")]
    [Address(RVA = "0x1BFC100", Offset = "0x1BFAB00", VA = "0x181BFC100")]
    public bool ProcessKhorovodPlace(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032E2 token=0x60032E2 RVA=0x1BFC100");
    }

    [Token(Token = "0x60032E3")]
    [Address(RVA = "0x1BFC3C0", Offset = "0x1BFADC0", VA = "0x181BFC3C0")]
    public Vector3 InitialPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032E3 token=0x60032E3 RVA=0x1BFC3C0");
    }

    [Token(Token = "0x60032E4")]
    [Address(RVA = "0x1BFC520", Offset = "0x1BFAF20", VA = "0x181BFC520")]
    public Vector3 GetPoint(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032E4 token=0x60032E4 RVA=0x1BFC520");
    }

    [Token(Token = "0x60032E5")]
    [Address(RVA = "0x1BFCB60", Offset = "0x1BFB560", VA = "0x181BFCB60")]
    private void RecalcPhrases()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032E5 token=0x60032E5 RVA=0x1BFCB60");
    }

    [Token(Token = "0x60032E6")]
    [Address(RVA = "0x1BFACC0", Offset = "0x1BF96C0", VA = "0x181BFACC0")]
    public float GetMoveVelocity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032E6 token=0x60032E6 RVA=0x1BFACC0");
    }

    [Token(Token = "0x60032E7")]
    [Address(RVA = "0x1BFCE80", Offset = "0x1BFB880", VA = "0x181BFCE80")]
    public Vector3 GetLookPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032E7 token=0x60032E7 RVA=0x1BFCE80");
    }

    [Token(Token = "0x60032E8")]
    [Address(RVA = "0x1BFCFF0", Offset = "0x1BFB9F0", VA = "0x181BFCFF0")]
    private void CheckForDeadBots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032E8 token=0x60032E8 RVA=0x1BFCFF0");
    }

    [Token(Token = "0x60032E9")]
    [Address(RVA = "0x1BFD1D0", Offset = "0x1BFBBD0", VA = "0x181BFD1D0")]
    private void UpdateAngles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032E9 token=0x60032E9 RVA=0x1BFD1D0");
    }

    [Token(Token = "0x60032EA")]
    [Address(RVA = "0x1BFD290", Offset = "0x1BFBC90", VA = "0x181BFD290")]
    public void ResetEnemiesIgnoreState(IPlayer player, IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032EA token=0x60032EA RVA=0x1BFD290");
    }

    [Token(Token = "0x60032EB")]
    [Address(RVA = "0x1BFD2E0", Offset = "0x1BFBCE0", VA = "0x181BFD2E0")]
    private bool IsKhorovodInFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032EB token=0x60032EB RVA=0x1BFD2E0");
    }

    [Token(Token = "0x60032EC")]
    [Address(RVA = "0x1BFD560", Offset = "0x1BFBF60", VA = "0x181BFD560")]
    public void ResetEnemiesIgnoreState(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032EC token=0x60032EC RVA=0x1BFD560");
    }

    [Token(Token = "0x60032ED")]
    [Address(RVA = "0x1BFD960", Offset = "0x1BFC360", VA = "0x181BFD960")]
    public bool IsNear(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032ED token=0x60032ED RVA=0x1BFD960");
    }

    [Token(Token = "0x60032EE")]
    [Address(RVA = "0x1BFDBA0", Offset = "0x1BFC5A0", VA = "0x181BFDBA0")]
    [IteratorStateMachine(typeof(_003CBotsInKhorovod_003Ed__67))]
    public IEnumerable<BotOwner> BotsInKhorovod(bool nearOnly = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032EE token=0x60032EE RVA=0x1BFDBA0");
    }

    [Token(Token = "0x60032EF")]
    [Address(RVA = "0x1BFDC60", Offset = "0x1BFC660", VA = "0x181BFDC60")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032EF token=0x60032EF RVA=0x1BFDC60");
    }

    [Token(Token = "0x60032F0")]
    [Address(RVA = "0x1BFDD70", Offset = "0x1BFC770", VA = "0x181BFDD70")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032F0 token=0x60032F0 RVA=0x1BFDD70");
    }

    [Token(Token = "0x60032F1")]
    [Address(RVA = "0x1BFE290", Offset = "0x1BFCC90", VA = "0x181BFE290")]
    public ChristmasTreePoI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060032F1 token=0x60032F1 RVA=0x1BFE290");
    }
}
