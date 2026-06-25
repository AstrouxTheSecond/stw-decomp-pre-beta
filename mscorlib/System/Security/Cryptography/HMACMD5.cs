using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes a Hash-based Message Authentication Code (HMAC) by using the <see cref="T:System.Security.Cryptography.MD5" /> hash function.</summary>
	// Token: 0x020003AD RID: 941
	[Token(Token = "0x20003AD")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class HMACMD5 : HMAC
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HMACMD5" /> class by using a randomly generated key.</summary>
		// Token: 0x06001F24 RID: 7972 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F24")]
		[Address(RVA = "0x9C96A0", Offset = "0x9C8AA0", VA = "0x109C96A0")]
		public HMACMD5()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HMACMD5" /> class by using the specified key.</summary>
		/// <param name="key">The secret key for <see cref="T:System.Security.Cryptography.HMACMD5" /> encryption. The key can be any length, but if it is more than 64 bytes long it will be hashed (using SHA-1) to derive a 64-byte key. Therefore, the recommended size of the secret key is 64 bytes.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001F25 RID: 7973 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F25")]
		[Address(RVA = "0x9C9610", Offset = "0x9C8A10", VA = "0x109C9610")]
		public HMACMD5(byte[] key)
		{
		}
	}
}
