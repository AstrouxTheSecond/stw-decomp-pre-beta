using System;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020004E7 RID: 1255
	[Token(Token = "0x20004E7")]
	internal static class AsyncTaskCache
	{
		// Token: 0x06002666 RID: 9830 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002666")]
		[Address(RVA = "0x68CDD0", Offset = "0x68C1D0", VA = "0x1068CDD0")]
		private static Task<int>[] CreateInt32Tasks()
		{
			return null;
		}

		// Token: 0x06002667 RID: 9831 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002667")]
		[Address(RVA = "0x59FB20", Offset = "0x59EF20", VA = "0x1059FB20")]
		internal static Task<TResult> CreateCacheableTask<TResult>(TResult result)
		{
			return null;
		}

		// Token: 0x06002668 RID: 9832 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002668")]
		[Address(RVA = "0x68CE90", Offset = "0x68C290", VA = "0x1068CE90")]
		static AsyncTaskCache()
		{
		}

		// Token: 0x04001663 RID: 5731
		[Token(Token = "0x4001663")]
		internal static readonly Task<bool> TrueTask;

		// Token: 0x04001664 RID: 5732
		[Token(Token = "0x4001664")]
		internal static readonly Task<bool> FalseTask;

		// Token: 0x04001665 RID: 5733
		[Token(Token = "0x4001665")]
		internal static readonly Task<int>[] Int32Tasks;
	}
}
