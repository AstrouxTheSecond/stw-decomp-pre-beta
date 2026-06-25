using System;
using System.Globalization;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using System.Security.Principal;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Creates and controls a thread, sets its priority, and gets its status.</summary>
	// Token: 0x02000322 RID: 802
	[Token(Token = "0x2000322")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x1D490", Offset = "0x1C890")]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0x1D490", Offset = "0x1C890")]
	[ComDefaultInterface(typeof(_Thread))]
	[StructLayout(0)]
	public sealed class Thread : CriticalFinalizerObject, _Thread
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.Thread" /> class.</summary>
		/// <param name="start">A <see cref="T:System.Threading.ThreadStart" /> delegate that represents the methods to be invoked when this thread begins executing.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="start" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001C28 RID: 7208 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C28")]
		[Address(RVA = "0x9D8250", Offset = "0x9D7650", VA = "0x109D8250")]
		public Thread(ThreadStart start)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.Thread" /> class, specifying a delegate that allows an object to be passed to the thread when the thread is started.</summary>
		/// <param name="start">A delegate that represents the methods to be invoked when this thread begins executing.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="start" /> is <see langword="null" />.</exception>
		// Token: 0x06001C29 RID: 7209 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C29")]
		[Address(RVA = "0x9D81D0", Offset = "0x9D75D0", VA = "0x109D81D0")]
		public Thread(ParameterizedThreadStart start)
		{
		}

		/// <summary>Causes the operating system to change the state of the current instance to <see cref="F:System.Threading.ThreadState.Running" />.</summary>
		/// <exception cref="T:System.Threading.ThreadStateException">The thread has already been started.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is not enough memory available to start this thread.</exception>
		// Token: 0x06001C2A RID: 7210 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C2A")]
		[Address(RVA = "0x9D7FE0", Offset = "0x9D73E0", VA = "0x109D7FE0")]
		public void Start()
		{
		}

		/// <summary>Causes the operating system to change the state of the current instance to <see cref="F:System.Threading.ThreadState.Running" />, and optionally supplies an object containing data to be used by the method the thread executes.</summary>
		/// <param name="parameter">An object that contains data to be used by the method the thread executes.</param>
		/// <exception cref="T:System.Threading.ThreadStateException">The thread has already been started.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is not enough memory available to start this thread.</exception>
		/// <exception cref="T:System.InvalidOperationException">This thread was created using a <see cref="T:System.Threading.ThreadStart" /> delegate instead of a <see cref="T:System.Threading.ParameterizedThreadStart" /> delegate.</exception>
		// Token: 0x06001C2B RID: 7211 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C2B")]
		[Address(RVA = "0x9D7F40", Offset = "0x9D7340", VA = "0x109D7F40")]
		public void Start(object parameter)
		{
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C2C")]
		[Address(RVA = "0x9D8000", Offset = "0x9D7400", VA = "0x109D8000")]
		private void Start(ref StackCrawlMark stackMark)
		{
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x00012708 File Offset: 0x00010908
		[Token(Token = "0x6001C2D")]
		[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		internal ExecutionContext.Reader GetExecutionContextReader()
		{
			return default(ExecutionContext.Reader);
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06001C2E RID: 7214 RVA: 0x00012720 File Offset: 0x00010920
		// (set) Token: 0x06001C2F RID: 7215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003D8")]
		internal bool ExecutionContextBelongsToCurrentScope
		{
			[Token(Token = "0x6001C2E")]
			[Address(RVA = "0x9D8360", Offset = "0x9D7760", VA = "0x109D8360")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001C2F")]
			[Address(RVA = "0x9D8420", Offset = "0x9D7820", VA = "0x109D8420")]
			set
			{
			}
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001C30")]
		[Address(RVA = "0x9D7A90", Offset = "0x9D6E90", VA = "0x109D7A90")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		internal ExecutionContext GetMutableExecutionContext()
		{
			return null;
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C31")]
		[Address(RVA = "0x9D7BD0", Offset = "0x9D6FD0", VA = "0x109D7BD0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		internal void SetExecutionContext(ExecutionContext value, bool belongsToCurrentScope)
		{
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C32")]
		[Address(RVA = "0x9D7BD0", Offset = "0x9D6FD0", VA = "0x109D7BD0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		internal void SetExecutionContext(ExecutionContext.Reader value, bool belongsToCurrentScope)
		{
		}

		/// <summary>Interrupts a thread that is in the <see langword="WaitSleepJoin" /> thread state.</summary>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the appropriate <see cref="T:System.Security.Permissions.SecurityPermission" />.</exception>
		// Token: 0x06001C33 RID: 7219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C33")]
		[Address(RVA = "0x9D7BB0", Offset = "0x9D6FB0", VA = "0x109D7BB0")]
		public void Interrupt()
		{
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C34")]
		[Address(RVA = "0x9D7BB0", Offset = "0x9D6FB0", VA = "0x109D7BB0")]
		private void InterruptInternal()
		{
		}

		/// <summary>Gets or sets a value indicating the scheduling priority of a thread.</summary>
		/// <returns>One of the <see cref="T:System.Threading.ThreadPriority" /> values. The default value is <see cref="F:System.Threading.ThreadPriority.Normal" />.</returns>
		/// <exception cref="T:System.Threading.ThreadStateException">The thread has reached a final state, such as <see cref="F:System.Threading.ThreadState.Aborted" />.</exception>
		/// <exception cref="T:System.ArgumentException">The value specified for a set operation is not a valid <see cref="T:System.Threading.ThreadPriority" /> value.</exception>
		// Token: 0x170003D9 RID: 985
		// (set) Token: 0x06001C35 RID: 7221 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003D9")]
		public ThreadPriority Priority
		{
			[Token(Token = "0x6001C35")]
			[Address(RVA = "0x9D7C10", Offset = "0x9D7010", VA = "0x109D7C10")]
			set
			{
			}
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C36")]
		[Address(RVA = "0x9D7C10", Offset = "0x9D7010", VA = "0x109D7C10")]
		private void SetPriorityNative(int priority)
		{
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C37")]
		[Address(RVA = "0x9D7DF0", Offset = "0x9D71F0", VA = "0x109D7DF0")]
		private static void SleepInternal(int millisecondsTimeout)
		{
		}

		/// <summary>Suspends the current thread for the specified number of milliseconds.</summary>
		/// <param name="millisecondsTimeout">The number of milliseconds for which the thread is suspended. If the value of the <paramref name="millisecondsTimeout" /> argument is zero, the thread relinquishes the remainder of its time slice to any thread of equal priority that is ready to run. If there are no other threads of equal priority that are ready to run, execution of the current thread is not suspended.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The time-out value is negative and is not equal to <see cref="F:System.Threading.Timeout.Infinite" />.</exception>
		// Token: 0x06001C38 RID: 7224 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C38")]
		[Address(RVA = "0x9D7E00", Offset = "0x9D7200", VA = "0x109D7E00")]
		public static void Sleep(int millisecondsTimeout)
		{
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x00012738 File Offset: 0x00010938
		[Token(Token = "0x6001C39")]
		[Address(RVA = "0x9D81C0", Offset = "0x9D75C0", VA = "0x109D81C0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		private static bool YieldInternal()
		{
			return default(bool);
		}

		/// <summary>Causes the calling thread to yield execution to another thread that is ready to run on the current processor. The operating system selects the thread to yield to.</summary>
		/// <returns>
		///   <see langword="true" /> if the operating system switched execution to another thread; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001C3A RID: 7226 RVA: 0x00012750 File Offset: 0x00010950
		[Token(Token = "0x6001C3A")]
		[Address(RVA = "0x9D81C0", Offset = "0x9D75C0", VA = "0x109D81C0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static bool Yield()
		{
			return default(bool);
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C3B")]
		[Address(RVA = "0x9D7C30", Offset = "0x9D7030", VA = "0x109D7C30")]
		private void SetStartHelper(Delegate start, int maxStackSize)
		{
		}

		/// <summary>Gets or sets the current culture used by the Resource Manager to look up culture-specific resources at run time.</summary>
		/// <returns>An object that represents the current culture.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is set to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The property is set to a culture name that cannot be used to locate a resource file. Resource filenames must include only letters, numbers, hyphens or underscores.</exception>
		/// <exception cref="T:System.InvalidOperationException">.NET Core only: Reading or writing the culture of a thread from another thread is not supported.</exception>
		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001C3C RID: 7228 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003DA")]
		public CultureInfo CurrentUICulture
		{
			[Token(Token = "0x6001C3C")]
			[Address(RVA = "0x9D79B0", Offset = "0x9D6DB0", VA = "0x109D79B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001C3D")]
		[Address(RVA = "0x9D79B0", Offset = "0x9D6DB0", VA = "0x109D79B0")]
		internal CultureInfo GetCurrentUICultureNoAppX()
		{
			return null;
		}

		/// <summary>Gets or sets the culture for the current thread.</summary>
		/// <returns>An object that represents the culture for the current thread.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">.NET Core only: Reading or writing the culture of a thread from another thread is not supported.</exception>
		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001C3E RID: 7230 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003DB")]
		public CultureInfo CurrentCulture
		{
			[Token(Token = "0x6001C3E")]
			[Address(RVA = "0x9D7900", Offset = "0x9D6D00", VA = "0x109D7900")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001C3F")]
		[Address(RVA = "0x9D7900", Offset = "0x9D6D00", VA = "0x109D7900")]
		private CultureInfo GetCurrentCultureNoAppX()
		{
			return null;
		}

		/// <summary>Synchronizes memory access as follows: The processor executing the current thread cannot reorder instructions in such a way that memory accesses prior to the call to <see cref="M:System.Threading.Thread.MemoryBarrier" /> execute after memory accesses that follow the call to <see cref="M:System.Threading.Thread.MemoryBarrier" />.</summary>
		// Token: 0x06001C40 RID: 7232 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C40")]
		[Address(RVA = "0x9D7BC0", Offset = "0x9D6FC0", VA = "0x109D7BC0")]
		public static void MemoryBarrier()
		{
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C41")]
		[Address(RVA = "0x9D7870", Offset = "0x9D6C70", VA = "0x109D7870")]
		private void ConstructInternalThread()
		{
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06001C42 RID: 7234 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003DC")]
		private InternalThread Internal
		{
			[Token(Token = "0x6001C42")]
			[Address(RVA = "0x9D8370", Offset = "0x9D7770", VA = "0x109D8370")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the current context in which the thread is executing.</summary>
		/// <returns>A <see cref="T:System.Runtime.Remoting.Contexts.Context" /> representing the current thread context.</returns>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06001C43 RID: 7235 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003DD")]
		public static Context CurrentContext
		{
			[Token(Token = "0x6001C43")]
			[Address(RVA = "0x5EE030", Offset = "0x5ED430", VA = "0x105EE030")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001C44")]
		[Address(RVA = "0x9D79A0", Offset = "0x9D6DA0", VA = "0x109D79A0")]
		private static Thread GetCurrentThread()
		{
			return null;
		}

		/// <summary>Gets the currently running thread.</summary>
		/// <returns>A <see cref="T:System.Threading.Thread" /> that is the representation of the currently running thread.</returns>
		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06001C45 RID: 7237 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003DE")]
		public static Thread CurrentThread
		{
			[Token(Token = "0x6001C45")]
			[Address(RVA = "0x9D8320", Offset = "0x9D7720", VA = "0x109D8320")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001C46 RID: 7238 RVA: 0x00012768 File Offset: 0x00010968
		[Token(Token = "0x170003DF")]
		internal static int CurrentThreadId
		{
			[Token(Token = "0x6001C46")]
			[Address(RVA = "0x9D82D0", Offset = "0x9D76D0", VA = "0x109D82D0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Returns a unique application domain identifier.</summary>
		/// <returns>A 32-bit signed integer uniquely identifying the application domain.</returns>
		// Token: 0x06001C47 RID: 7239 RVA: 0x00012780 File Offset: 0x00010980
		[Token(Token = "0x6001C47")]
		[Address(RVA = "0x9D7A50", Offset = "0x9D6E50", VA = "0x109D7A50")]
		public static int GetDomainID()
		{
			return 0;
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x00012798 File Offset: 0x00010998
		[Token(Token = "0x6001C48")]
		[Address(RVA = "0x9D8120", Offset = "0x9D7520", VA = "0x109D8120")]
		private IntPtr Thread_internal(MulticastDelegate start)
		{
			return 0;
		}

		/// <summary>Ensures that resources are freed and other cleanup operations are performed when the garbage collector reclaims the <see cref="T:System.Threading.Thread" /> object.</summary>
		// Token: 0x06001C49 RID: 7241 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C49")]
		[Address(RVA = "0x889560", Offset = "0x888960", VA = "0x10889560", Slot = "1")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		protected override void Finalize()
		{
		}

		/// <summary>Gets a value indicating whether or not a thread belongs to the managed thread pool.</summary>
		/// <returns>
		///   <see langword="true" /> if this thread belongs to the managed thread pool; otherwise, <see langword="false" />.</returns>
		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06001C4A RID: 7242 RVA: 0x000127B0 File Offset: 0x000109B0
		[Token(Token = "0x170003E0")]
		public bool IsThreadPoolThread
		{
			[Token(Token = "0x6001C4A")]
			[Address(RVA = "0x9D83C0", Offset = "0x9D77C0", VA = "0x109D83C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06001C4B RID: 7243 RVA: 0x000127C8 File Offset: 0x000109C8
		[Token(Token = "0x170003E1")]
		internal bool IsThreadPoolThreadInternal
		{
			[Token(Token = "0x6001C4B")]
			[Address(RVA = "0x9D83C0", Offset = "0x9D77C0", VA = "0x109D83C0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating the execution status of the current thread.</summary>
		/// <returns>
		///   <see langword="true" /> if this thread has been started and has not terminated normally or aborted; otherwise, <see langword="false" />.</returns>
		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06001C4C RID: 7244 RVA: 0x000127E0 File Offset: 0x000109E0
		[Token(Token = "0x170003E2")]
		public bool IsAlive
		{
			[Token(Token = "0x6001C4C")]
			[Address(RVA = "0x9D8390", Offset = "0x9D7790", VA = "0x109D8390")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets a value indicating whether or not a thread is a background thread.</summary>
		/// <returns>
		///   <see langword="true" /> if this thread is or is to become a background thread; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Threading.ThreadStateException">The thread is dead.</exception>
		// Token: 0x170003E3 RID: 995
		// (set) Token: 0x06001C4D RID: 7245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003E3")]
		public bool IsBackground
		{
			[Token(Token = "0x6001C4D")]
			[Address(RVA = "0x9D8440", Offset = "0x9D7840", VA = "0x109D8440")]
			set
			{
			}
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C4E")]
		[Address(RVA = "0x9D7BF0", Offset = "0x9D6FF0", VA = "0x109D7BF0")]
		private static void SetName_internal(InternalThread thread, string name)
		{
		}

		/// <summary>Gets or sets the name of the thread.</summary>
		/// <returns>A string containing the name of the thread, or <see langword="null" /> if no name was set.</returns>
		/// <exception cref="T:System.InvalidOperationException">A set operation was requested, but the <see langword="Name" /> property has already been set.</exception>
		// Token: 0x170003E4 RID: 996
		// (set) Token: 0x06001C4F RID: 7247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003E4")]
		public string Name
		{
			[Token(Token = "0x6001C4F")]
			[Address(RVA = "0x9D8500", Offset = "0x9D7900", VA = "0x109D8500")]
			set
			{
			}
		}

		/// <summary>Gets a value containing the states of the current thread.</summary>
		/// <returns>One of the <see cref="T:System.Threading.ThreadState" /> values indicating the state of the current thread. The initial value is <see langword="Unstarted" />.</returns>
		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06001C50 RID: 7248 RVA: 0x000127F8 File Offset: 0x000109F8
		[Token(Token = "0x170003E5")]
		public ThreadState ThreadState
		{
			[Token(Token = "0x6001C50")]
			[Address(RVA = "0x9D83F0", Offset = "0x9D77F0", VA = "0x109D83F0")]
			get
			{
				return ThreadState.Running;
			}
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C51")]
		[Address(RVA = "0x9D7EB0", Offset = "0x9D72B0", VA = "0x109D7EB0")]
		private static void SpinWait_nop()
		{
		}

		/// <summary>Causes a thread to wait the number of times defined by the <paramref name="iterations" /> parameter.</summary>
		/// <param name="iterations">A 32-bit signed integer that defines how long a thread is to wait.</param>
		// Token: 0x06001C52 RID: 7250 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C52")]
		[Address(RVA = "0x9D7E80", Offset = "0x9D7280", VA = "0x109D7E80")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static void SpinWait(int iterations)
		{
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C53")]
		[Address(RVA = "0x9D7EC0", Offset = "0x9D72C0", VA = "0x109D7EC0")]
		private void StartInternal(IPrincipal principal, ref StackCrawlMark stackMark)
		{
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C54")]
		[Address(RVA = "0x9D7DD0", Offset = "0x9D71D0", VA = "0x109D7DD0")]
		private static void SetState(InternalThread thread, ThreadState set)
		{
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C55")]
		[Address(RVA = "0x9D7850", Offset = "0x9D6C50", VA = "0x109D7850")]
		private static void ClrState(InternalThread thread, ThreadState clr)
		{
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x00012810 File Offset: 0x00010A10
		[Token(Token = "0x6001C56")]
		[Address(RVA = "0x9D7BA0", Offset = "0x9D6FA0", VA = "0x109D7BA0")]
		private static ThreadState GetState(InternalThread thread)
		{
			return ThreadState.Running;
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x00012828 File Offset: 0x00010A28
		[Token(Token = "0x6001C57")]
		[Address(RVA = "0x9D8110", Offset = "0x9D7510", VA = "0x109D8110")]
		private static int SystemMaxStackStize()
		{
			return 0;
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x00012840 File Offset: 0x00010A40
		[Token(Token = "0x6001C58")]
		[Address(RVA = "0x9D7B00", Offset = "0x9D6F00", VA = "0x109D7B00")]
		private static int GetProcessDefaultStackSize(int maxStackSize)
		{
			return 0;
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C59")]
		[Address(RVA = "0x9D7D90", Offset = "0x9D7190", VA = "0x109D7D90")]
		private void SetStart(MulticastDelegate start, int maxStackSize)
		{
		}

		/// <summary>Gets a unique identifier for the current managed thread.</summary>
		/// <returns>An integer that represents a unique identifier for this managed thread.</returns>
		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001C5A RID: 7258 RVA: 0x00012858 File Offset: 0x00010A58
		[Token(Token = "0x170003E6")]
		public int ManagedThreadId
		{
			[Token(Token = "0x6001C5A")]
			[Address(RVA = "0x9D7A60", Offset = "0x9D6E60", VA = "0x109D7A60")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Notifies a host that execution is about to enter a region of code in which the effects of a thread abort or unhandled exception might jeopardize other tasks in the application domain.</summary>
		// Token: 0x06001C5B RID: 7259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C5B")]
		[Address(RVA = "0x9D77D0", Offset = "0x9D6BD0", VA = "0x109D77D0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		public static void BeginCriticalRegion()
		{
		}

		/// <summary>Notifies a host that execution is about to enter a region of code in which the effects of a thread abort or unhandled exception are limited to the current task.</summary>
		// Token: 0x06001C5C RID: 7260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C5C")]
		[Address(RVA = "0x9D7880", Offset = "0x9D6C80", VA = "0x109D7880")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static void EndCriticalRegion()
		{
		}

		/// <summary>Returns a hash code for the current thread.</summary>
		/// <returns>An integer hash code value.</returns>
		// Token: 0x06001C5D RID: 7261 RVA: 0x00012870 File Offset: 0x00010A70
		[Token(Token = "0x6001C5D")]
		[Address(RVA = "0x9D7A60", Offset = "0x9D6E60", VA = "0x109D7A60", Slot = "2")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x00012888 File Offset: 0x00010A88
		[Token(Token = "0x6001C5E")]
		[Address(RVA = "0x9D8140", Offset = "0x9D7540", VA = "0x109D8140")]
		private ThreadState ValidateThreadState()
		{
			return ThreadState.Running;
		}

		// Token: 0x04000FB4 RID: 4020
		[Token(Token = "0x4000FB4")]
		private static LocalDataStoreMgr s_LocalDataStoreMgr;

		// Token: 0x04000FB5 RID: 4021
		[Token(Token = "0x4000FB5")]
		[ThreadStatic]
		private static LocalDataStoreHolder s_LocalDataStore;

		// Token: 0x04000FB6 RID: 4022
		[Token(Token = "0x4000FB6")]
		[ThreadStatic]
		internal static CultureInfo m_CurrentCulture;

		// Token: 0x04000FB7 RID: 4023
		[Token(Token = "0x4000FB7")]
		[ThreadStatic]
		internal static CultureInfo m_CurrentUICulture;

		// Token: 0x04000FB8 RID: 4024
		[Token(Token = "0x4000FB8")]
		private static AsyncLocal<CultureInfo> s_asyncLocalCurrentCulture;

		// Token: 0x04000FB9 RID: 4025
		[Token(Token = "0x4000FB9")]
		private static AsyncLocal<CultureInfo> s_asyncLocalCurrentUICulture;

		// Token: 0x04000FBA RID: 4026
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000FBA")]
		private InternalThread internal_thread;

		// Token: 0x04000FBB RID: 4027
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000FBB")]
		private object m_ThreadStartArg;

		// Token: 0x04000FBC RID: 4028
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000FBC")]
		private object pending_exception;

		// Token: 0x04000FBD RID: 4029
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000FBD")]
		private IPrincipal principal;

		// Token: 0x04000FBE RID: 4030
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000FBE")]
		private int principal_version;

		// Token: 0x04000FBF RID: 4031
		[Token(Token = "0x4000FBF")]
		[ThreadStatic]
		private static Thread current_thread;

		// Token: 0x04000FC0 RID: 4032
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000FC0")]
		private MulticastDelegate m_Delegate;

		// Token: 0x04000FC1 RID: 4033
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000FC1")]
		private ExecutionContext m_ExecutionContext;

		// Token: 0x04000FC2 RID: 4034
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000FC2")]
		private bool m_ExecutionContextBelongsToOuterScope;
	}
}
