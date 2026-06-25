using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when there is an internal error in the execution engine of the common language runtime. This class cannot be inherited.</summary>
	// Token: 0x020000E1 RID: 225
	[Token(Token = "0x20000E1")]
	[Obsolete]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x45F90", Offset = "0x45390")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x45F90", Offset = "0x45390")]
	[Serializable]
	public sealed class ExecutionEngineException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ExecutionEngineException" /> class.</summary>
		// Token: 0x06000823 RID: 2083 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000823")]
		[Address(RVA = "0x3E0400", Offset = "0x3DF800", VA = "0x103E0400")]
		public ExecutionEngineException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ExecutionEngineException" /> class with a specified error message.</summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x06000824 RID: 2084 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000824")]
		[Address(RVA = "0x3E0440", Offset = "0x3DF840", VA = "0x103E0440")]
		public ExecutionEngineException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ExecutionEngineException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not a null reference (<see langword="Nothing" /> in Visual Basic), the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06000825 RID: 2085 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000825")]
		[Address(RVA = "0x3E0460", Offset = "0x3DF860", VA = "0x103E0460")]
		public ExecutionEngineException(string message, Exception innerException)
		{
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000826")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		internal ExecutionEngineException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
