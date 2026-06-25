using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200008E RID: 142
	[Token(Token = "0x200008E")]
	public struct StyleLength : IStyleValue<Length>, IEquatable<StyleLength>
	{
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x00003228 File Offset: 0x00001428
		[Token(Token = "0x170000D5")]
		public Length value
		{
			[Token(Token = "0x60002C7")]
			[Address(RVA = "0x375A90", Offset = "0x374E90", VA = "0x10375A90", Slot = "4")]
			get
			{
				return default(Length);
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x00003240 File Offset: 0x00001440
		[Token(Token = "0x170000D6")]
		public StyleKeyword keyword
		{
			[Token(Token = "0x60002C8")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660", Slot = "5")]
			get
			{
				return StyleKeyword.Undefined;
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C9")]
		[Address(RVA = "0x375A70", Offset = "0x374E70", VA = "0x10375A70")]
		internal StyleLength(Length v, StyleKeyword keyword)
		{
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00003258 File Offset: 0x00001458
		[Token(Token = "0x60002CA")]
		[Address(RVA = "0x375AC0", Offset = "0x374EC0", VA = "0x10375AC0")]
		public static bool operator ==(StyleLength lhs, StyleLength rhs)
		{
			return default(bool);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00003270 File Offset: 0x00001470
		[Token(Token = "0x60002CB")]
		[Address(RVA = "0x375950", Offset = "0x374D50", VA = "0x10375950", Slot = "6")]
		public bool Equals(StyleLength other)
		{
			return default(bool);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00003288 File Offset: 0x00001488
		[Token(Token = "0x60002CC")]
		[Address(RVA = "0x375890", Offset = "0x374C90", VA = "0x10375890", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x000032A0 File Offset: 0x000014A0
		[Token(Token = "0x60002CD")]
		[Address(RVA = "0x3759B0", Offset = "0x374DB0", VA = "0x103759B0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60002CE")]
		[Address(RVA = "0x375A20", Offset = "0x374E20", VA = "0x10375A20", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400014B RID: 331
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400014B")]
		private StyleKeyword m_Keyword;

		// Token: 0x0400014C RID: 332
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400014C")]
		private Length m_Value;

		// Token: 0x0400014D RID: 333
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400014D")]
		private int m_Specificity;
	}
}
