using System;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001B4 RID: 436
	[Token(Token = "0x20001B4")]
	internal class ServerCertValidationCallback
	{
		// Token: 0x06000970 RID: 2416 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000970")]
		[Address(RVA = "0x743020", Offset = "0x742420", VA = "0x10743020")]
		internal ServerCertValidationCallback(RemoteCertificateValidationCallback validationCallback)
		{
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000971")]
		[Address(RVA = "0x742EC0", Offset = "0x7422C0", VA = "0x10742EC0")]
		internal void Callback(object state)
		{
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x00005520 File Offset: 0x00003720
		[Token(Token = "0x6000972")]
		[Address(RVA = "0x742F40", Offset = "0x742340", VA = "0x10742F40")]
		internal bool Invoke(object request, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			return default(bool);
		}

		// Token: 0x04000689 RID: 1673
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000689")]
		private readonly RemoteCertificateValidationCallback m_ValidationCallback;

		// Token: 0x0400068A RID: 1674
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400068A")]
		private readonly ExecutionContext m_Context;

		// Token: 0x020001B5 RID: 437
		[Token(Token = "0x20001B5")]
		private class CallbackContext
		{
			// Token: 0x06000973 RID: 2419 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000973")]
			[Address(RVA = "0x3E6490", Offset = "0x3E5890", VA = "0x103E6490")]
			internal CallbackContext(object request, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
			{
			}

			// Token: 0x0400068B RID: 1675
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400068B")]
			internal readonly object request;

			// Token: 0x0400068C RID: 1676
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400068C")]
			internal readonly X509Certificate certificate;

			// Token: 0x0400068D RID: 1677
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400068D")]
			internal readonly X509Chain chain;

			// Token: 0x0400068E RID: 1678
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400068E")]
			internal readonly SslPolicyErrors sslPolicyErrors;

			// Token: 0x0400068F RID: 1679
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400068F")]
			internal bool result;
		}
	}
}
