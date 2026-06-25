using System;
using System.Security;
using Cpp2IlInjected;
using UnityEngine;

namespace ArchieAndrews.PrefabBrush
{
	// Token: 0x02000150 RID: 336
	[Token(Token = "0x2000150")]
	[Serializable]
	public class PB_PrefabData
	{
		// Token: 0x060038C7 RID: 14535 RVA: 0x0013A3A0 File Offset: 0x001385A0
		[Token(Token = "0x60038C7")]
		[Address(RVA = "0xBE64A0", Offset = "0xBE58A0", VA = "0x10BE64A0")]
		public PB_PrefabData()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x04000941 RID: 2369
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000941")]
		public GameObject prefab;

		// Token: 0x04000942 RID: 2370
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000942")]
		public bool selected = true;
	}
}
