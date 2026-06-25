using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Represents the exception that is thrown when an attempt is made to invoke an invalid target.</summary>
	// Token: 0x02000229 RID: 553
	[Token(Token = "0x2000229")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class TargetException : ApplicationException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.TargetException" /> class with an empty message and the root cause of the exception.</summary>
		// Token: 0x0600132C RID: 4908 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600132C")]
		[Address(RVA = "0x6A03F0", Offset = "0x69F7F0", VA = "0x106A03F0")]
		public TargetException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.TargetException" /> class with the given message and the root cause exception.</summary>
		/// <param name="message">A <see langword="String" /> describing the reason why the exception occurred.</param>
		// Token: 0x0600132D RID: 4909 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600132D")]
		[Address(RVA = "0x6A0420", Offset = "0x69F820", VA = "0x106A0420")]
		public TargetException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.TargetException" /> class with the specified serialization and context information.</summary>
		/// <param name="info">The data for serializing or deserializing the object.</param>
		/// <param name="context">The source of and destination for the object.</param>
		// Token: 0x0600132E RID: 4910 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600132E")]
		[Address(RVA = "0x6A03D0", Offset = "0x69F7D0", VA = "0x106A03D0")]
		protected TargetException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
