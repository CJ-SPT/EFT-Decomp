// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200068D")]
public class AIMinePoint : MonoBehaviour, IAICorePointLink
{
    [Token(Token = "0x40027DC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private int _idCore;

    [Token(Token = "0x40027DD")]
    [FieldOffset(Offset = "0x24")]
    public int Id;

    [Token(Token = "0x40027DE")]
    [FieldOffset(Offset = "0x28")]
    public float Delta;

    [Token(Token = "0x40027DF")]
    [FieldOffset(Offset = "0x2C")]
    public float LastTimePlanted;

    [Token(Token = "0x40027E0")]
    [FieldOffset(Offset = "0x0")]
    public static Vector3 BaseLook;

    [Token(Token = "0x40027E1")]
    [FieldOffset(Offset = "0xC")]
    private static Color AUTO_POINT;

    [Token(Token = "0x40027E2")]
    [FieldOffset(Offset = "0x1C")]
    private static Color PREWARM_POINT;

    [Token(Token = "0x40027E3")]
    [FieldOffset(Offset = "0x2C")]
    private static Color PREWARM_POINT_AUTO;

    [Token(Token = "0x40027E4")]
    [FieldOffset(Offset = "0x30")]
    public bool IsAuto;

    [Token(Token = "0x40027E5")]
    [FieldOffset(Offset = "0x31")]
    public bool IsForPrewarm;

    [Token(Token = "0x40027E6")]
    [FieldOffset(Offset = "0x34")]
    public float SafeRad;

    [Token(Token = "0x40027E7")]
    [FieldOffset(Offset = "0x38")]
    public float Priority;

    [Token(Token = "0x40027E8")]
    [FieldOffset(Offset = "0x40")]
    private AICorePoint _corePointInGame;

    [Token(Token = "0x40027E9")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private float SSafeRad__BackingField;

    [Token(Token = "0x40027EA")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private bool HaveSafeRadius__BackingField;

    [Token(Token = "0x17000841")]
    public AICorePoint CorePointInGame
    {
        [Token(Token = "0x600314C")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600314C nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._corePointInGame;
        }
    }

    [Token(Token = "0x17000842")]
    public Vector3 Position
    {
        [Token(Token = "0x600314D")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600314D token=0x600314D RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x17000843")]
    public float SSafeRad
    {
        [Token(Token = "0x600314E")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600314E nativeRVA=0xCCD1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SSafeRad__BackingField;
        }
        [Token(Token = "0x600314F")]
        [Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600314F nativeRVA=0xE16DC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SSafeRad__BackingField = value;
        }
    }

    [Token(Token = "0x17000844")]
    public bool HaveSafeRadius
    {
        [Token(Token = "0x6003150")]
        [Address(RVA = "0xBE6A60", Offset = "0xBE5460", VA = "0x180BE6A60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003150 nativeRVA=0xBE6A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveSafeRadius__BackingField;
        }
        [Token(Token = "0x6003151")]
        [Address(RVA = "0xCA9AB0", Offset = "0xCA84B0", VA = "0x180CA9AB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06003151 nativeRVA=0xCA9AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveSafeRadius__BackingField = value;
        }
    }

    [Token(Token = "0x600314B")]
    [Address(RVA = "0x1BCF6A0", Offset = "0x1BCE0A0", VA = "0x181BCF6A0")]
    public void Restore(AICorePointHolder cores)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600314B token=0x600314B RVA=0x1BCF6A0");
    }

    [Token(Token = "0x6003152")]
    [Address(RVA = "0x1BCF720", Offset = "0x1BCE120", VA = "0x181BCF720")]
    public void SetCore(AICorePoint coreP)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003152 token=0x6003152 RVA=0x1BCF720");
    }

    [Token(Token = "0x6003153")]
    [Address(RVA = "0x1BCF7B0", Offset = "0x1BCE1B0", VA = "0x181BCF7B0")]
    public void DrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003153 token=0x6003153 RVA=0x1BCF7B0");
    }

    [Token(Token = "0x6003154")]
    [Address(RVA = "0x1BCFD10", Offset = "0x1BCE710", VA = "0x181BCFD10")]
    public Tuple<Vector3, Vector3> GetSidePoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003154 token=0x6003154 RVA=0x1BCFD10");
    }

    [Token(Token = "0x6003155")]
    [Address(RVA = "0x1BD0010", Offset = "0x1BCEA10", VA = "0x181BD0010")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003155 token=0x6003155 RVA=0x1BD0010");
    }

    [Token(Token = "0x6003156")]
    [Address(RVA = "0x1BD0020", Offset = "0x1BCEA20", VA = "0x181BD0020")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003156 token=0x6003156 RVA=0x1BD0020");
    }

    [Token(Token = "0x6003157")]
    [Address(RVA = "0x1BD0090", Offset = "0x1BCEA90", VA = "0x181BD0090")]
    public AIMinePoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003157 token=0x6003157 RVA=0x1BD0090");
    }

    [Token(Token = "0x6003158")]
    [Address(RVA = "0x1BD00F0", Offset = "0x1BCEAF0", VA = "0x181BD00F0")]
    static AIMinePoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003158 token=0x6003158 RVA=0x1BD00F0");
    }
}
