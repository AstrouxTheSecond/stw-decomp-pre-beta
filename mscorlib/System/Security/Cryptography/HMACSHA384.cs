using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes a Hash-based Message Authentication Code (HMAC) using the <see cref="T:System.Security.Cryptography.SHA384" /> hash function.</summary>
	// Token: 0x020003B1 RID: 945
	[Token(Token = "0x20003B1")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class HMACSHA384 : HMAC
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HMACSHA384" /> class by using a randomly generated key.</summary>
		// Token: 0x06001F2D RID: 7981 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F2D")]
		[Address(RVA = "0x9C9B80", Offset = "0x9C8F80", VA = "0x109C9B80")]
		public HMACSHA384()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HMACSHA384" /> class by using the specified key data.</summary>
		/// <param name="key">The secret key for <see cref="T:System.Security.Cryptography.HMACSHA384" /> encryption. The key can be any length. However, the recommended size is 128 bytes. If the key is more than 128 bytes long, it is hashed (using SHA-384) to derive a 128-byte key. If it is less than 128 bytes long, it is padded to 128 bytes.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001F2E RID: 7982 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F2E")]
		[Address(RVA = "0x9C9AD0", Offset = "0x9C8ED0", VA = "0x109C9AD0")]
		public HMACSHA384(byte[] key)
		{
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06001F2F RID: 7983 RVA: 0x000138C0 File Offset: 0x00011AC0
		[Token(Token = "0x1700043F")]
		private int BlockSize
		{
			[Token(Token = "0x6001F2F")]
			[Address(RVA = "0x9C9C40", Offset = "0x9C9040", VA = "0x109C9C40")]
			get
			{
				return 0;
			}
		}

		// Token: 0x040011D0 RID: 4560
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40011D0")]
		private bool m_useLegacyBlockSize;
	}
}
