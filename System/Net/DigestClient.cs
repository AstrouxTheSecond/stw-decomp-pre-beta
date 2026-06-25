using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001BD RID: 445
	[Token(Token = "0x20001BD")]
	internal class DigestClient : IAuthenticationModule
	{
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001BA")]
		private static Hashtable Cache
		{
			[Token(Token = "0x600099D")]
			[Address(RVA = "0x604760", Offset = "0x603B60", VA = "0x10604760")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600099E")]
		[Address(RVA = "0x6040C0", Offset = "0x6034C0", VA = "0x106040C0")]
		private static void CheckExpired(int count)
		{
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600099F")]
		[Address(RVA = "0x603E20", Offset = "0x603220", VA = "0x10603E20", Slot = "4")]
		public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009A0")]
		[Address(RVA = "0x604590", Offset = "0x603990", VA = "0x10604590", Slot = "5")]
		public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001BB")]
		public string AuthenticationType
		{
			[Token(Token = "0x60009A1")]
			[Address(RVA = "0x604730", Offset = "0x603B30", VA = "0x10604730", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009A2")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DigestClient()
		{
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60009A3")]
		[Address(RVA = "0x6046E0", Offset = "0x603AE0", VA = "0x106046E0")]
		static DigestClient()
		{
		}

		// Token: 0x040006A2 RID: 1698
		[Token(Token = "0x40006A2")]
		private static readonly Hashtable cache;
	}
}
