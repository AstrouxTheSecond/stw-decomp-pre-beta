using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4BC40", Offset = "0x4B040")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x4BC40", Offset = "0x4B040")]
	public class DistanceInterestManagementCustomRange : NetworkBehaviour
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x2EE3C0", Offset = "0x2ED7C0", VA = "0x102EE3C0")]
		public DistanceInterestManagementCustomRange()
		{
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MirrorProcessed()
		{
		}

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400000C")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4BE00", Offset = "0x4B200")]
		public int visRange;
	}
}
