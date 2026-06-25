using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>The exception that is thrown when a path or fully qualified file name is longer than the system-defined maximum length.</summary>
	// Token: 0x02000284 RID: 644
	[Token(Token = "0x2000284")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class PathTooLongException : IOException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.PathTooLongException" /> class with its HRESULT set to COR_E_PATHTOOLONG.</summary>
		// Token: 0x06001694 RID: 5780 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001694")]
		[Address(RVA = "0x7F0F50", Offset = "0x7F0350", VA = "0x107F0F50")]
		public PathTooLongException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.PathTooLongException" /> class with its message string set to <paramref name="message" /> and its HRESULT set to COR_E_PATHTOOLONG.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error. The content of <paramref name="message" /> is intended to be understood by humans. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		// Token: 0x06001695 RID: 5781 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001695")]
		[Address(RVA = "0x7F0F10", Offset = "0x7F0310", VA = "0x107F0F10")]
		public PathTooLongException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.PathTooLongException" /> class with the specified serialization and context information.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		// Token: 0x06001696 RID: 5782 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001696")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected PathTooLongException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
