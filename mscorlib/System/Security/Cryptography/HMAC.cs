using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents the abstract class from which all implementations of Hash-based Message Authentication Code (HMAC) must derive.</summary>
	// Token: 0x020003AC RID: 940
	[Token(Token = "0x20003AC")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class HMAC : KeyedHashAlgorithm
	{
		/// <summary>Gets or sets the block size to use in the hash value.</summary>
		/// <returns>The block size to use in the hash value.</returns>
		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06001F18 RID: 7960 RVA: 0x000138A8 File Offset: 0x00011AA8
		// (set) Token: 0x06001F19 RID: 7961 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700043D")]
		protected int BlockSizeValue
		{
			[Token(Token = "0x6001F18")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6001F19")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			set
			{
			}
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F1A")]
		[Address(RVA = "0x9CA230", Offset = "0x9C9630", VA = "0x109CA230")]
		private void UpdateIOPadBuffers()
		{
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F1B")]
		[Address(RVA = "0x9CA060", Offset = "0x9C9460", VA = "0x109CA060")]
		internal void InitializeKey(byte[] key)
		{
		}

		/// <summary>Gets or sets the key to use in the hash algorithm.</summary>
		/// <returns>The key to use in the hash algorithm.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">An attempt is made to change the <see cref="P:System.Security.Cryptography.HMAC.Key" /> property after hashing has begun.</exception>
		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06001F1C RID: 7964 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001F1D RID: 7965 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700043E")]
		public override byte[] Key
		{
			[Token(Token = "0x6001F1C")]
			[Address(RVA = "0x9CA360", Offset = "0x9C9760", VA = "0x109CA360", Slot = "19")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001F1D")]
			[Address(RVA = "0x9CA3D0", Offset = "0x9C97D0", VA = "0x109CA3D0", Slot = "20")]
			set
			{
			}
		}

		/// <summary>Creates an instance of the default implementation of a Hash-based Message Authentication Code (HMAC).</summary>
		/// <returns>A new SHA-1 instance, unless the default settings have been changed by using the &lt;cryptoClass&gt; element.</returns>
		// Token: 0x06001F1E RID: 7966 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001F1E")]
		[Address(RVA = "0x9C9DD0", Offset = "0x9C91D0", VA = "0x109C9DD0")]
		public static HMAC Create()
		{
			return null;
		}

		/// <summary>Initializes an instance of the default implementation of <see cref="T:System.Security.Cryptography.HMAC" />.</summary>
		// Token: 0x06001F1F RID: 7967 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F1F")]
		[Address(RVA = "0x9CA1E0", Offset = "0x9C95E0", VA = "0x109CA1E0", Slot = "16")]
		public override void Initialize()
		{
		}

		/// <summary>When overridden in a derived class, routes data written to the object into the default <see cref="T:System.Security.Cryptography.HMAC" /> hash algorithm for computing the hash value.</summary>
		/// <param name="rgb">The input data.</param>
		/// <param name="ib">The offset into the byte array from which to begin using data.</param>
		/// <param name="cb">The number of bytes in the array to use as data.</param>
		// Token: 0x06001F20 RID: 7968 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F20")]
		[Address(RVA = "0x9C9EE0", Offset = "0x9C92E0", VA = "0x109C9EE0", Slot = "17")]
		protected override void HashCore(byte[] rgb, int ib, int cb)
		{
		}

		/// <summary>When overridden in a derived class, finalizes the hash computation after the last data is processed by the cryptographic stream object.</summary>
		/// <returns>The computed hash code in a byte array.</returns>
		// Token: 0x06001F21 RID: 7969 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001F21")]
		[Address(RVA = "0x9C9F40", Offset = "0x9C9340", VA = "0x109C9F40", Slot = "18")]
		protected override byte[] HashFinal()
		{
			return null;
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Security.Cryptography.HMAC" /> class when a key change is legitimate and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001F22 RID: 7970 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F22")]
		[Address(RVA = "0x9C9E10", Offset = "0x9C9210", VA = "0x109C9E10", Slot = "15")]
		protected override void Dispose(bool disposing)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HMAC" /> class.</summary>
		// Token: 0x06001F23 RID: 7971 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F23")]
		[Address(RVA = "0x9CA340", Offset = "0x9C9740", VA = "0x109CA340")]
		protected HMAC()
		{
		}

		// Token: 0x040011C9 RID: 4553
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40011C9")]
		private int blockSizeValue;

		// Token: 0x040011CA RID: 4554
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40011CA")]
		internal string m_hashName;

		// Token: 0x040011CB RID: 4555
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40011CB")]
		internal HashAlgorithm m_hash1;

		// Token: 0x040011CC RID: 4556
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40011CC")]
		internal HashAlgorithm m_hash2;

		// Token: 0x040011CD RID: 4557
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40011CD")]
		private byte[] m_inner;

		// Token: 0x040011CE RID: 4558
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40011CE")]
		private byte[] m_outer;

		// Token: 0x040011CF RID: 4559
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40011CF")]
		private bool m_hashing;
	}
}
