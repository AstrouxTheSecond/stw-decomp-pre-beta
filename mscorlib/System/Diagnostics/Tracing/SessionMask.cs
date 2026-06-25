using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200063E RID: 1598
	[Token(Token = "0x200063E")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal struct SessionMask
	{
		// Token: 0x06002D9D RID: 11677 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D9D")]
		[Address(RVA = "0x3E6760", Offset = "0x3E5B60", VA = "0x103E6760")]
		public SessionMask(uint mask = 0U)
		{
		}

		// Token: 0x06002D9E RID: 11678 RVA: 0x00017C40 File Offset: 0x00015E40
		[Token(Token = "0x6002D9E")]
		[Address(RVA = "0x3E6730", Offset = "0x3E5B30", VA = "0x103E6730")]
		public bool IsEqualOrSupersetOf(SessionMask m)
		{
			return default(bool);
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06002D9F RID: 11679 RVA: 0x00017C58 File Offset: 0x00015E58
		[Token(Token = "0x170006EF")]
		public static SessionMask All
		{
			[Token(Token = "0x6002D9F")]
			[Address(RVA = "0x3E6770", Offset = "0x3E5B70", VA = "0x103E6770")]
			get
			{
				return default(SessionMask);
			}
		}

		// Token: 0x06002DA0 RID: 11680 RVA: 0x00017C70 File Offset: 0x00015E70
		[Token(Token = "0x6002DA0")]
		[Address(RVA = "0x3E6710", Offset = "0x3E5B10", VA = "0x103E6710")]
		public static SessionMask FromId(int perEventSourceSessionId)
		{
			return default(SessionMask);
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x00017C88 File Offset: 0x00015E88
		[Token(Token = "0x6002DA1")]
		[Address(RVA = "0x3E6750", Offset = "0x3E5B50", VA = "0x103E6750")]
		public ulong ToEventKeywords()
		{
			return 0UL;
		}

		// Token: 0x06002DA2 RID: 11682 RVA: 0x00017CA0 File Offset: 0x00015EA0
		[Token(Token = "0x6002DA2")]
		[Address(RVA = "0x3E6700", Offset = "0x3E5B00", VA = "0x103E6700")]
		public static SessionMask FromEventKeywords(ulong m)
		{
			return default(SessionMask);
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06002DA3 RID: 11683 RVA: 0x00017CB8 File Offset: 0x00015EB8
		// (set) Token: 0x06002DA4 RID: 11684 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006F0")]
		public bool Item
		{
			[Token(Token = "0x6002DA3")]
			[Address(RVA = "0x3E6780", Offset = "0x3E5B80", VA = "0x103E6780")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6002DA4")]
			[Address(RVA = "0x3E67C0", Offset = "0x3E5BC0", VA = "0x103E67C0")]
			set
			{
			}
		}

		// Token: 0x06002DA5 RID: 11685 RVA: 0x00017CD0 File Offset: 0x00015ED0
		[Token(Token = "0x6002DA5")]
		[Address(RVA = "0x3E67B0", Offset = "0x3E5BB0", VA = "0x103E67B0")]
		public static explicit operator ulong(SessionMask m)
		{
			return 0UL;
		}

		// Token: 0x06002DA6 RID: 11686 RVA: 0x00017CE8 File Offset: 0x00015EE8
		[Token(Token = "0x6002DA6")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		public static explicit operator uint(SessionMask m)
		{
			return 0U;
		}

		// Token: 0x040019A0 RID: 6560
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40019A0")]
		private uint m_mask;
	}
}
