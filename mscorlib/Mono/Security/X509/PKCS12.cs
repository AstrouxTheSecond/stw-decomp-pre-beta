using System;
using System.Collections;
using System.Security.Cryptography;
using Cpp2IlInjected;
using Mono.Security.Cryptography;

namespace Mono.Security.X509
{
	// Token: 0x02000035 RID: 53
	[Token(Token = "0x2000035")]
	internal class PKCS12 : ICloneable
	{
		// Token: 0x06000103 RID: 259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000103")]
		[Address(RVA = "0x92C3F0", Offset = "0x92B7F0", VA = "0x1092C3F0")]
		public PKCS12()
		{
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000104")]
		[Address(RVA = "0x92C360", Offset = "0x92B760", VA = "0x1092C360")]
		public PKCS12(byte[] data)
		{
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000105")]
		[Address(RVA = "0x92C3C0", Offset = "0x92B7C0", VA = "0x1092C3C0")]
		public PKCS12(byte[] data, string password)
		{
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000106")]
		[Address(RVA = "0x928970", Offset = "0x927D70", VA = "0x10928970")]
		private void Decode(byte[] data)
		{
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000107")]
		[Address(RVA = "0x9295B0", Offset = "0x9289B0", VA = "0x109295B0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x1700001F RID: 31
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001F")]
		public string Password
		{
			[Token(Token = "0x6000108")]
			[Address(RVA = "0x92CCC0", Offset = "0x92C0C0", VA = "0x1092CCC0")]
			set
			{
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00002940 File Offset: 0x00000B40
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000020")]
		public int IterationCount
		{
			[Token(Token = "0x6000109")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600010A")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			set
			{
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000021")]
		public ArrayList Keys
		{
			[Token(Token = "0x600010B")]
			[Address(RVA = "0x92C760", Offset = "0x92BB60", VA = "0x1092C760")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000022")]
		public X509CertificateCollection Certificates
		{
			[Token(Token = "0x600010C")]
			[Address(RVA = "0x92C4A0", Offset = "0x92B8A0", VA = "0x1092C4A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000023")]
		internal RandomNumberGenerator RNG
		{
			[Token(Token = "0x600010D")]
			[Address(RVA = "0x92CCA0", Offset = "0x92C0A0", VA = "0x1092CCA0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00002958 File Offset: 0x00000B58
		[Token(Token = "0x600010E")]
		[Address(RVA = "0x928900", Offset = "0x927D00", VA = "0x10928900")]
		private bool Compare(byte[] expected, byte[] actual)
		{
			return default(bool);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600010F")]
		[Address(RVA = "0x92B070", Offset = "0x92A470", VA = "0x1092B070")]
		private SymmetricAlgorithm GetSymmetricAlgorithm(string algorithmOid, byte[] salt, int iterationCount)
		{
			return null;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000110")]
		[Address(RVA = "0x928F10", Offset = "0x928310", VA = "0x10928F10")]
		public byte[] Decrypt(string algorithmOid, byte[] salt, int iterationCount, byte[] encryptedData)
		{
			return null;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000111")]
		[Address(RVA = "0x929030", Offset = "0x928430", VA = "0x10929030")]
		public byte[] Decrypt(PKCS7.EncryptedData ed)
		{
			return null;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000112")]
		[Address(RVA = "0x929130", Offset = "0x928530", VA = "0x10929130")]
		public byte[] Encrypt(string algorithmOid, byte[] salt, int iterationCount, byte[] data)
		{
			return null;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00002970 File Offset: 0x00000B70
		[Token(Token = "0x6000113")]
		[Address(RVA = "0x92ADF0", Offset = "0x92A1F0", VA = "0x1092ADF0")]
		private DSAParameters GetExistingParameters(out bool found)
		{
			return default(DSAParameters);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000114")]
		[Address(RVA = "0x927F40", Offset = "0x927340", VA = "0x10927F40")]
		private void AddPrivateKey(PKCS8.PrivateKeyInfo pki)
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000115")]
		[Address(RVA = "0x92B980", Offset = "0x92AD80", VA = "0x1092B980")]
		private void ReadSafeBag(ASN1 safeBag)
		{
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000116")]
		[Address(RVA = "0x928070", Offset = "0x927470", VA = "0x10928070")]
		private ASN1 CertificateSafeBag(X509Certificate x509, IDictionary attributes)
		{
			return null;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000117")]
		[Address(RVA = "0x92B790", Offset = "0x92AB90", VA = "0x1092B790")]
		private byte[] MAC(byte[] password, byte[] salt, int iterations, byte[] data)
		{
			return null;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000118")]
		[Address(RVA = "0x929670", Offset = "0x928A70", VA = "0x10929670")]
		public byte[] GetBytes()
		{
			return null;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000119")]
		[Address(RVA = "0x929250", Offset = "0x928650", VA = "0x10929250")]
		private PKCS7.ContentInfo EncryptedContentInfo(ASN1 safeBags, string algorithmOid)
		{
			return null;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011A")]
		[Address(RVA = "0x927D00", Offset = "0x927100", VA = "0x10927D00")]
		public void AddCertificate(X509Certificate cert)
		{
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011B")]
		[Address(RVA = "0x927D20", Offset = "0x927120", VA = "0x10927D20")]
		public void AddCertificate(X509Certificate cert, IDictionary attributes)
		{
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011C")]
		[Address(RVA = "0x92BEC0", Offset = "0x92B2C0", VA = "0x1092BEC0")]
		public void RemoveCertificate(X509Certificate cert)
		{
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011D")]
		[Address(RVA = "0x92BEE0", Offset = "0x92B2E0", VA = "0x1092BEE0")]
		public void RemoveCertificate(X509Certificate cert, IDictionary attrs)
		{
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600011E")]
		[Address(RVA = "0x9287F0", Offset = "0x927BF0", VA = "0x109287F0", Slot = "4")]
		public object Clone()
		{
			return null;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00002988 File Offset: 0x00000B88
		[Token(Token = "0x17000024")]
		public static int MaximumPasswordLength
		{
			[Token(Token = "0x600011F")]
			[Address(RVA = "0x92CC00", Offset = "0x92C000", VA = "0x1092CC00")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000120")]
		[Address(RVA = "0x92C330", Offset = "0x92B730", VA = "0x1092C330")]
		static PKCS12()
		{
		}

		// Token: 0x040000C5 RID: 197
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000C5")]
		private byte[] _password;

		// Token: 0x040000C6 RID: 198
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000C6")]
		private ArrayList _keyBags;

		// Token: 0x040000C7 RID: 199
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000C7")]
		private ArrayList _secretBags;

		// Token: 0x040000C8 RID: 200
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000C8")]
		private X509CertificateCollection _certs;

		// Token: 0x040000C9 RID: 201
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000C9")]
		private bool _keyBagsChanged;

		// Token: 0x040000CA RID: 202
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x40000CA")]
		private bool _secretBagsChanged;

		// Token: 0x040000CB RID: 203
		[FieldOffset(Offset = "0x1A")]
		[Token(Token = "0x40000CB")]
		private bool _certsChanged;

		// Token: 0x040000CC RID: 204
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000CC")]
		private int _iterations;

		// Token: 0x040000CD RID: 205
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000CD")]
		private ArrayList _safeBags;

		// Token: 0x040000CE RID: 206
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000CE")]
		private RandomNumberGenerator _rng;

		// Token: 0x040000CF RID: 207
		[Token(Token = "0x40000CF")]
		private static int password_max_length;

		// Token: 0x02000036 RID: 54
		[Token(Token = "0x2000036")]
		public class DeriveBytes
		{
			// Token: 0x06000121 RID: 289 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000121")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public DeriveBytes()
			{
			}

			// Token: 0x17000025 RID: 37
			// (set) Token: 0x06000122 RID: 290 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000025")]
			public string HashName
			{
				[Token(Token = "0x6000122")]
				[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
				set
				{
				}
			}

			// Token: 0x17000026 RID: 38
			// (set) Token: 0x06000123 RID: 291 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000026")]
			public int IterationCount
			{
				[Token(Token = "0x6000123")]
				[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
				set
				{
				}
			}

			// Token: 0x17000027 RID: 39
			// (set) Token: 0x06000124 RID: 292 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000027")]
			public byte[] Password
			{
				[Token(Token = "0x6000124")]
				[Address(RVA = "0x924310", Offset = "0x923710", VA = "0x10924310")]
				set
				{
				}
			}

			// Token: 0x17000028 RID: 40
			// (set) Token: 0x06000125 RID: 293 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000028")]
			public byte[] Salt
			{
				[Token(Token = "0x6000125")]
				[Address(RVA = "0x9243A0", Offset = "0x9237A0", VA = "0x109243A0")]
				set
				{
				}
			}

			// Token: 0x06000126 RID: 294 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000126")]
			[Address(RVA = "0x923CA0", Offset = "0x9230A0", VA = "0x10923CA0")]
			private void Adjust(byte[] a, int aOff, byte[] b)
			{
			}

			// Token: 0x06000127 RID: 295 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000127")]
			[Address(RVA = "0x923EB0", Offset = "0x9232B0", VA = "0x10923EB0")]
			private byte[] Derive(byte[] diversifier, int n)
			{
				return null;
			}

			// Token: 0x06000128 RID: 296 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000128")]
			[Address(RVA = "0x923DF0", Offset = "0x9231F0", VA = "0x10923DF0")]
			public byte[] DeriveKey(int size)
			{
				return null;
			}

			// Token: 0x06000129 RID: 297 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000129")]
			[Address(RVA = "0x923D90", Offset = "0x923190", VA = "0x10923D90")]
			public byte[] DeriveIV(int size)
			{
				return null;
			}

			// Token: 0x0600012A RID: 298 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600012A")]
			[Address(RVA = "0x923E50", Offset = "0x923250", VA = "0x10923E50")]
			public byte[] DeriveMAC(int size)
			{
				return null;
			}

			// Token: 0x0600012B RID: 299 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x600012B")]
			[Address(RVA = "0x924270", Offset = "0x923670", VA = "0x10924270")]
			static DeriveBytes()
			{
			}

			// Token: 0x040000D0 RID: 208
			[Token(Token = "0x40000D0")]
			private static byte[] keyDiversifier;

			// Token: 0x040000D1 RID: 209
			[Token(Token = "0x40000D1")]
			private static byte[] ivDiversifier;

			// Token: 0x040000D2 RID: 210
			[Token(Token = "0x40000D2")]
			private static byte[] macDiversifier;

			// Token: 0x040000D3 RID: 211
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40000D3")]
			private string _hashName;

			// Token: 0x040000D4 RID: 212
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40000D4")]
			private int _iterations;

			// Token: 0x040000D5 RID: 213
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000D5")]
			private byte[] _password;

			// Token: 0x040000D6 RID: 214
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40000D6")]
			private byte[] _salt;
		}
	}
}
