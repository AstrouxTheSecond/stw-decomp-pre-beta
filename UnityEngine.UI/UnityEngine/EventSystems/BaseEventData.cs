using System;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000093 RID: 147
	[Token(Token = "0x200004E")]
	public class BaseEventData : AbstractEventData
	{
		// Token: 0x0600056D RID: 1389 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004E6")]
		[Address(RVA = "0x2B2780", Offset = "0x2B1B80", VA = "0x102B2780")]
		public BaseEventData(EventSystem eventSystem)
		{
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000155")]
		public BaseInputModule currentInputModule
		{
			[Token(Token = "0x60004E7")]
			[Address(RVA = "0x2AC130", Offset = "0x2AB530", VA = "0x102AC130")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000156")]
		public GameObject selectedObject
		{
			[Token(Token = "0x60004E8")]
			[Address(RVA = "0x2AC190", Offset = "0x2AB590", VA = "0x102AC190")]
			get
			{
				return null;
			}
			[Token(Token = "0x60004E9")]
			[Address(RVA = "0x48B580", Offset = "0x48A980", VA = "0x1048B580")]
			set
			{
			}
		}

		// Token: 0x04000283 RID: 643
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001A2")]
		private readonly EventSystem m_EventSystem;
	}
}
