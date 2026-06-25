using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>The exception that is thrown when the key specified for accessing an element in a collection does not match any key in the collection.</summary>
	// Token: 0x020005B9 RID: 1465
	[Token(Token = "0x20005B9")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class KeyNotFoundException : SystemException, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.KeyNotFoundException" /> class using default property values.</summary>
		// Token: 0x06002ADA RID: 10970 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002ADA")]
		[Address(RVA = "0x7351E0", Offset = "0x7345E0", VA = "0x107351E0")]
		public KeyNotFoundException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.KeyNotFoundException" /> class with the specified error message.</summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x06002ADB RID: 10971 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002ADB")]
		[Address(RVA = "0x7351B0", Offset = "0x7345B0", VA = "0x107351B0")]
		public KeyNotFoundException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.KeyNotFoundException" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		// Token: 0x06002ADC RID: 10972 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002ADC")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected KeyNotFoundException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
