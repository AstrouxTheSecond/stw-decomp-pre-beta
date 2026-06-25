using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>The exception that is thrown when an error occurs during a cryptographic operation.</summary>
	// Token: 0x0200039C RID: 924
	[Token(Token = "0x200039C")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class CryptographicException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CryptographicException" /> class with default properties.</summary>
		// Token: 0x06001EC5 RID: 7877 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EC5")]
		[Address(RVA = "0x9C6320", Offset = "0x9C5720", VA = "0x109C6320")]
		public CryptographicException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CryptographicException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x06001EC6 RID: 7878 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EC6")]
		[Address(RVA = "0x9C62F0", Offset = "0x9C56F0", VA = "0x109C62F0")]
		public CryptographicException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CryptographicException" /> class with a specified error message in the specified format.</summary>
		/// <param name="format">The format used to output the error message.</param>
		/// <param name="insert">The error message that explains the reason for the exception.</param>
		// Token: 0x06001EC7 RID: 7879 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EC7")]
		[Address(RVA = "0x9C63A0", Offset = "0x9C57A0", VA = "0x109C63A0")]
		public CryptographicException(string format, string insert)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CryptographicException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="inner">The exception that is the cause of the current exception. If the <paramref name="inner" /> parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06001EC8 RID: 7880 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EC8")]
		[Address(RVA = "0x9C6370", Offset = "0x9C5770", VA = "0x109C6370")]
		public CryptographicException(string message, Exception inner)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CryptographicException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x06001EC9 RID: 7881 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EC9")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected CryptographicException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
