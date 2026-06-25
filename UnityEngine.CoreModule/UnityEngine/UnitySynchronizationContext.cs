using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000CE RID: 206
	[Token(Token = "0x20000CE")]
	internal sealed class UnitySynchronizationContext : SynchronizationContext
	{
		// Token: 0x060005B4 RID: 1460 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B4")]
		[Address(RVA = "0xCAAB40", Offset = "0xCA9F40", VA = "0x10CAAB40")]
		private UnitySynchronizationContext(int mainThreadID)
		{
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B5")]
		[Address(RVA = "0xCAAAD0", Offset = "0xCA9ED0", VA = "0x10CAAAD0")]
		private UnitySynchronizationContext(List<UnitySynchronizationContext.WorkRequest> queue, int mainThreadID)
		{
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B6")]
		[Address(RVA = "0xCAA8E0", Offset = "0xCA9CE0", VA = "0x10CAA8E0", Slot = "4")]
		public override void Send(SendOrPostCallback callback, object state)
		{
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B7")]
		[Address(RVA = "0xCAA7D0", Offset = "0xCA9BD0", VA = "0x10CAA7D0", Slot = "5")]
		public override void Post(SendOrPostCallback callback, object state)
		{
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005B8")]
		[Address(RVA = "0xCAA330", Offset = "0xCA9730", VA = "0x10CAA330", Slot = "6")]
		public override SynchronizationContext CreateCopy()
		{
			return null;
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B9")]
		[Address(RVA = "0xCAA3D0", Offset = "0xCA97D0", VA = "0x10CAA3D0")]
		private void Exec()
		{
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00005460 File Offset: 0x00003660
		[Token(Token = "0x60005BA")]
		[Address(RVA = "0xCAA6B0", Offset = "0xCA9AB0", VA = "0x10CAA6B0")]
		private bool HasPendingTasks()
		{
			return default(bool);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005BB")]
		[Address(RVA = "0xCAA700", Offset = "0xCA9B00", VA = "0x10CAA700")]
		[RequiredByNativeCode]
		private static void InitializeSynchronizationContext()
		{
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005BC")]
		[Address(RVA = "0xCAA660", Offset = "0xCA9A60", VA = "0x10CAA660")]
		[RequiredByNativeCode]
		private static void ExecuteTasks()
		{
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00005478 File Offset: 0x00003678
		[Token(Token = "0x60005BD")]
		[Address(RVA = "0xCAA560", Offset = "0xCA9960", VA = "0x10CAA560")]
		[RequiredByNativeCode]
		private static bool ExecutePendingTasks(long millisecondsTimeout)
		{
			return default(bool);
		}

		// Token: 0x0400038E RID: 910
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400038E")]
		private readonly List<UnitySynchronizationContext.WorkRequest> m_AsyncWorkQueue;

		// Token: 0x0400038F RID: 911
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400038F")]
		private readonly List<UnitySynchronizationContext.WorkRequest> m_CurrentFrameWork;

		// Token: 0x04000390 RID: 912
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000390")]
		private readonly int m_MainThreadID;

		// Token: 0x04000391 RID: 913
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000391")]
		private int m_TrackedCount;

		// Token: 0x020000CF RID: 207
		[Token(Token = "0x20000CF")]
		private struct WorkRequest
		{
			// Token: 0x060005BE RID: 1470 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005BE")]
			[Address(RVA = "0x1ECBE0", Offset = "0x1EBFE0", VA = "0x101ECBE0")]
			public WorkRequest(SendOrPostCallback callback, object state, [Optional] ManualResetEvent waitHandle)
			{
			}

			// Token: 0x060005BF RID: 1471 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005BF")]
			[Address(RVA = "0xCAF850", Offset = "0xCAEC50", VA = "0x10CAF850")]
			public void Invoke()
			{
			}

			// Token: 0x04000392 RID: 914
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000392")]
			private readonly SendOrPostCallback m_DelagateCallback;

			// Token: 0x04000393 RID: 915
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000393")]
			private readonly object m_DelagateState;

			// Token: 0x04000394 RID: 916
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000394")]
			private readonly ManualResetEvent m_WaitHandle;
		}
	}
}
