using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes the <see cref="T:System.Security.Cryptography.SHA1" /> hash value for the input data using the implementation provided by the cryptographic service provider (CSP). This class cannot be inherited.</summary>
	// Token: 0x020003E0 RID: 992
	[Token(Token = "0x20003E0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class SHA1CryptoServiceProvider : SHA1
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.SHA1CryptoServiceProvider" /> class.</summary>
		// Token: 0x06002064 RID: 8292 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002064")]
		[Address(RVA = "0xAB24E0", Offset = "0xAB18E0", VA = "0x10AB24E0")]
		public SHA1CryptoServiceProvider()
		{
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002065")]
		[Address(RVA = "0x9CB620", Offset = "0x9CAA20", VA = "0x109CB620", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002066")]
		[Address(RVA = "0xAB22D0", Offset = "0xAB16D0", VA = "0x10AB22D0", Slot = "15")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x06002067 RID: 8295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002067")]
		[Address(RVA = "0xAB22E0", Offset = "0xAB16E0", VA = "0x10AB22E0", Slot = "17")]
		protected override void HashCore(byte[] rgb, int ibStart, int cbSize)
		{
		}

		// Token: 0x06002068 RID: 8296 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002068")]
		[Address(RVA = "0xAB23E0", Offset = "0xAB17E0", VA = "0x10AB23E0", Slot = "18")]
		protected override byte[] HashFinal()
		{
			return null;
		}

		/// <summary>Initializes an instance of <see cref="T:System.Security.Cryptography.SHA1CryptoServiceProvider" />.</summary>
		// Token: 0x06002069 RID: 8297 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002069")]
		[Address(RVA = "0xAB24B0", Offset = "0xAB18B0", VA = "0x10AB24B0", Slot = "16")]
		public override void Initialize()
		{
		}

		// Token: 0x0400125D RID: 4701
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400125D")]
		private SHA1Internal sha;
	}
}
