using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Tilemaps
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[RequiredByNativeCode]
	public class ITilemap
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal ITilemap()
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x10705E0", Offset = "0x106F9E0", VA = "0x110705E0")]
		public void RefreshTile(Vector3Int position)
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1070590", Offset = "0x106F990", VA = "0x11070590")]
		[RequiredByNativeCode]
		private static ITilemap CreateInstance()
		{
			return null;
		}

		// Token: 0x04000001 RID: 1
		[Token(Token = "0x4000001")]
		internal static ITilemap s_Instance;

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000002")]
		internal Tilemap m_Tilemap;
	}
}
