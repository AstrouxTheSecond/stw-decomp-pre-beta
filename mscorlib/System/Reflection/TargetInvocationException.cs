using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>The exception that is thrown by methods invoked through reflection. This class cannot be inherited.</summary>
	// Token: 0x0200022A RID: 554
	[Token(Token = "0x200022A")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class TargetInvocationException : ApplicationException
	{
		// Token: 0x0600132F RID: 4911 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600132F")]
		[Address(RVA = "0x6A0450", Offset = "0x69F850", VA = "0x106A0450")]
		private TargetInvocationException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.TargetInvocationException" /> class with a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="inner">The exception that is the cause of the current exception. If the <paramref name="inner" /> parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06001330 RID: 4912 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001330")]
		[Address(RVA = "0x6A04A0", Offset = "0x69F8A0", VA = "0x106A04A0")]
		public TargetInvocationException(Exception inner)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.TargetInvocationException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="inner">The exception that is the cause of the current exception. If the <paramref name="inner" /> parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06001331 RID: 4913 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001331")]
		[Address(RVA = "0x6A0500", Offset = "0x69F900", VA = "0x106A0500")]
		public TargetInvocationException(string message, Exception inner)
		{
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001332")]
		[Address(RVA = "0x6A03D0", Offset = "0x69F7D0", VA = "0x106A03D0")]
		internal TargetInvocationException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
