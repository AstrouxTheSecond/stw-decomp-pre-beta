using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001A3 RID: 419
	[Token(Token = "0x20001A3")]
	internal struct HeaderVariantInfo
	{
		// Token: 0x06000900 RID: 2304 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000900")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		internal HeaderVariantInfo(string name, CookieVariant variant)
		{
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000199")]
		internal string Name
		{
			[Token(Token = "0x6000901")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x000052F8 File Offset: 0x000034F8
		[Token(Token = "0x1700019A")]
		internal CookieVariant Variant
		{
			[Token(Token = "0x6000902")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return CookieVariant.Unknown;
			}
		}

		// Token: 0x04000656 RID: 1622
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000656")]
		private string m_name;

		// Token: 0x04000657 RID: 1623
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000657")]
		private CookieVariant m_variant;
	}
}
