<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_5_11']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_5_12']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_5_3']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_5_5']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_3_17']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>beastman</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_3_21_1']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>beastman</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_3_7']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>beastman</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_3_10']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>beastman</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_2_121']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>dwarf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_2_12']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>dwarf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_2_7']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>dwarf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_2_13_2']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>dwarf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_7_27']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_northern_orc</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_7_28']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_northern_orc</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_7_16']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_northern_orc</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_7_14_2']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_northern_orc</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_K9_c1']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>goblin</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_6_13']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>goblin</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_6_10']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>goblin</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_4_181']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_high_elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_4_16_1']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_high_elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_4_141']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_high_elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_4_10']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_high_elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_411']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>dwarf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_1_2']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>dwarf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_64']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>dwarf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_75']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>orc</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_34']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>orc</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_177']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_high_elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_39']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_high_elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_30']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_high_elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_30_1']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_high_elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_25']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>lizard</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_10']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>lizard</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_155']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>lizard</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_48_1']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>lizard</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_3_22']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_amber_demon</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_3_22_2']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_amber_demon</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_A9_u']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_amber_demon</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_45_2']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_dark_elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_57_1']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_dark_elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='lord_1_46_1']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'race' and name() != 'face_mesh_cache']" />
      <xsl:attribute name="race">
        <xsl:text>fc_dark_elf</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="face_mesh_cache">
        <xsl:text>false</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='looter']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_looter}Road Scavenger</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="30" />
        <skill id="Throwing" value="25" />
        <skill id="Athletics" value="35" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='looter']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.peasant_hatchet_1_t1" />
        <equipment slot="Item1" id="Item.sling_wool" />
        <equipment slot="Item2" id="Item.sling_stoneammo" />
        <equipment slot="Body" id="Item.bandit_envelope_dress_v1" />
        <equipment slot="Leg" id="Item.wrapped_shoes" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='looter']/upgrade_targets">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
      <xsl:if test="not(upgrade_target[@id='NPCCharacter.fc_battania_human_road_bandit_2'])">
        <upgrade_target id="NPCCharacter.fc_battania_human_road_bandit_2" />
      </xsl:if>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_looter']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_looter}Road Scavenger</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="30" />
        <skill id="Throwing" value="25" />
        <skill id="Athletics" value="35" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_looter']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.peasant_hatchet_1_t1" />
        <equipment slot="Item1" id="Item.sling_wool" />
        <equipment slot="Item2" id="Item.sling_stoneammo" />
        <equipment slot="Body" id="Item.bandit_envelope_dress_v1" />
        <equipment slot="Leg" id="Item.wrapped_shoes" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_looter']/upgrade_targets">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
      <xsl:if test="not(upgrade_target[@id='NPCCharacter.fc_battania_human_road_bandit_2_female'])">
        <upgrade_target id="NPCCharacter.fc_battania_human_road_bandit_2_female" />
      </xsl:if>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='deserter']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_deserter}Runaway Spear</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Polearm" value="50" />
        <skill id="OneHanded" value="40" />
        <skill id="Athletics" value="45" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='deserter']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.eastern_spear_1_t2" />
        <equipment slot="Item1" id="Item.iron_spatha_sword_t2" />
        <equipment slot="Body" id="Item.patched_gambeson" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Cape" id="Item.scarf" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='deserter']/upgrade_targets">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
      <xsl:if test="not(upgrade_target[@id='NPCCharacter.fc_battania_human_road_bandit_3'])">
        <upgrade_target id="NPCCharacter.fc_battania_human_road_bandit_3" />
      </xsl:if>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='sea_raiders_bandit']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_sea_raiders_bandit}Wreckshore Axeman</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="55" />
        <skill id="Athletics" value="50" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='sea_raiders_bandit']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.nord_battle_axe_6_t2" />
        <equipment slot="Item1" id="Item.northern_round_shield" />
        <equipment slot="Body" id="Item.nordic_padded_cloth" />
        <equipment slot="Leg" id="Item.wrapped_shoes" />
        <equipment slot="Cape" id="Item.wolf_shoulder" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='sea_raiders_bandit']/upgrade_targets">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
      <xsl:if test="not(upgrade_target[@id='NPCCharacter.sea_raiders_raider'])">
        <upgrade_target id="NPCCharacter.sea_raiders_raider" />
      </xsl:if>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_sea_raiders_bandit']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_sea_raiders_bandit}Wreckshore Axewoman</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="55" />
        <skill id="Athletics" value="50" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_sea_raiders_bandit']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.nord_battle_axe_6_t2" />
        <equipment slot="Item1" id="Item.northern_round_shield" />
        <equipment slot="Body" id="Item.nordic_padded_cloth" />
        <equipment slot="Leg" id="Item.wrapped_shoes" />
        <equipment slot="Cape" id="Item.wolf_shoulder" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_sea_raiders_bandit']/upgrade_targets">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
      <xsl:if test="not(upgrade_target[@id='NPCCharacter.ftr_sea_raiders_raider'])">
        <upgrade_target id="NPCCharacter.ftr_sea_raiders_raider" />
      </xsl:if>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='sea_raiders_raider']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_sea_raiders_raider}Wave Reaver</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="85" />
        <skill id="Throwing" value="70" />
        <skill id="Athletics" value="65" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='sea_raiders_raider']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.nord_sword_1_t3" />
        <equipment slot="Item1" id="Item.nord_shield_tier_4_a" />
        <equipment slot="Item2" id="Item.nord_spear_javelin_1_t3" />
        <equipment slot="Body" id="Item.heavy_gambeson_armor" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Cape" id="Item.scarf" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='sea_raiders_raider']/upgrade_targets">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
      <xsl:if test="not(upgrade_target[@id='NPCCharacter.sea_raiders_chief'])">
        <upgrade_target id="NPCCharacter.sea_raiders_chief" />
      </xsl:if>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_sea_raiders_raider']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_sea_raiders_raider}Wave Reaver</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="85" />
        <skill id="Throwing" value="70" />
        <skill id="Athletics" value="65" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_sea_raiders_raider']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.nord_sword_1_t3" />
        <equipment slot="Item1" id="Item.nord_shield_tier_4_a" />
        <equipment slot="Item2" id="Item.nord_spear_javelin_1_t3" />
        <equipment slot="Body" id="Item.heavy_gambeson_armor" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Cape" id="Item.scarf" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_sea_raiders_raider']/upgrade_targets">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
      <xsl:if test="not(upgrade_target[@id='NPCCharacter.ftr_sea_raiders_chief'])">
        <upgrade_target id="NPCCharacter.ftr_sea_raiders_chief" />
      </xsl:if>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='sea_raiders_chief']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_sea_raiders_chief}Keelbreaker</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="105" />
        <skill id="Throwing" value="85" />
        <skill id="Athletics" value="75" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='sea_raiders_chief']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.nord_battle_axe_3_t4" />
        <equipment slot="Item1" id="Item.nord_shield_tier_4_a" />
        <equipment slot="Item2" id="Item.nord_throwing_axe_1_t3" />
        <equipment slot="Body" id="Item.decorated_nordic_hauberk" />
        <equipment slot="Leg" id="Item.leather_shoes" />
        <equipment slot="Cape" id="Item.wolf_shoulder" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_sea_raiders_chief']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_sea_raiders_chief}Keelbreaker</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="105" />
        <skill id="Throwing" value="85" />
        <skill id="Athletics" value="75" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_sea_raiders_chief']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.nord_battle_axe_3_t4" />
        <equipment slot="Item1" id="Item.nord_shield_tier_4_a" />
        <equipment slot="Item2" id="Item.nord_throwing_axe_1_t3" />
        <equipment slot="Body" id="Item.decorated_nordic_hauberk" />
        <equipment slot="Leg" id="Item.leather_shoes" />
        <equipment slot="Cape" id="Item.wolf_shoulder" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='sea_raiders_boss']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_sea_raiders_boss}Wreckshore Captain</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="125" />
        <skill id="Throwing" value="90" />
        <skill id="Athletics" value="85" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='sea_raiders_boss']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.nord_sword_3_t4" />
        <equipment slot="Item1" id="Item.nord_shield_tier_4_b" />
        <equipment slot="Item2" id="Item.nord_throwing_axe_1_t3" />
        <equipment slot="Body" id="Item.decorated_nordic_hauberk" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Cape" id="Item.wolf_shoulder" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_sea_raiders_boss']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_sea_raiders_boss}Wreckshore Captain</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="125" />
        <skill id="Throwing" value="90" />
        <skill id="Athletics" value="85" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_sea_raiders_boss']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.nord_sword_3_t4" />
        <equipment slot="Item1" id="Item.nord_shield_tier_4_b" />
        <equipment slot="Item2" id="Item.nord_throwing_axe_1_t3" />
        <equipment slot="Body" id="Item.decorated_nordic_hauberk" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Cape" id="Item.wolf_shoulder" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='mountain_bandits_bandit']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_mountain_bandits_bandit}Pass Footpad</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="50" />
        <skill id="Throwing" value="40" />
        <skill id="Athletics" value="50" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='mountain_bandits_bandit']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.falchion_sword_t2" />
        <equipment slot="Item1" id="Item.western_javelin_2_t3" />
        <equipment slot="Body" id="Item.patched_gambeson" />
        <equipment slot="Leg" id="Item.wrapped_shoes" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_mountain_bandits_bandit']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_mountain_bandits_bandit}Pass Footpad</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="50" />
        <skill id="Throwing" value="40" />
        <skill id="Athletics" value="50" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_mountain_bandits_bandit']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.falchion_sword_t2" />
        <equipment slot="Item1" id="Item.western_javelin_2_t3" />
        <equipment slot="Body" id="Item.patched_gambeson" />
        <equipment slot="Leg" id="Item.wrapped_shoes" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='mountain_bandits_raider']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_mountain_bandits_raider}Pass Tollguard</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Polearm" value="80" />
        <skill id="OneHanded" value="70" />
        <skill id="Athletics" value="65" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='mountain_bandits_raider']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.western_spear_4_t3" />
        <equipment slot="Item1" id="Item.old_kite_shield" />
        <equipment slot="Item2" id="Item.vlandia_axe_1_t3" />
        <equipment slot="Body" id="Item.patched_gambeson" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Head" id="Item.wrapped_headcloth" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_mountain_bandits_raider']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_mountain_bandits_raider}Pass Tollguard</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Polearm" value="80" />
        <skill id="OneHanded" value="70" />
        <skill id="Athletics" value="65" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_mountain_bandits_raider']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.western_spear_4_t3" />
        <equipment slot="Item1" id="Item.old_kite_shield" />
        <equipment slot="Item2" id="Item.vlandia_axe_1_t3" />
        <equipment slot="Body" id="Item.patched_gambeson" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Head" id="Item.wrapped_headcloth" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='mountain_bandits_chief']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_mountain_bandits_chief}High Pass Lancer</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Cavalry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Polearm" value="100" />
        <skill id="OneHanded" value="75" />
        <skill id="Riding" value="90" />
        <skill id="Athletics" value="65" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='mountain_bandits_chief']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.western_spear_4_t3" />
        <equipment slot="Item1" id="Item.vlandia_mace_1_t2" />
        <equipment slot="Item2" id="Item.old_kite_shield" />
        <equipment slot="Body" id="Item.heavy_gambeson_armor" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Cape" id="Item.scarf" />
        <equipment slot="Horse" id="Item.empire_horse" />
        <equipment slot="HorseHarness" id="Item.light_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_mountain_bandits_chief']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_mountain_bandits_chief}High Pass Lancer</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Cavalry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Polearm" value="100" />
        <skill id="OneHanded" value="75" />
        <skill id="Riding" value="90" />
        <skill id="Athletics" value="65" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_mountain_bandits_chief']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.western_spear_4_t3" />
        <equipment slot="Item1" id="Item.vlandia_mace_1_t2" />
        <equipment slot="Item2" id="Item.old_kite_shield" />
        <equipment slot="Body" id="Item.heavy_gambeson_armor" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Cape" id="Item.scarf" />
        <equipment slot="Horse" id="Item.empire_horse" />
        <equipment slot="HorseHarness" id="Item.light_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='mountain_bandits_boss']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_mountain_bandits_boss}Passbreaker</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="120" />
        <skill id="Throwing" value="85" />
        <skill id="Athletics" value="95" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='mountain_bandits_boss']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.empire_sword_4_t4" />
        <equipment slot="Item1" id="Item.old_kite_shield" />
        <equipment slot="Item2" id="Item.western_javelin_2_t3" />
        <equipment slot="Body" id="Item.heavy_gambeson_armor" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Cape" id="Item.rough_bearskin" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_mountain_bandits_boss']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_mountain_bandits_boss}Passbreaker</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="120" />
        <skill id="Throwing" value="85" />
        <skill id="Athletics" value="95" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_mountain_bandits_boss']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.empire_sword_4_t4" />
        <equipment slot="Item1" id="Item.old_kite_shield" />
        <equipment slot="Item2" id="Item.western_javelin_2_t3" />
        <equipment slot="Body" id="Item.heavy_gambeson_armor" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Cape" id="Item.rough_bearskin" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='forest_bandits_bandit']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_forest_bandits_bandit}Greenwood Poacher</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Ranged</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Bow" value="60" />
        <skill id="OneHanded" value="40" />
        <skill id="Athletics" value="60" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='forest_bandits_bandit']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.glen_ranger_bow" />
        <equipment slot="Item1" id="Item.default_arrows" />
        <equipment slot="Item2" id="Item.battania_axe_1_t2" />
        <equipment slot="Body" id="Item.battania_woodland_outfit" />
        <equipment slot="Leg" id="Item.ragged_boots" />
        <equipment slot="Cape" id="Item.battania_civil_cape" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_forest_bandits_bandit']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_forest_bandits_bandit}Greenwood Poacher</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Ranged</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Bow" value="60" />
        <skill id="OneHanded" value="40" />
        <skill id="Athletics" value="60" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_forest_bandits_bandit']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.glen_ranger_bow" />
        <equipment slot="Item1" id="Item.default_arrows" />
        <equipment slot="Item2" id="Item.battania_axe_1_t2" />
        <equipment slot="Body" id="Item.battania_woodland_outfit" />
        <equipment slot="Leg" id="Item.ragged_boots" />
        <equipment slot="Cape" id="Item.battania_civil_cape" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='forest_bandits_raider']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_forest_bandits_raider}Thicket Bow</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Ranged</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Bow" value="85" />
        <skill id="OneHanded" value="55" />
        <skill id="Athletics" value="75" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='forest_bandits_raider']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.highland_ranger_bow" />
        <equipment slot="Item1" id="Item.barbed_arrows" />
        <equipment slot="Item2" id="Item.narrow_sword_t3" />
        <equipment slot="Body" id="Item.bandit_fur_a" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Cape" id="Item.battania_civil_cape" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_forest_bandits_raider']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_forest_bandits_raider}Thicket Bow</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Ranged</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Bow" value="85" />
        <skill id="OneHanded" value="55" />
        <skill id="Athletics" value="75" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_forest_bandits_raider']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.highland_ranger_bow" />
        <equipment slot="Item1" id="Item.barbed_arrows" />
        <equipment slot="Item2" id="Item.narrow_sword_t3" />
        <equipment slot="Body" id="Item.bandit_fur_a" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Cape" id="Item.battania_civil_cape" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='forest_bandits_chief']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_forest_bandits_chief}Black Bough Longbow</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Ranged</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Bow" value="105" />
        <skill id="OneHanded" value="75" />
        <skill id="Athletics" value="90" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='forest_bandits_chief']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.lowland_longbow" />
        <equipment slot="Item1" id="Item.barbed_arrows" />
        <equipment slot="Item2" id="Item.battania_sword_2_t3" />
        <equipment slot="Body" id="Item.ranger_mail" />
        <equipment slot="Leg" id="Item.battania_woodland_boots" />
        <equipment slot="Cape" id="Item.battania_civil_cape" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_forest_bandits_chief']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_forest_bandits_chief}Black Bough Longbow</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Ranged</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Bow" value="105" />
        <skill id="OneHanded" value="75" />
        <skill id="Athletics" value="90" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_forest_bandits_chief']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.lowland_longbow" />
        <equipment slot="Item1" id="Item.barbed_arrows" />
        <equipment slot="Item2" id="Item.battania_sword_2_t3" />
        <equipment slot="Body" id="Item.ranger_mail" />
        <equipment slot="Leg" id="Item.battania_woodland_boots" />
        <equipment slot="Cape" id="Item.battania_civil_cape" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='forest_bandits_boss']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_forest_bandits_boss}Black Bough Keeper</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Ranged</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Bow" value="125" />
        <skill id="OneHanded" value="95" />
        <skill id="Athletics" value="100" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='forest_bandits_boss']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.woodland_longbow" />
        <equipment slot="Item1" id="Item.bodkin_arrows_a" />
        <equipment slot="Item2" id="Item.battania_sword_4_t4" />
        <equipment slot="Body" id="Item.battania_mercenary_armor" />
        <equipment slot="Leg" id="Item.battania_woodland_boots" />
        <equipment slot="Cape" id="Item.rough_bearskin" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_forest_bandits_boss']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_forest_bandits_boss}Black Bough Keeper</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Ranged</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Bow" value="125" />
        <skill id="OneHanded" value="95" />
        <skill id="Athletics" value="100" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_forest_bandits_boss']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.woodland_longbow" />
        <equipment slot="Item1" id="Item.bodkin_arrows_a" />
        <equipment slot="Item2" id="Item.battania_sword_4_t4" />
        <equipment slot="Body" id="Item.battania_mercenary_armor" />
        <equipment slot="Leg" id="Item.battania_woodland_boots" />
        <equipment slot="Cape" id="Item.rough_bearskin" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='desert_bandits_bandit']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_desert_bandits_bandit}Dry Well Skirmisher</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="48" />
        <skill id="Throwing" value="52" />
        <skill id="Athletics" value="50" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='desert_bandits_bandit']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.aserai_mace_1_t2" />
        <equipment slot="Item1" id="Item.sling_wool" />
        <equipment slot="Item2" id="Item.sling_stoneammo" />
        <equipment slot="Body" id="Item.desert_robe" />
        <equipment slot="Leg" id="Item.strapped_leather_boots" />
        <equipment slot="Cape" id="Item.wrapped_scarf" />
        <equipment slot="Head" id="Item.turban" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_desert_bandits_bandit']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_desert_bandits_bandit}Dry Well Skirmisher</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="48" />
        <skill id="Throwing" value="52" />
        <skill id="Athletics" value="50" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_desert_bandits_bandit']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.aserai_mace_1_t2" />
        <equipment slot="Item1" id="Item.sling_wool" />
        <equipment slot="Item2" id="Item.sling_stoneammo" />
        <equipment slot="Body" id="Item.desert_robe" />
        <equipment slot="Leg" id="Item.strapped_leather_boots" />
        <equipment slot="Cape" id="Item.wrapped_scarf" />
        <equipment slot="Head" id="Item.turban" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='desert_bandits_raider']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_desert_bandits_raider}Dune Javelin Rider</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Cavalry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="75" />
        <skill id="Throwing" value="82" />
        <skill id="Riding" value="75" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='desert_bandits_raider']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.star_falchion_sword_t3" />
        <equipment slot="Item1" id="Item.western_javelin_2_t3" />
        <equipment slot="Item2" id="Item.studded_adarga" />
        <equipment slot="Body" id="Item.desert_padded_cloth" />
        <equipment slot="Leg" id="Item.strapped_leather_boots" />
        <equipment slot="Cape" id="Item.wrapped_scarf" />
        <equipment slot="Head" id="Item.open_head_scarf" />
        <equipment slot="Horse" id="Item.aserai_horse" />
        <equipment slot="HorseHarness" id="Item.desert_cloth_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_desert_bandits_raider']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_desert_bandits_raider}Dune Javelin Rider</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Cavalry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="75" />
        <skill id="Throwing" value="82" />
        <skill id="Riding" value="75" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_desert_bandits_raider']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.star_falchion_sword_t3" />
        <equipment slot="Item1" id="Item.western_javelin_2_t3" />
        <equipment slot="Item2" id="Item.studded_adarga" />
        <equipment slot="Body" id="Item.desert_padded_cloth" />
        <equipment slot="Leg" id="Item.strapped_leather_boots" />
        <equipment slot="Cape" id="Item.wrapped_scarf" />
        <equipment slot="Head" id="Item.open_head_scarf" />
        <equipment slot="Horse" id="Item.aserai_horse" />
        <equipment slot="HorseHarness" id="Item.desert_cloth_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='desert_bandits_chief']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_desert_bandits_chief}Salt Road Lancer</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Cavalry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="85" />
        <skill id="Polearm" value="100" />
        <skill id="Riding" value="95" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='desert_bandits_chief']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.eastern_spear_4_t4" />
        <equipment slot="Item1" id="Item.desert_long_sword_t4" />
        <equipment slot="Item2" id="Item.studded_adarga" />
        <equipment slot="Body" id="Item.desert_robe_over_mail" />
        <equipment slot="Leg" id="Item.mail_chausses" />
        <equipment slot="Cape" id="Item.wrapped_scarf" />
        <equipment slot="Head" id="Item.trailed_desert_helmet" />
        <equipment slot="Horse" id="Item.t2_aserai_horse" />
        <equipment slot="HorseHarness" id="Item.desert_cloth_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_desert_bandits_chief']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_desert_bandits_chief}Salt Road Lancer</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Cavalry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="85" />
        <skill id="Polearm" value="100" />
        <skill id="Riding" value="95" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_desert_bandits_chief']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.eastern_spear_4_t4" />
        <equipment slot="Item1" id="Item.desert_long_sword_t4" />
        <equipment slot="Item2" id="Item.studded_adarga" />
        <equipment slot="Body" id="Item.desert_robe_over_mail" />
        <equipment slot="Leg" id="Item.mail_chausses" />
        <equipment slot="Cape" id="Item.wrapped_scarf" />
        <equipment slot="Head" id="Item.trailed_desert_helmet" />
        <equipment slot="Horse" id="Item.t2_aserai_horse" />
        <equipment slot="HorseHarness" id="Item.desert_cloth_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='desert_bandits_boss']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_desert_bandits_boss}Salt Road Chief</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Cavalry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="110" />
        <skill id="Polearm" value="115" />
        <skill id="Riding" value="110" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='desert_bandits_boss']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.eastern_spear_4_t4" />
        <equipment slot="Item1" id="Item.desert_long_sword_t4" />
        <equipment slot="Item2" id="Item.studded_adarga" />
        <equipment slot="Body" id="Item.desert_robe_over_mail" />
        <equipment slot="Leg" id="Item.mail_chausses" />
        <equipment slot="Cape" id="Item.wrapped_scarf" />
        <equipment slot="Head" id="Item.trailed_desert_helmet" />
        <equipment slot="Horse" id="Item.t2_aserai_horse" />
        <equipment slot="HorseHarness" id="Item.desert_cloth_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_desert_bandits_boss']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_desert_bandits_boss}Salt Road Chief</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Cavalry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="110" />
        <skill id="Polearm" value="115" />
        <skill id="Riding" value="110" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_desert_bandits_boss']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.eastern_spear_4_t4" />
        <equipment slot="Item1" id="Item.desert_long_sword_t4" />
        <equipment slot="Item2" id="Item.studded_adarga" />
        <equipment slot="Body" id="Item.desert_robe_over_mail" />
        <equipment slot="Leg" id="Item.mail_chausses" />
        <equipment slot="Cape" id="Item.wrapped_scarf" />
        <equipment slot="Head" id="Item.trailed_desert_helmet" />
        <equipment slot="Horse" id="Item.t2_aserai_horse" />
        <equipment slot="HorseHarness" id="Item.desert_cloth_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='steppe_bandits_bandit']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_steppe_bandits_bandit}Grassland Rustler</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Cavalry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Riding" value="55" />
        <skill id="OneHanded" value="50" />
        <skill id="Polearm" value="45" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='steppe_bandits_bandit']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.khuzait_mace_1_t2" />
        <equipment slot="Item1" id="Item.eastern_spear_1_t2" />
        <equipment slot="Body" id="Item.steppe_armor" />
        <equipment slot="Leg" id="Item.wrapped_shoes" />
        <equipment slot="Horse" id="Item.khuzait_horse" />
        <equipment slot="HorseHarness" id="Item.light_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_steppe_bandits_bandit']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_steppe_bandits_bandit}Grassland Rustler</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Cavalry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Riding" value="55" />
        <skill id="OneHanded" value="50" />
        <skill id="Polearm" value="45" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_steppe_bandits_bandit']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.khuzait_mace_1_t2" />
        <equipment slot="Item1" id="Item.eastern_spear_1_t2" />
        <equipment slot="Body" id="Item.steppe_armor" />
        <equipment slot="Leg" id="Item.wrapped_shoes" />
        <equipment slot="Horse" id="Item.khuzait_horse" />
        <equipment slot="HorseHarness" id="Item.light_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='steppe_bandits_raider']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_steppe_bandits_raider}Dust Bow Rider</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>HorseArcher</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Riding" value="80" />
        <skill id="Bow" value="75" />
        <skill id="OneHanded" value="60" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='steppe_bandits_raider']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.steppe_heavy_bow" />
        <equipment slot="Item1" id="Item.default_arrows" />
        <equipment slot="Item2" id="Item.broad_ild_sword_t3" />
        <equipment slot="Body" id="Item.studded_steppe_leather" />
        <equipment slot="Leg" id="Item.strapped_leather_boots" />
        <equipment slot="Head" id="Item.nomad_padded_hood" />
        <equipment slot="Horse" id="Item.khuzait_horse" />
        <equipment slot="HorseHarness" id="Item.light_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_steppe_bandits_raider']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_steppe_bandits_raider}Dust Bow Rider</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>HorseArcher</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Riding" value="80" />
        <skill id="Bow" value="75" />
        <skill id="OneHanded" value="60" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_steppe_bandits_raider']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.steppe_heavy_bow" />
        <equipment slot="Item1" id="Item.default_arrows" />
        <equipment slot="Item2" id="Item.broad_ild_sword_t3" />
        <equipment slot="Body" id="Item.studded_steppe_leather" />
        <equipment slot="Leg" id="Item.strapped_leather_boots" />
        <equipment slot="Head" id="Item.nomad_padded_hood" />
        <equipment slot="Horse" id="Item.khuzait_horse" />
        <equipment slot="HorseHarness" id="Item.light_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='steppe_bandits_chief']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_steppe_bandits_chief}Storm Herd Outrider</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>HorseArcher</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Riding" value="105" />
        <skill id="Bow" value="100" />
        <skill id="OneHanded" value="75" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='steppe_bandits_chief']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.composite_steppe_bow" />
        <equipment slot="Item1" id="Item.barbed_arrows" />
        <equipment slot="Item2" id="Item.ridged_sabre_sword_t4" />
        <equipment slot="Body" id="Item.eastern_stitched_leather_coat" />
        <equipment slot="Leg" id="Item.eastern_leather_boots" />
        <equipment slot="Cape" id="Item.eastern_studded_shoulders" />
        <equipment slot="Head" id="Item.plumed_nomad_helmet" />
        <equipment slot="Horse" id="Item.t2_khuzait_horse" />
        <equipment slot="HorseHarness" id="Item.steppe_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_steppe_bandits_chief']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_steppe_bandits_chief}Storm Herd Outrider</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>HorseArcher</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Riding" value="105" />
        <skill id="Bow" value="100" />
        <skill id="OneHanded" value="75" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_steppe_bandits_chief']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.composite_steppe_bow" />
        <equipment slot="Item1" id="Item.barbed_arrows" />
        <equipment slot="Item2" id="Item.ridged_sabre_sword_t4" />
        <equipment slot="Body" id="Item.eastern_stitched_leather_coat" />
        <equipment slot="Leg" id="Item.eastern_leather_boots" />
        <equipment slot="Cape" id="Item.eastern_studded_shoulders" />
        <equipment slot="Head" id="Item.plumed_nomad_helmet" />
        <equipment slot="Horse" id="Item.t2_khuzait_horse" />
        <equipment slot="HorseHarness" id="Item.steppe_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='steppe_bandits_boss']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_steppe_bandits_boss}Storm Herd Chief</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>HorseArcher</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Riding" value="120" />
        <skill id="Bow" value="120" />
        <skill id="OneHanded" value="95" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='steppe_bandits_boss']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.composite_steppe_bow" />
        <equipment slot="Item1" id="Item.barbed_arrows" />
        <equipment slot="Item2" id="Item.ridged_sabre_sword_t4" />
        <equipment slot="Body" id="Item.eastern_stitched_leather_coat" />
        <equipment slot="Leg" id="Item.eastern_leather_boots" />
        <equipment slot="Cape" id="Item.eastern_studded_shoulders" />
        <equipment slot="Head" id="Item.plumed_nomad_helmet" />
        <equipment slot="Horse" id="Item.t2_khuzait_horse" />
        <equipment slot="HorseHarness" id="Item.steppe_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_steppe_bandits_boss']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_steppe_bandits_boss}Storm Herd Chief</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>HorseArcher</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Riding" value="120" />
        <skill id="Bow" value="120" />
        <skill id="OneHanded" value="95" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_steppe_bandits_boss']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.composite_steppe_bow" />
        <equipment slot="Item1" id="Item.barbed_arrows" />
        <equipment slot="Item2" id="Item.ridged_sabre_sword_t4" />
        <equipment slot="Body" id="Item.eastern_stitched_leather_coat" />
        <equipment slot="Leg" id="Item.eastern_leather_boots" />
        <equipment slot="Cape" id="Item.eastern_studded_shoulders" />
        <equipment slot="Head" id="Item.plumed_nomad_helmet" />
        <equipment slot="Horse" id="Item.t2_khuzait_horse" />
        <equipment slot="HorseHarness" id="Item.steppe_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='southern_pirates_bandit']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_southern_pirates_bandit}Shoal Corsair</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="55" />
        <skill id="Throwing" value="50" />
        <skill id="Athletics" value="55" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='southern_pirates_bandit']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.pirate_sword_2" />
        <equipment slot="Item1" id="Item.western_javelin_1_t2" />
        <equipment slot="Item2" id="Item.studded_adarga" />
        <equipment slot="Body" id="Item.southern_pirate_armor" />
        <equipment slot="Leg" id="Item.strapped_leather_boots" />
        <equipment slot="Head" id="Item.southern_pirate_head" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='southern_pirates_raider']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_southern_pirates_raider}Hook Deckhand</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="80" />
        <skill id="Throwing" value="72" />
        <skill id="Athletics" value="70" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='southern_pirates_raider']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.pirate_axe" />
        <equipment slot="Item1" id="Item.western_javelin_2_t3" />
        <equipment slot="Item2" id="Item.studded_adarga" />
        <equipment slot="Body" id="Item.pirate_tier_2_body" />
        <equipment slot="Leg" id="Item.strapped_leather_boots" />
        <equipment slot="Cape" id="Item.wrapped_scarf" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='southern_pirates_chief']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_southern_pirates_chief}Saltwind Captain</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Infantry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="OneHanded" value="105" />
        <skill id="Throwing" value="90" />
        <skill id="Athletics" value="85" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='southern_pirates_chief']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.pirate_sword_4" />
        <equipment slot="Item1" id="Item.western_javelin_2_t3" />
        <equipment slot="Item2" id="Item.studded_adarga" />
        <equipment slot="Body" id="Item.bandit_hybrid_armor_a" />
        <equipment slot="Leg" id="Item.mail_chausses" />
        <equipment slot="Cape" id="Item.wrapped_scarf" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='mounted_pillager']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_mounted_pillager}Hedgeway Horse Archer</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>HorseArcher</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Bow" value="55" />
        <skill id="OneHanded" value="38" />
        <skill id="Riding" value="55" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='mounted_pillager']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.steppe_heavy_bow" />
        <equipment slot="Item1" id="Item.default_arrows" />
        <equipment slot="Item2" id="Item.iron_spatha_sword_t2" />
        <equipment slot="Body" id="Item.bandit_fur_a" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Horse" id="Item.khuzait_horse" />
        <equipment slot="HorseHarness" id="Item.light_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_mounted_pillager']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_mounted_pillager}Hedgeway Horse Archer</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>HorseArcher</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Bow" value="55" />
        <skill id="OneHanded" value="38" />
        <skill id="Riding" value="55" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_mounted_pillager']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.steppe_heavy_bow" />
        <equipment slot="Item1" id="Item.default_arrows" />
        <equipment slot="Item2" id="Item.iron_spatha_sword_t2" />
        <equipment slot="Body" id="Item.bandit_fur_a" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Horse" id="Item.khuzait_horse" />
        <equipment slot="HorseHarness" id="Item.light_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='mounted_ransacker']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_mounted_ransacker}Hedgeway Horse Thief</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Cavalry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Polearm" value="65" />
        <skill id="OneHanded" value="50" />
        <skill id="Riding" value="70" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='mounted_ransacker']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.western_spear_4_t3" />
        <equipment slot="Item1" id="Item.old_kite_shield" />
        <equipment slot="Item2" id="Item.iron_spatha_sword_t2" />
        <equipment slot="Body" id="Item.patched_gambeson" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Horse" id="Item.empire_horse" />
        <equipment slot="HorseHarness" id="Item.light_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_mounted_ransacker']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_mounted_ransacker}Hedgeway Horse Thief</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Cavalry</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Polearm" value="65" />
        <skill id="OneHanded" value="50" />
        <skill id="Riding" value="70" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_mounted_ransacker']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.western_spear_4_t3" />
        <equipment slot="Item1" id="Item.old_kite_shield" />
        <equipment slot="Item2" id="Item.iron_spatha_sword_t2" />
        <equipment slot="Body" id="Item.patched_gambeson" />
        <equipment slot="Leg" id="Item.rough_tied_boots" />
        <equipment slot="Horse" id="Item.empire_horse" />
        <equipment slot="HorseHarness" id="Item.light_harness" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='poacher']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_poacher}Unlicensed Huntsman</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Ranged</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Bow" value="55" />
        <skill id="OneHanded" value="30" />
        <skill id="Athletics" value="55" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='poacher']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.glen_ranger_bow" />
        <equipment slot="Item1" id="Item.default_arrows" />
        <equipment slot="Item2" id="Item.peasant_hatchet_1_t1" />
        <equipment slot="Body" id="Item.bandit_fur_a" />
        <equipment slot="Leg" id="Item.ragged_boots" />
        <equipment slot="Cape" id="Item.battania_civil_cape" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_poacher']">
    <xsl:copy>
      <xsl:apply-templates select="@*[name() != 'name' and name() != 'default_group']" />
      <xsl:attribute name="name">
        <xsl:text>{=fc_bandit_ftr_poacher}Unlicensed Huntress</xsl:text>
      </xsl:attribute>
      <xsl:attribute name="default_group">
        <xsl:text>Ranged</xsl:text>
      </xsl:attribute>
      <xsl:apply-templates select="node()[not(self::skills)]" />
      <skills>
        <skill id="Bow" value="55" />
        <skill id="OneHanded" value="30" />
        <skill id="Athletics" value="55" />
      </skills>
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacters/NPCCharacter[@id='ftr_poacher']/Equipments">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()[not(self::EquipmentRoster) or @civilian='true']" />
      <EquipmentRoster>
        <equipment slot="Item0" id="Item.glen_ranger_bow" />
        <equipment slot="Item1" id="Item.default_arrows" />
        <equipment slot="Item2" id="Item.peasant_hatchet_1_t1" />
        <equipment slot="Body" id="Item.bandit_fur_a" />
        <equipment slot="Leg" id="Item.ragged_boots" />
        <equipment slot="Cape" id="Item.battania_civil_cape" />
      </EquipmentRoster>
    </xsl:copy>
  </xsl:template>
</xsl:stylesheet>