using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	/// <summary>Represents an exception used to communicate task cancellation.</summary>
	// Token: 0x02000366 RID: 870
	[Token(Token = "0x2000366")]
	[Serializable]
	public class TaskCanceledException : OperationCanceledException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.Tasks.TaskCanceledException" /> class with a system-supplied message that describes the error.</summary>
		// Token: 0x06001DE5 RID: 7653 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DE5")]
		[Address(RVA = "0x88C9B0", Offset = "0x88BDB0", VA = "0x1088C9B0")]
		public TaskCanceledException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.Tasks.TaskCanceledException" /> class with a reference to the <see cref="T:System.Threading.Tasks.Task" /> that has been canceled.</summary>
		/// <param name="task">A task that has been canceled.</param>
		// Token: 0x06001DE6 RID: 7654 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DE6")]
		[Address(RVA = "0x88C9F0", Offset = "0x88BDF0", VA = "0x1088C9F0")]
		public TaskCanceledException(Task task)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.Tasks.TaskCanceledException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x06001DE7 RID: 7655 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DE7")]
		[Address(RVA = "0x3D82C0", Offset = "0x3D76C0", VA = "0x103D82C0")]
		protected TaskCanceledException(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x040010E0 RID: 4320
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40010E0")]
		[NonSerialized]
		private Task m_canceledTask;
	}
}
