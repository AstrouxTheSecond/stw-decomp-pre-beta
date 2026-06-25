using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000046 RID: 70
	[Token(Token = "0x2000046")]
	internal interface IDtdParserAdapterV1 : IDtdParserAdapterWithValidation, IDtdParserAdapter
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600020B RID: 523
		[Token(Token = "0x1700008B")]
		bool V1CompatibilityMode { [Token(Token = "0x600020B")] [Address(Slot = "0")] get; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600020C RID: 524
		[Token(Token = "0x1700008C")]
		bool Normalization { [Token(Token = "0x600020C")] [Address(Slot = "1")] get; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600020D RID: 525
		[Token(Token = "0x1700008D")]
		bool Namespaces { [Token(Token = "0x600020D")] [Address(Slot = "2")] get; }
	}
}
