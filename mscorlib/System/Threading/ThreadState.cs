using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Specifies the execution states of a <see cref="T:System.Threading.Thread" />.</summary>
	// Token: 0x02000334 RID: 820
	[Token(Token = "0x2000334")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6E50", Offset = "0x6250")]
	[Serializable]
	public enum ThreadState
	{
		/// <summary>The thread has been started and not yet stopped.</summary>
		// Token: 0x04000FEA RID: 4074
		[Token(Token = "0x4000FEA")]
		Running = 0,
		/// <summary>The thread is being requested to stop. This is for internal use only.</summary>
		// Token: 0x04000FEB RID: 4075
		[Token(Token = "0x4000FEB")]
		StopRequested = 1,
		/// <summary>The thread is being requested to suspend.</summary>
		// Token: 0x04000FEC RID: 4076
		[Token(Token = "0x4000FEC")]
		SuspendRequested = 2,
		/// <summary>The thread is being executed as a background thread, as opposed to a foreground thread. This state is controlled by setting the <see cref="P:System.Threading.Thread.IsBackground" /> property.</summary>
		// Token: 0x04000FED RID: 4077
		[Token(Token = "0x4000FED")]
		Background = 4,
		/// <summary>The <see cref="M:System.Threading.Thread.Start" /> method has not been invoked on the thread.</summary>
		// Token: 0x04000FEE RID: 4078
		[Token(Token = "0x4000FEE")]
		Unstarted = 8,
		/// <summary>The thread has stopped.</summary>
		// Token: 0x04000FEF RID: 4079
		[Token(Token = "0x4000FEF")]
		Stopped = 16,
		/// <summary>The thread is blocked. This could be the result of calling <see cref="M:System.Threading.Thread.Sleep(System.Int32)" /> or <see cref="M:System.Threading.Thread.Join" />, of requesting a lock - for example, by calling <see cref="M:System.Threading.Monitor.Enter(System.Object)" /> or <see cref="M:System.Threading.Monitor.Wait(System.Object,System.Int32,System.Boolean)" /> - or of waiting on a thread synchronization object such as <see cref="T:System.Threading.ManualResetEvent" />.</summary>
		// Token: 0x04000FF0 RID: 4080
		[Token(Token = "0x4000FF0")]
		WaitSleepJoin = 32,
		/// <summary>The thread has been suspended.</summary>
		// Token: 0x04000FF1 RID: 4081
		[Token(Token = "0x4000FF1")]
		Suspended = 64,
		/// <summary>The <see cref="M:System.Threading.Thread.Abort(System.Object)" /> method has been invoked on the thread, but the thread has not yet received the pending <see cref="T:System.Threading.ThreadAbortException" /> that will attempt to terminate it.</summary>
		// Token: 0x04000FF2 RID: 4082
		[Token(Token = "0x4000FF2")]
		AbortRequested = 128,
		/// <summary>The thread state includes <see cref="F:System.Threading.ThreadState.AbortRequested" /> and the thread is now dead, but its state has not yet changed to <see cref="F:System.Threading.ThreadState.Stopped" />.</summary>
		// Token: 0x04000FF3 RID: 4083
		[Token(Token = "0x4000FF3")]
		Aborted = 256
	}
}
