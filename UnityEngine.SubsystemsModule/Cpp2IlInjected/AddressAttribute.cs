using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200000D RID: 13
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000018 RID: 24 RVA: 0x0000206E File Offset: 0x0000026E
		public AddressAttribute()
		{
		}

		// Token: 0x0400000B RID: 11
		public string RVA;

		// Token: 0x0400000C RID: 12
		public string Offset;

		// Token: 0x0400000D RID: 13
		public string VA;

		// Token: 0x0400000E RID: 14
		public string Slot;
	}
}
