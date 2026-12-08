// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003B63")]
public class Tooltip : UIElement
{
    [Token(Token = "0x4013282")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RectTransform _mainTransform;

    [Token(Token = "0x4013283")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RectTransform _boundsTransform;

    [Token(Token = "0x4013284")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private Coroutine _showCoroutine;

    [Token(Token = "0x4013285")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private Vector2 _offset;

    [Token(Token = "0x4013286")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private bool _isPositionLocked;

    [Token(Token = "0x4013287")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private LayoutElement _layoutElement;

    [Token(Token = "0x4013288")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private float _defaultWidth;

    [Token(Token = "0x4013289")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    [CompilerGenerated]
    private bool Locked__BackingField;

    [Token(Token = "0x401328A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA5")]
    [CompilerGenerated]
    private bool Displayed__BackingField;

    [Token(Token = "0x170039C2")]
    public bool Locked
    {
        [Token(Token = "0x601694D")]
        [Address(RVA = "0xA8CCF0", Offset = "0xA8B6F0", VA = "0x180A8CCF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601694D nativeRVA=0xA8CCF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Locked__BackingField;
        }
        [Token(Token = "0x601694E")]
        [Address(RVA = "0xA8CD00", Offset = "0xA8B700", VA = "0x180A8CD00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601694E nativeRVA=0xA8CD00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Locked__BackingField = value;
        }
    }

    [Token(Token = "0x170039C3")]
    public bool Displayed
    {
        [Token(Token = "0x601694F")]
        [Address(RVA = "0x168F020", Offset = "0x168DA20", VA = "0x18168F020")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601694F nativeRVA=0x168F020.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Displayed__BackingField;
        }
        [Token(Token = "0x6016950")]
        [Address(RVA = "0x168F030", Offset = "0x168DA30", VA = "0x18168F030")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06016950 nativeRVA=0x168F030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Displayed__BackingField = value;
        }
    }

    [Token(Token = "0x6016951")]
    [Address(RVA = "0x168F040", Offset = "0x168DA40", VA = "0x18168F040", Slot = "19")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016951 token=0x6016951 RVA=0x168F040");
    }

    [Token(Token = "0x6016952")]
    [Address(RVA = "0x168F170", Offset = "0x168DB70", VA = "0x18168F170", Slot = "20")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016952 token=0x6016952 RVA=0x168F170");
    }

    [Token(Token = "0x6016953")]
    [Address(RVA = "0xD7C1A0", Offset = "0xD7ABA0", VA = "0x180D7C1A0")]
    protected void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016953 token=0x6016953 RVA=0xD7C1A0");
    }

    [Token(Token = "0x6016954")]
    [Address(RVA = "0x168F200", Offset = "0x168DC00", VA = "0x18168F200")]
    protected CancellationToken Show([Optional] Vector2 offset, float delay = 0f, bool locked = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016954 token=0x6016954 RVA=0x168F200");
    }

    [Token(Token = "0x6016955")]
    [Address(RVA = "0x168F3C0", Offset = "0x168DDC0", VA = "0x18168F3C0", Slot = "17")]
    public override void Display()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016955 token=0x6016955 RVA=0x168F3C0");
    }

    [Token(Token = "0x6016956")]
    [Address(RVA = "0x168F400", Offset = "0x168DE00", VA = "0x18168F400", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016956 token=0x6016956 RVA=0x168F400");
    }

    [Token(Token = "0x6016957")]
    [Address(RVA = "0x168F4E0", Offset = "0x168DEE0", VA = "0x18168F4E0")]
    protected void OnApplicationFocus(bool hasFocus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016957 token=0x6016957 RVA=0x168F4E0");
    }

    [Token(Token = "0x6016958")]
    [Address(RVA = "0x168F510", Offset = "0x168DF10", VA = "0x18168F510")]
    public void LockPosition(Vector2 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016958 token=0x6016958 RVA=0x168F510");
    }

    [Token(Token = "0x6016959")]
    [Address(RVA = "0x1585730", Offset = "0x1584130", VA = "0x181585730")]
    public void UnlockPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016959 token=0x6016959 RVA=0x1585730");
    }

    [Token(Token = "0x601695A")]
    [Address(RVA = "0x168F520", Offset = "0x168DF20", VA = "0x18168F520")]
    protected void ApplyMaxWidth(float? maxWidth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601695A token=0x601695A RVA=0x168F520");
    }

    [Token(Token = "0x601695B")]
    [Address(RVA = "0x168F670", Offset = "0x168E070", VA = "0x18168F670")]
    private void InitializeLayoutElement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601695B token=0x601695B RVA=0x168F670");
    }

    [Token(Token = "0x601695C")]
    [Address(RVA = "0x168F170", Offset = "0x168DB70", VA = "0x18168F170")]
    protected void RefreshPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601695C token=0x601695C RVA=0x168F170");
    }

    [Token(Token = "0x601695D")]
    [Address(RVA = "0x168F870", Offset = "0x168E270", VA = "0x18168F870")]
    private void SetPosition(Vector2 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601695D token=0x601695D RVA=0x168F870");
    }

    [Token(Token = "0x601695E")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public Tooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601695E token=0x601695E RVA=0xBD6320");
    }
}
