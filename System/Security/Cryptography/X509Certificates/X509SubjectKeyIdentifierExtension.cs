using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Defines a string that identifies a certificate's subject key identifier (SKI). This class cannot be inherited.</summary>
	// Token: 0x02000157 RID: 343
	[Token(Token = "0x2000157")]
	public sealed class X509SubjectKeyIdentifierExtension : X509Extension
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509SubjectKeyIdentifierExtension" /> class.</summary>
		// Token: 0x06000754 RID: 1876 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000754")]
		[Address(RVA = "0x94F260", Offset = "0x94E660", VA = "0x1094F260")]
		public X509SubjectKeyIdentifierExtension()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509SubjectKeyIdentifierExtension" /> class using encoded data and a value that identifies whether the extension is critical.</summary>
		/// <param name="encodedSubjectKeyIdentifier">The <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object to use to create the extension.</param>
		/// <param name="critical">
		///   <see langword="true" /> if the extension is critical; otherwise, <see langword="false" />.</param>
		// Token: 0x06000755 RID: 1877 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000755")]
		[Address(RVA = "0x94F000", Offset = "0x94E400", VA = "0x1094F000")]
		public X509SubjectKeyIdentifierExtension(AsnEncodedData encodedSubjectKeyIdentifier, bool critical)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509SubjectKeyIdentifierExtension" /> class using a byte array and a value that identifies whether the extension is critical.</summary>
		/// <param name="subjectKeyIdentifier">A byte array that represents data to use to create the extension.</param>
		/// <param name="critical">
		///   <see langword="true" /> if the extension is critical; otherwise, <see langword="false" />.</param>
		// Token: 0x06000756 RID: 1878 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000756")]
		[Address(RVA = "0x94EEE0", Offset = "0x94E2E0", VA = "0x1094EEE0")]
		public X509SubjectKeyIdentifierExtension(byte[] subjectKeyIdentifier, bool critical)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509SubjectKeyIdentifierExtension" /> class using a string and a value that identifies whether the extension is critical.</summary>
		/// <param name="subjectKeyIdentifier">A string, encoded in hexadecimal format, that represents the subject key identifier (SKI) for a certificate.</param>
		/// <param name="critical">
		///   <see langword="true" /> if the extension is critical; otherwise, <see langword="false" />.</param>
		// Token: 0x06000757 RID: 1879 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000757")]
		[Address(RVA = "0x94F090", Offset = "0x94E490", VA = "0x1094F090")]
		public X509SubjectKeyIdentifierExtension(string subjectKeyIdentifier, bool critical)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509SubjectKeyIdentifierExtension" /> class using a public key and a value indicating whether the extension is critical.</summary>
		/// <param name="key">A <see cref="T:System.Security.Cryptography.X509Certificates.PublicKey" /> object to create a subject key identifier (SKI) from.</param>
		/// <param name="critical">
		///   <see langword="true" /> if the extension is critical; otherwise, <see langword="false" />.</param>
		// Token: 0x06000758 RID: 1880 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000758")]
		[Address(RVA = "0x94F180", Offset = "0x94E580", VA = "0x1094F180")]
		public X509SubjectKeyIdentifierExtension(PublicKey key, bool critical)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509SubjectKeyIdentifierExtension" /> class using a public key, a hash algorithm identifier, and a value indicating whether the extension is critical.</summary>
		/// <param name="key">A <see cref="T:System.Security.Cryptography.X509Certificates.PublicKey" /> object to create a subject key identifier (SKI) from.</param>
		/// <param name="algorithm">One of the <see cref="T:System.Security.Cryptography.X509Certificates.X509SubjectKeyIdentifierHashAlgorithm" /> values that identifies which hash algorithm to use.</param>
		/// <param name="critical">
		///   <see langword="true" /> if the extension is critical; otherwise, <see langword="false" />.</param>
		// Token: 0x06000759 RID: 1881 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000759")]
		[Address(RVA = "0x94F2C0", Offset = "0x94E6C0", VA = "0x1094F2C0")]
		public X509SubjectKeyIdentifierExtension(PublicKey key, X509SubjectKeyIdentifierHashAlgorithm algorithm, bool critical)
		{
		}

		/// <summary>Gets a string that represents the subject key identifier (SKI) for a certificate.</summary>
		/// <returns>A string, encoded in hexadecimal format, that represents the subject key identifier (SKI).</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The extension cannot be decoded.</exception>
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000131")]
		public string SubjectKeyIdentifier
		{
			[Token(Token = "0x600075A")]
			[Address(RVA = "0x94F5B0", Offset = "0x94E9B0", VA = "0x1094F5B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509SubjectKeyIdentifierExtension" /> class by copying information from encoded data.</summary>
		/// <param name="asnEncodedData">The <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object to use to create the extension.</param>
		// Token: 0x0600075B RID: 1883 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600075B")]
		[Address(RVA = "0x94E7E0", Offset = "0x94DBE0", VA = "0x1094E7E0", Slot = "4")]
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00004A10 File Offset: 0x00002C10
		[Token(Token = "0x600075C")]
		[Address(RVA = "0x94EB20", Offset = "0x94DF20", VA = "0x1094EB20")]
		internal static byte FromHexChar(char c)
		{
			return 0;
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00004A28 File Offset: 0x00002C28
		[Token(Token = "0x600075D")]
		[Address(RVA = "0x94EB60", Offset = "0x94DF60", VA = "0x1094EB60")]
		internal static byte FromHexChars(char c1, char c2)
		{
			return 0;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600075E")]
		[Address(RVA = "0x94EBF0", Offset = "0x94DFF0", VA = "0x1094EBF0")]
		internal static byte[] FromHex(string hex)
		{
			return null;
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00004A40 File Offset: 0x00002C40
		[Token(Token = "0x600075F")]
		[Address(RVA = "0x94E910", Offset = "0x94DD10", VA = "0x1094E910")]
		internal AsnDecodeStatus Decode(byte[] extension)
		{
			return AsnDecodeStatus.Ok;
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000760")]
		[Address(RVA = "0x94EAB0", Offset = "0x94DEB0", VA = "0x1094EAB0")]
		internal byte[] Encode()
		{
			return null;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000761")]
		[Address(RVA = "0x94ED40", Offset = "0x94E140", VA = "0x1094ED40", Slot = "5")]
		internal override string ToString(bool multiLine)
		{
			return null;
		}

		// Token: 0x040004C1 RID: 1217
		[Token(Token = "0x40004C1")]
		internal const string oid = "2.5.29.14";

		// Token: 0x040004C2 RID: 1218
		[Token(Token = "0x40004C2")]
		internal const string friendlyName = "Subject Key Identifier";

		// Token: 0x040004C3 RID: 1219
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40004C3")]
		private byte[] _subjectKeyIdentifier;

		// Token: 0x040004C4 RID: 1220
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004C4")]
		private string _ski;

		// Token: 0x040004C5 RID: 1221
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40004C5")]
		private AsnDecodeStatus _status;
	}
}
