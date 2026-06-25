using System;

namespace Cpp2IlInjected
{
	// Token: 0x0200000D RID: 13
	internal class AddressAttribute : Attribute
	{
		// Token: 0x0600005D RID: 93 RVA: 0x0000227E File Offset: 0x0000047E
		public AddressAttribute()
		{
		}

		// Token: 0x0400003B RID: 59
		public string RVA;

		// Token: 0x0400003C RID: 60
		public string Offset;

		// Token: 0x0400003D RID: 61
		public string VA;

		// Token: 0x0400003E RID: 62
		public string Slot;
	}
}
