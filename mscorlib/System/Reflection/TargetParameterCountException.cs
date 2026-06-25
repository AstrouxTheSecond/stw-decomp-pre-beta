using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>The exception that is thrown when the number of parameters for an invocation does not match the number expected. This class cannot be inherited.</summary>
	// Token: 0x0200022B RID: 555
	[Token(Token = "0x200022B")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class TargetParameterCountException : ApplicationException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.TargetParameterCountException" /> class with an empty message string and the root cause of the exception.</summary>
		// Token: 0x06001333 RID: 4915 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001333")]
		[Address(RVA = "0x6A0530", Offset = "0x69F930", VA = "0x106A0530")]
		public TargetParameterCountException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.TargetParameterCountException" /> class with its message string set to the given message and the root cause exception.</summary>
		/// <param name="message">A <see langword="String" /> describing the reason this exception was thrown.</param>
		// Token: 0x06001334 RID: 4916 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001334")]
		[Address(RVA = "0x6A0580", Offset = "0x69F980", VA = "0x106A0580")]
		public TargetParameterCountException(string message)
		{
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001335")]
		[Address(RVA = "0x6A03D0", Offset = "0x69F7D0", VA = "0x106A03D0")]
		internal TargetParameterCountException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
