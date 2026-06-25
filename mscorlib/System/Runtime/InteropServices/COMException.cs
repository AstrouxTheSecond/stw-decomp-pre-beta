using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>The exception that is thrown when an unrecognized HRESULT is returned from a COM method call.</summary>
	// Token: 0x0200052A RID: 1322
	[Token(Token = "0x200052A")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class COMException : ExternalException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.COMException" /> class with default values.</summary>
		// Token: 0x060026F1 RID: 9969 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026F1")]
		[Address(RVA = "0x68D5B0", Offset = "0x68C9B0", VA = "0x1068D5B0")]
		public COMException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.COMException" /> class from serialization data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that holds the serialized object data.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that supplies the contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x060026F2 RID: 9970 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026F2")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected COMException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Converts the contents of the exception to a string.</summary>
		/// <returns>A string containing the <see cref="P:System.Exception.HResult" />, <see cref="P:System.Exception.Message" />, <see cref="P:System.Exception.InnerException" />, and <see cref="P:System.Exception.StackTrace" /> properties of the exception.</returns>
		// Token: 0x060026F3 RID: 9971 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60026F3")]
		[Address(RVA = "0x68D450", Offset = "0x68C850", VA = "0x1068D450", Slot = "3")]
		public override string ToString()
		{
			return null;
		}
	}
}
