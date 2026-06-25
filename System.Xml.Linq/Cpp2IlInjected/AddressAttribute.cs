using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200001F RID: 31
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600008E RID: 142 RVA: 0x0000230E File Offset: 0x0000050E
		public AddressAttribute()
		{
		}

		// Token: 0x04000044 RID: 68
		public string RVA;

		// Token: 0x04000045 RID: 69
		public string Offset;

		// Token: 0x04000046 RID: 70
		public string VA;

		// Token: 0x04000047 RID: 71
		public string Slot;
	}
}
