using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents the base class from which all implementations of the <see cref="T:System.Security.Cryptography.RC2" /> algorithm must derive.</summary>
	// Token: 0x020003B9 RID: 953
	[Token(Token = "0x20003B9")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class RC2 : SymmetricAlgorithm
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Security.Cryptography.RC2" />.</summary>
		// Token: 0x06001F57 RID: 8023 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F57")]
		[Address(RVA = "0x9CE600", Offset = "0x9CDA00", VA = "0x109CE600")]
		protected RC2()
		{
		}

		/// <summary>Gets or sets the effective size of the secret key used by the <see cref="T:System.Security.Cryptography.RC2" /> algorithm in bits.</summary>
		/// <returns>The effective key size used by the <see cref="T:System.Security.Cryptography.RC2" /> algorithm.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The effective key size is invalid.</exception>
		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001F58 RID: 8024 RVA: 0x00013998 File Offset: 0x00011B98
		[Token(Token = "0x1700044B")]
		public virtual int EffectiveKeySize
		{
			[Token(Token = "0x6001F58")]
			[Address(RVA = "0x9CE680", Offset = "0x9CDA80", VA = "0x109CE680", Slot = "26")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the size of the secret key used by the <see cref="T:System.Security.Cryptography.RC2" /> algorithm in bits.</summary>
		/// <returns>The size of the secret key used by the <see cref="T:System.Security.Cryptography.RC2" /> algorithm.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The value for the RC2 key size is less than the effective key size value.</exception>
		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06001F59 RID: 8025 RVA: 0x000139B0 File Offset: 0x00011BB0
		// (set) Token: 0x06001F5A RID: 8026 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700044C")]
		public override int KeySize
		{
			[Token(Token = "0x6001F59")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "14")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6001F5A")]
			[Address(RVA = "0x9CE6A0", Offset = "0x9CDAA0", VA = "0x109CE6A0", Slot = "15")]
			set
			{
			}
		}

		/// <summary>Creates an instance of a cryptographic object to perform the <see cref="T:System.Security.Cryptography.RC2" /> algorithm.</summary>
		/// <returns>An instance of a cryptographic object.</returns>
		/// <exception cref="T:System.Reflection.TargetInvocationException">The algorithm was used with Federal Information Processing Standards (FIPS) mode enabled, but is not FIPS compatible.</exception>
		// Token: 0x06001F5B RID: 8027 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001F5B")]
		[Address(RVA = "0x9CE480", Offset = "0x9CD880", VA = "0x109CE480")]
		public static RC2 Create()
		{
			return null;
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001F5C")]
		[Address(RVA = "0x9CE4C0", Offset = "0x9CD8C0", VA = "0x109CE4C0")]
		static RC2()
		{
		}

		/// <summary>Represents the effective size of the secret key used by the <see cref="T:System.Security.Cryptography.RC2" /> algorithm in bits.</summary>
		// Token: 0x040011DC RID: 4572
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40011DC")]
		protected int EffectiveKeySizeValue;

		// Token: 0x040011DD RID: 4573
		[Token(Token = "0x40011DD")]
		private static KeySizes[] s_legalBlockSizes;

		// Token: 0x040011DE RID: 4574
		[Token(Token = "0x40011DE")]
		private static KeySizes[] s_legalKeySizes;
	}
}
