using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200008F RID: 143
	[Token(Token = "0x200008F")]
	[UsedByNativeCode]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7320", Offset = "0x6720")]
	public struct Vector2Int : IEquatable<Vector2Int>
	{
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x00004A58 File Offset: 0x00002C58
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000101")]
		public int x
		{
			[Token(Token = "0x6000452")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000453")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			set
			{
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x00004A70 File Offset: 0x00002C70
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000102")]
		public int y
		{
			[Token(Token = "0x6000454")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000455")]
			[Address(RVA = "0x31E5F0", Offset = "0x31D9F0", VA = "0x1031E5F0")]
			set
			{
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000456")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		public Vector2Int(int x, int y)
		{
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x00004A88 File Offset: 0x00002C88
		[Token(Token = "0x17000103")]
		public int sqrMagnitude
		{
			[Token(Token = "0x6000457")]
			[Address(RVA = "0xCAB000", Offset = "0xCAA400", VA = "0x10CAB000")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00004AA0 File Offset: 0x00002CA0
		[Token(Token = "0x6000458")]
		[Address(RVA = "0xCAB100", Offset = "0xCAA500", VA = "0x10CAB100")]
		public static implicit operator Vector2(Vector2Int v)
		{
			return default(Vector2);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00004AB8 File Offset: 0x00002CB8
		[Token(Token = "0x6000459")]
		[Address(RVA = "0xCAACE0", Offset = "0xCAA0E0", VA = "0x10CAACE0")]
		public static Vector2Int RoundToInt(Vector2 v)
		{
			return default(Vector2Int);
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00004AD0 File Offset: 0x00002CD0
		[Token(Token = "0x600045A")]
		[Address(RVA = "0xCAB0C0", Offset = "0xCAA4C0", VA = "0x10CAB0C0")]
		public static Vector2Int operator +(Vector2Int a, Vector2Int b)
		{
			return default(Vector2Int);
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00004AE8 File Offset: 0x00002CE8
		[Token(Token = "0x600045B")]
		[Address(RVA = "0xCAB190", Offset = "0xCAA590", VA = "0x10CAB190")]
		public static Vector2Int operator -(Vector2Int a, Vector2Int b)
		{
			return default(Vector2Int);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00004B00 File Offset: 0x00002D00
		[Token(Token = "0x600045C")]
		[Address(RVA = "0xCAB0E0", Offset = "0xCAA4E0", VA = "0x10CAB0E0")]
		public static bool operator ==(Vector2Int lhs, Vector2Int rhs)
		{
			return default(bool);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00004B18 File Offset: 0x00002D18
		[Token(Token = "0x600045D")]
		[Address(RVA = "0xCAB130", Offset = "0xCAA530", VA = "0x10CAB130")]
		public static bool operator !=(Vector2Int lhs, Vector2Int rhs)
		{
			return default(bool);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00004B30 File Offset: 0x00002D30
		[Token(Token = "0x600045E")]
		[Address(RVA = "0xCAAC00", Offset = "0xCAA000", VA = "0x10CAAC00", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00004B48 File Offset: 0x00002D48
		[Token(Token = "0x600045F")]
		[Address(RVA = "0xCAABC0", Offset = "0xCA9FC0", VA = "0x10CAABC0", Slot = "4")]
		public bool Equals(Vector2Int other)
		{
			return default(bool);
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00004B60 File Offset: 0x00002D60
		[Token(Token = "0x6000460")]
		[Address(RVA = "0xCAACA0", Offset = "0xCAA0A0", VA = "0x10CAACA0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000461")]
		[Address(RVA = "0xCAAD60", Offset = "0xCAA160", VA = "0x10CAAD60", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x00004B78 File Offset: 0x00002D78
		[Token(Token = "0x17000104")]
		public static Vector2Int zero
		{
			[Token(Token = "0x6000462")]
			[Address(RVA = "0xCAB070", Offset = "0xCAA470", VA = "0x10CAB070")]
			get
			{
				return default(Vector2Int);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x00004B90 File Offset: 0x00002D90
		[Token(Token = "0x17000105")]
		public static Vector2Int up
		{
			[Token(Token = "0x6000463")]
			[Address(RVA = "0xCAB020", Offset = "0xCAA420", VA = "0x10CAB020")]
			get
			{
				return default(Vector2Int);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x00004BA8 File Offset: 0x00002DA8
		[Token(Token = "0x17000106")]
		public static Vector2Int down
		{
			[Token(Token = "0x6000464")]
			[Address(RVA = "0xCAAF10", Offset = "0xCAA310", VA = "0x10CAAF10")]
			get
			{
				return default(Vector2Int);
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x00004BC0 File Offset: 0x00002DC0
		[Token(Token = "0x17000107")]
		public static Vector2Int left
		{
			[Token(Token = "0x6000465")]
			[Address(RVA = "0xCAAF60", Offset = "0xCAA360", VA = "0x10CAAF60")]
			get
			{
				return default(Vector2Int);
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x00004BD8 File Offset: 0x00002DD8
		[Token(Token = "0x17000108")]
		public static Vector2Int right
		{
			[Token(Token = "0x6000466")]
			[Address(RVA = "0xCAAFB0", Offset = "0xCAA3B0", VA = "0x10CAAFB0")]
			get
			{
				return default(Vector2Int);
			}
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000467")]
		[Address(RVA = "0xCAAE60", Offset = "0xCAA260", VA = "0x10CAAE60")]
		static Vector2Int()
		{
		}

		// Token: 0x04000335 RID: 821
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000335")]
		private int m_X;

		// Token: 0x04000336 RID: 822
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000336")]
		private int m_Y;

		// Token: 0x04000337 RID: 823
		[Token(Token = "0x4000337")]
		private static readonly Vector2Int s_Zero;

		// Token: 0x04000338 RID: 824
		[Token(Token = "0x4000338")]
		private static readonly Vector2Int s_One;

		// Token: 0x04000339 RID: 825
		[Token(Token = "0x4000339")]
		private static readonly Vector2Int s_Up;

		// Token: 0x0400033A RID: 826
		[Token(Token = "0x400033A")]
		private static readonly Vector2Int s_Down;

		// Token: 0x0400033B RID: 827
		[Token(Token = "0x400033B")]
		private static readonly Vector2Int s_Left;

		// Token: 0x0400033C RID: 828
		[Token(Token = "0x400033C")]
		private static readonly Vector2Int s_Right;
	}
}
