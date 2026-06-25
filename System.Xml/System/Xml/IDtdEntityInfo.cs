using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000042 RID: 66
	[Token(Token = "0x2000042")]
	internal interface IDtdEntityInfo
	{
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001E2 RID: 482
		[Token(Token = "0x17000072")]
		string Name { [Token(Token = "0x60001E2")] [Address(Slot = "0")] get; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001E3 RID: 483
		[Token(Token = "0x17000073")]
		bool IsExternal { [Token(Token = "0x60001E3")] [Address(Slot = "1")] get; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001E4 RID: 484
		[Token(Token = "0x17000074")]
		bool IsDeclaredInExternal { [Token(Token = "0x60001E4")] [Address(Slot = "2")] get; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001E5 RID: 485
		[Token(Token = "0x17000075")]
		bool IsUnparsedEntity { [Token(Token = "0x60001E5")] [Address(Slot = "3")] get; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001E6 RID: 486
		[Token(Token = "0x17000076")]
		bool IsParameterEntity { [Token(Token = "0x60001E6")] [Address(Slot = "4")] get; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001E7 RID: 487
		[Token(Token = "0x17000077")]
		string BaseUriString { [Token(Token = "0x60001E7")] [Address(Slot = "5")] get; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001E8 RID: 488
		[Token(Token = "0x17000078")]
		string DeclaredUriString { [Token(Token = "0x60001E8")] [Address(Slot = "6")] get; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001E9 RID: 489
		[Token(Token = "0x17000079")]
		string SystemId { [Token(Token = "0x60001E9")] [Address(Slot = "7")] get; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001EA RID: 490
		[Token(Token = "0x1700007A")]
		string PublicId { [Token(Token = "0x60001EA")] [Address(Slot = "8")] get; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001EB RID: 491
		[Token(Token = "0x1700007B")]
		string Text { [Token(Token = "0x60001EB")] [Address(Slot = "9")] get; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001EC RID: 492
		[Token(Token = "0x1700007C")]
		int LineNumber { [Token(Token = "0x60001EC")] [Address(Slot = "10")] get; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001ED RID: 493
		[Token(Token = "0x1700007D")]
		int LinePosition { [Token(Token = "0x60001ED")] [Address(Slot = "11")] get; }
	}
}
