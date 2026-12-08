// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200360A")]
[ScriptOrder(22000)]
public sealed class WindowBreakerManager : MonoBehaviour
{
    [Token(Token = "0x200360B")]
    public interface IBreakable
    {
        [Token(Token = "0x6014BBD")]
        void Break(WindowBreakingConfig.Crack crack, in Vector3 position, in Vector3 force, float angle);
    }

    [Token(Token = "0x200360C")]
    private struct BrokenWindowDescription
    {
        [Token(Token = "0x40114F3")]
        [FieldOffset(Offset = "0x0")]
        public IBreakable Breakable;

        [Token(Token = "0x40114F4")]
        [FieldOffset(Offset = "0x8")]
        public WindowBreakingConfig.Crack Crack;

        [Token(Token = "0x40114F5")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 Position;

        [Token(Token = "0x40114F6")]
        [FieldOffset(Offset = "0x1C")]
        public Vector3 Force;

        [Token(Token = "0x40114F7")]
        [FieldOffset(Offset = "0x28")]
        public float Angle;
    }

    [Token(Token = "0x200360D")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40114F8")]
        [FieldOffset(Offset = "0x0")]
        public static Action<WindowBreaker, DamageInfo, WindowBreakingConfig.Crack, float> _003C0_003E__OnWindowHit;
    }

    [Token(Token = "0x40114EE")]
    private const int STUCKPIECEQUANTITY = 5000;

    [Token(Token = "0x40114EF")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static WindowBreakerManager Instance__BackingField;

    [Token(Token = "0x40114F0")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Queue<BrokenWindowDescription> _brokenWindowDescriptions;

    [Token(Token = "0x40114F1")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BrokenWindowPieceTemplate _stuckPiecePrefab;

    [Token(Token = "0x40114F2")]
    [FieldOffset(Offset = "0x28")]
    private Queue<BrokenWindowPiece> _pieces;

    [Token(Token = "0x17003650")]
    public static WindowBreakerManager Instance
    {
        [Token(Token = "0x6014BB0")]
        [Address(RVA = "0x13D8E20", Offset = "0x13D7820", VA = "0x1813D8E20")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BB0 token=0x6014BB0 RVA=0x13D8E20"); }
        [Token(Token = "0x6014BB1")]
        [Address(RVA = "0x13D8E80", Offset = "0x13D7880", VA = "0x1813D8E80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BB1 token=0x6014BB1 RVA=0x13D8E80"); }
    }

    [Token(Token = "0x6014BB2")]
    [Address(RVA = "0x13D8F30", Offset = "0x13D7930", VA = "0x1813D8F30")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BB2 token=0x6014BB2 RVA=0x13D8F30");
    }

    [Token(Token = "0x6014BB3")]
    [Address(RVA = "0x13D9390", Offset = "0x13D7D90", VA = "0x1813D9390")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BB3 token=0x6014BB3 RVA=0x13D9390");
    }

    [Token(Token = "0x6014BB4")]
    [Address(RVA = "0x13D9640", Offset = "0x13D8040", VA = "0x1813D9640")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BB4 token=0x6014BB4 RVA=0x13D9640");
    }

    [Token(Token = "0x6014BB5")]
    [Address(RVA = "0x13D9810", Offset = "0x13D8210", VA = "0x1813D9810")]
    public void ReturnToPool(BrokenWindowPiece piece)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BB5 token=0x6014BB5 RVA=0x13D9810");
    }

    [Token(Token = "0x6014BB6")]
    [Address(RVA = "0x13D9F90", Offset = "0x13D8990", VA = "0x1813D9F90")]
    public BrokenWindowPiece GetBrokenWindowPiece()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BB6 token=0x6014BB6 RVA=0x13D9F90");
    }

    [Token(Token = "0x6014BB7")]
    [Address(RVA = "0x13DA150", Offset = "0x13D8B50", VA = "0x1813DA150")]
    private static void OnWindowHit(WindowBreaker windowBreaker, DamageInfo info, WindowBreakingConfig.Crack brokenWindowCrack, float angle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BB7 token=0x6014BB7 RVA=0x13DA150");
    }

    [Token(Token = "0x6014BB8")]
    [Address(RVA = "0x13DA3C0", Offset = "0x13D8DC0", VA = "0x1813DA3C0")]
    private void GenerateStuckPieces()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BB8 token=0x6014BB8 RVA=0x13DA3C0");
    }

    [Token(Token = "0x6014BB9")]
    [Address(RVA = "0x13DA510", Offset = "0x13D8F10", VA = "0x1813DA510")]
    private BrokenWindowPiece CreatePieceByTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BB9 token=0x6014BB9 RVA=0x13DA510");
    }

    [Token(Token = "0x6014BBA")]
    [Address(RVA = "0x13DA5F0", Offset = "0x13D8FF0", VA = "0x1813DA5F0")]
    public static BrokenWindowPiece CreateBrokenWindowPiece()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BBA token=0x6014BBA RVA=0x13DA5F0");
    }

    [Token(Token = "0x6014BBB")]
    [Address(RVA = "0x13DAD10", Offset = "0x13D9710", VA = "0x1813DAD10")]
    public WindowBreakerManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BBB token=0x6014BBB RVA=0x13DAD10");
    }

    [Token(Token = "0x6014BBC")]
    [Address(RVA = "0x13DAE00", Offset = "0x13D9800", VA = "0x1813DAE00")]
    static WindowBreakerManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BBC token=0x6014BBC RVA=0x13DAE00");
    }
}
