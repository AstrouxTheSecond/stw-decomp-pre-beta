using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000085 RID: 133
	[Token(Token = "0x2000066")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public struct Vector3Long
	{
		// Token: 0x060003DD RID: 989 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000396")]
		[Address(RVA = "0x62BF10", Offset = "0x62B310", VA = "0x1062BF10")]
		public Vector3Long(long x, long y, long z)
		{
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00003780 File Offset: 0x00001980
		[Token(Token = "0x6000397")]
		[Address(RVA = "0x62BFF0", Offset = "0x62B3F0", VA = "0x1062BFF0")]
		public static Vector3Long operator +(Vector3Long a, Vector3Long b)
		{
			return default(Vector3Long);
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00003798 File Offset: 0x00001998
		[Token(Token = "0x6000398")]
		[Address(RVA = "0x62C1A0", Offset = "0x62B5A0", VA = "0x1062C1A0")]
		public static Vector3Long operator -(Vector3Long a, Vector3Long b)
		{
			return default(Vector3Long);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x000037B0 File Offset: 0x000019B0
		[Token(Token = "0x6000399")]
		[Address(RVA = "0x62C1F0", Offset = "0x62B5F0", VA = "0x1062C1F0")]
		public static Vector3Long operator -(Vector3Long v)
		{
			return default(Vector3Long);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x000037C8 File Offset: 0x000019C8
		[Token(Token = "0x600039A")]
		[Address(RVA = "0x62C100", Offset = "0x62B500", VA = "0x1062C100")]
		public static Vector3Long operator *(Vector3Long a, long n)
		{
			return default(Vector3Long);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x000037E0 File Offset: 0x000019E0
		[Token(Token = "0x600039B")]
		[Address(RVA = "0x62C150", Offset = "0x62B550", VA = "0x1062C150")]
		public static Vector3Long operator *(long n, Vector3Long a)
		{
			return default(Vector3Long);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x000037F8 File Offset: 0x000019F8
		[Token(Token = "0x600039C")]
		[Address(RVA = "0x62C040", Offset = "0x62B440", VA = "0x1062C040")]
		public static bool operator ==(Vector3Long a, Vector3Long b)
		{
			return default(bool);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00003810 File Offset: 0x00001A10
		[Token(Token = "0x600039D")]
		[Address(RVA = "0x62C080", Offset = "0x62B480", VA = "0x1062C080")]
		public static bool operator !=(Vector3Long a, Vector3Long b)
		{
			return default(bool);
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x00003828 File Offset: 0x00001A28
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000063")]
		public long Item
		{
			[Token(Token = "0x600039E")]
			[Address(RVA = "0x62BF40", Offset = "0x62B340", VA = "0x1062BF40")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x600039F")]
			[Address(RVA = "0x62C240", Offset = "0x62B640", VA = "0x1062C240")]
			set
			{
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60003A0")]
		[Address(RVA = "0x62BC80", Offset = "0x62B080", VA = "0x1062BC80", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00003840 File Offset: 0x00001A40
		[Token(Token = "0x60003A1")]
		[Address(RVA = "0x62BC40", Offset = "0x62B040", VA = "0x1062BC40")]
		public bool Equals(Vector3Long other)
		{
			return default(bool);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00003858 File Offset: 0x00001A58
		[Token(Token = "0x60003A2")]
		[Address(RVA = "0x62BB60", Offset = "0x62AF60", VA = "0x1062BB60", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60003A3")]
		[Address(RVA = "0x62BD20", Offset = "0x62B120", VA = "0x1062BD20")]
		static Vector3Long()
		{
		}

		// Token: 0x0400015C RID: 348
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000118")]
		public long x;

		// Token: 0x0400015D RID: 349
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000119")]
		public long y;

		// Token: 0x0400015E RID: 350
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400011A")]
		public long z;

		// Token: 0x0400015F RID: 351
		[Token(Token = "0x400011B")]
		public static readonly Vector3Long zero;

		// Token: 0x04000160 RID: 352
		[Token(Token = "0x400011C")]
		public static readonly Vector3Long one;

		// Token: 0x04000161 RID: 353
		[Token(Token = "0x400011D")]
		public static readonly Vector3Long forward;

		// Token: 0x04000162 RID: 354
		[Token(Token = "0x400011E")]
		public static readonly Vector3Long back;

		// Token: 0x04000163 RID: 355
		[Token(Token = "0x400011F")]
		public static readonly Vector3Long left;

		// Token: 0x04000164 RID: 356
		[Token(Token = "0x4000120")]
		public static readonly Vector3Long right;

		// Token: 0x04000165 RID: 357
		[Token(Token = "0x4000121")]
		public static readonly Vector3Long up;

		// Token: 0x04000166 RID: 358
		[Token(Token = "0x4000122")]
		public static readonly Vector3Long down;
	}
}
