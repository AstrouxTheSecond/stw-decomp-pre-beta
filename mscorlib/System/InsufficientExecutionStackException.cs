using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when there is insufficient execution stack available to allow most methods to execute.</summary>
	// Token: 0x02000106 RID: 262
	[Token(Token = "0x2000106")]
	[Serializable]
	public sealed class InsufficientExecutionStackException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.InsufficientExecutionStackException" /> class.</summary>
		// Token: 0x0600090C RID: 2316 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600090C")]
		[Address(RVA = "0x82DC40", Offset = "0x82D040", VA = "0x1082DC40")]
		public InsufficientExecutionStackException()
		{
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600090D")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		private InsufficientExecutionStackException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
