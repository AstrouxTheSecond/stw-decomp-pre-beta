using System;
using System.Collections;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004C0 RID: 1216
	[Token(Token = "0x20004C0")]
	[Serializable]
	internal class ErrorMessage : IMethodCallMessage, IMethodMessage, IMessage
	{
		// Token: 0x06002587 RID: 9607 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002587")]
		[Address(RVA = "0x5EFC30", Offset = "0x5EF030", VA = "0x105EFC30")]
		public ErrorMessage()
		{
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06002588 RID: 9608 RVA: 0x00015048 File Offset: 0x00013248
		[Token(Token = "0x17000543")]
		public int ArgCount
		{
			[Token(Token = "0x6002588")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06002589 RID: 9609 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000544")]
		public object[] Args
		{
			[Token(Token = "0x6002589")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x0600258A RID: 9610 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000545")]
		public MethodBase MethodBase
		{
			[Token(Token = "0x600258A")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x0600258B RID: 9611 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000546")]
		public string MethodName
		{
			[Token(Token = "0x600258B")]
			[Address(RVA = "0x5EFC70", Offset = "0x5EF070", VA = "0x105EFC70", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x0600258C RID: 9612 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000547")]
		public object MethodSignature
		{
			[Token(Token = "0x600258C")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x0600258D RID: 9613 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000548")]
		public virtual IDictionary Properties
		{
			[Token(Token = "0x600258D")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "14")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x0600258E RID: 9614 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000549")]
		public string TypeName
		{
			[Token(Token = "0x600258E")]
			[Address(RVA = "0x5EFCA0", Offset = "0x5EF0A0", VA = "0x105EFCA0", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x0600258F RID: 9615 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700054A")]
		public string Uri
		{
			[Token(Token = "0x600258F")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002590 RID: 9616 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002590")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "12")]
		public object GetArg(int arg_num)
		{
			return null;
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06002591 RID: 9617 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700054B")]
		public LogicalCallContext LogicalCallContext
		{
			[Token(Token = "0x6002591")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x040015FD RID: 5629
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015FD")]
		private string _uri;
	}
}
