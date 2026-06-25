using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000168 RID: 360
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06003B09 RID: 15113 RVA: 0x0015B4DA File Offset: 0x001596DA
		public AddressAttribute()
		{
		}

		// Token: 0x04000AAC RID: 2732
		public string RVA;

		// Token: 0x04000AAD RID: 2733
		public string Offset;

		// Token: 0x04000AAE RID: 2734
		public string VA;

		// Token: 0x04000AAF RID: 2735
		public string Slot;
	}
}
