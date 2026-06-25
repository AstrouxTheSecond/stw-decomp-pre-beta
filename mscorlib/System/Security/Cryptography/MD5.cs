using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents the abstract class from which all implementations of the <see cref="T:System.Security.Cryptography.MD5" /> hash algorithm inherit.</summary>
	// Token: 0x020003B7 RID: 951
	[Token(Token = "0x20003B7")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class MD5 : HashAlgorithm
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Security.Cryptography.MD5" />.</summary>
		// Token: 0x06001F50 RID: 8016 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F50")]
		[Address(RVA = "0x9CCD20", Offset = "0x9CC120", VA = "0x109CCD20")]
		protected MD5()
		{
		}

		/// <summary>Creates an instance of the default implementation of the <see cref="T:System.Security.Cryptography.MD5" /> hash algorithm.</summary>
		/// <returns>A new instance of the <see cref="T:System.Security.Cryptography.MD5" /> hash algorithm.</returns>
		/// <exception cref="T:System.Reflection.TargetInvocationException">The algorithm was used with Federal Information Processing Standards (FIPS) mode enabled, but is not FIPS compatible.</exception>
		// Token: 0x06001F51 RID: 8017 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001F51")]
		[Address(RVA = "0x9CCCE0", Offset = "0x9CC0E0", VA = "0x109CCCE0")]
		public static MD5 Create()
		{
			return null;
		}
	}
}
