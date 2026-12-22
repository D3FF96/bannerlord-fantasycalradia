<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Items/Item[@id='AR_aserai_armor_n' or @id='AR_aserai_armor_p' or @id='AR_monk_robe_c' or @id='AR_monk_robe_c2' or @id='AR_monk_robe_d' or @id='TV_monk_robe_b' or @id='TV_monk_robe_d']/ItemComponent/Armor">
    <xsl:copy>
      <xsl:apply-templates select="@*[name()!='has_gender_variations']" />
      <xsl:attribute name="has_gender_variations">true</xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Items/Item[@id='AR_empire_dress_armor_a' or @id='AR_huntress_armor_a' or @id='AR_huntress_armor_b' or @id='AR_huntress_armor_c' or @id='adr_leather_cuirass' or @id='adr_merc_armor' or @id='ao_mabili_hide_skirt' or @id='ao_mabili_leopard_skirt' or @id='ao_mabili_zebra_skirt']/ItemComponent/Armor">
    <xsl:copy>
      <xsl:apply-templates select="@*[name()!='has_gender_variations']" />
      <xsl:attribute name="has_gender_variations">false</xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
</xsl:stylesheet>