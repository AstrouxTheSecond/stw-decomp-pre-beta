using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200008D RID: 141
	[Token(Token = "0x200008D")]
	public struct StyleInt : IStyleValue<int>, IEquatable<StyleInt>
	{
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060002BC RID: 700 RVA: 0x00003168 File Offset: 0x00001368
		[Token(Token = "0x170000D2")]
		public int value
		{
			[Token(Token = "0x60002BC")]
			[Address(RVA = "0x3755F0", Offset = "0x3749F0", VA = "0x103755F0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060002BD RID: 701 RVA: 0x00003180 File Offset: 0x00001380
		[Token(Token = "0x170000D3")]
		internal int specificity
		{
			[Token(Token = "0x60002BD")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060002BE RID: 702 RVA: 0x00003198 File Offset: 0x00001398
		[Token(Token = "0x170000D4")]
		public StyleKeyword keyword
		{
			[Token(Token = "0x60002BE")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660", Slot = "5")]
			get
			{
				return StyleKeyword.Undefined;
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BF")]
		[Address(RVA = "0x375810", Offset = "0x374C10", VA = "0x10375810")]
		public StyleInt(int v)
		{
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C0")]
		[Address(RVA = "0x375830", Offset = "0x374C30", VA = "0x10375830")]
		internal StyleInt(int v, StyleKeyword keyword)
		{
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x000031B0 File Offset: 0x000013B0
		[Token(Token = "0x60002C1")]
		[Address(RVA = "0x375850", Offset = "0x374C50", VA = "0x10375850")]
		public static bool operator ==(StyleInt lhs, StyleInt rhs)
		{
			return default(bool);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x000031C8 File Offset: 0x000013C8
		[Token(Token = "0x60002C2")]
		[Address(RVA = "0x375870", Offset = "0x374C70", VA = "0x10375870")]
		public static implicit operator StyleInt(int v)
		{
			return default(StyleInt);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x000031E0 File Offset: 0x000013E0
		[Token(Token = "0x60002C3")]
		[Address(RVA = "0x375670", Offset = "0x374A70", VA = "0x10375670", Slot = "6")]
		public bool Equals(StyleInt other)
		{
			return default(bool);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x000031F8 File Offset: 0x000013F8
		[Token(Token = "0x60002C4")]
		[Address(RVA = "0x3756B0", Offset = "0x374AB0", VA = "0x103756B0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00003210 File Offset: 0x00001410
		[Token(Token = "0x60002C5")]
		[Address(RVA = "0x375760", Offset = "0x374B60", VA = "0x10375760", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60002C6")]
		[Address(RVA = "0x3757B0", Offset = "0x374BB0", VA = "0x103757B0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000148 RID: 328
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000148")]
		private StyleKeyword m_Keyword;

		// Token: 0x04000149 RID: 329
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000149")]
		private int m_Value;

		// Token: 0x0400014A RID: 330
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400014A")]
		private int m_Specificity;
	}
}
