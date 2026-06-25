using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000097 RID: 151
	[Token(Token = "0x2000067")]
	public struct TMP_LinkInfo
	{
		// Token: 0x06000583 RID: 1411 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000510")]
		[Address(RVA = "0x344280", Offset = "0x343680", VA = "0x10344280")]
		internal void SetLinkID(char[] text, int startIndex, int length)
		{
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000511")]
		[Address(RVA = "0x3441C0", Offset = "0x3435C0", VA = "0x103441C0")]
		public string GetLinkText()
		{
			return null;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000512")]
		[Address(RVA = "0x344140", Offset = "0x343540", VA = "0x10344140")]
		public string GetLinkID()
		{
			return null;
		}

		// Token: 0x0400053D RID: 1341
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004A8")]
		public TMP_Text textComponent;

		// Token: 0x0400053E RID: 1342
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40004A9")]
		public int hashCode;

		// Token: 0x0400053F RID: 1343
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004AA")]
		public int linkIdFirstCharacterIndex;

		// Token: 0x04000540 RID: 1344
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004AB")]
		public int linkIdLength;

		// Token: 0x04000541 RID: 1345
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004AC")]
		public int linkTextfirstCharacterIndex;

		// Token: 0x04000542 RID: 1346
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40004AD")]
		public int linkTextLength;

		// Token: 0x04000543 RID: 1347
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004AE")]
		internal char[] linkID;
	}
}
