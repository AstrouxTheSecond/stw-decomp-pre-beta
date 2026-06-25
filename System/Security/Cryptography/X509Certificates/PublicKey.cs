using System;
using Cpp2IlInjected;
using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Represents a certificate's public key information. This class cannot be inherited.</summary>
	// Token: 0x02000140 RID: 320
	[Token(Token = "0x2000140")]
	public sealed class PublicKey
	{
		// Token: 0x060006BC RID: 1724 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006BC")]
		[Address(RVA = "0x548D00", Offset = "0x548100", VA = "0x10548D00")]
		internal PublicKey(X509Certificate certificate)
		{
		}

		/// <summary>Gets the ASN.1-encoded representation of the public key value.</summary>
		/// <returns>The ASN.1-encoded representation of the public key value.</returns>
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000106")]
		public AsnEncodedData EncodedKeyValue
		{
			[Token(Token = "0x60006BD")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the ASN.1-encoded representation of the public key parameters.</summary>
		/// <returns>The ASN.1-encoded representation of the public key parameters.</returns>
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000107")]
		public AsnEncodedData EncodedParameters
		{
			[Token(Token = "0x60006BE")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Security.Cryptography.RSA" /> derived object or a <see cref="T:System.Security.Cryptography.DSA" /> derived object representing the public key.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.AsymmetricAlgorithm" /> object representing the public key.</returns>
		/// <exception cref="T:System.NotSupportedException">The key algorithm is not supported.</exception>
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000108")]
		public AsymmetricAlgorithm Key
		{
			[Token(Token = "0x60006BF")]
			[Address(RVA = "0x5490C0", Offset = "0x5484C0", VA = "0x105490C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an object identifier (OID) object of the public key.</summary>
		/// <returns>An object identifier (OID) object of the public key.</returns>
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000109")]
		public Oid Oid
		{
			[Token(Token = "0x60006C0")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006C1")]
		[Address(RVA = "0x548C40", Offset = "0x548040", VA = "0x10548C40")]
		private static byte[] GetUnsignedBigInteger(byte[] integer)
		{
			return null;
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006C2")]
		[Address(RVA = "0x548630", Offset = "0x547A30", VA = "0x10548630")]
		internal static DSA DecodeDSA(byte[] rawPublicKey, byte[] rawParameters)
		{
			return null;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006C3")]
		[Address(RVA = "0x5489F0", Offset = "0x547DF0", VA = "0x105489F0")]
		internal static RSA DecodeRSA(byte[] rawPublicKey)
		{
			return null;
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60006C4")]
		[Address(RVA = "0x548CC0", Offset = "0x5480C0", VA = "0x10548CC0")]
		static PublicKey()
		{
		}

		// Token: 0x0400048A RID: 1162
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400048A")]
		private AsymmetricAlgorithm _key;

		// Token: 0x0400048B RID: 1163
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400048B")]
		private AsnEncodedData _keyValue;

		// Token: 0x0400048C RID: 1164
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400048C")]
		private AsnEncodedData _params;

		// Token: 0x0400048D RID: 1165
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400048D")]
		private Oid _oid;

		// Token: 0x0400048E RID: 1166
		[Token(Token = "0x400048E")]
		private static byte[] Empty;
	}
}
