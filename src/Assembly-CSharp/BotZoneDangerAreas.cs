// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200027E")]
public class BotZoneDangerAreas
{
    [Token(Token = "0x200027F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x4000CE7")]
        [FieldOffset(Offset = "0x10")]
        public BotZoneDangerAreas _003C_003E4__this;

        [Token(Token = "0x4000CE8")]
        [FieldOffset(Offset = "0x18")]
        public AIDangerArea area;

        [Token(Token = "0x4000CE9")]
        [FieldOffset(Offset = "0x20")]
        public TimerManager.ITimer timer;

        [Token(Token = "0x6000E7A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E7A token=0x6000E7A RVA=0x6C2000");
        }

        [Token(Token = "0x6000E7B")]
        [Address(RVA = "0x2169B50", Offset = "0x2168550", VA = "0x182169B50")]
        internal void _003CAddDanger_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E7B token=0x6000E7B RVA=0x2169B50");
        }
    }

    [Token(Token = "0x4000CDE")]
    private const float DANGER_AREA_RADIUS = 8f;

    [Token(Token = "0x4000CDF")]
    private const float SDIST_TO_CREATE_AREA = 400f;

    [Token(Token = "0x4000CE0")]
    private const float STANDART_DANGER_AREA_PERIOD_SEC = 600f;

    [Token(Token = "0x4000CE1")]
    [FieldOffset(Offset = "0x10")]
    public BotZone ZoneOwner;

    [Token(Token = "0x4000CE2")]
    [FieldOffset(Offset = "0x18")]
    public HashSet<AIDangerArea> ActiveAreas;

    [Token(Token = "0x4000CE3")]
    [FieldOffset(Offset = "0x20")]
    private readonly HashSet<TimerManager.ITimer> _timers;

    [Token(Token = "0x4000CE4")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<Vector3> _deathPositions;

    [Token(Token = "0x4000CE5")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<AIDangerArea> m_OnDangerAreaCreated;

    [Token(Token = "0x4000CE6")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<AIDangerArea> m_OnDangerAreaRemoved;

    [Token(Token = "0x14000010")]
    public event Action<AIDangerArea> OnDangerAreaCreated
    {
        [Token(Token = "0x6000E6E")]
        [Address(RVA = "0x2168470", Offset = "0x2166E70", VA = "0x182168470")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E6E token=0x6000E6E RVA=0x2168470"); }
        [Token(Token = "0x6000E6F")]
        [Address(RVA = "0x2168580", Offset = "0x2166F80", VA = "0x182168580")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E6F token=0x6000E6F RVA=0x2168580"); }
    }

    [Token(Token = "0x14000011")]
    public event Action<AIDangerArea> OnDangerAreaRemoved
    {
        [Token(Token = "0x6000E70")]
        [Address(RVA = "0x2168690", Offset = "0x2167090", VA = "0x182168690")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E70 token=0x6000E70 RVA=0x2168690"); }
        [Token(Token = "0x6000E71")]
        [Address(RVA = "0x21687A0", Offset = "0x21671A0", VA = "0x1821687A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E71 token=0x6000E71 RVA=0x21687A0"); }
    }

    [Token(Token = "0x6000E72")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public void Init(BotZone zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E72 token=0x6000E72 RVA=0x700780");
    }

    [Token(Token = "0x6000E73")]
    [Address(RVA = "0x21688B0", Offset = "0x21672B0", VA = "0x1821688B0")]
    public void AddDanger(Vector3 point, float rad, float period = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E73 token=0x6000E73 RVA=0x21688B0");
    }

    [Token(Token = "0x6000E74")]
    [Address(RVA = "0x2168DB0", Offset = "0x21677B0", VA = "0x182168DB0")]
    public void BotDied(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E74 token=0x6000E74 RVA=0x2168DB0");
    }

    [Token(Token = "0x6000E75")]
    [Address(RVA = "0x2169230", Offset = "0x2167C30", VA = "0x182169230")]
    public void Complete(AIDangerArea area)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E75 token=0x6000E75 RVA=0x2169230");
    }

    [Token(Token = "0x6000E76")]
    [Address(RVA = "0x21693B0", Offset = "0x2167DB0", VA = "0x1821693B0")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E76 token=0x6000E76 RVA=0x21693B0");
    }

    [Token(Token = "0x6000E77")]
    [Address(RVA = "0x2169660", Offset = "0x2168060", VA = "0x182169660")]
    private void CreateDangerArea(Vector3 p1, Vector3 p2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E77 token=0x6000E77 RVA=0x2169660");
    }

    [Token(Token = "0x6000E78")]
    [Address(RVA = "0x21696F0", Offset = "0x21680F0", VA = "0x1821696F0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E78 token=0x6000E78 RVA=0x21696F0");
    }

    [Token(Token = "0x6000E79")]
    [Address(RVA = "0x2169960", Offset = "0x2168360", VA = "0x182169960")]
    public BotZoneDangerAreas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E79 token=0x6000E79 RVA=0x2169960");
    }
}
