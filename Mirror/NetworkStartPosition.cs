using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000057 RID: 87
	[Token(Token = "0x2000045")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x250A0", Offset = "0x244A0")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x250A0", Offset = "0x244A0")]
	public class NetworkStartPosition : MonoBehaviour
	{
		// Token: 0x06000298 RID: 664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026B")]
		[Address(RVA = "0x625610", Offset = "0x624A10", VA = "0x10625610")]
		public void Awake()
		{
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026C")]
		[Address(RVA = "0x625670", Offset = "0x624A70", VA = "0x10625670")]
		public void OnDestroy()
		{
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026D")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public NetworkStartPosition()
		{
		}
	}
}
