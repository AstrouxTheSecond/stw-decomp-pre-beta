using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200000C RID: 12
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002055 File Offset: 0x00000255
		public AddressAttribute()
		{
		}

		// Token: 0x04000009 RID: 9
		public string RVA;

		// Token: 0x0400000A RID: 10
		public string Offset;

		// Token: 0x0400000B RID: 11
		public string VA;

		// Token: 0x0400000C RID: 12
		public string Slot;
	}
}
