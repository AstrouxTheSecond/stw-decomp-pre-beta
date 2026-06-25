using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001D9 RID: 473
	[Token(Token = "0x20001D9")]
	internal class SimpleAsyncResult : IAsyncResult
	{
		// Token: 0x06000ADC RID: 2780 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ADC")]
		[Address(RVA = "0x745700", Offset = "0x744B00", VA = "0x10745700")]
		private SimpleAsyncResult(SimpleAsyncCallback cb)
		{
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ADD")]
		[Address(RVA = "0x745660", Offset = "0x744A60", VA = "0x10745660")]
		protected SimpleAsyncResult(AsyncCallback cb, object state)
		{
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ADE")]
		[Address(RVA = "0x7452D0", Offset = "0x7446D0", VA = "0x107452D0")]
		public static void Run(Func<SimpleAsyncResult, bool> func, SimpleAsyncCallback callback)
		{
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ADF")]
		[Address(RVA = "0x745220", Offset = "0x744620", VA = "0x10745220")]
		public static void RunWithLock(object locker, Func<SimpleAsyncResult, bool> func, SimpleAsyncCallback callback)
		{
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE0")]
		[Address(RVA = "0x745150", Offset = "0x744550", VA = "0x10745150")]
		protected void Reset_internal()
		{
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE1")]
		[Address(RVA = "0x745580", Offset = "0x744980", VA = "0x10745580")]
		internal void SetCompleted(bool synch, Exception e)
		{
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE2")]
		[Address(RVA = "0x745540", Offset = "0x744940", VA = "0x10745540")]
		internal void SetCompleted(bool synch)
		{
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE3")]
		[Address(RVA = "0x745450", Offset = "0x744850", VA = "0x10745450")]
		private void SetCompleted_internal(bool synch, Exception e)
		{
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE4")]
		[Address(RVA = "0x745520", Offset = "0x744920", VA = "0x10745520")]
		protected void SetCompleted_internal(bool synch)
		{
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE5")]
		[Address(RVA = "0x745120", Offset = "0x744520", VA = "0x10745120")]
		private void DoCallback_private()
		{
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE6")]
		[Address(RVA = "0x7450F0", Offset = "0x7444F0", VA = "0x107450F0")]
		protected void DoCallback_internal()
		{
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE7")]
		[Address(RVA = "0x745610", Offset = "0x744A10", VA = "0x10745610")]
		internal void WaitUntilComplete()
		{
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x00005D60 File Offset: 0x00003F60
		[Token(Token = "0x6000AE8")]
		[Address(RVA = "0x7455C0", Offset = "0x7449C0", VA = "0x107455C0")]
		internal bool WaitUntilComplete(int timeout, bool exitContext)
		{
			return default(bool);
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000219")]
		public object AsyncState
		{
			[Token(Token = "0x6000AE9")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000AEA RID: 2794 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700021A")]
		public WaitHandle AsyncWaitHandle
		{
			[Token(Token = "0x6000AEA")]
			[Address(RVA = "0x745760", Offset = "0x744B60", VA = "0x10745760", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x00005D78 File Offset: 0x00003F78
		[Token(Token = "0x1700021B")]
		public bool CompletedSynchronously
		{
			[Token(Token = "0x6000AEB")]
			[Address(RVA = "0x745860", Offset = "0x744C60", VA = "0x10745860", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000AEC RID: 2796 RVA: 0x00005D90 File Offset: 0x00003F90
		[Token(Token = "0x1700021C")]
		internal bool CompletedSynchronouslyPeek
		{
			[Token(Token = "0x6000AEC")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x00005DA8 File Offset: 0x00003FA8
		[Token(Token = "0x1700021D")]
		public bool IsCompleted
		{
			[Token(Token = "0x6000AED")]
			[Address(RVA = "0x7458F0", Offset = "0x744CF0", VA = "0x107458F0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000AEE RID: 2798 RVA: 0x00005DC0 File Offset: 0x00003FC0
		[Token(Token = "0x1700021E")]
		internal bool GotException
		{
			[Token(Token = "0x6000AEE")]
			[Address(RVA = "0x7458E0", Offset = "0x744CE0", VA = "0x107458E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700021F")]
		internal Exception Exception
		{
			[Token(Token = "0x6000AEF")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000774 RID: 1908
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000774")]
		private ManualResetEvent handle;

		// Token: 0x04000775 RID: 1909
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000775")]
		private bool synch;

		// Token: 0x04000776 RID: 1910
		[FieldOffset(Offset = "0xD")]
		[Token(Token = "0x4000776")]
		private bool isCompleted;

		// Token: 0x04000777 RID: 1911
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000777")]
		private readonly SimpleAsyncCallback cb;

		// Token: 0x04000778 RID: 1912
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000778")]
		private object state;

		// Token: 0x04000779 RID: 1913
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000779")]
		private bool callbackDone;

		// Token: 0x0400077A RID: 1914
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400077A")]
		private Exception exc;

		// Token: 0x0400077B RID: 1915
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400077B")]
		private object locker;

		// Token: 0x0400077C RID: 1916
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400077C")]
		private bool? user_read_synch;

		// Token: 0x020001DA RID: 474
		[Token(Token = "0x20001DA")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0
		{
			// Token: 0x06000AF0 RID: 2800 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AF0")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass9_0()
			{
			}

			// Token: 0x06000AF1 RID: 2801 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AF1")]
			[Address(RVA = "0x752220", Offset = "0x751620", VA = "0x10752220")]
			internal void <.ctor>b__0(SimpleAsyncResult result)
			{
			}

			// Token: 0x0400077D RID: 1917
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400077D")]
			public AsyncCallback cb;

			// Token: 0x0400077E RID: 1918
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400077E")]
			public SimpleAsyncResult <>4__this;
		}

		// Token: 0x020001DB RID: 475
		[Token(Token = "0x20001DB")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			// Token: 0x06000AF2 RID: 2802 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AF2")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass11_0()
			{
			}

			// Token: 0x06000AF3 RID: 2803 RVA: 0x00005DD8 File Offset: 0x00003FD8
			[Token(Token = "0x6000AF3")]
			[Address(RVA = "0x751F50", Offset = "0x751350", VA = "0x10751F50")]
			internal bool <RunWithLock>b__0(SimpleAsyncResult inner)
			{
				return default(bool);
			}

			// Token: 0x06000AF4 RID: 2804 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AF4")]
			[Address(RVA = "0x751FC0", Offset = "0x7513C0", VA = "0x10751FC0")]
			internal void <RunWithLock>b__1(SimpleAsyncResult inner)
			{
			}

			// Token: 0x0400077F RID: 1919
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400077F")]
			public Func<SimpleAsyncResult, bool> func;

			// Token: 0x04000780 RID: 1920
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000780")]
			public object locker;

			// Token: 0x04000781 RID: 1921
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000781")]
			public SimpleAsyncCallback callback;
		}
	}
}
