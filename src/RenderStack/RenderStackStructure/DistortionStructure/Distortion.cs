// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.DistortionStructure;

[Token(Token = "0x20002A0")]
public class Distortion : IDistortion, IRenderStackObjectHost<DistortRenderer>, IRenderStackObjectHost, IFeature
{
    [Serializable]
    [Token(Token = "0x20002A1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400119B")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400119C")]
        [FieldOffset(Offset = "0x8")]
        public static Predicate<DistortRenderer> _003C_003E9__14_0;

        [Token(Token = "0x60011B3")]
        [Address(RVA = "0x4B67A10", Offset = "0x4B66410", VA = "0x184B67A10")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B3 token=0x60011B3 RVA=0x4B67A10");
        }

        [Token(Token = "0x60011B4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B4 token=0x60011B4 RVA=0x6C2000");
        }

        [Token(Token = "0x60011B5")]
        [Address(RVA = "0x4B67AB0", Offset = "0x4B664B0", VA = "0x184B67AB0")]
        internal bool _003CFlush_003Eb__14_0(DistortRenderer renderer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B5 token=0x60011B5 RVA=0x4B67AB0");
        }
    }

    [Token(Token = "0x4001199")]
    [FieldOffset(Offset = "0x10")]
    private readonly HashSet<DistortRenderer> _renderers;

    [Token(Token = "0x400119A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly DistortionProfile Profile__BackingField;

    [Token(Token = "0x170006FD")]
    public HashSet<DistortRenderer> Renderers
    {
        [Token(Token = "0x60011A8")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x060011A8 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._renderers;
        }
    }

    [Token(Token = "0x170006FE")]
    public DistortionProfile Profile
    {
        [Token(Token = "0x60011A9")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060011A9 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x60011AA")]
    [Address(RVA = "0x4B67210", Offset = "0x4B65C10", VA = "0x184B67210")]
    public Distortion(DistortionProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011AA token=0x60011AA RVA=0x4B67210");
    }

    [Token(Token = "0x60011AB")]
    [Address(RVA = "0x4B67330", Offset = "0x4B65D30", VA = "0x184B67330", Slot = "14")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011AB token=0x60011AB RVA=0x4B67330");
    }

    [Token(Token = "0x60011AC")]
    [Address(RVA = "0x4B675D0", Offset = "0x4B65FD0", VA = "0x184B675D0", Slot = "10")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011AC token=0x60011AC RVA=0x4B675D0");
    }

    [Token(Token = "0x60011AD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011AD token=0x60011AD RVA=0x6C2000");
    }

    [Token(Token = "0x60011AE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011AE token=0x60011AE RVA=0x6C2000");
    }

    [Token(Token = "0x60011AF")]
    [Address(RVA = "0x4B67640", Offset = "0x4B66040", VA = "0x184B67640", Slot = "4")]
    public void Register(DistortRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011AF token=0x60011AF RVA=0x4B67640");
    }

    [Token(Token = "0x60011B0")]
    [Address(RVA = "0x4B67700", Offset = "0x4B66100", VA = "0x184B67700", Slot = "5")]
    public void Unregister(DistortRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B0 token=0x60011B0 RVA=0x4B67700");
    }

    [Token(Token = "0x60011B1")]
    [Address(RVA = "0x4B67770", Offset = "0x4B66170", VA = "0x184B67770", Slot = "6")]
    public void Changed(DistortRenderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B1 token=0x60011B1 RVA=0x4B67770");
    }

    [Token(Token = "0x60011B2")]
    [Address(RVA = "0x4B67890", Offset = "0x4B66290", VA = "0x184B67890", Slot = "9")]
    public void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B2 token=0x60011B2 RVA=0x4B67890");
    }
}
