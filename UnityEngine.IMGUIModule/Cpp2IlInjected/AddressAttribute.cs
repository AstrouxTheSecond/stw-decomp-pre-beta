using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200002C RID: 44
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600026D RID: 621 RVA: 0x00003222 File Offset: 0x00001422
		public AddressAttribute()
		{
		}

		// Token: 0x0400014C RID: 332
		public string RVA;

		// Token: 0x0400014D RID: 333
		public string Offset;

		// Token: 0x0400014E RID: 334
		public string VA;

		// Token: 0x0400014F RID: 335
		public string Slot;
	}
}
