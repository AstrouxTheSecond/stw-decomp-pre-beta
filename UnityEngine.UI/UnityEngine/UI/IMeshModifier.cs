using System;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x02000084 RID: 132
	[Token(Token = "0x2000043")]
	public interface IMeshModifier
	{
		// Token: 0x06000515 RID: 1301
		[Token(Token = "0x6000496")]
		[Address(Slot = "0")]
		[Obsolete]
		void ModifyMesh(Mesh mesh);

		// Token: 0x06000516 RID: 1302
		[Token(Token = "0x6000497")]
		[Address(Slot = "1")]
		void ModifyMesh(VertexHelper verts);
	}
}
