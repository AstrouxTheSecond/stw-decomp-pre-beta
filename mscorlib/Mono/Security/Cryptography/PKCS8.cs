using System;
using System.Collections;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace Mono.Security.Cryptography
{
	// Token: 0x02000045 RID: 69
	[Token(Token = "0x2000045")]
	internal sealed class PKCS8
	{
		// Token: 0x02000046 RID: 70
		[Token(Token = "0x2000046")]
		public class PrivateKeyInfo
		{
			// Token: 0x060001A2 RID: 418 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001A2")]
			[Address(RVA = "0x92DBB0", Offset = "0x92CFB0", VA = "0x1092DBB0")]
			public PrivateKeyInfo()
			{
			}

			// Token: 0x060001A3 RID: 419 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001A3")]
			[Address(RVA = "0x92DB50", Offset = "0x92CF50", VA = "0x1092DB50")]
			public PrivateKeyInfo(byte[] data)
			{
			}

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x060001A4 RID: 420 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000042")]
			public byte[] PrivateKey
			{
				[Token(Token = "0x60001A4")]
				[Address(RVA = "0x92DC10", Offset = "0x92D010", VA = "0x1092DC10")]
				get
				{
					return null;
				}
			}

			// Token: 0x060001A5 RID: 421 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001A5")]
			[Address(RVA = "0x92D850", Offset = "0x92CC50", VA = "0x1092D850")]
			private void Decode(byte[] data)
			{
			}

			// Token: 0x060001A6 RID: 422 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60001A6")]
			[Address(RVA = "0x92DAD0", Offset = "0x92CED0", VA = "0x1092DAD0")]
			private static byte[] RemoveLeadingZero(byte[] bigInt)
			{
				return null;
			}

			// Token: 0x060001A7 RID: 423 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60001A7")]
			[Address(RVA = "0x92DA50", Offset = "0x92CE50", VA = "0x1092DA50")]
			private static byte[] Normalize(byte[] bigInt, int length)
			{
				return null;
			}

			// Token: 0x060001A8 RID: 424 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60001A8")]
			[Address(RVA = "0x92D4F0", Offset = "0x92C8F0", VA = "0x1092D4F0")]
			public static RSA DecodeRSA(byte[] keypair)
			{
				return null;
			}

			// Token: 0x060001A9 RID: 425 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60001A9")]
			[Address(RVA = "0x92D3B0", Offset = "0x92C7B0", VA = "0x1092D3B0")]
			public static DSA DecodeDSA(byte[] privateKey, DSAParameters dsaParameters)
			{
				return null;
			}

			// Token: 0x0400011F RID: 287
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400011F")]
			private int _version;

			// Token: 0x04000120 RID: 288
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000120")]
			private string _algorithm;

			// Token: 0x04000121 RID: 289
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000121")]
			private byte[] _key;

			// Token: 0x04000122 RID: 290
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000122")]
			private ArrayList _list;
		}

		// Token: 0x02000047 RID: 71
		[Token(Token = "0x2000047")]
		public class EncryptedPrivateKeyInfo
		{
			// Token: 0x060001AA RID: 426 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001AA")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public EncryptedPrivateKeyInfo()
			{
			}

			// Token: 0x060001AB RID: 427 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001AB")]
			[Address(RVA = "0x924930", Offset = "0x923D30", VA = "0x10924930")]
			public EncryptedPrivateKeyInfo(byte[] data)
			{
			}

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x060001AC RID: 428 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000043")]
			public string Algorithm
			{
				[Token(Token = "0x60001AC")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x060001AD RID: 429 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000044")]
			public byte[] EncryptedData
			{
				[Token(Token = "0x60001AD")]
				[Address(RVA = "0x924950", Offset = "0x923D50", VA = "0x10924950")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000045 RID: 69
			// (get) Token: 0x060001AE RID: 430 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000045")]
			public byte[] Salt
			{
				[Token(Token = "0x60001AE")]
				[Address(RVA = "0x9249C0", Offset = "0x923DC0", VA = "0x109249C0")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x060001AF RID: 431 RVA: 0x00002C88 File Offset: 0x00000E88
			[Token(Token = "0x17000046")]
			public int IterationCount
			{
				[Token(Token = "0x60001AF")]
				[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
				get
				{
					return 0;
				}
			}

			// Token: 0x060001B0 RID: 432 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001B0")]
			[Address(RVA = "0x924720", Offset = "0x923B20", VA = "0x10924720")]
			private void Decode(byte[] data)
			{
			}

			// Token: 0x04000123 RID: 291
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000123")]
			private string _algorithm;

			// Token: 0x04000124 RID: 292
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000124")]
			private byte[] _salt;

			// Token: 0x04000125 RID: 293
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000125")]
			private int _iterations;

			// Token: 0x04000126 RID: 294
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000126")]
			private byte[] _data;
		}
	}
}
