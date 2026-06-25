using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000006 RID: 6
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600000E RID: 14 RVA: 0x000020C8 File Offset: 0x000002C8
		public AddressAttribute()
		{
		}

		// Token: 0x04000003 RID: 3
		public string RVA;

		// Token: 0x04000004 RID: 4
		public string Offset;

		// Token: 0x04000005 RID: 5
		public string VA;

		// Token: 0x04000006 RID: 6
		public string Slot;
	}
}
