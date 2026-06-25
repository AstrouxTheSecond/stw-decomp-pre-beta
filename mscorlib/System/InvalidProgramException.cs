using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when a program contains invalid Microsoft intermediate language (MSIL) or metadata. Generally this indicates a bug in the compiler that generated the program.</summary>
	// Token: 0x0200010C RID: 268
	[Token(Token = "0x200010C")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class InvalidProgramException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.InvalidProgramException" /> class with default properties.</summary>
		// Token: 0x06000971 RID: 2417 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000971")]
		[Address(RVA = "0x82FD40", Offset = "0x82F140", VA = "0x1082FD40")]
		public InvalidProgramException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.InvalidProgramException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x06000972 RID: 2418 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000972")]
		[Address(RVA = "0x82FD10", Offset = "0x82F110", VA = "0x1082FD10")]
		public InvalidProgramException(string message)
		{
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000973")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		internal InvalidProgramException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
