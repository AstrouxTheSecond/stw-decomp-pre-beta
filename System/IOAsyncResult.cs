using System;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200008E RID: 142
	[Token(Token = "0x200008E")]
	[StructLayout(0)]
	internal abstract class IOAsyncResult : IAsyncResult
	{
		// Token: 0x060002AC RID: 684 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002AC")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		protected IOAsyncResult(AsyncCallback async_callback, object async_state)
		{
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060002AD RID: 685 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006B")]
		public AsyncCallback AsyncCallback
		{
			[Token(Token = "0x60002AD")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060002AE RID: 686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006C")]
		public object AsyncState
		{
			[Token(Token = "0x60002AE")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060002AF RID: 687 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006D")]
		public WaitHandle AsyncWaitHandle
		{
			[Token(Token = "0x60002AF")]
			[Address(RVA = "0x84A2C0", Offset = "0x8496C0", VA = "0x1084A2C0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x00003030 File Offset: 0x00001230
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700006E")]
		public bool CompletedSynchronously
		{
			[Token(Token = "0x60002B0")]
			[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70", Slot = "7")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60002B1")]
			[Address(RVA = "0x366740", Offset = "0x365B40", VA = "0x10366740")]
			protected set
			{
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x00003048 File Offset: 0x00001248
		// (set) Token: 0x060002B3 RID: 691 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700006F")]
		public bool IsCompleted
		{
			[Token(Token = "0x60002B2")]
			[Address(RVA = "0x29FC10", Offset = "0x29F010", VA = "0x1029FC10", Slot = "4")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60002B3")]
			[Address(RVA = "0x84A3C0", Offset = "0x8497C0", VA = "0x1084A3C0")]
			protected set
			{
			}
		}

		// Token: 0x060002B4 RID: 692
		[Token(Token = "0x60002B4")]
		[Address(Slot = "8")]
		internal abstract void CompleteDisposed();

		// Token: 0x04000238 RID: 568
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000238")]
		private AsyncCallback async_callback;

		// Token: 0x04000239 RID: 569
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000239")]
		private object async_state;

		// Token: 0x0400023A RID: 570
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400023A")]
		private ManualResetEvent wait_handle;

		// Token: 0x0400023B RID: 571
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400023B")]
		private bool completed_synchronously;

		// Token: 0x0400023C RID: 572
		[Cpp2IlInjected.FieldOffset(Offset = "0x15")]
		[Token(Token = "0x400023C")]
		private bool completed;
	}
}
