using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>The exception that is thrown when an unexpected operation occurs during a cryptographic operation.</summary>
	// Token: 0x0200039D RID: 925
	[Token(Token = "0x200039D")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class CryptographicUnexpectedOperationException : CryptographicException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CryptographicUnexpectedOperationException" /> class with default properties.</summary>
		// Token: 0x06001ECA RID: 7882 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ECA")]
		[Address(RVA = "0x9C6420", Offset = "0x9C5820", VA = "0x109C6420")]
		public CryptographicUnexpectedOperationException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CryptographicUnexpectedOperationException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x06001ECB RID: 7883 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ECB")]
		[Address(RVA = "0x9C6480", Offset = "0x9C5880", VA = "0x109C6480")]
		public CryptographicUnexpectedOperationException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CryptographicUnexpectedOperationException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x06001ECC RID: 7884 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001ECC")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected CryptographicUnexpectedOperationException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
