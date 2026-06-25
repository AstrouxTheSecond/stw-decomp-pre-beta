using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes the <see cref="T:System.Security.Cryptography.SHA512" /> hash for the input data.</summary>
	// Token: 0x020003CA RID: 970
	[Token(Token = "0x20003CA")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class SHA512 : HashAlgorithm
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Security.Cryptography.SHA512" />.</summary>
		// Token: 0x06001FD4 RID: 8148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FD4")]
		[Address(RVA = "0xAB7FA0", Offset = "0xAB73A0", VA = "0x10AB7FA0")]
		protected SHA512()
		{
		}

		/// <summary>Creates an instance of the default implementation of <see cref="T:System.Security.Cryptography.SHA512" />.</summary>
		/// <returns>A new instance of <see cref="T:System.Security.Cryptography.SHA512" />.</returns>
		/// <exception cref="T:System.Reflection.TargetInvocationException">The algorithm was used with Federal Information Processing Standards (FIPS) mode enabled, but is not FIPS compatible.</exception>
		// Token: 0x06001FD5 RID: 8149 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001FD5")]
		[Address(RVA = "0xAB7EB0", Offset = "0xAB72B0", VA = "0x10AB7EB0")]
		public static SHA512 Create()
		{
			return null;
		}
	}
}
