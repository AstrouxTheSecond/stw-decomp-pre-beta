using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000045 RID: 69
	[Token(Token = "0x2000045")]
	internal interface IDtdParserAdapterWithValidation : IDtdParserAdapter
	{
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000209 RID: 521
		[Token(Token = "0x17000089")]
		bool DtdValidation { [Token(Token = "0x6000209")] [Address(Slot = "0")] get; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600020A RID: 522
		[Token(Token = "0x1700008A")]
		IValidationEventHandling ValidationEventHandling { [Token(Token = "0x600020A")] [Address(Slot = "1")] get; }
	}
}
