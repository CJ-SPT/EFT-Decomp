// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Diz.Skinning;

[Token(Token = "0x20013CB")]
public class Skin : AbstractSkin
{
    [Token(Token = "0x40078DD")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [HideInInspector]
    private SkinnedMeshRenderer _skinnedMeshRenderer;

    [Token(Token = "0x40078DE")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [HideInInspector]
    private string[] _bonePaths;

    [Token(Token = "0x40078DF")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [HideInInspector]
    private string _rootBonePath;

    [Token(Token = "0x40078E0")]
    [FieldOffset(Offset = "0x40")]
    private Skeleton _skeleton;

    [Token(Token = "0x170012D7")]
    public override SkinnedMeshRenderer SkinnedMeshRenderer
    {
        [Token(Token = "0x600805E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600805E nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._skinnedMeshRenderer;
        }
    }

    [Token(Token = "0x600805F")]
    [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
    public void Init(Skeleton skeleton)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600805F token=0x600805F RVA=0x7397B0");
    }

    [Token(Token = "0x6008060")]
    [Address(RVA = "0x232CA80", Offset = "0x232B480", VA = "0x18232CA80", Slot = "4")]
    public override void ApplySkin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008060 token=0x6008060 RVA=0x232CA80");
    }

    [Token(Token = "0x6008061")]
    [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
    public string[] GetBonePaths()
    {
        // Reimplemented token=0x06008061 nativeRVA=0x78C440.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._bonePaths;
    }

    [Token(Token = "0x6008062")]
    [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
    public string GetRootBonePath()
    {
        // Reimplemented token=0x06008062 nativeRVA=0x72C150.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._rootBonePath;
    }

    [Token(Token = "0x6008063")]
    [Address(RVA = "0x232CD70", Offset = "0x232B770", VA = "0x18232CD70", Slot = "5")]
    public override void Unskin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008063 token=0x6008063 RVA=0x232CD70");
    }

    [Token(Token = "0x6008064")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public Skin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008064 token=0x6008064 RVA=0x6C3700");
    }
}
