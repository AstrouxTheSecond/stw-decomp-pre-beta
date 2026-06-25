using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Defines the collection of object identifiers (OIDs) that indicates the applications that use the key. This class cannot be inherited.</summary>
	// Token: 0x02000151 RID: 337
	[Token(Token = "0x2000151")]
	public sealed class X509EnhancedKeyUsageExtension : X509Extension
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509EnhancedKeyUsageExtension" /> class using an <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object and a value that identifies whether the extension is critical.</summary>
		/// <param name="encodedEnhancedKeyUsages">The encoded data to use to create the extension.</param>
		/// <param name="critical">
		///   <see langword="true" /> if the extension is critical; otherwise, <see langword="false" />.</param>
		// Token: 0x06000737 RID: 1847 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000737")]
		[Address(RVA = "0x94D720", Offset = "0x94CB20", VA = "0x1094D720")]
		public X509EnhancedKeyUsageExtension(AsnEncodedData encodedEnhancedKeyUsages, bool critical)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509EnhancedKeyUsageExtension" /> class using an <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object.</summary>
		/// <param name="asnEncodedData">The encoded data to use to create the extension.</param>
		// Token: 0x06000738 RID: 1848 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000738")]
		[Address(RVA = "0x94D1F0", Offset = "0x94C5F0", VA = "0x1094D1F0", Slot = "4")]
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00004980 File Offset: 0x00002B80
		[Token(Token = "0x6000739")]
		[Address(RVA = "0x94D320", Offset = "0x94C720", VA = "0x1094D320")]
		internal AsnDecodeStatus Decode(byte[] extension)
		{
			return AsnDecodeStatus.Ok;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600073A")]
		[Address(RVA = "0x94D510", Offset = "0x94C910", VA = "0x1094D510", Slot = "5")]
		internal override string ToString(bool multiLine)
		{
			return null;
		}

		// Token: 0x040004B8 RID: 1208
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40004B8")]
		private OidCollection _enhKeyUsage;

		// Token: 0x040004B9 RID: 1209
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004B9")]
		private AsnDecodeStatus _status;
	}
}
