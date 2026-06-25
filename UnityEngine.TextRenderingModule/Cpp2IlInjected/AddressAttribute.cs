using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200000E RID: 14
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000032 RID: 50 RVA: 0x00002262 File Offset: 0x00000462
		public AddressAttribute()
		{
		}

		// Token: 0x0400004B RID: 75
		public string RVA;

		// Token: 0x0400004C RID: 76
		public string Offset;

		// Token: 0x0400004D RID: 77
		public string VA;

		// Token: 0x0400004E RID: 78
		public string Slot;
	}
}
