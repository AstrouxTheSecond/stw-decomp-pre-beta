using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>The exception that is thrown by the marshaler when it encounters a <see cref="T:System.Runtime.InteropServices.MarshalAsAttribute" /> it does not support.</summary>
	// Token: 0x0200052E RID: 1326
	[Token(Token = "0x200052E")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class MarshalDirectiveException : SystemException
	{
		/// <summary>Initializes a new instance of the <see langword="MarshalDirectiveException" /> class with default properties.</summary>
		// Token: 0x060026FE RID: 9982 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026FE")]
		[Address(RVA = "0x694E60", Offset = "0x694260", VA = "0x10694E60")]
		public MarshalDirectiveException()
		{
		}

		/// <summary>Initializes a new instance of the <see langword="MarshalDirectiveException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that specifies the reason for the exception.</param>
		// Token: 0x060026FF RID: 9983 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026FF")]
		[Address(RVA = "0x694EB0", Offset = "0x6942B0", VA = "0x10694EB0")]
		public MarshalDirectiveException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see langword="MarshalDirectiveException" /> class from serialization data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06002700 RID: 9984 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002700")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected MarshalDirectiveException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
