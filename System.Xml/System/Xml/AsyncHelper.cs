using System;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200001E RID: 30
	[Token(Token = "0x200001E")]
	internal static class AsyncHelper
	{
		// Token: 0x0600009C RID: 156 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600009C")]
		[Address(RVA = "0x645AD0", Offset = "0x644ED0", VA = "0x10645AD0")]
		static AsyncHelper()
		{
		}

		// Token: 0x040000B4 RID: 180
		[Token(Token = "0x40000B4")]
		public static readonly Task DoneTask;

		// Token: 0x040000B5 RID: 181
		[Token(Token = "0x40000B5")]
		public static readonly Task<bool> DoneTaskTrue;

		// Token: 0x040000B6 RID: 182
		[Token(Token = "0x40000B6")]
		public static readonly Task<bool> DoneTaskFalse;

		// Token: 0x040000B7 RID: 183
		[Token(Token = "0x40000B7")]
		public static readonly Task<int> DoneTaskZero;
	}
}
