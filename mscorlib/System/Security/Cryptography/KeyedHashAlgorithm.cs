using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents the abstract class from which all implementations of keyed hash algorithms must derive.</summary>
	// Token: 0x020003B4 RID: 948
	[Token(Token = "0x20003B4")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public abstract class KeyedHashAlgorithm : HashAlgorithm
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.KeyedHashAlgorithm" /> class.</summary>
		// Token: 0x06001F38 RID: 7992 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F38")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected KeyedHashAlgorithm()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Security.Cryptography.KeyedHashAlgorithm" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06001F39 RID: 7993 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F39")]
		[Address(RVA = "0x9CAEA0", Offset = "0x9CA2A0", VA = "0x109CAEA0", Slot = "15")]
		protected override void Dispose(bool disposing)
		{
		}

		/// <summary>Gets or sets the key to use in the hash algorithm.</summary>
		/// <returns>The key to use in the hash algorithm.</returns>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">An attempt was made to change the <see cref="P:System.Security.Cryptography.KeyedHashAlgorithm.Key" /> property after hashing has begun.</exception>
		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001F3A RID: 7994 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001F3B RID: 7995 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000444")]
		public virtual byte[] Key
		{
			[Token(Token = "0x6001F3A")]
			[Address(RVA = "0x9CAEF0", Offset = "0x9CA2F0", VA = "0x109CAEF0", Slot = "19")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001F3B")]
			[Address(RVA = "0x9CAF60", Offset = "0x9CA360", VA = "0x109CAF60", Slot = "20")]
			set
			{
			}
		}

		/// <summary>The key to use in the hash algorithm.</summary>
		// Token: 0x040011D2 RID: 4562
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40011D2")]
		protected byte[] KeyValue;
	}
}
