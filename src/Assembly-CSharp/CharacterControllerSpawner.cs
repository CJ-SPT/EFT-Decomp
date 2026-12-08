// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000947")]
public class CharacterControllerSpawner : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000948")]
	public class Mode
	{
		[Token(Token = "0x40036B5")]
		[FieldOffset(Offset = "0x10")]
		public ControllerType Type;

		[Token(Token = "0x40036B6")]
		[FieldOffset(Offset = "0x14")]
		public bool WithRigidbody;

		[Token(Token = "0x40036B7")]
		[FieldOffset(Offset = "0x15")]
		public bool WithMovementValidation;

		[Token(Token = "0x40036B8")]
		[FieldOffset(Offset = "0x16")]
		public bool WithTriggerCollider;

		[Token(Token = "0x40036B9")]
		[FieldOffset(Offset = "0x17")]
		public bool WithKinematicOption;

		[Token(Token = "0x6004367")]
		[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
		public Mode()
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004367 token=0x6004367 RVA=0x6C2000");
		}
	}

	[Token(Token = "0x2000949")]
	public enum ControllerType
	{
		[Token(Token = "0x40036BB")]
		Unity,
		[Token(Token = "0x40036BC")]
		Impostor,
		[Token(Token = "0x40036BD")]
		Simple,
		[Token(Token = "0x40036BE")]
		SteeringImpostor,
		[Token(Token = "0x40036BF")]
		BotAISteeringImpostorWithDoors
	}

	[Serializable]
	[Token(Token = "0x200094A")]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		[Token(Token = "0x40036C0")]
		[FieldOffset(Offset = "0x0")]
		public static readonly _003C_003Ec _003C_003E9;

		[Token(Token = "0x40036C1")]
		[FieldOffset(Offset = "0x8")]
		public static Func<Collider, int> _003C_003E9__48_0;

		[Token(Token = "0x6004368")]
		[Address(RVA = "0x1D719B0", Offset = "0x1D703B0", VA = "0x181D719B0")]
		static _003C_003Ec()
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004368 token=0x6004368 RVA=0x1D719B0");
		}

		[Token(Token = "0x6004369")]
		[Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
		public _003C_003Ec()
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004369 token=0x6004369 RVA=0x6C2000");
		}

		[Token(Token = "0x600436A")]
		[Address(RVA = "0x1D71A50", Offset = "0x1D70450", VA = "0x181D71A50")]
		internal int _003CSpawn_003Eb__48_0(Collider x)
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600436A token=0x600436A RVA=0x1D71A50");
		}
	}

	[Token(Token = "0x40036A6")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private float _slopeLimit;

	[Token(Token = "0x40036A7")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	private float _stepOffset;

	[Token(Token = "0x40036A8")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private float _skinWidth;

	[Token(Token = "0x40036A9")]
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	private float _minMoveDistance;

	[Token(Token = "0x40036AA")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Vector3 _center;

	[Token(Token = "0x40036AB")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float _radius;

	[Token(Token = "0x40036AC")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float _height;

	[Token(Token = "0x40036AD")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	[Range(-5f, 5f)]
	private float _tilt;

	[Token(Token = "0x40036AE")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Range(-1f, 1f)]
	private float _step;

	[Token(Token = "0x40036AF")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private PlayerSpiritBones.PoseType _pose;

	[Token(Token = "0x40036B0")]
	[FieldOffset(Offset = "0x50")]
	private CharacterController _characterController;

	[Token(Token = "0x40036B1")]
	[FieldOffset(Offset = "0x58")]
	private CapsuleCollider _capsuleCollider;

	[Token(Token = "0x40036B2")]
	[FieldOffset(Offset = "0x60")]
	private Rigidbody _rigidbody;

	[Token(Token = "0x40036B3")]
	[FieldOffset(Offset = "0x68")]
	private TriggerColliderSearcher _triggerColliderSearcher;

	[Token(Token = "0x40036B4")]
	[FieldOffset(Offset = "0x70")]
	private Mode _settings;

	[Token(Token = "0x17000AB0")]
	public float slopeLimit
	{
		[Token(Token = "0x600434F")]
		[Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600434F token=0x600434F RVA=0x7D5CA0");
		}
	}

	[Token(Token = "0x17000AB1")]
	public float stepOffset
	{
		[Token(Token = "0x6004350")]
		[Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004350 token=0x6004350 RVA=0x8CD1E0");
		}
	}

	[Token(Token = "0x17000AB2")]
	public float skinWidth
	{
		[Token(Token = "0x6004351")]
		[Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004351 token=0x6004351 RVA=0x8BCB50");
		}
	}

	[Token(Token = "0x17000AB3")]
	public Vector3 center
	{
		[Token(Token = "0x6004352")]
		[Address(RVA = "0x1ABE4C0", Offset = "0x1ABCEC0", VA = "0x181ABE4C0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004352 token=0x6004352 RVA=0x1ABE4C0");
		}
		[Token(Token = "0x6004353")]
		[Address(RVA = "0x1ABE4E0", Offset = "0x1ABCEE0", VA = "0x181ABE4E0")]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004353 token=0x6004353 RVA=0x1ABE4E0");
		}
	}

	[Token(Token = "0x17000AB4")]
	public float radius
	{
		[Token(Token = "0x6004354")]
		[Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004354 token=0x6004354 RVA=0x715F20");
		}
	}

	[Token(Token = "0x17000AB5")]
	public float height
	{
		[Token(Token = "0x6004355")]
		[Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004355 token=0x6004355 RVA=0x715F40");
		}
		[Token(Token = "0x6004356")]
		[Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50")]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004356 token=0x6004356 RVA=0x715F50");
		}
	}

	[Token(Token = "0x17000AB6")]
	public float tilt
	{
		[Token(Token = "0x6004357")]
		[Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004357 token=0x6004357 RVA=0xE16DA0");
		}
		[Token(Token = "0x6004358")]
		[Address(RVA = "0xE16DB0", Offset = "0xE157B0", VA = "0x180E16DB0")]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004358 token=0x6004358 RVA=0xE16DB0");
		}
	}

	[Token(Token = "0x17000AB7")]
	public float step
	{
		[Token(Token = "0x6004359")]
		[Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004359 token=0x6004359 RVA=0xCCD1F0");
		}
		[Token(Token = "0x600435A")]
		[Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0")]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600435A token=0x600435A RVA=0xE16DC0");
		}
	}

	[Token(Token = "0x17000AB8")]
	public PlayerSpiritBones.PoseType pose
	{
		[Token(Token = "0x600435B")]
		[Address(RVA = "0xBE6A60", Offset = "0xBE5460", VA = "0x180BE6A60")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600435B token=0x600435B RVA=0xBE6A60");
		}
		[Token(Token = "0x600435C")]
		[Address(RVA = "0xCA9AB0", Offset = "0xCA84B0", VA = "0x180CA9AB0")]
		set
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600435C token=0x600435C RVA=0xCA9AB0");
		}
	}

	[Token(Token = "0x17000AB9")]
	public CharacterController CharacterController
	{
		[Token(Token = "0x600435D")]
		[Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600435D token=0x600435D RVA=0x7226E0");
		}
	}

	[Token(Token = "0x17000ABA")]
	public CapsuleCollider CapsuleCollider
	{
		[Token(Token = "0x600435E")]
		[Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600435E token=0x600435E RVA=0x722750");
		}
	}

	[Token(Token = "0x17000ABB")]
	public Rigidbody Rigidbody
	{
		[Token(Token = "0x600435F")]
		[Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600435F token=0x600435F RVA=0x7227C0");
		}
	}

	[Token(Token = "0x17000ABC")]
	public TriggerColliderSearcher TriggerColliderSearcher
	{
		[Token(Token = "0x6004360")]
		[Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
		get
		{
			throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004360 token=0x6004360 RVA=0x722830");
		}
	}

	[Token(Token = "0x6004361")]
	[Address(RVA = "0x1D707E0", Offset = "0x1D6F1E0", VA = "0x181D707E0")]
	public ICharacterController Spawn(Mode settings, IPlayer player, GameObject gameObject, bool isSpirit, bool isThirdPerson)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004361 token=0x6004361 RVA=0x1D707E0");
	}

	[Token(Token = "0x6004362")]
	[Address(RVA = "0x1D71300", Offset = "0x1D6FD00", VA = "0x181D71300")]
	public ICharacterController ReplaceSpawn(Mode settings, Player player, GameObject gameObject, bool isSpirit, bool isThirdPerson)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004362 token=0x6004362 RVA=0x1D71300");
	}

	[Token(Token = "0x6004363")]
	[Address(RVA = "0x1D71480", Offset = "0x1D6FE80", VA = "0x181D71480")]
	private void CreateTriggerColliderSearcher(Collider collider, bool thirdPerson)
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004363 token=0x6004363 RVA=0x1D71480");
	}

	[Token(Token = "0x6004364")]
	[Address(RVA = "0x1D71580", Offset = "0x1D6FF80", VA = "0x181D71580")]
	private void CreateCapsuleCollider()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004364 token=0x6004364 RVA=0x1D71580");
	}

	[Token(Token = "0x6004365")]
	[Address(RVA = "0x1D717B0", Offset = "0x1D701B0", VA = "0x181D717B0")]
	public void CreateRigidbody()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004365 token=0x6004365 RVA=0x1D717B0");
	}

	[Token(Token = "0x6004366")]
	[Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
	public CharacterControllerSpawner()
	{
		throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004366 token=0x6004366 RVA=0x6C3700");
	}
}
