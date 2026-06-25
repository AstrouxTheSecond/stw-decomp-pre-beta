using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents the abstract base class from which all implementations of the Advanced Encryption Standard (AES) must inherit.</summary>
	// Token: 0x02000395 RID: 917
	[Token(Token = "0x2000395")]
	[Attribute(Name = "TypeForwardedFromAttribute", RVA = "0x225D0", Offset = "0x219D0")]
	public abstract class Aes : SymmetricAlgorithm
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Aes" /> class.</summary>
		// Token: 0x06001EB3 RID: 7859 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EB3")]
		[Address(RVA = "0x9C2830", Offset = "0x9C1C30", VA = "0x109C2830")]
		protected Aes()
		{
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001EB4")]
		[Address(RVA = "0x9C26F0", Offset = "0x9C1AF0", VA = "0x109C26F0")]
		static Aes()
		{
		}

		// Token: 0x0400116C RID: 4460
		[Token(Token = "0x400116C")]
		private static KeySizes[] s_legalBlockSizes;

		// Token: 0x0400116D RID: 4461
		[Token(Token = "0x400116D")]
		private static KeySizes[] s_legalKeySizes;
	}
}
