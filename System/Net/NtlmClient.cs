using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001D4 RID: 468
	[Token(Token = "0x20001D4")]
	internal class NtlmClient : IAuthenticationModule
	{
		// Token: 0x06000AAD RID: 2733 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AAD")]
		[Address(RVA = "0x741C60", Offset = "0x741060", VA = "0x10741C60")]
		public NtlmClient()
		{
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AAE")]
		[Address(RVA = "0x741BC0", Offset = "0x740FC0", VA = "0x10741BC0", Slot = "4")]
		public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AAF")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
		public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000209")]
		public string AuthenticationType
		{
			[Token(Token = "0x6000AB0")]
			[Address(RVA = "0x741CB0", Offset = "0x7410B0", VA = "0x10741CB0", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400074D RID: 1869
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400074D")]
		private IAuthenticationModule authObject;
	}
}
