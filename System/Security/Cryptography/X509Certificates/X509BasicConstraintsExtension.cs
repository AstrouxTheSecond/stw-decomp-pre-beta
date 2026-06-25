using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Defines the constraints set on a certificate. This class cannot be inherited.</summary>
	// Token: 0x02000142 RID: 322
	[Token(Token = "0x2000142")]
	public sealed class X509BasicConstraintsExtension : X509Extension
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509BasicConstraintsExtension" /> class.</summary>
		// Token: 0x060006C5 RID: 1733 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006C5")]
		[Address(RVA = "0x55A3A0", Offset = "0x5597A0", VA = "0x1055A3A0")]
		public X509BasicConstraintsExtension()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509BasicConstraintsExtension" /> class using an <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object and a value that identifies whether the extension is critical.</summary>
		/// <param name="encodedBasicConstraints">The encoded data to use to create the extension.</param>
		/// <param name="critical">
		///   <see langword="true" /> if the extension is critical; otherwise, <see langword="false" />.</param>
		// Token: 0x060006C6 RID: 1734 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006C6")]
		[Address(RVA = "0x55A680", Offset = "0x559A80", VA = "0x1055A680")]
		public X509BasicConstraintsExtension(AsnEncodedData encodedBasicConstraints, bool critical)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509BasicConstraintsExtension" /> class. Parameters specify a value that indicates whether a certificate is a certificate authority (CA) certificate, a value that indicates whether the certificate has a restriction on the number of path levels it allows, the number of levels allowed in a certificate's path, and a value that indicates whether the extension is critical.</summary>
		/// <param name="certificateAuthority">
		///   <see langword="true" /> if the certificate is a certificate authority (CA) certificate; otherwise, <see langword="false" />.</param>
		/// <param name="hasPathLengthConstraint">
		///   <see langword="true" /> if the certificate has a restriction on the number of path levels it allows; otherwise, <see langword="false" />.</param>
		/// <param name="pathLengthConstraint">The number of levels allowed in a certificate's path.</param>
		/// <param name="critical">
		///   <see langword="true" /> if the extension is critical; otherwise, <see langword="false" />.</param>
		// Token: 0x060006C7 RID: 1735 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006C7")]
		[Address(RVA = "0x55A410", Offset = "0x559810", VA = "0x1055A410")]
		public X509BasicConstraintsExtension(bool certificateAuthority, bool hasPathLengthConstraint, int pathLengthConstraint, bool critical)
		{
		}

		/// <summary>Gets a value indicating whether a certificate is a certificate authority (CA) certificate.</summary>
		/// <returns>
		///   <see langword="true" /> if the certificate is a certificate authority (CA) certificate, otherwise, <see langword="false" />.</returns>
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x000047A0 File Offset: 0x000029A0
		[Token(Token = "0x1700010A")]
		public bool CertificateAuthority
		{
			[Token(Token = "0x60006C8")]
			[Address(RVA = "0x55A710", Offset = "0x559B10", VA = "0x1055A710")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether a certificate has a restriction on the number of path levels it allows.</summary>
		/// <returns>
		///   <see langword="true" /> if the certificate has a restriction on the number of path levels it allows, otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The extension cannot be decoded.</exception>
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x000047B8 File Offset: 0x000029B8
		[Token(Token = "0x1700010B")]
		public bool HasPathLengthConstraint
		{
			[Token(Token = "0x60006C9")]
			[Address(RVA = "0x55A780", Offset = "0x559B80", VA = "0x1055A780")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the number of levels allowed in a certificate's path.</summary>
		/// <returns>An integer indicating the number of levels allowed in a certificate's path.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The extension cannot be decoded.</exception>
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x000047D0 File Offset: 0x000029D0
		[Token(Token = "0x1700010C")]
		public int PathLengthConstraint
		{
			[Token(Token = "0x60006CA")]
			[Address(RVA = "0x55A7F0", Offset = "0x559BF0", VA = "0x1055A7F0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509BasicConstraintsExtension" /> class using an <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object.</summary>
		/// <param name="asnEncodedData">The encoded data to use to create the extension.</param>
		// Token: 0x060006CB RID: 1739 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006CB")]
		[Address(RVA = "0x559D90", Offset = "0x559190", VA = "0x10559D90", Slot = "4")]
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x000047E8 File Offset: 0x000029E8
		[Token(Token = "0x60006CC")]
		[Address(RVA = "0x559F00", Offset = "0x559300", VA = "0x10559F00")]
		internal AsnDecodeStatus Decode(byte[] extension)
		{
			return AsnDecodeStatus.Ok;
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006CD")]
		[Address(RVA = "0x55A0C0", Offset = "0x5594C0", VA = "0x1055A0C0")]
		internal byte[] Encode()
		{
			return null;
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006CE")]
		[Address(RVA = "0x55A200", Offset = "0x559600", VA = "0x1055A200", Slot = "5")]
		internal override string ToString(bool multiLine)
		{
			return null;
		}

		// Token: 0x0400048F RID: 1167
		[Token(Token = "0x400048F")]
		internal const string oid = "2.5.29.19";

		// Token: 0x04000490 RID: 1168
		[Token(Token = "0x4000490")]
		internal const string friendlyName = "Basic Constraints";

		// Token: 0x04000491 RID: 1169
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000491")]
		private bool _certificateAuthority;

		// Token: 0x04000492 RID: 1170
		[FieldOffset(Offset = "0x15")]
		[Token(Token = "0x4000492")]
		private bool _hasPathLengthConstraint;

		// Token: 0x04000493 RID: 1171
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000493")]
		private int _pathLengthConstraint;

		// Token: 0x04000494 RID: 1172
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000494")]
		private AsnDecodeStatus _status;
	}
}
