using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x0200001E RID: 30
	[Token(Token = "0x2000018")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4E10", Offset = "0x4210")]
	[RequireComponent(typeof(RectTransform))]
	public class TMP_Dropdown : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICancelHandler
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000016")]
		public RectTransform template
		{
			[Token(Token = "0x6000086")]
			[Address(RVA = "0x1FE1E0", Offset = "0x1FD5E0", VA = "0x101FE1E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000087")]
			[Address(RVA = "0x2BA920", Offset = "0x2B9D20", VA = "0x102BA920")]
			set
			{
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000017")]
		public TMP_Text captionText
		{
			[Token(Token = "0x6000088")]
			[Address(RVA = "0x1A24C0", Offset = "0x1A18C0", VA = "0x101A24C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000089")]
			[Address(RVA = "0x2BA850", Offset = "0x2B9C50", VA = "0x102BA850")]
			set
			{
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000018")]
		public Image captionImage
		{
			[Token(Token = "0x600008A")]
			[Address(RVA = "0x2BA7E0", Offset = "0x2B9BE0", VA = "0x102BA7E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600008B")]
			[Address(RVA = "0x2BA830", Offset = "0x2B9C30", VA = "0x102BA830")]
			set
			{
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000019")]
		public Graphic placeholder
		{
			[Token(Token = "0x600008C")]
			[Address(RVA = "0x2A3120", Offset = "0x2A2520", VA = "0x102A3120")]
			get
			{
				return null;
			}
			[Token(Token = "0x600008D")]
			[Address(RVA = "0x2BA900", Offset = "0x2B9D00", VA = "0x102BA900")]
			set
			{
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001A")]
		public TMP_Text itemText
		{
			[Token(Token = "0x600008E")]
			[Address(RVA = "0x2A3110", Offset = "0x2A2510", VA = "0x102A3110")]
			get
			{
				return null;
			}
			[Token(Token = "0x600008F")]
			[Address(RVA = "0x2BA890", Offset = "0x2B9C90", VA = "0x102BA890")]
			set
			{
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001B")]
		public Image itemImage
		{
			[Token(Token = "0x6000090")]
			[Address(RVA = "0x2A3160", Offset = "0x2A2560", VA = "0x102A3160")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000091")]
			[Address(RVA = "0x2BA870", Offset = "0x2B9C70", VA = "0x102BA870")]
			set
			{
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001C")]
		public List<TMP_Dropdown.OptionData> options
		{
			[Token(Token = "0x6000092")]
			[Address(RVA = "0x2BA7F0", Offset = "0x2B9BF0", VA = "0x102BA7F0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000093")]
			[Address(RVA = "0x2BA8D0", Offset = "0x2B9CD0", VA = "0x102BA8D0")]
			set
			{
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001D")]
		public TMP_Dropdown.DropdownEvent onValueChanged
		{
			[Token(Token = "0x6000094")]
			[Address(RVA = "0x2A32B0", Offset = "0x2A26B0", VA = "0x102A32B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000095")]
			[Address(RVA = "0x2BA8B0", Offset = "0x2B9CB0", VA = "0x102BA8B0")]
			set
			{
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00002508 File Offset: 0x00000708
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001E")]
		public float alphaFadeSpeed
		{
			[Token(Token = "0x6000096")]
			[Address(RVA = "0x2BA7D0", Offset = "0x2B9BD0", VA = "0x102BA7D0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000097")]
			[Address(RVA = "0x2BA810", Offset = "0x2B9C10", VA = "0x102BA810")]
			set
			{
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00002520 File Offset: 0x00000720
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001F")]
		public int value
		{
			[Token(Token = "0x6000098")]
			[Address(RVA = "0x2A32A0", Offset = "0x2A26A0", VA = "0x102A32A0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000099")]
			[Address(RVA = "0x2BA940", Offset = "0x2B9D40", VA = "0x102BA940")]
			set
			{
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x2B8FA0", Offset = "0x2B83A0", VA = "0x102B8FA0")]
		public void SetValueWithoutNotify(int input)
		{
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x2B8FC0", Offset = "0x2B83C0", VA = "0x102B8FC0")]
		private void SetValue(int value, bool sendCallback = true)
		{
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00002538 File Offset: 0x00000738
		[Token(Token = "0x17000020")]
		public bool IsExpanded
		{
			[Token(Token = "0x600009C")]
			[Address(RVA = "0x2BA770", Offset = "0x2B9B70", VA = "0x102BA770")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009D")]
		[Address(RVA = "0x2BA650", Offset = "0x2B9A50", VA = "0x102BA650")]
		protected TMP_Dropdown()
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009E")]
		[Address(RVA = "0x2B7FB0", Offset = "0x2B73B0", VA = "0x102B7FB0", Slot = "4")]
		protected override void Awake()
		{
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009F")]
		[Address(RVA = "0x2BA5E0", Offset = "0x2B99E0", VA = "0x102BA5E0", Slot = "6")]
		protected override void Start()
		{
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0x2B8AE0", Offset = "0x2B7EE0", VA = "0x102B8AE0", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0x2B8C90", Offset = "0x2B8090", VA = "0x102B8C90")]
		public void RefreshShownValue()
		{
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A2")]
		[Address(RVA = "0x2B7C30", Offset = "0x2B7030", VA = "0x102B7C30")]
		public void AddOptions(List<TMP_Dropdown.OptionData> options)
		{
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A3")]
		[Address(RVA = "0x2B7D60", Offset = "0x2B7160", VA = "0x102B7D60")]
		public void AddOptions(List<string> options)
		{
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0x2B7C90", Offset = "0x2B7090", VA = "0x102B7C90")]
		public void AddOptions(List<Sprite> options)
		{
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0x2B80E0", Offset = "0x2B74E0", VA = "0x102B80E0")]
		public void ClearOptions()
		{
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A6")]
		[Address(RVA = "0x2B9100", Offset = "0x2B8500", VA = "0x102B9100")]
		private void SetupTemplate()
		{
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000A7")]
		[Address(RVA = "0xBE2410", Offset = "0xBE1810", VA = "0x10BE2410")]
		private static T GetOrAddComponent<T>(GameObject go) where T : Component
		{
			return null;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A8")]
		[Address(RVA = "0x2B8B80", Offset = "0x2B7F80", VA = "0x102B8B80", Slot = "42")]
		public virtual void OnPointerClick(PointerEventData eventData)
		{
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0x2B8B80", Offset = "0x2B7F80", VA = "0x102B8B80", Slot = "43")]
		public virtual void OnSubmit(BaseEventData eventData)
		{
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x2B8AC0", Offset = "0x2B7EC0", VA = "0x102B8AC0", Slot = "44")]
		public virtual void OnCancel(BaseEventData eventData)
		{
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x2B97A0", Offset = "0x2B8BA0", VA = "0x102B97A0")]
		public void Show()
		{
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x2B8180", Offset = "0x2B7580", VA = "0x102B8180", Slot = "45")]
		protected virtual GameObject CreateBlocker(Canvas rootCanvas)
		{
			return null;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x2B86B0", Offset = "0x2B7AB0", VA = "0x102B86B0", Slot = "46")]
		protected virtual void DestroyBlocker(GameObject blocker)
		{
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x2B8590", Offset = "0x2B7990", VA = "0x102B8590", Slot = "47")]
		protected virtual GameObject CreateDropdownList(GameObject template)
		{
			return null;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x2B8700", Offset = "0x2B7B00", VA = "0x102B8700", Slot = "48")]
		protected virtual void DestroyDropdownList(GameObject dropdownList)
		{
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x2B85F0", Offset = "0x2B79F0", VA = "0x102B85F0", Slot = "49")]
		protected virtual TMP_Dropdown.DropdownItem CreateItem(TMP_Dropdown.DropdownItem itemTemplate)
		{
			return null;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "50")]
		protected virtual void DestroyItem(TMP_Dropdown.DropdownItem item)
		{
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x2B79C0", Offset = "0x2B6DC0", VA = "0x102B79C0")]
		private TMP_Dropdown.DropdownItem AddItem(TMP_Dropdown.OptionData data, bool selected, TMP_Dropdown.DropdownItem itemTemplate, List<TMP_Dropdown.DropdownItem> items)
		{
			return null;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0x2B7F20", Offset = "0x2B7320", VA = "0x102B7F20")]
		private void AlphaFadeList(float duration, float alpha)
		{
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x2B7E30", Offset = "0x2B7230", VA = "0x102B7E30")]
		private void AlphaFadeList(float duration, float start, float end)
		{
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0x2B8F00", Offset = "0x2B8300", VA = "0x102B8F00")]
		private void SetAlpha(float alpha)
		{
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0x2B8750", Offset = "0x2B7B50", VA = "0x102B8750")]
		public void Hide()
		{
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0x2B8650", Offset = "0x2B7A50", VA = "0x102B8650")]
		private IEnumerator DelayedDestroyDropdownList(float delay)
		{
			return null;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x2B8940", Offset = "0x2B7D40", VA = "0x102B8940")]
		private void ImmediateDestroyDropdownList()
		{
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0x2B8BA0", Offset = "0x2B7FA0", VA = "0x102B8BA0")]
		private void OnSelectItem(Toggle toggle)
		{
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0x2BA600", Offset = "0x2B9A00", VA = "0x102BA600")]
		static TMP_Dropdown()
		{
		}

		// Token: 0x0400008F RID: 143
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000074")]
		[SerializeField]
		private RectTransform m_Template;

		// Token: 0x04000090 RID: 144
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000075")]
		[SerializeField]
		private TMP_Text m_CaptionText;

		// Token: 0x04000091 RID: 145
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x4000076")]
		[SerializeField]
		private Image m_CaptionImage;

		// Token: 0x04000092 RID: 146
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000077")]
		[SerializeField]
		private Graphic m_Placeholder;

		// Token: 0x04000093 RID: 147
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x4000078")]
		[Space]
		[SerializeField]
		private TMP_Text m_ItemText;

		// Token: 0x04000094 RID: 148
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000079")]
		[SerializeField]
		private Image m_ItemImage;

		// Token: 0x04000095 RID: 149
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x400007A")]
		[Space]
		[SerializeField]
		private int m_Value;

		// Token: 0x04000096 RID: 150
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x400007B")]
		[Space]
		[SerializeField]
		private TMP_Dropdown.OptionDataList m_Options;

		// Token: 0x04000097 RID: 151
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x400007C")]
		[Space]
		[SerializeField]
		private TMP_Dropdown.DropdownEvent m_OnValueChanged;

		// Token: 0x04000098 RID: 152
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x400007D")]
		[SerializeField]
		private float m_AlphaFadeSpeed;

		// Token: 0x04000099 RID: 153
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x400007E")]
		private GameObject m_Dropdown;

		// Token: 0x0400009A RID: 154
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x400007F")]
		private GameObject m_Blocker;

		// Token: 0x0400009B RID: 155
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x4000080")]
		private List<TMP_Dropdown.DropdownItem> m_Items;

		// Token: 0x0400009C RID: 156
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x4000081")]
		private TweenRunner<FloatTween> m_AlphaTweenRunner;

		// Token: 0x0400009D RID: 157
		[FieldOffset(Offset = "0xE4")]
		[Token(Token = "0x4000082")]
		private bool validTemplate;

		// Token: 0x0400009E RID: 158
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x4000083")]
		private Coroutine m_Coroutine;

		// Token: 0x0400009F RID: 159
		[Token(Token = "0x4000084")]
		private static TMP_Dropdown.OptionData s_NoOptionData;

		// Token: 0x0200001F RID: 31
		[Token(Token = "0x200007C")]
		protected internal class DropdownItem : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, ICancelHandler
		{
			// Token: 0x17000023 RID: 35
			// (get) Token: 0x060000C3 RID: 195 RVA: 0x00002052 File Offset: 0x00000252
			// (set) Token: 0x060000C4 RID: 196 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700015D")]
			public TMP_Text text
			{
				[Token(Token = "0x60005DA")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				get
				{
					return null;
				}
				[Token(Token = "0x60005DB")]
				[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
				set
				{
				}
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x060000C5 RID: 197 RVA: 0x00002052 File Offset: 0x00000252
			// (set) Token: 0x060000C6 RID: 198 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700015E")]
			public Image image
			{
				[Token(Token = "0x60005DC")]
				[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
				get
				{
					return null;
				}
				[Token(Token = "0x60005DD")]
				[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
				set
				{
				}
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x060000C7 RID: 199 RVA: 0x00002052 File Offset: 0x00000252
			// (set) Token: 0x060000C8 RID: 200 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700015F")]
			public RectTransform rectTransform
			{
				[Token(Token = "0x60005DE")]
				[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
				get
				{
					return null;
				}
				[Token(Token = "0x60005DF")]
				[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
				set
				{
				}
			}

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x060000C9 RID: 201 RVA: 0x00002052 File Offset: 0x00000252
			// (set) Token: 0x060000CA RID: 202 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000160")]
			public Toggle toggle
			{
				[Token(Token = "0x60005E0")]
				[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
				get
				{
					return null;
				}
				[Token(Token = "0x60005E1")]
				[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
				set
				{
				}
			}

			// Token: 0x060000CB RID: 203 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005E2")]
			[Address(RVA = "0x2B0040", Offset = "0x2AF440", VA = "0x102B0040", Slot = "6")]
			public virtual void OnPointerEnter(PointerEventData eventData)
			{
			}

			// Token: 0x060000CC RID: 204 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005E3")]
			[Address(RVA = "0x2AFFC0", Offset = "0x2AF3C0", VA = "0x102AFFC0", Slot = "7")]
			public virtual void OnCancel(BaseEventData eventData)
			{
			}

			// Token: 0x060000CD RID: 205 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005E4")]
			[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
			public DropdownItem()
			{
			}

			// Token: 0x040000A0 RID: 160
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400058A")]
			[SerializeField]
			private TMP_Text m_Text;

			// Token: 0x040000A1 RID: 161
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400058B")]
			[SerializeField]
			private Image m_Image;

			// Token: 0x040000A2 RID: 162
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400058C")]
			[SerializeField]
			private RectTransform m_RectTransform;

			// Token: 0x040000A3 RID: 163
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400058D")]
			[SerializeField]
			private Toggle m_Toggle;
		}

		// Token: 0x02000020 RID: 32
		[Token(Token = "0x200007D")]
		[Serializable]
		public class OptionData
		{
			// Token: 0x17000027 RID: 39
			// (get) Token: 0x060000CE RID: 206 RVA: 0x00002052 File Offset: 0x00000252
			// (set) Token: 0x060000CF RID: 207 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000161")]
			public string text
			{
				[Token(Token = "0x60005E5")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return null;
				}
				[Token(Token = "0x60005E6")]
				[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
				set
				{
				}
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x060000D0 RID: 208 RVA: 0x00002052 File Offset: 0x00000252
			// (set) Token: 0x060000D1 RID: 209 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000162")]
			public Sprite image
			{
				[Token(Token = "0x60005E7")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				get
				{
					return null;
				}
				[Token(Token = "0x60005E8")]
				[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
				set
				{
				}
			}

			// Token: 0x060000D2 RID: 210 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005E9")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public OptionData()
			{
			}

			// Token: 0x060000D3 RID: 211 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005EA")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public OptionData(string text)
			{
			}

			// Token: 0x060000D4 RID: 212 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005EB")]
			[Address(RVA = "0x2B2780", Offset = "0x2B1B80", VA = "0x102B2780")]
			public OptionData(Sprite image)
			{
			}

			// Token: 0x060000D5 RID: 213 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005EC")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			public OptionData(string text, Sprite image)
			{
			}

			// Token: 0x040000A4 RID: 164
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400058E")]
			[SerializeField]
			private string m_Text;

			// Token: 0x040000A5 RID: 165
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400058F")]
			[SerializeField]
			private Sprite m_Image;
		}

		// Token: 0x02000021 RID: 33
		[Token(Token = "0x200007E")]
		[Serializable]
		public class OptionDataList
		{
			// Token: 0x17000029 RID: 41
			// (get) Token: 0x060000D6 RID: 214 RVA: 0x00002052 File Offset: 0x00000252
			// (set) Token: 0x060000D7 RID: 215 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000163")]
			public List<TMP_Dropdown.OptionData> options
			{
				[Token(Token = "0x60005ED")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return null;
				}
				[Token(Token = "0x60005EE")]
				[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
				set
				{
				}
			}

			// Token: 0x060000D8 RID: 216 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005EF")]
			[Address(RVA = "0x2B2720", Offset = "0x2B1B20", VA = "0x102B2720")]
			public OptionDataList()
			{
			}

			// Token: 0x040000A6 RID: 166
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000590")]
			[SerializeField]
			private List<TMP_Dropdown.OptionData> m_Options;
		}

		// Token: 0x02000022 RID: 34
		[Token(Token = "0x200007F")]
		[Serializable]
		public class DropdownEvent : UnityEvent<int>
		{
			// Token: 0x060000D9 RID: 217 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005F0")]
			[Address(RVA = "0x2AFF80", Offset = "0x2AF380", VA = "0x102AFF80")]
			public DropdownEvent()
			{
			}
		}

		// Token: 0x02000023 RID: 35
		[Token(Token = "0x2000080")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass69_0
		{
			// Token: 0x060000DA RID: 218 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005F1")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass69_0()
			{
			}

			// Token: 0x060000DB RID: 219 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005F2")]
			[Address(RVA = "0x2C2130", Offset = "0x2C1530", VA = "0x102C2130")]
			internal void <Show>b__0(bool x)
			{
			}

			// Token: 0x040000A7 RID: 167
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000591")]
			public TMP_Dropdown.DropdownItem item;

			// Token: 0x040000A8 RID: 168
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000592")]
			public TMP_Dropdown <>4__this;
		}

		// Token: 0x02000024 RID: 36
		[Token(Token = "0x2000081")]
		[CompilerGenerated]
		private sealed class <DelayedDestroyDropdownList>d__81 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x060000DC RID: 220 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005F3")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <DelayedDestroyDropdownList>d__81(int <>1__state)
			{
			}

			// Token: 0x060000DD RID: 221 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005F4")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060000DE RID: 222 RVA: 0x00002550 File Offset: 0x00000750
			[Token(Token = "0x60005F5")]
			[Address(RVA = "0x2C1F90", Offset = "0x2C1390", VA = "0x102C1F90", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x060000DF RID: 223 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000164")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x60005F6")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x060000E0 RID: 224 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005F7")]
			[Address(RVA = "0x2C2030", Offset = "0x2C1430", VA = "0x102C2030", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x060000E1 RID: 225 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000165")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60005F8")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x040000A9 RID: 169
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000593")]
			private int <>1__state;

			// Token: 0x040000AA RID: 170
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000594")]
			private object <>2__current;

			// Token: 0x040000AB RID: 171
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000595")]
			public float delay;

			// Token: 0x040000AC RID: 172
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000596")]
			public TMP_Dropdown <>4__this;
		}
	}
}
