using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000229 RID: 553
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600095A RID: 2394 RVA: 0x00006AF6 File Offset: 0x00004CF6
		public AddressAttribute()
		{
		}

		// Token: 0x04000708 RID: 1800
		public string RVA;

		// Token: 0x04000709 RID: 1801
		public string Offset;

		// Token: 0x0400070A RID: 1802
		public string VA;

		// Token: 0x0400070B RID: 1803
		public string Slot;
	}
}
