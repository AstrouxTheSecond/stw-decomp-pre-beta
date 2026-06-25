using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000012 RID: 18
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000083 RID: 131 RVA: 0x000026E2 File Offset: 0x000008E2
		public AddressAttribute()
		{
		}

		// Token: 0x04000027 RID: 39
		public string RVA;

		// Token: 0x04000028 RID: 40
		public string Offset;

		// Token: 0x04000029 RID: 41
		public string VA;

		// Token: 0x0400002A RID: 42
		public string Slot;
	}
}
