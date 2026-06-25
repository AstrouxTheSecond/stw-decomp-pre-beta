using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000027 RID: 39
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600007D RID: 125 RVA: 0x0000251E File Offset: 0x0000071E
		public AddressAttribute()
		{
		}

		// Token: 0x0400005F RID: 95
		public string RVA;

		// Token: 0x04000060 RID: 96
		public string Offset;

		// Token: 0x04000061 RID: 97
		public string VA;

		// Token: 0x04000062 RID: 98
		public string Slot;
	}
}
