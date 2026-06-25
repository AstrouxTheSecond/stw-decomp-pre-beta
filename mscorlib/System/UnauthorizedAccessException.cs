using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when the operating system denies access because of an I/O error or a specific type of security error.</summary>
	// Token: 0x0200014D RID: 333
	[Token(Token = "0x200014D")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class UnauthorizedAccessException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.UnauthorizedAccessException" /> class.</summary>
		// Token: 0x06000D6C RID: 3436 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D6C")]
		[Address(RVA = "0xFF88E0", Offset = "0xFF7CE0", VA = "0x10FF88E0")]
		public UnauthorizedAccessException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.UnauthorizedAccessException" /> class with a specified error message.</summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x06000D6D RID: 3437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D6D")]
		[Address(RVA = "0xFF8930", Offset = "0xFF7D30", VA = "0x10FF8930")]
		public UnauthorizedAccessException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.UnauthorizedAccessException" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		// Token: 0x06000D6E RID: 3438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D6E")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected UnauthorizedAccessException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
