using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000046 RID: 70
	[Token(Token = "0x2000046")]
	public abstract class EventBase<T> : EventBase where T : EventBase<T>, new()
	{
		// Token: 0x06000161 RID: 353 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000161")]
		[Address(RVA = "0xF9BE10", Offset = "0xF9B210", VA = "0x10F9BE10")]
		protected EventBase()
		{
		}

		// Token: 0x06000162 RID: 354 RVA: 0x000029D0 File Offset: 0x00000BD0
		[Token(Token = "0x6000162")]
		[Address(RVA = "0xF9BBE0", Offset = "0xF9AFE0", VA = "0x10F9BBE0")]
		public static long TypeId()
		{
			return 0L;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000163")]
		[Address(RVA = "0xF9B9E0", Offset = "0xF9ADE0", VA = "0x10F9B9E0", Slot = "12")]
		protected override void Init()
		{
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000164")]
		[Address(RVA = "0xF9B870", Offset = "0xF9AC70", VA = "0x10F9B870")]
		public static T GetPooled()
		{
			return null;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000165")]
		[Address(RVA = "0xF9B760", Offset = "0xF9AB60", VA = "0x10F9B760")]
		internal static T GetPooled(EventBase e)
		{
			return null;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000166")]
		[Address(RVA = "0xF9BA60", Offset = "0xF9AE60", VA = "0x10F9BA60")]
		private static void ReleasePooled(T evt)
		{
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000167")]
		[Address(RVA = "0xF9B680", Offset = "0xF9AA80", VA = "0x10F9B680", Slot = "13")]
		internal override void Acquire()
		{
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000168")]
		[Address(RVA = "0xF9B690", Offset = "0xF9AA90", VA = "0x10F9B690", Slot = "14")]
		public sealed override void Dispose()
		{
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000169 RID: 361 RVA: 0x000029E8 File Offset: 0x00000BE8
		[Token(Token = "0x17000076")]
		public override long eventTypeId
		{
			[Token(Token = "0x6000169")]
			[Address(RVA = "0xF9BE80", Offset = "0xF9B280", VA = "0x10F9BE80", Slot = "5")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600016A")]
		[Address(RVA = "0xF9BCC0", Offset = "0xF9B0C0", VA = "0x10F9BCC0")]
		static EventBase()
		{
		}

		// Token: 0x040000E0 RID: 224
		[Token(Token = "0x40000E0")]
		private static readonly long s_TypeId;

		// Token: 0x040000E1 RID: 225
		[Token(Token = "0x40000E1")]
		private static readonly ObjectPool<T> s_Pool;

		// Token: 0x040000E2 RID: 226
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000E2")]
		private int m_RefCount;
	}
}
