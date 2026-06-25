using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200008E RID: 142
	[Token(Token = "0x200008E")]
	[RequiredByNativeCode]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0xCA40", Offset = "0xBE40")]
	[Attribute(Name = "NativeClassAttribute", RVA = "0xCA40", Offset = "0xBE40")]
	public struct Vector2 : IEquatable<Vector2>
	{
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x000047E8 File Offset: 0x000029E8
		// (set) Token: 0x06000433 RID: 1075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F9")]
		public float Item
		{
			[Token(Token = "0x6000432")]
			[Address(RVA = "0xCAB8B0", Offset = "0xCAACB0", VA = "0x10CAB8B0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000433")]
			[Address(RVA = "0xCABE40", Offset = "0xCAB240", VA = "0x10CABE40")]
			set
			{
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000434")]
		[Address(RVA = "0xA2DB50", Offset = "0xA2CF50", VA = "0x10A2DB50")]
		public Vector2(float x, float y)
		{
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00004800 File Offset: 0x00002A00
		[Token(Token = "0x6000435")]
		[Address(RVA = "0xCAB380", Offset = "0xCAA780", VA = "0x10CAB380")]
		public static Vector2 Lerp(Vector2 a, Vector2 b, float t)
		{
			return default(Vector2);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00004818 File Offset: 0x00002A18
		[Token(Token = "0x6000436")]
		[Address(RVA = "0xCAB540", Offset = "0xCAA940", VA = "0x10CAB540")]
		public static Vector2 Scale(Vector2 a, Vector2 b)
		{
			return default(Vector2);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000437")]
		[Address(RVA = "0xCAB410", Offset = "0xCAA810", VA = "0x10CAB410")]
		public void Normalize()
		{
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x00004830 File Offset: 0x00002A30
		[Token(Token = "0x170000FA")]
		public Vector2 normalized
		{
			[Token(Token = "0x6000438")]
			[Address(RVA = "0xCAB9E0", Offset = "0xCAADE0", VA = "0x10CAB9E0")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000439")]
		[Address(RVA = "0xCAB6D0", Offset = "0xCAAAD0", VA = "0x10CAB6D0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600043A")]
		[Address(RVA = "0xCAB570", Offset = "0xCAA970", VA = "0x10CAB570")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00004848 File Offset: 0x00002A48
		[Token(Token = "0x600043B")]
		[Address(RVA = "0xCAB350", Offset = "0xCAA750", VA = "0x10CAB350", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00004860 File Offset: 0x00002A60
		[Token(Token = "0x600043C")]
		[Address(RVA = "0xCAB2A0", Offset = "0xCAA6A0", VA = "0x10CAB2A0", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00004878 File Offset: 0x00002A78
		[Token(Token = "0x600043D")]
		[Address(RVA = "0xCAB320", Offset = "0xCAA720", VA = "0x10CAB320", Slot = "4")]
		public bool Equals(Vector2 other)
		{
			return default(bool);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00004890 File Offset: 0x00002A90
		[Token(Token = "0x600043E")]
		[Address(RVA = "0xCAB270", Offset = "0xCAA670", VA = "0x10CAB270")]
		public static float Dot(Vector2 lhs, Vector2 rhs)
		{
			return 0f;
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x000048A8 File Offset: 0x00002AA8
		[Token(Token = "0x170000FB")]
		public float magnitude
		{
			[Token(Token = "0x600043F")]
			[Address(RVA = "0xCAB930", Offset = "0xCAAD30", VA = "0x10CAB930")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x000048C0 File Offset: 0x00002AC0
		[Token(Token = "0x170000FC")]
		public float sqrMagnitude
		{
			[Token(Token = "0x6000440")]
			[Address(RVA = "0xCABB00", Offset = "0xCAAF00", VA = "0x10CABB00")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000048D8 File Offset: 0x00002AD8
		[Token(Token = "0x6000441")]
		[Address(RVA = "0xCAB1B0", Offset = "0xCAA5B0", VA = "0x10CAB1B0")]
		public static float Distance(Vector2 a, Vector2 b)
		{
			return 0f;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x000048F0 File Offset: 0x00002AF0
		[Token(Token = "0x6000442")]
		[Address(RVA = "0xCABC10", Offset = "0xCAB010", VA = "0x10CABC10")]
		public static Vector2 operator +(Vector2 a, Vector2 b)
		{
			return default(Vector2);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00004908 File Offset: 0x00002B08
		[Token(Token = "0x6000443")]
		[Address(RVA = "0xCABE10", Offset = "0xCAB210", VA = "0x10CABE10")]
		public static Vector2 operator -(Vector2 a, Vector2 b)
		{
			return default(Vector2);
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00004920 File Offset: 0x00002B20
		[Token(Token = "0x6000444")]
		[Address(RVA = "0xCAB540", Offset = "0xCAA940", VA = "0x10CAB540")]
		public static Vector2 operator *(Vector2 a, Vector2 b)
		{
			return default(Vector2);
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00004938 File Offset: 0x00002B38
		[Token(Token = "0x6000445")]
		[Address(RVA = "0xCABC70", Offset = "0xCAB070", VA = "0x10CABC70")]
		public static Vector2 operator /(Vector2 a, Vector2 b)
		{
			return default(Vector2);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00004950 File Offset: 0x00002B50
		[Token(Token = "0x6000446")]
		[Address(RVA = "0xCABDE0", Offset = "0xCAB1E0", VA = "0x10CABDE0")]
		public static Vector2 operator *(Vector2 a, float d)
		{
			return default(Vector2);
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00004968 File Offset: 0x00002B68
		[Token(Token = "0x6000447")]
		[Address(RVA = "0xCABDB0", Offset = "0xCAB1B0", VA = "0x10CABDB0")]
		public static Vector2 operator *(float d, Vector2 a)
		{
			return default(Vector2);
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00004980 File Offset: 0x00002B80
		[Token(Token = "0x6000448")]
		[Address(RVA = "0xCABC40", Offset = "0xCAB040", VA = "0x10CABC40")]
		public static Vector2 operator /(Vector2 a, float d)
		{
			return default(Vector2);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00004998 File Offset: 0x00002B98
		[Token(Token = "0x6000449")]
		[Address(RVA = "0xCABCA0", Offset = "0xCAB0A0", VA = "0x10CABCA0")]
		public static bool operator ==(Vector2 lhs, Vector2 rhs)
		{
			return default(bool);
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x000049B0 File Offset: 0x00002BB0
		[Token(Token = "0x600044A")]
		[Address(RVA = "0xCABD40", Offset = "0xCAB140", VA = "0x10CABD40")]
		public static bool operator !=(Vector2 lhs, Vector2 rhs)
		{
			return default(bool);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x000049C8 File Offset: 0x00002BC8
		[Token(Token = "0x600044B")]
		[Address(RVA = "0xCABD10", Offset = "0xCAB110", VA = "0x10CABD10")]
		public static implicit operator Vector2(Vector3 v)
		{
			return default(Vector2);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x000049E0 File Offset: 0x00002BE0
		[Token(Token = "0x600044C")]
		[Address(RVA = "0xCABCE0", Offset = "0xCAB0E0", VA = "0x10CABCE0")]
		public static implicit operator Vector3(Vector2 v)
		{
			return default(Vector3);
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x000049F8 File Offset: 0x00002BF8
		[Token(Token = "0x170000FD")]
		public static Vector2 zero
		{
			[Token(Token = "0x600044D")]
			[Address(RVA = "0xCABBA0", Offset = "0xCAAFA0", VA = "0x10CABBA0")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x00004A10 File Offset: 0x00002C10
		[Token(Token = "0x170000FE")]
		public static Vector2 one
		{
			[Token(Token = "0x600044E")]
			[Address(RVA = "0xCABA20", Offset = "0xCAAE20", VA = "0x10CABA20")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00004A28 File Offset: 0x00002C28
		[Token(Token = "0x170000FF")]
		public static Vector2 up
		{
			[Token(Token = "0x600044F")]
			[Address(RVA = "0xCABB30", Offset = "0xCAAF30", VA = "0x10CABB30")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x00004A40 File Offset: 0x00002C40
		[Token(Token = "0x17000100")]
		public static Vector2 right
		{
			[Token(Token = "0x6000450")]
			[Address(RVA = "0xCABA90", Offset = "0xCAAE90", VA = "0x10CABA90")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000451")]
		[Address(RVA = "0xCAB7E0", Offset = "0xCAABE0", VA = "0x10CAB7E0")]
		static Vector2()
		{
		}

		// Token: 0x04000329 RID: 809
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000329")]
		public float x;

		// Token: 0x0400032A RID: 810
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400032A")]
		public float y;

		// Token: 0x0400032B RID: 811
		[Token(Token = "0x400032B")]
		private static readonly Vector2 zeroVector;

		// Token: 0x0400032C RID: 812
		[Token(Token = "0x400032C")]
		private static readonly Vector2 oneVector;

		// Token: 0x0400032D RID: 813
		[Token(Token = "0x400032D")]
		private static readonly Vector2 upVector;

		// Token: 0x0400032E RID: 814
		[Token(Token = "0x400032E")]
		private static readonly Vector2 downVector;

		// Token: 0x0400032F RID: 815
		[Token(Token = "0x400032F")]
		private static readonly Vector2 leftVector;

		// Token: 0x04000330 RID: 816
		[Token(Token = "0x4000330")]
		private static readonly Vector2 rightVector;

		// Token: 0x04000331 RID: 817
		[Token(Token = "0x4000331")]
		private static readonly Vector2 positiveInfinityVector;

		// Token: 0x04000332 RID: 818
		[Token(Token = "0x4000332")]
		private static readonly Vector2 negativeInfinityVector;

		// Token: 0x04000333 RID: 819
		[Token(Token = "0x4000333")]
		public const float kEpsilon = 1E-05f;

		// Token: 0x04000334 RID: 820
		[Token(Token = "0x4000334")]
		public const float kEpsilonNormalSqrt = 1E-15f;
	}
}
