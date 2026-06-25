using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Mono.Security.Interface;

namespace Mono.Net.Security
{
	// Token: 0x02000066 RID: 102
	[Token(Token = "0x2000066")]
	internal class MonoTlsStream
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003B")]
		internal HttpWebRequest Request
		{
			[Token(Token = "0x60001B4")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00002730 File Offset: 0x00000930
		[Token(Token = "0x1700003C")]
		internal WebExceptionStatus ExceptionStatus
		{
			[Token(Token = "0x60001B5")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return WebExceptionStatus.Success;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00002748 File Offset: 0x00000948
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700003D")]
		internal bool CertificateValidationFailed
		{
			[Token(Token = "0x60001B6")]
			[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60001B7")]
			[Address(RVA = "0x5DB400", Offset = "0x5DA800", VA = "0x105DB400")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B8")]
		[Address(RVA = "0x5DB310", Offset = "0x5DA710", VA = "0x105DB310")]
		public MonoTlsStream(HttpWebRequest request, NetworkStream networkStream)
		{
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B9")]
		[Address(RVA = "0x5DADF0", Offset = "0x5DA1F0", VA = "0x105DADF0")]
		internal Stream CreateStream(byte[] buffer)
		{
			return null;
		}

		// Token: 0x04000117 RID: 279
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000117")]
		private readonly MonoTlsProvider provider;

		// Token: 0x04000118 RID: 280
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000118")]
		private readonly NetworkStream networkStream;

		// Token: 0x04000119 RID: 281
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000119")]
		private readonly HttpWebRequest request;

		// Token: 0x0400011A RID: 282
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400011A")]
		private readonly MonoTlsSettings settings;

		// Token: 0x0400011B RID: 283
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400011B")]
		private IMonoSslStream sslStream;

		// Token: 0x0400011C RID: 284
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400011C")]
		private WebExceptionStatus status;

		// Token: 0x0400011D RID: 285
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400011D")]
		[CompilerGenerated]
		private bool <CertificateValidationFailed>k__BackingField;
	}
}
