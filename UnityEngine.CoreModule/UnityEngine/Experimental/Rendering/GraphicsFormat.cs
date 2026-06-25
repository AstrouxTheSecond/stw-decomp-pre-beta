using System;
using Cpp2IlInjected;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000224 RID: 548
	[Token(Token = "0x2000224")]
	public enum GraphicsFormat
	{
		// Token: 0x04000683 RID: 1667
		[Token(Token = "0x4000683")]
		None,
		// Token: 0x04000684 RID: 1668
		[Token(Token = "0x4000684")]
		R8_SRGB,
		// Token: 0x04000685 RID: 1669
		[Token(Token = "0x4000685")]
		R8G8_SRGB,
		// Token: 0x04000686 RID: 1670
		[Token(Token = "0x4000686")]
		R8G8B8_SRGB,
		// Token: 0x04000687 RID: 1671
		[Token(Token = "0x4000687")]
		R8G8B8A8_SRGB,
		// Token: 0x04000688 RID: 1672
		[Token(Token = "0x4000688")]
		R8_UNorm,
		// Token: 0x04000689 RID: 1673
		[Token(Token = "0x4000689")]
		R8G8_UNorm,
		// Token: 0x0400068A RID: 1674
		[Token(Token = "0x400068A")]
		R8G8B8_UNorm,
		// Token: 0x0400068B RID: 1675
		[Token(Token = "0x400068B")]
		R8G8B8A8_UNorm,
		// Token: 0x0400068C RID: 1676
		[Token(Token = "0x400068C")]
		R8_SNorm,
		// Token: 0x0400068D RID: 1677
		[Token(Token = "0x400068D")]
		R8G8_SNorm,
		// Token: 0x0400068E RID: 1678
		[Token(Token = "0x400068E")]
		R8G8B8_SNorm,
		// Token: 0x0400068F RID: 1679
		[Token(Token = "0x400068F")]
		R8G8B8A8_SNorm,
		// Token: 0x04000690 RID: 1680
		[Token(Token = "0x4000690")]
		R8_UInt,
		// Token: 0x04000691 RID: 1681
		[Token(Token = "0x4000691")]
		R8G8_UInt,
		// Token: 0x04000692 RID: 1682
		[Token(Token = "0x4000692")]
		R8G8B8_UInt,
		// Token: 0x04000693 RID: 1683
		[Token(Token = "0x4000693")]
		R8G8B8A8_UInt,
		// Token: 0x04000694 RID: 1684
		[Token(Token = "0x4000694")]
		R8_SInt,
		// Token: 0x04000695 RID: 1685
		[Token(Token = "0x4000695")]
		R8G8_SInt,
		// Token: 0x04000696 RID: 1686
		[Token(Token = "0x4000696")]
		R8G8B8_SInt,
		// Token: 0x04000697 RID: 1687
		[Token(Token = "0x4000697")]
		R8G8B8A8_SInt,
		// Token: 0x04000698 RID: 1688
		[Token(Token = "0x4000698")]
		R16_UNorm,
		// Token: 0x04000699 RID: 1689
		[Token(Token = "0x4000699")]
		R16G16_UNorm,
		// Token: 0x0400069A RID: 1690
		[Token(Token = "0x400069A")]
		R16G16B16_UNorm,
		// Token: 0x0400069B RID: 1691
		[Token(Token = "0x400069B")]
		R16G16B16A16_UNorm,
		// Token: 0x0400069C RID: 1692
		[Token(Token = "0x400069C")]
		R16_SNorm,
		// Token: 0x0400069D RID: 1693
		[Token(Token = "0x400069D")]
		R16G16_SNorm,
		// Token: 0x0400069E RID: 1694
		[Token(Token = "0x400069E")]
		R16G16B16_SNorm,
		// Token: 0x0400069F RID: 1695
		[Token(Token = "0x400069F")]
		R16G16B16A16_SNorm,
		// Token: 0x040006A0 RID: 1696
		[Token(Token = "0x40006A0")]
		R16_UInt,
		// Token: 0x040006A1 RID: 1697
		[Token(Token = "0x40006A1")]
		R16G16_UInt,
		// Token: 0x040006A2 RID: 1698
		[Token(Token = "0x40006A2")]
		R16G16B16_UInt,
		// Token: 0x040006A3 RID: 1699
		[Token(Token = "0x40006A3")]
		R16G16B16A16_UInt,
		// Token: 0x040006A4 RID: 1700
		[Token(Token = "0x40006A4")]
		R16_SInt,
		// Token: 0x040006A5 RID: 1701
		[Token(Token = "0x40006A5")]
		R16G16_SInt,
		// Token: 0x040006A6 RID: 1702
		[Token(Token = "0x40006A6")]
		R16G16B16_SInt,
		// Token: 0x040006A7 RID: 1703
		[Token(Token = "0x40006A7")]
		R16G16B16A16_SInt,
		// Token: 0x040006A8 RID: 1704
		[Token(Token = "0x40006A8")]
		R32_UInt,
		// Token: 0x040006A9 RID: 1705
		[Token(Token = "0x40006A9")]
		R32G32_UInt,
		// Token: 0x040006AA RID: 1706
		[Token(Token = "0x40006AA")]
		R32G32B32_UInt,
		// Token: 0x040006AB RID: 1707
		[Token(Token = "0x40006AB")]
		R32G32B32A32_UInt,
		// Token: 0x040006AC RID: 1708
		[Token(Token = "0x40006AC")]
		R32_SInt,
		// Token: 0x040006AD RID: 1709
		[Token(Token = "0x40006AD")]
		R32G32_SInt,
		// Token: 0x040006AE RID: 1710
		[Token(Token = "0x40006AE")]
		R32G32B32_SInt,
		// Token: 0x040006AF RID: 1711
		[Token(Token = "0x40006AF")]
		R32G32B32A32_SInt,
		// Token: 0x040006B0 RID: 1712
		[Token(Token = "0x40006B0")]
		R16_SFloat,
		// Token: 0x040006B1 RID: 1713
		[Token(Token = "0x40006B1")]
		R16G16_SFloat,
		// Token: 0x040006B2 RID: 1714
		[Token(Token = "0x40006B2")]
		R16G16B16_SFloat,
		// Token: 0x040006B3 RID: 1715
		[Token(Token = "0x40006B3")]
		R16G16B16A16_SFloat,
		// Token: 0x040006B4 RID: 1716
		[Token(Token = "0x40006B4")]
		R32_SFloat,
		// Token: 0x040006B5 RID: 1717
		[Token(Token = "0x40006B5")]
		R32G32_SFloat,
		// Token: 0x040006B6 RID: 1718
		[Token(Token = "0x40006B6")]
		R32G32B32_SFloat,
		// Token: 0x040006B7 RID: 1719
		[Token(Token = "0x40006B7")]
		R32G32B32A32_SFloat,
		// Token: 0x040006B8 RID: 1720
		[Token(Token = "0x40006B8")]
		B8G8R8_SRGB = 56,
		// Token: 0x040006B9 RID: 1721
		[Token(Token = "0x40006B9")]
		B8G8R8A8_SRGB,
		// Token: 0x040006BA RID: 1722
		[Token(Token = "0x40006BA")]
		B8G8R8_UNorm,
		// Token: 0x040006BB RID: 1723
		[Token(Token = "0x40006BB")]
		B8G8R8A8_UNorm,
		// Token: 0x040006BC RID: 1724
		[Token(Token = "0x40006BC")]
		B8G8R8_SNorm,
		// Token: 0x040006BD RID: 1725
		[Token(Token = "0x40006BD")]
		B8G8R8A8_SNorm,
		// Token: 0x040006BE RID: 1726
		[Token(Token = "0x40006BE")]
		B8G8R8_UInt,
		// Token: 0x040006BF RID: 1727
		[Token(Token = "0x40006BF")]
		B8G8R8A8_UInt,
		// Token: 0x040006C0 RID: 1728
		[Token(Token = "0x40006C0")]
		B8G8R8_SInt,
		// Token: 0x040006C1 RID: 1729
		[Token(Token = "0x40006C1")]
		B8G8R8A8_SInt,
		// Token: 0x040006C2 RID: 1730
		[Token(Token = "0x40006C2")]
		R4G4B4A4_UNormPack16,
		// Token: 0x040006C3 RID: 1731
		[Token(Token = "0x40006C3")]
		B4G4R4A4_UNormPack16,
		// Token: 0x040006C4 RID: 1732
		[Token(Token = "0x40006C4")]
		R5G6B5_UNormPack16,
		// Token: 0x040006C5 RID: 1733
		[Token(Token = "0x40006C5")]
		B5G6R5_UNormPack16,
		// Token: 0x040006C6 RID: 1734
		[Token(Token = "0x40006C6")]
		R5G5B5A1_UNormPack16,
		// Token: 0x040006C7 RID: 1735
		[Token(Token = "0x40006C7")]
		B5G5R5A1_UNormPack16,
		// Token: 0x040006C8 RID: 1736
		[Token(Token = "0x40006C8")]
		A1R5G5B5_UNormPack16,
		// Token: 0x040006C9 RID: 1737
		[Token(Token = "0x40006C9")]
		E5B9G9R9_UFloatPack32,
		// Token: 0x040006CA RID: 1738
		[Token(Token = "0x40006CA")]
		B10G11R11_UFloatPack32,
		// Token: 0x040006CB RID: 1739
		[Token(Token = "0x40006CB")]
		A2B10G10R10_UNormPack32,
		// Token: 0x040006CC RID: 1740
		[Token(Token = "0x40006CC")]
		A2B10G10R10_UIntPack32,
		// Token: 0x040006CD RID: 1741
		[Token(Token = "0x40006CD")]
		A2B10G10R10_SIntPack32,
		// Token: 0x040006CE RID: 1742
		[Token(Token = "0x40006CE")]
		A2R10G10B10_UNormPack32,
		// Token: 0x040006CF RID: 1743
		[Token(Token = "0x40006CF")]
		A2R10G10B10_UIntPack32,
		// Token: 0x040006D0 RID: 1744
		[Token(Token = "0x40006D0")]
		A2R10G10B10_SIntPack32,
		// Token: 0x040006D1 RID: 1745
		[Token(Token = "0x40006D1")]
		A2R10G10B10_XRSRGBPack32,
		// Token: 0x040006D2 RID: 1746
		[Token(Token = "0x40006D2")]
		A2R10G10B10_XRUNormPack32,
		// Token: 0x040006D3 RID: 1747
		[Token(Token = "0x40006D3")]
		R10G10B10_XRSRGBPack32,
		// Token: 0x040006D4 RID: 1748
		[Token(Token = "0x40006D4")]
		R10G10B10_XRUNormPack32,
		// Token: 0x040006D5 RID: 1749
		[Token(Token = "0x40006D5")]
		A10R10G10B10_XRSRGBPack32,
		// Token: 0x040006D6 RID: 1750
		[Token(Token = "0x40006D6")]
		A10R10G10B10_XRUNormPack32,
		// Token: 0x040006D7 RID: 1751
		[Token(Token = "0x40006D7")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x37080", Offset = "0x36480")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x37080", Offset = "0x36480")]
		RGB_DXT1_SRGB = 96,
		// Token: 0x040006D8 RID: 1752
		[Token(Token = "0x40006D8")]
		RGBA_DXT1_SRGB = 96,
		// Token: 0x040006D9 RID: 1753
		[Token(Token = "0x40006D9")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x37190", Offset = "0x36590")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x37190", Offset = "0x36590")]
		RGB_DXT1_UNorm,
		// Token: 0x040006DA RID: 1754
		[Token(Token = "0x40006DA")]
		RGBA_DXT1_UNorm = 97,
		// Token: 0x040006DB RID: 1755
		[Token(Token = "0x40006DB")]
		RGBA_DXT3_SRGB,
		// Token: 0x040006DC RID: 1756
		[Token(Token = "0x40006DC")]
		RGBA_DXT3_UNorm,
		// Token: 0x040006DD RID: 1757
		[Token(Token = "0x40006DD")]
		RGBA_DXT5_SRGB,
		// Token: 0x040006DE RID: 1758
		[Token(Token = "0x40006DE")]
		RGBA_DXT5_UNorm,
		// Token: 0x040006DF RID: 1759
		[Token(Token = "0x40006DF")]
		R_BC4_UNorm,
		// Token: 0x040006E0 RID: 1760
		[Token(Token = "0x40006E0")]
		R_BC4_SNorm,
		// Token: 0x040006E1 RID: 1761
		[Token(Token = "0x40006E1")]
		RG_BC5_UNorm,
		// Token: 0x040006E2 RID: 1762
		[Token(Token = "0x40006E2")]
		RG_BC5_SNorm,
		// Token: 0x040006E3 RID: 1763
		[Token(Token = "0x40006E3")]
		RGB_BC6H_UFloat,
		// Token: 0x040006E4 RID: 1764
		[Token(Token = "0x40006E4")]
		RGB_BC6H_SFloat,
		// Token: 0x040006E5 RID: 1765
		[Token(Token = "0x40006E5")]
		RGBA_BC7_SRGB,
		// Token: 0x040006E6 RID: 1766
		[Token(Token = "0x40006E6")]
		RGBA_BC7_UNorm,
		// Token: 0x040006E7 RID: 1767
		[Token(Token = "0x40006E7")]
		RGB_PVRTC_2Bpp_SRGB,
		// Token: 0x040006E8 RID: 1768
		[Token(Token = "0x40006E8")]
		RGB_PVRTC_2Bpp_UNorm,
		// Token: 0x040006E9 RID: 1769
		[Token(Token = "0x40006E9")]
		RGB_PVRTC_4Bpp_SRGB,
		// Token: 0x040006EA RID: 1770
		[Token(Token = "0x40006EA")]
		RGB_PVRTC_4Bpp_UNorm,
		// Token: 0x040006EB RID: 1771
		[Token(Token = "0x40006EB")]
		RGBA_PVRTC_2Bpp_SRGB,
		// Token: 0x040006EC RID: 1772
		[Token(Token = "0x40006EC")]
		RGBA_PVRTC_2Bpp_UNorm,
		// Token: 0x040006ED RID: 1773
		[Token(Token = "0x40006ED")]
		RGBA_PVRTC_4Bpp_SRGB,
		// Token: 0x040006EE RID: 1774
		[Token(Token = "0x40006EE")]
		RGBA_PVRTC_4Bpp_UNorm,
		// Token: 0x040006EF RID: 1775
		[Token(Token = "0x40006EF")]
		RGB_ETC_UNorm,
		// Token: 0x040006F0 RID: 1776
		[Token(Token = "0x40006F0")]
		RGB_ETC2_SRGB,
		// Token: 0x040006F1 RID: 1777
		[Token(Token = "0x40006F1")]
		RGB_ETC2_UNorm,
		// Token: 0x040006F2 RID: 1778
		[Token(Token = "0x40006F2")]
		RGB_A1_ETC2_SRGB,
		// Token: 0x040006F3 RID: 1779
		[Token(Token = "0x40006F3")]
		RGB_A1_ETC2_UNorm,
		// Token: 0x040006F4 RID: 1780
		[Token(Token = "0x40006F4")]
		RGBA_ETC2_SRGB,
		// Token: 0x040006F5 RID: 1781
		[Token(Token = "0x40006F5")]
		RGBA_ETC2_UNorm,
		// Token: 0x040006F6 RID: 1782
		[Token(Token = "0x40006F6")]
		R_EAC_UNorm,
		// Token: 0x040006F7 RID: 1783
		[Token(Token = "0x40006F7")]
		R_EAC_SNorm,
		// Token: 0x040006F8 RID: 1784
		[Token(Token = "0x40006F8")]
		RG_EAC_UNorm,
		// Token: 0x040006F9 RID: 1785
		[Token(Token = "0x40006F9")]
		RG_EAC_SNorm,
		// Token: 0x040006FA RID: 1786
		[Token(Token = "0x40006FA")]
		RGBA_ASTC4X4_SRGB,
		// Token: 0x040006FB RID: 1787
		[Token(Token = "0x40006FB")]
		RGBA_ASTC4X4_UNorm,
		// Token: 0x040006FC RID: 1788
		[Token(Token = "0x40006FC")]
		RGBA_ASTC5X5_SRGB,
		// Token: 0x040006FD RID: 1789
		[Token(Token = "0x40006FD")]
		RGBA_ASTC5X5_UNorm,
		// Token: 0x040006FE RID: 1790
		[Token(Token = "0x40006FE")]
		RGBA_ASTC6X6_SRGB,
		// Token: 0x040006FF RID: 1791
		[Token(Token = "0x40006FF")]
		RGBA_ASTC6X6_UNorm,
		// Token: 0x04000700 RID: 1792
		[Token(Token = "0x4000700")]
		RGBA_ASTC8X8_SRGB,
		// Token: 0x04000701 RID: 1793
		[Token(Token = "0x4000701")]
		RGBA_ASTC8X8_UNorm,
		// Token: 0x04000702 RID: 1794
		[Token(Token = "0x4000702")]
		RGBA_ASTC10X10_SRGB,
		// Token: 0x04000703 RID: 1795
		[Token(Token = "0x4000703")]
		RGBA_ASTC10X10_UNorm,
		// Token: 0x04000704 RID: 1796
		[Token(Token = "0x4000704")]
		RGBA_ASTC12X12_SRGB,
		// Token: 0x04000705 RID: 1797
		[Token(Token = "0x4000705")]
		RGBA_ASTC12X12_UNorm
	}
}
