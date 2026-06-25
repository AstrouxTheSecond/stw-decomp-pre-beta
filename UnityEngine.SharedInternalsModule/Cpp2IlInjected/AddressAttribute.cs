using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200001E RID: 30
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000043 RID: 67 RVA: 0x00002055 File Offset: 0x00000255
		public AddressAttribute()
		{
		}

		// Token: 0x04000028 RID: 40
		public string RVA;

		// Token: 0x04000029 RID: 41
		public string Offset;

		// Token: 0x0400002A RID: 42
		public string VA;

		// Token: 0x0400002B RID: 43
		public string Slot;
	}
}
