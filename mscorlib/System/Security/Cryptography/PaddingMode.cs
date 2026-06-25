using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Specifies the type of padding to apply when the message data block is shorter than the full number of bytes needed for a cryptographic operation.</summary>
	// Token: 0x0200039A RID: 922
	[Token(Token = "0x200039A")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum PaddingMode
	{
		/// <summary>No padding is done.</summary>
		// Token: 0x04001177 RID: 4471
		[Token(Token = "0x4001177")]
		None = 1,
		/// <summary>The PKCS #7 padding string consists of a sequence of bytes, each of which is equal to the total number of padding bytes added.</summary>
		// Token: 0x04001178 RID: 4472
		[Token(Token = "0x4001178")]
		PKCS7,
		/// <summary>The padding string consists of bytes set to zero.</summary>
		// Token: 0x04001179 RID: 4473
		[Token(Token = "0x4001179")]
		Zeros,
		/// <summary>The ANSIX923 padding string consists of a sequence of bytes filled with zeros before the length.</summary>
		// Token: 0x0400117A RID: 4474
		[Token(Token = "0x400117A")]
		ANSIX923,
		/// <summary>The ISO10126 padding string consists of random data before the length.</summary>
		// Token: 0x0400117B RID: 4475
		[Token(Token = "0x400117B")]
		ISO10126
	}
}
