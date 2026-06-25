using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes a Hash-based Message Authentication Code (HMAC) by using the <see cref="T:System.Security.Cryptography.RIPEMD160" /> hash function.</summary>
	// Token: 0x020003AE RID: 942
	[Token(Token = "0x20003AE")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class HMACRIPEMD160 : HMAC
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HMACRIPEMD160" /> class with a randomly generated 64-byte key.</summary>
		// Token: 0x06001F26 RID: 7974 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F26")]
		[Address(RVA = "0x9C9740", Offset = "0x9C8B40", VA = "0x109C9740")]
		public HMACRIPEMD160()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HMACRIPEMD160" /> class with the specified key data.</summary>
		/// <param name="key">The secret key for <see cref="T:System.Security.Cryptography.HMACRIPEMD160" /> encryption. The key can be any length, but if it is more than 64 bytes long it is hashed (using SHA-1) to derive a 64-byte key. Therefore, the recommended size of the secret key is 64 bytes.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001F27 RID: 7975 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F27")]
		[Address(RVA = "0x9C97E0", Offset = "0x9C8BE0", VA = "0x109C97E0")]
		public HMACRIPEMD160(byte[] key)
		{
		}
	}
}
