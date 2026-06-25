using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000022 RID: 34
	[Token(Token = "0x2000022")]
	[VisibleToOtherModules]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x9C60", Offset = "0x9060")]
	internal class ObjectGUIState : IDisposable
	{
		// Token: 0x060001E9 RID: 489 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001E9")]
		[Address(RVA = "0xBB4100", Offset = "0xBB3500", VA = "0x10BB4100")]
		public ObjectGUIState()
		{
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001EA")]
		[Address(RVA = "0xBB3FA0", Offset = "0xBB33A0", VA = "0x10BB3FA0", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001EB")]
		[Address(RVA = "0xBB4000", Offset = "0xBB3400", VA = "0x10BB4000", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001EC")]
		[Address(RVA = "0xBB3F30", Offset = "0xBB3330", VA = "0x10BB3F30")]
		private void Destroy()
		{
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00002D14 File Offset: 0x00000F14
		[Token(Token = "0x60001ED")]
		[Address(RVA = "0xBB40B0", Offset = "0xBB34B0", VA = "0x10BB40B0")]
		private static IntPtr Internal_Create()
		{
			return 0;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001EE")]
		[Address(RVA = "0xBB40D0", Offset = "0xBB34D0", VA = "0x10BB40D0")]
		[NativeMethod]
		private static void Internal_Destroy(IntPtr ptr)
		{
		}

		// Token: 0x040000E3 RID: 227
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000E3")]
		internal IntPtr m_Ptr;
	}
}
