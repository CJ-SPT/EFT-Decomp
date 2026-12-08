// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AF5")]
public static class BulletSoundsUtils
{
    [Token(Token = "0x4004224")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action<SonicBulletSoundPlayer.SonicInfo> m_OnShoot;

    [Token(Token = "0x4004225")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static Action<SonicBulletSoundPlayer.SonicInfo> m_OnSniperZoneShoot;

    [Token(Token = "0x4004226")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private static Action<IPlayer, IPlayer, Vector3> m_OnArmorHit;

    [Token(Token = "0x140000E1")]
    public static event Action<SonicBulletSoundPlayer.SonicInfo> OnShoot
    {
        [Token(Token = "0x6004DA5")]
        [Address(RVA = "0x1E3C4D0", Offset = "0x1E3AED0", VA = "0x181E3C4D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DA5 token=0x6004DA5 RVA=0x1E3C4D0"); }
        [Token(Token = "0x6004DA6")]
        [Address(RVA = "0x1E3C600", Offset = "0x1E3B000", VA = "0x181E3C600")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DA6 token=0x6004DA6 RVA=0x1E3C600"); }
    }

    [Token(Token = "0x140000E2")]
    public static event Action<SonicBulletSoundPlayer.SonicInfo> OnSniperZoneShoot
    {
        [Token(Token = "0x6004DA7")]
        [Address(RVA = "0x1E3C730", Offset = "0x1E3B130", VA = "0x181E3C730")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DA7 token=0x6004DA7 RVA=0x1E3C730"); }
        [Token(Token = "0x6004DA8")]
        [Address(RVA = "0x1E3C870", Offset = "0x1E3B270", VA = "0x181E3C870")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DA8 token=0x6004DA8 RVA=0x1E3C870"); }
    }

    [Token(Token = "0x140000E3")]
    public static event Action<IPlayer, IPlayer, Vector3> OnArmorHit
    {
        [Token(Token = "0x6004DA9")]
        [Address(RVA = "0x1E3C9B0", Offset = "0x1E3B3B0", VA = "0x181E3C9B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DA9 token=0x6004DA9 RVA=0x1E3C9B0"); }
        [Token(Token = "0x6004DAA")]
        [Address(RVA = "0x1E3CAF0", Offset = "0x1E3B4F0", VA = "0x181E3CAF0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DAA token=0x6004DAA RVA=0x1E3CAF0"); }
    }

    [Token(Token = "0x6004DAB")]
    [Address(RVA = "0x1E3CC30", Offset = "0x1E3B630", VA = "0x181E3CC30")]
    public static void HitArmor(IPlayer player, IPlayer enemy, Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DAB token=0x6004DAB RVA=0x1E3CC30");
    }

    [Token(Token = "0x6004DAC")]
    [Address(RVA = "0x1E3CCC0", Offset = "0x1E3B6C0", VA = "0x181E3CCC0")]
    public static void SniperZoneShoot(SonicBulletSoundPlayer.SonicInfo sonicInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DAC token=0x6004DAC RVA=0x1E3CCC0");
    }

    [Token(Token = "0x6004DAD")]
    [Address(RVA = "0x1E3CD20", Offset = "0x1E3B720", VA = "0x181E3CD20")]
    public static void Shoot(SonicBulletSoundPlayer.SonicInfo sonicInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DAD token=0x6004DAD RVA=0x1E3CD20");
    }

    [Token(Token = "0x6004DAE")]
    [Address(RVA = "0x1E3CD80", Offset = "0x1E3B780", VA = "0x181E3CD80")]
    public static bool SphereIntersection(Vector3 start, Vector3 end, Vector3 center, float radius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DAE token=0x6004DAE RVA=0x1E3CD80");
    }

    [Token(Token = "0x6004DAF")]
    [Address(RVA = "0x1E3CF90", Offset = "0x1E3B990", VA = "0x181E3CF90")]
    public static (Vector3, float) CalculateNormalFromPoint(Vector3 start, Vector3 end, Vector3 center)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DAF token=0x6004DAF RVA=0x1E3CF90");
    }

    [Token(Token = "0x6004DB0")]
    [Address(RVA = "0x1E3D220", Offset = "0x1E3BC20", VA = "0x181E3D220")]
    public static float CalculateRadAngle(Vector3 forward, Vector3 bullet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DB0 token=0x6004DB0 RVA=0x1E3D220");
    }

    [Token(Token = "0x6004DB1")]
    [Address(RVA = "0x1E3D2E0", Offset = "0x1E3BCE0", VA = "0x181E3D2E0")]
    public static float CalculatePan(Vector3 forward, Vector3 bullet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DB1 token=0x6004DB1 RVA=0x1E3D2E0");
    }

    [Token(Token = "0x6004DB2")]
    [Address(RVA = "0x1E3D3D0", Offset = "0x1E3BDD0", VA = "0x181E3D3D0")]
    public static float CalculateInversePan(Vector3 forward, Vector3 bullet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DB2 token=0x6004DB2 RVA=0x1E3D3D0");
    }
}
