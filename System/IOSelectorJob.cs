using System;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200008F RID: 143
	[Token(Token = "0x200008F")]
	[StructLayout(0)]
	internal class IOSelectorJob : IThreadPoolWorkItem
	{
		// Token: 0x060002B5 RID: 693 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002B5")]
		[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
		public IOSelectorJob(IOOperation operation, IOAsyncCallback callback, IOAsyncResult state)
		{
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002B6")]
		[Address(RVA = "0x84A4B0", Offset = "0x8498B0", VA = "0x1084A4B0", Slot = "4")]
		void IThreadPoolWorkItem.ExecuteWorkItem()
		{
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002B7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		void IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae)
		{
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002B8")]
		[Address(RVA = "0x84A480", Offset = "0x849880", VA = "0x1084A480")]
		public void MarkDisposed()
		{
		}

		// Token: 0x0400023D RID: 573
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400023D")]
		private IOOperation operation;

		// Token: 0x0400023E RID: 574
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400023E")]
		private IOAsyncCallback callback;

		// Token: 0x0400023F RID: 575
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400023F")]
		private IOAsyncResult state;
	}
}
