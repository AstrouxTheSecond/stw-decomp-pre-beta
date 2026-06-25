using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000B6 RID: 182
	[Token(Token = "0x20000B6")]
	internal sealed class StackGuard
	{
		// Token: 0x060004C4 RID: 1220 RVA: 0x00003000 File Offset: 0x00001200
		[Token(Token = "0x60004C4")]
		[Address(RVA = "0xFE2B60", Offset = "0xFE1F60", VA = "0x10FE2B60")]
		public bool TryEnterOnCurrentStack()
		{
			return default(bool);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004C5")]
		[Address(RVA = "0x5D1850", Offset = "0x5D0C50", VA = "0x105D1850")]
		public void RunOnEmptyStack<T1, T2>(Action<T1, T2> action, T1 arg1, T2 arg2)
		{
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004C6")]
		[Address(RVA = "0xB82F00", Offset = "0xB82300", VA = "0x10B82F00")]
		private R RunOnEmptyStackCore<R>(Func<object, R> action, object state)
		{
			return null;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004C7")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public StackGuard()
		{
		}

		// Token: 0x0400019E RID: 414
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400019E")]
		private int _executionStackCount;

		// Token: 0x020000B7 RID: 183
		[Token(Token = "0x20000B7")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c__3<T1, T2>
		{
			// Token: 0x060004C8 RID: 1224 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60004C8")]
			[Address(RVA = "0x880D00", Offset = "0x880100", VA = "0x10880D00")]
			static <>c__3()
			{
			}

			// Token: 0x060004C9 RID: 1225 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60004C9")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__3()
			{
			}

			// Token: 0x060004CA RID: 1226 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60004CA")]
			[Address(RVA = "0xAF7CE0", Offset = "0xAF70E0", VA = "0x10AF7CE0")]
			internal object <RunOnEmptyStack>b__3_0(object s)
			{
				return null;
			}

			// Token: 0x0400019F RID: 415
			[Token(Token = "0x400019F")]
			public static readonly StackGuard.<>c__3<T1, T2> <>9;

			// Token: 0x040001A0 RID: 416
			[Token(Token = "0x40001A0")]
			public static Func<object, object> <>9__3_0;
		}
	}
}
