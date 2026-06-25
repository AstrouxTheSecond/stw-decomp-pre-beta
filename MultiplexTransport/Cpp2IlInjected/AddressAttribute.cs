using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000004 RID: 4
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000023 RID: 35 RVA: 0x000020E2 File Offset: 0x000002E2
		public AddressAttribute()
		{
		}

		// Token: 0x04000008 RID: 8
		public string RVA;

		// Token: 0x04000009 RID: 9
		public string Offset;

		// Token: 0x0400000A RID: 10
		public string VA;

		// Token: 0x0400000B RID: 11
		public string Slot;
	}
}
