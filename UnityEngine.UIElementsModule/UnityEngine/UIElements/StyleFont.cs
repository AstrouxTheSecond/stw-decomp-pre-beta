using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200008C RID: 140
	[Token(Token = "0x200008C")]
	public struct StyleFont : IStyleValue<Font>, IEquatable<StyleFont>
	{
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x170000D0")]
		public Font value
		{
			[Token(Token = "0x60002B5")]
			[Address(RVA = "0x3755F0", Offset = "0x3749F0", VA = "0x103755F0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x000030F0 File Offset: 0x000012F0
		[Token(Token = "0x170000D1")]
		public StyleKeyword keyword
		{
			[Token(Token = "0x60002B6")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660", Slot = "5")]
			get
			{
				return StyleKeyword.Undefined;
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00003108 File Offset: 0x00001308
		[Token(Token = "0x60002B7")]
		[Address(RVA = "0x375610", Offset = "0x374A10", VA = "0x10375610")]
		public static bool operator ==(StyleFont lhs, StyleFont rhs)
		{
			return default(bool);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00003120 File Offset: 0x00001320
		[Token(Token = "0x60002B8")]
		[Address(RVA = "0x375490", Offset = "0x374890", VA = "0x10375490", Slot = "6")]
		public bool Equals(StyleFont other)
		{
			return default(bool);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00003138 File Offset: 0x00001338
		[Token(Token = "0x60002B9")]
		[Address(RVA = "0x375400", Offset = "0x374800", VA = "0x10375400", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00003150 File Offset: 0x00001350
		[Token(Token = "0x60002BA")]
		[Address(RVA = "0x375500", Offset = "0x374900", VA = "0x10375500", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60002BB")]
		[Address(RVA = "0x375590", Offset = "0x374990", VA = "0x10375590", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000145 RID: 325
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000145")]
		private StyleKeyword m_Keyword;

		// Token: 0x04000146 RID: 326
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000146")]
		private Font m_Value;

		// Token: 0x04000147 RID: 327
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000147")]
		private int m_Specificity;
	}
}
