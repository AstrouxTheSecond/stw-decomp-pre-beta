using System;
using Cpp2IlInjected;

namespace System.Security
{
	/// <summary>Represents text that should be kept confidential, such as by deleting it from computer memory when no longer needed. This class cannot be inherited.</summary>
	// Token: 0x0200037D RID: 893
	[Token(Token = "0x200037D")]
	[MonoTODO]
	public sealed class SecureString : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.SecureString" /> class.</summary>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">An error occurred while protecting or unprotecting the value of this instance.</exception>
		/// <exception cref="T:System.NotSupportedException">This operation is not supported on this platform.</exception>
		// Token: 0x06001E57 RID: 7767 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E57")]
		[Address(RVA = "0xAB8210", Offset = "0xAB7610", VA = "0x10AB8210")]
		public SecureString()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.SecureString" /> class from a subarray of <see cref="T:System.Char" /> objects.  
		///  This constructor is not CLS-compliant. The CLS-compliant alternative is <see cref="M:System.Security.SecureString.#ctor" />.</summary>
		/// <param name="value">A pointer to an array of <see cref="T:System.Char" /> objects.</param>
		/// <param name="length">The number of elements of <paramref name="value" /> to include in the new instance.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="length" /> is less than zero or greater than 65,536.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">An error occurred while protecting or unprotecting the value of this secure string.</exception>
		/// <exception cref="T:System.NotSupportedException">This operation is not supported on this platform.</exception>
		// Token: 0x06001E58 RID: 7768 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E58")]
		[Address(RVA = "0xAB8260", Offset = "0xAB7660", VA = "0x10AB8260")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public unsafe SecureString(char* value, int length)
		{
		}

		/// <summary>Gets the number of characters in the current secure string.</summary>
		/// <returns>The number of <see cref="T:System.Char" /> objects in this secure string.</returns>
		/// <exception cref="T:System.ObjectDisposedException">This secure string has already been disposed.</exception>
		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06001E59 RID: 7769 RVA: 0x000134A0 File Offset: 0x000116A0
		[Token(Token = "0x1700041E")]
		public int Length
		{
			[Token(Token = "0x6001E59")]
			[Address(RVA = "0xAB8390", Offset = "0xAB7790", VA = "0x10AB8390")]
			get
			{
				return 0;
			}
		}

		/// <summary>Releases all resources used by the current <see cref="T:System.Security.SecureString" /> object.</summary>
		// Token: 0x06001E5A RID: 7770 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E5A")]
		[Address(RVA = "0xAB80F0", Offset = "0xAB74F0", VA = "0x10AB80F0", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E5B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void Encrypt()
		{
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E5C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void Decrypt()
		{
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E5D")]
		[Address(RVA = "0xAB7FC0", Offset = "0xAB73C0", VA = "0x10AB7FC0")]
		private void Alloc(int length, bool realloc)
		{
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E5E")]
		[Address(RVA = "0xAB8130", Offset = "0xAB7530", VA = "0x10AB8130")]
		internal byte[] GetBuffer()
		{
			return null;
		}

		// Token: 0x0400110D RID: 4365
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400110D")]
		private int length;

		// Token: 0x0400110E RID: 4366
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400110E")]
		private bool disposed;

		// Token: 0x0400110F RID: 4367
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400110F")]
		private byte[] data;
	}
}
