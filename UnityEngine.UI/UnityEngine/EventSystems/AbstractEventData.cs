using System;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000092 RID: 146
	[Token(Token = "0x200004D")]
	public abstract class AbstractEventData
	{
		// Token: 0x06000569 RID: 1385 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004E2")]
		[Address(RVA = "0x48ADC0", Offset = "0x48A1C0", VA = "0x1048ADC0", Slot = "4")]
		public virtual void Reset()
		{
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004E3")]
		[Address(RVA = "0x48ADD0", Offset = "0x48A1D0", VA = "0x1048ADD0", Slot = "5")]
		public virtual void Use()
		{
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00004140 File Offset: 0x00002340
		[Token(Token = "0x17000154")]
		public virtual bool used
		{
			[Token(Token = "0x60004E4")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004E5")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected AbstractEventData()
		{
		}

		// Token: 0x04000282 RID: 642
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001A1")]
		protected bool m_Used;
	}
}
