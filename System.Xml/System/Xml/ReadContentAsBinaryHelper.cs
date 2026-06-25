using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200004E RID: 78
	[Token(Token = "0x200004E")]
	internal class ReadContentAsBinaryHelper
	{
		// Token: 0x06000238 RID: 568 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000238")]
		[Address(RVA = "0x3D26F0", Offset = "0x3D1AF0", VA = "0x103D26F0")]
		internal void Finish()
		{
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000239")]
		[Address(RVA = "0x3D29F0", Offset = "0x3D1DF0", VA = "0x103D29F0")]
		internal void Reset()
		{
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00003018 File Offset: 0x00001218
		[Token(Token = "0x600023A")]
		[Address(RVA = "0x3D2900", Offset = "0x3D1D00", VA = "0x103D2900")]
		private bool MoveToNextContentNode(bool moveIfOnContentNode)
		{
			return default(bool);
		}

		// Token: 0x040001CA RID: 458
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001CA")]
		private XmlReader reader;

		// Token: 0x040001CB RID: 459
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001CB")]
		private ReadContentAsBinaryHelper.State state;

		// Token: 0x040001CC RID: 460
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001CC")]
		private int valueOffset;

		// Token: 0x040001CD RID: 461
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001CD")]
		private bool isEnd;

		// Token: 0x0200004F RID: 79
		[Token(Token = "0x200004F")]
		private enum State
		{
			// Token: 0x040001CF RID: 463
			[Token(Token = "0x40001CF")]
			None,
			// Token: 0x040001D0 RID: 464
			[Token(Token = "0x40001D0")]
			InReadContent,
			// Token: 0x040001D1 RID: 465
			[Token(Token = "0x40001D1")]
			InReadElementContent
		}
	}
}
