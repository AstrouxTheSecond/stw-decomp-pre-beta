using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Provides a managed implementation of the Advanced Encryption Standard (AES) symmetric algorithm. </summary>
	// Token: 0x02000017 RID: 23
	[Token(Token = "0x2000017")]
	public sealed class AesManaged : Aes
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.AesManaged" /> class. </summary>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The Windows security policy setting for FIPS is enabled.</exception>
		/// <exception cref="T:System.InvalidOperationException">This implementation is not part of the Windows Platform FIPS-validated cryptographic algorithms.</exception>
		// Token: 0x06000076 RID: 118 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000076")]
		[Address(RVA = "0xFD8740", Offset = "0xFD7B40", VA = "0x10FD8740")]
		public AesManaged()
		{
		}

		/// <summary>Gets or sets the number of bits to use as feedback. </summary>
		/// <returns>The feedback size, in bits.</returns>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x1700000C")]
		public override int FeedbackSize
		{
			[Token(Token = "0x6000077")]
			[Address(RVA = "0xFD8850", Offset = "0xFD7C50", VA = "0x10FD8850", Slot = "8")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the initialization vector (IV) to use for the symmetric algorithm. </summary>
		/// <returns>The initialization vector to use for the symmetric algorithm</returns>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000D")]
		public override byte[] IV
		{
			[Token(Token = "0x6000078")]
			[Address(RVA = "0xFD8880", Offset = "0xFD7C80", VA = "0x10FD8880", Slot = "9")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000079")]
			[Address(RVA = "0xFD8970", Offset = "0xFD7D70", VA = "0x10FD8970", Slot = "10")]
			set
			{
			}
		}

		/// <summary>Gets or sets the secret key used for the symmetric algorithm.</summary>
		/// <returns>The key for the symmetric algorithm.</returns>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000E")]
		public override byte[] Key
		{
			[Token(Token = "0x600007A")]
			[Address(RVA = "0xFD88E0", Offset = "0xFD7CE0", VA = "0x10FD88E0", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x600007B")]
			[Address(RVA = "0xFD89D0", Offset = "0xFD7DD0", VA = "0x10FD89D0", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Gets or sets the size, in bits, of the secret key used for the symmetric algorithm. </summary>
		/// <returns>The size, in bits, of the key used by the symmetric algorithm.</returns>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00002280 File Offset: 0x00000480
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000F")]
		public override int KeySize
		{
			[Token(Token = "0x600007C")]
			[Address(RVA = "0xFD88B0", Offset = "0xFD7CB0", VA = "0x10FD88B0", Slot = "14")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600007D")]
			[Address(RVA = "0xFD89A0", Offset = "0xFD7DA0", VA = "0x10FD89A0", Slot = "15")]
			set
			{
			}
		}

		/// <summary>Gets or sets the mode for operation of the symmetric algorithm.</summary>
		/// <returns>One of the enumeration values that specifies the block cipher mode to use for encryption. The default is <see cref="F:System.Security.Cryptography.CipherMode.CBC" />.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">
		///         <see cref="P:System.Security.Cryptography.AesManaged.Mode" /> is set to <see cref="F:System.Security.Cryptography.CipherMode.CFB" /> or <see cref="F:System.Security.Cryptography.CipherMode.OFB" />.</exception>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00002298 File Offset: 0x00000498
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000010")]
		public override CipherMode Mode
		{
			[Token(Token = "0x600007E")]
			[Address(RVA = "0xFD8910", Offset = "0xFD7D10", VA = "0x10FD8910", Slot = "16")]
			get
			{
				return (CipherMode)0;
			}
			[Token(Token = "0x600007F")]
			[Address(RVA = "0xFD8A00", Offset = "0xFD7E00", VA = "0x10FD8A00", Slot = "17")]
			set
			{
			}
		}

		/// <summary>Gets or sets the padding mode used in the symmetric algorithm. </summary>
		/// <returns>One of the enumeration values that specifies the type of padding to apply. The default is <see cref="F:System.Security.Cryptography.PaddingMode.PKCS7" />.</returns>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000022B0 File Offset: 0x000004B0
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000011")]
		public override PaddingMode Padding
		{
			[Token(Token = "0x6000080")]
			[Address(RVA = "0xFD8940", Offset = "0xFD7D40", VA = "0x10FD8940", Slot = "18")]
			get
			{
				return (PaddingMode)0;
			}
			[Token(Token = "0x6000081")]
			[Address(RVA = "0xFD8A90", Offset = "0xFD7E90", VA = "0x10FD8A90", Slot = "19")]
			set
			{
			}
		}

		/// <summary>Creates a symmetric decryptor object using the current key and initialization vector (IV).</summary>
		/// <returns>A symmetric decryptor object.</returns>
		// Token: 0x06000082 RID: 130 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000082")]
		[Address(RVA = "0xFD8320", Offset = "0xFD7720", VA = "0x10FD8320", Slot = "22")]
		public override ICryptoTransform CreateDecryptor()
		{
			return null;
		}

		/// <summary>Creates a symmetric decryptor object using the specified key and initialization vector (IV).</summary>
		/// <param name="key">The secret key to use for the symmetric algorithm.</param>
		/// <param name="iv">The initialization vector to use for the symmetric algorithm.</param>
		/// <returns>A symmetric decryptor object.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="key" /> or <paramref name="iv" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="key" /> is invalid.</exception>
		// Token: 0x06000083 RID: 131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000083")]
		[Address(RVA = "0xFD8350", Offset = "0xFD7750", VA = "0x10FD8350", Slot = "23")]
		public override ICryptoTransform CreateDecryptor(byte[] key, byte[] iv)
		{
			return null;
		}

		/// <summary>Creates a symmetric encryptor object using the current key and initialization vector (IV).</summary>
		/// <returns>A symmetric encryptor object.</returns>
		// Token: 0x06000084 RID: 132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000084")]
		[Address(RVA = "0xFD8460", Offset = "0xFD7860", VA = "0x10FD8460", Slot = "20")]
		public override ICryptoTransform CreateEncryptor()
		{
			return null;
		}

		/// <summary>Creates a symmetric encryptor object using the specified key and initialization vector (IV).</summary>
		/// <param name="key">The secret key to use for the symmetric algorithm.</param>
		/// <param name="iv">The initialization vector to use for the symmetric algorithm.</param>
		/// <returns>A symmetric encryptor object.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="key" /> or <paramref name="iv" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="key" /> is invalid.</exception>
		// Token: 0x06000085 RID: 133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000085")]
		[Address(RVA = "0xFD8490", Offset = "0xFD7890", VA = "0x10FD8490", Slot = "21")]
		public override ICryptoTransform CreateEncryptor(byte[] key, byte[] iv)
		{
			return null;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000086")]
		[Address(RVA = "0xFD85A0", Offset = "0xFD79A0", VA = "0x10FD85A0", Slot = "5")]
		protected override void Dispose(bool disposing)
		{
		}

		/// <summary>Generates a random initialization vector (IV) to use for the symmetric algorithm.</summary>
		// Token: 0x06000087 RID: 135 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000087")]
		[Address(RVA = "0xFD86E0", Offset = "0xFD7AE0", VA = "0x10FD86E0", Slot = "25")]
		public override void GenerateIV()
		{
		}

		/// <summary>Generates a random key to use for the symmetric algorithm. </summary>
		// Token: 0x06000088 RID: 136 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000088")]
		[Address(RVA = "0xFD8710", Offset = "0xFD7B10", VA = "0x10FD8710", Slot = "24")]
		public override void GenerateKey()
		{
		}

		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400001E")]
		private RijndaelManaged m_rijndael;
	}
}
