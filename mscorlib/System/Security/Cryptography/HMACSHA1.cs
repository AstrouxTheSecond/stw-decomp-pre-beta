using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes a Hash-based Message Authentication Code (HMAC) using the <see cref="T:System.Security.Cryptography.SHA1" /> hash function.</summary>
	// Token: 0x020003AF RID: 943
	[Token(Token = "0x20003AF")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class HMACSHA1 : HMAC
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HMACSHA1" /> class with a randomly generated key.</summary>
		// Token: 0x06001F28 RID: 7976 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F28")]
		[Address(RVA = "0x9C9900", Offset = "0x9C8D00", VA = "0x109C9900")]
		public HMACSHA1()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HMACSHA1" /> class with the specified key data.</summary>
		/// <param name="key">The secret key for <see cref="T:System.Security.Cryptography.HMACSHA1" /> encryption. The key can be any length, but if it is more than 64 bytes long it is hashed (using SHA-1) to derive a 64-byte key. Therefore, the recommended size of the secret key is 64 bytes.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001F29 RID: 7977 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F29")]
		[Address(RVA = "0x9C9870", Offset = "0x9C8C70", VA = "0x109C9870")]
		public HMACSHA1(byte[] key)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HMACSHA1" /> class with the specified key data and a value that specifies whether to use the managed version of the SHA1 algorithm.</summary>
		/// <param name="key">The secret key for <see cref="T:System.Security.Cryptography.HMACSHA1" /> encryption. The key can be any length, but if it is more than 64 bytes long, it is hashed (using SHA-1) to derive a 64-byte key. Therefore, the recommended size of the secret key is 64 bytes.</param>
		/// <param name="useManagedSha1">
		///   <see langword="true" /> to use the managed implementation of the SHA1 algorithm (the <see cref="T:System.Security.Cryptography.SHA1Managed" /> class); <see langword="false" /> to use the unmanaged implementation (the <see cref="T:System.Security.Cryptography.SHA1CryptoServiceProvider" /> class).</param>
		// Token: 0x06001F2A RID: 7978 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F2A")]
		[Address(RVA = "0x9C9870", Offset = "0x9C8C70", VA = "0x109C9870")]
		public HMACSHA1(byte[] key, bool useManagedSha1)
		{
		}
	}
}
