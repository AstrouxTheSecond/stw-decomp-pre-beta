using System;
using Cpp2IlInjected;

namespace Mono.Security
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	public sealed class PKCS7
	{
		// Token: 0x02000007 RID: 7
		[Token(Token = "0x2000007")]
		public class ContentInfo
		{
			// Token: 0x06000021 RID: 33 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000021")]
			[Address(RVA = "0xBFD450", Offset = "0xBFC850", VA = "0x10BFD450")]
			public ContentInfo()
			{
			}

			// Token: 0x06000022 RID: 34 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000022")]
			[Address(RVA = "0xBFD4B0", Offset = "0xBFC8B0", VA = "0x10BFD4B0")]
			public ContentInfo(string oid)
			{
			}

			// Token: 0x06000023 RID: 35 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000023")]
			[Address(RVA = "0xBFD510", Offset = "0xBFC910", VA = "0x10BFD510")]
			public ContentInfo(byte[] data)
			{
			}

			// Token: 0x06000024 RID: 36 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000024")]
			[Address(RVA = "0xBFD2E0", Offset = "0xBFC6E0", VA = "0x10BFD2E0")]
			public ContentInfo(ASN1 asn1)
			{
			}

			// Token: 0x17000006 RID: 6
			// (get) Token: 0x06000025 RID: 37 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000006")]
			public ASN1 ASN1
			{
				[Token(Token = "0x6000025")]
				[Address(RVA = "0xBFD170", Offset = "0xBFC570", VA = "0x10BFD170")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000007 RID: 7
			// (get) Token: 0x06000026 RID: 38 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x06000027 RID: 39 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x17000007")]
			public ASN1 Content
			{
				[Token(Token = "0x6000026")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				get
				{
					return null;
				}
				[Token(Token = "0x6000027")]
				[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
				set
				{
				}
			}

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x06000028 RID: 40 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x06000029 RID: 41 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x17000008")]
			public string ContentType
			{
				[Token(Token = "0x6000028")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return null;
				}
				[Token(Token = "0x6000029")]
				[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
				set
				{
				}
			}

			// Token: 0x0600002A RID: 42 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600002A")]
			[Address(RVA = "0xBFD170", Offset = "0xBFC570", VA = "0x10BFD170")]
			internal ASN1 GetASN1()
			{
				return null;
			}

			// Token: 0x04000004 RID: 4
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000004")]
			private string contentType;

			// Token: 0x04000005 RID: 5
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000005")]
			private ASN1 content;
		}

		// Token: 0x02000008 RID: 8
		[Token(Token = "0x2000008")]
		public class EncryptedData
		{
			// Token: 0x0600002B RID: 43 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600002B")]
			[Address(RVA = "0x924420", Offset = "0x923820", VA = "0x10924420")]
			public EncryptedData()
			{
			}

			// Token: 0x0600002C RID: 44 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600002C")]
			[Address(RVA = "0xBFDCE0", Offset = "0xBFD0E0", VA = "0x10BFDCE0")]
			public EncryptedData(ASN1 asn1)
			{
			}

			// Token: 0x17000009 RID: 9
			// (get) Token: 0x0600002D RID: 45 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000009")]
			public PKCS7.ContentInfo EncryptionAlgorithm
			{
				[Token(Token = "0x600002D")]
				[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
				get
				{
					return null;
				}
			}

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x0600002E RID: 46 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700000A")]
			public byte[] EncryptedContent
			{
				[Token(Token = "0x600002E")]
				[Address(RVA = "0xBFDF60", Offset = "0xBFD360", VA = "0x10BFDF60")]
				get
				{
					return null;
				}
			}

			// Token: 0x04000006 RID: 6
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000006")]
			private byte _version;

			// Token: 0x04000007 RID: 7
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000007")]
			private PKCS7.ContentInfo _content;

			// Token: 0x04000008 RID: 8
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000008")]
			private PKCS7.ContentInfo _encryptionAlgorithm;

			// Token: 0x04000009 RID: 9
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000009")]
			private byte[] _encrypted;
		}
	}
}
