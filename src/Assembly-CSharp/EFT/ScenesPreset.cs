// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT;

[Token(Token = "0x2001D3F")]
public class ScenesPreset : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2001D40")]
    public class Guid : ISceneResource
    {
        [Token(Token = "0x400ABA1")]
        [FieldOffset(Offset = "0x10")]
        public string guid;

        [Token(Token = "0x400ABA2")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private bool _onlyOffline;

        [Token(Token = "0x17001CC1")]
        public bool onlyOffline
        {
            [Token(Token = "0x600C07C")]
            [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "4")]
            get
            {
                // Reimplemented token=0x0600C07C nativeRVA=0x8BBC40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._onlyOffline;
            }
            [Token(Token = "0x600C07D")]
            [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
            set
            {
                // Reimplemented token=0x0600C07D nativeRVA=0x9624D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this._onlyOffline = value;
            }
        }

        [Token(Token = "0x600C07E")]
        [Address(RVA = "0x9624E0", Offset = "0x960EE0", VA = "0x1809624E0")]
        public Guid(string guid, bool onlyOffline)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C07E token=0x600C07E RVA=0x9624E0");
        }
    }

    [Serializable]
    [Token(Token = "0x2001D41")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400ABA3")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400ABA4")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ScenesPreset, int> _003C_003E9__16_0;

        [Token(Token = "0x600C07F")]
        [Address(RVA = "0x962540", Offset = "0x960F40", VA = "0x180962540")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C07F token=0x600C07F RVA=0x962540");
        }

        [Token(Token = "0x600C080")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C080 token=0x600C080 RVA=0x6C2000");
        }

        [Token(Token = "0x600C081")]
        [Address(RVA = "0x9625E0", Offset = "0x960FE0", VA = "0x1809625E0")]
        internal int _003CGetTotalSceneCount_003Eb__16_0(ScenesPreset x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C081 token=0x600C081 RVA=0x9625E0");
        }
    }

    [Token(Token = "0x400AB9A")]
    [FieldOffset(Offset = "0x18")]
    public Guid ActiveSceneGuid;

    [Token(Token = "0x400AB9B")]
    [FieldOffset(Offset = "0x20")]
    public string ServerName;

    [Token(Token = "0x400AB9C")]
    [FieldOffset(Offset = "0x28")]
    public List<Guid> ScenesGuids;

    [Token(Token = "0x400AB9D")]
    [FieldOffset(Offset = "0x30")]
    private bool _disableServerScenes;

    [Token(Token = "0x400AB9E")]
    [FieldOffset(Offset = "0x38")]
    public ScenesPreset[] ChildPresets;

    [Token(Token = "0x400AB9F")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [FormerlySerializedAs("ActiveSceneName")]
    private string _activeSceneName;

    [Token(Token = "0x400ABA0")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [FormerlySerializedAs("ScenesResourceKeys")]
    private List<SceneResourceKey> _scenesResourceKeys;

    [Token(Token = "0x17001CBE")]
    public string ActiveSceneName
    {
        [Token(Token = "0x600C075")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x0600C075 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._activeSceneName;
        }
    }

    [Token(Token = "0x17001CBF")]
    public string PresetName
    {
        [Token(Token = "0x600C076")]
        [Address(RVA = "0x962010", Offset = "0x960A10", VA = "0x180962010")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C076 token=0x600C076 RVA=0x962010"); }
    }

    [Token(Token = "0x17001CC0")]
    public SceneResourceKey[] ScenesResourceKeys
    {
        [Token(Token = "0x600C077")]
        [Address(RVA = "0x962080", Offset = "0x960A80", VA = "0x180962080")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C077 token=0x600C077 RVA=0x962080"); }
    }

    [Token(Token = "0x600C078")]
    [Address(RVA = "0x9621B0", Offset = "0x960BB0", VA = "0x1809621B0")]
    public void DisableServerScenes(bool val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C078 token=0x600C078 RVA=0x9621B0");
    }

    [Token(Token = "0x600C079")]
    [Address(RVA = "0x962220", Offset = "0x960C20", VA = "0x180962220")]
    private bool ShouldLoadScene(ISceneResource scene)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C079 token=0x600C079 RVA=0x962220");
    }

    [Token(Token = "0x600C07A")]
    [Address(RVA = "0x962290", Offset = "0x960C90", VA = "0x180962290")]
    public int GetTotalSceneCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C07A token=0x600C07A RVA=0x962290");
    }

    [Token(Token = "0x600C07B")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public ScenesPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C07B token=0x600C07B RVA=0x9624C0");
    }
}
