// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Network.Tools;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Network;

[Token(Token = "0x2002D11")]
public class ServerDebugGraph : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2002D12")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F37D")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F37E")]
        [FieldOffset(Offset = "0x8")]
        public static Func<(int, Color), int> _003C_003E9__12_0;

        [Token(Token = "0x400F37F")]
        [FieldOffset(Offset = "0x10")]
        public static Func<(int, Color), int> _003C_003E9__12_1;

        [Token(Token = "0x60116E1")]
        [Address(RVA = "0x1047260", Offset = "0x1045C60", VA = "0x181047260")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116E1 token=0x60116E1 RVA=0x1047260");
        }

        [Token(Token = "0x60116E2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116E2 token=0x60116E2 RVA=0x6C2000");
        }

        [Token(Token = "0x60116E3")]
        [Address(RVA = "0x1047300", Offset = "0x1045D00", VA = "0x181047300")]
        internal int _003COnDrawGizmos_003Eb__12_0((int, Color) v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116E3 token=0x60116E3 RVA=0x1047300");
        }

        [Token(Token = "0x60116E4")]
        [Address(RVA = "0x1047300", Offset = "0x1045D00", VA = "0x181047300")]
        internal int _003COnDrawGizmos_003Eb__12_1((int, Color) v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116E4 token=0x60116E4 RVA=0x1047300");
        }
    }

    [Token(Token = "0x400F375")]
    [FieldOffset(Offset = "0x0")]
    private static ServerDebugGraph _instance;

    [Token(Token = "0x400F376")]
    [FieldOffset(Offset = "0x20")]
    private CircularBuffer<(int, Color)> _values;

    [Token(Token = "0x400F377")]
    [FieldOffset(Offset = "0x28")]
    private List<(Vector3, Color)> _positions;

    [Token(Token = "0x400F378")]
    [FieldOffset(Offset = "0x30")]
    private Vector3 _position;

    [Token(Token = "0x400F379")]
    [FieldOffset(Offset = "0x3C")]
    private Vector2 _size;

    [Token(Token = "0x400F37A")]
    [FieldOffset(Offset = "0x44")]
    private Color _color;

    [Token(Token = "0x400F37B")]
    [FieldOffset(Offset = "0x54")]
    private int _min;

    [Token(Token = "0x400F37C")]
    [FieldOffset(Offset = "0x58")]
    private int _max;

    [Token(Token = "0x17002ADC")]
    public static ServerDebugGraph Instance
    {
        [Token(Token = "0x60116DC")]
        [Address(RVA = "0x1045CD0", Offset = "0x10446D0", VA = "0x181045CD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116DC token=0x60116DC RVA=0x1045CD0"); }
    }

    [Token(Token = "0x60116DD")]
    [Address(RVA = "0x1045EE0", Offset = "0x10448E0", VA = "0x181045EE0")]
    public void AddValue(int value, Color color, Vector3 position, Vector2 size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116DD token=0x60116DD RVA=0x1045EE0");
    }

    [Token(Token = "0x60116DE")]
    [Address(RVA = "0x1046060", Offset = "0x1044A60", VA = "0x181046060")]
    public void AddValue(int value, Color color, Vector3 position, Vector2 size, int min, int max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116DE token=0x60116DE RVA=0x1046060");
    }

    [Token(Token = "0x60116DF")]
    [Address(RVA = "0x10461D0", Offset = "0x1044BD0", VA = "0x1810461D0")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116DF token=0x60116DF RVA=0x10461D0");
    }

    [Token(Token = "0x60116E0")]
    [Address(RVA = "0x1047040", Offset = "0x1045A40", VA = "0x181047040")]
    public ServerDebugGraph()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116E0 token=0x60116E0 RVA=0x1047040");
    }
}
