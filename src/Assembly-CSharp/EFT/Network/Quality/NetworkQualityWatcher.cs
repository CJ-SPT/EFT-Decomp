// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT.Network.Quality;

[Token(Token = "0x2002D3D")]
internal sealed class NetworkQualityWatcher
{
    [Token(Token = "0x2002D3E")]
    public sealed class KickCommand
    {
        [Token(Token = "0x400F438")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private float Time__BackingField;

        [Token(Token = "0x17002AFF")]
        public float Time
        {
            [Token(Token = "0x6011801")]
            [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06011801 nativeRVA=0x7262B0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Time__BackingField;
            }
            [Token(Token = "0x6011802")]
            [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06011802 nativeRVA=0x7262C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Time__BackingField = value;
            }
        }

        [Token(Token = "0x6011803")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public KickCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011803 token=0x6011803 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002D3F")]
    public sealed class Core
    {
        [Token(Token = "0x400F439")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float? TrackingTimer;

        [Token(Token = "0x400F43A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float? KickTimer;

        [Token(Token = "0x400F43B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float? PauseTimer;

        [Token(Token = "0x400F43C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float Pause;

        [Token(Token = "0x6011804")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Core()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011804 token=0x6011804 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400F435")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly NetworkQualityParam _networkQualityParams;

    [Token(Token = "0x400F436")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly Core _core;

    [Token(Token = "0x400F437")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private bool _started;

    [Token(Token = "0x17002AF9")]
    public NetworkQualityParam NetworkQualityParam
    {
        [Token(Token = "0x60117F2")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x060117F2 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._networkQualityParams;
        }
    }

    [Token(Token = "0x17002AFA")]
    private float? TrackingTimer
    {
        [Token(Token = "0x60117F4")]
        [Address(RVA = "0xA98AB0", Offset = "0xA974B0", VA = "0x180A98AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117F4 token=0x60117F4 RVA=0xA98AB0"); }
        [Token(Token = "0x60117F5")]
        [Address(RVA = "0x105A540", Offset = "0x1058F40", VA = "0x18105A540")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117F5 token=0x60117F5 RVA=0x105A540"); }
    }

    [Token(Token = "0x17002AFB")]
    private float? KickTimer
    {
        [Token(Token = "0x60117F6")]
        [Address(RVA = "0xE337B0", Offset = "0xE321B0", VA = "0x180E337B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117F6 token=0x60117F6 RVA=0xE337B0"); }
        [Token(Token = "0x60117F7")]
        [Address(RVA = "0x105A560", Offset = "0x1058F60", VA = "0x18105A560")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117F7 token=0x60117F7 RVA=0x105A560"); }
    }

    [Token(Token = "0x17002AFC")]
    private float? PauseTimer
    {
        [Token(Token = "0x60117F8")]
        [Address(RVA = "0x105A580", Offset = "0x1058F80", VA = "0x18105A580")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117F8 token=0x60117F8 RVA=0x105A580"); }
        [Token(Token = "0x60117F9")]
        [Address(RVA = "0x105A5A0", Offset = "0x1058FA0", VA = "0x18105A5A0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117F9 token=0x60117F9 RVA=0x105A5A0"); }
    }

    [Token(Token = "0x17002AFD")]
    private float Pause
    {
        [Token(Token = "0x60117FA")]
        [Address(RVA = "0x105A5C0", Offset = "0x1058FC0", VA = "0x18105A5C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117FA token=0x60117FA RVA=0x105A5C0"); }
        [Token(Token = "0x60117FB")]
        [Address(RVA = "0x105A5E0", Offset = "0x1058FE0", VA = "0x18105A5E0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117FB token=0x60117FB RVA=0x105A5E0"); }
    }

    [Token(Token = "0x17002AFE")]
    internal bool Started
    {
        [Token(Token = "0x60117FC")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x060117FC nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._started;
        }
        [Token(Token = "0x60117FD")]
        [Address(RVA = "0x105A600", Offset = "0x1059000", VA = "0x18105A600")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117FD token=0x60117FD RVA=0x105A600"); }
    }

    [Token(Token = "0x60117F3")]
    [Address(RVA = "0x105A440", Offset = "0x1058E40", VA = "0x18105A440")]
    internal NetworkQualityWatcher(NetworkQualityParam networkQualityParams, [Optional] Core core)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117F3 token=0x60117F3 RVA=0x105A440");
    }

    [Token(Token = "0x60117FE")]
    [Address(RVA = "0x105A640", Offset = "0x1059040", VA = "0x18105A640")]
    internal KickCommand Update(float now, int rtt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117FE token=0x60117FE RVA=0x105A640");
    }

    [Token(Token = "0x60117FF")]
    [Address(RVA = "0x105A7C0", Offset = "0x10591C0", VA = "0x18105A7C0")]
    private KickCommand TryKick(float now)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117FF token=0x60117FF RVA=0x105A7C0");
    }

    [Token(Token = "0x6011800")]
    [Address(RVA = "0x105A9D0", Offset = "0x10593D0", VA = "0x18105A9D0")]
    private void TryRestore(float now)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011800 token=0x6011800 RVA=0x105A9D0");
    }
}
