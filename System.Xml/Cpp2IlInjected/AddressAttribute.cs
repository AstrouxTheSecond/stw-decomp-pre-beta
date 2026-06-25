using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200029E RID: 670
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06001A22 RID: 6690 RVA: 0x0000AE5E File Offset: 0x0000905E
		public AddressAttribute()
		{
		}

		// Token: 0x04000E9A RID: 3738
		public string RVA;

		// Token: 0x04000E9B RID: 3739
		public string Offset;

		// Token: 0x04000E9C RID: 3740
		public string VA;

		// Token: 0x04000E9D RID: 3741
		public string Slot;
	}
}
