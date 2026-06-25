using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	// Token: 0x02000203 RID: 515
	[Token(Token = "0x2000203")]
	[StructLayout(0)]
	internal sealed class SocketAsyncResult : IOAsyncResult
	{
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x00006930 File Offset: 0x00004B30
		[Token(Token = "0x17000277")]
		public IntPtr Handle
		{
			[Token(Token = "0x6000C83")]
			[Address(RVA = "0x746BF0", Offset = "0x745FF0", VA = "0x10746BF0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C84")]
		[Address(RVA = "0x746B60", Offset = "0x745F60", VA = "0x10746B60")]
		public SocketAsyncResult(Socket socket, AsyncCallback callback, object state, SocketOperation operation)
		{
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x00006948 File Offset: 0x00004B48
		[Token(Token = "0x17000278")]
		public SocketError ErrorCode
		{
			[Token(Token = "0x6000C85")]
			[Address(RVA = "0x746B90", Offset = "0x745F90", VA = "0x10746B90")]
			get
			{
				return SocketError.Success;
			}
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C86")]
		[Address(RVA = "0x746850", Offset = "0x745C50", VA = "0x10746850")]
		public void CheckIfThrowDelayedException()
		{
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C87")]
		[Address(RVA = "0x746900", Offset = "0x745D00", VA = "0x10746900", Slot = "8")]
		internal override void CompleteDisposed()
		{
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C88")]
		[Address(RVA = "0x746990", Offset = "0x745D90", VA = "0x10746990")]
		public void Complete()
		{
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C89")]
		[Address(RVA = "0x746970", Offset = "0x745D70", VA = "0x10746970")]
		public void Complete(bool synch)
		{
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C8A")]
		[Address(RVA = "0x746B40", Offset = "0x745F40", VA = "0x10746B40")]
		public void Complete(int total)
		{
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C8B")]
		[Address(RVA = "0x746910", Offset = "0x745D10", VA = "0x10746910")]
		public void Complete(Exception e, bool synch)
		{
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C8C")]
		[Address(RVA = "0x746930", Offset = "0x745D30", VA = "0x10746930")]
		public void Complete(Exception e)
		{
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C8D")]
		[Address(RVA = "0x746950", Offset = "0x745D50", VA = "0x10746950")]
		public void Complete(Socket s)
		{
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C8E")]
		[Address(RVA = "0x746B20", Offset = "0x745F20", VA = "0x10746B20")]
		public void Complete(Socket s, int total)
		{
		}

		// Token: 0x04000929 RID: 2345
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000929")]
		public Socket socket;

		// Token: 0x0400092A RID: 2346
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400092A")]
		public SocketOperation operation;

		// Token: 0x0400092B RID: 2347
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400092B")]
		private Exception DelayedException;

		// Token: 0x0400092C RID: 2348
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400092C")]
		public EndPoint EndPoint;

		// Token: 0x0400092D RID: 2349
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400092D")]
		public byte[] Buffer;

		// Token: 0x0400092E RID: 2350
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400092E")]
		public int Offset;

		// Token: 0x0400092F RID: 2351
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400092F")]
		public int Size;

		// Token: 0x04000930 RID: 2352
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000930")]
		public SocketFlags SockFlags;

		// Token: 0x04000931 RID: 2353
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000931")]
		public Socket AcceptSocket;

		// Token: 0x04000932 RID: 2354
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000932")]
		public IPAddress[] Addresses;

		// Token: 0x04000933 RID: 2355
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000933")]
		public int Port;

		// Token: 0x04000934 RID: 2356
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000934")]
		public IList<ArraySegment<byte>> Buffers;

		// Token: 0x04000935 RID: 2357
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000935")]
		public bool ReuseSocket;

		// Token: 0x04000936 RID: 2358
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000936")]
		public int CurrentAddress;

		// Token: 0x04000937 RID: 2359
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000937")]
		public Socket AcceptedSocket;

		// Token: 0x04000938 RID: 2360
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000938")]
		public int Total;

		// Token: 0x04000939 RID: 2361
		[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000939")]
		internal int error;

		// Token: 0x0400093A RID: 2362
		[Cpp2IlInjected.FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400093A")]
		public int EndCalled;

		// Token: 0x02000204 RID: 516
		[Token(Token = "0x2000204")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000C8F RID: 3215 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000C8F")]
			[Address(RVA = "0x752240", Offset = "0x751640", VA = "0x10752240")]
			static <>c()
			{
			}

			// Token: 0x06000C90 RID: 3216 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C90")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000C91 RID: 3217 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C91")]
			[Address(RVA = "0x74FF00", Offset = "0x74F300", VA = "0x1074FF00")]
			internal void <Complete>b__27_0(object state)
			{
			}

			// Token: 0x0400093B RID: 2363
			[Token(Token = "0x400093B")]
			public static readonly SocketAsyncResult.<>c <>9;

			// Token: 0x0400093C RID: 2364
			[Token(Token = "0x400093C")]
			public static WaitCallback <>9__27_0;
		}
	}
}
