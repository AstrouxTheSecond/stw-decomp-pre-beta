using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Encapsulates the results of an asynchronous operation on a delegate.</summary>
	// Token: 0x020004B3 RID: 1203
	[Token(Token = "0x20004B3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[StructLayout(0)]
	public class AsyncResult : IAsyncResult, IMessageSink, IThreadPoolWorkItem
	{
		// Token: 0x0600252E RID: 9518 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600252E")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal AsyncResult()
		{
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600252F")]
		[Address(RVA = "0x5E5030", Offset = "0x5E4430", VA = "0x105E5030")]
		internal AsyncResult(WaitCallback cb, object state, bool capture_context)
		{
		}

		// Token: 0x06002530 RID: 9520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002530")]
		[Address(RVA = "0x5E4F50", Offset = "0x5E4350", VA = "0x105E4F50")]
		private static void WaitCallback_Context(object state)
		{
		}

		/// <summary>Gets the object provided as the last parameter of a <see langword="BeginInvoke" /> method call.</summary>
		/// <returns>The object provided as the last parameter of a <see langword="BeginInvoke" /> method call.</returns>
		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06002531 RID: 9521 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700052F")]
		public virtual object AsyncState
		{
			[Token(Token = "0x6002531")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a <see cref="T:System.Threading.WaitHandle" /> that encapsulates Win32 synchronization handles, and allows the implementation of various synchronization schemes.</summary>
		/// <returns>A <see cref="T:System.Threading.WaitHandle" /> that encapsulates Win32 synchronization handles, and allows the implementation of various synchronization schemes.</returns>
		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06002532 RID: 9522 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000530")]
		public virtual WaitHandle AsyncWaitHandle
		{
			[Token(Token = "0x6002532")]
			[Address(RVA = "0x5E50E0", Offset = "0x5E44E0", VA = "0x105E50E0", Slot = "13")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value indicating whether the <see langword="BeginInvoke" /> call completed synchronously.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see langword="BeginInvoke" /> call completed synchronously; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06002533 RID: 9523 RVA: 0x00014F88 File Offset: 0x00013188
		[Token(Token = "0x17000531")]
		public virtual bool CompletedSynchronously
		{
			[Token(Token = "0x6002533")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the server has completed the call.</summary>
		/// <returns>
		///   <see langword="true" /> after the server has completed the call; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06002534 RID: 9524 RVA: 0x00014FA0 File Offset: 0x000131A0
		[Token(Token = "0x17000532")]
		public virtual bool IsCompleted
		{
			[Token(Token = "0x6002534")]
			[Address(RVA = "0x5E51F0", Offset = "0x5E45F0", VA = "0x105E51F0", Slot = "15")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets a value indicating whether <see langword="EndInvoke" /> has been called on the current <see cref="T:System.Runtime.Remoting.Messaging.AsyncResult" />.</summary>
		/// <returns>
		///   <see langword="true" /> if <see langword="EndInvoke" /> has been called on the current <see cref="T:System.Runtime.Remoting.Messaging.AsyncResult" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06002535 RID: 9525 RVA: 0x00014FB8 File Offset: 0x000131B8
		// (set) Token: 0x06002536 RID: 9526 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000533")]
		public bool EndInvokeCalled
		{
			[Token(Token = "0x6002535")]
			[Address(RVA = "0x5E51E0", Offset = "0x5E45E0", VA = "0x105E51E0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6002536")]
			[Address(RVA = "0x5E5200", Offset = "0x5E4600", VA = "0x105E5200")]
			set
			{
			}
		}

		/// <summary>Gets the delegate object on which the asynchronous call was invoked.</summary>
		/// <returns>The delegate object on which the asynchronous call was invoked.</returns>
		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06002537 RID: 9527 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000534")]
		public virtual object AsyncDelegate
		{
			[Token(Token = "0x6002537")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "16")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the next message sink in the sink chain.</summary>
		/// <returns>An <see cref="T:System.Runtime.Remoting.Messaging.IMessageSink" /> interface that represents the next message sink in the sink chain.</returns>
		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06002538 RID: 9528 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000535")]
		public IMessageSink NextSink
		{
			[Token(Token = "0x6002538")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "17")]
			get
			{
				return null;
			}
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Remoting.Messaging.IMessageSink" /> interface.</summary>
		/// <param name="msg">The request <see cref="T:System.Runtime.Remoting.Messaging.IMessage" /> interface.</param>
		/// <param name="replySink">The response <see cref="T:System.Runtime.Remoting.Messaging.IMessageSink" /> interface.</param>
		/// <returns>No value is returned.</returns>
		// Token: 0x06002539 RID: 9529 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002539")]
		[Address(RVA = "0x5E4BE0", Offset = "0x5E3FE0", VA = "0x105E4BE0", Slot = "18")]
		public virtual IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return null;
		}

		/// <summary>Gets the response message for the asynchronous call.</summary>
		/// <returns>A remoting message that should represent a response to a method call on a remote object.</returns>
		// Token: 0x0600253A RID: 9530 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600253A")]
		[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0", Slot = "19")]
		public virtual IMessage GetReplyMessage()
		{
			return null;
		}

		/// <summary>Sets an <see cref="T:System.Runtime.Remoting.Messaging.IMessageCtrl" /> for the current remote method call, which provides a way to control asynchronous messages after they have been dispatched.</summary>
		/// <param name="mc">The <see cref="T:System.Runtime.Remoting.Messaging.IMessageCtrl" /> for the current remote method call.</param>
		// Token: 0x0600253B RID: 9531 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600253B")]
		[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990", Slot = "20")]
		public virtual void SetMessageCtrl(IMessageCtrl mc)
		{
		}

		// Token: 0x0600253C RID: 9532 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600253C")]
		[Address(RVA = "0x392370", Offset = "0x391770", VA = "0x10392370")]
		internal void SetCompletedSynchronously(bool completed)
		{
		}

		// Token: 0x0600253D RID: 9533 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600253D")]
		[Address(RVA = "0x5E4C30", Offset = "0x5E4030", VA = "0x105E4C30")]
		internal IMessage EndInvoke()
		{
			return null;
		}

		/// <summary>Synchronously processes a response message returned by a method call on a remote object.</summary>
		/// <param name="msg">A response message to a method call on a remote object.</param>
		/// <returns>Returns <see langword="null" />.</returns>
		// Token: 0x0600253E RID: 9534 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600253E")]
		[Address(RVA = "0x5E4D80", Offset = "0x5E4180", VA = "0x105E4D80", Slot = "21")]
		public virtual IMessage SyncProcessMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x0600253F RID: 9535 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002540 RID: 9536 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000536")]
		internal MonoMethodMessage CallMessage
		{
			[Token(Token = "0x600253F")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002540")]
			[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
			set
			{
			}
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002541")]
		[Address(RVA = "0x5E4D70", Offset = "0x5E4170", VA = "0x105E4D70", Slot = "10")]
		void IThreadPoolWorkItem.ExecuteWorkItem()
		{
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002542")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "11")]
		void IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae)
		{
		}

		// Token: 0x06002543 RID: 9539 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002543")]
		[Address(RVA = "0x5E4D70", Offset = "0x5E4170", VA = "0x105E4D70")]
		internal object Invoke()
		{
			return null;
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002544")]
		[Address(RVA = "0x5E4FE0", Offset = "0x5E43E0", VA = "0x105E4FE0")]
		static AsyncResult()
		{
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002545")]
		[Address(RVA = "0x5E4EC0", Offset = "0x5E42C0", VA = "0x105E4EC0")]
		[CompilerGenerated]
		private void <.ctor>b__17_0(object <p0>)
		{
		}

		// Token: 0x040015CE RID: 5582
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015CE")]
		private object async_state;

		// Token: 0x040015CF RID: 5583
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40015CF")]
		private WaitHandle handle;

		// Token: 0x040015D0 RID: 5584
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40015D0")]
		private object async_delegate;

		// Token: 0x040015D1 RID: 5585
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40015D1")]
		private IntPtr data;

		// Token: 0x040015D2 RID: 5586
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40015D2")]
		private object object_data;

		// Token: 0x040015D3 RID: 5587
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40015D3")]
		private bool sync_completed;

		// Token: 0x040015D4 RID: 5588
		[Cpp2IlInjected.FieldOffset(Offset = "0x1D")]
		[Token(Token = "0x40015D4")]
		private bool completed;

		// Token: 0x040015D5 RID: 5589
		[Cpp2IlInjected.FieldOffset(Offset = "0x1E")]
		[Token(Token = "0x40015D5")]
		private bool endinvoke_called;

		// Token: 0x040015D6 RID: 5590
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40015D6")]
		private object async_callback;

		// Token: 0x040015D7 RID: 5591
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40015D7")]
		private ExecutionContext current;

		// Token: 0x040015D8 RID: 5592
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40015D8")]
		private ExecutionContext original;

		// Token: 0x040015D9 RID: 5593
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40015D9")]
		private long add_time;

		// Token: 0x040015DA RID: 5594
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40015DA")]
		private MonoMethodMessage call_message;

		// Token: 0x040015DB RID: 5595
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40015DB")]
		private IMessageCtrl message_ctrl;

		// Token: 0x040015DC RID: 5596
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40015DC")]
		private IMessage reply_message;

		// Token: 0x040015DD RID: 5597
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40015DD")]
		private WaitCallback orig_cb;

		// Token: 0x040015DE RID: 5598
		[Token(Token = "0x40015DE")]
		internal static ContextCallback ccb;
	}
}
