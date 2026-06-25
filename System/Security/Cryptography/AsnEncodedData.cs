using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents Abstract Syntax Notation One (ASN.1)-encoded data.</summary>
	// Token: 0x02000137 RID: 311
	[Token(Token = "0x2000137")]
	public class AsnEncodedData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.AsnEncodedData" /> class.</summary>
		// Token: 0x060006AC RID: 1708 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006AC")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected AsnEncodedData()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.AsnEncodedData" /> class using an <see cref="T:System.Security.Cryptography.Oid" /> object and a byte array.</summary>
		/// <param name="oid">An <see cref="T:System.Security.Cryptography.Oid" /> object.</param>
		/// <param name="rawData">A byte array that contains Abstract Syntax Notation One (ASN.1)-encoded data.</param>
		// Token: 0x060006AD RID: 1709 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006AD")]
		[Address(RVA = "0x544DF0", Offset = "0x5441F0", VA = "0x10544DF0")]
		public AsnEncodedData(Oid oid, byte[] rawData)
		{
		}

		/// <summary>Gets or sets the <see cref="T:System.Security.Cryptography.Oid" /> value for an <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.Oid" /> object.</returns>
		// Token: 0x17000104 RID: 260
		// (set) Token: 0x060006AE RID: 1710 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000104")]
		public Oid Oid
		{
			[Token(Token = "0x60006AE")]
			[Address(RVA = "0x544F10", Offset = "0x544310", VA = "0x10544F10")]
			set
			{
			}
		}

		/// <summary>Gets or sets the Abstract Syntax Notation One (ASN.1)-encoded data represented in a byte array.</summary>
		/// <returns>A byte array that represents the Abstract Syntax Notation One (ASN.1)-encoded data.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value is <see langword="null" />.</exception>
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000105")]
		public byte[] RawData
		{
			[Token(Token = "0x60006AF")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x60006B0")]
			[Address(RVA = "0x544FA0", Offset = "0x5443A0", VA = "0x10544FA0")]
			set
			{
			}
		}

		/// <summary>Copies information from an <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object.</summary>
		/// <param name="asnEncodedData">The <see cref="T:System.Security.Cryptography.AsnEncodedData" /> object to base the new object on.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asnEncodedData" /> is <see langword="null" />.</exception>
		// Token: 0x060006B1 RID: 1713 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006B1")]
		[Address(RVA = "0x544110", Offset = "0x543510", VA = "0x10544110", Slot = "4")]
		public virtual void CopyFrom(AsnEncodedData asnEncodedData)
		{
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006B2")]
		[Address(RVA = "0x544BF0", Offset = "0x543FF0", VA = "0x10544BF0", Slot = "5")]
		internal virtual string ToString(bool multiLine)
		{
			return null;
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006B3")]
		[Address(RVA = "0x544280", Offset = "0x543680", VA = "0x10544280")]
		internal string Default(bool multiLine)
		{
			return null;
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006B4")]
		[Address(RVA = "0x543FA0", Offset = "0x5433A0", VA = "0x10543FA0")]
		internal string BasicConstraintsExtension(bool multiLine)
		{
			return null;
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006B5")]
		[Address(RVA = "0x544360", Offset = "0x543760", VA = "0x10544360")]
		internal string EnhancedKeyUsageExtension(bool multiLine)
		{
			return null;
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006B6")]
		[Address(RVA = "0x544460", Offset = "0x543860", VA = "0x10544460")]
		internal string KeyUsageExtension(bool multiLine)
		{
			return null;
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006B7")]
		[Address(RVA = "0x544AF0", Offset = "0x543EF0", VA = "0x10544AF0")]
		internal string SubjectKeyIdentifierExtension(bool multiLine)
		{
			return null;
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006B8")]
		[Address(RVA = "0x544870", Offset = "0x543C70", VA = "0x10544870")]
		internal string SubjectAltName(bool multiLine)
		{
			return null;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006B9")]
		[Address(RVA = "0x544560", Offset = "0x543960", VA = "0x10544560")]
		internal string NetscapeCertType(bool multiLine)
		{
			return null;
		}

		// Token: 0x04000444 RID: 1092
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000444")]
		internal Oid _oid;

		// Token: 0x04000445 RID: 1093
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000445")]
		internal byte[] _raw;
	}
}
