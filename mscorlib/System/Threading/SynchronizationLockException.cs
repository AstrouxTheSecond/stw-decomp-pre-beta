using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>The exception that is thrown when a method requires the caller to own the lock on a given Monitor, and the method is invoked by a caller that does not own that lock.</summary>
	// Token: 0x02000320 RID: 800
	[Token(Token = "0x2000320")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class SynchronizationLockException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.SynchronizationLockException" /> class with default properties.</summary>
		// Token: 0x06001C1F RID: 7199 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C1F")]
		[Address(RVA = "0x88C960", Offset = "0x88BD60", VA = "0x1088C960")]
		public SynchronizationLockException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.SynchronizationLockException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x06001C20 RID: 7200 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C20")]
		[Address(RVA = "0x88C930", Offset = "0x88BD30", VA = "0x1088C930")]
		public SynchronizationLockException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.SynchronizationLockException" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		// Token: 0x06001C21 RID: 7201 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C21")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected SynchronizationLockException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
