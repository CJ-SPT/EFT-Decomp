// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000338")]
public class BotGrenadeController : BotData
{
    [Serializable]
    [Token(Token = "0x2000339")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40010D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40010D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Item, bool> _003C_003E9__49_0;

        [Token(Token = "0x40010D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Item, bool> _003C_003E9__64_0;

        [Token(Token = "0x60014F9")]
        [Address(RVA = "0xA57300", Offset = "0xA55D00", VA = "0x180A57300")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F9 token=0x60014F9 RVA=0xA57300");
        }

        [Token(Token = "0x60014FA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014FA token=0x60014FA RVA=0x6C2000");
        }

        [Token(Token = "0x60014FB")]
        [Address(RVA = "0xA573A0", Offset = "0xA55DA0", VA = "0x180A573A0")]
        internal bool _003CHaveGrenadeOfType_003Eb__49_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014FB token=0x60014FB RVA=0xA573A0");
        }

        [Token(Token = "0x60014FC")]
        [Address(RVA = "0xA57420", Offset = "0xA55E20", VA = "0x180A57420")]
        internal bool _003CCheckGrenadeWithType_003Eb__64_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014FC token=0x60014FC RVA=0xA57420");
        }
    }

    [Token(Token = "0x40010C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private AIGreanageThrowData AIGreanageThrowData__BackingField;

    [Token(Token = "0x40010C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public Vector3 LastThrowDirection;

    [Token(Token = "0x40010C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    public float MaxThrowForce;

    [Token(Token = "0x40010C5")]
    public const float DEFAULT_GRENADE_WIEGHT = 0.5f;

    [Token(Token = "0x40010C6")]
    private const float WAIT_FOR_THROW_TIME = 0.4f;

    [Token(Token = "0x40010C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private ThrowWeap grenade;

    [Token(Token = "0x40010C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private GrenadeActionType GrenadeActionType;

    [Token(Token = "0x40010C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    private float _clearTime;

    [Token(Token = "0x40010CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private bool _checkStop;

    [Token(Token = "0x40010CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private float _nextPosibleAttempt;

    [Token(Token = "0x40010CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly float _lastThrowTime;

    [Token(Token = "0x40010CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private Vector3 _precisionOffset;

    [Token(Token = "0x40010CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private bool _inventoryUpdateDirty;

    [Token(Token = "0x40010CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly Stopwatch _grenadeThrowStopwatch;

    [Token(Token = "0x40010D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private double _lastGrenadeThrowElapsedMs;

    [Token(Token = "0x40010D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<ThrowWeap> m_OnGrenadeThrowComplete;

    [Token(Token = "0x40010D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action m_OnGrenadeThrowStart;

    [Token(Token = "0x40010D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private bool ThrowindNow__BackingField;

    [Token(Token = "0x40010D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    [CompilerGenerated]
    private float Mass__BackingField;

    [Token(Token = "0x170004C8")]
    public AIGreanageThrowData AIGreanageThrowData
    {
        [Token(Token = "0x60014CA")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060014CA nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AIGreanageThrowData__BackingField;
        }
        [Token(Token = "0x60014CB")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014CB token=0x60014CB RVA=0x759C30"); }
    }

    [Token(Token = "0x170004C9")]
    public Vector3 PrecisionOffset
    {
        [Token(Token = "0x60014CC")]
        [Address(RVA = "0xA53730", Offset = "0xA52130", VA = "0x180A53730")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014CC token=0x60014CC RVA=0xA53730"); }
    }

    [Token(Token = "0x170004CA")]
    public bool ThrowindNow
    {
        [Token(Token = "0x60014D1")]
        [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060014D1 nativeRVA=0xA53B50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ThrowindNow__BackingField;
        }
        [Token(Token = "0x60014D2")]
        [Address(RVA = "0xA53B60", Offset = "0xA52560", VA = "0x180A53B60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060014D2 nativeRVA=0xA53B60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ThrowindNow__BackingField = value;
        }
    }

    [Token(Token = "0x170004CB")]
    public float Mass
    {
        [Token(Token = "0x60014D3")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060014D3 nativeRVA=0x8612B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Mass__BackingField;
        }
        [Token(Token = "0x60014D4")]
        [Address(RVA = "0xA53B70", Offset = "0xA52570", VA = "0x180A53B70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060014D4 nativeRVA=0xA53B70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Mass__BackingField = value;
        }
    }

    [Token(Token = "0x170004CC")]
    public bool HaveGrenade
    {
        [Token(Token = "0x60014D5")]
        [Address(RVA = "0xA53B80", Offset = "0xA52580", VA = "0x180A53B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D5 token=0x60014D5 RVA=0xA53B80"); }
    }

    [Token(Token = "0x170004CD")]
    public bool ReadyToThrow
    {
        [Token(Token = "0x60014D6")]
        [Address(RVA = "0xA53B90", Offset = "0xA52590", VA = "0x180A53B90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D6 token=0x60014D6 RVA=0xA53B90"); }
    }

    [Token(Token = "0x170004CE")]
    public Vector3 StartThrow
    {
        [Token(Token = "0x60014D7")]
        [Address(RVA = "0xA53BB0", Offset = "0xA525B0", VA = "0x180A53BB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D7 token=0x60014D7 RVA=0xA53BB0"); }
    }

    [Token(Token = "0x170004CF")]
    public float MaxPower
    {
        [Token(Token = "0x60014D8")]
        [Address(RVA = "0xA53C10", Offset = "0xA52610", VA = "0x180A53C10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D8 token=0x60014D8 RVA=0xA53C10"); }
    }

    [Token(Token = "0x170004D0")]
    public bool NearLastThrow
    {
        [Token(Token = "0x60014D9")]
        [Address(RVA = "0xA53C60", Offset = "0xA52660", VA = "0x180A53C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D9 token=0x60014D9 RVA=0xA53C60"); }
    }

    [Token(Token = "0x170004D1")]
    public Vector3 ToThrowDirection
    {
        [Token(Token = "0x60014DA")]
        [Address(RVA = "0xA53CF0", Offset = "0xA526F0", VA = "0x180A53CF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014DA token=0x60014DA RVA=0xA53CF0"); }
    }

    [Token(Token = "0x14000034")]
    public event Action<ThrowWeap> OnGrenadeThrowComplete
    {
        [Token(Token = "0x60014CD")]
        [Address(RVA = "0xA53750", Offset = "0xA52150", VA = "0x180A53750")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014CD token=0x60014CD RVA=0xA53750"); }
        [Token(Token = "0x60014CE")]
        [Address(RVA = "0xA53860", Offset = "0xA52260", VA = "0x180A53860")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014CE token=0x60014CE RVA=0xA53860"); }
    }

    [Token(Token = "0x14000035")]
    public event Action OnGrenadeThrowStart
    {
        [Token(Token = "0x60014CF")]
        [Address(RVA = "0xA53970", Offset = "0xA52370", VA = "0x180A53970")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014CF token=0x60014CF RVA=0xA53970"); }
        [Token(Token = "0x60014D0")]
        [Address(RVA = "0xA53A60", Offset = "0xA52460", VA = "0x180A53A60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014D0 token=0x60014D0 RVA=0xA53A60"); }
    }

    [Token(Token = "0x60014DB")]
    [Address(RVA = "0xA53D40", Offset = "0xA52740", VA = "0x180A53D40")]
    public BotGrenadeController(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014DB token=0x60014DB RVA=0xA53D40");
    }

    [Token(Token = "0x60014DC")]
    [Address(RVA = "0xA53FA0", Offset = "0xA529A0", VA = "0x180A53FA0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014DC token=0x60014DC RVA=0xA53FA0");
    }

    [Token(Token = "0x60014DD")]
    [Address(RVA = "0xA53FB0", Offset = "0xA529B0", VA = "0x180A53FB0")]
    public double GetLastGrenadeThrowElapsedMs()
    {
        // Reimplemented token=0x060014DD nativeRVA=0xA53FB0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._lastGrenadeThrowElapsedMs;
    }

    [Token(Token = "0x60014DE")]
    [Address(RVA = "0xA53FC0", Offset = "0xA529C0", VA = "0x180A53FC0")]
    public bool HaveGrenadeOfType(ThrowWeapType grenadeType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014DE token=0x60014DE RVA=0xA53FC0");
    }

    [Token(Token = "0x60014DF")]
    [Address(RVA = "0xA543A0", Offset = "0xA52DA0", VA = "0x180A543A0")]
    public int GetGrenadeCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014DF token=0x60014DF RVA=0xA543A0");
    }

    [Token(Token = "0x60014E0")]
    [Address(RVA = "0xA54590", Offset = "0xA52F90", VA = "0x180A54590")]
    public bool CheckPeriodTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E0 token=0x60014E0 RVA=0xA54590");
    }

    [Token(Token = "0x60014E1")]
    [Address(RVA = "0xA54620", Offset = "0xA53020", VA = "0x180A54620")]
    public bool DoThrow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E1 token=0x60014E1 RVA=0xA54620");
    }

    [Token(Token = "0x60014E2")]
    [Address(RVA = "0xA54DF0", Offset = "0xA537F0", VA = "0x180A54DF0")]
    private void ThrowCallbackQuick(Result<IQuickGrenadeThrowController> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E2 token=0x60014E2 RVA=0xA54DF0");
    }

    [Token(Token = "0x60014E3")]
    [Address(RVA = "0xA54EA0", Offset = "0xA538A0", VA = "0x180A54EA0")]
    private void ThrowCallbackInner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E3 token=0x60014E3 RVA=0xA54EA0");
    }

    [Token(Token = "0x60014E4")]
    [Address(RVA = "0xA550C0", Offset = "0xA53AC0", VA = "0x180A550C0")]
    private void ThrowCallbackSlow(Result<IGrenadeController> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E4 token=0x60014E4 RVA=0xA550C0");
    }

    [Token(Token = "0x60014E5")]
    [Address(RVA = "0xA55170", Offset = "0xA53B70", VA = "0x180A55170")]
    public bool CanThrowGrenade(Vector3 trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E5 token=0x60014E5 RVA=0xA55170");
    }

    [Token(Token = "0x60014E6")]
    [Address(RVA = "0xA55210", Offset = "0xA53C10", VA = "0x180A55210")]
    public bool CanThrowGrenade(Vector3 playerPosition, Vector3 trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E6 token=0x60014E6 RVA=0xA55210");
    }

    [Token(Token = "0x60014E7")]
    [Address(RVA = "0xA55A50", Offset = "0xA54450", VA = "0x180A55A50")]
    public bool SetThrowData(AIGreanageThrowData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E7 token=0x60014E7 RVA=0xA55A50");
    }

    [Token(Token = "0x60014E8")]
    [Address(RVA = "0xA55B60", Offset = "0xA54560", VA = "0x180A55B60")]
    public void UpdateCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E8 token=0x60014E8 RVA=0xA55B60");
    }

    [Token(Token = "0x60014E9")]
    [Address(RVA = "0xA55B80", Offset = "0xA54580", VA = "0x180A55B80")]
    public void SetDirty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014E9 token=0x60014E9 RVA=0xA55B80");
    }

    [Token(Token = "0x60014EA")]
    [Address(RVA = "0xA55B90", Offset = "0xA54590", VA = "0x180A55B90")]
    public void NextThrowOffset(Vector3 nextOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014EA token=0x60014EA RVA=0xA55B90");
    }

    [Token(Token = "0x60014EB")]
    [Address(RVA = "0xA55C30", Offset = "0xA54630", VA = "0x180A55C30")]
    public void NextThrowNoOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014EB token=0x60014EB RVA=0xA55C30");
    }

    [Token(Token = "0x60014EC")]
    [Address(RVA = "0xA55C80", Offset = "0xA54680", VA = "0x180A55C80")]
    private void UpdatePrecisionOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014EC token=0x60014EC RVA=0xA55C80");
    }

    [Token(Token = "0x60014ED")]
    [Address(RVA = "0xA55E10", Offset = "0xA54810", VA = "0x180A55E10")]
    private void CheckGrenadeWithType(ThrowWeapType grenadeType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014ED token=0x60014ED RVA=0xA55E10");
    }

    [Token(Token = "0x60014EE")]
    [Address(RVA = "0xA56190", Offset = "0xA54B90", VA = "0x180A56190")]
    private void CheckGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014EE token=0x60014EE RVA=0xA56190");
    }

    [Token(Token = "0x60014EF")]
    [Address(RVA = "0xA56670", Offset = "0xA55070", VA = "0x180A56670")]
    private void SetThrowParams(ThrowWeap potentialGrenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014EF token=0x60014EF RVA=0xA56670");
    }

    [Token(Token = "0x60014F0")]
    [Address(RVA = "0xA56700", Offset = "0xA55100", VA = "0x180A56700")]
    private bool Look2ThrowDir()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F0 token=0x60014F0 RVA=0xA56700");
    }

    [Token(Token = "0x60014F1")]
    [Address(RVA = "0xA56940", Offset = "0xA55340", VA = "0x180A56940")]
    private bool AimingUpd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F1 token=0x60014F1 RVA=0xA56940");
    }

    [Token(Token = "0x60014F2")]
    [Address(RVA = "0xA56950", Offset = "0xA55350", VA = "0x180A56950")]
    private void EndAll([Optional] ThrowWeap grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F2 token=0x60014F2 RVA=0xA56950");
    }

    [Token(Token = "0x60014F3")]
    [Address(RVA = "0xA56E10", Offset = "0xA55810", VA = "0x180A56E10")]
    private void UpdNextAttempt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F3 token=0x60014F3 RVA=0xA56E10");
    }

    [Token(Token = "0x60014F4")]
    [Address(RVA = "0xA56EA0", Offset = "0xA558A0", VA = "0x180A56EA0")]
    private bool CheckFriend(Vector3 trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F4 token=0x60014F4 RVA=0xA56EA0");
    }

    [Token(Token = "0x60014F5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F5 token=0x60014F5 RVA=0x6C2000");
    }

    [Token(Token = "0x60014F6")]
    [Address(RVA = "0xA57050", Offset = "0xA55A50", VA = "0x180A57050")]
    [CompilerGenerated]
    private void _003CThrowCallbackInner_003Eb__54_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F6 token=0x60014F6 RVA=0xA57050");
    }

    [Token(Token = "0x60014F7")]
    [Address(RVA = "0xA57250", Offset = "0xA55C50", VA = "0x180A57250")]
    [CompilerGenerated]
    private void _003CThrowCallbackInner_003Eb__54_1(Result<IGrenadeController> throwResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F7 token=0x60014F7 RVA=0xA57250");
    }

    [Token(Token = "0x60014F8")]
    [Address(RVA = "0xA57260", Offset = "0xA55C60", VA = "0x180A57260")]
    [CompilerGenerated]
    private void _003CEndAll_003Eb__69_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014F8 token=0x60014F8 RVA=0xA57260");
    }
}
