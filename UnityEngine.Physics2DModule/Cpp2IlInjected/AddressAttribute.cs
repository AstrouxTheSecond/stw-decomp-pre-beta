using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200000B RID: 11
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600003E RID: 62 RVA: 0x000023FA File Offset: 0x000005FA
		public AddressAttribute()
		{
		}

		// Token: 0x0400002C RID: 44
		public string RVA;

		// Token: 0x0400002D RID: 45
		public string Offset;

		// Token: 0x0400002E RID: 46
		public string VA;

		// Token: 0x0400002F RID: 47
		public string Slot;
	}
}
