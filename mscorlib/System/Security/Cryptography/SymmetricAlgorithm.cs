using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents the abstract base class from which all implementations of symmetric algorithms must inherit.</summary>
	// Token: 0x020003D3 RID: 979
	[Token(Token = "0x20003D3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class SymmetricAlgorithm : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.SymmetricAlgorithm" /> class.</summary>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The implementation of the class derived from the symmetric algorithm is not valid.</exception>
		// Token: 0x06001FF2 RID: 8178 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FF2")]
		[Address(RVA = "0xABC310", Offset = "0xABB710", VA = "0x10ABC310")]
		protected SymmetricAlgorithm()
		{
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Security.Cryptography.SymmetricAlgorithm" /> class.</summary>
		// Token: 0x06001FF3 RID: 8179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FF3")]
		[Address(RVA = "0xABC1E0", Offset = "0xABB5E0", VA = "0x10ABC1E0", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Security.Cryptography.SymmetricAlgorithm" /> class.</summary>
		// Token: 0x06001FF4 RID: 8180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FF4")]
		[Address(RVA = "0xABC040", Offset = "0xABB440", VA = "0x10ABC040")]
		public void Clear()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Security.Cryptography.SymmetricAlgorithm" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001FF5 RID: 8181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FF5")]
		[Address(RVA = "0xABC190", Offset = "0xABB590", VA = "0x10ABC190", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Gets or sets the block size, in bits, of the cryptographic operation.</summary>
		/// <returns>The block size, in bits.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The block size is invalid.</exception>
		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06001FF6 RID: 8182 RVA: 0x00013DB8 File Offset: 0x00011FB8
		// (set) Token: 0x06001FF7 RID: 8183 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000458")]
		public virtual int BlockSize
		{
			[Token(Token = "0x6001FF6")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "6")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6001FF7")]
			[Address(RVA = "0xABC4D0", Offset = "0xABB8D0", VA = "0x10ABC4D0", Slot = "7")]
			set
			{
			}
		}

		/// <summary>Gets or sets the feedback size, in bits, of the cryptographic operation.</summary>
		/// <returns>The feedback size in bits.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The feedback size is larger than the block size.</exception>
		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06001FF8 RID: 8184 RVA: 0x00013DD0 File Offset: 0x00011FD0
		[Token(Token = "0x17000459")]
		public virtual int FeedbackSize
		{
			[Token(Token = "0x6001FF8")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "8")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the initialization vector (<see cref="P:System.Security.Cryptography.SymmetricAlgorithm.IV" />) for the symmetric algorithm.</summary>
		/// <returns>The initialization vector.</returns>
		/// <exception cref="T:System.ArgumentNullException">An attempt was made to set the initialization vector to <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">An attempt was made to set the initialization vector to an invalid size.</exception>
		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06001FF9 RID: 8185 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001FFA RID: 8186 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700045A")]
		public virtual byte[] IV
		{
			[Token(Token = "0x6001FF9")]
			[Address(RVA = "0xABC340", Offset = "0xABB740", VA = "0x10ABC340", Slot = "9")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001FFA")]
			[Address(RVA = "0xABC630", Offset = "0xABBA30", VA = "0x10ABC630", Slot = "10")]
			set
			{
			}
		}

		/// <summary>Gets or sets the secret key for the symmetric algorithm.</summary>
		/// <returns>The secret key to use for the symmetric algorithm.</returns>
		/// <exception cref="T:System.ArgumentNullException">An attempt was made to set the key to <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The key size is invalid.</exception>
		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06001FFB RID: 8187 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001FFC RID: 8188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700045B")]
		public virtual byte[] Key
		{
			[Token(Token = "0x6001FFB")]
			[Address(RVA = "0xABC3D0", Offset = "0xABB7D0", VA = "0x10ABC3D0", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001FFC")]
			[Address(RVA = "0xABC790", Offset = "0xABBB90", VA = "0x10ABC790", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Gets the key sizes, in bits, that are supported by the symmetric algorithm.</summary>
		/// <returns>An array that contains the key sizes supported by the algorithm.</returns>
		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06001FFD RID: 8189 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700045C")]
		public virtual KeySizes[] LegalKeySizes
		{
			[Token(Token = "0x6001FFD")]
			[Address(RVA = "0xABC460", Offset = "0xABB860", VA = "0x10ABC460", Slot = "13")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the size, in bits, of the secret key used by the symmetric algorithm.</summary>
		/// <returns>The size, in bits, of the secret key used by the symmetric algorithm.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The key size is not valid.</exception>
		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06001FFE RID: 8190 RVA: 0x00013DE8 File Offset: 0x00011FE8
		// (set) Token: 0x06001FFF RID: 8191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700045D")]
		public virtual int KeySize
		{
			[Token(Token = "0x6001FFE")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "14")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6001FFF")]
			[Address(RVA = "0xABC710", Offset = "0xABBB10", VA = "0x10ABC710", Slot = "15")]
			set
			{
			}
		}

		/// <summary>Gets or sets the mode for operation of the symmetric algorithm.</summary>
		/// <returns>The mode for operation of the symmetric algorithm. The default is <see cref="F:System.Security.Cryptography.CipherMode.CBC" />.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The cipher mode is not one of the <see cref="T:System.Security.Cryptography.CipherMode" /> values.</exception>
		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06002000 RID: 8192 RVA: 0x00013E00 File Offset: 0x00012000
		// (set) Token: 0x06002001 RID: 8193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700045E")]
		public virtual CipherMode Mode
		{
			[Token(Token = "0x6002000")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0", Slot = "16")]
			get
			{
				return (CipherMode)0;
			}
			[Token(Token = "0x6002001")]
			[Address(RVA = "0xABC890", Offset = "0xABBC90", VA = "0x10ABC890", Slot = "17")]
			set
			{
			}
		}

		/// <summary>Gets or sets the padding mode used in the symmetric algorithm.</summary>
		/// <returns>The padding mode used in the symmetric algorithm. The default is <see cref="F:System.Security.Cryptography.PaddingMode.PKCS7" />.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The padding mode is not one of the <see cref="T:System.Security.Cryptography.PaddingMode" /> values.</exception>
		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06002002 RID: 8194 RVA: 0x00013E18 File Offset: 0x00012018
		// (set) Token: 0x06002003 RID: 8195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700045F")]
		public virtual PaddingMode Padding
		{
			[Token(Token = "0x6002002")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220", Slot = "18")]
			get
			{
				return (PaddingMode)0;
			}
			[Token(Token = "0x6002003")]
			[Address(RVA = "0xABC900", Offset = "0xABBD00", VA = "0x10ABC900", Slot = "19")]
			set
			{
			}
		}

		/// <summary>Determines whether the specified key size is valid for the current algorithm.</summary>
		/// <param name="bitLength">The length, in bits, to check for a valid key size.</param>
		/// <returns>
		///   <see langword="true" /> if the specified key size is valid for the current algorithm; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002004 RID: 8196 RVA: 0x00013E30 File Offset: 0x00012030
		[Token(Token = "0x6002004")]
		[Address(RVA = "0xABC250", Offset = "0xABB650", VA = "0x10ABC250")]
		public bool ValidKeySize(int bitLength)
		{
			return default(bool);
		}

		/// <summary>Creates the specified cryptographic object used to perform the symmetric algorithm.</summary>
		/// <param name="algName">The name of the specific implementation of the <see cref="T:System.Security.Cryptography.SymmetricAlgorithm" /> class to use.</param>
		/// <returns>A cryptographic object used to perform the symmetric algorithm.</returns>
		// Token: 0x06002005 RID: 8197 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002005")]
		[Address(RVA = "0xABC120", Offset = "0xABB520", VA = "0x10ABC120")]
		public static SymmetricAlgorithm Create(string algName)
		{
			return null;
		}

		/// <summary>Creates a symmetric encryptor object with the current <see cref="P:System.Security.Cryptography.SymmetricAlgorithm.Key" /> property and initialization vector (<see cref="P:System.Security.Cryptography.SymmetricAlgorithm.IV" />).</summary>
		/// <returns>A symmetric encryptor object.</returns>
		// Token: 0x06002006 RID: 8198 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002006")]
		[Address(RVA = "0xABC0D0", Offset = "0xABB4D0", VA = "0x10ABC0D0", Slot = "20")]
		public virtual ICryptoTransform CreateEncryptor()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, creates a symmetric encryptor object with the specified <see cref="P:System.Security.Cryptography.SymmetricAlgorithm.Key" /> property and initialization vector (<see cref="P:System.Security.Cryptography.SymmetricAlgorithm.IV" />).</summary>
		/// <param name="rgbKey">The secret key to use for the symmetric algorithm.</param>
		/// <param name="rgbIV">The initialization vector to use for the symmetric algorithm.</param>
		/// <returns>A symmetric encryptor object.</returns>
		// Token: 0x06002007 RID: 8199
		[Token(Token = "0x6002007")]
		[Address(Slot = "21")]
		public abstract ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV);

		/// <summary>Creates a symmetric decryptor object with the current <see cref="P:System.Security.Cryptography.SymmetricAlgorithm.Key" /> property and initialization vector (<see cref="P:System.Security.Cryptography.SymmetricAlgorithm.IV" />).</summary>
		/// <returns>A symmetric decryptor object.</returns>
		// Token: 0x06002008 RID: 8200 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002008")]
		[Address(RVA = "0xABC080", Offset = "0xABB480", VA = "0x10ABC080", Slot = "22")]
		public virtual ICryptoTransform CreateDecryptor()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, creates a symmetric decryptor object with the specified <see cref="P:System.Security.Cryptography.SymmetricAlgorithm.Key" /> property and initialization vector (<see cref="P:System.Security.Cryptography.SymmetricAlgorithm.IV" />).</summary>
		/// <param name="rgbKey">The secret key to use for the symmetric algorithm.</param>
		/// <param name="rgbIV">The initialization vector to use for the symmetric algorithm.</param>
		/// <returns>A symmetric decryptor object.</returns>
		// Token: 0x06002009 RID: 8201
		[Token(Token = "0x6002009")]
		[Address(Slot = "23")]
		public abstract ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV);

		/// <summary>When overridden in a derived class, generates a random key (<see cref="P:System.Security.Cryptography.SymmetricAlgorithm.Key" />) to use for the algorithm.</summary>
		// Token: 0x0600200A RID: 8202
		[Token(Token = "0x600200A")]
		[Address(Slot = "24")]
		public abstract void GenerateKey();

		/// <summary>When overridden in a derived class, generates a random initialization vector (<see cref="P:System.Security.Cryptography.SymmetricAlgorithm.IV" />) to use for the algorithm.</summary>
		// Token: 0x0600200B RID: 8203
		[Token(Token = "0x600200B")]
		[Address(Slot = "25")]
		public abstract void GenerateIV();

		/// <summary>Represents the block size, in bits, of the cryptographic operation.</summary>
		// Token: 0x04001229 RID: 4649
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001229")]
		protected int BlockSizeValue;

		/// <summary>Represents the feedback size, in bits, of the cryptographic operation.</summary>
		// Token: 0x0400122A RID: 4650
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400122A")]
		protected int FeedbackSizeValue;

		/// <summary>Represents the initialization vector (<see cref="P:System.Security.Cryptography.SymmetricAlgorithm.IV" />) for the symmetric algorithm.</summary>
		// Token: 0x0400122B RID: 4651
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400122B")]
		protected byte[] IVValue;

		/// <summary>Represents the secret key for the symmetric algorithm.</summary>
		// Token: 0x0400122C RID: 4652
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400122C")]
		protected byte[] KeyValue;

		/// <summary>Specifies the block sizes, in bits, that are supported by the symmetric algorithm.</summary>
		// Token: 0x0400122D RID: 4653
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400122D")]
		protected KeySizes[] LegalBlockSizesValue;

		/// <summary>Specifies the key sizes, in bits, that are supported by the symmetric algorithm.</summary>
		// Token: 0x0400122E RID: 4654
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400122E")]
		protected KeySizes[] LegalKeySizesValue;

		/// <summary>Represents the size, in bits, of the secret key used by the symmetric algorithm.</summary>
		// Token: 0x0400122F RID: 4655
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400122F")]
		protected int KeySizeValue;

		/// <summary>Represents the cipher mode used in the symmetric algorithm.</summary>
		// Token: 0x04001230 RID: 4656
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001230")]
		protected CipherMode ModeValue;

		/// <summary>Represents the padding mode used in the symmetric algorithm.</summary>
		// Token: 0x04001231 RID: 4657
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001231")]
		protected PaddingMode PaddingValue;
	}
}
