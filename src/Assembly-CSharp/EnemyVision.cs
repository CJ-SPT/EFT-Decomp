// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x2000500")]
public class EnemyVision
{
    [Token(Token = "0x4001B85")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool Visible__BackingField;

    [Token(Token = "0x4001B86")]
    [FieldOffset(Offset = "0x11")]
    public bool CanShoot;

    [Token(Token = "0x4001B87")]
    [FieldOffset(Offset = "0x14")]
    public float VisibilityLevel;

    [Token(Token = "0x4001B88")]
    [FieldOffset(Offset = "0x18")]
    private EEnemyPartVisibleType _visibleType;

    [Token(Token = "0x170005E0")]
    public bool Visible
    {
        [Token(Token = "0x600250A")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600250A nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Visible__BackingField;
        }
        [Token(Token = "0x600250B")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600250B nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Visible__BackingField = value;
        }
    }

    [Token(Token = "0x170005E1")]
    public EEnemyPartVisibleType VisibleType
    {
        [Token(Token = "0x600250D")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x0600250D nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._visibleType;
        }
        [Token(Token = "0x600250C")]
        [Address(RVA = "0x1AB6310", Offset = "0x1AB4D10", VA = "0x181AB6310")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600250C token=0x600250C RVA=0x1AB6310"); }
    }

    [Token(Token = "0x600250E")]
    [Address(RVA = "0x1AB6320", Offset = "0x1AB4D20", VA = "0x181AB6320")]
    public EnemyVision(EEnemyPartVisibleType visibleType, bool canShoot, float visibilityLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600250E token=0x600250E RVA=0x1AB6320");
    }

    [Token(Token = "0x600250F")]
    [Address(RVA = "0x1AB6340", Offset = "0x1AB4D40", VA = "0x181AB6340", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600250F token=0x600250F RVA=0x1AB6340");
    }
}
