// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000E9E")]
internal sealed class SnowRenderer
{
    [Token(Token = "0x2000E9F")]
    private sealed class Data : IDisposable
    {
        [Token(Token = "0x4005AA1")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private readonly string Name__BackingField;

        [Token(Token = "0x4005AA2")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private Camera Camera__BackingField;

        [Token(Token = "0x4005AA3")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private SnowRendererData RendererData__BackingField;

        [Token(Token = "0x4005AA4")]
        [FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private readonly List<UnityEngine.Object> Owners__BackingField;

        [Token(Token = "0x4005AA5")]
        [FieldOffset(Offset = "0x40")]
        private int _width;

        [Token(Token = "0x4005AA6")]
        [FieldOffset(Offset = "0x44")]
        private int _height;

        [Token(Token = "0x4005AA7")]
        [FieldOffset(Offset = "0x48")]
        private bool _allowHDR;

        [Token(Token = "0x4005AA8")]
        [FieldOffset(Offset = "0x50")]
        private SSAA _ssaa;

        [Token(Token = "0x17000F5A")]
        internal string Name
        {
            [Token(Token = "0x600636C")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600636C nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Name__BackingField;
            }
        }

        [Token(Token = "0x17000F5B")]
        internal Camera Camera
        {
            [Token(Token = "0x600636D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600636D nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Camera__BackingField;
            }
            [Token(Token = "0x600636E")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600636E token=0x600636E RVA=0x759C30"); }
        }

        [Token(Token = "0x17000F5C")]
        internal SnowRendererData RendererData
        {
            [Token(Token = "0x600636F")]
            [Address(RVA = "0x129F5D0", Offset = "0x129DFD0", VA = "0x18129F5D0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600636F token=0x600636F RVA=0x129F5D0"); }
            [Token(Token = "0x6006370")]
            [Address(RVA = "0x2065EA0", Offset = "0x20648A0", VA = "0x182065EA0")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006370 token=0x6006370 RVA=0x2065EA0");
            }
        }

        [Token(Token = "0x17000F5D")]
        internal List<UnityEngine.Object> Owners
        {
            [Token(Token = "0x6006371")]
            [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06006371 nativeRVA=0x72C150.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Owners__BackingField;
            }
        }

        [Token(Token = "0x6006372")]
        [Address(RVA = "0x2065F10", Offset = "0x2064910", VA = "0x182065F10")]
        internal static Data Create(Camera camera)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006372 token=0x6006372 RVA=0x2065F10");
        }

        [Token(Token = "0x6006373")]
        [Address(RVA = "0x2066560", Offset = "0x2064F60", VA = "0x182066560")]
        private Data(string name)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006373 token=0x6006373 RVA=0x2066560");
        }

        [Token(Token = "0x6006374")]
        [Address(RVA = "0x2066680", Offset = "0x2065080", VA = "0x182066680", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006374 token=0x6006374 RVA=0x2066680");
        }

        [Token(Token = "0x6006375")]
        [Address(RVA = "0x2066830", Offset = "0x2065230", VA = "0x182066830")]
        private int Width()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006375 token=0x6006375 RVA=0x2066830");
        }

        [Token(Token = "0x6006376")]
        [Address(RVA = "0x2066960", Offset = "0x2065360", VA = "0x182066960")]
        private int Height()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006376 token=0x6006376 RVA=0x2066960");
        }

        [Token(Token = "0x6006377")]
        [Address(RVA = "0x2066A90", Offset = "0x2065490", VA = "0x182066A90")]
        internal bool TryUpdate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006377 token=0x6006377 RVA=0x2066A90");
        }

        [Token(Token = "0x6006378")]
        [Address(RVA = "0x2066F90", Offset = "0x2065990", VA = "0x182066F90")]
        internal bool HasOwner(UnityEngine.Object owner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006378 token=0x6006378 RVA=0x2066F90");
        }
    }

    [Token(Token = "0x4005A9F")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<Data> _data;

    [Token(Token = "0x4005AA0")]
    [FieldOffset(Offset = "0x0")]
    private static SnowRenderer _instance;

    [Token(Token = "0x17000F59")]
    internal static SnowRenderer Instance
    {
        [Token(Token = "0x6006363")]
        [Address(RVA = "0x2064EF0", Offset = "0x20638F0", VA = "0x182064EF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006363 token=0x6006363 RVA=0x2064EF0"); }
    }

    [Token(Token = "0x6006364")]
    [Address(RVA = "0x2065060", Offset = "0x2063A60", VA = "0x182065060")]
    internal void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006364 token=0x6006364 RVA=0x2065060");
    }

    [Token(Token = "0x6006365")]
    [Address(RVA = "0x2065150", Offset = "0x2063B50", VA = "0x182065150")]
    internal SnowRendererData GetOrCreateSnowRenderData(Camera currentCamera, UnityEngine.Object owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006365 token=0x6006365 RVA=0x2065150");
    }

    [Token(Token = "0x6006366")]
    [Address(RVA = "0x20651A0", Offset = "0x2063BA0", VA = "0x1820651A0")]
    internal RenderTexture GetOrCreateDisableSnowMask(Camera currentCamera, UnityEngine.Object owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006366 token=0x6006366 RVA=0x20651A0");
    }

    [Token(Token = "0x6006367")]
    [Address(RVA = "0x20651C0", Offset = "0x2063BC0", VA = "0x1820651C0")]
    internal void TryUnregister(UnityEngine.Object owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006367 token=0x6006367 RVA=0x20651C0");
    }

    [Token(Token = "0x6006368")]
    [Address(RVA = "0x20654B0", Offset = "0x2063EB0", VA = "0x1820654B0")]
    internal void Unregister(UnityEngine.Object owner, Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006368 token=0x6006368 RVA=0x20654B0");
    }

    [Token(Token = "0x6006369")]
    [Address(RVA = "0x20657B0", Offset = "0x20641B0", VA = "0x1820657B0")]
    [CanBeNull]
    private Data TryGetData(Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006369 token=0x6006369 RVA=0x20657B0");
    }

    [Token(Token = "0x600636A")]
    [Address(RVA = "0x2065AE0", Offset = "0x20644E0", VA = "0x182065AE0")]
    private Data GetOrCreateData(Camera currentCamera, UnityEngine.Object owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600636A token=0x600636A RVA=0x2065AE0");
    }

    [Token(Token = "0x600636B")]
    [Address(RVA = "0x2065DE0", Offset = "0x20647E0", VA = "0x182065DE0")]
    public SnowRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600636B token=0x600636B RVA=0x2065DE0");
    }
}
