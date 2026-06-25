using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Creates a Digital Signature Algorithm (<see cref="T:System.Security.Cryptography.DSA" />) signature.</summary>
	// Token: 0x020003AA RID: 938
	[Token(Token = "0x20003AA")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class DSASignatureFormatter : AsymmetricSignatureFormatter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.DSASignatureFormatter" /> class.</summary>
		// Token: 0x06001F06 RID: 7942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F06")]
		[Address(RVA = "0x9C8D70", Offset = "0x9C8170", VA = "0x109C8D70")]
		public DSASignatureFormatter()
		{
		}

		// Token: 0x040011C4 RID: 4548
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40011C4")]
		private string _oid;
	}
}
