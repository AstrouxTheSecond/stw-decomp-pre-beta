using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents the standard parameters for the <see cref="T:System.Security.Cryptography.RSA" /> algorithm.</summary>
	// Token: 0x020003C1 RID: 961
	[Token(Token = "0x20003C1")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct RSAParameters
	{
		/// <summary>Represents the <see langword="Exponent" /> parameter for the <see cref="T:System.Security.Cryptography.RSA" /> algorithm.</summary>
		// Token: 0x04001202 RID: 4610
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001202")]
		public byte[] Exponent;

		/// <summary>Represents the <see langword="Modulus" /> parameter for the <see cref="T:System.Security.Cryptography.RSA" /> algorithm.</summary>
		// Token: 0x04001203 RID: 4611
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4001203")]
		public byte[] Modulus;

		/// <summary>Represents the <see langword="P" /> parameter for the <see cref="T:System.Security.Cryptography.RSA" /> algorithm.</summary>
		// Token: 0x04001204 RID: 4612
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001204")]
		[NonSerialized]
		public byte[] P;

		/// <summary>Represents the <see langword="Q" /> parameter for the <see cref="T:System.Security.Cryptography.RSA" /> algorithm.</summary>
		// Token: 0x04001205 RID: 4613
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001205")]
		[NonSerialized]
		public byte[] Q;

		/// <summary>Represents the <see langword="DP" /> parameter for the <see cref="T:System.Security.Cryptography.RSA" /> algorithm.</summary>
		// Token: 0x04001206 RID: 4614
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001206")]
		[NonSerialized]
		public byte[] DP;

		/// <summary>Represents the <see langword="DQ" /> parameter for the <see cref="T:System.Security.Cryptography.RSA" /> algorithm.</summary>
		// Token: 0x04001207 RID: 4615
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001207")]
		[NonSerialized]
		public byte[] DQ;

		/// <summary>Represents the <see langword="InverseQ" /> parameter for the <see cref="T:System.Security.Cryptography.RSA" /> algorithm.</summary>
		// Token: 0x04001208 RID: 4616
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001208")]
		[NonSerialized]
		public byte[] InverseQ;

		/// <summary>Represents the <see langword="D" /> parameter for the <see cref="T:System.Security.Cryptography.RSA" /> algorithm.</summary>
		// Token: 0x04001209 RID: 4617
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001209")]
		[NonSerialized]
		public byte[] D;
	}
}
