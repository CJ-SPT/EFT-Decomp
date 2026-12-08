// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Rendering.Clouds;

[Token(Token = "0x2002259")]
public abstract class CloudRenderer
{
    [Token(Token = "0x400C5DA")]
    [FieldOffset(Offset = "0x10")]
    public bool SupportDynamicSunLight;

    [Token(Token = "0x600DCCD")]
    public abstract void Build();

    [Token(Token = "0x600DCCE")]
    public abstract void Cleanup();

    [Token(Token = "0x600DCCF")]
    [Address(RVA = "0xC091D0", Offset = "0xC07BD0", VA = "0x180C091D0", Slot = "6")]
    public virtual bool GetSunLightCookieParameters(
        CloudSettings settings,
        BuiltinSkyParameters parameters,
        out CookieParameters cookieParams
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCCF token=0x600DCCF RVA=0xC091D0");
    }

    [Token(Token = "0x600DCD0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void RenderSunLightCookie(BuiltinSunCookieParameters builtinParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCD0 token=0x600DCD0 RVA=0x6C2000");
    }

    [Token(Token = "0x600DCD1")]
    internal abstract bool DoUpdate(BuiltinSkyParameters builtinParams);

    [Token(Token = "0x600DCD2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public virtual void PreRenderClouds(BuiltinSkyParameters builtinParams, bool renderForCubemap)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCD2 token=0x600DCD2 RVA=0x6C2000");
    }

    [Token(Token = "0x600DCD3")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "10")]
    public virtual bool RequiresPreRenderClouds(BuiltinSkyParameters builtinParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCD3 token=0x600DCD3 RVA=0x6C3680");
    }

    [Token(Token = "0x600DCD4")]
    public abstract void RenderClouds(BuiltinSkyParameters builtinParams, bool renderForCubemap);

    [Token(Token = "0x600DCD5")]
    [Address(RVA = "0x93BD00", Offset = "0x93A700", VA = "0x18093BD00")]
    protected CloudRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCD5 token=0x600DCD5 RVA=0x93BD00");
    }
}
