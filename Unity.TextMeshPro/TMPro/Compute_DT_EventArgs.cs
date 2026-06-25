using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000091 RID: 145
	[Token(Token = "0x2000061")]
	public class Compute_DT_EventArgs
	{
		// Token: 0x0600056C RID: 1388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F9")]
		[Address(RVA = "0x2AFF50", Offset = "0x2AF350", VA = "0x102AFF50")]
		public Compute_DT_EventArgs(Compute_DistanceTransform_EventTypes type, float progress)
		{
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004FA")]
		[Address(RVA = "0x2AFF20", Offset = "0x2AF320", VA = "0x102AFF20")]
		public Compute_DT_EventArgs(Compute_DistanceTransform_EventTypes type, Color[] colors)
		{
		}

		// Token: 0x04000521 RID: 1313
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400048C")]
		public Compute_DistanceTransform_EventTypes EventType;

		// Token: 0x04000522 RID: 1314
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400048D")]
		public float ProgressPercentage;

		// Token: 0x04000523 RID: 1315
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400048E")]
		public Color[] Colors;
	}
}
