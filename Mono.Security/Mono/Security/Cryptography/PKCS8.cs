using System;
using System.Collections;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace Mono.Security.Cryptography
{
	// Token: 0x02000033 RID: 51
	[Token(Token = "0x2000033")]
	public sealed class PKCS8
	{
		// Token: 0x02000034 RID: 52
		[Token(Token = "0x2000034")]
		public class PrivateKeyInfo
		{
			// Token: 0x06000139 RID: 313 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000139")]
			[Address(RVA = "0xC09060", Offset = "0xC08460", VA = "0x10C09060")]
			public PrivateKeyInfo()
			{
			}

			// Token: 0x0600013A RID: 314 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600013A")]
			[Address(RVA = "0xC09000", Offset = "0xC08400", VA = "0x10C09000")]
			public PrivateKeyInfo(byte[] data)
			{
			}

			// Token: 0x1700005B RID: 91
			// (get) Token: 0x0600013B RID: 315 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700005B")]
			public byte[] PrivateKey
			{
				[Token(Token = "0x600013B")]
				[Address(RVA = "0xC090C0", Offset = "0xC084C0", VA = "0x10C090C0")]
				get
				{
					return null;
				}
			}

			// Token: 0x0600013C RID: 316 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600013C")]
			[Address(RVA = "0xC08670", Offset = "0xC07A70", VA = "0x10C08670")]
			private void Decode(byte[] data)
			{
			}

			// Token: 0x0600013D RID: 317 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600013D")]
			[Address(RVA = "0xC08F80", Offset = "0xC08380", VA = "0x10C08F80")]
			private static byte[] RemoveLeadingZero(byte[] bigInt)
			{
				return null;
			}

			// Token: 0x0600013E RID: 318 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600013E")]
			[Address(RVA = "0xC08F00", Offset = "0xC08300", VA = "0x10C08F00")]
			private static byte[] Normalize(byte[] bigInt, int length)
			{
				return null;
			}

			// Token: 0x0600013F RID: 319 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600013F")]
			[Address(RVA = "0xC08300", Offset = "0xC07700", VA = "0x10C08300")]
			public static RSA DecodeRSA(byte[] keypair)
			{
				return null;
			}

			// Token: 0x06000140 RID: 320 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000140")]
			[Address(RVA = "0xC08A60", Offset = "0xC07E60", VA = "0x10C08A60")]
			public static byte[] Encode(RSA rsa)
			{
				return null;
			}

			// Token: 0x06000141 RID: 321 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000141")]
			[Address(RVA = "0xC081C0", Offset = "0xC075C0", VA = "0x10C081C0")]
			public static DSA DecodeDSA(byte[] privateKey, DSAParameters dsaParameters)
			{
				return null;
			}

			// Token: 0x06000142 RID: 322 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000142")]
			[Address(RVA = "0xC08880", Offset = "0xC07C80", VA = "0x10C08880")]
			public static byte[] Encode(DSA dsa)
			{
				return null;
			}

			// Token: 0x06000143 RID: 323 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000143")]
			[Address(RVA = "0xC088F0", Offset = "0xC07CF0", VA = "0x10C088F0")]
			public static byte[] Encode(AsymmetricAlgorithm aa)
			{
				return null;
			}

			// Token: 0x040001D8 RID: 472
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001D8")]
			private int _version;

			// Token: 0x040001D9 RID: 473
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40001D9")]
			private string _algorithm;

			// Token: 0x040001DA RID: 474
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40001DA")]
			private byte[] _key;

			// Token: 0x040001DB RID: 475
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40001DB")]
			private ArrayList _list;
		}

		// Token: 0x02000035 RID: 53
		[Token(Token = "0x2000035")]
		public class EncryptedPrivateKeyInfo
		{
			// Token: 0x06000144 RID: 324 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000144")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public EncryptedPrivateKeyInfo()
			{
			}

			// Token: 0x06000145 RID: 325 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000145")]
			[Address(RVA = "0xBFE200", Offset = "0xBFD600", VA = "0x10BFE200")]
			public EncryptedPrivateKeyInfo(byte[] data)
			{
			}

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x06000146 RID: 326 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700005C")]
			public string Algorithm
			{
				[Token(Token = "0x6000146")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return null;
				}
			}

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x06000147 RID: 327 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700005D")]
			public byte[] EncryptedData
			{
				[Token(Token = "0x6000147")]
				[Address(RVA = "0xBFE220", Offset = "0xBFD620", VA = "0x10BFE220")]
				get
				{
					return null;
				}
			}

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x06000148 RID: 328 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700005E")]
			public byte[] Salt
			{
				[Token(Token = "0x6000148")]
				[Address(RVA = "0xBFE290", Offset = "0xBFD690", VA = "0x10BFE290")]
				get
				{
					return null;
				}
			}

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x06000149 RID: 329 RVA: 0x00002430 File Offset: 0x00000630
			[Token(Token = "0x1700005F")]
			public int IterationCount
			{
				[Token(Token = "0x6000149")]
				[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
				get
				{
					return 0;
				}
			}

			// Token: 0x0600014A RID: 330 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600014A")]
			[Address(RVA = "0xBFDFD0", Offset = "0xBFD3D0", VA = "0x10BFDFD0")]
			private void Decode(byte[] data)
			{
			}

			// Token: 0x040001DC RID: 476
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001DC")]
			private string _algorithm;

			// Token: 0x040001DD RID: 477
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40001DD")]
			private byte[] _salt;

			// Token: 0x040001DE RID: 478
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40001DE")]
			private int _iterations;

			// Token: 0x040001DF RID: 479
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40001DF")]
			private byte[] _data;
		}
	}
}
