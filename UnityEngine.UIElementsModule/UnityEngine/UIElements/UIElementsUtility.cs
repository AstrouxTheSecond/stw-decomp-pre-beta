using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x02000024 RID: 36
	[Token(Token = "0x2000024")]
	internal static class UIElementsUtility
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0x379700", Offset = "0x378B00", VA = "0x10379700")]
		static UIElementsUtility()
		{
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A2")]
		[Address(RVA = "0x379330", Offset = "0x378730", VA = "0x10379330")]
		internal static void MakeCurrentIMGUIContainerDirty()
		{
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A3")]
		[Address(RVA = "0x379570", Offset = "0x378970", VA = "0x10379570")]
		private static void TakeCapture()
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private static void ReleaseCapture()
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00002430 File Offset: 0x00000630
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0x3793F0", Offset = "0x3787F0", VA = "0x103793F0")]
		private static bool ProcessEvent(int instanceID, IntPtr nativeEventPtr)
		{
			return default(bool);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A6")]
		[Address(RVA = "0x379500", Offset = "0x378900", VA = "0x10379500")]
		public static void RemoveCachedPanel(int instanceID)
		{
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A7")]
		[Address(RVA = "0x378240", Offset = "0x377640", VA = "0x10378240")]
		private static void CleanupRoots()
		{
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00002448 File Offset: 0x00000648
		[Token(Token = "0x60000A8")]
		[Address(RVA = "0x378E90", Offset = "0x378290", VA = "0x10378E90")]
		private static bool EndContainerGUIFromException(Exception exception)
		{
			return default(bool);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0x378010", Offset = "0x377410", VA = "0x10378010")]
		internal static void BeginContainerGUI(GUILayoutUtility.LayoutCache cache, Event evt, IMGUIContainer container)
		{
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x378F40", Offset = "0x378340", VA = "0x10378F40")]
		internal static void EndContainerGUI(Event evt, Rect layoutSize)
		{
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x378930", Offset = "0x377D30", VA = "0x10378930")]
		internal static EventBase CreateEvent(Event systemEvent)
		{
			return null;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x3782B0", Offset = "0x3776B0", VA = "0x103782B0")]
		internal static EventBase CreateEvent(Event systemEvent, EventType eventType)
		{
			return null;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00002460 File Offset: 0x00000660
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x3789A0", Offset = "0x377DA0", VA = "0x103789A0")]
		private static bool DoDispatch(BaseVisualElementPanel panel)
		{
			return default(bool);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x379150", Offset = "0x378550", VA = "0x10379150")]
		internal static void GetAllPanels(List<Panel> panels, ContextType contextType)
		{
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002478 File Offset: 0x00000678
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x3792A0", Offset = "0x3786A0", VA = "0x103792A0")]
		internal static Dictionary<int, Panel>.Enumerator GetPanelsIterator()
		{
			return default(Dictionary<int, Panel>.Enumerator);
		}

		// Token: 0x04000078 RID: 120
		[Token(Token = "0x4000078")]
		private static Stack<IMGUIContainer> s_ContainerStack;

		// Token: 0x04000079 RID: 121
		[Token(Token = "0x4000079")]
		private static Dictionary<int, Panel> s_UIElementsCache;

		// Token: 0x0400007A RID: 122
		[Token(Token = "0x400007A")]
		private static Event s_EventInstance;

		// Token: 0x0400007B RID: 123
		[Token(Token = "0x400007B")]
		internal static Color editorPlayModeTintColor;

		// Token: 0x0400007C RID: 124
		[Token(Token = "0x400007C")]
		internal static readonly string s_RepaintProfilerMarkerName;

		// Token: 0x0400007D RID: 125
		[Token(Token = "0x400007D")]
		internal static readonly string s_EventProfilerMarkerName;

		// Token: 0x0400007E RID: 126
		[Token(Token = "0x400007E")]
		private static readonly ProfilerMarker s_RepaintProfilerMarker;

		// Token: 0x0400007F RID: 127
		[Token(Token = "0x400007F")]
		private static readonly ProfilerMarker s_EventProfilerMarker;
	}
}
