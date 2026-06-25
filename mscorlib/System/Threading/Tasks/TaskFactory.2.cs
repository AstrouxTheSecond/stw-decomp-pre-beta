using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	/// <summary>Provides support for creating and scheduling <see cref="T:System.Threading.Tasks.Task" /> objects.</summary>
	// Token: 0x02000371 RID: 881
	[Token(Token = "0x2000371")]
	public class TaskFactory
	{
		/// <summary>Initializes a <see cref="T:System.Threading.Tasks.TaskFactory" /> instance with the default configuration.</summary>
		// Token: 0x06001E1C RID: 7708 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E1C")]
		[Address(RVA = "0x88E260", Offset = "0x88D660", VA = "0x1088E260")]
		public TaskFactory()
		{
		}

		/// <summary>Initializes a <see cref="T:System.Threading.Tasks.TaskFactory" /> instance with the specified configuration.</summary>
		/// <param name="cancellationToken">The default <see cref="P:System.Threading.Tasks.TaskFactory.CancellationToken" /> that will be assigned to tasks created by this <see cref="T:System.Threading.Tasks.TaskFactory" /> unless another CancellationToken is explicitly specified while calling the factory methods.</param>
		/// <param name="creationOptions">The default <see cref="T:System.Threading.Tasks.TaskCreationOptions" /> to use when creating tasks with this TaskFactory.</param>
		/// <param name="continuationOptions">The default <see cref="T:System.Threading.Tasks.TaskContinuationOptions" /> to use when creating continuation tasks with this TaskFactory.</param>
		/// <param name="scheduler">The default <see cref="T:System.Threading.Tasks.TaskScheduler" /> to use to schedule any Tasks created with this TaskFactory. A null value indicates that TaskScheduler.Current should be used.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="creationOptions" /> argument specifies an invalid <see cref="T:System.Threading.Tasks.TaskCreationOptions" /> value. For more information, see the Remarks for <see cref="M:System.Threading.Tasks.TaskFactory.FromAsync(System.Func{System.AsyncCallback,System.Object,System.IAsyncResult},System.Action{System.IAsyncResult},System.Object,System.Threading.Tasks.TaskCreationOptions)" />.  
		///  -or-  
		///  The <paramref name="continuationOptions" /> argument specifies an invalid value.</exception>
		// Token: 0x06001E1D RID: 7709 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E1D")]
		[Address(RVA = "0x88E0F0", Offset = "0x88D4F0", VA = "0x1088E0F0")]
		public TaskFactory(CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskContinuationOptions continuationOptions, TaskScheduler scheduler)
		{
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E1E")]
		[Address(RVA = "0x88DC30", Offset = "0x88D030", VA = "0x1088DC30")]
		internal static void CheckCreationOptions(TaskCreationOptions creationOptions)
		{
		}

		/// <summary>Creates and starts a <see cref="T:System.Threading.Tasks.Task" />.</summary>
		/// <param name="action">The action delegate to execute asynchronously.</param>
		/// <param name="state">An object containing data to be used by the <paramref name="action" /> delegate.</param>
		/// <param name="cancellationToken">The <see cref="P:System.Threading.Tasks.TaskFactory.CancellationToken" /> that will be assigned to the new task.</param>
		/// <param name="creationOptions">A TaskCreationOptions value that controls the behavior of the created <see cref="T:System.Threading.Tasks.Task" /></param>
		/// <param name="scheduler">The <see cref="T:System.Threading.Tasks.TaskScheduler" /> that is used to schedule the created <see cref="T:System.Threading.Tasks.Task" />.</param>
		/// <returns>The started <see cref="T:System.Threading.Tasks.Task" />.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The provided <see cref="T:System.Threading.CancellationToken" /> has already been disposed.</exception>
		/// <exception cref="T:System.ArgumentNullException">The exception that is thrown when the <paramref name="action" /> argument is null.  
		///  -or-  
		///  The exception that is thrown when the <paramref name="scheduler" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The exception that is thrown when the <paramref name="creationOptions" /> argument specifies an invalid TaskCreationOptions value. The exception that is thrown when the <paramref name="creationOptions" /> argument specifies an invalid TaskCreationOptions value. For more information, see the Remarks for <see cref="M:System.Threading.Tasks.TaskFactory.FromAsync(System.Func{System.AsyncCallback,System.Object,System.IAsyncResult},System.Action{System.IAsyncResult},System.Object,System.Threading.Tasks.TaskCreationOptions)" /></exception>
		// Token: 0x06001E1F RID: 7711 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E1F")]
		[Address(RVA = "0x88E030", Offset = "0x88D430", VA = "0x1088E030")]
		public Task StartNew(Action<object> action, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler)
		{
			return null;
		}

		/// <summary>Creates and starts a <see cref="T:System.Threading.Tasks.Task`1" />.</summary>
		/// <param name="function">A function delegate that returns the future result to be available through the <see cref="T:System.Threading.Tasks.Task`1" />.</param>
		/// <param name="state">An object containing data to be used by the <paramref name="function" /> delegate.</param>
		/// <param name="cancellationToken">The <see cref="P:System.Threading.Tasks.TaskFactory.CancellationToken" /> that will be assigned to the new task.</param>
		/// <param name="creationOptions">A TaskCreationOptions value that controls the behavior of the created <see cref="T:System.Threading.Tasks.Task`1" />.</param>
		/// <param name="scheduler">The <see cref="T:System.Threading.Tasks.TaskScheduler" /> that is used to schedule the created <see cref="T:System.Threading.Tasks.Task`1" />.</param>
		/// <typeparam name="TResult">The type of the result available through the <see cref="T:System.Threading.Tasks.Task`1" />.</typeparam>
		/// <returns>The started <see cref="T:System.Threading.Tasks.Task`1" />.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The provided <see cref="T:System.Threading.CancellationToken" /> has already been disposed.</exception>
		/// <exception cref="T:System.ArgumentNullException">The exception that is thrown when the <paramref name="function" /> argument is null.  
		///  -or-  
		///  The exception that is thrown when the <paramref name="scheduler" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The exception that is thrown when the <paramref name="creationOptions" /> argument specifies an invalid TaskCreationOptions value. The exception that is thrown when the <paramref name="creationOptions" /> argument specifies an invalid TaskCreationOptions value. For more information, see the Remarks for <see cref="M:System.Threading.Tasks.TaskFactory.FromAsync(System.Func{System.AsyncCallback,System.Object,System.IAsyncResult},System.Action{System.IAsyncResult},System.Object,System.Threading.Tasks.TaskCreationOptions)" /></exception>
		// Token: 0x06001E20 RID: 7712 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E20")]
		[Address(RVA = "0x5AADF0", Offset = "0x5AA1F0", VA = "0x105AADF0")]
		public Task<TResult> StartNew<TResult>(Func<object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler)
		{
			return null;
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E21")]
		[Address(RVA = "0x88DC90", Offset = "0x88D090", VA = "0x1088DC90")]
		internal static void CheckFromAsyncOptions(TaskCreationOptions creationOptions, bool hasBeginMethod)
		{
		}

		// Token: 0x06001E22 RID: 7714 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E22")]
		[Address(RVA = "0x88DE60", Offset = "0x88D260", VA = "0x1088DE60")]
		internal static Task<Task> CommonCWAnyLogic(IList<Task> tasks)
		{
			return null;
		}

		// Token: 0x06001E23 RID: 7715 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E23")]
		[Address(RVA = "0x88DD70", Offset = "0x88D170", VA = "0x1088DD70")]
		internal static void CheckMultiTaskContinuationOptions(TaskContinuationOptions continuationOptions)
		{
		}

		// Token: 0x040010F8 RID: 4344
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40010F8")]
		private CancellationToken m_defaultCancellationToken;

		// Token: 0x040010F9 RID: 4345
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40010F9")]
		private TaskScheduler m_defaultScheduler;

		// Token: 0x040010FA RID: 4346
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40010FA")]
		private TaskCreationOptions m_defaultCreationOptions;

		// Token: 0x040010FB RID: 4347
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40010FB")]
		private TaskContinuationOptions m_defaultContinuationOptions;

		// Token: 0x02000372 RID: 882
		[Token(Token = "0x2000372")]
		internal sealed class CompleteOnInvokePromise : Task<Task>, ITaskCompletionAction
		{
			// Token: 0x06001E24 RID: 7716 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001E24")]
			[Address(RVA = "0x883E00", Offset = "0x883200", VA = "0x10883E00")]
			public CompleteOnInvokePromise(IList<Task> tasks)
			{
			}

			// Token: 0x06001E25 RID: 7717 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001E25")]
			[Address(RVA = "0x883C80", Offset = "0x883080", VA = "0x10883C80", Slot = "20")]
			public void Invoke(Task completingTask)
			{
			}

			// Token: 0x040010FC RID: 4348
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x40010FC")]
			private IList<Task> _tasks;

			// Token: 0x040010FD RID: 4349
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x40010FD")]
			private int m_firstTaskAlreadyCompleted;
		}
	}
}
