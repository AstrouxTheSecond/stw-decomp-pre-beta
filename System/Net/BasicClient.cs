using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001B7 RID: 439
	[Token(Token = "0x20001B7")]
	internal class BasicClient : IAuthenticationModule
	{
		// Token: 0x06000979 RID: 2425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000979")]
		[Address(RVA = "0x8425E0", Offset = "0x8419E0", VA = "0x108425E0", Slot = "4")]
		public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600097A")]
		[Address(RVA = "0x842660", Offset = "0x841A60", VA = "0x10842660")]
		private static byte[] GetBytes(string str)
		{
			return null;
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600097B")]
		[Address(RVA = "0x8426F0", Offset = "0x841AF0", VA = "0x108426F0")]
		private static Authorization InternalAuthenticate(WebRequest webRequest, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600097C")]
		[Address(RVA = "0x842A60", Offset = "0x841E60", VA = "0x10842A60", Slot = "5")]
		public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600097D RID: 2429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001AD")]
		public string AuthenticationType
		{
			[Token(Token = "0x600097D")]
			[Address(RVA = "0x842A80", Offset = "0x841E80", VA = "0x10842A80", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600097E")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public BasicClient()
		{
		}
	}
}
