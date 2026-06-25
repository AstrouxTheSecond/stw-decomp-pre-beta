using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x02000198 RID: 408
	[Token(Token = "0x2000198")]
	[Serializable]
	internal sealed class EmptyWebProxy : IWebProxy
	{
		// Token: 0x060008AC RID: 2220 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008AC")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public EmptyWebProxy()
		{
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008AD")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "4")]
		public Uri GetProxy(Uri uri)
		{
			return null;
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00005058 File Offset: 0x00003258
		[Token(Token = "0x60008AE")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "5")]
		public bool IsBypassed(Uri uri)
		{
			return default(bool);
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000177")]
		public ICredentials Credentials
		{
			[Token(Token = "0x60008AF")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000604 RID: 1540
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000604")]
		[NonSerialized]
		private ICredentials m_credentials;
	}
}
