using System;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x02000030 RID: 48
	[Token(Token = "0x2000024")]
	public interface ICodeHashGenerator
	{
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000369 RID: 873
		[Token(Token = "0x17000026")]
		HashGeneratorResult LastResult { [Token(Token = "0x600034A")] [Address(Slot = "0")] get; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600036A RID: 874
		[Token(Token = "0x17000027")]
		bool IsBusy { [Token(Token = "0x600034B")] [Address(Slot = "1")] get; }

		// Token: 0x0600036B RID: 875
		[Token(Token = "0x600034C")]
		[Address(Slot = "2")]
		ICodeHashGenerator Generate();
	}
}
