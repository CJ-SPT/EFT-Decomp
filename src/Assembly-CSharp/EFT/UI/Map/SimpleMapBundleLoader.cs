// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Diz.DependencyManager;
using Il2CppDummyDll;

namespace EFT.UI.Map;

[Token(Token = "0x20040E7")]
public class SimpleMapBundleLoader : IPocketMapBundleLoader
{
    [Token(Token = "0x20040E8")]
    public class LoadingBundle
    {
        [Token(Token = "0x20040E9")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass3_0
        {
            [Token(Token = "0x40151FC")]
            [FieldOffset(Offset = "0x10")]
            public LoadingBundle _003C_003E4__this;

            [Token(Token = "0x40151FD")]
            [FieldOffset(Offset = "0x18")]
            public string bundleName;

            [Token(Token = "0x40151FE")]
            [FieldOffset(Offset = "0x20")]
            public Action loadedMap;

            [Token(Token = "0x6018C2C")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass3_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C2C token=0x6018C2C RVA=0x6C2000");
            }

            [Token(Token = "0x6018C2D")]
            [Address(RVA = "0x19A1A40", Offset = "0x19A0440", VA = "0x1819A1A40")]
            internal void _003CLoad_003Eb__0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C2D token=0x6018C2D RVA=0x19A1A40");
            }
        }

        [Token(Token = "0x40151F9")]
        [FieldOffset(Offset = "0x10")]
        public PocketMapConfig pocketMapConfig;

        [Token(Token = "0x40151FA")]
        [FieldOffset(Offset = "0x18")]
        public CancellationTokenSource loadingCancellation;

        [Token(Token = "0x40151FB")]
        [FieldOffset(Offset = "0x20")]
        public DependencyGraph<Diz.Resources.IEasyBundle>.Token currentMapToken;

        [Token(Token = "0x6018C29")]
        [Address(RVA = "0x19A1500", Offset = "0x199FF00", VA = "0x1819A1500")]
        public void Load(string bundleName, Action loadedMap)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C29 token=0x6018C29 RVA=0x19A1500");
        }

        [Token(Token = "0x6018C2A")]
        [Address(RVA = "0x19A18A0", Offset = "0x19A02A0", VA = "0x1819A18A0")]
        public void CancelAndRelease()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C2A token=0x6018C2A RVA=0x19A18A0");
        }

        [Token(Token = "0x6018C2B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LoadingBundle()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C2B token=0x6018C2B RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20040EA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40151FF")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4015200")]
        [FieldOffset(Offset = "0x8")]
        public static Action<PocketMapConfig> _003C_003E9__6_0;

        [Token(Token = "0x6018C2E")]
        [Address(RVA = "0x19A1B40", Offset = "0x19A0540", VA = "0x1819A1B40")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C2E token=0x6018C2E RVA=0x19A1B40");
        }

        [Token(Token = "0x6018C2F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C2F token=0x6018C2F RVA=0x6C2000");
        }

        [Token(Token = "0x6018C30")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003C_002Ector_003Eb__6_0(PocketMapConfig _003Cp0_003E)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C30 token=0x6018C30 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20040EB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x4015201")]
        [FieldOffset(Offset = "0x10")]
        public SimpleMapBundleLoader _003C_003E4__this;

        [Token(Token = "0x4015202")]
        [FieldOffset(Offset = "0x18")]
        public LoadingBundle loadingBundle;

        [Token(Token = "0x6018C31")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C31 token=0x6018C31 RVA=0x6C2000");
        }

        [Token(Token = "0x6018C32")]
        [Address(RVA = "0x19A1BE0", Offset = "0x19A05E0", VA = "0x1819A1BE0")]
        internal void _003CRequestBundle_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C32 token=0x6018C32 RVA=0x19A1BE0");
        }
    }

    [Token(Token = "0x40151F6")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<PocketMapConfig> m_BundleReceived;

    [Token(Token = "0x40151F7")]
    [FieldOffset(Offset = "0x18")]
    private string _mapBundleName;

    [Token(Token = "0x40151F8")]
    [FieldOffset(Offset = "0x20")]
    private List<LoadingBundle> _loadingPresets;

    [Token(Token = "0x14000504")]
    public event Action<PocketMapConfig> BundleReceived
    {
        [Token(Token = "0x6018C24")]
        [Address(RVA = "0x19A0AB0", Offset = "0x199F4B0", VA = "0x1819A0AB0", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C24 token=0x6018C24 RVA=0x19A0AB0"); }
        [Token(Token = "0x6018C25")]
        [Address(RVA = "0x19A0BC0", Offset = "0x199F5C0", VA = "0x1819A0BC0", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C25 token=0x6018C25 RVA=0x19A0BC0"); }
    }

    [Token(Token = "0x6018C26")]
    [Address(RVA = "0x19A0CD0", Offset = "0x199F6D0", VA = "0x1819A0CD0")]
    public SimpleMapBundleLoader(string mapBundleBundleName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C26 token=0x6018C26 RVA=0x19A0CD0");
    }

    [Token(Token = "0x6018C27")]
    [Address(RVA = "0x19A0F80", Offset = "0x199F980", VA = "0x1819A0F80", Slot = "6")]
    public void RequestBundle(int scalePreset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C27 token=0x6018C27 RVA=0x19A0F80");
    }

    [Token(Token = "0x6018C28")]
    [Address(RVA = "0x19A1240", Offset = "0x199FC40", VA = "0x1819A1240")]
    public void UnloadMapBundle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C28 token=0x6018C28 RVA=0x19A1240");
    }
}
