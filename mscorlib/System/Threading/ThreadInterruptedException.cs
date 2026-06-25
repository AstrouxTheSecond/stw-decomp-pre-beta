using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>The exception that is thrown when a <see cref="T:System.Threading.Thread" /> is interrupted while it is in a waiting state.</summary>
	// Token: 0x02000325 RID: 805
	[Token(Token = "0x2000325")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class ThreadInterruptedException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.ThreadInterruptedException" /> class with default properties.</summary>
		// Token: 0x06001C61 RID: 7265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C61")]
		[Address(RVA = "0x9D5980", Offset = "0x9D4D80", VA = "0x109D5980")]
		public ThreadInterruptedException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.ThreadInterruptedException" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		// Token: 0x06001C62 RID: 7266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C62")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected ThreadInterruptedException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
