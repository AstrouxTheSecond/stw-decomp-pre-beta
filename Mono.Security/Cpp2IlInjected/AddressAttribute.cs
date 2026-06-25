using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200004C RID: 76
	internal class AddressAttribute : Attribute
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x000026B6 File Offset: 0x000008B6
		public AddressAttribute()
		{
		}

		// Token: 0x04000219 RID: 537
		public string RVA;

		// Token: 0x0400021A RID: 538
		public string Offset;

		// Token: 0x0400021B RID: 539
		public string VA;

		// Token: 0x0400021C RID: 540
		public string Slot;
	}
}
