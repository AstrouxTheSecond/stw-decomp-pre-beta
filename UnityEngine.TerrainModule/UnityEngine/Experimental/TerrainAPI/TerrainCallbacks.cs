using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.TerrainAPI
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	public static class TerrainCallbacks
	{
		// Token: 0x06000011 RID: 17 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x105B1E0", Offset = "0x105A5E0", VA = "0x1105B1E0")]
		[RequiredByNativeCode]
		internal static void InvokeHeightmapChangedCallback(TerrainData terrainData, RectInt heightRegion, bool synched)
		{
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x105B2B0", Offset = "0x105A6B0", VA = "0x1105B2B0")]
		[RequiredByNativeCode]
		internal static void InvokeTextureChangedCallback(TerrainData terrainData, string textureName, RectInt texelRegion, bool synched)
		{
		}

		// Token: 0x04000014 RID: 20
		[Token(Token = "0x4000014")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static TerrainCallbacks.HeightmapChangedCallback heightmapChanged;

		// Token: 0x04000015 RID: 21
		[Token(Token = "0x4000015")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static TerrainCallbacks.TextureChangedCallback textureChanged;

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000014 RID: 20
		[Token(Token = "0x2000008")]
		public delegate void HeightmapChangedCallback(Terrain terrain, RectInt heightRegion, bool synched);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000018 RID: 24
		[Token(Token = "0x2000009")]
		public delegate void TextureChangedCallback(Terrain terrain, string textureName, RectInt texelRegion, bool synched);
	}
}
