using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x020005AE RID: 1454
	[Token(Token = "0x20005AE")]
	[Serializable]
	internal sealed class InternalStringComparer : EqualityComparer<string>
	{
		// Token: 0x06002AB6 RID: 10934 RVA: 0x00016E00 File Offset: 0x00015000
		[Token(Token = "0x6002AB6")]
		[Address(RVA = "0x7349B0", Offset = "0x733DB0", VA = "0x107349B0", Slot = "9")]
		public override int GetHashCode(string obj)
		{
			return 0;
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x00016E18 File Offset: 0x00015018
		[Token(Token = "0x6002AB7")]
		[Address(RVA = "0x734980", Offset = "0x733D80", VA = "0x10734980", Slot = "8")]
		public override bool Equals(string x, string y)
		{
			return default(bool);
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x00016E30 File Offset: 0x00015030
		[Token(Token = "0x6002AB8")]
		[Address(RVA = "0x7349E0", Offset = "0x733DE0", VA = "0x107349E0", Slot = "10")]
		internal override int IndexOf(string[] array, string value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AB9")]
		[Address(RVA = "0x734A30", Offset = "0x733E30", VA = "0x10734A30")]
		public InternalStringComparer()
		{
		}
	}
}
