using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200002E RID: 46
	internal class AddressAttribute : Attribute
	{
		// Token: 0x060001FF RID: 511 RVA: 0x00002776 File Offset: 0x00000976
		public AddressAttribute()
		{
		}

		// Token: 0x040000EA RID: 234
		public string RVA;

		// Token: 0x040000EB RID: 235
		public string Offset;

		// Token: 0x040000EC RID: 236
		public string VA;

		// Token: 0x040000ED RID: 237
		public string Slot;
	}
}
