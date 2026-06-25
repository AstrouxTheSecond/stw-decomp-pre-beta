using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Specifies the mode of a cryptographic stream.</summary>
	// Token: 0x020003A0 RID: 928
	[Token(Token = "0x20003A0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum CryptoStreamMode
	{
		/// <summary>Read access to a cryptographic stream.</summary>
		// Token: 0x0400118F RID: 4495
		[Token(Token = "0x400118F")]
		Read,
		/// <summary>Write access to a cryptographic stream.</summary>
		// Token: 0x04001190 RID: 4496
		[Token(Token = "0x4001190")]
		Write
	}
}
