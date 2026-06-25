using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Contains parameters that are passed to the cryptographic service provider (CSP) that performs cryptographic computations. This class cannot be inherited.</summary>
	// Token: 0x0200039F RID: 927
	[Token(Token = "0x200039F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class CspParameters
	{
		/// <summary>Represents the flags for <see cref="T:System.Security.Cryptography.CspParameters" /> that modify the behavior of the cryptographic service provider (CSP).</summary>
		/// <returns>An enumeration value, or a bitwise combination of enumeration values.</returns>
		/// <exception cref="T:System.ArgumentException">Value is not a valid enumeration value.</exception>
		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001ECD RID: 7885 RVA: 0x000136C8 File Offset: 0x000118C8
		// (set) Token: 0x06001ECE RID: 7886 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700042F")]
		public CspProviderFlags Flags
		{
			[Token(Token = "0x6001ECD")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return CspProviderFlags.NoFlags;
			}
			[Token(Token = "0x6001ECE")]
			[Address(RVA = "0x9C65C0", Offset = "0x9C59C0", VA = "0x109C65C0")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CspParameters" /> class.</summary>
		// Token: 0x06001ECF RID: 7887 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ECF")]
		[Address(RVA = "0x9C6500", Offset = "0x9C5900", VA = "0x109C6500")]
		public CspParameters()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CspParameters" /> class with the specified provider type code.</summary>
		/// <param name="dwTypeIn">A provider type code that specifies the kind of provider to create.</param>
		// Token: 0x06001ED0 RID: 7888 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ED0")]
		[Address(RVA = "0x9C6540", Offset = "0x9C5940", VA = "0x109C6540")]
		public CspParameters(int dwTypeIn)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CspParameters" /> class with the specified provider type code and name, and the specified container name.</summary>
		/// <param name="dwTypeIn">The provider type code that specifies the kind of provider to create.</param>
		/// <param name="strProviderNameIn">A provider name.</param>
		/// <param name="strContainerNameIn">A container name.</param>
		// Token: 0x06001ED1 RID: 7889 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ED1")]
		[Address(RVA = "0x9C6580", Offset = "0x9C5980", VA = "0x109C6580")]
		public CspParameters(int dwTypeIn, string strProviderNameIn, string strContainerNameIn)
		{
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ED2")]
		[Address(RVA = "0x9C64C0", Offset = "0x9C58C0", VA = "0x109C64C0")]
		internal CspParameters(int providerType, string providerName, string keyContainerName, CspProviderFlags flags)
		{
		}

		/// <summary>Represents the provider type code for <see cref="T:System.Security.Cryptography.CspParameters" />.</summary>
		// Token: 0x04001189 RID: 4489
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001189")]
		public int ProviderType;

		/// <summary>Represents the provider name for <see cref="T:System.Security.Cryptography.CspParameters" />.</summary>
		// Token: 0x0400118A RID: 4490
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400118A")]
		public string ProviderName;

		/// <summary>Represents the key container name for <see cref="T:System.Security.Cryptography.CspParameters" />.</summary>
		// Token: 0x0400118B RID: 4491
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400118B")]
		public string KeyContainerName;

		/// <summary>Specifies whether an asymmetric key is created as a signature key or an exchange key.</summary>
		// Token: 0x0400118C RID: 4492
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400118C")]
		public int KeyNumber;

		// Token: 0x0400118D RID: 4493
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400118D")]
		private int m_flags;
	}
}
