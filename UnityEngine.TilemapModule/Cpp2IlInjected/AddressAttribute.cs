using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200000B RID: 11
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000024 RID: 36 RVA: 0x00002116 File Offset: 0x00000316
		public AddressAttribute()
		{
		}

		// Token: 0x0400001C RID: 28
		public string RVA;

		// Token: 0x0400001D RID: 29
		public string Offset;

		// Token: 0x0400001E RID: 30
		public string VA;

		// Token: 0x0400001F RID: 31
		public string Slot;
	}
}
