using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000010 RID: 16
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600001B RID: 27 RVA: 0x00002080 File Offset: 0x00000280
		public AddressAttribute()
		{
		}

		// Token: 0x0400002A RID: 42
		public string RVA;

		// Token: 0x0400002B RID: 43
		public string Offset;

		// Token: 0x0400002C RID: 44
		public string VA;

		// Token: 0x0400002D RID: 45
		public string Slot;
	}
}
