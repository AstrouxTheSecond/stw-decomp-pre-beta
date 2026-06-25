using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Contains the typical parameters for the <see cref="T:System.Security.Cryptography.DSA" /> algorithm.</summary>
	// Token: 0x020003A7 RID: 935
	[Token(Token = "0x20003A7")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct DSAParameters
	{
		/// <summary>Specifies the <see langword="P" /> parameter for the <see cref="T:System.Security.Cryptography.DSA" /> algorithm.</summary>
		// Token: 0x040011BB RID: 4539
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011BB")]
		public byte[] P;

		/// <summary>Specifies the <see langword="Q" /> parameter for the <see cref="T:System.Security.Cryptography.DSA" /> algorithm.</summary>
		// Token: 0x040011BC RID: 4540
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40011BC")]
		public byte[] Q;

		/// <summary>Specifies the <see langword="G" /> parameter for the <see cref="T:System.Security.Cryptography.DSA" /> algorithm.</summary>
		// Token: 0x040011BD RID: 4541
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40011BD")]
		public byte[] G;

		/// <summary>Specifies the <see langword="Y" /> parameter for the <see cref="T:System.Security.Cryptography.DSA" /> algorithm.</summary>
		// Token: 0x040011BE RID: 4542
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40011BE")]
		public byte[] Y;

		/// <summary>Specifies the <see langword="J" /> parameter for the <see cref="T:System.Security.Cryptography.DSA" /> algorithm.</summary>
		// Token: 0x040011BF RID: 4543
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40011BF")]
		public byte[] J;

		/// <summary>Specifies the <see langword="X" /> parameter for the <see cref="T:System.Security.Cryptography.DSA" /> algorithm.</summary>
		// Token: 0x040011C0 RID: 4544
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40011C0")]
		[NonSerialized]
		public byte[] X;

		/// <summary>Specifies the seed for the <see cref="T:System.Security.Cryptography.DSA" /> algorithm.</summary>
		// Token: 0x040011C1 RID: 4545
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40011C1")]
		public byte[] Seed;

		/// <summary>Specifies the counter for the <see cref="T:System.Security.Cryptography.DSA" /> algorithm.</summary>
		// Token: 0x040011C2 RID: 4546
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40011C2")]
		public int Counter;
	}
}
