using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000044 RID: 68
	[Token(Token = "0x2000044")]
	internal interface IDtdParserAdapter
	{
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001F0 RID: 496
		[Token(Token = "0x1700007E")]
		XmlNameTable NameTable { [Token(Token = "0x60001F0")] [Address(Slot = "0")] get; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001F1 RID: 497
		[Token(Token = "0x1700007F")]
		IXmlNamespaceResolver NamespaceResolver { [Token(Token = "0x60001F1")] [Address(Slot = "1")] get; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001F2 RID: 498
		[Token(Token = "0x17000080")]
		Uri BaseUri { [Token(Token = "0x60001F2")] [Address(Slot = "2")] get; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001F3 RID: 499
		[Token(Token = "0x17000081")]
		char[] ParsingBuffer { [Token(Token = "0x60001F3")] [Address(Slot = "3")] get; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001F4 RID: 500
		[Token(Token = "0x17000082")]
		int ParsingBufferLength { [Token(Token = "0x60001F4")] [Address(Slot = "4")] get; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001F5 RID: 501
		// (set) Token: 0x060001F6 RID: 502
		[Token(Token = "0x17000083")]
		int CurrentPosition { [Token(Token = "0x60001F5")] [Address(Slot = "5")] get; [Token(Token = "0x60001F6")] [Address(Slot = "6")] set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001F7 RID: 503
		[Token(Token = "0x17000084")]
		int LineNo { [Token(Token = "0x60001F7")] [Address(Slot = "7")] get; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001F8 RID: 504
		[Token(Token = "0x17000085")]
		int LineStartPosition { [Token(Token = "0x60001F8")] [Address(Slot = "8")] get; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001F9 RID: 505
		[Token(Token = "0x17000086")]
		bool IsEof { [Token(Token = "0x60001F9")] [Address(Slot = "9")] get; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001FA RID: 506
		[Token(Token = "0x17000087")]
		int EntityStackLength { [Token(Token = "0x60001FA")] [Address(Slot = "10")] get; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001FB RID: 507
		[Token(Token = "0x17000088")]
		bool IsEntityEolNormalized { [Token(Token = "0x60001FB")] [Address(Slot = "11")] get; }

		// Token: 0x060001FC RID: 508
		[Token(Token = "0x60001FC")]
		[Address(Slot = "12")]
		int ReadData();

		// Token: 0x060001FD RID: 509
		[Token(Token = "0x60001FD")]
		[Address(Slot = "13")]
		void OnNewLine(int pos);

		// Token: 0x060001FE RID: 510
		[Token(Token = "0x60001FE")]
		[Address(Slot = "14")]
		int ParseNumericCharRef(StringBuilder internalSubsetBuilder);

		// Token: 0x060001FF RID: 511
		[Token(Token = "0x60001FF")]
		[Address(Slot = "15")]
		int ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder);

		// Token: 0x06000200 RID: 512
		[Token(Token = "0x6000200")]
		[Address(Slot = "16")]
		void ParsePI(StringBuilder sb);

		// Token: 0x06000201 RID: 513
		[Token(Token = "0x6000201")]
		[Address(Slot = "17")]
		void ParseComment(StringBuilder sb);

		// Token: 0x06000202 RID: 514
		[Token(Token = "0x6000202")]
		[Address(Slot = "18")]
		bool PushEntity(IDtdEntityInfo entity, out int entityId);

		// Token: 0x06000203 RID: 515
		[Token(Token = "0x6000203")]
		[Address(Slot = "19")]
		bool PopEntity(out IDtdEntityInfo oldEntity, out int newEntityId);

		// Token: 0x06000204 RID: 516
		[Token(Token = "0x6000204")]
		[Address(Slot = "20")]
		bool PushExternalSubset(string systemId, string publicId);

		// Token: 0x06000205 RID: 517
		[Token(Token = "0x6000205")]
		[Address(Slot = "21")]
		void PushInternalDtd(string baseUri, string internalDtd);

		// Token: 0x06000206 RID: 518
		[Token(Token = "0x6000206")]
		[Address(Slot = "22")]
		void OnSystemId(string systemId, LineInfo keywordLineInfo, LineInfo systemLiteralLineInfo);

		// Token: 0x06000207 RID: 519
		[Token(Token = "0x6000207")]
		[Address(Slot = "23")]
		void OnPublicId(string publicId, LineInfo keywordLineInfo, LineInfo publicLiteralLineInfo);

		// Token: 0x06000208 RID: 520
		[Token(Token = "0x6000208")]
		[Address(Slot = "24")]
		void Throw(Exception e);
	}
}
