using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200008C RID: 140
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000413 RID: 1043 RVA: 0x00003916 File Offset: 0x00001B16
		public AddressAttribute()
		{
		}

		// Token: 0x04000184 RID: 388
		public string RVA;

		// Token: 0x04000185 RID: 389
		public string Offset;

		// Token: 0x04000186 RID: 390
		public string VA;

		// Token: 0x04000187 RID: 391
		public string Slot;
	}
}
