// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace Game.Hideout;

[Token(Token = "0x200101A")]
public abstract class DynamicIterativeTextOutput : MonoBehaviour
{
    [Token(Token = "0x4006440")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _iterationShowTime;

    [Token(Token = "0x4006441")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    protected int _iterationsCount;

    [Token(Token = "0x4006442")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private int _maxLinesShowCount;

    [Token(Token = "0x4006443")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private bool _loop;

    [Token(Token = "0x4006444")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private TextMeshProUGUI _text;

    [Token(Token = "0x4006445")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<string> _showingLines;

    [Token(Token = "0x4006446")]
    [FieldOffset(Offset = "0x40")]
    private readonly List<string> _toShowLines;

    [Token(Token = "0x4006447")]
    [FieldOffset(Offset = "0x48")]
    private float _lastShowTime;

    [Token(Token = "0x4006448")]
    [FieldOffset(Offset = "0x4C")]
    private float _deltaShow;

    [Token(Token = "0x4006449")]
    [FieldOffset(Offset = "0x50")]
    private int _currentIteration;

    [Token(Token = "0x400644A")]
    [FieldOffset(Offset = "0x54")]
    private bool _noLines;

    [Token(Token = "0x400644B")]
    [FieldOffset(Offset = "0x55")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x1700107C")]
    public bool IsEnabled
    {
        [Token(Token = "0x6006BF0")]
        [Address(RVA = "0x1D720C0", Offset = "0x1D70AC0", VA = "0x181D720C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006BF0 nativeRVA=0x1D720C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x6006BF1")]
        [Address(RVA = "0x1D720D0", Offset = "0x1D70AD0", VA = "0x181D720D0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06006BF1 nativeRVA=0x1D720D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x1700107D")]
    protected virtual bool IsComplete
    {
        [Token(Token = "0x6006BF2")]
        [Address(RVA = "0x217ACE0", Offset = "0x21796E0", VA = "0x18217ACE0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BF2 token=0x6006BF2 RVA=0x217ACE0"); }
    }

    [Token(Token = "0x6006BF3")]
    [Address(RVA = "0x217ACF0", Offset = "0x21796F0", VA = "0x18217ACF0", Slot = "5")]
    public virtual void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BF3 token=0x6006BF3 RVA=0x217ACF0");
    }

    [Token(Token = "0x6006BF4")]
    [Address(RVA = "0x217AD20", Offset = "0x2179720", VA = "0x18217AD20", Slot = "6")]
    public virtual void Restart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BF4 token=0x6006BF4 RVA=0x217AD20");
    }

    [Token(Token = "0x6006BF5")]
    [Address(RVA = "0x217AD60", Offset = "0x2179760", VA = "0x18217AD60", Slot = "7")]
    protected virtual void StartNextIteration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BF5 token=0x6006BF5 RVA=0x217AD60");
    }

    [Token(Token = "0x6006BF6")]
    [Address(RVA = "0x217ADA0", Offset = "0x21797A0", VA = "0x18217ADA0")]
    private void AddNewLines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BF6 token=0x6006BF6 RVA=0x217ADA0");
    }

    [Token(Token = "0x6006BF7")]
    protected abstract List<string> GetNextLines();

    [Token(Token = "0x6006BF8")]
    protected abstract string FormatTextLine(string text);

    [Token(Token = "0x6006BF9")]
    [Address(RVA = "0x217AF20", Offset = "0x2179920", VA = "0x18217AF20")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BF9 token=0x6006BF9 RVA=0x217AF20");
    }

    [Token(Token = "0x6006BFA")]
    [Address(RVA = "0x217B330", Offset = "0x2179D30", VA = "0x18217B330", Slot = "10")]
    protected virtual void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BFA token=0x6006BFA RVA=0x217B330");
    }

    [Token(Token = "0x6006BFB")]
    [Address(RVA = "0x217B3C0", Offset = "0x2179DC0", VA = "0x18217B3C0", Slot = "11")]
    protected virtual void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BFB token=0x6006BFB RVA=0x217B3C0");
    }

    [Token(Token = "0x6006BFC")]
    [Address(RVA = "0x217B490", Offset = "0x2179E90", VA = "0x18217B490")]
    protected DynamicIterativeTextOutput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BFC token=0x6006BFC RVA=0x217B490");
    }
}
