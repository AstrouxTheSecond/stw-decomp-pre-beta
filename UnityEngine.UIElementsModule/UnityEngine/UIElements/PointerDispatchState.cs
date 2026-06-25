using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200001F RID: 31
	[Token(Token = "0x200001F")]
	internal class PointerDispatchState
	{
		// Token: 0x06000094 RID: 148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000094")]
		[Address(RVA = "0x3735D0", Offset = "0x3729D0", VA = "0x103735D0")]
		public PointerDispatchState()
		{
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000095")]
		[Address(RVA = "0x3734C0", Offset = "0x3728C0", VA = "0x103734C0")]
		internal void Reset()
		{
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000096")]
		[Address(RVA = "0x1C9F50", Offset = "0x1C9350", VA = "0x101C9F50")]
		public IEventHandler GetCapturingElement(int pointerId)
		{
			return null;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002400 File Offset: 0x00000600
		[Token(Token = "0x6000097")]
		[Address(RVA = "0x372E90", Offset = "0x372290", VA = "0x10372E90")]
		public bool HasPointerCapture(IEventHandler handler, int pointerId)
		{
			return default(bool);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000098")]
		[Address(RVA = "0x372D70", Offset = "0x372170", VA = "0x10372D70")]
		public void CapturePointer(IEventHandler handler, int pointerId)
		{
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000099")]
		[Address(RVA = "0x373480", Offset = "0x372880", VA = "0x10373480")]
		public void ReleasePointer(int pointerId)
		{
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x373440", Offset = "0x372840", VA = "0x10373440")]
		public void ReleasePointer(IEventHandler handler, int pointerId)
		{
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x372F00", Offset = "0x372300", VA = "0x10372F00")]
		public void ProcessPointerCapture(int pointerId)
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009C")]
		[Address(RVA = "0x372D40", Offset = "0x372140", VA = "0x10372D40")]
		public void ActivateCompatibilityMouseEvents(int pointerId)
		{
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009D")]
		[Address(RVA = "0x372ED0", Offset = "0x3722D0", VA = "0x10372ED0")]
		public void PreventCompatibilityMouseEvents(int pointerId)
		{
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x600009E")]
		[Address(RVA = "0x373540", Offset = "0x372940", VA = "0x10373540")]
		public bool ShouldSendCompatibilityMouseEvents(IPointerEvent evt)
		{
			return default(bool);
		}

		// Token: 0x04000067 RID: 103
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000067")]
		private IEventHandler[] m_PendingPointerCapture;

		// Token: 0x04000068 RID: 104
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000068")]
		private IEventHandler[] m_PointerCapture;

		// Token: 0x04000069 RID: 105
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000069")]
		private bool[] m_ShouldSendCompatibilityMouseEvents;
	}
}
