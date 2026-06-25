using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Verifies a Digital Signature Algorithm (<see cref="T:System.Security.Cryptography.DSA" />) PKCS#1 v1.5 signature.</summary>
	// Token: 0x020003A9 RID: 937
	[Token(Token = "0x20003A9")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class DSASignatureDeformatter : AsymmetricSignatureDeformatter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.DSASignatureDeformatter" /> class.</summary>
		// Token: 0x06001F05 RID: 7941 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F05")]
		[Address(RVA = "0x9C8CB0", Offset = "0x9C80B0", VA = "0x109C8CB0")]
		public DSASignatureDeformatter()
		{
		}

		// Token: 0x040011C3 RID: 4547
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40011C3")]
		private string _oid;
	}
}
