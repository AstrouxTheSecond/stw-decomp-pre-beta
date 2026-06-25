using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Security
{
	/// <summary>The exception that is thrown when there is a syntax error in XML parsing. This class cannot be inherited.</summary>
	// Token: 0x02000383 RID: 899
	[Token(Token = "0x2000383")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class XmlSyntaxException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.XmlSyntaxException" /> class with default properties.</summary>
		// Token: 0x06001E81 RID: 7809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E81")]
		[Address(RVA = "0x66F220", Offset = "0x66E620", VA = "0x1066F220")]
		public XmlSyntaxException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.XmlSyntaxException" /> class with the line number where the exception was detected.</summary>
		/// <param name="lineNumber">The line number of the XML stream where the XML syntax error was detected.</param>
		// Token: 0x06001E82 RID: 7810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E82")]
		[Address(RVA = "0xAC2040", Offset = "0xAC1440", VA = "0x10AC2040")]
		public XmlSyntaxException(int lineNumber)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.XmlSyntaxException" /> class with a specified error message and the line number where the exception was detected.</summary>
		/// <param name="lineNumber">The line number of the XML stream where the XML syntax error was detected.</param>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x06001E83 RID: 7811 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E83")]
		[Address(RVA = "0xAC1FD0", Offset = "0xAC13D0", VA = "0x10AC1FD0")]
		public XmlSyntaxException(int lineNumber, string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.XmlSyntaxException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x06001E84 RID: 7812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E84")]
		[Address(RVA = "0x66F230", Offset = "0x66E630", VA = "0x1066F230")]
		public XmlSyntaxException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.XmlSyntaxException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="inner">The exception that is the cause of the current exception. If the <paramref name="inner" /> parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06001E85 RID: 7813 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E85")]
		[Address(RVA = "0x545080", Offset = "0x544480", VA = "0x10545080")]
		public XmlSyntaxException(string message, Exception inner)
		{
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E86")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		internal XmlSyntaxException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
