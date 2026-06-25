using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>The exception that is thrown in <see cref="M:System.Type.FindMembers(System.Reflection.MemberTypes,System.Reflection.BindingFlags,System.Reflection.MemberFilter,System.Object)" /> when the filter criteria is not valid for the type of filter you are using.</summary>
	// Token: 0x02000215 RID: 533
	[Token(Token = "0x2000215")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class InvalidFilterCriteriaException : ApplicationException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.InvalidFilterCriteriaException" /> class with the default properties.</summary>
		// Token: 0x060012CE RID: 4814 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012CE")]
		[Address(RVA = "0xB008D0", Offset = "0xAFFCD0", VA = "0x10B008D0")]
		public InvalidFilterCriteriaException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.InvalidFilterCriteriaException" /> class with the given HRESULT and message string.</summary>
		/// <param name="message">The message text for the exception.</param>
		// Token: 0x060012CF RID: 4815 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012CF")]
		[Address(RVA = "0xB00920", Offset = "0xAFFD20", VA = "0x10B00920")]
		public InvalidFilterCriteriaException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.InvalidFilterCriteriaException" /> class with the specified serialization and context information.</summary>
		/// <param name="info">A <see langword="SerializationInfo" /> object that contains the information required to serialize this instance.</param>
		/// <param name="context">A <see langword="StreamingContext" /> object that contains the source and destination of the serialized stream associated with this instance.</param>
		// Token: 0x060012D0 RID: 4816 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012D0")]
		[Address(RVA = "0x6A03D0", Offset = "0x69F7D0", VA = "0x106A03D0")]
		protected InvalidFilterCriteriaException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
