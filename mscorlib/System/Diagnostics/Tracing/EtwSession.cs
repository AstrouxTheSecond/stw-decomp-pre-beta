using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200063B RID: 1595
	[Token(Token = "0x200063B")]
	internal class EtwSession
	{
		// Token: 0x06002D93 RID: 11667 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002D93")]
		[Address(RVA = "0x425D20", Offset = "0x425120", VA = "0x10425D20")]
		public static EtwSession GetEtwSession(int etwSessionId, bool bCreateIfNeeded = false)
		{
			return null;
		}

		// Token: 0x06002D94 RID: 11668 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D94")]
		[Address(RVA = "0x426020", Offset = "0x425420", VA = "0x10426020")]
		public static void RemoveEtwSession(EtwSession etwSession)
		{
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D95")]
		[Address(RVA = "0x426140", Offset = "0x425540", VA = "0x10426140")]
		private static void TrimGlobalList()
		{
		}

		// Token: 0x06002D96 RID: 11670 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D96")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		private EtwSession(int etwSessionId)
		{
		}

		// Token: 0x06002D97 RID: 11671 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002D97")]
		[Address(RVA = "0x426260", Offset = "0x425660", VA = "0x10426260")]
		static EtwSession()
		{
		}

		// Token: 0x0400199A RID: 6554
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400199A")]
		public readonly int m_etwSessionId;

		// Token: 0x0400199B RID: 6555
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400199B")]
		public ActivityFilter m_activityFilter;

		// Token: 0x0400199C RID: 6556
		[Token(Token = "0x400199C")]
		private static List<WeakReference<EtwSession>> s_etwSessions;

		// Token: 0x0200063C RID: 1596
		[Token(Token = "0x200063C")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			// Token: 0x06002D98 RID: 11672 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D98")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass1_0()
			{
			}

			// Token: 0x06002D99 RID: 11673 RVA: 0x00017C10 File Offset: 0x00015E10
			[Token(Token = "0x6002D99")]
			[Address(RVA = "0x437080", Offset = "0x436480", VA = "0x10437080")]
			internal bool <RemoveEtwSession>b__0(WeakReference<EtwSession> wrEtwSession)
			{
				return default(bool);
			}

			// Token: 0x0400199D RID: 6557
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400199D")]
			public EtwSession etwSession;
		}

		// Token: 0x0200063D RID: 1597
		[Token(Token = "0x200063D")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06002D9A RID: 11674 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6002D9A")]
			[Address(RVA = "0x4371A0", Offset = "0x4365A0", VA = "0x104371A0")]
			static <>c()
			{
			}

			// Token: 0x06002D9B RID: 11675 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D9B")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06002D9C RID: 11676 RVA: 0x00017C28 File Offset: 0x00015E28
			[Token(Token = "0x6002D9C")]
			[Address(RVA = "0x436F40", Offset = "0x436340", VA = "0x10436F40")]
			internal bool <TrimGlobalList>b__2_0(WeakReference<EtwSession> wrEtwSession)
			{
				return default(bool);
			}

			// Token: 0x0400199E RID: 6558
			[Token(Token = "0x400199E")]
			public static readonly EtwSession.<>c <>9;

			// Token: 0x0400199F RID: 6559
			[Token(Token = "0x400199F")]
			public static Predicate<WeakReference<EtwSession>> <>9__2_0;
		}
	}
}
