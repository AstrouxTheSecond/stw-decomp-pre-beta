using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>The exception that is thrown when an I/O error occurs.</summary>
	// Token: 0x02000282 RID: 642
	[Token(Token = "0x2000282")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class IOException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.IOException" /> class with its message string set to the empty string (""), its HRESULT set to COR_E_IO, and its inner exception set to a null reference.</summary>
		// Token: 0x0600166D RID: 5741 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600166D")]
		[Address(RVA = "0x7ED890", Offset = "0x7ECC90", VA = "0x107ED890")]
		public IOException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.IOException" /> class with its message string set to <paramref name="message" />, its HRESULT set to COR_E_IO, and its inner exception set to <see langword="null" />.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error. The content of <paramref name="message" /> is intended to be understood by humans. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		// Token: 0x0600166E RID: 5742 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600166E")]
		[Address(RVA = "0x7ED8E0", Offset = "0x7ECCE0", VA = "0x107ED8E0")]
		public IOException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.IOException" /> class with its message string set to <paramref name="message" /> and its HRESULT user-defined.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error. The content of <paramref name="message" /> is intended to be understood by humans. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		/// <param name="hresult">An integer identifying the error that has occurred.</param>
		// Token: 0x0600166F RID: 5743 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600166F")]
		[Address(RVA = "0x691E00", Offset = "0x691200", VA = "0x10691E00")]
		public IOException(string message, int hresult)
		{
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001670")]
		[Address(RVA = "0x7ED910", Offset = "0x7ECD10", VA = "0x107ED910")]
		internal IOException(string message, int hresult, string maybeFullPath)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.IOException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06001671 RID: 5745 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001671")]
		[Address(RVA = "0x7ED860", Offset = "0x7ECC60", VA = "0x107ED860")]
		public IOException(string message, Exception innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.IOException" /> class with the specified serialization and context information.</summary>
		/// <param name="info">The data for serializing or deserializing the object.</param>
		/// <param name="context">The source and destination for the object.</param>
		// Token: 0x06001672 RID: 5746 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001672")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected IOException(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x04000BBE RID: 3006
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000BBE")]
		[NonSerialized]
		private string _maybeFullPath;
	}
}
