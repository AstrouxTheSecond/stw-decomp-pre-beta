using System;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using Cpp2IlInjected;
using Mono.Security.Interface;

namespace Mono.Net.Security.Private
{
	// Token: 0x02000069 RID: 105
	[Token(Token = "0x2000069")]
	internal static class CallbackHelpers
	{
		// Token: 0x060001BF RID: 447 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BF")]
		[Address(RVA = "0x5D6C40", Offset = "0x5D6040", VA = "0x105D6C40")]
		internal static MonoRemoteCertificateValidationCallback PublicToMono(RemoteCertificateValidationCallback callback)
		{
			return null;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C0")]
		[Address(RVA = "0x5D6BC0", Offset = "0x5D5FC0", VA = "0x105D6BC0")]
		internal static MonoLocalCertificateSelectionCallback PublicToMono(LocalCertificateSelectionCallback callback)
		{
			return null;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C1")]
		[Address(RVA = "0x5D6B40", Offset = "0x5D5F40", VA = "0x105D6B40")]
		internal static RemoteCertificateValidationCallback MonoToPublic(MonoRemoteCertificateValidationCallback callback)
		{
			return null;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C2")]
		[Address(RVA = "0x5D6AC0", Offset = "0x5D5EC0", VA = "0x105D6AC0")]
		internal static LocalCertSelectionCallback MonoToInternal(MonoLocalCertificateSelectionCallback callback)
		{
			return null;
		}

		// Token: 0x0200006A RID: 106
		[Token(Token = "0x200006A")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			// Token: 0x060001C3 RID: 451 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60001C3")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass0_0()
			{
			}

			// Token: 0x060001C4 RID: 452 RVA: 0x00002778 File Offset: 0x00000978
			[Token(Token = "0x60001C4")]
			[Address(RVA = "0x5DE2E0", Offset = "0x5DD6E0", VA = "0x105DE2E0")]
			internal bool <PublicToMono>b__0(string h, X509Certificate c, X509Chain ch, MonoSslPolicyErrors e)
			{
				return default(bool);
			}

			// Token: 0x04000120 RID: 288
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000120")]
			public RemoteCertificateValidationCallback callback;
		}

		// Token: 0x0200006B RID: 107
		[Token(Token = "0x200006B")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			// Token: 0x060001C5 RID: 453 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60001C5")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass1_0()
			{
			}

			// Token: 0x060001C6 RID: 454 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001C6")]
			[Address(RVA = "0x5DE5C0", Offset = "0x5DD9C0", VA = "0x105DE5C0")]
			internal X509Certificate <PublicToMono>b__0(string t, X509CertificateCollection lc, X509Certificate rc, string[] ai)
			{
				return null;
			}

			// Token: 0x04000121 RID: 289
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000121")]
			public LocalCertificateSelectionCallback callback;
		}

		// Token: 0x0200006C RID: 108
		[Token(Token = "0x200006C")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			// Token: 0x060001C7 RID: 455 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60001C7")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass5_0()
			{
			}

			// Token: 0x060001C8 RID: 456 RVA: 0x00002790 File Offset: 0x00000990
			[Token(Token = "0x60001C8")]
			[Address(RVA = "0x5DE5F0", Offset = "0x5DD9F0", VA = "0x105DE5F0")]
			internal bool <MonoToPublic>b__0(object t, X509Certificate c, X509Chain ch, SslPolicyErrors e)
			{
				return default(bool);
			}

			// Token: 0x04000122 RID: 290
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000122")]
			public MonoRemoteCertificateValidationCallback callback;
		}

		// Token: 0x0200006D RID: 109
		[Token(Token = "0x200006D")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			// Token: 0x060001C9 RID: 457 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60001C9")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass8_0()
			{
			}

			// Token: 0x060001CA RID: 458 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001CA")]
			[Address(RVA = "0x5DE680", Offset = "0x5DDA80", VA = "0x105DE680")]
			internal X509Certificate <MonoToInternal>b__0(string t, X509CertificateCollection lc, X509Certificate rc, string[] ai)
			{
				return null;
			}

			// Token: 0x04000123 RID: 291
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000123")]
			public MonoLocalCertificateSelectionCallback callback;
		}
	}
}
