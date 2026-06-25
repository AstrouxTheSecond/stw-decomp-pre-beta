using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000038 RID: 56
	[Token(Token = "0x2000038")]
	public abstract class CommandEventBase<T> : EventBase<T>, ICommandEvent where T : CommandEventBase<T>, new()
	{
		// Token: 0x1700005B RID: 91
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005B")]
		protected string commandName
		{
			[Token(Token = "0x6000101")]
			[Address(RVA = "0x1DBE60", Offset = "0x1DB260", VA = "0x101DBE60")]
			set
			{
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000102")]
		[Address(RVA = "0xF9B560", Offset = "0xF9A960", VA = "0x10F9B560", Slot = "12")]
		protected override void Init()
		{
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000103")]
		[Address(RVA = "0xF9B5A0", Offset = "0xF9A9A0", VA = "0x10F9B5A0")]
		private void LocalInit()
		{
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000104")]
		[Address(RVA = "0xF9B450", Offset = "0xF9A850", VA = "0x10F9B450")]
		public static T GetPooled(Event systemEvent)
		{
			return null;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000105")]
		[Address(RVA = "0xF9B5D0", Offset = "0xF9A9D0", VA = "0x10F9B5D0")]
		protected CommandEventBase()
		{
		}

		// Token: 0x040000B9 RID: 185
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B9")]
		private string m_CommandName;
	}
}
