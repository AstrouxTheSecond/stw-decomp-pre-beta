using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Defines a wrapper object to access the cryptographic service provider (CSP) implementation of the <see cref="T:System.Security.Cryptography.RC2" /> algorithm. This class cannot be inherited.</summary>
	// Token: 0x020003BA RID: 954
	[Token(Token = "0x20003BA")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class RC2CryptoServiceProvider : RC2
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.RC2CryptoServiceProvider" /> class.</summary>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The cryptographic service provider (CSP) cannot be acquired.</exception>
		/// <exception cref="T:System.InvalidOperationException">A non-compliant FIPS algorithm was found.</exception>
		// Token: 0x06001F5D RID: 8029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F5D")]
		[Address(RVA = "0x9CCFD0", Offset = "0x9CC3D0", VA = "0x109CCFD0")]
		public RC2CryptoServiceProvider()
		{
		}

		/// <summary>Gets or sets the effective size, in bits, of the secret key used by the <see cref="T:System.Security.Cryptography.RC2" /> algorithm.</summary>
		/// <returns>The effective key size, in bits, used by the <see cref="T:System.Security.Cryptography.RC2" /> algorithm.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicUnexpectedOperationException">The <see cref="P:System.Security.Cryptography.RC2CryptoServiceProvider.EffectiveKeySize" /> property was set to a value other than the <see cref="F:System.Security.Cryptography.SymmetricAlgorithm.KeySizeValue" /> property.</exception>
		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06001F5E RID: 8030 RVA: 0x000139C8 File Offset: 0x00011BC8
		[Token(Token = "0x1700044D")]
		public override int EffectiveKeySize
		{
			[Token(Token = "0x6001F5E")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "26")]
			get
			{
				return 0;
			}
		}

		/// <summary>Creates a symmetric <see cref="T:System.Security.Cryptography.RC2" /> encryptor object with the specified key (<see cref="P:System.Security.Cryptography.SymmetricAlgorithm.Key" />) and initialization vector (<see cref="P:System.Security.Cryptography.SymmetricAlgorithm.IV" />).</summary>
		/// <param name="rgbKey">The secret key to use for the symmetric algorithm.</param>
		/// <param name="rgbIV">The initialization vector to use for the symmetric algorithm.</param>
		/// <returns>A symmetric <see cref="T:System.Security.Cryptography.RC2" /> encryptor object.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">An <see cref="F:System.Security.Cryptography.CipherMode.OFB" /> cipher mode was used.  
		///  -or-  
		///  A <see cref="F:System.Security.Cryptography.CipherMode.CFB" /> cipher mode with a feedback size other than 8 bits was used.  
		///  -or-  
		///  An invalid key size was used.  
		///  -or-  
		///  The algorithm key size was not available.</exception>
		// Token: 0x06001F5F RID: 8031 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001F5F")]
		[Address(RVA = "0x9CCDC0", Offset = "0x9CC1C0", VA = "0x109CCDC0", Slot = "21")]
		public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV)
		{
			return null;
		}

		/// <summary>Creates a symmetric <see cref="T:System.Security.Cryptography.RC2" /> decryptor object with the specified key (<see cref="P:System.Security.Cryptography.SymmetricAlgorithm.Key" />) and initialization vector (<see cref="P:System.Security.Cryptography.SymmetricAlgorithm.IV" />).</summary>
		/// <param name="rgbKey">The secret key to use for the symmetric algorithm.</param>
		/// <param name="rgbIV">The initialization vector to use for the symmetric algorithm.</param>
		/// <returns>A symmetric <see cref="T:System.Security.Cryptography.RC2" /> decryptor object.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">An <see cref="F:System.Security.Cryptography.CipherMode.OFB" /> cipher mode was used.  
		///  -or-  
		///  A <see cref="F:System.Security.Cryptography.CipherMode.CFB" /> cipher mode with a feedback size other than 8 bits was used.  
		///  -or-  
		///  An invalid key size was used.  
		///  -or-  
		///  The algorithm key size was not available.</exception>
		// Token: 0x06001F60 RID: 8032 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001F60")]
		[Address(RVA = "0x9CCD40", Offset = "0x9CC140", VA = "0x109CCD40", Slot = "23")]
		public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV)
		{
			return null;
		}

		/// <summary>Generates a random key (<see cref="P:System.Security.Cryptography.SymmetricAlgorithm.Key" />) to be used for the algorithm.</summary>
		// Token: 0x06001F61 RID: 8033 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F61")]
		[Address(RVA = "0x9CCEB0", Offset = "0x9CC2B0", VA = "0x109CCEB0", Slot = "24")]
		public override void GenerateKey()
		{
		}

		/// <summary>Generates a random initialization vector (<see cref="P:System.Security.Cryptography.SymmetricAlgorithm.IV" />) to use for the algorithm.</summary>
		// Token: 0x06001F62 RID: 8034 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F62")]
		[Address(RVA = "0x9CCE40", Offset = "0x9CC240", VA = "0x109CCE40", Slot = "25")]
		public override void GenerateIV()
		{
		}

		// Token: 0x06001F63 RID: 8035 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001F63")]
		[Address(RVA = "0x9CCF20", Offset = "0x9CC320", VA = "0x109CCF20")]
		static RC2CryptoServiceProvider()
		{
		}

		// Token: 0x040011DF RID: 4575
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40011DF")]
		private bool m_use40bitSalt;

		// Token: 0x040011E0 RID: 4576
		[Token(Token = "0x40011E0")]
		private static KeySizes[] s_legalKeySizes;
	}
}
