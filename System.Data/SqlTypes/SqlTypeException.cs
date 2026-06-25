using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>The base exception class for the <see cref="N:System.Data.SqlTypes" />.</summary>
	// Token: 0x020000AE RID: 174
	[Token(Token = "0x20000AE")]
	[Serializable]
	public class SqlTypeException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlTypeException" /> class.</summary>
		// Token: 0x06000A02 RID: 2562 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A02")]
		[Address(RVA = "0x24F6F0", Offset = "0x24EAF0", VA = "0x1024F6F0")]
		public SqlTypeException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlTypeException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x06000A03 RID: 2563 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A03")]
		[Address(RVA = "0x24F770", Offset = "0x24EB70", VA = "0x1024F770")]
		public SqlTypeException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlTypeException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		/// <param name="e">The exception that is the cause of the current exception. If the innerException parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06000A04 RID: 2564 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A04")]
		[Address(RVA = "0x24F740", Offset = "0x24EB40", VA = "0x1024F740")]
		public SqlTypeException(string message, Exception e)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlTypeException" /> class with serialized data.</summary>
		/// <param name="si">The object that holds the serialized object data.</param>
		/// <param name="sc">The contextual information about the source or destination.</param>
		// Token: 0x06000A05 RID: 2565 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A05")]
		[Address(RVA = "0x24F680", Offset = "0x24EA80", VA = "0x1024F680")]
		protected SqlTypeException(SerializationInfo si, StreamingContext sc)
		{
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A06")]
		[Address(RVA = "0x24F5F0", Offset = "0x24E9F0", VA = "0x1024F5F0")]
		private static SerializationInfo SqlTypeExceptionSerialization(SerializationInfo si, StreamingContext sc)
		{
			return null;
		}
	}
}
