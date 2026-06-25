using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes a Hash-based Message Authentication Code (HMAC) by using the <see cref="T:System.Security.Cryptography.SHA256" /> hash function.</summary>
	// Token: 0x020003B0 RID: 944
	[Token(Token = "0x20003B0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class HMACSHA256 : HMAC
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HMACSHA256" /> class with a randomly generated key.</summary>
		// Token: 0x06001F2B RID: 7979 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F2B")]
		[Address(RVA = "0x9C9A30", Offset = "0x9C8E30", VA = "0x109C9A30")]
		public HMACSHA256()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HMACSHA256" /> class with the specified key data.</summary>
		/// <param name="key">The secret key for <see cref="T:System.Security.Cryptography.HMACSHA256" /> encryption. The key can be any length. However, the recommended size is 64 bytes. If the key is more than 64 bytes long, it is hashed (using SHA-256) to derive a 64-byte key. If it is less than 64 bytes long, it is padded to 64 bytes.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001F2C RID: 7980 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F2C")]
		[Address(RVA = "0x9C99A0", Offset = "0x9C8DA0", VA = "0x109C99A0")]
		public HMACSHA256(byte[] key)
		{
		}
	}
}
