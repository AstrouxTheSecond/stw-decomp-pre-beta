using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000626 RID: 1574
	[Token(Token = "0x2000626")]
	[StructLayout(2, Pack = 1, Size = 16)]
	internal struct EventDescriptor
	{
		// Token: 0x06002D20 RID: 11552 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D20")]
		[Address(RVA = "0x426530", Offset = "0x425930", VA = "0x10426530")]
		public EventDescriptor(int traceloggingId, byte level, byte opcode, long keywords)
		{
		}

		// Token: 0x06002D21 RID: 11553 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D21")]
		[Address(RVA = "0x426560", Offset = "0x425960", VA = "0x10426560")]
		public EventDescriptor(int id, byte version, byte channel, byte level, byte opcode, int task, long keywords)
		{
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06002D22 RID: 11554 RVA: 0x00017868 File Offset: 0x00015A68
		[Token(Token = "0x170006CD")]
		public int EventId
		{
			[Token(Token = "0x6002D22")]
			[Address(RVA = "0x4267B0", Offset = "0x425BB0", VA = "0x104267B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06002D23 RID: 11555 RVA: 0x00017880 File Offset: 0x00015A80
		[Token(Token = "0x170006CE")]
		public byte Version
		{
			[Token(Token = "0x6002D23")]
			[Address(RVA = "0x4267F0", Offset = "0x425BF0", VA = "0x104267F0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06002D24 RID: 11556 RVA: 0x00017898 File Offset: 0x00015A98
		[Token(Token = "0x170006CF")]
		public byte Channel
		{
			[Token(Token = "0x6002D24")]
			[Address(RVA = "0x4267A0", Offset = "0x425BA0", VA = "0x104267A0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06002D25 RID: 11557 RVA: 0x000178B0 File Offset: 0x00015AB0
		[Token(Token = "0x170006D0")]
		public byte Level
		{
			[Token(Token = "0x6002D25")]
			[Address(RVA = "0x4267C0", Offset = "0x425BC0", VA = "0x104267C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06002D26 RID: 11558 RVA: 0x000178C8 File Offset: 0x00015AC8
		[Token(Token = "0x170006D1")]
		public byte Opcode
		{
			[Token(Token = "0x6002D26")]
			[Address(RVA = "0x4267D0", Offset = "0x425BD0", VA = "0x104267D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06002D27 RID: 11559 RVA: 0x000178E0 File Offset: 0x00015AE0
		[Token(Token = "0x170006D2")]
		public int Task
		{
			[Token(Token = "0x6002D27")]
			[Address(RVA = "0x4267E0", Offset = "0x425BE0", VA = "0x104267E0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06002D28 RID: 11560 RVA: 0x000178F8 File Offset: 0x00015AF8
		[Token(Token = "0x170006D3")]
		public long Keywords
		{
			[Token(Token = "0x6002D28")]
			[Address(RVA = "0x35D5F0", Offset = "0x35C9F0", VA = "0x1035D5F0")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x00017910 File Offset: 0x00015B10
		[Token(Token = "0x6002D29")]
		[Address(RVA = "0x426410", Offset = "0x425810", VA = "0x10426410", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06002D2A RID: 11562 RVA: 0x00017928 File Offset: 0x00015B28
		[Token(Token = "0x6002D2A")]
		[Address(RVA = "0x426500", Offset = "0x425900", VA = "0x10426500", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06002D2B RID: 11563 RVA: 0x00017940 File Offset: 0x00015B40
		[Token(Token = "0x6002D2B")]
		[Address(RVA = "0x4263B0", Offset = "0x4257B0", VA = "0x104263B0")]
		public bool Equals(EventDescriptor other)
		{
			return default(bool);
		}

		// Token: 0x0400192E RID: 6446
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400192E")]
		private int m_traceloggingId;

		// Token: 0x0400192F RID: 6447
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400192F")]
		private ushort m_id;

		// Token: 0x04001930 RID: 6448
		[Cpp2IlInjected.FieldOffset(Offset = "0x2")]
		[Token(Token = "0x4001930")]
		private byte m_version;

		// Token: 0x04001931 RID: 6449
		[Cpp2IlInjected.FieldOffset(Offset = "0x3")]
		[Token(Token = "0x4001931")]
		private byte m_channel;

		// Token: 0x04001932 RID: 6450
		[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4001932")]
		private byte m_level;

		// Token: 0x04001933 RID: 6451
		[Cpp2IlInjected.FieldOffset(Offset = "0x5")]
		[Token(Token = "0x4001933")]
		private byte m_opcode;

		// Token: 0x04001934 RID: 6452
		[Cpp2IlInjected.FieldOffset(Offset = "0x6")]
		[Token(Token = "0x4001934")]
		private ushort m_task;

		// Token: 0x04001935 RID: 6453
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001935")]
		private long m_keywords;
	}
}
