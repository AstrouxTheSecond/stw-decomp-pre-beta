using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	/// <summary>Represents an asynchronous operation.</summary>
	// Token: 0x02000358 RID: 856
	[Token(Token = "0x2000358")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x20B90", Offset = "0x1FF90")]
	[DebuggerTypeProxy(typeof(SystemThreadingTasks_TaskDebugView))]
	public class Task : IThreadPoolWorkItem, IAsyncResult, IDisposable
	{
		// Token: 0x06001D4B RID: 7499 RVA: 0x00012F30 File Offset: 0x00011130
		[Token(Token = "0x6001D4B")]
		[Address(RVA = "0x88FD70", Offset = "0x88F170", VA = "0x1088FD70")]
		[FriendAccessAllowed]
		internal static bool AddToActiveTasks(Task task)
		{
			return default(bool);
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D4C")]
		[Address(RVA = "0x893B30", Offset = "0x892F30", VA = "0x10893B30")]
		[FriendAccessAllowed]
		internal static void RemoveFromActiveTasks(int taskId)
		{
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D4D")]
		[Address(RVA = "0x895760", Offset = "0x894B60", VA = "0x10895760")]
		internal Task(bool canceled, TaskCreationOptions creationOptions, CancellationToken ct)
		{
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D4E")]
		[Address(RVA = "0x895800", Offset = "0x894C00", VA = "0x10895800")]
		internal Task()
		{
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D4F")]
		[Address(RVA = "0x8956A0", Offset = "0x894AA0", VA = "0x108956A0")]
		internal Task(object state, TaskCreationOptions creationOptions, bool promiseStyle)
		{
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D50")]
		[Address(RVA = "0x895600", Offset = "0x894A00", VA = "0x10895600")]
		internal Task(Delegate action, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler)
		{
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D51")]
		[Address(RVA = "0x894C00", Offset = "0x894000", VA = "0x10894C00")]
		internal void TaskConstructorCore(object action, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler)
		{
		}

		// Token: 0x06001D52 RID: 7506 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D52")]
		[Address(RVA = "0x88FF20", Offset = "0x88F320", VA = "0x1088FF20")]
		private void AssignCancellationToken(CancellationToken cancellationToken, Task antecedent, TaskContinuation continuation)
		{
		}

		// Token: 0x06001D53 RID: 7507 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D53")]
		[Address(RVA = "0x894B50", Offset = "0x893F50", VA = "0x10894B50")]
		private static void TaskCancelCallback(object o)
		{
		}

		// Token: 0x06001D54 RID: 7508 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D54")]
		[Address(RVA = "0x8934D0", Offset = "0x8928D0", VA = "0x108934D0")]
		internal void PossiblyCaptureContext(ref StackCrawlMark stackMark)
		{
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06001D55 RID: 7509 RVA: 0x00012F48 File Offset: 0x00011148
		[Token(Token = "0x170003F1")]
		internal TaskCreationOptions Options
		{
			[Token(Token = "0x6001D55")]
			[Address(RVA = "0x8960B0", Offset = "0x8954B0", VA = "0x108960B0")]
			get
			{
				return TaskCreationOptions.None;
			}
		}

		// Token: 0x06001D56 RID: 7510 RVA: 0x00012F60 File Offset: 0x00011160
		[Token(Token = "0x6001D56")]
		[Address(RVA = "0x729EC0", Offset = "0x7292C0", VA = "0x10729EC0")]
		internal static TaskCreationOptions OptionsMethod(int flags)
		{
			return TaskCreationOptions.None;
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x00012F78 File Offset: 0x00011178
		[Token(Token = "0x6001D57")]
		[Address(RVA = "0x890220", Offset = "0x88F620", VA = "0x10890220")]
		internal bool AtomicStateUpdate(int newBits, int illegalBits)
		{
			return default(bool);
		}

		// Token: 0x06001D58 RID: 7512 RVA: 0x00012F90 File Offset: 0x00011190
		[Token(Token = "0x6001D58")]
		[Address(RVA = "0x890320", Offset = "0x88F720", VA = "0x10890320")]
		internal bool AtomicStateUpdate(int newBits, int illegalBits, ref int oldFlags)
		{
			return default(bool);
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D59")]
		[Address(RVA = "0x894330", Offset = "0x893730", VA = "0x10894330")]
		internal void SetNotificationForWaitCompletion(bool enabled)
		{
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x00012FA8 File Offset: 0x000111A8
		[Token(Token = "0x6001D5A")]
		[Address(RVA = "0x893460", Offset = "0x892860", VA = "0x10893460")]
		internal bool NotifyDebuggerOfWaitCompletionIfNecessary()
		{
			return default(bool);
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06001D5B RID: 7515 RVA: 0x00012FC0 File Offset: 0x000111C0
		[Token(Token = "0x170003F2")]
		internal bool IsWaitNotificationEnabledOrNotRanToCompletion
		{
			[Token(Token = "0x6001D5B")]
			[Address(RVA = "0x896060", Offset = "0x895460", VA = "0x10896060")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06001D5C RID: 7516 RVA: 0x00012FD8 File Offset: 0x000111D8
		[Token(Token = "0x170003F3")]
		internal virtual bool ShouldNotifyDebuggerOfWaitCompletion
		{
			[Token(Token = "0x6001D5C")]
			[Address(RVA = "0x896090", Offset = "0x895490", VA = "0x10896090", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001D5D RID: 7517 RVA: 0x00012FF0 File Offset: 0x000111F0
		[Token(Token = "0x170003F4")]
		internal bool IsWaitNotificationEnabled
		{
			[Token(Token = "0x6001D5D")]
			[Address(RVA = "0x896090", Offset = "0x895490", VA = "0x10896090")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D5E")]
		[Address(RVA = "0x8934B0", Offset = "0x8928B0", VA = "0x108934B0")]
		private void NotifyDebuggerOfWaitCompletion()
		{
		}

		// Token: 0x06001D5F RID: 7519 RVA: 0x00013008 File Offset: 0x00011208
		[Token(Token = "0x6001D5F")]
		[Address(RVA = "0x8933E0", Offset = "0x8927E0", VA = "0x108933E0")]
		internal bool MarkStarted()
		{
			return default(bool);
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x00013020 File Offset: 0x00011220
		[Token(Token = "0x6001D60")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		internal bool FireTaskScheduledIfNeeded(TaskScheduler ts)
		{
			return default(bool);
		}

		// Token: 0x06001D61 RID: 7521 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D61")]
		[Address(RVA = "0x88F910", Offset = "0x88ED10", VA = "0x1088F910")]
		internal void AddNewChild()
		{
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D62")]
		[Address(RVA = "0x8915A0", Offset = "0x8909A0", VA = "0x108915A0")]
		internal void DisregardChild()
		{
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D63")]
		[Address(RVA = "0x893170", Offset = "0x892570", VA = "0x10893170")]
		internal static Task InternalStartNew(Task creatingTask, Delegate action, object state, CancellationToken cancellationToken, TaskScheduler scheduler, TaskCreationOptions options, InternalTaskOptions internalOptions, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x06001D64 RID: 7524 RVA: 0x00013038 File Offset: 0x00011238
		[Token(Token = "0x6001D64")]
		[Address(RVA = "0x893400", Offset = "0x892800", VA = "0x10893400")]
		internal static int NewId()
		{
			return 0;
		}

		/// <summary>Gets an ID for this <see cref="T:System.Threading.Tasks.Task" /> instance.</summary>
		/// <returns>The identifier that is assigned by the system to this <see cref="T:System.Threading.Tasks.Task" /> instance.</returns>
		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06001D65 RID: 7525 RVA: 0x00013050 File Offset: 0x00011250
		[Token(Token = "0x170003F5")]
		public int Id
		{
			[Token(Token = "0x6001D65")]
			[Address(RVA = "0x895CF0", Offset = "0x8950F0", VA = "0x10895CF0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001D66 RID: 7526 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003F6")]
		internal static Task InternalCurrent
		{
			[Token(Token = "0x6001D66")]
			[Address(RVA = "0x895DC0", Offset = "0x8951C0", VA = "0x10895DC0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D67")]
		[Address(RVA = "0x893110", Offset = "0x892510", VA = "0x10893110")]
		internal static Task InternalCurrentIfAttached(TaskCreationOptions creationOptions)
		{
			return null;
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001D68 RID: 7528 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003F7")]
		internal static StackGuard CurrentStackGuard
		{
			[Token(Token = "0x6001D68")]
			[Address(RVA = "0x895B80", Offset = "0x894F80", VA = "0x10895B80")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.AggregateException" /> that caused the <see cref="T:System.Threading.Tasks.Task" /> to end prematurely. If the <see cref="T:System.Threading.Tasks.Task" /> completed successfully or has not yet thrown any exceptions, this will return <see langword="null" />.</summary>
		/// <returns>The <see cref="T:System.AggregateException" /> that caused the <see cref="T:System.Threading.Tasks.Task" /> to end prematurely.</returns>
		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06001D69 RID: 7529 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003F8")]
		public AggregateException Exception
		{
			[Token(Token = "0x6001D69")]
			[Address(RVA = "0x895C70", Offset = "0x895070", VA = "0x10895C70")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Threading.Tasks.TaskStatus" /> of this task.</summary>
		/// <returns>The current <see cref="T:System.Threading.Tasks.TaskStatus" /> of this task instance.</returns>
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06001D6A RID: 7530 RVA: 0x00013068 File Offset: 0x00011268
		[Token(Token = "0x170003F9")]
		public TaskStatus Status
		{
			[Token(Token = "0x6001D6A")]
			[Address(RVA = "0x896100", Offset = "0x895500", VA = "0x10896100")]
			get
			{
				return TaskStatus.Created;
			}
		}

		/// <summary>Gets whether this <see cref="T:System.Threading.Tasks.Task" /> instance has completed execution due to being canceled.</summary>
		/// <returns>
		///   <see langword="true" /> if the task has completed due to being canceled; otherwise <see langword="false" />.</returns>
		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06001D6B RID: 7531 RVA: 0x00013080 File Offset: 0x00011280
		[Token(Token = "0x170003FA")]
		public bool IsCanceled
		{
			[Token(Token = "0x6001D6B")]
			[Address(RVA = "0x895E10", Offset = "0x895210", VA = "0x10895E10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06001D6C RID: 7532 RVA: 0x00013098 File Offset: 0x00011298
		[Token(Token = "0x170003FB")]
		internal bool IsCancellationRequested
		{
			[Token(Token = "0x6001D6C")]
			[Address(RVA = "0x895E60", Offset = "0x895260", VA = "0x10895E60")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D6D")]
		[Address(RVA = "0x8916E0", Offset = "0x890AE0", VA = "0x108916E0")]
		internal Task.ContingentProperties EnsureContingentPropertiesInitialized(bool needsProtection)
		{
			return null;
		}

		// Token: 0x06001D6E RID: 7534 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D6E")]
		[Address(RVA = "0x891640", Offset = "0x890A40", VA = "0x10891640")]
		private Task.ContingentProperties EnsureContingentPropertiesInitializedCore(bool needsProtection)
		{
			return null;
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06001D6F RID: 7535 RVA: 0x000130B0 File Offset: 0x000112B0
		[Token(Token = "0x170003FC")]
		internal CancellationToken CancellationToken
		{
			[Token(Token = "0x6001D6F")]
			[Address(RVA = "0x895830", Offset = "0x894C30", VA = "0x10895830")]
			get
			{
				return default(CancellationToken);
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06001D70 RID: 7536 RVA: 0x000130C8 File Offset: 0x000112C8
		[Token(Token = "0x170003FD")]
		internal bool IsCancellationAcknowledged
		{
			[Token(Token = "0x6001D70")]
			[Address(RVA = "0x895E40", Offset = "0x895240", VA = "0x10895E40")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets whether this <see cref="T:System.Threading.Tasks.Task" /> has completed.</summary>
		/// <returns>
		///   <see langword="true" /> if the task has completed; otherwise <see langword="false" />.</returns>
		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06001D71 RID: 7537 RVA: 0x000130E0 File Offset: 0x000112E0
		[Token(Token = "0x170003FE")]
		public bool IsCompleted
		{
			[Token(Token = "0x6001D71")]
			[Address(RVA = "0x895F10", Offset = "0x895310", VA = "0x10895F10", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x000130F8 File Offset: 0x000112F8
		[Token(Token = "0x6001D72")]
		[Address(RVA = "0x8933D0", Offset = "0x8927D0", VA = "0x108933D0")]
		private static bool IsCompletedMethod(int flags)
		{
			return default(bool);
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06001D73 RID: 7539 RVA: 0x00013110 File Offset: 0x00011310
		[Token(Token = "0x170003FF")]
		internal bool IsRanToCompletion
		{
			[Token(Token = "0x6001D73")]
			[Address(RVA = "0x895FD0", Offset = "0x8953D0", VA = "0x10895FD0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the <see cref="T:System.Threading.Tasks.TaskCreationOptions" /> used to create this task.</summary>
		/// <returns>The <see cref="T:System.Threading.Tasks.TaskCreationOptions" /> used to create this task.</returns>
		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06001D74 RID: 7540 RVA: 0x00013128 File Offset: 0x00011328
		[Token(Token = "0x17000400")]
		public TaskCreationOptions CreationOptions
		{
			[Token(Token = "0x6001D74")]
			[Address(RVA = "0x895B30", Offset = "0x894F30", VA = "0x10895B30")]
			get
			{
				return TaskCreationOptions.None;
			}
		}

		/// <summary>Gets a <see cref="T:System.Threading.WaitHandle" /> that can be used to wait for the task to complete.</summary>
		/// <returns>A <see cref="T:System.Threading.WaitHandle" /> that can be used to wait for the task to complete.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Threading.Tasks.Task" /> has been disposed.</exception>
		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06001D75 RID: 7541 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000401")]
		WaitHandle IAsyncResult.AsyncWaitHandle
		{
			[Token(Token = "0x6001D75")]
			[Address(RVA = "0x894890", Offset = "0x893C90", VA = "0x10894890", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the state object supplied when the <see cref="T:System.Threading.Tasks.Task" /> was created, or null if none was supplied.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the state data that was passed in to the task when it was created.</returns>
		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06001D76 RID: 7542 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000402")]
		public object AsyncState
		{
			[Token(Token = "0x6001D76")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an indication of whether the operation completed synchronously.</summary>
		/// <returns>
		///   <see langword="true" /> if the operation completed synchronously; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x00013140 File Offset: 0x00011340
		[Token(Token = "0x17000403")]
		bool IAsyncResult.CompletedSynchronously
		{
			[Token(Token = "0x6001D77")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06001D78 RID: 7544 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000404")]
		internal TaskScheduler ExecutingTaskScheduler
		{
			[Token(Token = "0x6001D78")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>Provides access to factory methods for creating and configuring <see cref="T:System.Threading.Tasks.Task" /> and <see cref="T:System.Threading.Tasks.Task`1" /> instances.</summary>
		/// <returns>A factory object that can create a variety of <see cref="T:System.Threading.Tasks.Task" /> and <see cref="T:System.Threading.Tasks.Task`1" /> objects.</returns>
		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06001D79 RID: 7545 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000405")]
		public static TaskFactory Factory
		{
			[Token(Token = "0x6001D79")]
			[Address(RVA = "0x895CA0", Offset = "0x8950A0", VA = "0x10895CA0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a task that has already completed successfully.</summary>
		/// <returns>The successfully completed task.</returns>
		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06001D7A RID: 7546 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000406")]
		public static Task CompletedTask
		{
			[Token(Token = "0x6001D7A")]
			[Address(RVA = "0x895A70", Offset = "0x894E70", VA = "0x10895A70")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06001D7B RID: 7547 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000407")]
		internal ManualResetEventSlim CompletedEvent
		{
			[Token(Token = "0x6001D7B")]
			[Address(RVA = "0x8958D0", Offset = "0x894CD0", VA = "0x108958D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06001D7C RID: 7548 RVA: 0x00013158 File Offset: 0x00011358
		[Token(Token = "0x17000408")]
		internal bool IsSelfReplicatingRoot
		{
			[Token(Token = "0x6001D7C")]
			[Address(RVA = "0x896000", Offset = "0x895400", VA = "0x10896000")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06001D7D RID: 7549 RVA: 0x00013170 File Offset: 0x00011370
		[Token(Token = "0x17000409")]
		internal bool IsChildReplica
		{
			[Token(Token = "0x6001D7D")]
			[Address(RVA = "0x895EB0", Offset = "0x8952B0", VA = "0x10895EB0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06001D7E RID: 7550 RVA: 0x00013188 File Offset: 0x00011388
		[Token(Token = "0x1700040A")]
		internal bool ExceptionRecorded
		{
			[Token(Token = "0x6001D7E")]
			[Address(RVA = "0x895C20", Offset = "0x895020", VA = "0x10895C20")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets whether the <see cref="T:System.Threading.Tasks.Task" /> completed due to an unhandled exception.</summary>
		/// <returns>
		///   <see langword="true" /> if the task has thrown an unhandled exception; otherwise <see langword="false" />.</returns>
		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06001D7F RID: 7551 RVA: 0x000131A0 File Offset: 0x000113A0
		[Token(Token = "0x1700040B")]
		public bool IsFaulted
		{
			[Token(Token = "0x6001D7F")]
			[Address(RVA = "0x895FB0", Offset = "0x8953B0", VA = "0x10895FB0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06001D80 RID: 7552 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001D81 RID: 7553 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700040C")]
		internal ExecutionContext CapturedContext
		{
			[Token(Token = "0x6001D80")]
			[Address(RVA = "0x895850", Offset = "0x894C50", VA = "0x10895850")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001D81")]
			[Address(RVA = "0x896180", Offset = "0x895580", VA = "0x10896180")]
			set
			{
			}
		}

		// Token: 0x06001D82 RID: 7554 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D82")]
		[Address(RVA = "0x890C10", Offset = "0x890010", VA = "0x10890C10")]
		private static ExecutionContext CopyExecutionContext(ExecutionContext capturedContext)
		{
			return null;
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Threading.Tasks.Task" /> class.</summary>
		/// <exception cref="T:System.InvalidOperationException">The task is not in one of the final states: <see cref="F:System.Threading.Tasks.TaskStatus.RanToCompletion" />, <see cref="F:System.Threading.Tasks.TaskStatus.Faulted" />, or <see cref="F:System.Threading.Tasks.TaskStatus.Canceled" />.</exception>
		// Token: 0x06001D83 RID: 7555 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D83")]
		[Address(RVA = "0x891400", Offset = "0x890800", VA = "0x10891400", Slot = "10")]
		public void Dispose()
		{
		}

		/// <summary>Disposes the <see cref="T:System.Threading.Tasks.Task" />, releasing all of its unmanaged resources.</summary>
		/// <param name="disposing">A Boolean value that indicates whether this method is being called due to a call to <see cref="M:System.Threading.Tasks.Task.Dispose" />.</param>
		/// <exception cref="T:System.InvalidOperationException">The task is not in one of the final states: <see cref="F:System.Threading.Tasks.TaskStatus.RanToCompletion" />, <see cref="F:System.Threading.Tasks.TaskStatus.Faulted" />, or <see cref="F:System.Threading.Tasks.TaskStatus.Canceled" />.</exception>
		// Token: 0x06001D84 RID: 7556 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D84")]
		[Address(RVA = "0x891470", Offset = "0x890870", VA = "0x10891470", Slot = "12")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D85")]
		[Address(RVA = "0x893E80", Offset = "0x893280", VA = "0x10893E80")]
		internal void ScheduleAndStart(bool needsProtection)
		{
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D86")]
		[Address(RVA = "0x88F260", Offset = "0x88E660", VA = "0x1088F260")]
		internal void AddException(object exceptionObject)
		{
		}

		// Token: 0x06001D87 RID: 7559 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D87")]
		[Address(RVA = "0x88F280", Offset = "0x88E680", VA = "0x1088F280")]
		internal void AddException(object exceptionObject, bool representsCancellation)
		{
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D88")]
		[Address(RVA = "0x892B60", Offset = "0x891F60", VA = "0x10892B60")]
		private AggregateException GetExceptions(bool includeTaskCanceledExceptions)
		{
			return null;
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D89")]
		[Address(RVA = "0x8929E0", Offset = "0x891DE0", VA = "0x108929E0")]
		internal ReadOnlyCollection<ExceptionDispatchInfo> GetExceptionDispatchInfos()
		{
			return null;
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D8A")]
		[Address(RVA = "0x8929B0", Offset = "0x891DB0", VA = "0x108929B0")]
		internal ExceptionDispatchInfo GetCancellationExceptionDispatchInfo()
		{
			return null;
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D8B")]
		[Address(RVA = "0x894DF0", Offset = "0x8941F0", VA = "0x10894DF0")]
		internal void ThrowIfExceptional(bool includeTaskCanceledExceptions)
		{
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D8C")]
		[Address(RVA = "0x894E50", Offset = "0x894250", VA = "0x10894E50")]
		internal void UpdateExceptionObservedStatus()
		{
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06001D8D RID: 7565 RVA: 0x000131B8 File Offset: 0x000113B8
		[Token(Token = "0x1700040D")]
		internal bool IsExceptionObservedByParent
		{
			[Token(Token = "0x6001D8D")]
			[Address(RVA = "0x895F90", Offset = "0x895390", VA = "0x10895F90")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06001D8E RID: 7566 RVA: 0x000131D0 File Offset: 0x000113D0
		[Token(Token = "0x1700040E")]
		internal bool IsDelegateInvoked
		{
			[Token(Token = "0x6001D8E")]
			[Address(RVA = "0x895F70", Offset = "0x895370", VA = "0x10895F70")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D8F")]
		[Address(RVA = "0x8926F0", Offset = "0x891AF0", VA = "0x108926F0")]
		internal void Finish(bool bUserDelegateExecuted)
		{
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D90")]
		[Address(RVA = "0x8924B0", Offset = "0x8918B0", VA = "0x108924B0")]
		internal void FinishStageTwo()
		{
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D91")]
		[Address(RVA = "0x892410", Offset = "0x891810", VA = "0x10892410")]
		internal void FinishStageThree()
		{
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D92")]
		[Address(RVA = "0x893530", Offset = "0x892930", VA = "0x10893530")]
		internal void ProcessChildCompletion(Task childTask)
		{
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D93")]
		[Address(RVA = "0x88F6E0", Offset = "0x88EAE0", VA = "0x1088F6E0")]
		internal void AddExceptionsFromChildren()
		{
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D94")]
		[Address(RVA = "0x892630", Offset = "0x891A30", VA = "0x10892630")]
		internal void FinishThreadAbortedTask(bool bTAEAddedToExceptionHolder, bool delegateRan)
		{
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D95")]
		[Address(RVA = "0x891C90", Offset = "0x891090", VA = "0x10891C90")]
		private void Execute()
		{
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x000131E8 File Offset: 0x000113E8
		[Token(Token = "0x6001D96")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "13")]
		internal virtual bool ShouldReplicate()
		{
			return default(bool);
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D97")]
		[Address(RVA = "0x890D80", Offset = "0x890180", VA = "0x10890D80", Slot = "14")]
		internal virtual Task CreateReplicaTask(Action<object> taskReplicaDelegate, object stateObject, Task parentTask, TaskScheduler taskScheduler, TaskCreationOptions creationOptionsForReplica, InternalTaskOptions internalOptionsForReplica)
		{
			return null;
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06001D98 RID: 7576 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700040F")]
		internal virtual object SavedStateForNextReplica
		{
			[Token(Token = "0x6001D98")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "15")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (set) Token: 0x06001D99 RID: 7577 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000410")]
		internal virtual object SavedStateFromPreviousReplica
		{
			[Token(Token = "0x6001D99")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "16")]
			set
			{
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06001D9A RID: 7578 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001D9B RID: 7579 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000411")]
		internal virtual Task HandedOverChildReplica
		{
			[Token(Token = "0x6001D9A")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "17")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001D9B")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "18")]
			set
			{
			}
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D9C")]
		[Address(RVA = "0x891970", Offset = "0x890D70", VA = "0x10891970")]
		private static void ExecuteSelfReplicating(Task root)
		{
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D9D")]
		[Address(RVA = "0x894AB0", Offset = "0x893EB0", VA = "0x10894AB0", Slot = "4")]
		void IThreadPoolWorkItem.ExecuteWorkItem()
		{
		}

		// Token: 0x06001D9E RID: 7582 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D9E")]
		[Address(RVA = "0x894AD0", Offset = "0x893ED0", VA = "0x10894AD0", Slot = "5")]
		void IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae)
		{
		}

		// Token: 0x06001D9F RID: 7583 RVA: 0x00013200 File Offset: 0x00011400
		[Token(Token = "0x6001D9F")]
		[Address(RVA = "0x8917A0", Offset = "0x890BA0", VA = "0x108917A0")]
		internal bool ExecuteEntry(bool bPreventDoubleExecution)
		{
			return default(bool);
		}

		// Token: 0x06001DA0 RID: 7584 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DA0")]
		[Address(RVA = "0x891A70", Offset = "0x890E70", VA = "0x10891A70")]
		private void ExecuteWithThreadLocal(ref Task currentTaskSlot)
		{
		}

		// Token: 0x06001DA1 RID: 7585 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DA1")]
		[Address(RVA = "0x891F00", Offset = "0x891300", VA = "0x10891F00")]
		private static void ExecutionContextCallback(object obj)
		{
		}

		// Token: 0x06001DA2 RID: 7586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DA2")]
		[Address(RVA = "0x892E50", Offset = "0x892250", VA = "0x10892E50", Slot = "19")]
		internal virtual void InnerInvoke()
		{
		}

		// Token: 0x06001DA3 RID: 7587 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DA3")]
		[Address(RVA = "0x892E30", Offset = "0x892230", VA = "0x10892E30")]
		internal void InnerInvokeWithArg(Task childTask)
		{
		}

		// Token: 0x06001DA4 RID: 7588 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DA4")]
		[Address(RVA = "0x892D00", Offset = "0x892100", VA = "0x10892D00")]
		private void HandleException(Exception unhandledException)
		{
		}

		/// <summary>Gets an awaiter used to await this <see cref="T:System.Threading.Tasks.Task" />.</summary>
		/// <returns>An awaiter instance.</returns>
		// Token: 0x06001DA5 RID: 7589 RVA: 0x00013218 File Offset: 0x00011418
		[Token(Token = "0x6001DA5")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		public TaskAwaiter GetAwaiter()
		{
			return default(TaskAwaiter);
		}

		/// <summary>Configures an awaiter used to await this <see cref="T:System.Threading.Tasks.Task" />.</summary>
		/// <param name="continueOnCapturedContext">
		///   <see langword="true" /> to attempt to marshal the continuation back to the original context captured; otherwise, <see langword="false" />.</param>
		/// <returns>An object used to await this task.</returns>
		// Token: 0x06001DA6 RID: 7590 RVA: 0x00013230 File Offset: 0x00011430
		[Token(Token = "0x6001DA6")]
		[Address(RVA = "0x890520", Offset = "0x88F920", VA = "0x10890520")]
		public ConfiguredTaskAwaitable ConfigureAwait(bool continueOnCapturedContext)
		{
			return default(ConfiguredTaskAwaitable);
		}

		// Token: 0x06001DA7 RID: 7591 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DA7")]
		[Address(RVA = "0x8940F0", Offset = "0x8934F0", VA = "0x108940F0")]
		internal void SetContinuationForAwait(Action continuationAction, bool continueOnCapturedContext, bool flowExecutionContext, ref StackCrawlMark stackMark)
		{
		}

		/// <summary>Waits for the <see cref="T:System.Threading.Tasks.Task" /> to complete execution.</summary>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Threading.Tasks.Task" /> has been disposed.</exception>
		/// <exception cref="T:System.AggregateException">The task was canceled. The <see cref="P:System.AggregateException.InnerExceptions" /> collection contains a <see cref="T:System.Threading.Tasks.TaskCanceledException" /> object.  
		///  -or-  
		///  An exception was thrown during the execution of the task. The <see cref="P:System.AggregateException.InnerExceptions" /> collection contains information about the exception or exceptions.</exception>
		// Token: 0x06001DA8 RID: 7592 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DA8")]
		[Address(RVA = "0x894F30", Offset = "0x894330", VA = "0x10894F30")]
		public void Wait()
		{
		}

		/// <summary>Waits for the <see cref="T:System.Threading.Tasks.Task" /> to complete execution. The wait terminates if a timeout interval elapses or a cancellation token is canceled before the task completes.</summary>
		/// <param name="millisecondsTimeout">The number of milliseconds to wait, or <see cref="F:System.Threading.Timeout.Infinite" /> (-1) to wait indefinitely.</param>
		/// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Threading.Tasks.Task" /> completed execution within the allotted time; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.OperationCanceledException">The <paramref name="cancellationToken" /> was canceled.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Threading.Tasks.Task" /> has been disposed.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="millisecondsTimeout" /> is a negative number other than -1, which represents an infinite time-out.</exception>
		/// <exception cref="T:System.AggregateException">The task was canceled. The <see cref="P:System.AggregateException.InnerExceptions" /> collection contains a <see cref="T:System.Threading.Tasks.TaskCanceledException" /> object.  
		///  -or-  
		///  An exception was thrown during the execution of the task. The <see cref="P:System.AggregateException.InnerExceptions" /> collection contains information about the exception or exceptions.</exception>
		// Token: 0x06001DA9 RID: 7593 RVA: 0x00013248 File Offset: 0x00011448
		[Token(Token = "0x6001DA9")]
		[Address(RVA = "0x895020", Offset = "0x894420", VA = "0x10895020")]
		public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			return default(bool);
		}

		// Token: 0x06001DAA RID: 7594 RVA: 0x00013260 File Offset: 0x00011460
		[Token(Token = "0x6001DAA")]
		[Address(RVA = "0x8952D0", Offset = "0x8946D0", VA = "0x108952D0")]
		private bool WrappedTryRunInline()
		{
			return default(bool);
		}

		// Token: 0x06001DAB RID: 7595 RVA: 0x00013278 File Offset: 0x00011478
		[Token(Token = "0x6001DAB")]
		[Address(RVA = "0x893290", Offset = "0x892690", VA = "0x10893290")]
		internal bool InternalWait(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			return default(bool);
		}

		// Token: 0x06001DAC RID: 7596 RVA: 0x00013290 File Offset: 0x00011490
		[Token(Token = "0x6001DAC")]
		[Address(RVA = "0x8943C0", Offset = "0x8937C0", VA = "0x108943C0")]
		private bool SpinThenBlockingWait(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			return default(bool);
		}

		// Token: 0x06001DAD RID: 7597 RVA: 0x000132A8 File Offset: 0x000114A8
		[Token(Token = "0x6001DAD")]
		[Address(RVA = "0x894750", Offset = "0x893B50", VA = "0x10894750")]
		private bool SpinWait(int millisecondsTimeout)
		{
			return default(bool);
		}

		// Token: 0x06001DAE RID: 7598 RVA: 0x000132C0 File Offset: 0x000114C0
		[Token(Token = "0x6001DAE")]
		[Address(RVA = "0x892EC0", Offset = "0x8922C0", VA = "0x10892EC0")]
		internal bool InternalCancel(bool bCancelNonExecutingOnly)
		{
			return default(bool);
		}

		// Token: 0x06001DAF RID: 7599 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DAF")]
		[Address(RVA = "0x8937A0", Offset = "0x892BA0", VA = "0x108937A0")]
		internal void RecordInternalCancellationRequest()
		{
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DB0")]
		[Address(RVA = "0x893830", Offset = "0x892C30", VA = "0x10893830")]
		internal void RecordInternalCancellationRequest(CancellationToken tokenToRecord)
		{
		}

		// Token: 0x06001DB1 RID: 7601 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DB1")]
		[Address(RVA = "0x893700", Offset = "0x892B00", VA = "0x10893700")]
		internal void RecordInternalCancellationRequest(CancellationToken tokenToRecord, object cancellationException)
		{
		}

		// Token: 0x06001DB2 RID: 7602 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DB2")]
		[Address(RVA = "0x890430", Offset = "0x88F830", VA = "0x10890430")]
		internal void CancellationCleanupLogic()
		{
		}

		// Token: 0x06001DB3 RID: 7603 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DB3")]
		[Address(RVA = "0x8940C0", Offset = "0x8934C0", VA = "0x108940C0")]
		private void SetCancellationAcknowledged()
		{
		}

		// Token: 0x06001DB4 RID: 7604 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DB4")]
		[Address(RVA = "0x891F70", Offset = "0x891370", VA = "0x10891F70")]
		internal void FinishContinuations()
		{
		}

		// Token: 0x06001DB5 RID: 7605 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DB5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void LogFinishCompletionNotification()
		{
		}

		/// <summary>Creates a continuation that executes asynchronously when the target <see cref="T:System.Threading.Tasks.Task" /> completes.</summary>
		/// <param name="continuationAction">An action to run when the <see cref="T:System.Threading.Tasks.Task" /> completes. When run, the delegate will be passed the completed task as an argument.</param>
		/// <returns>A new continuation <see cref="T:System.Threading.Tasks.Task" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="continuationAction" /> argument is <see langword="null" />.</exception>
		// Token: 0x06001DB6 RID: 7606 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DB6")]
		[Address(RVA = "0x890A20", Offset = "0x88FE20", VA = "0x10890A20")]
		public Task ContinueWith(Action<Task> continuationAction)
		{
			return null;
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DB7")]
		[Address(RVA = "0x890820", Offset = "0x88FC20", VA = "0x10890820")]
		private Task ContinueWith(Action<Task> continuationAction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, ref StackCrawlMark stackMark)
		{
			return null;
		}

		/// <summary>Creates a continuation that receives caller-supplied state information and a cancellation token and that executes when the target <see cref="T:System.Threading.Tasks.Task" /> completes. The continuation executes based on a set of specified conditions and uses a specified scheduler.</summary>
		/// <param name="continuationAction">An action to run when the <see cref="T:System.Threading.Tasks.Task" /> completes. When run, the delegate will be  passed the completed task and the caller-supplied state object as arguments.</param>
		/// <param name="state">An object representing data to be used by the continuation action.</param>
		/// <param name="cancellationToken">The <see cref="T:System.Threading.CancellationToken" /> that will be assigned to the new continuation task.</param>
		/// <param name="continuationOptions">Options for when the continuation is scheduled and how it behaves. This includes criteria, such as <see cref="F:System.Threading.Tasks.TaskContinuationOptions.OnlyOnCanceled" />, as well as execution options, such as <see cref="F:System.Threading.Tasks.TaskContinuationOptions.ExecuteSynchronously" />.</param>
		/// <param name="scheduler">The <see cref="T:System.Threading.Tasks.TaskScheduler" /> to associate with the continuation task and to use for its  execution.</param>
		/// <returns>A new continuation <see cref="T:System.Threading.Tasks.Task" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="scheduler" /> argument is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="continuationOptions" /> argument specifies an invalid value for <see cref="T:System.Threading.Tasks.TaskContinuationOptions" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The provided <see cref="T:System.Threading.CancellationToken" /> has already been disposed.</exception>
		// Token: 0x06001DB8 RID: 7608 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DB8")]
		[Address(RVA = "0x890710", Offset = "0x88FB10", VA = "0x10890710")]
		public Task ContinueWith(Action<Task, object> continuationAction, object state, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, TaskScheduler scheduler)
		{
			return null;
		}

		// Token: 0x06001DB9 RID: 7609 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DB9")]
		[Address(RVA = "0x890920", Offset = "0x88FD20", VA = "0x10890920")]
		private Task ContinueWith(Action<Task, object> continuationAction, object state, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x06001DBA RID: 7610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DBA")]
		[Address(RVA = "0x890E50", Offset = "0x890250", VA = "0x10890E50")]
		internal static void CreationOptionsFromContinuationOptions(TaskContinuationOptions continuationOptions, out TaskCreationOptions creationOptions, out InternalTaskOptions internalOptions)
		{
		}

		// Token: 0x06001DBB RID: 7611 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DBB")]
		[Address(RVA = "0x890550", Offset = "0x88F950", VA = "0x10890550")]
		internal void ContinueWithCore(Task continuationTask, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions options)
		{
		}

		// Token: 0x06001DBC RID: 7612 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DBC")]
		[Address(RVA = "0x88F200", Offset = "0x88E600", VA = "0x1088F200")]
		internal void AddCompletionAction(ITaskCompletionAction action)
		{
		}

		// Token: 0x06001DBD RID: 7613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DBD")]
		[Address(RVA = "0x88F1A0", Offset = "0x88E5A0", VA = "0x1088F1A0")]
		private void AddCompletionAction(ITaskCompletionAction action, bool addBeforeOthers)
		{
		}

		// Token: 0x06001DBE RID: 7614 RVA: 0x000132D8 File Offset: 0x000114D8
		[Token(Token = "0x6001DBE")]
		[Address(RVA = "0x88F9E0", Offset = "0x88EDE0", VA = "0x1088F9E0")]
		private bool AddTaskContinuationComplex(object tc, bool addBeforeOthers)
		{
			return default(bool);
		}

		// Token: 0x06001DBF RID: 7615 RVA: 0x000132F0 File Offset: 0x000114F0
		[Token(Token = "0x6001DBF")]
		[Address(RVA = "0x88FCD0", Offset = "0x88F0D0", VA = "0x1088FCD0")]
		private bool AddTaskContinuation(object tc, bool addBeforeOthers)
		{
			return default(bool);
		}

		// Token: 0x06001DC0 RID: 7616 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DC0")]
		[Address(RVA = "0x8938C0", Offset = "0x892CC0", VA = "0x108938C0")]
		internal void RemoveContinuation(object continuationObject)
		{
		}

		/// <summary>Creates a <see cref="T:System.Threading.Tasks.Task`1" /> that's completed successfully with the specified result.</summary>
		/// <param name="result">The result to store into the completed task.</param>
		/// <typeparam name="TResult">The type of the result returned by the task.</typeparam>
		/// <returns>The successfully completed task.</returns>
		// Token: 0x06001DC1 RID: 7617 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DC1")]
		[Address(RVA = "0x5AB560", Offset = "0x5AA960", VA = "0x105AB560")]
		public static Task<TResult> FromResult<TResult>(TResult result)
		{
			return null;
		}

		/// <summary>Creates a <see cref="T:System.Threading.Tasks.Task" /> that has completed with a specified exception.</summary>
		/// <param name="exception">The exception with which to complete the task.</param>
		/// <returns>The faulted task.</returns>
		// Token: 0x06001DC2 RID: 7618 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DC2")]
		[Address(RVA = "0x892950", Offset = "0x891D50", VA = "0x10892950")]
		public static Task FromException(Exception exception)
		{
			return null;
		}

		/// <summary>Creates a <see cref="T:System.Threading.Tasks.Task`1" /> that's completed with a specified exception.</summary>
		/// <param name="exception">The exception with which to complete the task.</param>
		/// <typeparam name="TResult">The type of the result returned by the task.</typeparam>
		/// <returns>The faulted task.</returns>
		// Token: 0x06001DC3 RID: 7619 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DC3")]
		[Address(RVA = "0x5AB350", Offset = "0x5AA750", VA = "0x105AB350")]
		public static Task<TResult> FromException<TResult>(Exception exception)
		{
			return null;
		}

		// Token: 0x06001DC4 RID: 7620 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DC4")]
		[Address(RVA = "0x8928C0", Offset = "0x891CC0", VA = "0x108928C0")]
		[FriendAccessAllowed]
		internal static Task FromCancellation(CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x06001DC5 RID: 7621 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DC5")]
		[Address(RVA = "0x5AAF30", Offset = "0x5AA330", VA = "0x105AAF30")]
		[FriendAccessAllowed]
		internal static Task<TResult> FromCancellation<TResult>(CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x06001DC6 RID: 7622 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DC6")]
		[Address(RVA = "0x5AAFE0", Offset = "0x5AA3E0", VA = "0x105AAFE0")]
		internal static Task<TResult> FromCancellation<TResult>(OperationCanceledException exception)
		{
			return null;
		}

		/// <summary>Queues the specified work to run on the thread pool and returns a <see cref="T:System.Threading.Tasks.Task" /> object that represents that work.</summary>
		/// <param name="action">The work to execute asynchronously</param>
		/// <returns>A task that represents the work queued to execute in the ThreadPool.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="action" /> parameter was <see langword="null" />.</exception>
		// Token: 0x06001DC7 RID: 7623 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DC7")]
		[Address(RVA = "0x893CD0", Offset = "0x8930D0", VA = "0x10893CD0")]
		public static Task Run(Action action)
		{
			return null;
		}

		/// <summary>Queues the specified work to run on the thread pool and returns a <see cref="T:System.Threading.Tasks.Task`1" /> object that represents that work.</summary>
		/// <param name="function">The work to execute asynchronously.</param>
		/// <typeparam name="TResult">The return type of the task.</typeparam>
		/// <returns>A task object that represents the work queued to execute in the thread pool.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="function" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001DC8 RID: 7624 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DC8")]
		[Address(RVA = "0x5AB6C0", Offset = "0x5AAAC0", VA = "0x105AB6C0")]
		public static Task<TResult> Run<TResult>(Func<TResult> function)
		{
			return null;
		}

		/// <summary>Creates a task that completes after a specified number of milliseconds.</summary>
		/// <param name="millisecondsDelay">The number of milliseconds to wait before completing the returned task, or -1 to wait indefinitely.</param>
		/// <returns>A task that represents the time delay.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="millisecondsDelay" /> argument is less than -1.</exception>
		// Token: 0x06001DC9 RID: 7625 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DC9")]
		[Address(RVA = "0x890F60", Offset = "0x890360", VA = "0x10890F60")]
		public static Task Delay(int millisecondsDelay)
		{
			return null;
		}

		/// <summary>Creates a cancellable task that completes after a specified number of milliseconds.</summary>
		/// <param name="millisecondsDelay">The number of milliseconds to wait before completing the returned task, or -1 to wait indefinitely.</param>
		/// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
		/// <returns>A task that represents the time delay.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="millisecondsDelay" /> argument is less than -1.</exception>
		/// <exception cref="T:System.Threading.Tasks.TaskCanceledException">The task has been canceled.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The provided <paramref name="cancellationToken" /> has already been disposed.</exception>
		// Token: 0x06001DCA RID: 7626 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DCA")]
		[Address(RVA = "0x890FB0", Offset = "0x8903B0", VA = "0x10890FB0")]
		public static Task Delay(int millisecondsDelay, CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Creates a task that will complete when any of the supplied tasks have completed.</summary>
		/// <param name="tasks">The tasks to wait on for completion.</param>
		/// <returns>A task that represents the completion of one of the supplied tasks.  The return task's Result is the task that completed.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="tasks" /> argument was null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="tasks" /> array contained a null task, or was empty.</exception>
		// Token: 0x06001DCB RID: 7627 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001DCB")]
		[Address(RVA = "0x895150", Offset = "0x894550", VA = "0x10895150")]
		public static Task<Task> WhenAny(params Task[] tasks)
		{
			return null;
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001DCC")]
		[Address(RVA = "0x895400", Offset = "0x894800", VA = "0x10895400")]
		static Task()
		{
		}

		// Token: 0x0400107F RID: 4223
		[Token(Token = "0x400107F")]
		[ThreadStatic]
		internal static Task t_currentTask;

		// Token: 0x04001080 RID: 4224
		[Token(Token = "0x4001080")]
		[ThreadStatic]
		private static StackGuard t_stackGuard;

		// Token: 0x04001081 RID: 4225
		[Token(Token = "0x4001081")]
		internal static int s_taskIdCounter;

		// Token: 0x04001082 RID: 4226
		[Token(Token = "0x4001082")]
		private static readonly TaskFactory s_factory;

		// Token: 0x04001083 RID: 4227
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001083")]
		private int m_taskId;

		// Token: 0x04001084 RID: 4228
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001084")]
		internal object m_action;

		// Token: 0x04001085 RID: 4229
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001085")]
		internal object m_stateObject;

		// Token: 0x04001086 RID: 4230
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001086")]
		internal TaskScheduler m_taskScheduler;

		// Token: 0x04001087 RID: 4231
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001087")]
		internal readonly Task m_parent;

		// Token: 0x04001088 RID: 4232
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001088")]
		internal int m_stateFlags;

		// Token: 0x04001089 RID: 4233
		[Token(Token = "0x4001089")]
		private const int OptionsMask = 65535;

		// Token: 0x0400108A RID: 4234
		[Token(Token = "0x400108A")]
		internal const int TASK_STATE_STARTED = 65536;

		// Token: 0x0400108B RID: 4235
		[Token(Token = "0x400108B")]
		internal const int TASK_STATE_DELEGATE_INVOKED = 131072;

		// Token: 0x0400108C RID: 4236
		[Token(Token = "0x400108C")]
		internal const int TASK_STATE_DISPOSED = 262144;

		// Token: 0x0400108D RID: 4237
		[Token(Token = "0x400108D")]
		internal const int TASK_STATE_EXCEPTIONOBSERVEDBYPARENT = 524288;

		// Token: 0x0400108E RID: 4238
		[Token(Token = "0x400108E")]
		internal const int TASK_STATE_CANCELLATIONACKNOWLEDGED = 1048576;

		// Token: 0x0400108F RID: 4239
		[Token(Token = "0x400108F")]
		internal const int TASK_STATE_FAULTED = 2097152;

		// Token: 0x04001090 RID: 4240
		[Token(Token = "0x4001090")]
		internal const int TASK_STATE_CANCELED = 4194304;

		// Token: 0x04001091 RID: 4241
		[Token(Token = "0x4001091")]
		internal const int TASK_STATE_WAITING_ON_CHILDREN = 8388608;

		// Token: 0x04001092 RID: 4242
		[Token(Token = "0x4001092")]
		internal const int TASK_STATE_RAN_TO_COMPLETION = 16777216;

		// Token: 0x04001093 RID: 4243
		[Token(Token = "0x4001093")]
		internal const int TASK_STATE_WAITINGFORACTIVATION = 33554432;

		// Token: 0x04001094 RID: 4244
		[Token(Token = "0x4001094")]
		internal const int TASK_STATE_COMPLETION_RESERVED = 67108864;

		// Token: 0x04001095 RID: 4245
		[Token(Token = "0x4001095")]
		internal const int TASK_STATE_THREAD_WAS_ABORTED = 134217728;

		// Token: 0x04001096 RID: 4246
		[Token(Token = "0x4001096")]
		internal const int TASK_STATE_WAIT_COMPLETION_NOTIFICATION = 268435456;

		// Token: 0x04001097 RID: 4247
		[Token(Token = "0x4001097")]
		internal const int TASK_STATE_EXECUTIONCONTEXT_IS_NULL = 536870912;

		// Token: 0x04001098 RID: 4248
		[Token(Token = "0x4001098")]
		internal const int TASK_STATE_TASKSCHEDULED_WAS_FIRED = 1073741824;

		// Token: 0x04001099 RID: 4249
		[Token(Token = "0x4001099")]
		private const int TASK_STATE_COMPLETED_MASK = 23068672;

		// Token: 0x0400109A RID: 4250
		[Token(Token = "0x400109A")]
		private const int CANCELLATION_REQUESTED = 1;

		// Token: 0x0400109B RID: 4251
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400109B")]
		private object m_continuationObject;

		// Token: 0x0400109C RID: 4252
		[Token(Token = "0x400109C")]
		private static readonly object s_taskCompletionSentinel;

		// Token: 0x0400109D RID: 4253
		[Token(Token = "0x400109D")]
		[FriendAccessAllowed]
		internal static bool s_asyncDebuggingEnabled;

		// Token: 0x0400109E RID: 4254
		[Token(Token = "0x400109E")]
		private static readonly Dictionary<int, Task> s_currentActiveTasks;

		// Token: 0x0400109F RID: 4255
		[Token(Token = "0x400109F")]
		private static readonly object s_activeTasksLock;

		// Token: 0x040010A0 RID: 4256
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40010A0")]
		internal Task.ContingentProperties m_contingentProperties;

		// Token: 0x040010A1 RID: 4257
		[Token(Token = "0x40010A1")]
		private static readonly Action<object> s_taskCancelCallback;

		// Token: 0x040010A2 RID: 4258
		[Token(Token = "0x40010A2")]
		private static readonly Func<Task.ContingentProperties> s_createContingentProperties;

		// Token: 0x040010A3 RID: 4259
		[Token(Token = "0x40010A3")]
		private static Task s_completedTask;

		// Token: 0x040010A4 RID: 4260
		[Token(Token = "0x40010A4")]
		private static readonly Predicate<Task> s_IsExceptionObservedByParentPredicate;

		// Token: 0x040010A5 RID: 4261
		[Token(Token = "0x40010A5")]
		private static ContextCallback s_ecCallback;

		// Token: 0x040010A6 RID: 4262
		[Token(Token = "0x40010A6")]
		private static readonly Predicate<object> s_IsTaskContinuationNullPredicate;

		// Token: 0x02000359 RID: 857
		[Token(Token = "0x2000359")]
		internal class ContingentProperties
		{
			// Token: 0x06001DCD RID: 7629 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DCD")]
			[Address(RVA = "0x883FD0", Offset = "0x8833D0", VA = "0x10883FD0")]
			internal void SetCompleted()
			{
			}

			// Token: 0x06001DCE RID: 7630 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DCE")]
			[Address(RVA = "0x883F00", Offset = "0x883300", VA = "0x10883F00")]
			internal void DeregisterCancellationCallback()
			{
			}

			// Token: 0x06001DCF RID: 7631 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DCF")]
			[Address(RVA = "0x884000", Offset = "0x883400", VA = "0x10884000")]
			public ContingentProperties()
			{
			}

			// Token: 0x040010A7 RID: 4263
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40010A7")]
			internal ExecutionContext m_capturedContext;

			// Token: 0x040010A8 RID: 4264
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40010A8")]
			internal ManualResetEventSlim m_completionEvent;

			// Token: 0x040010A9 RID: 4265
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40010A9")]
			internal TaskExceptionHolder m_exceptionsHolder;

			// Token: 0x040010AA RID: 4266
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40010AA")]
			internal CancellationToken m_cancellationToken;

			// Token: 0x040010AB RID: 4267
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40010AB")]
			internal Shared<CancellationTokenRegistration> m_cancellationRegistration;

			// Token: 0x040010AC RID: 4268
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40010AC")]
			internal int m_internalCancellationRequested;

			// Token: 0x040010AD RID: 4269
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40010AD")]
			internal int m_completionCountdown;

			// Token: 0x040010AE RID: 4270
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40010AE")]
			internal List<Task> m_exceptionalChildren;
		}

		// Token: 0x0200035A RID: 858
		[Token(Token = "0x200035A")]
		private sealed class SetOnInvokeMres : ManualResetEventSlim, ITaskCompletionAction
		{
			// Token: 0x06001DD0 RID: 7632 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DD0")]
			[Address(RVA = "0x88B5F0", Offset = "0x88A9F0", VA = "0x1088B5F0")]
			internal SetOnInvokeMres()
			{
			}

			// Token: 0x06001DD1 RID: 7633 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DD1")]
			[Address(RVA = "0x88B5D0", Offset = "0x88A9D0", VA = "0x1088B5D0", Slot = "6")]
			public void Invoke(Task completingTask)
			{
			}
		}

		// Token: 0x0200035B RID: 859
		[Token(Token = "0x200035B")]
		private sealed class DelayPromise : Task<VoidTaskResult>
		{
			// Token: 0x06001DD2 RID: 7634 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DD2")]
			[Address(RVA = "0x8847D0", Offset = "0x883BD0", VA = "0x108847D0")]
			internal DelayPromise(CancellationToken token)
			{
			}

			// Token: 0x06001DD3 RID: 7635 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DD3")]
			[Address(RVA = "0x8846E0", Offset = "0x883AE0", VA = "0x108846E0")]
			internal void Complete()
			{
			}

			// Token: 0x040010AF RID: 4271
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x40010AF")]
			internal readonly CancellationToken Token;

			// Token: 0x040010B0 RID: 4272
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x40010B0")]
			internal CancellationTokenRegistration Registration;

			// Token: 0x040010B1 RID: 4273
			[FieldOffset(Offset = "0x3C")]
			[Token(Token = "0x40010B1")]
			internal Timer Timer;
		}

		// Token: 0x0200035C RID: 860
		[Token(Token = "0x200035C")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass178_0
		{
			// Token: 0x06001DD4 RID: 7636 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DD4")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass178_0()
			{
			}

			// Token: 0x06001DD5 RID: 7637 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DD5")]
			[Address(RVA = "0x896610", Offset = "0x895A10", VA = "0x10896610")]
			internal void <ExecuteSelfReplicating>b__0(object <p0>)
			{
			}

			// Token: 0x040010B2 RID: 4274
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40010B2")]
			public Task root;

			// Token: 0x040010B3 RID: 4275
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40010B3")]
			public bool replicasAreQuitting;

			// Token: 0x040010B4 RID: 4276
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40010B4")]
			public Action<object> taskReplicaDelegate;

			// Token: 0x040010B5 RID: 4277
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40010B5")]
			public TaskCreationOptions creationOptionsForReplicas;

			// Token: 0x040010B6 RID: 4278
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40010B6")]
			public InternalTaskOptions internalOptionsForReplicas;
		}

		// Token: 0x0200035D RID: 861
		[Token(Token = "0x200035D")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06001DD6 RID: 7638 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6001DD6")]
			[Address(RVA = "0x896B60", Offset = "0x895F60", VA = "0x10896B60")]
			static <>c()
			{
			}

			// Token: 0x06001DD7 RID: 7639 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DD7")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06001DD8 RID: 7640 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DD8")]
			[Address(RVA = "0x896220", Offset = "0x895620", VA = "0x10896220")]
			internal void <Delay>b__276_0(object state)
			{
			}

			// Token: 0x06001DD9 RID: 7641 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001DD9")]
			[Address(RVA = "0x896280", Offset = "0x895680", VA = "0x10896280")]
			internal void <Delay>b__276_1(object state)
			{
			}

			// Token: 0x06001DDA RID: 7642 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6001DDA")]
			[Address(RVA = "0x896530", Offset = "0x895930", VA = "0x10896530")]
			internal Task.ContingentProperties <.cctor>b__295_0()
			{
				return null;
			}

			// Token: 0x06001DDB RID: 7643 RVA: 0x00013308 File Offset: 0x00011508
			[Token(Token = "0x6001DDB")]
			[Address(RVA = "0x896580", Offset = "0x895980", VA = "0x10896580")]
			internal bool <.cctor>b__295_1(Task t)
			{
				return default(bool);
			}

			// Token: 0x06001DDC RID: 7644 RVA: 0x00013320 File Offset: 0x00011520
			[Token(Token = "0x6001DDC")]
			[Address(RVA = "0x5BB460", Offset = "0x5BA860", VA = "0x105BB460")]
			internal bool <.cctor>b__295_2(object tc)
			{
				return default(bool);
			}

			// Token: 0x040010B7 RID: 4279
			[Token(Token = "0x40010B7")]
			public static readonly Task.<>c <>9;

			// Token: 0x040010B8 RID: 4280
			[Token(Token = "0x40010B8")]
			public static Action<object> <>9__276_0;

			// Token: 0x040010B9 RID: 4281
			[Token(Token = "0x40010B9")]
			public static TimerCallback <>9__276_1;
		}
	}
}
