using System;
using Cpp2IlInjected;

namespace CodeStage.AdvancedFPSCounter.CountersData
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	public abstract class StaticCounterData : BaseCounterData
	{
		// Token: 0x06000089 RID: 137 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000089")]
		[Address(RVA = "0xE9BE40", Offset = "0xE9B240", VA = "0x10E9BE40", Slot = "6")]
		internal override void Activate()
		{
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600008A")]
		[Address(RVA = "0xE8B2B0", Offset = "0xE8A6B0", VA = "0x10E8B2B0")]
		protected StaticCounterData()
		{
		}
	}
}
