using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>The exception that is thrown when something has gone wrong during remoting.</summary>
	// Token: 0x02000462 RID: 1122
	[Token(Token = "0x2000462")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class RemotingException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.RemotingException" /> class with default properties.</summary>
		// Token: 0x060023AA RID: 9130 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023AA")]
		[Address(RVA = "0x66F220", Offset = "0x66E620", VA = "0x1066F220")]
		public RemotingException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.RemotingException" /> class with a specified message.</summary>
		/// <param name="message">The error message that explains why the exception occurred.</param>
		// Token: 0x060023AB RID: 9131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023AB")]
		[Address(RVA = "0x66F230", Offset = "0x66E630", VA = "0x1066F230")]
		public RemotingException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.RemotingException" /> class from serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination of the exception.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060023AC RID: 9132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023AC")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected RemotingException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.RemotingException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains why the exception occurred.</param>
		/// <param name="InnerException">The exception that is the cause of the current exception. If the <paramref name="InnerException" /> parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x060023AD RID: 9133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023AD")]
		[Address(RVA = "0x545080", Offset = "0x544480", VA = "0x10545080")]
		public RemotingException(string message, Exception InnerException)
		{
		}
	}
}
