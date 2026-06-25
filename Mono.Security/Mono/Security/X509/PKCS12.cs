using System;
using System.Collections;
using System.Security.Cryptography;
using Cpp2IlInjected;
using Mono.Security.Cryptography;

namespace Mono.Security.X509
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x200000A")]
	public class PKCS12 : ICloneable
	{
		// Token: 0x06000032 RID: 50 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000032")]
		[Address(RVA = "0xC06B20", Offset = "0xC05F20", VA = "0x10C06B20")]
		public PKCS12()
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000033")]
		[Address(RVA = "0xC06BD0", Offset = "0xC05FD0", VA = "0x10C06BD0")]
		public PKCS12(byte[] data)
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000034")]
		[Address(RVA = "0xC06AF0", Offset = "0xC05EF0", VA = "0x10C06AF0")]
		public PKCS12(byte[] data, string password)
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000035")]
		[Address(RVA = "0xC02BD0", Offset = "0xC01FD0", VA = "0x10C02BD0")]
		private void Decode(byte[] data)
		{
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x9295B0", Offset = "0x9289B0", VA = "0x109295B0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x1700000D RID: 13
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000D")]
		public string Password
		{
			[Token(Token = "0x6000037")]
			[Address(RVA = "0xC07430", Offset = "0xC06830", VA = "0x10C07430")]
			set
			{
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002130 File Offset: 0x00000330
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000E")]
		public int IterationCount
		{
			[Token(Token = "0x6000038")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000039")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			set
			{
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000F")]
		public ArrayList Keys
		{
			[Token(Token = "0x600003A")]
			[Address(RVA = "0xC06EF0", Offset = "0xC062F0", VA = "0x10C06EF0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000010")]
		public X509CertificateCollection Certificates
		{
			[Token(Token = "0x600003B")]
			[Address(RVA = "0xC06C30", Offset = "0xC06030", VA = "0x10C06C30")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000011")]
		internal RandomNumberGenerator RNG
		{
			[Token(Token = "0x600003C")]
			[Address(RVA = "0x92CCA0", Offset = "0x92C0A0", VA = "0x1092CCA0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x928900", Offset = "0x927D00", VA = "0x10928900")]
		private bool Compare(byte[] expected, byte[] actual)
		{
			return default(bool);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003E")]
		[Address(RVA = "0xC059B0", Offset = "0xC04DB0", VA = "0x10C059B0")]
		private SymmetricAlgorithm GetSymmetricAlgorithm(string algorithmOid, byte[] salt, int iterationCount)
		{
			return null;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003F")]
		[Address(RVA = "0xC031A0", Offset = "0xC025A0", VA = "0x10C031A0")]
		public byte[] Decrypt(string algorithmOid, byte[] salt, int iterationCount, byte[] encryptedData)
		{
			return null;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000040")]
		[Address(RVA = "0xC032C0", Offset = "0xC026C0", VA = "0x10C032C0")]
		public byte[] Decrypt(PKCS7.EncryptedData ed)
		{
			return null;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000041")]
		[Address(RVA = "0xC033C0", Offset = "0xC027C0", VA = "0x10C033C0")]
		public byte[] Encrypt(string algorithmOid, byte[] salt, int iterationCount, byte[] data)
		{
			return null;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x6000042")]
		[Address(RVA = "0xC057C0", Offset = "0xC04BC0", VA = "0x10C057C0")]
		private DSAParameters GetExistingParameters(out bool found)
		{
			return default(DSAParameters);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000043")]
		[Address(RVA = "0xC01FE0", Offset = "0xC013E0", VA = "0x10C01FE0")]
		private void AddPrivateKey(PKCS8.PrivateKeyInfo pki)
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000044")]
		[Address(RVA = "0xC060E0", Offset = "0xC054E0", VA = "0x10C060E0")]
		private void ReadSafeBag(ASN1 safeBag)
		{
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000045")]
		[Address(RVA = "0xC02110", Offset = "0xC01510", VA = "0x10C02110")]
		private ASN1 CertificateSafeBag(X509Certificate x509, IDictionary attributes)
		{
			return null;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000046")]
		[Address(RVA = "0xC05EF0", Offset = "0xC052F0", VA = "0x10C05EF0")]
		private byte[] MAC(byte[] password, byte[] salt, int iterations, byte[] data)
		{
			return null;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000047")]
		[Address(RVA = "0xC03B70", Offset = "0xC02F70", VA = "0x10C03B70")]
		public byte[] GetBytes()
		{
			return null;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000048")]
		[Address(RVA = "0xC034E0", Offset = "0xC028E0", VA = "0x10C034E0")]
		private PKCS7.ContentInfo EncryptedContentInfo(ASN1 safeBags, string algorithmOid)
		{
			return null;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000049")]
		[Address(RVA = "0xC01FC0", Offset = "0xC013C0", VA = "0x10C01FC0")]
		public void AddCertificate(X509Certificate cert)
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600004A")]
		[Address(RVA = "0xC01DA0", Offset = "0xC011A0", VA = "0x10C01DA0")]
		public void AddCertificate(X509Certificate cert, IDictionary attributes)
		{
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600004B")]
		[Address(RVA = "0xC06650", Offset = "0xC05A50", VA = "0x10C06650")]
		public void RemoveCertificate(X509Certificate cert)
		{
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600004C")]
		[Address(RVA = "0xC06670", Offset = "0xC05A70", VA = "0x10C06670")]
		public void RemoveCertificate(X509Certificate cert, IDictionary attrs)
		{
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004D")]
		[Address(RVA = "0xC02AC0", Offset = "0xC01EC0", VA = "0x10C02AC0", Slot = "4")]
		public object Clone()
		{
			return null;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x17000012")]
		public static int MaximumPasswordLength
		{
			[Token(Token = "0x600004E")]
			[Address(RVA = "0xC07390", Offset = "0xC06790", VA = "0x10C07390")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600004F")]
		[Address(RVA = "0xC06AC0", Offset = "0xC05EC0", VA = "0x10C06AC0")]
		static PKCS12()
		{
		}

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000C")]
		private byte[] _password;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000D")]
		private ArrayList _keyBags;

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000E")]
		private ArrayList _secretBags;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400000F")]
		private X509CertificateCollection _certs;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000010")]
		private bool _keyBagsChanged;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x4000011")]
		private bool _secretBagsChanged;

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x1A")]
		[Token(Token = "0x4000012")]
		private bool _certsChanged;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000013")]
		private int _iterations;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000014")]
		private ArrayList _safeBags;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000015")]
		private RandomNumberGenerator _rng;

		// Token: 0x04000016 RID: 22
		[Token(Token = "0x4000016")]
		private static int password_max_length;

		// Token: 0x0200000B RID: 11
		[Token(Token = "0x200000B")]
		public class DeriveBytes
		{
			// Token: 0x06000050 RID: 80 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000050")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public DeriveBytes()
			{
			}

			// Token: 0x17000013 RID: 19
			// (set) Token: 0x06000051 RID: 81 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x17000013")]
			public string HashName
			{
				[Token(Token = "0x6000051")]
				[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
				set
				{
				}
			}

			// Token: 0x17000014 RID: 20
			// (set) Token: 0x06000052 RID: 82 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x17000014")]
			public int IterationCount
			{
				[Token(Token = "0x6000052")]
				[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
				set
				{
				}
			}

			// Token: 0x17000015 RID: 21
			// (set) Token: 0x06000053 RID: 83 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x17000015")]
			public byte[] Password
			{
				[Token(Token = "0x6000053")]
				[Address(RVA = "0xBFDBD0", Offset = "0xBFCFD0", VA = "0x10BFDBD0")]
				set
				{
				}
			}

			// Token: 0x17000016 RID: 22
			// (set) Token: 0x06000054 RID: 84 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x17000016")]
			public byte[] Salt
			{
				[Token(Token = "0x6000054")]
				[Address(RVA = "0xBFDC60", Offset = "0xBFD060", VA = "0x10BFDC60")]
				set
				{
				}
			}

			// Token: 0x06000055 RID: 85 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000055")]
			[Address(RVA = "0x923CA0", Offset = "0x9230A0", VA = "0x10923CA0")]
			private void Adjust(byte[] a, int aOff, byte[] b)
			{
			}

			// Token: 0x06000056 RID: 86 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000056")]
			[Address(RVA = "0xBFD770", Offset = "0xBFCB70", VA = "0x10BFD770")]
			private byte[] Derive(byte[] diversifier, int n)
			{
				return null;
			}

			// Token: 0x06000057 RID: 87 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000057")]
			[Address(RVA = "0xBFD6B0", Offset = "0xBFCAB0", VA = "0x10BFD6B0")]
			public byte[] DeriveKey(int size)
			{
				return null;
			}

			// Token: 0x06000058 RID: 88 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000058")]
			[Address(RVA = "0xBFD650", Offset = "0xBFCA50", VA = "0x10BFD650")]
			public byte[] DeriveIV(int size)
			{
				return null;
			}

			// Token: 0x06000059 RID: 89 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000059")]
			[Address(RVA = "0xBFD710", Offset = "0xBFCB10", VA = "0x10BFD710")]
			public byte[] DeriveMAC(int size)
			{
				return null;
			}

			// Token: 0x0600005A RID: 90 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x600005A")]
			[Address(RVA = "0xBFDB30", Offset = "0xBFCF30", VA = "0x10BFDB30")]
			static DeriveBytes()
			{
			}

			// Token: 0x04000017 RID: 23
			[Token(Token = "0x4000017")]
			private static byte[] keyDiversifier;

			// Token: 0x04000018 RID: 24
			[Token(Token = "0x4000018")]
			private static byte[] ivDiversifier;

			// Token: 0x04000019 RID: 25
			[Token(Token = "0x4000019")]
			private static byte[] macDiversifier;

			// Token: 0x0400001A RID: 26
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400001A")]
			private string _hashName;

			// Token: 0x0400001B RID: 27
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400001B")]
			private int _iterations;

			// Token: 0x0400001C RID: 28
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400001C")]
			private byte[] _password;

			// Token: 0x0400001D RID: 29
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400001D")]
			private byte[] _salt;
		}
	}
}
