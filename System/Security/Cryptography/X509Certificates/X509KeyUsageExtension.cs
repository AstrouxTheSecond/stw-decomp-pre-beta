using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Defines the usage of a key contained within an X.509 certificate.  This class cannot be inherited.</summary>
	// Token: 0x02000156 RID: 342
	[Token(Token = "0x2000156")]
	public sealed class X509KeyUsageExtension : X509Extension
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509KeyUsageExtension" /> class.</summary>
		// Token: 0x0600074B RID: 1867 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600074B")]
		[Address(RVA = "0x94E710", Offset = "0x94DB10", VA = "0x1094E710")]
		public X509KeyUsageExtension()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509KeyUsageExtension" /> class using an <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object and a value that identifies whether the extension is critical.</summary>
		/// <param name="encodedKeyUsage">The encoded data to use to create the extension.</param>
		/// <param name="critical">
		///   <see langword="true" /> if the extension is critical; otherwise, <see langword="false" />.</param>
		// Token: 0x0600074C RID: 1868 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600074C")]
		[Address(RVA = "0x94E5F0", Offset = "0x94D9F0", VA = "0x1094E5F0")]
		public X509KeyUsageExtension(AsnEncodedData encodedKeyUsage, bool critical)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509KeyUsageExtension" /> class using the specified <see cref="T:System.Security.Cryptography.X509Certificates.X509KeyUsageFlags" /> value and a value that identifies whether the extension is critical.</summary>
		/// <param name="keyUsages">One of the <see cref="T:System.Security.Cryptography.X509Certificates.X509KeyUsageFlags" /> values that describes how to use the key.</param>
		/// <param name="critical">
		///   <see langword="true" /> if the extension is critical; otherwise, <see langword="false" />.</param>
		// Token: 0x0600074D RID: 1869 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600074D")]
		[Address(RVA = "0x94E680", Offset = "0x94DA80", VA = "0x1094E680")]
		public X509KeyUsageExtension(X509KeyUsageFlags keyUsages, bool critical)
		{
		}

		/// <summary>Gets the key usage flag associated with the certificate.</summary>
		/// <returns>One of the <see cref="P:System.Security.Cryptography.X509Certificates.X509KeyUsageExtension.KeyUsages" /> values.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The extension cannot be decoded.</exception>
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x000049C8 File Offset: 0x00002BC8
		[Token(Token = "0x17000130")]
		public X509KeyUsageFlags KeyUsages
		{
			[Token(Token = "0x600074E")]
			[Address(RVA = "0x94E770", Offset = "0x94DB70", VA = "0x1094E770")]
			get
			{
				return X509KeyUsageFlags.None;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509KeyUsageExtension" /> class using an <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object.</summary>
		/// <param name="asnEncodedData">The encoded data to use to create the extension.</param>
		// Token: 0x0600074F RID: 1871 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600074F")]
		[Address(RVA = "0x94DD60", Offset = "0x94D160", VA = "0x1094DD60", Slot = "4")]
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x000049E0 File Offset: 0x00002BE0
		[Token(Token = "0x6000750")]
		[Address(RVA = "0x94E200", Offset = "0x94D600", VA = "0x1094E200")]
		internal X509KeyUsageFlags GetValidFlags(X509KeyUsageFlags flags)
		{
			return X509KeyUsageFlags.None;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x000049F8 File Offset: 0x00002BF8
		[Token(Token = "0x6000751")]
		[Address(RVA = "0x94DE90", Offset = "0x94D290", VA = "0x1094DE90")]
		internal AsnDecodeStatus Decode(byte[] extension)
		{
			return AsnDecodeStatus.Ok;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000752")]
		[Address(RVA = "0x94E060", Offset = "0x94D460", VA = "0x1094E060")]
		internal byte[] Encode()
		{
			return null;
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000753")]
		[Address(RVA = "0x94E220", Offset = "0x94D620", VA = "0x1094E220", Slot = "5")]
		internal override string ToString(bool multiLine)
		{
			return null;
		}

		// Token: 0x040004BC RID: 1212
		[Token(Token = "0x40004BC")]
		internal const string oid = "2.5.29.15";

		// Token: 0x040004BD RID: 1213
		[Token(Token = "0x40004BD")]
		internal const string friendlyName = "Key Usage";

		// Token: 0x040004BE RID: 1214
		[Token(Token = "0x40004BE")]
		internal const X509KeyUsageFlags all = X509KeyUsageFlags.EncipherOnly | X509KeyUsageFlags.CrlSign | X509KeyUsageFlags.KeyCertSign | X509KeyUsageFlags.KeyAgreement | X509KeyUsageFlags.DataEncipherment | X509KeyUsageFlags.KeyEncipherment | X509KeyUsageFlags.NonRepudiation | X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.DecipherOnly;

		// Token: 0x040004BF RID: 1215
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40004BF")]
		private X509KeyUsageFlags _keyUsages;

		// Token: 0x040004C0 RID: 1216
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004C0")]
		private AsnDecodeStatus _status;
	}
}
