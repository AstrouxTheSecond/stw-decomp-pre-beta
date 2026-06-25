using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>The exception that is thrown when an error occurs while accessing the network through a pluggable protocol.</summary>
	// Token: 0x0200017B RID: 379
	[Token(Token = "0x200017B")]
	[Serializable]
	public class WebException : InvalidOperationException, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.WebException" /> class.</summary>
		// Token: 0x06000817 RID: 2071 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000817")]
		[Address(RVA = "0x554AB0", Offset = "0x553EB0", VA = "0x10554AB0")]
		public WebException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.WebException" /> class with the specified error message.</summary>
		/// <param name="message">The text of the error message.</param>
		// Token: 0x06000818 RID: 2072 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000818")]
		[Address(RVA = "0x554BA0", Offset = "0x553FA0", VA = "0x10554BA0")]
		public WebException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.WebException" /> class with the specified error message and nested exception.</summary>
		/// <param name="message">The text of the error message.</param>
		/// <param name="innerException">A nested exception.</param>
		// Token: 0x06000819 RID: 2073 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000819")]
		[Address(RVA = "0x554B80", Offset = "0x553F80", VA = "0x10554B80")]
		public WebException(string message, Exception innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.WebException" /> class with the specified error message and status.</summary>
		/// <param name="message">The text of the error message.</param>
		/// <param name="status">One of the <see cref="T:System.Net.WebExceptionStatus" /> values.</param>
		// Token: 0x0600081A RID: 2074 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600081A")]
		[Address(RVA = "0x554BC0", Offset = "0x553FC0", VA = "0x10554BC0")]
		public WebException(string message, WebExceptionStatus status)
		{
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600081B")]
		[Address(RVA = "0x554D00", Offset = "0x554100", VA = "0x10554D00")]
		internal WebException(string message, WebExceptionStatus status, WebExceptionInternalStatus internalStatus, Exception innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.WebException" /> class with the specified error message, nested exception, status, and response.</summary>
		/// <param name="message">The text of the error message.</param>
		/// <param name="innerException">A nested exception.</param>
		/// <param name="status">One of the <see cref="T:System.Net.WebExceptionStatus" /> values.</param>
		/// <param name="response">A <see cref="T:System.Net.WebResponse" /> instance that contains the response from the remote host.</param>
		// Token: 0x0600081C RID: 2076 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600081C")]
		[Address(RVA = "0x554C20", Offset = "0x554020", VA = "0x10554C20")]
		public WebException(string message, Exception innerException, WebExceptionStatus status, WebResponse response)
		{
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600081D")]
		[Address(RVA = "0x554B00", Offset = "0x553F00", VA = "0x10554B00")]
		internal WebException(string message, string data, Exception innerException, WebExceptionStatus status, WebResponse response)
		{
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600081E")]
		[Address(RVA = "0x554A50", Offset = "0x553E50", VA = "0x10554A50")]
		internal WebException(string message, Exception innerException, WebExceptionStatus status, WebResponse response, WebExceptionInternalStatus internalStatus)
		{
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600081F")]
		[Address(RVA = "0x554C80", Offset = "0x554080", VA = "0x10554C80")]
		internal WebException(string message, string data, Exception innerException, WebExceptionStatus status, WebResponse response, WebExceptionInternalStatus internalStatus)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.WebException" /> class from the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> instances.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that contains the information required to serialize the new <see cref="T:System.Net.WebException" />.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains the source of the serialized stream that is associated with the new <see cref="T:System.Net.WebException" />.</param>
		// Token: 0x06000820 RID: 2080 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000820")]
		[Address(RVA = "0x554AD0", Offset = "0x553ED0", VA = "0x10554AD0")]
		protected WebException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Serializes this instance into the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</summary>
		/// <param name="serializationInfo">The object into which this <see cref="T:System.Net.WebException" /> will be serialized.</param>
		/// <param name="streamingContext">The destination of the serialization.</param>
		// Token: 0x06000821 RID: 2081 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000821")]
		[Address(RVA = "0x554A20", Offset = "0x553E20", VA = "0x10554A20", Slot = "4")]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> instance with the data needed to serialize the <see cref="T:System.Net.WebException" />.</summary>
		/// <param name="serializationInfo">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to be used.</param>
		/// <param name="streamingContext">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> to be used.</param>
		// Token: 0x06000822 RID: 2082 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000822")]
		[Address(RVA = "0x554A00", Offset = "0x553E00", VA = "0x10554A00", Slot = "10")]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Gets the status of the response.</summary>
		/// <returns>One of the <see cref="T:System.Net.WebExceptionStatus" /> values.</returns>
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x00004EC0 File Offset: 0x000030C0
		[Token(Token = "0x17000158")]
		public WebExceptionStatus Status
		{
			[Token(Token = "0x6000823")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return WebExceptionStatus.Success;
			}
		}

		// Token: 0x0400058D RID: 1421
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400058D")]
		private WebExceptionStatus m_Status;

		// Token: 0x0400058E RID: 1422
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400058E")]
		private WebResponse m_Response;

		// Token: 0x0400058F RID: 1423
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400058F")]
		[NonSerialized]
		private WebExceptionInternalStatus m_InternalStatus;
	}
}
