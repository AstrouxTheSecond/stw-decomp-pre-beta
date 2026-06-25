using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>The exception that is thrown when reading is attempted past the end of a stream.</summary>
	// Token: 0x02000277 RID: 631
	[Token(Token = "0x2000277")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class EndOfStreamException : IOException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.EndOfStreamException" /> class with its message string set to a system-supplied message and its HRESULT set to COR_E_ENDOFSTREAM.</summary>
		// Token: 0x0600162E RID: 5678 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600162E")]
		[Address(RVA = "0x7E8AC0", Offset = "0x7E7EC0", VA = "0x107E8AC0")]
		public EndOfStreamException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.EndOfStreamException" /> class with its message string set to <paramref name="message" /> and its HRESULT set to COR_E_ENDOFSTREAM.</summary>
		/// <param name="message">A string that describes the error. The content of <paramref name="message" /> is intended to be understood by humans. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		// Token: 0x0600162F RID: 5679 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600162F")]
		[Address(RVA = "0x7E8A80", Offset = "0x7E7E80", VA = "0x107E8A80")]
		public EndOfStreamException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.EndOfStreamException" /> class with the specified serialization and context information.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		// Token: 0x06001630 RID: 5680 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001630")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected EndOfStreamException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
