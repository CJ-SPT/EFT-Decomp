// REIMPLEMENTED GAME SOURCE. Native-backed setup constructor with retained reviewed leaf.
// Evidence: evidence/renderstack-lifecycle-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003C7")]
public abstract class RenderStackSetup : MonoBehaviour
{
    [Token(Token = "0x40018D7")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Profile _profile;

    [Token(Token = "0x17000937")]
    public Profile Profile
    {
        [Token(Token = "0x6001971")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06001971 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._profile;
        }
    }

    [Token(Token = "0x6001972")]
    public abstract void Initialize();

    [Token(Token = "0x6001973")]
    public abstract void Deinitialize();

    [Token(Token = "0x6001974")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected RenderStackSetup()
    {
        // Reimplemented token=0x06001974; native variants in evidence/renderstack-lifecycle-native.json.
        // Evidence: evidence/renderstack-lifecycle-recovery.json.
    }
}
