using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000249 RID: 585
	[Token(Token = "0x2000249")]
	internal abstract class RuntimeMethodInfo : MethodInfo, ISerializable
	{
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06001447 RID: 5191 RVA: 0x0000EE08 File Offset: 0x0000D008
		[Token(Token = "0x17000228")]
		internal BindingFlags BindingFlags
		{
			[Token(Token = "0x6001447")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
			get
			{
				return BindingFlags.Default;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06001448 RID: 5192 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000229")]
		public override Module Module
		{
			[Token(Token = "0x6001448")]
			[Address(RVA = "0x69E580", Offset = "0x69D980", VA = "0x1069E580", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06001449 RID: 5193 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700022A")]
		private RuntimeType ReflectedTypeInternal
		{
			[Token(Token = "0x6001449")]
			[Address(RVA = "0x69E710", Offset = "0x69DB10", VA = "0x1069E710")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600144A")]
		[Address(RVA = "0x69E280", Offset = "0x69D680", VA = "0x1069E280", Slot = "37")]
		internal override string FormatNameAndSig(bool serialization)
		{
			return null;
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600144B")]
		[Address(RVA = "0x69E240", Offset = "0x69D640", VA = "0x1069E240", Slot = "45")]
		public override Delegate CreateDelegate(Type delegateType)
		{
			return null;
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600144C")]
		[Address(RVA = "0x69E260", Offset = "0x69D660", VA = "0x1069E260", Slot = "46")]
		public override Delegate CreateDelegate(Type delegateType, object target)
		{
			return null;
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600144D")]
		[Address(RVA = "0x69E690", Offset = "0x69DA90", VA = "0x1069E690", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600144E")]
		[Address(RVA = "0x69E580", Offset = "0x69D980", VA = "0x1069E580")]
		internal RuntimeModule GetRuntimeModule()
		{
			return null;
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600144F")]
		[Address(RVA = "0x69E390", Offset = "0x69D790", VA = "0x1069E390", Slot = "48")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001450")]
		[Address(RVA = "0x69E600", Offset = "0x69DA00", VA = "0x1069E600")]
		internal string SerializationToString()
		{
			return null;
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001451")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected RuntimeMethodInfo()
		{
		}
	}
}
