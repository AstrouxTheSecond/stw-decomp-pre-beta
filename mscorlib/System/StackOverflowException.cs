using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when the execution stack overflows because it contains too many nested method calls. This class cannot be inherited.</summary>
	// Token: 0x02000130 RID: 304
	[Token(Token = "0x2000130")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class StackOverflowException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.StackOverflowException" /> class, setting the <see cref="P:System.Exception.Message" /> property of the new instance to a system-supplied message that describes the error, such as "The requested operation caused a stack overflow." This message takes into account the current system culture.</summary>
		// Token: 0x06000AFE RID: 2814 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AFE")]
		[Address(RVA = "0xA3B620", Offset = "0xA3AA20", VA = "0x10A3B620")]
		public StackOverflowException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.StackOverflowException" /> class with a specified error message.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error. The content of message is intended to be understood by humans. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		// Token: 0x06000AFF RID: 2815 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AFF")]
		[Address(RVA = "0xA3B5F0", Offset = "0xA3A9F0", VA = "0x10A3B5F0")]
		public StackOverflowException(string message)
		{
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B00")]
		[Address(RVA = "0xA3B590", Offset = "0xA3A990", VA = "0x10A3B590")]
		internal StackOverflowException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
