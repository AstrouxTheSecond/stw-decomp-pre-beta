using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200000F RID: 15
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000054 RID: 84 RVA: 0x00002502 File Offset: 0x00000702
		public AddressAttribute()
		{
		}

		// Token: 0x04000033 RID: 51
		public string RVA;

		// Token: 0x04000034 RID: 52
		public string Offset;

		// Token: 0x04000035 RID: 53
		public string VA;

		// Token: 0x04000036 RID: 54
		public string Slot;
	}
}
