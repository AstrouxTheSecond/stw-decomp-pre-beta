using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000008 RID: 8
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002052 File Offset: 0x00000252
		public AddressAttribute()
		{
		}

		// Token: 0x0400000D RID: 13
		public string RVA;

		// Token: 0x0400000E RID: 14
		public string Offset;

		// Token: 0x0400000F RID: 15
		public string VA;

		// Token: 0x04000010 RID: 16
		public string Slot;
	}
}
