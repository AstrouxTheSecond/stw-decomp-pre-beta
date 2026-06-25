using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Performs symmetric encryption and decryption using the Cryptographic Application Programming Interfaces (CAPI) implementation of the Advanced Encryption Standard (AES) algorithm. </summary>
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000018")]
	public sealed class AesCryptoServiceProvider : Aes
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.AesCryptoServiceProvider" /> class. </summary>
		/// <exception cref="T:System.PlatformNotSupportedException">There is no supported key size for the current platform.</exception>
		// Token: 0x06000089 RID: 137 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000089")]
		[Address(RVA = "0xFD81F0", Offset = "0xFD75F0", VA = "0x10FD81F0")]
		public AesCryptoServiceProvider()
		{
		}

		/// <summary>Generates a random initialization vector (IV) to use for the algorithm.</summary>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The initialization vector (IV) could not be generated. </exception>
		// Token: 0x0600008A RID: 138 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600008A")]
		[Address(RVA = "0xFD81B0", Offset = "0xFD75B0", VA = "0x10FD81B0", Slot = "25")]
		public override void GenerateIV()
		{
		}

		/// <summary>Generates a random key to use for the algorithm. </summary>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The key could not be generated.</exception>
		// Token: 0x0600008B RID: 139 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600008B")]
		[Address(RVA = "0xFD81D0", Offset = "0xFD75D0", VA = "0x10FD81D0", Slot = "24")]
		public override void GenerateKey()
		{
		}

		/// <summary>Creates a symmetric AES decryptor object using the specified key and initialization vector (IV).</summary>
		/// <param name="key">The secret key to use for the symmetric algorithm.</param>
		/// <param name="iv">The initialization vector to use for the symmetric algorithm.</param>
		/// <returns>A symmetric AES decryptor object.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="key" /> or <paramref name="iv" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="key" /> is invalid.</exception>
		// Token: 0x0600008C RID: 140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008C")]
		[Address(RVA = "0xFD8040", Offset = "0xFD7440", VA = "0x10FD8040", Slot = "23")]
		public override ICryptoTransform CreateDecryptor(byte[] key, byte[] iv)
		{
			return null;
		}

		/// <summary>Creates a symmetric encryptor object using the specified key and initialization vector (IV).</summary>
		/// <param name="key">The secret key to use for the symmetric algorithm.</param>
		/// <param name="iv">The initialization vector to use for the symmetric algorithm.</param>
		/// <returns>A symmetric AES encryptor object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> or <paramref name="iv" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="key" /> is invalid.</exception>
		// Token: 0x0600008D RID: 141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008D")]
		[Address(RVA = "0xFD80F0", Offset = "0xFD74F0", VA = "0x10FD80F0", Slot = "21")]
		public override ICryptoTransform CreateEncryptor(byte[] key, byte[] iv)
		{
			return null;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000012")]
		public override byte[] IV
		{
			[Token(Token = "0x600008E")]
			[Address(RVA = "0xFD8250", Offset = "0xFD7650", VA = "0x10FD8250", Slot = "9")]
			get
			{
				return null;
			}
			[Token(Token = "0x600008F")]
			[Address(RVA = "0xFD8270", Offset = "0xFD7670", VA = "0x10FD8270", Slot = "10")]
			set
			{
			}
		}

		/// <summary>Gets or sets the symmetric key that is used for encryption and decryption.</summary>
		/// <returns>The symmetric key that is used for encryption and decryption.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value for the key is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The size of the key is invalid.</exception>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000013")]
		public override byte[] Key
		{
			[Token(Token = "0x6000090")]
			[Address(RVA = "0xFD8260", Offset = "0xFD7660", VA = "0x10FD8260", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000091")]
			[Address(RVA = "0xFD8290", Offset = "0xFD7690", VA = "0x10FD8290", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Gets or sets the size, in bits, of the secret key. </summary>
		/// <returns>The size, in bits, of the key.</returns>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000022C8 File Offset: 0x000004C8
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000014")]
		public override int KeySize
		{
			[Token(Token = "0x6000092")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "14")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000093")]
			[Address(RVA = "0xFD8280", Offset = "0xFD7680", VA = "0x10FD8280", Slot = "15")]
			set
			{
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000022E0 File Offset: 0x000004E0
		[Token(Token = "0x17000015")]
		public override int FeedbackSize
		{
			[Token(Token = "0x6000094")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "8")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000095 RID: 149 RVA: 0x000022F8 File Offset: 0x000004F8
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000016")]
		public override CipherMode Mode
		{
			[Token(Token = "0x6000095")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0", Slot = "16")]
			get
			{
				return (CipherMode)0;
			}
			[Token(Token = "0x6000096")]
			[Address(RVA = "0xFD82A0", Offset = "0xFD76A0", VA = "0x10FD82A0", Slot = "17")]
			set
			{
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00002310 File Offset: 0x00000510
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000017")]
		public override PaddingMode Padding
		{
			[Token(Token = "0x6000097")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220", Slot = "18")]
			get
			{
				return (PaddingMode)0;
			}
			[Token(Token = "0x6000098")]
			[Address(RVA = "0xFD8310", Offset = "0xFD7710", VA = "0x10FD8310", Slot = "19")]
			set
			{
			}
		}

		/// <summary>Creates a symmetric AES decryptor object using the current key and initialization vector (IV).</summary>
		/// <returns>A symmetric AES decryptor object.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The current key is invalid or missing.</exception>
		// Token: 0x06000099 RID: 153 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000099")]
		[Address(RVA = "0xABC080", Offset = "0xABB480", VA = "0x10ABC080", Slot = "22")]
		public override ICryptoTransform CreateDecryptor()
		{
			return null;
		}

		/// <summary>Creates a symmetric AES encryptor object using the current key and initialization vector (IV).</summary>
		/// <returns>A symmetric AES encryptor object.</returns>
		// Token: 0x0600009A RID: 154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009A")]
		[Address(RVA = "0xABC0D0", Offset = "0xABB4D0", VA = "0x10ABC0D0", Slot = "20")]
		public override ICryptoTransform CreateEncryptor()
		{
			return null;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600009B")]
		[Address(RVA = "0xFD81A0", Offset = "0xFD75A0", VA = "0x10FD81A0", Slot = "5")]
		protected override void Dispose(bool disposing)
		{
		}
	}
}
