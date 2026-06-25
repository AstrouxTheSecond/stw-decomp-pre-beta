using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes the <see cref="T:System.Security.Cryptography.SHA256" /> hash for the input data.</summary>
	// Token: 0x020003C6 RID: 966
	[Token(Token = "0x20003C6")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class SHA256 : HashAlgorithm
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Security.Cryptography.SHA256" />.</summary>
		// Token: 0x06001FAE RID: 8110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FAE")]
		[Address(RVA = "0xAB5880", Offset = "0xAB4C80", VA = "0x10AB5880")]
		protected SHA256()
		{
		}

		/// <summary>Creates an instance of the default implementation of <see cref="T:System.Security.Cryptography.SHA256" />.</summary>
		/// <returns>A new instance of <see cref="T:System.Security.Cryptography.SHA256" />. On the .NET Framework, this method creates an instance of the <see cref="T:System.Security.Cryptography.SHA256Managed" /> class if FIPS mode is not active; if FIPS mode is active, it creates an instance of the <see cref="T:System.Security.Cryptography.SHA256Cng" /> class. On .NET Core, it returns an instance of a private class derived from <see cref="T:System.Security.Cryptography.SHA256" />.</returns>
		/// <exception cref="T:System.Reflection.TargetInvocationException">On the .NET Framework 4.6.1 and earlier versions only: The algorithm was used with Federal Information Processing Standards (FIPS) mode enabled, but is not FIPS compatible.</exception>
		// Token: 0x06001FAF RID: 8111 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001FAF")]
		[Address(RVA = "0xAB57A0", Offset = "0xAB4BA0", VA = "0x10AB57A0")]
		public static SHA256 Create()
		{
			return null;
		}
	}
}
