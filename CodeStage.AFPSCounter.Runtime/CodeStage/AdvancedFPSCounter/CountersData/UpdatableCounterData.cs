using System;
using System.Collections;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AdvancedFPSCounter.CountersData
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000E")]
	public abstract class UpdatableCounterData : BaseCounterData
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00002324 File Offset: 0x00000524
		// (set) Token: 0x0600008C RID: 140 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700001D")]
		public float UpdateInterval
		{
			[Token(Token = "0x600008B")]
			[Address(RVA = "0x1A25E0", Offset = "0x1A19E0", VA = "0x101A25E0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600008C")]
			[Address(RVA = "0xE9C3C0", Offset = "0xE9B7C0", VA = "0x10E9C3C0")]
			set
			{
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600008D")]
		[Address(RVA = "0xE9C350", Offset = "0xE9B750", VA = "0x10E9C350", Slot = "8")]
		protected override void PerformInitActions()
		{
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600008E")]
		[Address(RVA = "0xE9C320", Offset = "0xE9B720", VA = "0x10E9C320", Slot = "10")]
		protected override void PerformDeActivationActions()
		{
		}

		// Token: 0x0600008F RID: 143
		[Token(Token = "0x600008F")]
		[Address(Slot = "13")]
		protected abstract IEnumerator UpdateCounter();

		// Token: 0x06000090 RID: 144 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000090")]
		[Address(RVA = "0xE9C350", Offset = "0xE9B750", VA = "0x10E9C350")]
		private void StartUpdateCoroutine()
		{
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000091")]
		[Address(RVA = "0xE9C320", Offset = "0xE9B720", VA = "0x10E9C320")]
		private void StopUpdateCoroutine()
		{
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000092")]
		[Address(RVA = "0xE9C390", Offset = "0xE9B790", VA = "0x10E9C390")]
		protected UpdatableCounterData()
		{
		}

		// Token: 0x04000069 RID: 105
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000069")]
		protected Coroutine updateCoroutine;

		// Token: 0x0400006A RID: 106
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400006A")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x41FE0", Offset = "0x413E0")]
		[Attribute(Name = "RangeAttribute", RVA = "0x41FE0", Offset = "0x413E0")]
		protected float updateInterval;
	}
}
