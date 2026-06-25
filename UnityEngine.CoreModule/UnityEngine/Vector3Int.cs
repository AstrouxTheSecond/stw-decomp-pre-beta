using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000090 RID: 144
	[Token(Token = "0x2000090")]
	[UsedByNativeCode]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0xCC00", Offset = "0xC000")]
	public struct Vector3Int : IEquatable<Vector3Int>
	{
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x00004BF0 File Offset: 0x00002DF0
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000109")]
		public int x
		{
			[Token(Token = "0x6000468")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000469")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			set
			{
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x00004C08 File Offset: 0x00002E08
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700010A")]
		public int y
		{
			[Token(Token = "0x600046A")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600046B")]
			[Address(RVA = "0x31E5F0", Offset = "0x31D9F0", VA = "0x1031E5F0")]
			set
			{
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x00004C20 File Offset: 0x00002E20
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700010B")]
		public int z
		{
			[Token(Token = "0x600046C")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600046D")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600046E")]
		[Address(RVA = "0x1ECBE0", Offset = "0x1EBFE0", VA = "0x101ECBE0")]
		public Vector3Int(int x, int y, int z)
		{
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00004C38 File Offset: 0x00002E38
		[Token(Token = "0x600046F")]
		[Address(RVA = "0xCAC490", Offset = "0xCAB890", VA = "0x10CAC490")]
		public static implicit operator Vector3(Vector3Int v)
		{
			return default(Vector3);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00004C50 File Offset: 0x00002E50
		[Token(Token = "0x6000470")]
		[Address(RVA = "0xCAC430", Offset = "0xCAB830", VA = "0x10CAC430")]
		public static Vector3Int operator +(Vector3Int a, Vector3Int b)
		{
			return default(Vector3Int);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00004C68 File Offset: 0x00002E68
		[Token(Token = "0x6000471")]
		[Address(RVA = "0xCAC550", Offset = "0xCAB950", VA = "0x10CAC550")]
		public static Vector3Int operator -(Vector3Int a, Vector3Int b)
		{
			return default(Vector3Int);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00004C80 File Offset: 0x00002E80
		[Token(Token = "0x6000472")]
		[Address(RVA = "0xCAC520", Offset = "0xCAB920", VA = "0x10CAC520")]
		public static Vector3Int operator *(Vector3Int a, int b)
		{
			return default(Vector3Int);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00004C98 File Offset: 0x00002E98
		[Token(Token = "0x6000473")]
		[Address(RVA = "0xCAC460", Offset = "0xCAB860", VA = "0x10CAC460")]
		public static bool operator ==(Vector3Int lhs, Vector3Int rhs)
		{
			return default(bool);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00004CB0 File Offset: 0x00002EB0
		[Token(Token = "0x6000474")]
		[Address(RVA = "0xCAC4C0", Offset = "0xCAB8C0", VA = "0x10CAC4C0")]
		public static bool operator !=(Vector3Int lhs, Vector3Int rhs)
		{
			return default(bool);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00004CC8 File Offset: 0x00002EC8
		[Token(Token = "0x6000475")]
		[Address(RVA = "0xCABEC0", Offset = "0xCAB2C0", VA = "0x10CABEC0", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00004CE0 File Offset: 0x00002EE0
		[Token(Token = "0x6000476")]
		[Address(RVA = "0xCABF40", Offset = "0xCAB340", VA = "0x10CABF40", Slot = "4")]
		public bool Equals(Vector3Int other)
		{
			return default(bool);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00004CF8 File Offset: 0x00002EF8
		[Token(Token = "0x6000477")]
		[Address(RVA = "0xCABFC0", Offset = "0xCAB3C0", VA = "0x10CABFC0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000478")]
		[Address(RVA = "0xCAC020", Offset = "0xCAB420", VA = "0x10CAC020", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000479")]
		[Address(RVA = "0xCAC190", Offset = "0xCAB590", VA = "0x10CAC190")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00004D10 File Offset: 0x00002F10
		[Token(Token = "0x1700010C")]
		public static Vector3Int zero
		{
			[Token(Token = "0x600047A")]
			[Address(RVA = "0xCAC3C0", Offset = "0xCAB7C0", VA = "0x10CAC3C0")]
			get
			{
				return default(Vector3Int);
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600047B")]
		[Address(RVA = "0xCAC2F0", Offset = "0xCAB6F0", VA = "0x10CAC2F0")]
		static Vector3Int()
		{
		}

		// Token: 0x0400033D RID: 829
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400033D")]
		private int m_X;

		// Token: 0x0400033E RID: 830
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400033E")]
		private int m_Y;

		// Token: 0x0400033F RID: 831
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400033F")]
		private int m_Z;

		// Token: 0x04000340 RID: 832
		[Token(Token = "0x4000340")]
		private static readonly Vector3Int s_Zero;

		// Token: 0x04000341 RID: 833
		[Token(Token = "0x4000341")]
		private static readonly Vector3Int s_One;

		// Token: 0x04000342 RID: 834
		[Token(Token = "0x4000342")]
		private static readonly Vector3Int s_Up;

		// Token: 0x04000343 RID: 835
		[Token(Token = "0x4000343")]
		private static readonly Vector3Int s_Down;

		// Token: 0x04000344 RID: 836
		[Token(Token = "0x4000344")]
		private static readonly Vector3Int s_Left;

		// Token: 0x04000345 RID: 837
		[Token(Token = "0x4000345")]
		private static readonly Vector3Int s_Right;
	}
}
