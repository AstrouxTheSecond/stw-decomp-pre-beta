using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes the <see cref="T:System.Security.Cryptography.SHA384" /> hash for the input data.</summary>
	// Token: 0x020003C8 RID: 968
	[Token(Token = "0x20003C8")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class SHA384 : HashAlgorithm
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Security.Cryptography.SHA384" />.</summary>
		// Token: 0x06001FC1 RID: 8129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FC1")]
		[Address(RVA = "0xAB6C60", Offset = "0xAB6060", VA = "0x10AB6C60")]
		protected SHA384()
		{
		}

		/// <summary>Creates an instance of the default implementation of <see cref="T:System.Security.Cryptography.SHA384" />.</summary>
		/// <returns>A new instance of <see cref="T:System.Security.Cryptography.SHA384" />.</returns>
		/// <exception cref="T:System.Reflection.TargetInvocationException">The algorithm was used with Federal Information Processing Standards (FIPS) mode enabled, but is not FIPS compatible.</exception>
		// Token: 0x06001FC2 RID: 8130 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001FC2")]
		[Address(RVA = "0xAB6B70", Offset = "0xAB5F70", VA = "0x10AB6B70")]
		public static SHA384 Create()
		{
			return null;
		}
	}
}
