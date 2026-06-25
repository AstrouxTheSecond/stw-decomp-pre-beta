using System;
using Cpp2IlInjected;

namespace Microsoft.Win32
{
	// Token: 0x02000068 RID: 104
	[Token(Token = "0x2000068")]
	internal class ExpandString
	{
		// Token: 0x06000278 RID: 632 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000278")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public ExpandString(string s)
		{
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000279")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600027A")]
		[Address(RVA = "0x89B080", Offset = "0x89A480", VA = "0x1089B080")]
		public string Expand()
		{
			return null;
		}

		// Token: 0x040001A3 RID: 419
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001A3")]
		private string value;
	}
}
