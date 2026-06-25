using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000011 RID: 17
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000067 RID: 103 RVA: 0x00002686 File Offset: 0x00000886
		public AddressAttribute()
		{
		}

		// Token: 0x04000069 RID: 105
		public string RVA;

		// Token: 0x0400006A RID: 106
		public string Offset;

		// Token: 0x0400006B RID: 107
		public string VA;

		// Token: 0x0400006C RID: 108
		public string Slot;
	}
}
