using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200001B RID: 27
	[Token(Token = "0x200001B")]
	internal abstract class BaseVisualElementPanel : IPanel
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000060 RID: 96
		[Token(Token = "0x1700001F")]
		public abstract EventInterests IMGUIEventInterests { [Token(Token = "0x6000060")] [Address(Slot = "9")] get; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000061 RID: 97
		[Token(Token = "0x17000020")]
		public abstract ScriptableObject ownerObject { [Token(Token = "0x6000061")] [Address(Slot = "10")] get; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000062 RID: 98
		[Token(Token = "0x17000021")]
		public abstract int IMGUIContainersCount { [Token(Token = "0x6000062")] [Address(Slot = "11")] get; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000063 RID: 99
		[Token(Token = "0x17000022")]
		public abstract IMGUIContainer rootIMGUIContainer { [Token(Token = "0x6000063")] [Address(Slot = "12")] get; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000064 RID: 100
		[Token(Token = "0x17000023")]
		public abstract FocusController focusController { [Token(Token = "0x6000064")] [Address(Slot = "13")] get; }

		// Token: 0x06000065 RID: 101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000065")]
		[Address(RVA = "0x366470", Offset = "0x365870", VA = "0x10366470", Slot = "8")]
		public void Dispose()
		{
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000066")]
		[Address(RVA = "0x366330", Offset = "0x365730", VA = "0x10366330", Slot = "14")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06000067 RID: 103
		[Token(Token = "0x6000067")]
		[Address(Slot = "15")]
		public abstract void Repaint(Event e);

		// Token: 0x06000068 RID: 104
		[Token(Token = "0x6000068")]
		[Address(Slot = "16")]
		public abstract void ValidateLayout();

		// Token: 0x17000024 RID: 36
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000024")]
		internal float pixelsPerPoint
		{
			[Token(Token = "0x6000069")]
			[Address(RVA = "0x366750", Offset = "0x365B50", VA = "0x10366750")]
			set
			{
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002340 File Offset: 0x00000540
		[Token(Token = "0x17000025")]
		internal bool duringLayoutPhase
		{
			[Token(Token = "0x600006A")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600006B RID: 107
		[Token(Token = "0x17000026")]
		internal abstract uint version { [Token(Token = "0x600006B")] [Address(Slot = "17")] get; }

		// Token: 0x0600006C RID: 108
		[Token(Token = "0x600006C")]
		[Address(Slot = "18")]
		internal abstract void OnVersionChanged(VisualElement ele, VersionChangeType changeTypeFlag);

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600006D RID: 109 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x17000027")]
		internal virtual RepaintData repaintData
		{
			[Token(Token = "0x600006D")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "19")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600006E RID: 110
		[Token(Token = "0x17000028")]
		public abstract VisualElement visualTree { [Token(Token = "0x600006E")] [Address(Slot = "20")] get; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600006F RID: 111
		[Token(Token = "0x17000029")]
		public abstract EventDispatcher dispatcher { [Token(Token = "0x600006F")] [Address(Slot = "21")] get; }

		// Token: 0x06000070 RID: 112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000070")]
		[Address(RVA = "0x366520", Offset = "0x365920", VA = "0x10366520")]
		internal void SendEvent(EventBase e, DispatchMode dispatchMode = DispatchMode.Default)
		{
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000071 RID: 113
		[Token(Token = "0x1700002A")]
		public abstract ContextType contextType { [Token(Token = "0x6000071")] [Address(Slot = "22")] get; }

		// Token: 0x06000072 RID: 114
		[Token(Token = "0x6000072")]
		[Address(Slot = "23")]
		public abstract VisualElement Pick(Vector2 point);

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002358 File Offset: 0x00000558
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002B")]
		internal bool disposed
		{
			[Token(Token = "0x6000073")]
			[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000074")]
			[Address(RVA = "0x366740", Offset = "0x365B40", VA = "0x10366740")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000075")]
		[Address(RVA = "0x3664E0", Offset = "0x3658E0", VA = "0x103664E0")]
		internal VisualElement GetTopElementUnderPointer(int pointerId)
		{
			return null;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000076")]
		[Address(RVA = "0x366710", Offset = "0x365B10", VA = "0x10366710")]
		internal void SetElementUnderPointer(VisualElement newElementUnderPointer, EventBase triggerEvent)
		{
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000077")]
		[Address(RVA = "0x3662C0", Offset = "0x3656C0", VA = "0x103662C0")]
		internal void ClearCachedElementUnderPointer(EventBase triggerEvent)
		{
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000078")]
		[Address(RVA = "0x3662F0", Offset = "0x3656F0", VA = "0x103662F0")]
		internal void CommitElementUnderPointers()
		{
		}

		// Token: 0x04000053 RID: 83
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000053")]
		private float m_PixelsPerPoint;

		// Token: 0x04000054 RID: 84
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000054")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <duringLayoutPhase>k__BackingField;

		// Token: 0x04000055 RID: 85
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000055")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private RepaintData <repaintData>k__BackingField;

		// Token: 0x04000056 RID: 86
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000056")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <disposed>k__BackingField;

		// Token: 0x04000057 RID: 87
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000057")]
		internal ElementUnderPointer m_TopElementUnderPointers;
	}
}
