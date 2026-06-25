using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine.Tilemaps
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	[NativeType]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1EB40", Offset = "0x1DF40")]
	[RequireComponent(typeof(Transform))]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1EB40", Offset = "0x1DF40")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1EB40", Offset = "0x1DF40")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1EB40", Offset = "0x1DF40")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1EB40", Offset = "0x1DF40")]
	public sealed class Tilemap : GridLayout
	{
		// Token: 0x06000019 RID: 25 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x1070A90", Offset = "0x106FE90", VA = "0x11070A90")]
		[NativeMethod]
		public void RefreshTile(Vector3Int position)
		{
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x1070A60", Offset = "0x106FE60", VA = "0x11070A60")]
		private void RefreshTile_Injected(ref Vector3Int position)
		{
		}
	}
}
