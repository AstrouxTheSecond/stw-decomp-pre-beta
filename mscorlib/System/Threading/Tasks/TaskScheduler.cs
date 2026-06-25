using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	/// <summary>Represents an object that handles the low-level work of queuing tasks onto threads.</summary>
	// Token: 0x02000373 RID: 883
	[Token(Token = "0x2000373")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x21480", Offset = "0x20880")]
	[DebuggerTypeProxy(typeof(TaskScheduler.SystemThreadingTasks_TaskSchedulerDebugView))]
	public abstract class TaskScheduler
	{
		/// <summary>Queues a <see cref="T:System.Threading.Tasks.Task" /> to the scheduler.</summary>
		/// <param name="task">The <see cref="T:System.Threading.Tasks.Task" /> to be queued.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="task" /> argument is null.</exception>
		// Token: 0x06001E26 RID: 7718
		[Token(Token = "0x6001E26")]
		[Address(Slot = "4")]
		protected internal abstract void QueueTask(Task task);

		/// <summary>Determines whether the provided <see cref="T:System.Threading.Tasks.Task" /> can be executed synchronously in this call, and if it can, executes it.</summary>
		/// <param name="task">The <see cref="T:System.Threading.Tasks.Task" /> to be executed.</param>
		/// <param name="taskWasPreviouslyQueued">A Boolean denoting whether or not task has previously been queued. If this parameter is True, then the task may have been previously queued (scheduled); if False, then the task is known not to have been queued, and this call is being made in order to execute the task inline without queuing it.</param>
		/// <returns>A Boolean value indicating whether the task was executed inline.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="task" /> argument is null.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <paramref name="task" /> was already executed.</exception>
		// Token: 0x06001E27 RID: 7719
		[Token(Token = "0x6001E27")]
		[Address(Slot = "5")]
		protected abstract bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued);

		// Token: 0x06001E28 RID: 7720 RVA: 0x000133B0 File Offset: 0x000115B0
		[Token(Token = "0x6001E28")]
		[Address(RVA = "0x88EAD0", Offset = "0x88DED0", VA = "0x1088EAD0")]
		internal bool TryRunInline(Task task, bool taskWasPreviouslyQueued)
		{
			return default(bool);
		}

		/// <summary>Attempts to dequeue a <see cref="T:System.Threading.Tasks.Task" /> that was previously queued to this scheduler.</summary>
		/// <param name="task">The <see cref="T:System.Threading.Tasks.Task" /> to be dequeued.</param>
		/// <returns>A Boolean denoting whether the <paramref name="task" /> argument was successfully dequeued.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="task" /> argument is null.</exception>
		// Token: 0x06001E29 RID: 7721 RVA: 0x000133C8 File Offset: 0x000115C8
		[Token(Token = "0x6001E29")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "6")]
		protected internal virtual bool TryDequeue(Task task)
		{
			return default(bool);
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E2A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
		internal virtual void NotifyWorkItemProgress()
		{
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06001E2B RID: 7723 RVA: 0x000133E0 File Offset: 0x000115E0
		[Token(Token = "0x17000414")]
		internal virtual bool RequiresAtomicStartTransition
		{
			[Token(Token = "0x6001E2B")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001E2C RID: 7724 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E2C")]
		[Address(RVA = "0x88E910", Offset = "0x88DD10", VA = "0x1088E910")]
		internal void InternalQueueTask(Task task)
		{
		}

		/// <summary>Initializes the <see cref="T:System.Threading.Tasks.TaskScheduler" />.</summary>
		// Token: 0x06001E2D RID: 7725 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E2D")]
		[Address(RVA = "0x88EDE0", Offset = "0x88E1E0", VA = "0x1088EDE0")]
		protected TaskScheduler()
		{
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E2E")]
		[Address(RVA = "0x88E850", Offset = "0x88DC50", VA = "0x1088E850")]
		private void AddToActiveTaskSchedulers()
		{
		}

		/// <summary>Gets the default <see cref="T:System.Threading.Tasks.TaskScheduler" /> instance that is provided by the .NET Framework.</summary>
		/// <returns>Returns the default <see cref="T:System.Threading.Tasks.TaskScheduler" /> instance.</returns>
		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06001E2F RID: 7727 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000415")]
		public static TaskScheduler Default
		{
			[Token(Token = "0x6001E2F")]
			[Address(RVA = "0x88EFC0", Offset = "0x88E3C0", VA = "0x1088EFC0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Threading.Tasks.TaskScheduler" /> associated with the currently executing task.</summary>
		/// <returns>Returns the <see cref="T:System.Threading.Tasks.TaskScheduler" /> associated with the currently executing task.</returns>
		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06001E30 RID: 7728 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000416")]
		public static TaskScheduler Current
		{
			[Token(Token = "0x6001E30")]
			[Address(RVA = "0x88EF00", Offset = "0x88E300", VA = "0x1088EF00")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06001E31 RID: 7729 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000417")]
		internal static TaskScheduler InternalCurrent
		{
			[Token(Token = "0x6001E31")]
			[Address(RVA = "0x88F0B0", Offset = "0x88E4B0", VA = "0x1088F0B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the unique ID for this <see cref="T:System.Threading.Tasks.TaskScheduler" />.</summary>
		/// <returns>Returns the unique ID for this <see cref="T:System.Threading.Tasks.TaskScheduler" />.</returns>
		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06001E32 RID: 7730 RVA: 0x000133F8 File Offset: 0x000115F8
		[Token(Token = "0x17000418")]
		public int Id
		{
			[Token(Token = "0x6001E32")]
			[Address(RVA = "0x88F010", Offset = "0x88E410", VA = "0x1088F010")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E33")]
		[Address(RVA = "0x88E940", Offset = "0x88DD40", VA = "0x1088E940")]
		internal static void PublishUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs ueea)
		{
		}

		// Token: 0x06001E34 RID: 7732 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001E34")]
		[Address(RVA = "0x88ED70", Offset = "0x88E170", VA = "0x1088ED70")]
		static TaskScheduler()
		{
		}

		// Token: 0x040010FE RID: 4350
		[Token(Token = "0x40010FE")]
		private static ConditionalWeakTable<TaskScheduler, object> s_activeTaskSchedulers;

		// Token: 0x040010FF RID: 4351
		[Token(Token = "0x40010FF")]
		private static readonly TaskScheduler s_defaultTaskScheduler;

		// Token: 0x04001100 RID: 4352
		[Token(Token = "0x4001100")]
		internal static int s_taskSchedulerIdCounter;

		// Token: 0x04001101 RID: 4353
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001101")]
		private int m_taskSchedulerId;

		// Token: 0x04001102 RID: 4354
		[Token(Token = "0x4001102")]
		private static EventHandler<UnobservedTaskExceptionEventArgs> _unobservedTaskException;

		// Token: 0x04001103 RID: 4355
		[Token(Token = "0x4001103")]
		private static readonly object _unobservedTaskExceptionLockObject;

		// Token: 0x02000374 RID: 884
		[Token(Token = "0x2000374")]
		internal sealed class SystemThreadingTasks_TaskSchedulerDebugView
		{
		}
	}
}
