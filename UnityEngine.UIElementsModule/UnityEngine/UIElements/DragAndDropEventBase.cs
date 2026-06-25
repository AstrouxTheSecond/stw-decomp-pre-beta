using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200003C RID: 60
	[Token(Token = "0x200003C")]
	public abstract class DragAndDropEventBase<T> : MouseEventBase<T> where T : DragAndDropEventBase<T>, new()
	{
		// Token: 0x0600010B RID: 267 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010B")]
		[Address(RVA = "0x3AE4B0", Offset = "0x3AD8B0", VA = "0x103AE4B0")]
		protected DragAndDropEventBase()
		{
		}
	}
}
