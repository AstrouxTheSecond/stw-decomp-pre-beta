using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents the base class for the Data Encryption Standard (DES) algorithm from which all <see cref="T:System.Security.Cryptography.DES" /> implementations must derive.</summary>
	// Token: 0x020003A5 RID: 933
	[Token(Token = "0x20003A5")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class DES : SymmetricAlgorithm
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.DES" /> class.</summary>
		// Token: 0x06001EF1 RID: 7921 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EF1")]
		[Address(RVA = "0x9C8580", Offset = "0x9C7980", VA = "0x109C8580")]
		protected DES()
		{
		}

		/// <summary>Gets or sets the secret key for the Data Encryption Standard (<see cref="T:System.Security.Cryptography.DES" />) algorithm.</summary>
		/// <returns>The secret key for the <see cref="T:System.Security.Cryptography.DES" /> algorithm.</returns>
		/// <exception cref="T:System.ArgumentNullException">An attempt was made to set the key to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">An attempt was made to set a key whose length is not equal to <see cref="F:System.Security.Cryptography.SymmetricAlgorithm.BlockSizeValue" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">An attempt was made to set a weak key (see <see cref="M:System.Security.Cryptography.DES.IsWeakKey(System.Byte[])" />) or a semi-weak key (see <see cref="M:System.Security.Cryptography.DES.IsSemiWeakKey(System.Byte[])" />).</exception>
		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06001EF2 RID: 7922 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001EF3 RID: 7923 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000437")]
		public override byte[] Key
		{
			[Token(Token = "0x6001EF2")]
			[Address(RVA = "0x9C8600", Offset = "0x9C7A00", VA = "0x109C8600", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001EF3")]
			[Address(RVA = "0x9C86F0", Offset = "0x9C7AF0", VA = "0x109C86F0", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Creates an instance of a cryptographic object to perform the Data Encryption Standard (<see cref="T:System.Security.Cryptography.DES" />) algorithm.</summary>
		/// <returns>A cryptographic object.</returns>
		// Token: 0x06001EF4 RID: 7924 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001EF4")]
		[Address(RVA = "0x9C7FE0", Offset = "0x9C73E0", VA = "0x109C7FE0")]
		public static DES Create()
		{
			return null;
		}

		/// <summary>Determines whether the specified key is weak.</summary>
		/// <param name="rgbKey">The secret key to test for weakness.</param>
		/// <returns>
		///   <see langword="true" /> if the key is weak; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The size of the <paramref name="rgbKey" /> parameter is not valid.</exception>
		// Token: 0x06001EF5 RID: 7925 RVA: 0x000137D0 File Offset: 0x000119D0
		[Token(Token = "0x6001EF5")]
		[Address(RVA = "0x9C81D0", Offset = "0x9C75D0", VA = "0x109C81D0")]
		public static bool IsWeakKey(byte[] rgbKey)
		{
			return default(bool);
		}

		/// <summary>Determines whether the specified key is semi-weak.</summary>
		/// <param name="rgbKey">The secret key to test for semi-weakness.</param>
		/// <returns>
		///   <see langword="true" /> if the key is semi-weak; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The size of the <paramref name="rgbKey" /> parameter is not valid.</exception>
		// Token: 0x06001EF6 RID: 7926 RVA: 0x000137E8 File Offset: 0x000119E8
		[Token(Token = "0x6001EF6")]
		[Address(RVA = "0x9C8040", Offset = "0x9C7440", VA = "0x109C8040")]
		public static bool IsSemiWeakKey(byte[] rgbKey)
		{
			return default(bool);
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x00013800 File Offset: 0x00011A00
		[Token(Token = "0x6001EF7")]
		[Address(RVA = "0x9C8020", Offset = "0x9C7420", VA = "0x109C8020")]
		private static bool IsLegalKeySize(byte[] rgbKey)
		{
			return default(bool);
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x00013818 File Offset: 0x00011A18
		[Token(Token = "0x6001EF8")]
		[Address(RVA = "0x9C82D0", Offset = "0x9C76D0", VA = "0x109C82D0")]
		private static ulong QuadWordFromBigEndian(byte[] block)
		{
			return 0UL;
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001EF9")]
		[Address(RVA = "0x9C8440", Offset = "0x9C7840", VA = "0x109C8440")]
		static DES()
		{
		}

		// Token: 0x040011B9 RID: 4537
		[Token(Token = "0x40011B9")]
		private static KeySizes[] s_legalBlockSizes;

		// Token: 0x040011BA RID: 4538
		[Token(Token = "0x40011BA")]
		private static KeySizes[] s_legalKeySizes;
	}
}
