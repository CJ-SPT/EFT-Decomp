// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Debug.Models.DataModels;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Debug.View;

[Token(Token = "0x2002863")]
public class EditorGridView : MonoBehaviour
{
    [Token(Token = "0x400E16E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _drawRootPoint;

    [Token(Token = "0x400E16F")]
    [FieldOffset(Offset = "0x21")]
    [SerializeField]
    private bool _drawHitPoints;

    [Token(Token = "0x400E170")]
    [FieldOffset(Offset = "0x28")]
    private GridPointsDataModel _dataModel;

    [Token(Token = "0x400E171")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action m_OnUpdateTransform;

    [Token(Token = "0x400E172")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action m_OnUpdateDrawGrid;

    [Token(Token = "0x140002F2")]
    public event Action OnUpdateTransform
    {
        [Token(Token = "0x600FCA3")]
        [Address(RVA = "0xE99520", Offset = "0xE97F20", VA = "0x180E99520")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCA3 token=0x600FCA3 RVA=0xE99520"); }
        [Token(Token = "0x600FCA4")]
        [Address(RVA = "0xE99620", Offset = "0xE98020", VA = "0x180E99620")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCA4 token=0x600FCA4 RVA=0xE99620"); }
    }

    [Token(Token = "0x140002F3")]
    public event Action OnUpdateDrawGrid
    {
        [Token(Token = "0x600FCA5")]
        [Address(RVA = "0xE99720", Offset = "0xE98120", VA = "0x180E99720")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCA5 token=0x600FCA5 RVA=0xE99720"); }
        [Token(Token = "0x600FCA6")]
        [Address(RVA = "0xE99820", Offset = "0xE98220", VA = "0x180E99820")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCA6 token=0x600FCA6 RVA=0xE99820"); }
    }

    [Token(Token = "0x600FCA7")]
    [Address(RVA = "0xE99920", Offset = "0xE98320", VA = "0x180E99920")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCA7 token=0x600FCA7 RVA=0xE99920");
    }

    [Token(Token = "0x600FCA8")]
    [Address(RVA = "0xE99A60", Offset = "0xE98460", VA = "0x180E99A60")]
    public void UpdateDataModel(GridPointsDataModel dataModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCA8 token=0x600FCA8 RVA=0xE99A60");
    }

    [Token(Token = "0x600FCA9")]
    [Address(RVA = "0xE99AE0", Offset = "0xE984E0", VA = "0x180E99AE0")]
    private void DrawRootPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCA9 token=0x600FCA9 RVA=0xE99AE0");
    }

    [Token(Token = "0x600FCAA")]
    [Address(RVA = "0xE99BC0", Offset = "0xE985C0", VA = "0x180E99BC0")]
    private void DrawHitPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCAA token=0x600FCAA RVA=0xE99BC0");
    }

    [Token(Token = "0x600FCAB")]
    [Address(RVA = "0xE9A250", Offset = "0xE98C50", VA = "0x180E9A250")]
    private void DrawPoint(Vector3 position, Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCAB token=0x600FCAB RVA=0xE9A250");
    }

    [Token(Token = "0x600FCAC")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public EditorGridView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FCAC token=0x600FCAC RVA=0x6C3700");
    }
}
