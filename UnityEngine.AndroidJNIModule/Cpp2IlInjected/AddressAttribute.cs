using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200000F RID: 15
	internal class AddressAttribute : Attribute
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x00002A76 File Offset: 0x00000C76
		public AddressAttribute()
		{
		}

		// Token: 0x0400001D RID: 29
		public string RVA;

		// Token: 0x0400001E RID: 30
		public string Offset;

		// Token: 0x0400001F RID: 31
		public string VA;

		// Token: 0x04000020 RID: 32
		public string Slot;
	}
}
