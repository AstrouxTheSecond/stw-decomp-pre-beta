using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown for invalid casting or explicit conversion.</summary>
	// Token: 0x0200010A RID: 266
	[Token(Token = "0x200010A")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class InvalidCastException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.InvalidCastException" /> class.</summary>
		// Token: 0x0600096A RID: 2410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600096A")]
		[Address(RVA = "0x82FC10", Offset = "0x82F010", VA = "0x1082FC10")]
		public InvalidCastException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.InvalidCastException" /> class with a specified error message.</summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x0600096B RID: 2411 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600096B")]
		[Address(RVA = "0x82FBE0", Offset = "0x82EFE0", VA = "0x1082FBE0")]
		public InvalidCastException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.InvalidCastException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x0600096C RID: 2412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600096C")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected InvalidCastException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
