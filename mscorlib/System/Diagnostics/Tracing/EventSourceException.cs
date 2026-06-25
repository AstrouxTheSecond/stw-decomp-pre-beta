using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>The exception that is thrown when an error occurs during event tracing for Windows (ETW).</summary>
	// Token: 0x02000646 RID: 1606
	[Token(Token = "0x2000646")]
	[Serializable]
	public class EventSourceException : Exception
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Tracing.EventSourceException" /> class.</summary>
		// Token: 0x06002DC2 RID: 11714 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DC2")]
		[Address(RVA = "0x3DF280", Offset = "0x3DE680", VA = "0x103DF280")]
		public EventSourceException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Tracing.EventSourceException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that is the cause of the current exception, or <see langword="null" /> if no inner exception is specified.</param>
		// Token: 0x06002DC3 RID: 11715 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DC3")]
		[Address(RVA = "0x3DF210", Offset = "0x3DE610", VA = "0x103DF210")]
		public EventSourceException(string message, Exception innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Tracing.EventSourceException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x06002DC4 RID: 11716 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DC4")]
		[Address(RVA = "0x3DF1B0", Offset = "0x3DE5B0", VA = "0x103DF1B0")]
		protected EventSourceException(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06002DC5 RID: 11717 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DC5")]
		[Address(RVA = "0x3DF140", Offset = "0x3DE540", VA = "0x103DF140")]
		internal EventSourceException(Exception innerException)
		{
		}
	}
}
