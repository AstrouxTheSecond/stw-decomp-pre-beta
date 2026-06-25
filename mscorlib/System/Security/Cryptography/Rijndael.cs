using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents the base class from which all implementations of the <see cref="T:System.Security.Cryptography.Rijndael" /> symmetric encryption algorithm must inherit.</summary>
	// Token: 0x020003BB RID: 955
	[Token(Token = "0x20003BB")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class Rijndael : SymmetricAlgorithm
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Security.Cryptography.Rijndael" />.</summary>
		// Token: 0x06001F64 RID: 8036 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F64")]
		[Address(RVA = "0xAB2240", Offset = "0xAB1640", VA = "0x10AB2240")]
		protected Rijndael()
		{
		}

		// Token: 0x06001F65 RID: 8037 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001F65")]
		[Address(RVA = "0xAB2110", Offset = "0xAB1510", VA = "0x10AB2110")]
		static Rijndael()
		{
		}

		// Token: 0x040011E1 RID: 4577
		[Token(Token = "0x40011E1")]
		private static KeySizes[] s_legalBlockSizes;

		// Token: 0x040011E2 RID: 4578
		[Token(Token = "0x40011E2")]
		private static KeySizes[] s_legalKeySizes;
	}
}
