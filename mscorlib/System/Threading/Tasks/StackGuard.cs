using System;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x02000363 RID: 867
	[Token(Token = "0x2000363")]
	internal class StackGuard
	{
		// Token: 0x06001DE0 RID: 7648 RVA: 0x00013338 File Offset: 0x00011538
		[Token(Token = "0x6001DE0")]
		[Address(RVA = "0x88C0A0", Offset = "0x88B4A0", VA = "0x1088C0A0")]
		internal bool TryBeginInliningScope()
		{
			return default(bool);
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DE1")]
		[Address(RVA = "0x88C080", Offset = "0x88B480", VA = "0x1088C080")]
		internal void EndInliningScope()
		{
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x00013350 File Offset: 0x00011550
		[Token(Token = "0x6001DE2")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
		private bool CheckForSufficientStack()
		{
			return default(bool);
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001DE3")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public StackGuard()
		{
		}

		// Token: 0x040010DE RID: 4318
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40010DE")]
		private int m_inliningDepth;

		// Token: 0x040010DF RID: 4319
		[Token(Token = "0x40010DF")]
		private const int MAX_UNCHECKED_INLINING_DEPTH = 20;
	}
}
