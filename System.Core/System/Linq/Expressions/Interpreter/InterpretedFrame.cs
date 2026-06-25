using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200015C RID: 348
	[Token(Token = "0x200015C")]
	internal sealed class InterpretedFrame
	{
		// Token: 0x060007BC RID: 1980 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007BC")]
		[Address(RVA = "0x6D6130", Offset = "0x6D5530", VA = "0x106D6130")]
		internal InterpretedFrame(Interpreter interpreter, IStrongBox[] closure)
		{
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007BD")]
		[Address(RVA = "0x6D5390", Offset = "0x6D4790", VA = "0x106D5390")]
		public DebugInfo GetDebugInfo(int instructionIndex)
		{
			return null;
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B3")]
		public string Name
		{
			[Token(Token = "0x60007BE")]
			[Address(RVA = "0x6D6210", Offset = "0x6D5610", VA = "0x106D6210")]
			get
			{
				return null;
			}
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007BF")]
		[Address(RVA = "0x6D59B0", Offset = "0x6D4DB0", VA = "0x106D59B0")]
		public void Push(object value)
		{
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007C0")]
		[Address(RVA = "0x6D5BC0", Offset = "0x6D4FC0", VA = "0x106D5BC0")]
		public void Push(bool value)
		{
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007C1")]
		[Address(RVA = "0x6D5A10", Offset = "0x6D4E10", VA = "0x106D5A10")]
		public void Push(int value)
		{
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007C2")]
		[Address(RVA = "0x6D5910", Offset = "0x6D4D10", VA = "0x106D5910")]
		public void Push(byte value)
		{
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007C3")]
		[Address(RVA = "0x6D5A80", Offset = "0x6D4E80", VA = "0x106D5A80")]
		public void Push(sbyte value)
		{
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007C4")]
		[Address(RVA = "0x6D5870", Offset = "0x6D4C70", VA = "0x106D5870")]
		public void Push(short value)
		{
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007C5")]
		[Address(RVA = "0x6D5B20", Offset = "0x6D4F20", VA = "0x106D5B20")]
		public void Push(ushort value)
		{
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007C6")]
		[Address(RVA = "0x6D5720", Offset = "0x6D4B20", VA = "0x106D5720")]
		public object Pop()
		{
			return null;
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007C7")]
		[Address(RVA = "0x6D5EC0", Offset = "0x6D52C0", VA = "0x106D5EC0")]
		internal void SetStackDepth(int depth)
		{
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007C8")]
		[Address(RVA = "0x6D5650", Offset = "0x6D4A50", VA = "0x106D5650")]
		public object Peek()
		{
			return null;
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007C9")]
		[Address(RVA = "0x6D52C0", Offset = "0x6D46C0", VA = "0x106D52C0")]
		public void Dup()
		{
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B4")]
		public InterpretedFrame Parent
		{
			[Token(Token = "0x60007CA")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007CB")]
		[Address(RVA = "0x6D5400", Offset = "0x6D4800", VA = "0x106D5400")]
		public IEnumerable<InterpretedFrameInfo> GetStackTraceDebugInfo()
		{
			return null;
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007CC")]
		[Address(RVA = "0x6D5CA0", Offset = "0x6D50A0", VA = "0x106D5CA0")]
		internal void SaveTraceToException(Exception exception)
		{
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007CD")]
		[Address(RVA = "0x6D5340", Offset = "0x6D4740", VA = "0x106D5340")]
		internal InterpretedFrame Enter()
		{
			return null;
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007CE")]
		[Address(RVA = "0x6D5610", Offset = "0x6D4A10", VA = "0x106D5610")]
		internal void Leave(InterpretedFrame prevFrame)
		{
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00004530 File Offset: 0x00002730
		[Token(Token = "0x60007CF")]
		[Address(RVA = "0x6D5600", Offset = "0x6D4A00", VA = "0x106D5600")]
		internal bool IsJumpHappened()
		{
			return default(bool);
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007D0")]
		[Address(RVA = "0x6D5C90", Offset = "0x6D5090", VA = "0x106D5C90")]
		public void RemoveContinuation()
		{
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007D1")]
		[Address(RVA = "0x6D5760", Offset = "0x6D4B60", VA = "0x106D5760")]
		public void PushContinuation(int continuation)
		{
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00004548 File Offset: 0x00002748
		[Token(Token = "0x60007D2")]
		[Address(RVA = "0x6D5EE0", Offset = "0x6D52E0", VA = "0x106D5EE0")]
		public int YieldToCurrentContinuation()
		{
			return 0;
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00004560 File Offset: 0x00002760
		[Token(Token = "0x60007D3")]
		[Address(RVA = "0x6D5F70", Offset = "0x6D5370", VA = "0x106D5F70")]
		public int YieldToPendingContinuation()
		{
			return 0;
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007D4")]
		[Address(RVA = "0x6D57A0", Offset = "0x6D4BA0", VA = "0x106D57A0")]
		internal void PushPendingContinuation()
		{
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007D5")]
		[Address(RVA = "0x6D5680", Offset = "0x6D4A80", VA = "0x106D5680")]
		internal void PopPendingContinuation()
		{
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x00004578 File Offset: 0x00002778
		[Token(Token = "0x60007D6")]
		[Address(RVA = "0x6D5460", Offset = "0x6D4860", VA = "0x106D5460")]
		public int Goto(int labelIndex, object value, bool gotoExceptionHandler)
		{
			return 0;
		}

		// Token: 0x040002A8 RID: 680
		[Token(Token = "0x40002A8")]
		[ThreadStatic]
		private static InterpretedFrame s_currentFrame;

		// Token: 0x040002A9 RID: 681
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002A9")]
		internal readonly Interpreter Interpreter;

		// Token: 0x040002AA RID: 682
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002AA")]
		internal InterpretedFrame _parent;

		// Token: 0x040002AB RID: 683
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002AB")]
		private readonly int[] _continuations;

		// Token: 0x040002AC RID: 684
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40002AC")]
		private int _continuationIndex;

		// Token: 0x040002AD RID: 685
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002AD")]
		private int _pendingContinuation;

		// Token: 0x040002AE RID: 686
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002AE")]
		private object _pendingValue;

		// Token: 0x040002AF RID: 687
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002AF")]
		public readonly object[] Data;

		// Token: 0x040002B0 RID: 688
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002B0")]
		public readonly IStrongBox[] Closure;

		// Token: 0x040002B1 RID: 689
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002B1")]
		public int StackIndex;

		// Token: 0x040002B2 RID: 690
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40002B2")]
		public int InstructionIndex;

		// Token: 0x0200015D RID: 349
		[Token(Token = "0x200015D")]
		[CompilerGenerated]
		private sealed class <GetStackTraceDebugInfo>d__29 : IEnumerable<InterpretedFrameInfo>, IEnumerable, IEnumerator<InterpretedFrameInfo>, IDisposable, IEnumerator
		{
			// Token: 0x060007D7 RID: 2007 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60007D7")]
			[Address(RVA = "0x6E95D0", Offset = "0x6E89D0", VA = "0x106E95D0")]
			[DebuggerHidden]
			public <GetStackTraceDebugInfo>d__29(int <>1__state)
			{
			}

			// Token: 0x060007D8 RID: 2008 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60007D8")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060007D9 RID: 2009 RVA: 0x00004590 File Offset: 0x00002790
			[Token(Token = "0x60007D9")]
			[Address(RVA = "0x6E93E0", Offset = "0x6E87E0", VA = "0x106E93E0", Slot = "8")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170001B5 RID: 437
			// (get) Token: 0x060007DA RID: 2010 RVA: 0x000045A8 File Offset: 0x000027A8
			[Token(Token = "0x170001B5")]
			InterpretedFrameInfo IEnumerator<InterpretedFrameInfo>.Current
			{
				[Token(Token = "0x60007DA")]
				[Address(RVA = "0x436C30", Offset = "0x436030", VA = "0x10436C30", Slot = "6")]
				[DebuggerHidden]
				get
				{
					return default(InterpretedFrameInfo);
				}
			}

			// Token: 0x060007DB RID: 2011 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60007DB")]
			[Address(RVA = "0x6E9530", Offset = "0x6E8930", VA = "0x106E9530", Slot = "10")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x170001B6 RID: 438
			// (get) Token: 0x060007DC RID: 2012 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001B6")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60007DC")]
				[Address(RVA = "0x6E9580", Offset = "0x6E8980", VA = "0x106E9580", Slot = "9")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x060007DD RID: 2013 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60007DD")]
			[Address(RVA = "0x6E94B0", Offset = "0x6E88B0", VA = "0x106E94B0", Slot = "4")]
			[DebuggerHidden]
			IEnumerator<InterpretedFrameInfo> IEnumerable<InterpretedFrameInfo>.GetEnumerator()
			{
				return null;
			}

			// Token: 0x060007DE RID: 2014 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60007DE")]
			[Address(RVA = "0x6E94B0", Offset = "0x6E88B0", VA = "0x106E94B0", Slot = "5")]
			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x040002B3 RID: 691
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40002B3")]
			private int <>1__state;

			// Token: 0x040002B4 RID: 692
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40002B4")]
			private InterpretedFrameInfo <>2__current;

			// Token: 0x040002B5 RID: 693
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40002B5")]
			private int <>l__initialThreadId;

			// Token: 0x040002B6 RID: 694
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40002B6")]
			public InterpretedFrame <>4__this;

			// Token: 0x040002B7 RID: 695
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40002B7")]
			private InterpretedFrame <frame>5__1;
		}
	}
}
