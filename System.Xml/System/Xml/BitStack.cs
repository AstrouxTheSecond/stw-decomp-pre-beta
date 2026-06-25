using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000030 RID: 48
	[Token(Token = "0x2000030")]
	internal class BitStack
	{
		// Token: 0x0600016E RID: 366 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600016E")]
		[Address(RVA = "0x64A030", Offset = "0x649430", VA = "0x1064A030")]
		public BitStack()
		{
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600016F")]
		[Address(RVA = "0x649EB0", Offset = "0x6492B0", VA = "0x10649EB0")]
		public void PushBit(bool bit)
		{
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00002E50 File Offset: 0x00001050
		[Token(Token = "0x6000170")]
		[Address(RVA = "0x649E20", Offset = "0x649220", VA = "0x10649E20")]
		public bool PopBit()
		{
			return default(bool);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00002E68 File Offset: 0x00001068
		[Token(Token = "0x6000171")]
		[Address(RVA = "0x649E10", Offset = "0x649210", VA = "0x10649E10")]
		public bool PeekBit()
		{
			return default(bool);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000172")]
		[Address(RVA = "0x649F80", Offset = "0x649380", VA = "0x10649F80")]
		private void PushCurr()
		{
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000173")]
		[Address(RVA = "0x649E70", Offset = "0x649270", VA = "0x10649E70")]
		private void PopCurr()
		{
		}

		// Token: 0x0400017B RID: 379
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400017B")]
		private uint[] bitStack;

		// Token: 0x0400017C RID: 380
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400017C")]
		private int stackPos;

		// Token: 0x0400017D RID: 381
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400017D")]
		private uint curr;
	}
}
