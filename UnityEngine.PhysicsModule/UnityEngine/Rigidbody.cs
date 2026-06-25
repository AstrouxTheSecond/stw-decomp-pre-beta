using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	[RequireComponent(typeof(Transform))]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x104E0", Offset = "0xF8E0")]
	public class Rigidbody : Component
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000008 RID: 8 RVA: 0x0000209C File Offset: 0x0000029C
		// (set) Token: 0x06000009 RID: 9 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000008")]
		public Vector3 velocity
		{
			[Token(Token = "0x6000008")]
			[Address(RVA = "0x1065690", Offset = "0x1064A90", VA = "0x11065690")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000009")]
			[Address(RVA = "0x1065930", Offset = "0x1064D30", VA = "0x11065930")]
			set
			{
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000020B4 File Offset: 0x000002B4
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000009")]
		public Vector3 angularVelocity
		{
			[Token(Token = "0x600000A")]
			[Address(RVA = "0x10654B0", Offset = "0x10648B0", VA = "0x110654B0")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x600000B")]
			[Address(RVA = "0x1065740", Offset = "0x1064B40", VA = "0x11065740")]
			set
			{
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000020CC File Offset: 0x000002CC
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x1700000A")]
		public float drag
		{
			[Token(Token = "0x600000C")]
			[Address(RVA = "0x10654F0", Offset = "0x10648F0", VA = "0x110654F0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600000D")]
			[Address(RVA = "0x1065770", Offset = "0x1064B70", VA = "0x11065770")]
			set
			{
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000020E4 File Offset: 0x000002E4
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x1700000B")]
		public float angularDrag
		{
			[Token(Token = "0x600000E")]
			[Address(RVA = "0x1065450", Offset = "0x1064850", VA = "0x11065450")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600000F")]
			[Address(RVA = "0x10656D0", Offset = "0x1064AD0", VA = "0x110656D0")]
			set
			{
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000020FC File Offset: 0x000002FC
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x1700000C")]
		public bool useGravity
		{
			[Token(Token = "0x6000010")]
			[Address(RVA = "0x1065630", Offset = "0x1064A30", VA = "0x11065630")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000011")]
			[Address(RVA = "0x10658D0", Offset = "0x1064CD0", VA = "0x110658D0")]
			set
			{
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002114 File Offset: 0x00000314
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x1700000D")]
		public bool isKinematic
		{
			[Token(Token = "0x6000012")]
			[Address(RVA = "0x1065520", Offset = "0x1064920", VA = "0x11065520")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000013")]
			[Address(RVA = "0x10657E0", Offset = "0x1064BE0", VA = "0x110657E0")]
			set
			{
			}
		}

		// Token: 0x1700000E RID: 14
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x1700000E")]
		public bool freezeRotation
		{
			[Token(Token = "0x6000014")]
			[Address(RVA = "0x10657B0", Offset = "0x1064BB0", VA = "0x110657B0")]
			set
			{
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000212C File Offset: 0x0000032C
		// (set) Token: 0x06000016 RID: 22 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x1700000F")]
		public Vector3 position
		{
			[Token(Token = "0x6000015")]
			[Address(RVA = "0x1065580", Offset = "0x1064980", VA = "0x11065580")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000016")]
			[Address(RVA = "0x1065840", Offset = "0x1064C40", VA = "0x11065840")]
			set
			{
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002144 File Offset: 0x00000344
		// (set) Token: 0x06000018 RID: 24 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000010")]
		public Quaternion rotation
		{
			[Token(Token = "0x6000017")]
			[Address(RVA = "0x10655F0", Offset = "0x10649F0", VA = "0x110655F0")]
			get
			{
				return default(Quaternion);
			}
			[Token(Token = "0x6000018")]
			[Address(RVA = "0x10658A0", Offset = "0x1064CA0", VA = "0x110658A0")]
			set
			{
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x10653C0", Offset = "0x10647C0", VA = "0x110653C0")]
		public void MovePosition(Vector3 position)
		{
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x1065420", Offset = "0x1064820", VA = "0x11065420")]
		public void MoveRotation(Quaternion rot)
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600001B")]
		[Address(RVA = "0xA24160", Offset = "0xA23560", VA = "0x10A24160")]
		public Rigidbody()
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x1065660", Offset = "0x1064A60", VA = "0x11065660")]
		private void get_velocity_Injected(out Vector3 ret)
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x1065900", Offset = "0x1064D00", VA = "0x11065900")]
		private void set_velocity_Injected(ref Vector3 value)
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x1065480", Offset = "0x1064880", VA = "0x11065480")]
		private void get_angularVelocity_Injected(out Vector3 ret)
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x1065710", Offset = "0x1064B10", VA = "0x11065710")]
		private void set_angularVelocity_Injected(ref Vector3 value)
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x1065550", Offset = "0x1064950", VA = "0x11065550")]
		private void get_position_Injected(out Vector3 ret)
		{
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x1065810", Offset = "0x1064C10", VA = "0x11065810")]
		private void set_position_Injected(ref Vector3 value)
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x10655C0", Offset = "0x10649C0", VA = "0x110655C0")]
		private void get_rotation_Injected(out Quaternion ret)
		{
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x1065870", Offset = "0x1064C70", VA = "0x11065870")]
		private void set_rotation_Injected(ref Quaternion value)
		{
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x1065390", Offset = "0x1064790", VA = "0x11065390")]
		private void MovePosition_Injected(ref Vector3 position)
		{
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x10653F0", Offset = "0x10647F0", VA = "0x110653F0")]
		private void MoveRotation_Injected(ref Quaternion rot)
		{
		}
	}
}
