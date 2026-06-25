using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes the <see cref="T:System.Security.Cryptography.SHA1" /> hash for the input data.</summary>
	// Token: 0x020003C4 RID: 964
	[Token(Token = "0x20003C4")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class SHA1 : HashAlgorithm
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Security.Cryptography.SHA1" />.</summary>
		/// <exception cref="T:System.InvalidOperationException">The policy on this object is not compliant with the FIPS algorithm.</exception>
		// Token: 0x06001FA3 RID: 8099 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FA3")]
		[Address(RVA = "0xAB4960", Offset = "0xAB3D60", VA = "0x10AB4960")]
		protected SHA1()
		{
		}

		/// <summary>Creates an instance of the default implementation of <see cref="T:System.Security.Cryptography.SHA1" />.</summary>
		/// <returns>A new instance of <see cref="T:System.Security.Cryptography.SHA1" />.</returns>
		// Token: 0x06001FA4 RID: 8100 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001FA4")]
		[Address(RVA = "0xAB4880", Offset = "0xAB3C80", VA = "0x10AB4880")]
		public static SHA1 Create()
		{
			return null;
		}
	}
}
