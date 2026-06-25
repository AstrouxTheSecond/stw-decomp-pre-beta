using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Telepathy
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x2000009")]
	public class MagnificentSendPipe
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x1044F80", Offset = "0x1044380", VA = "0x11044F80")]
		public MagnificentSendPipe(int MaxMessageSize)
		{
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000020 RID: 32 RVA: 0x0000215C File Offset: 0x0000035C
		[Token(Token = "0x17000007")]
		public int Count
		{
			[Token(Token = "0x6000019")]
			[Address(RVA = "0x1045040", Offset = "0x1044440", VA = "0x11045040")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002174 File Offset: 0x00000374
		[Token(Token = "0x17000008")]
		public int PoolCount
		{
			[Token(Token = "0x600001A")]
			[Address(RVA = "0x1045120", Offset = "0x1044520", VA = "0x11045120")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x1044E30", Offset = "0x1044230", VA = "0x11044E30")]
		public void Enqueue(ArraySegment<byte> message)
		{
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000218C File Offset: 0x0000038C
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x1044AE0", Offset = "0x1043EE0", VA = "0x11044AE0")]
		public bool DequeueAndSerializeAll(ref byte[] payload, out int packetSize)
		{
			return default(bool);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x10449C0", Offset = "0x1043DC0", VA = "0x110449C0")]
		public void Clear()
		{
		}

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400001B")]
		private readonly Queue<ArraySegment<byte>> queue;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400001C")]
		private Pool<byte[]> pool;

		// Token: 0x0200000E RID: 14
		[Token(Token = "0x2000013")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			// Token: 0x06000025 RID: 37 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600003D")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass2_0()
			{
			}

			// Token: 0x06000026 RID: 38 RVA: 0x00002156 File Offset: 0x00000356
			[Token(Token = "0x600003E")]
			[Address(RVA = "0x1047380", Offset = "0x1046780", VA = "0x11047380")]
			internal byte[] <.ctor>b__0()
			{
				return null;
			}

			// Token: 0x04000025 RID: 37
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000031")]
			public int MaxMessageSize;
		}
	}
}
