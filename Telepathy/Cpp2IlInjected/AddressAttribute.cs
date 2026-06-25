using System;

namespace Cpp2IlInjected
{
	// Token: 0x02000016 RID: 22
	internal class AddressAttribute : Attribute
	{
		// Token: 0x06000044 RID: 68 RVA: 0x000022DA File Offset: 0x000004DA
		public AddressAttribute()
		{
		}

		// Token: 0x04000039 RID: 57
		public string RVA;

		// Token: 0x0400003A RID: 58
		public string Offset;

		// Token: 0x0400003B RID: 59
		public string VA;

		// Token: 0x0400003C RID: 60
		public string Slot;
	}
}
