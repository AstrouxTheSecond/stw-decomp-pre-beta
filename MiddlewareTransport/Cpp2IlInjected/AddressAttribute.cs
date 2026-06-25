using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000003 RID: 3
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000015 RID: 21 RVA: 0x000020C9 File Offset: 0x000002C9
		public AddressAttribute()
		{
		}

		// Token: 0x04000002 RID: 2
		public string RVA;

		// Token: 0x04000003 RID: 3
		public string Offset;

		// Token: 0x04000004 RID: 4
		public string VA;

		// Token: 0x04000005 RID: 5
		public string Slot;
	}
}
