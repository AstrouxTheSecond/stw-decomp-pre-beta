using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x02000083 RID: 131
	[Token(Token = "0x2000042")]
	[Obsolete]
	[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x2E1E0", Offset = "0x2D5E0")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x2E1E0", Offset = "0x2D5E0")]
	public interface IVertexModifier
	{
		// Token: 0x06000514 RID: 1300
		[Token(Token = "0x6000495")]
		[Address(Slot = "0")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x2E280", Offset = "0x2D680")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x2E280", Offset = "0x2D680")]
		void ModifyVertices(List<UIVertex> verts);
	}
}
