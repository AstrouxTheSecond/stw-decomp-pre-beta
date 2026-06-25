using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x020000D4 RID: 212
	[Token(Token = "0x20000D4")]
	public sealed class WaitUntil : CustomYieldInstruction
	{
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x000054C0 File Offset: 0x000036C0
		[Token(Token = "0x17000130")]
		public override bool keepWaiting
		{
			[Token(Token = "0x60005C7")]
			[Address(RVA = "0xCAF800", Offset = "0xCAEC00", VA = "0x10CAF800", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C8")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public WaitUntil(Func<bool> predicate)
		{
		}

		// Token: 0x04000398 RID: 920
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000398")]
		private Func<bool> m_Predicate;
	}
}
