using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200000C RID: 12
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00002052 File Offset: 0x00000252
		public AddressAttribute()
		{
		}

		// Token: 0x04000019 RID: 25
		public string RVA;

		// Token: 0x0400001A RID: 26
		public string Offset;

		// Token: 0x0400001B RID: 27
		public string VA;

		// Token: 0x0400001C RID: 28
		public string Slot;
	}
}
