using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>The exception that is thrown when one thread acquires a <see cref="T:System.Threading.Mutex" /> object that another thread has abandoned by exiting without releasing it.</summary>
	// Token: 0x02000306 RID: 774
	[Token(Token = "0x2000306")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
	[Serializable]
	public class AbandonedMutexException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.AbandonedMutexException" /> class with default values.</summary>
		// Token: 0x06001B9B RID: 7067 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B9B")]
		[Address(RVA = "0x881070", Offset = "0x880470", VA = "0x10881070")]
		public AbandonedMutexException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.AbandonedMutexException" /> class with a specified index for the abandoned mutex, if applicable, and a <see cref="T:System.Threading.Mutex" /> object that represents the mutex.</summary>
		/// <param name="location">The index of the abandoned mutex in the array of wait handles if the exception is thrown for the <see cref="Overload:System.Threading.WaitHandle.WaitAny" /> method, or -1 if the exception is thrown for the <see cref="Overload:System.Threading.WaitHandle.WaitOne" /> or <see cref="Overload:System.Threading.WaitHandle.WaitAll" /> methods.</param>
		/// <param name="handle">A <see cref="T:System.Threading.Mutex" /> object that represents the abandoned mutex.</param>
		// Token: 0x06001B9C RID: 7068 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B9C")]
		[Address(RVA = "0x880FB0", Offset = "0x8803B0", VA = "0x10880FB0")]
		public AbandonedMutexException(int location, WaitHandle handle)
		{
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B9D")]
		[Address(RVA = "0x880F50", Offset = "0x880350", VA = "0x10880F50")]
		private void SetupException(int location, WaitHandle handle)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.AbandonedMutexException" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains contextual information about the source or destination.</param>
		// Token: 0x06001B9E RID: 7070 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B9E")]
		[Address(RVA = "0x881040", Offset = "0x880440", VA = "0x10881040")]
		protected AbandonedMutexException(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x04000F82 RID: 3970
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000F82")]
		private int m_MutexIndex;

		// Token: 0x04000F83 RID: 3971
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000F83")]
		private Mutex m_Mutex;
	}
}
