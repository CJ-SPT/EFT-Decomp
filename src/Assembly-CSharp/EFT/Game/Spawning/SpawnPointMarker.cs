// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Game.Spawning;

[Token(Token = "0x2003242")]
[ExecuteInEditMode]
public sealed class SpawnPointMarker : MonoBehaviour, ISpawnPointCollider, IPositionPoint
{
    [Serializable]
    [Token(Token = "0x2003243")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010499")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401049A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<SpawnPointMarker, string> _003C_003E9__0_0;

        [Token(Token = "0x6013147")]
        [Address(RVA = "0x11FF930", Offset = "0x11FE330", VA = "0x1811FF930")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013147 token=0x6013147 RVA=0x11FF930");
        }

        [Token(Token = "0x6013148")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013148 token=0x6013148 RVA=0x6C2000");
        }

        [Token(Token = "0x6013149")]
        [Address(RVA = "0x11FF9D0", Offset = "0x11FE3D0", VA = "0x1811FF9D0")]
        internal string _003CTryCreate_003Eb__0_0(SpawnPointMarker marker)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013149 token=0x6013149 RVA=0x11FF9D0");
        }
    }

    [Token(Token = "0x2003244")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x401049B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SpawnPointParams @params;

        [Token(Token = "0x601314A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601314A token=0x601314A RVA=0x6C2000");
        }

        [Token(Token = "0x601314B")]
        [Address(RVA = "0x11FFA30", Offset = "0x11FE430", VA = "0x1811FFA30")]
        internal bool _003CCreate_003Eb__0(BotZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601314B token=0x601314B RVA=0x11FFA30");
        }
    }

    [Token(Token = "0x4010495")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public Color Color;

    [Token(Token = "0x4010496")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private SpawnPoint _spawnPoint;

    [Token(Token = "0x4010497")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Collider _collider;

    [Token(Token = "0x4010498")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private string _debugInfo;

    [Token(Token = "0x170030FE")]
    public int CorePointId
    {
        [Token(Token = "0x6013135")]
        [Address(RVA = "0x11FD490", Offset = "0x11FBE90", VA = "0x1811FD490")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013135 token=0x6013135 RVA=0x11FD490"); }
    }

    [Token(Token = "0x170030FF")]
    public Vector3 Position
    {
        [Token(Token = "0x6013136")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013136 token=0x6013136 RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x17003100")]
    public ISpawnPoint SpawnPoint
    {
        [Token(Token = "0x6013139")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013139 token=0x6013139 RVA=0x78C440"); }
    }

    [Token(Token = "0x17003101")]
    public string Id
    {
        [Token(Token = "0x601313A")]
        [Address(RVA = "0x11FDD00", Offset = "0x11FC700", VA = "0x1811FDD00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601313A token=0x601313A RVA=0x11FDD00"); }
        [Token(Token = "0x601313B")]
        [Address(RVA = "0x11FDD20", Offset = "0x11FC720", VA = "0x1811FDD20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601313B token=0x601313B RVA=0x11FDD20"); }
    }

    [Token(Token = "0x17003102")]
    public BotZone BotZone
    {
        [Token(Token = "0x601313C")]
        [Address(RVA = "0x11FDD90", Offset = "0x11FC790", VA = "0x1811FDD90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601313C token=0x601313C RVA=0x11FDD90"); }
        [Token(Token = "0x601313D")]
        [Address(RVA = "0x11FDDB0", Offset = "0x11FC7B0", VA = "0x1811FDDB0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601313D token=0x601313D RVA=0x11FDDB0"); }
    }

    [Token(Token = "0x17003103")]
    public EPlayerSideMask Sides
    {
        [Token(Token = "0x601313E")]
        [Address(RVA = "0x11FDE20", Offset = "0x11FC820", VA = "0x1811FDE20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601313E token=0x601313E RVA=0x11FDE20"); }
        [Token(Token = "0x601313F")]
        [Address(RVA = "0x11FDE40", Offset = "0x11FC840", VA = "0x1811FDE40")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601313F token=0x601313F RVA=0x11FDE40"); }
    }

    [Token(Token = "0x601312E")]
    [Address(RVA = "0x11FA6F0", Offset = "0x11F90F0", VA = "0x1811FA6F0")]
    public static void TryCreate(SpawnPointParams[] parameters, [Optional] Transform parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601312E token=0x601312E RVA=0x11FA6F0");
    }

    [Token(Token = "0x601312F")]
    [Address(RVA = "0x11FAC00", Offset = "0x11F9600", VA = "0x1811FAC00")]
    public static SpawnPointMarker Create(SpawnPointParams @params, [Optional] Transform parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601312F token=0x601312F RVA=0x11FAC00");
    }

    [Token(Token = "0x6013130")]
    [Address(RVA = "0x11FADD0", Offset = "0x11F97D0", VA = "0x1811FADD0")]
    public static SpawnPointMarker Create(SpawnPointParams @params, GameObject go)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013130 token=0x6013130 RVA=0x11FADD0");
    }

    [Token(Token = "0x6013131")]
    [Address(RVA = "0x11FB750", Offset = "0x11FA150", VA = "0x1811FB750")]
    public void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013131 token=0x6013131 RVA=0x11FB750");
    }

    [Token(Token = "0x6013132")]
    [Address(RVA = "0x11FB800", Offset = "0x11FA200", VA = "0x1811FB800")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013132 token=0x6013132 RVA=0x11FB800");
    }

    [Token(Token = "0x6013133")]
    [Address(RVA = "0x11FCCD0", Offset = "0x11FB6D0", VA = "0x1811FCCD0")]
    private void DrawTall()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013133 token=0x6013133 RVA=0x11FCCD0");
    }

    [Token(Token = "0x6013134")]
    [Address(RVA = "0x11FD200", Offset = "0x11FBC00", VA = "0x1811FD200")]
    private void DrawCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013134 token=0x6013134 RVA=0x11FD200");
    }

    [Token(Token = "0x6013137")]
    [Address(RVA = "0x11FD590", Offset = "0x11FBF90", VA = "0x1811FD590")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013137 token=0x6013137 RVA=0x11FD590");
    }

    [Token(Token = "0x6013138")]
    [Address(RVA = "0x11FD9F0", Offset = "0x11FC3F0", VA = "0x1811FD9F0")]
    private string CreateDebugInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013138 token=0x6013138 RVA=0x11FD9F0");
    }

    [Token(Token = "0x6013140")]
    [Address(RVA = "0x11FDE60", Offset = "0x11FC860", VA = "0x1811FDE60", Slot = "4")]
    private bool EFT_002EGame_002ESpawning_002EISpawnPointCollider_002EContains(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013140 token=0x6013140 RVA=0x11FDE60");
    }

    [Token(Token = "0x6013141")]
    [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "5")]
    public string DebugInfo()
    {
        // Reimplemented token=0x06013141 nativeRVA=0x7397A0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._debugInfo;
    }

    [Token(Token = "0x6013142")]
    [Address(RVA = "0x11FE210", Offset = "0x11FCC10", VA = "0x1811FE210")]
    public SpawnPointParams CreateSpawnPointParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013142 token=0x6013142 RVA=0x11FE210");
    }

    [Token(Token = "0x6013143")]
    [Address(RVA = "0x11FE670", Offset = "0x11FD070", VA = "0x1811FE670")]
    public bool FixParams(in SpawnPointParams @params, AbstractLogger logger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013143 token=0x6013143 RVA=0x11FE670");
    }

    [Token(Token = "0x6013144")]
    [Address(RVA = "0x11FF110", Offset = "0x11FDB10", VA = "0x1811FF110")]
    public bool FixCollider(ISpawnColliderParams @params)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013144 token=0x6013144 RVA=0x11FF110");
    }

    [Token(Token = "0x6013145")]
    [Address(RVA = "0x11FF880", Offset = "0x11FE280", VA = "0x1811FF880")]
    public SpawnPointMarker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013145 token=0x6013145 RVA=0x11FF880");
    }

    [Token(Token = "0x6013146")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [CompilerGenerated]
    internal static void _003CFixParams_003Eg__LogFix_007C31_0(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013146 token=0x6013146 RVA=0x6C2000");
    }
}
