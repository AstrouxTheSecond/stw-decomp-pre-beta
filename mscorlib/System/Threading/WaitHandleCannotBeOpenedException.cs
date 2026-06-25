using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>The exception that is thrown when an attempt is made to open a system mutex, semaphore, or event wait handle that does not exist.</summary>
	// Token: 0x02000338 RID: 824
	[Token(Token = "0x2000338")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
	[Serializable]
	public class WaitHandleCannotBeOpenedException : ApplicationException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.WaitHandleCannotBeOpenedException" /> class with default values.</summary>
		// Token: 0x06001CBD RID: 7357 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CBD")]
		[Address(RVA = "0x9E8D30", Offset = "0x9E8130", VA = "0x109E8D30")]
		public WaitHandleCannotBeOpenedException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.WaitHandleCannotBeOpenedException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x06001CBE RID: 7358 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CBE")]
		[Address(RVA = "0x9E8D00", Offset = "0x9E8100", VA = "0x109E8D00")]
		public WaitHandleCannotBeOpenedException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.WaitHandleCannotBeOpenedException" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains contextual information about the source or destination.</param>
		// Token: 0x06001CBF RID: 7359 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CBF")]
		[Address(RVA = "0x6A03D0", Offset = "0x69F7D0", VA = "0x106A03D0")]
		protected WaitHandleCannotBeOpenedException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
