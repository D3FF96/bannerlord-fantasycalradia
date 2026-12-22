<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='town_B2']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_town_B2_name}Glanys-on-Tywal</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_town_B2_text}Above the dark waters of Llyn Tywal, the Battanian clans still gather for their oaths. Elven wardens of the high grove keep the paths clear, and elven bowyers and human potters share the lower market.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='castle_B7']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_castle_B7_name}Aster Watch</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_castle_B7_text}The old keep looks down on the western tracks. Elven sentries mark safe paths with alder staves and carry news of raiders back to Glanys.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='castle_B4']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_castle_B4_name}Pendraic Gate</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_castle_B4_text}This Battanian fortress guards the ascent to the northern heights. The grove's sworn spearmen train here beside the clan garrison.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='village_B2_1']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_village_B2_1_name}Claybank</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_village_B2_1_text}The clay shore of Llyn Tywal supports the potters of Glanys. Elven ferrymen keep the shallows marked while local families work the clay.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='village_B2_2']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_village_B2_2_name}Lithrig Grove</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_village_B2_2_text}The houses stand among yews at the head of the valley. The foresters season bow staves and teach the young to move quietly through the wet undergrowth.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='village_B2_3']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_village_B2_3_name}Morihig Fields</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_village_B2_3_text}The hollow opens into barley and wheat fields. Human and elven households keep the grain stores together and take turns watching the path out of the valley.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='castle_village_B7_1']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_castle_village_B7_1_name}Aster Height</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_castle_village_B7_1_text}Families of the western watch keep their homes below Aster. Young volunteers come here to pledge service before they are assigned a place in the watch.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='castle_village_B7_2']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_castle_village_B7_2_name}Imlagh Vines</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_castle_village_B7_2_text}White grape vines cover the warmer slopes of Imlagh. Barrels go down to the city, and recruits go up to Aster's drill yard.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='castle_village_B4_1']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_castle_village_B4_1_name}Old Pendraic</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_castle_village_B4_1_text}The village keeps the name of the older crossing. The houses of the pass send sons and daughters to the spear companies at the gate.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='castle_village_B4_2']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_castle_village_B4_2_name}Lindorn Spring</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_castle_village_B4_2_text}Clear water rises beneath the grove. Guides for the north road meet here, and the best among them train as archers in the sworn companies.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='town_WSE_V011_B01']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_town_WSE_V011_B01_name}Ard Caelin</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_town_WSE_V011_B01_text}The market of Ard Caelin stands on the old clan boundary. Human horse breeders from Glen Verin and the elven Root Keepers settle grazing rights and woodland passages at the same stone. Silver from Ath Daire is weighed before witnesses from both sides of the ridge.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='village_WSE_V011_B01_1']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_village_WSE_V011_B01_1_name}Glen Verin</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_village_WSE_V011_B01_1_text}In the meadows below Ard Caelin, families raise sturdy horses for the ridge paths. Elven outriders help watch the herds while human breeders teach them to pick their way across the wet stone.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='village_WSE_V011_B01_2']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_village_WSE_V011_B01_2_name}Bryn Arwyn</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_village_WSE_V011_B01_2_text}Woodcutters mark the trees they may fell with alder bands. The elven wardens reserve old stands for seed and shelter. In spring both groups mend the paths used to carry timber to Ard Caelin.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='village_WSE_V011_B01_3']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_village_WSE_V011_B01_3_name}Ath Daire</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_village_WSE_V011_B01_3_text}Miners bring ore down from the shallow workings on the ridge. Elven and human weighers take turns at the scale, and a share of each load buys timber for the next shaft.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='village_WSE_V0122_B2_4']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'text']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_village_WSE_V0122_B2_4_name}Bryn Taylo</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="text">
        <xsl:text>{=fc_battania_village_WSE_V0122_B2_4_text}The miners of Bryn Taylo sort silver ore on the bright slope above the houses. Elven guides mark the way to Glanys in the fog, and the village keeps a public set of scales at the gate.</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Settlements/Settlement[@id='hideout_forest_18']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'culture']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_battania_briar_gang_hideout}Briar Den</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="culture">
        <xsl:text>Culture.fc_battania_briar_gang</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
</xsl:stylesheet>