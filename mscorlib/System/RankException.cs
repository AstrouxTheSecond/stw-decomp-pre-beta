using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when an array with the wrong number of dimensions is passed to a method.</summary>
	// Token: 0x02000125 RID: 293
	[Token(Token = "0x2000125")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class RankException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.RankException" /> class.</summary>
		// Token: 0x06000A22 RID: 2594 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A22")]
		[Address(RVA = "0xB0B480", Offset = "0xB0A880", VA = "0x10B0B480")]
		public RankException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.RankException" /> class with a specified error message.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error.</param>
		// Token: 0x06000A23 RID: 2595 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A23")]
		[Address(RVA = "0xB0B450", Offset = "0xB0A850", VA = "0x10B0B450")]
		public RankException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.RankException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x06000A24 RID: 2596 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A24")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected RankException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
