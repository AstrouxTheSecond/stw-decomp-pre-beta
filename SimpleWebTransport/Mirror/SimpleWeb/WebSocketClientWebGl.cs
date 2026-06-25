using System;
using System.Collections.Generic;
using AOT;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x2000009")]
	public class WebSocketClientWebGl : SimpleWebClient
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000023")]
		[Address(RVA = "0xFF2F80", Offset = "0xFF2380", VA = "0x10FF2F80")]
		internal WebSocketClientWebGl(int maxMessageSize, int maxMessagesPerTick)
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x6000024")]
		[Address(RVA = "0xFF2960", Offset = "0xFF1D60", VA = "0x10FF2960")]
		public bool CheckJsConnected()
		{
			return default(bool);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000025")]
		[Address(RVA = "0xFF2A90", Offset = "0xFF1E90", VA = "0x10FF2A90", Slot = "4")]
		public override void Connect(Uri serverAddress)
		{
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000026")]
		[Address(RVA = "0xFF2B70", Offset = "0xFF1F70", VA = "0x10FF2B70", Slot = "5")]
		public override void Disconnect()
		{
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000027")]
		[Address(RVA = "0xFF2E20", Offset = "0xFF2220", VA = "0x10FF2E20", Slot = "6")]
		public override void Send(ArraySegment<byte> segment)
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000028")]
		[Address(RVA = "0xFF3300", Offset = "0xFF2700", VA = "0x10FF3300")]
		private void onOpen()
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000029")]
		[Address(RVA = "0xFF2FE0", Offset = "0xFF23E0", VA = "0x10FF2FE0")]
		private void onClose()
		{
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600002A")]
		[Address(RVA = "0xFF3130", Offset = "0xFF2530", VA = "0x10FF3130")]
		private void onMessage(IntPtr bufferPtr, int count)
		{
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600002B")]
		[Address(RVA = "0xFF3090", Offset = "0xFF2490", VA = "0x10FF3090")]
		private void onErr()
		{
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600002C")]
		[Address(RVA = "0xFF2D10", Offset = "0xFF2110", VA = "0x10FF2D10")]
		[MonoPInvokeCallback(typeof(Action<int>))]
		private static void OpenCallback(int index)
		{
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600002D")]
		[Address(RVA = "0xFF2980", Offset = "0xFF1D80", VA = "0x10FF2980")]
		[MonoPInvokeCallback(typeof(Action<int>))]
		private static void CloseCallBack(int index)
		{
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600002E")]
		[Address(RVA = "0xFF2C90", Offset = "0xFF2090", VA = "0x10FF2C90")]
		[MonoPInvokeCallback(typeof(Action<int, IntPtr, int>))]
		private static void MessageCallback(int index, IntPtr bufferPtr, int count)
		{
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600002F")]
		[Address(RVA = "0xFF2B90", Offset = "0xFF1F90", VA = "0x10FF2B90")]
		[MonoPInvokeCallback(typeof(Action<int>))]
		private static void ErrorCallback(int index)
		{
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000030")]
		[Address(RVA = "0xFF2F30", Offset = "0xFF2330", VA = "0x10FF2F30")]
		static WebSocketClientWebGl()
		{
		}

		// Token: 0x04000015 RID: 21
		[Token(Token = "0x4000013")]
		private static readonly Dictionary<int, WebSocketClientWebGl> instances;

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000014")]
		private int index;

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000015")]
		private Queue<byte[]> ConnectingSendQueue;
	}
}
