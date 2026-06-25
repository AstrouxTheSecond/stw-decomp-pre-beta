using System;
using System.Diagnostics.Tracing;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	[EventSource]
	internal class DataCommonEventSource : EventSource
	{
		// Token: 0x0600000E RID: 14 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x968CE0", Offset = "0x9680E0", VA = "0x10968CE0")]
		[Event(1)]
		internal void Trace(string message)
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x5D0850", Offset = "0x5CFC50", VA = "0x105D0850")]
		[NonEvent]
		internal void Trace<T0>(string format, T0 arg0)
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x5CEC20", Offset = "0x5CE020", VA = "0x105CEC20")]
		[NonEvent]
		internal void Trace<T0, T1>(string format, T0 arg0, T1 arg1)
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x5CEE00", Offset = "0x5CE200", VA = "0x105CEE00")]
		[NonEvent]
		internal void Trace<T0, T1, T2>(string format, T0 arg0, T1 arg1, T2 arg2)
		{
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x5CF2D0", Offset = "0x5CE6D0", VA = "0x105CF2D0")]
		[NonEvent]
		internal void Trace<T0, T1, T2, T3>(string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3)
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x5CFA40", Offset = "0x5CEE40", VA = "0x105CFA40")]
		[NonEvent]
		internal void Trace<T0, T1, T2, T3, T4>(string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x5CEF20", Offset = "0x5CE320", VA = "0x105CEF20")]
		[NonEvent]
		internal void Trace<T0, T1, T2, T3, T4, T5, T6>(string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002084 File Offset: 0x00000284
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x968BF0", Offset = "0x967FF0", VA = "0x10968BF0")]
		[Event(2)]
		internal long EnterScope(string message)
		{
			return 0L;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000209C File Offset: 0x0000029C
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x5A0BD0", Offset = "0x59FFD0", VA = "0x105A0BD0")]
		[NonEvent]
		internal long EnterScope<T1>(string format, T1 arg1)
		{
			return 0L;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000020B4 File Offset: 0x000002B4
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x5A0190", Offset = "0x59F590", VA = "0x105A0190")]
		[NonEvent]
		internal long EnterScope<T1, T2>(string format, T1 arg1, T2 arg2)
		{
			return 0L;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000020CC File Offset: 0x000002CC
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x5A0280", Offset = "0x59F680", VA = "0x105A0280")]
		[NonEvent]
		internal long EnterScope<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
			return 0L;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000020E4 File Offset: 0x000002E4
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x5A0490", Offset = "0x59F890", VA = "0x105A0490")]
		[NonEvent]
		internal long EnterScope<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			return 0L;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x968CC0", Offset = "0x9680C0", VA = "0x10968CC0")]
		[Event(3)]
		internal void ExitScope(long scopeId)
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x968DA0", Offset = "0x9681A0", VA = "0x10968DA0")]
		public DataCommonEventSource()
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x968D00", Offset = "0x968100", VA = "0x10968D00")]
		static DataCommonEventSource()
		{
		}

		// Token: 0x04000010 RID: 16
		[Token(Token = "0x4000010")]
		internal static readonly DataCommonEventSource Log;

		// Token: 0x04000011 RID: 17
		[Token(Token = "0x4000011")]
		private static long s_nextScopeId;
	}
}
