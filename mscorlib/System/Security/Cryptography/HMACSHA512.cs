using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes a Hash-based Message Authentication Code (HMAC) using the <see cref="T:System.Security.Cryptography.SHA512" /> hash function.</summary>
	// Token: 0x020003B2 RID: 946
	[Token(Token = "0x20003B2")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class HMACSHA512 : HMAC
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HMACSHA512" /> class with a randomly generated key.</summary>
		// Token: 0x06001F30 RID: 7984 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F30")]
		[Address(RVA = "0x9C9D10", Offset = "0x9C9110", VA = "0x109C9D10")]
		public HMACSHA512()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.HMACSHA512" /> class with the specified key data.</summary>
		/// <param name="key">The secret key for <see cref="T:System.Security.Cryptography.HMACSHA512" /> encryption. The key can be any length. However, the recommended size is 128 bytes. If the key is more than 128 bytes long, it is hashed (using SHA-512) to derive a 128-byte key. If it is less than 128 bytes long, it is padded to 128 bytes.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001F31 RID: 7985 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F31")]
		[Address(RVA = "0x9C9C60", Offset = "0x9C9060", VA = "0x109C9C60")]
		public HMACSHA512(byte[] key)
		{
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001F32 RID: 7986 RVA: 0x000138D8 File Offset: 0x00011AD8
		[Token(Token = "0x17000440")]
		private int BlockSize
		{
			[Token(Token = "0x6001F32")]
			[Address(RVA = "0x9C9C40", Offset = "0x9C9040", VA = "0x109C9C40")]
			get
			{
				return 0;
			}
		}

		// Token: 0x040011D1 RID: 4561
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40011D1")]
		private bool m_useLegacyBlockSize;
	}
}
