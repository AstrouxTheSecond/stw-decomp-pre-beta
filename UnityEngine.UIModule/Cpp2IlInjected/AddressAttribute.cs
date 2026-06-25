using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200000C RID: 12
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00002382 File Offset: 0x00000582
		public AddressAttribute()
		{
		}

		// Token: 0x04000013 RID: 19
		public string RVA;

		// Token: 0x04000014 RID: 20
		public string Offset;

		// Token: 0x04000015 RID: 21
		public string VA;

		// Token: 0x04000016 RID: 22
		public string Slot;
	}
}
