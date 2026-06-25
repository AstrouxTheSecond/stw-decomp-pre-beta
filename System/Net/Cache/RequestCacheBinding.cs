using System;
using Cpp2IlInjected;

namespace System.Net.Cache
{
	// Token: 0x0200021D RID: 541
	[Token(Token = "0x200021D")]
	internal class RequestCacheBinding
	{
		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700028E")]
		internal RequestCache Cache
		{
			[Token(Token = "0x6000CDE")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700028F")]
		internal RequestCacheValidator Validator
		{
			[Token(Token = "0x6000CDF")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400097D RID: 2429
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400097D")]
		private RequestCache m_RequestCache;

		// Token: 0x0400097E RID: 2430
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400097E")]
		private RequestCacheValidator m_CacheValidator;
	}
}
