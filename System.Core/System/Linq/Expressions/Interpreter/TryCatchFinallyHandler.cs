using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000186 RID: 390
	[Token(Token = "0x2000186")]
	internal sealed class TryCatchFinallyHandler
	{
		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x00004A10 File Offset: 0x00002C10
		[Token(Token = "0x170001C8")]
		internal bool IsFinallyBlockExist
		{
			[Token(Token = "0x600084B")]
			[Address(RVA = "0xA1E080", Offset = "0xA1D480", VA = "0x10A1E080")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x00004A28 File Offset: 0x00002C28
		[Token(Token = "0x170001C9")]
		internal bool IsCatchBlockExist
		{
			[Token(Token = "0x600084C")]
			[Address(RVA = "0x7458E0", Offset = "0x744CE0", VA = "0x107458E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600084D")]
		[Address(RVA = "0xA1E000", Offset = "0xA1D400", VA = "0x10A1E000")]
		internal TryCatchFinallyHandler(int tryStart, int tryEnd, int gotoEndTargetIndex, ExceptionHandler[] handlers)
		{
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600084E")]
		[Address(RVA = "0xA1E040", Offset = "0xA1D440", VA = "0x10A1E040")]
		internal TryCatchFinallyHandler(int tryStart, int tryEnd, int gotoEndLabelIndex, int finallyStart, int finallyEnd, ExceptionHandler[] handlers)
		{
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x00004A40 File Offset: 0x00002C40
		[Token(Token = "0x600084F")]
		[Address(RVA = "0xA1DEE0", Offset = "0xA1D2E0", VA = "0x10A1DEE0")]
		internal bool HasHandler(InterpretedFrame frame, Exception exception, out ExceptionHandler handler, out object unwrappedException)
		{
			return default(bool);
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00004A58 File Offset: 0x00002C58
		[Token(Token = "0x6000850")]
		[Address(RVA = "0xA1DCE0", Offset = "0xA1D0E0", VA = "0x10A1DCE0")]
		private static bool FilterPasses(InterpretedFrame frame, ref object exception, ExceptionFilter filter)
		{
			return default(bool);
		}

		// Token: 0x04000312 RID: 786
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000312")]
		internal readonly int TryStartIndex;

		// Token: 0x04000313 RID: 787
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000313")]
		internal readonly int TryEndIndex;

		// Token: 0x04000314 RID: 788
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000314")]
		internal readonly int FinallyStartIndex;

		// Token: 0x04000315 RID: 789
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000315")]
		internal readonly int FinallyEndIndex;

		// Token: 0x04000316 RID: 790
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000316")]
		internal readonly int GotoEndTargetIndex;

		// Token: 0x04000317 RID: 791
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000317")]
		private readonly ExceptionHandler[] _handlers;
	}
}
