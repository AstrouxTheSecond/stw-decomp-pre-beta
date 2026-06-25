using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Internal;

namespace UnityEngine
{
	// Token: 0x020000E5 RID: 229
	[Token(Token = "0x20000E5")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1DAB0", Offset = "0x1CEB0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1DAB0", Offset = "0x1CEB0")]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x1DAB0", Offset = "0x1CEB0")]
	public class TouchScreenKeyboard
	{
		// Token: 0x0600061C RID: 1564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600061C")]
		[Address(RVA = "0xCA7A70", Offset = "0xCA6E70", VA = "0x10CA7A70")]
		[FreeFunction]
		private static void Internal_Destroy(IntPtr ptr)
		{
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600061D")]
		[Address(RVA = "0xCA7890", Offset = "0xCA6C90", VA = "0x10CA7890")]
		private void Destroy()
		{
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600061E")]
		[Address(RVA = "0xCA7920", Offset = "0xCA6D20", VA = "0x10CA7920", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600061F")]
		[Address(RVA = "0xCA7D80", Offset = "0xCA7180", VA = "0x10CA7D80")]
		public TouchScreenKeyboard(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit)
		{
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00005940 File Offset: 0x00003B40
		[Token(Token = "0x6000620")]
		[Address(RVA = "0xCA7D50", Offset = "0xCA7150", VA = "0x10CA7D50")]
		[FreeFunction]
		private static IntPtr TouchScreenKeyboard_InternalConstructorHelper(ref TouchScreenKeyboard_InternalConstructorHelperArguments arguments, string text, string textPlaceholder)
		{
			return 0;
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x00005958 File Offset: 0x00003B58
		[Token(Token = "0x17000150")]
		public static bool isSupported
		{
			[Token(Token = "0x6000621")]
			[Address(RVA = "0xCA7F60", Offset = "0xCA7360", VA = "0x10CA7F60")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x00005970 File Offset: 0x00003B70
		[Token(Token = "0x17000151")]
		internal static bool disableInPlaceEditing
		{
			[Token(Token = "0x6000622")]
			[Address(RVA = "0xCA7F00", Offset = "0xCA7300", VA = "0x10CA7F00")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x00005988 File Offset: 0x00003B88
		[Token(Token = "0x17000152")]
		public static bool isInPlaceEditingAllowed
		{
			[Token(Token = "0x6000623")]
			[Address(RVA = "0xCA7F30", Offset = "0xCA7330", VA = "0x10CA7F30")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x000059A0 File Offset: 0x00003BA0
		[Token(Token = "0x17000153")]
		internal static bool isRequiredToForceOpen
		{
			[Token(Token = "0x6000624")]
			[Address(RVA = "0xCA7AA0", Offset = "0xCA6EA0", VA = "0x10CA7AA0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x000059B8 File Offset: 0x00003BB8
		[Token(Token = "0x6000625")]
		[Address(RVA = "0xCA7AA0", Offset = "0xCA6EA0", VA = "0x10CA7AA0")]
		[FreeFunction]
		private static bool IsRequiredToForceOpen()
		{
			return default(bool);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000626")]
		[Address(RVA = "0xCA7C00", Offset = "0xCA7000", VA = "0x10CA7C00")]
		public static TouchScreenKeyboard Open(string text, [Attribute(Name = "DefaultValueAttribute", RVA = "0x1DEC0", Offset = "0x1D2C0")] TouchScreenKeyboardType keyboardType, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool autocorrection, [Attribute(Name = "DefaultValueAttribute", RVA = "0x6C80", Offset = "0x6080")] bool multiline, [Attribute(Name = "DefaultValueAttribute", RVA = "0x6C80", Offset = "0x6080")] bool secure, [Attribute(Name = "DefaultValueAttribute", RVA = "0x6C80", Offset = "0x6080")] bool alert, [Attribute(Name = "DefaultValueAttribute", RVA = "0x1E0D0", Offset = "0x1D4D0")] string textPlaceholder, [Attribute(Name = "DefaultValueAttribute", RVA = "0x1E140", Offset = "0x1D540")] int characterLimit)
		{
			return null;
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000627")]
		[Address(RVA = "0xCA7AC0", Offset = "0xCA6EC0", VA = "0x10CA7AC0")]
		[ExcludeFromDocs]
		public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure)
		{
			return null;
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000629 RID: 1577 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000154")]
		public string text
		{
			[Token(Token = "0x6000628")]
			[Address(RVA = "0xCA8030", Offset = "0xCA7430", VA = "0x10CA8030")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x1E200", Offset = "0x1D600")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000629")]
			[Address(RVA = "0xCA81B0", Offset = "0xCA75B0", VA = "0x10CA81B0")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x1E2C0", Offset = "0x1D6C0")]
			set
			{
			}
		}

		// Token: 0x17000155 RID: 341
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000155")]
		public static bool hideInput
		{
			[Token(Token = "0x600062A")]
			[Address(RVA = "0xCA80C0", Offset = "0xCA74C0", VA = "0x10CA80C0")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x1E330", Offset = "0x1D730")]
			set
			{
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x000059D0 File Offset: 0x00003BD0
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000156")]
		public bool active
		{
			[Token(Token = "0x600062B")]
			[Address(RVA = "0xCA7E70", Offset = "0xCA7270", VA = "0x10CA7E70")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x1E400", Offset = "0x1D800")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600062C")]
			[Address(RVA = "0xCA8060", Offset = "0xCA7460", VA = "0x10CA8060")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x1E470", Offset = "0x1D870")]
			set
			{
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x000059E8 File Offset: 0x00003BE8
		[Token(Token = "0x17000157")]
		public TouchScreenKeyboard.Status status
		{
			[Token(Token = "0x600062D")]
			[Address(RVA = "0xCA8000", Offset = "0xCA7400", VA = "0x10CA8000")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x1E4E0", Offset = "0x1D8E0")]
			get
			{
				return TouchScreenKeyboard.Status.Visible;
			}
		}

		// Token: 0x17000158 RID: 344
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000158")]
		public int characterLimit
		{
			[Token(Token = "0x600062E")]
			[Address(RVA = "0xCA8090", Offset = "0xCA7490", VA = "0x10CA8090")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x1E5D0", Offset = "0x1D9D0")]
			set
			{
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00005A00 File Offset: 0x00003C00
		[Token(Token = "0x17000159")]
		public bool canGetSelection
		{
			[Token(Token = "0x600062F")]
			[Address(RVA = "0xCA7EA0", Offset = "0xCA72A0", VA = "0x10CA7EA0")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x1E660", Offset = "0x1DA60")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x00005A18 File Offset: 0x00003C18
		[Token(Token = "0x1700015A")]
		public bool canSetSelection
		{
			[Token(Token = "0x6000630")]
			[Address(RVA = "0xCA7ED0", Offset = "0xCA72D0", VA = "0x10CA7ED0")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x1E700", Offset = "0x1DB00")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x00005A30 File Offset: 0x00003C30
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015B")]
		public RangeInt selection
		{
			[Token(Token = "0x6000631")]
			[Address(RVA = "0xCA7FC0", Offset = "0xCA73C0", VA = "0x10CA7FC0")]
			get
			{
				return default(RangeInt);
			}
			[Token(Token = "0x6000632")]
			[Address(RVA = "0xCA80F0", Offset = "0xCA74F0", VA = "0x10CA80F0")]
			set
			{
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000633")]
		[Address(RVA = "0xCA7A40", Offset = "0xCA6E40", VA = "0x10CA7A40")]
		private static void GetSelection(out int start, out int length)
		{
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000634")]
		[Address(RVA = "0xCA7D20", Offset = "0xCA7120", VA = "0x10CA7D20")]
		private static void SetSelection(int start, int length)
		{
		}

		// Token: 0x040003AB RID: 939
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003AB")]
		[NonSerialized]
		internal IntPtr m_Ptr;

		// Token: 0x040003AC RID: 940
		[Token(Token = "0x40003AC")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static bool <disableInPlaceEditing>k__BackingField;

		// Token: 0x020000E6 RID: 230
		[Token(Token = "0x20000E6")]
		public enum Status
		{
			// Token: 0x040003AE RID: 942
			[Token(Token = "0x40003AE")]
			Visible,
			// Token: 0x040003AF RID: 943
			[Token(Token = "0x40003AF")]
			Done,
			// Token: 0x040003B0 RID: 944
			[Token(Token = "0x40003B0")]
			Canceled,
			// Token: 0x040003B1 RID: 945
			[Token(Token = "0x40003B1")]
			LostFocus
		}
	}
}
