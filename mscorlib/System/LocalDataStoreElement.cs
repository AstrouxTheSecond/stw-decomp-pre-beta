using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200008E RID: 142
	[Token(Token = "0x200008E")]
	internal sealed class LocalDataStoreElement
	{
		// Token: 0x06000406 RID: 1030 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000406")]
		[Address(RVA = "0x82FFD0", Offset = "0x82F3D0", VA = "0x1082FFD0")]
		public LocalDataStoreElement(long cookie)
		{
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007C")]
		public object Value
		{
			[Token(Token = "0x6000407")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000408")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00003DC8 File Offset: 0x00001FC8
		[Token(Token = "0x1700007D")]
		public long Cookie
		{
			[Token(Token = "0x6000409")]
			[Address(RVA = "0x368E60", Offset = "0x368260", VA = "0x10368E60")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x040001D8 RID: 472
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001D8")]
		private object m_value;

		// Token: 0x040001D9 RID: 473
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001D9")]
		private long m_cookie;
	}
}
