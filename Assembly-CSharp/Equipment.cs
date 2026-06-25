using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

// Token: 0x02000027 RID: 39
[Token(Token = "0x2000027")]
public class Equipment : MonoBehaviour
{
	// Token: 0x06000580 RID: 1408 RVA: 0x00027E10 File Offset: 0x00026010
	[Token(Token = "0x6000580")]
	[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
	public Equipment()
	{
	}

	// Token: 0x04000151 RID: 337
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000151")]
	public List<Equipment.equipmentData> equipment;

	// Token: 0x02000028 RID: 40
	[Token(Token = "0x2000028")]
	[Serializable]
	public class equipmentData
	{
		// Token: 0x06000581 RID: 1409 RVA: 0x00027E20 File Offset: 0x00026020
		[Token(Token = "0x6000581")]
		[Address(RVA = "0xADFEF0", Offset = "0xADF2F0", VA = "0x10ADFEF0")]
		public equipmentData()
		{
			GC.KeepAlive(this);
		}

		// Token: 0x04000152 RID: 338
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000152")]
		public string equipmentName;

		// Token: 0x04000153 RID: 339
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000153")]
		public string animExtension = "_F";

		// Token: 0x04000154 RID: 340
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000154")]
		public Transform modelObj;

		// Token: 0x04000155 RID: 341
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000155")]
		public Vector3 cameraOffset;
	}
}
