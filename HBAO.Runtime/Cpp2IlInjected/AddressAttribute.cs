using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200001D RID: 29
	internal class AddressAttribute : Attribute
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x000026B2 File Offset: 0x000008B2
		public AddressAttribute()
		{
		}

		// Token: 0x040000BE RID: 190
		public string RVA;

		// Token: 0x040000BF RID: 191
		public string Offset;

		// Token: 0x040000C0 RID: 192
		public string VA;

		// Token: 0x040000C1 RID: 193
		public string Slot;
	}
}
