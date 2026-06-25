using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI.CoroutineTween;

namespace UnityEngine.UI
{
	// Token: 0x02000013 RID: 19
	[Token(Token = "0x200000E")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x231B0", Offset = "0x225B0")]
	[RequireComponent(typeof(RectTransform))]
	public class Dropdown : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICancelHandler
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000015")]
		public RectTransform template
		{
			[Token(Token = "0x6000061")]
			[Address(RVA = "0x1FE1E0", Offset = "0x1FD5E0", VA = "0x101FE1E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000062")]
			[Address(RVA = "0x497600", Offset = "0x496A00", VA = "0x10497600")]
			set
			{
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000016")]
		public Text captionText
		{
			[Token(Token = "0x6000063")]
			[Address(RVA = "0x1A24C0", Offset = "0x1A18C0", VA = "0x101A24C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000064")]
			[Address(RVA = "0x497550", Offset = "0x496950", VA = "0x10497550")]
			set
			{
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000017")]
		public Image captionImage
		{
			[Token(Token = "0x6000065")]
			[Address(RVA = "0x2BA7E0", Offset = "0x2B9BE0", VA = "0x102BA7E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000066")]
			[Address(RVA = "0x497530", Offset = "0x496930", VA = "0x10497530")]
			set
			{
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000018")]
		public Text itemText
		{
			[Token(Token = "0x6000067")]
			[Address(RVA = "0x2A3120", Offset = "0x2A2520", VA = "0x102A3120")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000068")]
			[Address(RVA = "0x497590", Offset = "0x496990", VA = "0x10497590")]
			set
			{
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000019")]
		public Image itemImage
		{
			[Token(Token = "0x6000069")]
			[Address(RVA = "0x2A3110", Offset = "0x2A2510", VA = "0x102A3110")]
			get
			{
				return null;
			}
			[Token(Token = "0x600006A")]
			[Address(RVA = "0x497570", Offset = "0x496970", VA = "0x10497570")]
			set
			{
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700001A")]
		public List<Dropdown.OptionData> options
		{
			[Token(Token = "0x600006B")]
			[Address(RVA = "0x4974F0", Offset = "0x4968F0", VA = "0x104974F0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600006C")]
			[Address(RVA = "0x4975D0", Offset = "0x4969D0", VA = "0x104975D0")]
			set
			{
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700001B")]
		public Dropdown.DropdownEvent onValueChanged
		{
			[Token(Token = "0x600006D")]
			[Address(RVA = "0x2A32C0", Offset = "0x2A26C0", VA = "0x102A32C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600006E")]
			[Address(RVA = "0x4975B0", Offset = "0x4969B0", VA = "0x104975B0")]
			set
			{
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000022B0 File Offset: 0x000004B0
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700001C")]
		public float alphaFadeSpeed
		{
			[Token(Token = "0x600006F")]
			[Address(RVA = "0x4974E0", Offset = "0x4968E0", VA = "0x104974E0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000070")]
			[Address(RVA = "0x497510", Offset = "0x496910", VA = "0x10497510")]
			set
			{
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600007C RID: 124 RVA: 0x000022C8 File Offset: 0x000004C8
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700001D")]
		public int value
		{
			[Token(Token = "0x6000071")]
			[Address(RVA = "0x2A3160", Offset = "0x2A2560", VA = "0x102A3160")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000072")]
			[Address(RVA = "0x497620", Offset = "0x496A20", VA = "0x10497620")]
			set
			{
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000073")]
		[Address(RVA = "0x495D90", Offset = "0x495190", VA = "0x10495D90")]
		public void SetValueWithoutNotify(int input)
		{
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000074")]
		[Address(RVA = "0x495DB0", Offset = "0x4951B0", VA = "0x10495DB0")]
		private void Set(int value, bool sendCallback = true)
		{
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000075")]
		[Address(RVA = "0x497420", Offset = "0x496820", VA = "0x10497420")]
		protected Dropdown()
		{
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000076")]
		[Address(RVA = "0x494D70", Offset = "0x494170", VA = "0x10494D70", Slot = "4")]
		protected override void Awake()
		{
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000077")]
		[Address(RVA = "0x497360", Offset = "0x496760", VA = "0x10497360", Slot = "6")]
		protected override void Start()
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000078")]
		[Address(RVA = "0x495820", Offset = "0x494C20", VA = "0x10495820", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000079")]
		[Address(RVA = "0x495B10", Offset = "0x494F10", VA = "0x10495B10")]
		public void RefreshShownValue()
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600007A")]
		[Address(RVA = "0x4949F0", Offset = "0x493DF0", VA = "0x104949F0")]
		public void AddOptions(List<Dropdown.OptionData> options)
		{
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600007B")]
		[Address(RVA = "0x494B20", Offset = "0x493F20", VA = "0x10494B20")]
		public void AddOptions(List<string> options)
		{
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600007C")]
		[Address(RVA = "0x494A50", Offset = "0x493E50", VA = "0x10494A50")]
		public void AddOptions(List<Sprite> options)
		{
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600007D")]
		[Address(RVA = "0x494EA0", Offset = "0x4942A0", VA = "0x10494EA0")]
		public void ClearOptions()
		{
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600007E")]
		[Address(RVA = "0x495EB0", Offset = "0x4952B0", VA = "0x10495EB0")]
		private void SetupTemplate(Canvas rootCanvas)
		{
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007F")]
		[Address(RVA = "0xBDE830", Offset = "0xBDDC30", VA = "0x10BDE830")]
		private static T GetOrAddComponent<T>(GameObject go) where T : Component
		{
			return null;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000080")]
		[Address(RVA = "0x495A00", Offset = "0x494E00", VA = "0x10495A00", Slot = "42")]
		public virtual void OnPointerClick(PointerEventData eventData)
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000081")]
		[Address(RVA = "0x495A00", Offset = "0x494E00", VA = "0x10495A00", Slot = "43")]
		public virtual void OnSubmit(BaseEventData eventData)
		{
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000082")]
		[Address(RVA = "0x495800", Offset = "0x494C00", VA = "0x10495800", Slot = "44")]
		public virtual void OnCancel(BaseEventData eventData)
		{
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000083")]
		[Address(RVA = "0x496570", Offset = "0x495970", VA = "0x10496570")]
		public void Show()
		{
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000084")]
		[Address(RVA = "0x494F00", Offset = "0x494300", VA = "0x10494F00", Slot = "45")]
		protected virtual GameObject CreateBlocker(Canvas rootCanvas)
		{
			return null;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000085")]
		[Address(RVA = "0x495430", Offset = "0x494830", VA = "0x10495430", Slot = "46")]
		protected virtual void DestroyBlocker(GameObject blocker)
		{
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000086")]
		[Address(RVA = "0x495310", Offset = "0x494710", VA = "0x10495310", Slot = "47")]
		protected virtual GameObject CreateDropdownList(GameObject template)
		{
			return null;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000087")]
		[Address(RVA = "0x495480", Offset = "0x494880", VA = "0x10495480", Slot = "48")]
		protected virtual void DestroyDropdownList(GameObject dropdownList)
		{
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000088")]
		[Address(RVA = "0x495370", Offset = "0x494770", VA = "0x10495370", Slot = "49")]
		protected virtual Dropdown.DropdownItem CreateItem(Dropdown.DropdownItem itemTemplate)
		{
			return null;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000089")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "50")]
		protected virtual void DestroyItem(Dropdown.DropdownItem item)
		{
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008A")]
		[Address(RVA = "0x494780", Offset = "0x493B80", VA = "0x10494780")]
		private Dropdown.DropdownItem AddItem(Dropdown.OptionData data, bool selected, Dropdown.DropdownItem itemTemplate, List<Dropdown.DropdownItem> items)
		{
			return null;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600008B")]
		[Address(RVA = "0x494BF0", Offset = "0x493FF0", VA = "0x10494BF0")]
		private void AlphaFadeList(float duration, float alpha)
		{
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600008C")]
		[Address(RVA = "0x494C80", Offset = "0x494080", VA = "0x10494C80")]
		private void AlphaFadeList(float duration, float start, float end)
		{
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600008D")]
		[Address(RVA = "0x495CF0", Offset = "0x4950F0", VA = "0x10495CF0")]
		private void SetAlpha(float alpha)
		{
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600008E")]
		[Address(RVA = "0x4954D0", Offset = "0x4948D0", VA = "0x104954D0")]
		public void Hide()
		{
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008F")]
		[Address(RVA = "0x4953D0", Offset = "0x4947D0", VA = "0x104953D0")]
		private IEnumerator DelayedDestroyDropdownList(float delay)
		{
			return null;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000090")]
		[Address(RVA = "0x4956B0", Offset = "0x494AB0", VA = "0x104956B0")]
		private void ImmediateDestroyDropdownList()
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000091")]
		[Address(RVA = "0x495A20", Offset = "0x494E20", VA = "0x10495A20")]
		private void OnSelectItem(Toggle toggle)
		{
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000092")]
		[Address(RVA = "0x4973D0", Offset = "0x4967D0", VA = "0x104973D0")]
		static Dropdown()
		{
		}

		// Token: 0x0400003D RID: 61
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000030")]
		[SerializeField]
		private RectTransform m_Template;

		// Token: 0x0400003E RID: 62
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000031")]
		[SerializeField]
		private Text m_CaptionText;

		// Token: 0x0400003F RID: 63
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x4000032")]
		[SerializeField]
		private Image m_CaptionImage;

		// Token: 0x04000040 RID: 64
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000033")]
		[Space]
		[SerializeField]
		private Text m_ItemText;

		// Token: 0x04000041 RID: 65
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x4000034")]
		[SerializeField]
		private Image m_ItemImage;

		// Token: 0x04000042 RID: 66
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000035")]
		[Space]
		[SerializeField]
		private int m_Value;

		// Token: 0x04000043 RID: 67
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x4000036")]
		[Space]
		[SerializeField]
		private Dropdown.OptionDataList m_Options;

		// Token: 0x04000044 RID: 68
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x4000037")]
		[Space]
		[SerializeField]
		private Dropdown.DropdownEvent m_OnValueChanged;

		// Token: 0x04000045 RID: 69
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x4000038")]
		[SerializeField]
		private float m_AlphaFadeSpeed;

		// Token: 0x04000046 RID: 70
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x4000039")]
		private GameObject m_Dropdown;

		// Token: 0x04000047 RID: 71
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x400003A")]
		private GameObject m_Blocker;

		// Token: 0x04000048 RID: 72
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x400003B")]
		private List<Dropdown.DropdownItem> m_Items;

		// Token: 0x04000049 RID: 73
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x400003C")]
		private TweenRunner<FloatTween> m_AlphaTweenRunner;

		// Token: 0x0400004A RID: 74
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x400003D")]
		private bool validTemplate;

		// Token: 0x0400004B RID: 75
		[Token(Token = "0x400003E")]
		private const int kHighSortingLayer = 30000;

		// Token: 0x0400004C RID: 76
		[Token(Token = "0x400003F")]
		private static Dropdown.OptionData s_NoOptionData;

		// Token: 0x02000014 RID: 20
		[Token(Token = "0x2000079")]
		protected internal class DropdownItem : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, ICancelHandler
		{
			// Token: 0x17000020 RID: 32
			// (get) Token: 0x0600009E RID: 158 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x0600009F RID: 159 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170001AE")]
			public Text text
			{
				[Token(Token = "0x600062D")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				get
				{
					return null;
				}
				[Token(Token = "0x600062E")]
				[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
				set
				{
				}
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x060000A0 RID: 160 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x060000A1 RID: 161 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170001AF")]
			public Image image
			{
				[Token(Token = "0x600062F")]
				[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
				get
				{
					return null;
				}
				[Token(Token = "0x6000630")]
				[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
				set
				{
				}
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x060000A2 RID: 162 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x060000A3 RID: 163 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170001B0")]
			public RectTransform rectTransform
			{
				[Token(Token = "0x6000631")]
				[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
				get
				{
					return null;
				}
				[Token(Token = "0x6000632")]
				[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
				set
				{
				}
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x060000A4 RID: 164 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x060000A5 RID: 165 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170001B1")]
			public Toggle toggle
			{
				[Token(Token = "0x6000633")]
				[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
				get
				{
					return null;
				}
				[Token(Token = "0x6000634")]
				[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
				set
				{
				}
			}

			// Token: 0x060000A6 RID: 166 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000635")]
			[Address(RVA = "0x7FBC60", Offset = "0x7FB060", VA = "0x107FBC60", Slot = "6")]
			public virtual void OnPointerEnter(PointerEventData eventData)
			{
			}

			// Token: 0x060000A7 RID: 167 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000636")]
			[Address(RVA = "0x7FBBE0", Offset = "0x7FAFE0", VA = "0x107FBBE0", Slot = "7")]
			public virtual void OnCancel(BaseEventData eventData)
			{
			}

			// Token: 0x060000A8 RID: 168 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000637")]
			[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
			public DropdownItem()
			{
			}

			// Token: 0x0400004D RID: 77
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000232")]
			[SerializeField]
			private Text m_Text;

			// Token: 0x0400004E RID: 78
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000233")]
			[SerializeField]
			private Image m_Image;

			// Token: 0x0400004F RID: 79
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000234")]
			[SerializeField]
			private RectTransform m_RectTransform;

			// Token: 0x04000050 RID: 80
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000235")]
			[SerializeField]
			private Toggle m_Toggle;
		}

		// Token: 0x02000015 RID: 21
		[Token(Token = "0x200007A")]
		[Serializable]
		public class OptionData
		{
			// Token: 0x17000024 RID: 36
			// (get) Token: 0x060000A9 RID: 169 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x060000AA RID: 170 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170001B2")]
			public string text
			{
				[Token(Token = "0x6000638")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return null;
				}
				[Token(Token = "0x6000639")]
				[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
				set
				{
				}
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x060000AB RID: 171 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x060000AC RID: 172 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170001B3")]
			public Sprite image
			{
				[Token(Token = "0x600063A")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				get
				{
					return null;
				}
				[Token(Token = "0x600063B")]
				[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
				set
				{
				}
			}

			// Token: 0x060000AD RID: 173 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600063C")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public OptionData()
			{
			}

			// Token: 0x060000AE RID: 174 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600063D")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public OptionData(string text)
			{
			}

			// Token: 0x060000AF RID: 175 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600063E")]
			[Address(RVA = "0x2B2780", Offset = "0x2B1B80", VA = "0x102B2780")]
			public OptionData(Sprite image)
			{
			}

			// Token: 0x060000B0 RID: 176 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600063F")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			public OptionData(string text, Sprite image)
			{
			}

			// Token: 0x04000051 RID: 81
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000236")]
			[SerializeField]
			private string m_Text;

			// Token: 0x04000052 RID: 82
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000237")]
			[SerializeField]
			private Sprite m_Image;
		}

		// Token: 0x02000016 RID: 22
		[Token(Token = "0x200007B")]
		[Serializable]
		public class OptionDataList
		{
			// Token: 0x17000026 RID: 38
			// (get) Token: 0x060000B1 RID: 177 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x060000B2 RID: 178 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170001B4")]
			public List<Dropdown.OptionData> options
			{
				[Token(Token = "0x6000640")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return null;
				}
				[Token(Token = "0x6000641")]
				[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
				set
				{
				}
			}

			// Token: 0x060000B3 RID: 179 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000642")]
			[Address(RVA = "0x815500", Offset = "0x814900", VA = "0x10815500")]
			public OptionDataList()
			{
			}

			// Token: 0x04000053 RID: 83
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000238")]
			[SerializeField]
			private List<Dropdown.OptionData> m_Options;
		}

		// Token: 0x02000017 RID: 23
		[Token(Token = "0x200007C")]
		[Serializable]
		public class DropdownEvent : UnityEvent<int>
		{
			// Token: 0x060000B4 RID: 180 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000643")]
			[Address(RVA = "0x7FBBA0", Offset = "0x7FAFA0", VA = "0x107FBBA0")]
			public DropdownEvent()
			{
			}
		}

		// Token: 0x02000018 RID: 24
		[Token(Token = "0x200007D")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass63_0
		{
			// Token: 0x060000B5 RID: 181 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000644")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass63_0()
			{
			}

			// Token: 0x060000B6 RID: 182 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000645")]
			[Address(RVA = "0x815690", Offset = "0x814A90", VA = "0x10815690")]
			internal void <Show>b__0(bool x)
			{
			}

			// Token: 0x04000054 RID: 84
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000239")]
			public Dropdown.DropdownItem item;

			// Token: 0x04000055 RID: 85
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400023A")]
			public Dropdown <>4__this;
		}

		// Token: 0x02000019 RID: 25
		[Token(Token = "0x200007E")]
		[CompilerGenerated]
		private sealed class <DelayedDestroyDropdownList>d__75 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x060000B7 RID: 183 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000646")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <DelayedDestroyDropdownList>d__75(int <>1__state)
			{
			}

			// Token: 0x060000B8 RID: 184 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000647")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060000B9 RID: 185 RVA: 0x000022E0 File Offset: 0x000004E0
			[Token(Token = "0x6000648")]
			[Address(RVA = "0x815560", Offset = "0x814960", VA = "0x10815560", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x060000BA RID: 186 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001B5")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000649")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x060000BB RID: 187 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600064A")]
			[Address(RVA = "0x815600", Offset = "0x814A00", VA = "0x10815600", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x060000BC RID: 188 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001B6")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600064B")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000056 RID: 86
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400023B")]
			private int <>1__state;

			// Token: 0x04000057 RID: 87
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400023C")]
			private object <>2__current;

			// Token: 0x04000058 RID: 88
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400023D")]
			public float delay;

			// Token: 0x04000059 RID: 89
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400023E")]
			public Dropdown <>4__this;
		}
	}
}
