using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4DC90", Offset = "0x4D090")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x4DC90", Offset = "0x4D090")]
	[StructLayout(0)]
	public sealed class Event
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000001")]
		[NativeProperty]
		public EventType rawType
		{
			[Token(Token = "0x6000001")]
			[Address(RVA = "0xB9CD90", Offset = "0xB9C190", VA = "0x10B9CD90")]
			get
			{
				return EventType.MouseDown;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00000268
		// (set) Token: 0x06000003 RID: 3 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000002")]
		[NativeProperty]
		public Vector2 mousePosition
		{
			[Token(Token = "0x6000002")]
			[Address(RVA = "0xB9CCF0", Offset = "0xB9C0F0", VA = "0x10B9CCF0")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000003")]
			[Address(RVA = "0xB9CFC0", Offset = "0xB9C3C0", VA = "0x10B9CFC0")]
			set
			{
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002080 File Offset: 0x00000280
		[Token(Token = "0x17000003")]
		[NativeProperty]
		public Vector2 delta
		{
			[Token(Token = "0x6000004")]
			[Address(RVA = "0xB9CAF0", Offset = "0xB9BEF0", VA = "0x10B9CAF0")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002098 File Offset: 0x00000298
		[Token(Token = "0x17000004")]
		[NativeProperty]
		public PointerType pointerType
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0xB9CD30", Offset = "0xB9C130", VA = "0x10B9CD30")]
			get
			{
				return PointerType.Mouse;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000020B0 File Offset: 0x000002B0
		[Token(Token = "0x17000005")]
		[NativeProperty]
		public int button
		{
			[Token(Token = "0x6000006")]
			[Address(RVA = "0xB9C970", Offset = "0xB9BD70", VA = "0x10B9C970")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000020C8 File Offset: 0x000002C8
		// (set) Token: 0x06000008 RID: 8 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000006")]
		[NativeProperty]
		public EventModifiers modifiers
		{
			[Token(Token = "0x6000007")]
			[Address(RVA = "0xB9CC90", Offset = "0xB9C090", VA = "0x10B9CC90")]
			get
			{
				return EventModifiers.None;
			}
			[Token(Token = "0x6000008")]
			[Address(RVA = "0xB9CF60", Offset = "0xB9C360", VA = "0x10B9CF60")]
			set
			{
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000020E0 File Offset: 0x000002E0
		[Token(Token = "0x17000007")]
		[NativeProperty]
		public float pressure
		{
			[Token(Token = "0x6000009")]
			[Address(RVA = "0xB9CD60", Offset = "0xB9C160", VA = "0x10B9CD60")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000020F8 File Offset: 0x000002F8
		[Token(Token = "0x17000008")]
		[NativeProperty]
		public int clickCount
		{
			[Token(Token = "0x600000A")]
			[Address(RVA = "0xB9C9D0", Offset = "0xB9BDD0", VA = "0x10B9C9D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002110 File Offset: 0x00000310
		// (set) Token: 0x0600000C RID: 12 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000009")]
		[NativeProperty]
		public char character
		{
			[Token(Token = "0x600000B")]
			[Address(RVA = "0xB9C9A0", Offset = "0xB9BDA0", VA = "0x10B9C9A0")]
			get
			{
				return '\0';
			}
			[Token(Token = "0x600000C")]
			[Address(RVA = "0xB9CE20", Offset = "0xB9C220", VA = "0x10B9CE20")]
			set
			{
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002128 File Offset: 0x00000328
		// (set) Token: 0x0600000E RID: 14 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700000A")]
		[NativeProperty]
		public KeyCode keyCode
		{
			[Token(Token = "0x600000D")]
			[Address(RVA = "0xB9CC60", Offset = "0xB9C060", VA = "0x10B9CC60")]
			get
			{
				return KeyCode.None;
			}
			[Token(Token = "0x600000E")]
			[Address(RVA = "0xB9CF30", Offset = "0xB9C330", VA = "0x10B9CF30")]
			set
			{
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002140 File Offset: 0x00000340
		// (set) Token: 0x06000010 RID: 16 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700000B")]
		[NativeProperty]
		public int displayIndex
		{
			[Token(Token = "0x600000F")]
			[Address(RVA = "0xB9CB30", Offset = "0xB9BF30", VA = "0x10B9CB30")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000010")]
			[Address(RVA = "0xB9CF00", Offset = "0xB9C300", VA = "0x10B9CF00")]
			set
			{
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002158 File Offset: 0x00000358
		// (set) Token: 0x06000012 RID: 18 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700000C")]
		public EventType type
		{
			[Token(Token = "0x6000011")]
			[Address(RVA = "0xB9CDF0", Offset = "0xB9C1F0", VA = "0x10B9CDF0")]
			[FreeFunction]
			get
			{
				return EventType.MouseDown;
			}
			[Token(Token = "0x6000012")]
			[Address(RVA = "0xB9D000", Offset = "0xB9C400", VA = "0x10B9D000")]
			[FreeFunction]
			set
			{
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000013 RID: 19 RVA: 0x0000216E File Offset: 0x0000036E
		// (set) Token: 0x06000014 RID: 20 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700000D")]
		public string commandName
		{
			[Token(Token = "0x6000013")]
			[Address(RVA = "0xB9CA00", Offset = "0xB9BE00", VA = "0x10B9CA00")]
			[FreeFunction]
			get
			{
				return null;
			}
			[Token(Token = "0x6000014")]
			[Address(RVA = "0xB9CE50", Offset = "0xB9C250", VA = "0x10B9CE50")]
			[FreeFunction]
			set
			{
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000015")]
		[Address(RVA = "0xB9ABB0", Offset = "0xB99FB0", VA = "0x10B9ABB0")]
		[NativeMethod]
		private void Internal_Use()
		{
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002174 File Offset: 0x00000374
		[Token(Token = "0x6000016")]
		[Address(RVA = "0xB9AA20", Offset = "0xB99E20", VA = "0x10B9AA20")]
		[FreeFunction]
		private static IntPtr Internal_Create(int displayIndex)
		{
			return 0;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000017")]
		[Address(RVA = "0xB9AA50", Offset = "0xB99E50", VA = "0x10B9AA50")]
		[FreeFunction]
		private static void Internal_Destroy(IntPtr ptr)
		{
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000218C File Offset: 0x0000038C
		[Token(Token = "0x6000018")]
		[Address(RVA = "0xB9A9F0", Offset = "0xB99DF0", VA = "0x10B9A9F0")]
		[FreeFunction]
		public EventType GetTypeForControl(int controlID)
		{
			return EventType.MouseDown;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000019")]
		[Address(RVA = "0xB9A5B0", Offset = "0xB999B0", VA = "0x10B9A5B0")]
		[VisibleToOtherModules]
		[FreeFunction]
		internal void CopyFromPtr(IntPtr ptr)
		{
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000021A4 File Offset: 0x000003A4
		[Token(Token = "0x600001A")]
		[Address(RVA = "0xB9BE70", Offset = "0xB9B270", VA = "0x10B9BE70")]
		public static bool PopEvent([NotNull] Event outEvent)
		{
			return default(bool);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600001B")]
		[Address(RVA = "0xB9AB80", Offset = "0xB99F80", VA = "0x10B9AB80")]
		private static void Internal_SetNativeEvent(IntPtr ptr)
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600001C")]
		[Address(RVA = "0xB9AA80", Offset = "0xB99E80", VA = "0x10B9AA80")]
		[RequiredByNativeCode]
		internal static void Internal_MakeMasterEventCurrent(int displayIndex)
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600001D")]
		[Address(RVA = "0xB9C8C0", Offset = "0xB9BCC0", VA = "0x10B9C8C0")]
		public Event()
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600001E")]
		[Address(RVA = "0xB9C900", Offset = "0xB9BD00", VA = "0x10B9C900")]
		public Event(int displayIndex)
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600001F")]
		[Address(RVA = "0xB9A7D0", Offset = "0xB99BD0", VA = "0x10B9A7D0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000020")]
		[Address(RVA = "0xB9A5E0", Offset = "0xB999E0", VA = "0x10B9A5E0")]
		[VisibleToOtherModules]
		internal void CopyFrom(Event e)
		{
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000021 RID: 33 RVA: 0x000021BC File Offset: 0x000003BC
		[Token(Token = "0x1700000E")]
		public bool shift
		{
			[Token(Token = "0x6000021")]
			[Address(RVA = "0xB9CDC0", Offset = "0xB9C1C0", VA = "0x10B9CDC0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000021D4 File Offset: 0x000003D4
		[Token(Token = "0x1700000F")]
		public bool control
		{
			[Token(Token = "0x6000022")]
			[Address(RVA = "0xB9CA60", Offset = "0xB9BE60", VA = "0x10B9CA60")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000023 RID: 35 RVA: 0x000021EC File Offset: 0x000003EC
		[Token(Token = "0x17000010")]
		public bool alt
		{
			[Token(Token = "0x6000023")]
			[Address(RVA = "0xB9C940", Offset = "0xB9BD40", VA = "0x10B9C940")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002204 File Offset: 0x00000404
		[Token(Token = "0x17000011")]
		public bool command
		{
			[Token(Token = "0x6000024")]
			[Address(RVA = "0xB9CA30", Offset = "0xB9BE30", VA = "0x10B9CA30")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000025 RID: 37 RVA: 0x0000216E File Offset: 0x0000036E
		// (set) Token: 0x06000026 RID: 38 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000012")]
		public static Event current
		{
			[Token(Token = "0x6000025")]
			[Address(RVA = "0xB9CA90", Offset = "0xB9BE90", VA = "0x10B9CA90")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000026")]
			[Address(RVA = "0xB9CE80", Offset = "0xB9C280", VA = "0x10B9CE80")]
			set
			{
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000027 RID: 39 RVA: 0x0000221C File Offset: 0x0000041C
		[Token(Token = "0x17000013")]
		public bool isKey
		{
			[Token(Token = "0x6000027")]
			[Address(RVA = "0xB9CBC0", Offset = "0xB9BFC0", VA = "0x10B9CBC0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002234 File Offset: 0x00000434
		[Token(Token = "0x17000014")]
		public bool isMouse
		{
			[Token(Token = "0x6000028")]
			[Address(RVA = "0xB9CC00", Offset = "0xB9C000", VA = "0x10B9CC00")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000029 RID: 41 RVA: 0x0000224C File Offset: 0x0000044C
		[Token(Token = "0x17000015")]
		internal bool isDirectManipulationDevice
		{
			[Token(Token = "0x6000029")]
			[Address(RVA = "0xB9CB60", Offset = "0xB9BF60", VA = "0x10B9CB60")]
			[VisibleToOtherModules]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x600002A")]
		[Address(RVA = "0xB9ABE0", Offset = "0xB99FE0", VA = "0x10B9ABE0")]
		public static Event KeyboardEvent(string key)
		{
			return null;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002264 File Offset: 0x00000464
		[Token(Token = "0x600002B")]
		[Address(RVA = "0xB9A8D0", Offset = "0xB99CD0", VA = "0x10B9A8D0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000227C File Offset: 0x0000047C
		[Token(Token = "0x600002C")]
		[Address(RVA = "0xB9A640", Offset = "0xB99A40", VA = "0x10B9A640", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x600002D")]
		[Address(RVA = "0xB9BEA0", Offset = "0xB9B2A0", VA = "0x10B9BEA0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600002E")]
		[Address(RVA = "0xB9C750", Offset = "0xB9BB50", VA = "0x10B9C750")]
		public void Use()
		{
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600002F")]
		[Address(RVA = "0xB9CCC0", Offset = "0xB9C0C0", VA = "0x10B9CCC0")]
		private void get_mousePosition_Injected(out Vector2 ret)
		{
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000030")]
		[Address(RVA = "0xB9CF90", Offset = "0xB9C390", VA = "0x10B9CF90")]
		private void set_mousePosition_Injected(ref Vector2 value)
		{
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000031")]
		[Address(RVA = "0xB9CAC0", Offset = "0xB9BEC0", VA = "0x10B9CAC0")]
		private void get_delta_Injected(out Vector2 ret)
		{
		}

		// Token: 0x04000001 RID: 1
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000001")]
		[NonSerialized]
		internal IntPtr m_Ptr;

		// Token: 0x04000002 RID: 2
		[Token(Token = "0x4000002")]
		private static Event s_Current;

		// Token: 0x04000003 RID: 3
		[Token(Token = "0x4000003")]
		private static Event s_MasterEvent;
	}
}
