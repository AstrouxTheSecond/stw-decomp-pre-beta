using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents the abstract base class from which all implementations of asymmetric algorithms must inherit.</summary>
	// Token: 0x02000396 RID: 918
	[Token(Token = "0x2000396")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class AsymmetricAlgorithm : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.AsymmetricAlgorithm" /> class.</summary>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The implementation of the derived class is not valid.</exception>
		// Token: 0x06001EB5 RID: 7861 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EB5")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected AsymmetricAlgorithm()
		{
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Security.Cryptography.AsymmetricAlgorithm" /> class.</summary>
		// Token: 0x06001EB6 RID: 7862 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EB6")]
		[Address(RVA = "0x9C2930", Offset = "0x9C1D30", VA = "0x109C2930", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Security.Cryptography.AsymmetricAlgorithm" /> class.</summary>
		// Token: 0x06001EB7 RID: 7863 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EB7")]
		[Address(RVA = "0x9C28C0", Offset = "0x9C1CC0", VA = "0x109C28C0")]
		public void Clear()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Security.Cryptography.AsymmetricAlgorithm" /> class and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001EB8 RID: 7864 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EB8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Gets or sets the size, in bits, of the key modulus used by the asymmetric algorithm.</summary>
		/// <returns>The size, in bits, of the key modulus used by the asymmetric algorithm.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The key modulus size is invalid.</exception>
		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001EB9 RID: 7865 RVA: 0x00013638 File Offset: 0x00011838
		// (set) Token: 0x06001EBA RID: 7866 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700042B")]
		public virtual int KeySize
		{
			[Token(Token = "0x6001EB9")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "6")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6001EBA")]
			[Address(RVA = "0x9C29E0", Offset = "0x9C1DE0", VA = "0x109C29E0", Slot = "7")]
			set
			{
			}
		}

		/// <summary>When overridden in a derived class, reconstructs an <see cref="T:System.Security.Cryptography.AsymmetricAlgorithm" /> object from an XML string. Otherwise, throws a <see cref="T:System.NotImplementedException" />.</summary>
		/// <param name="xmlString">The XML string to use to reconstruct the <see cref="T:System.Security.Cryptography.AsymmetricAlgorithm" /> object.</param>
		// Token: 0x06001EBB RID: 7867 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EBB")]
		[Address(RVA = "0x9C2940", Offset = "0x9C1D40", VA = "0x109C2940", Slot = "8")]
		public virtual void FromXmlString(string xmlString)
		{
		}

		/// <summary>When overridden in a derived class, creates and returns an XML string representation of the current <see cref="T:System.Security.Cryptography.AsymmetricAlgorithm" /> object. Otherwise, throws a <see cref="T:System.NotImplementedException" />.</summary>
		/// <param name="includePrivateParameters">
		///   <see langword="true" /> to include private parameters; otherwise, <see langword="false" />.</param>
		/// <returns>An XML string encoding of the current <see cref="T:System.Security.Cryptography.AsymmetricAlgorithm" /> object.</returns>
		// Token: 0x06001EBC RID: 7868 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001EBC")]
		[Address(RVA = "0x9C2990", Offset = "0x9C1D90", VA = "0x109C2990", Slot = "9")]
		public virtual string ToXmlString(bool includePrivateParameters)
		{
			return null;
		}

		/// <summary>Represents the size, in bits, of the key modulus used by the asymmetric algorithm.</summary>
		// Token: 0x0400116E RID: 4462
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400116E")]
		protected int KeySizeValue;

		/// <summary>Specifies the key sizes that are supported by the asymmetric algorithm.</summary>
		// Token: 0x0400116F RID: 4463
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400116F")]
		protected KeySizes[] LegalKeySizesValue;
	}
}
