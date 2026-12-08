// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007B8")]
public class GUILabelDebugger : MonoBehaviour
{
    [Token(Token = "0x20007B9")]
    private class DebugLabel
    {
        [Token(Token = "0x4002D48")]
        [FieldOffset(Offset = "0x10")]
        private readonly string _formatString;

        [Token(Token = "0x4002D49")]
        [FieldOffset(Offset = "0x18")]
        private readonly string _labelName;

        [Token(Token = "0x4002D4A")]
        [FieldOffset(Offset = "0x20")]
        private readonly GUIStyle _lineStyle;

        [Token(Token = "0x4002D4B")]
        [FieldOffset(Offset = "0x28")]
        private Color _color;

        [Token(Token = "0x4002D4C")]
        [FieldOffset(Offset = "0x38")]
        private string _debugText;

        [Token(Token = "0x60036E7")]
        [Address(RVA = "0x1C52EB0", Offset = "0x1C518B0", VA = "0x181C52EB0")]
        public DebugLabel(string name, string text, Color color, bool withWhiteBack)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036E7 token=0x60036E7 RVA=0x1C52EB0");
        }

        [Token(Token = "0x60036E8")]
        [Address(RVA = "0x1C53270", Offset = "0x1C51C70", VA = "0x181C53270")]
        public void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036E8 token=0x60036E8 RVA=0x1C53270");
        }

        [Token(Token = "0x60036E9")]
        [Address(RVA = "0x1C534F0", Offset = "0x1C51EF0", VA = "0x181C534F0")]
        public void Set(object msg, Color color)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036E9 token=0x60036E9 RVA=0x1C534F0");
        }
    }

    [Token(Token = "0x4002D45")]
    [FieldOffset(Offset = "0x0")]
    private static GUILabelDebugger _instance;

    [Token(Token = "0x4002D46")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<DebugLabel> _iterationList;

    [Token(Token = "0x4002D47")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<string, DebugLabel> _namedLabels;

    [Token(Token = "0x17000916")]
    private static GUILabelDebugger Instance
    {
        [Token(Token = "0x60036E0")]
        [Address(RVA = "0x1C522B0", Offset = "0x1C50CB0", VA = "0x181C522B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036E0 token=0x60036E0 RVA=0x1C522B0"); }
    }

    [Token(Token = "0x60036E1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Conditional("DEBUG")]
    public static void ShowLabel(string labelName, object msg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036E1 token=0x60036E1 RVA=0x6C2000");
    }

    [Token(Token = "0x60036E2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Conditional("DEBUG")]
    public static void ShowLabelContrasted(string labelName, object msg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036E2 token=0x60036E2 RVA=0x6C2000");
    }

    [Token(Token = "0x60036E3")]
    [Address(RVA = "0x1C52660", Offset = "0x1C51060", VA = "0x181C52660")]
    [Conditional("DEBUG")]
    public static void ShowLabel(string labelName, object msg, Color color, bool withWhiteBack = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036E3 token=0x60036E3 RVA=0x1C52660");
    }

    [Token(Token = "0x60036E4")]
    [Address(RVA = "0x1C52920", Offset = "0x1C51320", VA = "0x181C52920")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036E4 token=0x60036E4 RVA=0x1C52920");
    }

    [Token(Token = "0x60036E5")]
    [Address(RVA = "0x1C52BF0", Offset = "0x1C515F0", VA = "0x181C52BF0")]
    private void OnGUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036E5 token=0x60036E5 RVA=0x1C52BF0");
    }

    [Token(Token = "0x60036E6")]
    [Address(RVA = "0x1C52CC0", Offset = "0x1C516C0", VA = "0x181C52CC0")]
    public GUILabelDebugger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060036E6 token=0x60036E6 RVA=0x1C52CC0");
    }
}
