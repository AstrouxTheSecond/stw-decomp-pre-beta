using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	/// <summary>Represents an exception used to communicate an invalid operation by a <see cref="T:System.Threading.Tasks.TaskScheduler" />.</summary>
	// Token: 0x02000376 RID: 886
	[Token(Token = "0x2000376")]
	[Serializable]
	public class TaskSchedulerException : Exception
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.Tasks.TaskSchedulerException" /> class with a system-supplied message that describes the error.</summary>
		// Token: 0x06001E36 RID: 7734 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E36")]
		[Address(RVA = "0x88E770", Offset = "0x88DB70", VA = "0x1088E770")]
		public TaskSchedulerException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.Tasks.TaskSchedulerException" /> class using the default error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="innerException">The exception that is the cause of the current exception.</param>
		// Token: 0x06001E37 RID: 7735 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E37")]
		[Address(RVA = "0x88E7E0", Offset = "0x88DBE0", VA = "0x1088E7E0")]
		public TaskSchedulerException(Exception innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.Tasks.TaskSchedulerException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x06001E38 RID: 7736 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E38")]
		[Address(RVA = "0x88E710", Offset = "0x88DB10", VA = "0x1088E710")]
		protected TaskSchedulerException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
