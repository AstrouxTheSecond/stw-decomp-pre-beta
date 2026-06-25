using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngine.U2D;

namespace UnityEngine.Tilemaps
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	[NativeType]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1EE20", Offset = "0x1E220")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1EE20", Offset = "0x1E220")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1EE20", Offset = "0x1E220")]
	[RequireComponent(typeof(Tilemap))]
	public sealed class TilemapRenderer : Renderer
	{
		// Token: 0x0600001B RID: 27 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x1070960", Offset = "0x106FD60", VA = "0x11070960")]
		[RequiredByNativeCode]
		internal void RegisterSpriteAtlasRegistered()
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x10709E0", Offset = "0x106FDE0", VA = "0x110709E0")]
		[RequiredByNativeCode]
		internal void UnregisterSpriteAtlasRegistered()
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x1070930", Offset = "0x106FD30", VA = "0x11070930")]
		internal void OnSpriteAtlasRegistered(SpriteAtlas atlas)
		{
		}
	}
}
