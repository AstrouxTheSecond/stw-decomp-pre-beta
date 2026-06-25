using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x02000081 RID: 129
	[Token(Token = "0x2000040")]
	[Obsolete]
	public abstract class BaseVertexEffect
	{
		// Token: 0x0600050B RID: 1291
		[Token(Token = "0x600048C")]
		[Address(Slot = "4")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x2E080", Offset = "0x2D480")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x2E080", Offset = "0x2D480")]
		public abstract void ModifyVertices(List<UIVertex> vertices);

		// Token: 0x0600050C RID: 1292 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600048D")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected BaseVertexEffect()
		{
		}
	}
}
