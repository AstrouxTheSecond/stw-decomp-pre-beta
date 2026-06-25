using System;
using System.Collections.Concurrent;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000019 RID: 25
	[Token(Token = "0x2000016")]
	internal static class ReceiveLoop
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600006E")]
		[Address(RVA = "0xFED380", Offset = "0xFEC780", VA = "0x10FED380")]
		public static void Loop(ReceiveLoop.Config config)
		{
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600006F")]
		[Address(RVA = "0xFED890", Offset = "0xFECC90", VA = "0x10FED890")]
		private static void ReadOneMessage(ReceiveLoop.Config config, byte[] buffer)
		{
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x6000070")]
		[Address(RVA = "0xFED720", Offset = "0xFECB20", VA = "0x10FED720")]
		private static ReceiveLoop.Header ReadHeader(ReceiveLoop.Config config, byte[] buffer, bool opCodeContinuation = false)
		{
			return default(ReceiveLoop.Header);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000071")]
		[Address(RVA = "0xFED210", Offset = "0xFEC610", VA = "0x10FED210")]
		private static void HandleArrayMessage(ReceiveLoop.Config config, byte[] buffer, int msgOffset, int payloadLength)
		{
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000072")]
		[Address(RVA = "0xFED0A0", Offset = "0xFEC4A0", VA = "0x10FED0A0")]
		private static ArrayBuffer CopyMessageToBuffer(BufferPool bufferPool, bool expectMask, byte[] buffer, int msgOffset, int payloadLength)
		{
			return null;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000073")]
		[Address(RVA = "0xFED340", Offset = "0xFEC740", VA = "0x10FED340")]
		private static void HandleCloseMessage(ReceiveLoop.Config config, byte[] buffer, int msgOffset, int payloadLength)
		{
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000074")]
		[Address(RVA = "0xFED1C0", Offset = "0xFEC5C0", VA = "0x10FED1C0")]
		private static string GetCloseMessage(byte[] buffer, int msgOffset, int payloadLength)
		{
			return null;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x6000075")]
		[Address(RVA = "0xFED170", Offset = "0xFEC570", VA = "0x10FED170")]
		private static int GetCloseCode(byte[] buffer, int msgOffset)
		{
			return 0;
		}

		// Token: 0x0200001A RID: 26
		[Token(Token = "0x2000027")]
		public struct Config
		{
			// Token: 0x0600007B RID: 123 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000D0")]
			[Address(RVA = "0xFEA9C0", Offset = "0xFE9DC0", VA = "0x10FEA9C0")]
			public Config(Connection conn, int maxMessageSize, bool expectMask, ConcurrentQueue<Message> queue, BufferPool bufferPool)
			{
			}

			// Token: 0x0600007C RID: 124 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000D1")]
			[Address(RVA = "0xFEA920", Offset = "0xFE9D20", VA = "0x10FEA920")]
			public void Deconstruct(out Connection conn, out int maxMessageSize, out bool expectMask, out ConcurrentQueue<Message> queue, out BufferPool bufferPool)
			{
			}

			// Token: 0x0400004F RID: 79
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400008B")]
			public readonly Connection conn;

			// Token: 0x04000050 RID: 80
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400008C")]
			public readonly int maxMessageSize;

			// Token: 0x04000051 RID: 81
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400008D")]
			public readonly bool expectMask;

			// Token: 0x04000052 RID: 82
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400008E")]
			public readonly ConcurrentQueue<Message> queue;

			// Token: 0x04000053 RID: 83
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400008F")]
			public readonly BufferPool bufferPool;
		}

		// Token: 0x0200001B RID: 27
		[Token(Token = "0x2000028")]
		private struct Header
		{
			// Token: 0x04000054 RID: 84
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000090")]
			public int payloadLength;

			// Token: 0x04000055 RID: 85
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000091")]
			public int offset;

			// Token: 0x04000056 RID: 86
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000092")]
			public int opcode;

			// Token: 0x04000057 RID: 87
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000093")]
			public bool finished;
		}
	}
}
