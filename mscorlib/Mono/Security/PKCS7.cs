using System;
using Cpp2IlInjected;

namespace Mono.Security
{
	// Token: 0x02000031 RID: 49
	[Token(Token = "0x2000031")]
	internal sealed class PKCS7
	{
		// Token: 0x02000032 RID: 50
		[Token(Token = "0x2000032")]
		public class ContentInfo
		{
			// Token: 0x060000F2 RID: 242 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000F2")]
			[Address(RVA = "0x922890", Offset = "0x921C90", VA = "0x10922890")]
			public ContentInfo()
			{
			}

			// Token: 0x060000F3 RID: 243 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000F3")]
			[Address(RVA = "0x9226F0", Offset = "0x921AF0", VA = "0x109226F0")]
			public ContentInfo(string oid)
			{
			}

			// Token: 0x060000F4 RID: 244 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000F4")]
			[Address(RVA = "0x9228F0", Offset = "0x921CF0", VA = "0x109228F0")]
			public ContentInfo(byte[] data)
			{
			}

			// Token: 0x060000F5 RID: 245 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000F5")]
			[Address(RVA = "0x922750", Offset = "0x921B50", VA = "0x10922750")]
			public ContentInfo(ASN1 asn1)
			{
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x060000F6 RID: 246 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000018")]
			public ASN1 ASN1
			{
				[Token(Token = "0x60000F6")]
				[Address(RVA = "0x9225F0", Offset = "0x9219F0", VA = "0x109225F0")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x060000F7 RID: 247 RVA: 0x00002082 File Offset: 0x00000282
			// (set) Token: 0x060000F8 RID: 248 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000019")]
			public ASN1 Content
			{
				[Token(Token = "0x60000F7")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				get
				{
					return null;
				}
				[Token(Token = "0x60000F8")]
				[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
				set
				{
				}
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x060000F9 RID: 249 RVA: 0x00002082 File Offset: 0x00000282
			// (set) Token: 0x060000FA RID: 250 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700001A")]
			public string ContentType
			{
				[Token(Token = "0x60000F9")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return null;
				}
				[Token(Token = "0x60000FA")]
				[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
				set
				{
				}
			}

			// Token: 0x060000FB RID: 251 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60000FB")]
			[Address(RVA = "0x9225F0", Offset = "0x9219F0", VA = "0x109225F0")]
			internal ASN1 GetASN1()
			{
				return null;
			}

			// Token: 0x040000BD RID: 189
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40000BD")]
			private string contentType;

			// Token: 0x040000BE RID: 190
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40000BE")]
			private ASN1 content;
		}

		// Token: 0x02000033 RID: 51
		[Token(Token = "0x2000033")]
		public class EncryptedData
		{
			// Token: 0x060000FC RID: 252 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000FC")]
			[Address(RVA = "0x924420", Offset = "0x923820", VA = "0x10924420")]
			public EncryptedData()
			{
			}

			// Token: 0x060000FD RID: 253 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000FD")]
			[Address(RVA = "0x924440", Offset = "0x923840", VA = "0x10924440")]
			public EncryptedData(ASN1 asn1)
			{
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x060000FE RID: 254 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700001B")]
			public PKCS7.ContentInfo EncryptionAlgorithm
			{
				[Token(Token = "0x60000FE")]
				[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
				get
				{
					return null;
				}
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x060000FF RID: 255 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700001C")]
			public byte[] EncryptedContent
			{
				[Token(Token = "0x60000FF")]
				[Address(RVA = "0x9246B0", Offset = "0x923AB0", VA = "0x109246B0")]
				get
				{
					return null;
				}
			}

			// Token: 0x040000BF RID: 191
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40000BF")]
			private byte _version;

			// Token: 0x040000C0 RID: 192
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40000C0")]
			private PKCS7.ContentInfo _content;

			// Token: 0x040000C1 RID: 193
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000C1")]
			private PKCS7.ContentInfo _encryptionAlgorithm;

			// Token: 0x040000C2 RID: 194
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40000C2")]
			private byte[] _encrypted;
		}
	}
}
