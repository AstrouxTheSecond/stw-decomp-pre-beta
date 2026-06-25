using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>The base exception type for all COM interop exceptions and structured exception handling (SEH) exceptions.</summary>
	// Token: 0x0200052C RID: 1324
	[Token(Token = "0x200052C")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class ExternalException : SystemException
	{
		/// <summary>Initializes a new instance of the <see langword="ExternalException" /> class with default properties.</summary>
		// Token: 0x060026F4 RID: 9972 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026F4")]
		[Address(RVA = "0x691E30", Offset = "0x691230", VA = "0x10691E30")]
		public ExternalException()
		{
		}

		/// <summary>Initializes a new instance of the <see langword="ExternalException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that specifies the reason for the exception.</param>
		// Token: 0x060026F5 RID: 9973 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026F5")]
		[Address(RVA = "0x691E80", Offset = "0x691280", VA = "0x10691E80")]
		public ExternalException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see langword="ExternalException" /> class with a specified error message and the HRESULT of the error.</summary>
		/// <param name="message">The error message that specifies the reason for the exception.</param>
		/// <param name="errorCode">The HRESULT of the error.</param>
		// Token: 0x060026F6 RID: 9974 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026F6")]
		[Address(RVA = "0x691E00", Offset = "0x691200", VA = "0x10691E00")]
		public ExternalException(string message, int errorCode)
		{
		}

		/// <summary>Initializes a new instance of the <see langword="ExternalException" /> class from serialization data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x060026F7 RID: 9975 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026F7")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected ExternalException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Returns a string that contains the HRESULT of the error.</summary>
		/// <returns>A string that represents the HRESULT.</returns>
		// Token: 0x060026F8 RID: 9976 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60026F8")]
		[Address(RVA = "0x691CA0", Offset = "0x6910A0", VA = "0x10691CA0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}
	}
}
