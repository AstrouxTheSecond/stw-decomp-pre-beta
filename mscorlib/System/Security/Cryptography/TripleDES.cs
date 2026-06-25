using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents the base class for Triple Data Encryption Standard algorithms from which all <see cref="T:System.Security.Cryptography.TripleDES" /> implementations must derive.</summary>
	// Token: 0x020003D4 RID: 980
	[Token(Token = "0x20003D4")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class TripleDES : SymmetricAlgorithm
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.TripleDES" /> class.</summary>
		// Token: 0x0600200C RID: 8204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600200C")]
		[Address(RVA = "0xABF010", Offset = "0xABE410", VA = "0x10ABF010")]
		protected TripleDES()
		{
		}

		/// <summary>Gets or sets the secret key for the <see cref="T:System.Security.Cryptography.TripleDES" /> algorithm.</summary>
		/// <returns>The secret key for the <see cref="T:System.Security.Cryptography.TripleDES" /> algorithm.</returns>
		/// <exception cref="T:System.ArgumentNullException">An attempt was made to set the key to <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">An attempt was made to set a key whose length is invalid.  
		///  -or-  
		///  An attempt was made to set a weak key (see <see cref="M:System.Security.Cryptography.TripleDES.IsWeakKey(System.Byte[])" />).</exception>
		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x0600200D RID: 8205 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600200E RID: 8206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000460")]
		public override byte[] Key
		{
			[Token(Token = "0x600200D")]
			[Address(RVA = "0xABF0A0", Offset = "0xABE4A0", VA = "0x10ABF0A0", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x600200E")]
			[Address(RVA = "0xABF160", Offset = "0xABE560", VA = "0x10ABF160", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Creates an instance of a cryptographic object to perform the <see cref="T:System.Security.Cryptography.TripleDES" /> algorithm.</summary>
		/// <returns>An instance of a cryptographic object.</returns>
		// Token: 0x0600200F RID: 8207 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600200F")]
		[Address(RVA = "0xABEA90", Offset = "0xABDE90", VA = "0x10ABEA90")]
		public static TripleDES Create()
		{
			return null;
		}

		/// <summary>Determines whether the specified key is weak.</summary>
		/// <param name="rgbKey">The secret key to test for weakness.</param>
		/// <returns>
		///   <see langword="true" /> if the key is weak; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The size of the <paramref name="rgbKey" /> parameter is not valid.</exception>
		// Token: 0x06002010 RID: 8208 RVA: 0x00013E48 File Offset: 0x00012048
		[Token(Token = "0x6002010")]
		[Address(RVA = "0xABED10", Offset = "0xABE110", VA = "0x10ABED10")]
		public static bool IsWeakKey(byte[] rgbKey)
		{
			return default(bool);
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x00013E60 File Offset: 0x00012060
		[Token(Token = "0x6002011")]
		[Address(RVA = "0xABEB90", Offset = "0xABDF90", VA = "0x10ABEB90")]
		private static bool EqualBytes(byte[] rgbKey, int start1, int start2, int count)
		{
			return default(bool);
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x00013E78 File Offset: 0x00012078
		[Token(Token = "0x6002012")]
		[Address(RVA = "0xABECF0", Offset = "0xABE0F0", VA = "0x10ABECF0")]
		private static bool IsLegalKeySize(byte[] rgbKey)
		{
			return default(bool);
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002013")]
		[Address(RVA = "0xABEEE0", Offset = "0xABE2E0", VA = "0x10ABEEE0")]
		static TripleDES()
		{
		}

		// Token: 0x04001232 RID: 4658
		[Token(Token = "0x4001232")]
		private static KeySizes[] s_legalBlockSizes;

		// Token: 0x04001233 RID: 4659
		[Token(Token = "0x4001233")]
		private static KeySizes[] s_legalKeySizes;
	}
}
