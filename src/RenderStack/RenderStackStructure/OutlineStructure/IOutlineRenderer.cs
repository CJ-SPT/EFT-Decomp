// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.OutlineStructure;

[Token(Token = "0x20001AD")]
public interface IOutlineRenderer : IDisposable
{
    [Token(Token = "0x17000515")]
    bool Enabled
    {
        [Token(Token = "0x6000BFD")]
        get;
        [Token(Token = "0x6000BFE")]
        set;
    }

    [Token(Token = "0x17000516")]
    RenderStackStructure.Data.CameraType CameraType
    {
        [Token(Token = "0x6000BFF")]
        get;
        [Token(Token = "0x6000C00")]
        set;
    }

    [Token(Token = "0x17000517")]
    List<Renderer> Team1
    {
        [Token(Token = "0x6000C01")]
        get;
        [Token(Token = "0x6000C02")]
        set;
    }

    [Token(Token = "0x17000518")]
    List<Renderer> Team2
    {
        [Token(Token = "0x6000C03")]
        get;
        [Token(Token = "0x6000C04")]
        set;
    }

    [Token(Token = "0x17000519")]
    List<Renderer> Team3
    {
        [Token(Token = "0x6000C05")]
        get;
        [Token(Token = "0x6000C06")]
        set;
    }

    [Token(Token = "0x1700051A")]
    List<Renderer> Team4
    {
        [Token(Token = "0x6000C07")]
        get;
        [Token(Token = "0x6000C08")]
        set;
    }

    [Token(Token = "0x1700051B")]
    Color Color1
    {
        [Token(Token = "0x6000C09")]
        get;
        [Token(Token = "0x6000C0A")]
        set;
    }

    [Token(Token = "0x1700051C")]
    Color Color2
    {
        [Token(Token = "0x6000C0B")]
        get;
        [Token(Token = "0x6000C0C")]
        set;
    }

    [Token(Token = "0x1700051D")]
    Color Color3
    {
        [Token(Token = "0x6000C0D")]
        get;
        [Token(Token = "0x6000C0E")]
        set;
    }

    [Token(Token = "0x1700051E")]
    Color Color4
    {
        [Token(Token = "0x6000C0F")]
        get;
        [Token(Token = "0x6000C10")]
        set;
    }
}
