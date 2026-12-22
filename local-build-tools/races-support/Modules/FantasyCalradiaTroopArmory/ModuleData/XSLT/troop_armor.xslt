<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_footman' or @id='vlandian_squire' or @id='company_of_the_boar_tier_2' or @id='vlandian_footwoman' or @id='female_company_of_the_boar_tier_2' or @id='ftr_vlandian_squire']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.aketon']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_t</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='female_eleftheroi_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.armored_baggy_trunks']/@id">
    <xsl:attribute name="id">Item.AR_empire_armor_p</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_master_archeress' or @id='ghilwoman_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.aserai_archer_armor']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='beni_zilal_tier_1' or @id='aserai_militia_archer' or @id='aserai_militia_spearman' or @id='ftr_beni_zilal_tier_1' or @id='ftr_aserai_militia_archer' or @id='ftr_aserai_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.aserai_civil_a']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_zc</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_recruit' or @id='ftr_aserai_recruit']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.aserai_civil_c']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_n</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_militia_archer' or @id='ftr_aserai_militia_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.aserai_civil_d']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_n</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_recruit' or @id='aserai_militia_archer' or @id='aserai_militia_spearman' or @id='ftr_aserai_recruit' or @id='ftr_aserai_militia_archer' or @id='ftr_aserai_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.aserai_civil_e']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_n</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_askar_mirage_eye' or @id='fc_askar_mirage_master' or @id='fc_district_oasis_a_5_m' or @id='fc_district_oasis_b_5_m' or @id='fc_district_oasis_house_a_5_m' or @id='fc_district_oasis_house_a_6_m' or @id='fc_district_oasis_house_b_5_m' or @id='fc_district_oasis_house_b_6_m' or @id='fc_district_oasis_oath_m' or @id='fc_district_oasis_oath_guard_m' or @id='fc_district_oasis_oath_keeper_m' or @id='fc_district_oasis_house_a_6_f' or @id='fc_district_oasis_house_b_6_f' or @id='fc_district_oasis_oath_guard_f' or @id='fc_district_oasis_oath_keeper_f' or @id='fc_district_amberroad_a_5_m' or @id='fc_district_amberroad_house_a_5_m' or @id='fc_district_amberroad_house_a_6_m' or @id='fc_district_amberroad_house_b_6_m' or @id='fc_district_amberroad_oath_guard_m' or @id='fc_district_amberroad_oath_keeper_m' or @id='fc_district_amberroad_b_5_f' or @id='fc_district_amberroad_house_a_6_f' or @id='fc_district_amberroad_house_b_5_f' or @id='fc_district_amberroad_house_b_6_f' or @id='fc_district_amberroad_oath_f' or @id='fc_district_amberroad_oath_guard_f' or @id='fc_district_amberroad_oath_keeper_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.aserai_full_scale_armor_on_chain']/@id">
    <xsl:attribute name="id">Item.AR_aserai_scale_armor_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_tribal_horsewoman' or @id='ftr_aserai_militia_veteran_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.aserai_horseman_armor']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_archeress' or @id='aserai_female_mameluke_cavalry' or @id='female_beni_zilal_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.aserai_robe_c_chain']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_veteran_faris' or @id='fc_askar_oasis_eye' or @id='fc_askar_oasis_javelin' or @id='fc_askar_mirage_candidate']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.aserai_scale_armor_on_chain']/@id">
    <xsl:attribute name="id">Item.AR_aserai_scale_armor_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_shoal_a_5_f' or @id='fc_district_shoal_house_a_5_f' or @id='fc_district_shoal_house_a_6_f' or @id='fc_district_shoal_house_b_6_f' or @id='fc_district_shoal_oath_guard_f' or @id='fc_district_shoal_oath_keeper_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.aserai_scale_armor_on_chain']/@id">
    <xsl:attribute name="id">Item.ao_imperial_cataphracts_lamellar</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_faris' or @id='fc_askar_well_trail_veteran' or @id='fc_askar_sand_guard' or @id='fc_district_oasis_a_4_m' or @id='fc_district_oasis_b_4_m' or @id='fc_district_oasis_house_a_4_m' or @id='fc_district_oasis_house_b_4_m' or @id='fc_district_oasis_escort_veteran_m' or @id='fc_district_oasis_outlaw_4_m' or @id='fc_district_oasis_a_4_f' or @id='fc_district_oasis_a_5_f' or @id='fc_district_oasis_b_4_f' or @id='fc_district_oasis_b_5_f' or @id='fc_district_oasis_house_a_4_f' or @id='fc_district_oasis_house_a_5_f' or @id='fc_district_oasis_house_b_4_f' or @id='fc_district_oasis_house_b_5_f' or @id='fc_district_oasis_oath_f' or @id='fc_district_oasis_escort_veteran_f' or @id='fc_district_oasis_outlaw_4_f' or @id='fc_district_amberroad_a_4_m' or @id='fc_district_amberroad_b_4_m' or @id='fc_district_amberroad_b_5_m' or @id='fc_district_amberroad_house_a_4_m' or @id='fc_district_amberroad_house_b_4_m' or @id='fc_district_amberroad_house_b_5_m' or @id='fc_district_amberroad_oath_m' or @id='fc_district_amberroad_escort_veteran_m' or @id='fc_district_amberroad_outlaw_4_m' or @id='fc_district_amberroad_a_4_f' or @id='fc_district_amberroad_a_5_f' or @id='fc_district_amberroad_b_4_f' or @id='fc_district_amberroad_house_a_4_f' or @id='fc_district_amberroad_house_a_5_f' or @id='fc_district_amberroad_house_b_4_f' or @id='fc_district_amberroad_escort_veteran_f' or @id='fc_district_amberroad_outlaw_4_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.aserai_scale_armor_on_cloth']/@id">
    <xsl:attribute name="id">Item.AR_aserai_scale_armor_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_shoal_a_4_m' or @id='fc_district_shoal_b_4_m' or @id='fc_district_shoal_b_5_m' or @id='fc_district_shoal_house_a_4_m' or @id='fc_district_shoal_house_b_4_m' or @id='fc_district_shoal_house_b_5_m' or @id='fc_district_shoal_oath_m' or @id='fc_district_shoal_escort_veteran_m' or @id='fc_district_shoal_outlaw_4_m' or @id='fc_district_shoal_a_4_f' or @id='fc_district_shoal_b_4_f' or @id='fc_district_shoal_b_5_f' or @id='fc_district_shoal_house_a_4_f' or @id='fc_district_shoal_house_b_4_f' or @id='fc_district_shoal_house_b_5_f' or @id='fc_district_shoal_oath_f' or @id='fc_district_shoal_escort_veteran_f' or @id='fc_district_shoal_outlaw_4_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.aserai_scale_armor_on_cloth']/@id">
    <xsl:attribute name="id">Item.TV_empire_armor_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='female_eleftheroi_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.baggy_trunks']/@id">
    <xsl:attribute name="id">Item.AR_empire_armor_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_cavalry' or @id='ftr_conspiracy_warworn_crossbowman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.banded_leather_over_mail']/@id">
    <xsl:attribute name="id">Item.TV_vlandia_armor_j</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_road_bandit_1_female']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.bandit_envelope_dress_v1']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_k</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='looter' or @id='ftr_looter']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.bandit_envelope_dress_v1']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_forest_bandit_3_female']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.bandit_fur_a']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_r</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='female_wolfskins_tier_2' or @id='female_wolfskins_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.bandit_fur_b']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_r</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_recruit' or @id='ftr_vlandian_recruit' or @id='ftr_vlandian_militia_archer' or @id='ftr_vlandian_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.bandit_leather_water_flask']/@id">
    <xsl:attribute name="id">Item.AR_monk_robe_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.bandit_leather_water_flask']/@id">
    <xsl:attribute name="id">Item.AR_noble_dress_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_imperial_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.bandit_leather_water_flask']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='legion_of_the_betrayed_tier_2' or @id='empire_marine_t4' or @id='female_legion_of_the_betrayed_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.basic_imperial_leather_armor']/@id">
    <xsl:attribute name="id">Item.AR_empire_armor_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_militia_archer' or @id='battanian_militia_spearman' or @id='fc_battania_elf_volunteer_female' or @id='ftr_battanian_volunteer' or @id='ftr_battanian_militia_archer' or @id='ftr_battanian_militia_spearman' or @id='ftr_armed_trader_battania']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_civil_a']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_k</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_female_woodrunner' or @id='ftr_battanian_volunteer' or @id='ftr_battanian_militia_archer' or @id='ftr_battanian_militia_spearman' or @id='ftr_armed_trader_battania']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_civil_b']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_r</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_battanian_militia_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_civil_c']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_r</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='female_eleftheroi_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_civil_c']/@id">
    <xsl:attribute name="id">Item.AR_empire_armor_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_oath_candidate_female']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_light_armor_b']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_k</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_woodrunner']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_light_armor_d']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_grove_bow_master']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_noble_armor']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_i</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_silverleaf_champion']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_noble_armor']/@id">
    <xsl:attribute name="id">Item.Tyria_armor2</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_pass_keeper' or @id='battanian_horsewoman' or @id='battanian_veteran_falxwoman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_warlord_armor']/@id">
    <xsl:attribute name="id">Item.tv_battania_warlord_armor_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_tywal_veteran']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_woodland_chainmail']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_l</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_aster_shield' or @id='fc_battania_elf_glanys_large_shield' or @id='fc_battania_elf_caravan_rider_veteran' or @id='battanian_female_picked_warrior' or @id='ftr_veteran_caravan_guard_battania']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_woodland_chainmail']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_s</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_grove_blade_dancer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_woodland_chainmail']/@id">
    <xsl:attribute name="id">Item.Sirion_armor4</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_lithrig_blade']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_woodland_chainmail']/@id">
    <xsl:attribute name="id">Item.tv_battania_armor_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_militia_veteran_spearman' or @id='fc_battania_elf_thicket_bow' or @id='fc_battania_elf_path_patrol' or @id='fc_battania_elf_tywal_thrower' or @id='fc_battania_elf_grove_fencer' or @id='fc_battania_elf_road_rider' or @id='fc_battania_elf_thorn_bow' or @id='fc_amber_demon_traveller' or @id='fc_amber_road_blade' or @id='fc_battania_human_road_bandit_2_female' or @id='fc_battania_elf_road_bandit_2_female' or @id='fc_battania_elf_forest_bandit_2_female' or @id='fc_district_woodland_thug_1_m' or @id='fc_district_woodland_thug_2_m' or @id='fc_district_woodland_thug_3_m' or @id='fc_district_woodland_thug_1_f' or @id='fc_district_woodland_thug_2_f' or @id='fc_district_woodland_thug_3_f' or @id='battanian_female_clanwarrior' or @id='battanian_female_trained_warrior' or @id='battanian_female_raider' or @id='ftr_battanian_militia_veteran_archer' or @id='ftr_battanian_militia_veteran_spearman' or @id='ftr_armed_trader_battania']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_woodland_outfit']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_r</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_road_watch']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battania_woodland_outfit']/@id">
    <xsl:attribute name="id">Item.adr_leather_cuirass</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_female_fian']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battanian_chainmail_armor_a']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_i</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_alder_arrow' or @id='battanian_female_hero' or @id='ftr_caravan_guard_battania']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battanian_chainmail_armor_b']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_i</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_female_scout' or @id='battanian_female_fian' or @id='ftr_caravan_guard_battania']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battanian_chainmail_armor_c']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_p</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_female_fian']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battanian_chainmail_armor_d']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_i</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_wolfskins_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battanian_savage_armor']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_silverleaf_warden' or @id='fc_battania_elf_silverleaf_warden_female']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battanian_scale_armor_b']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_p</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_silverleaf_blade_master']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.battanian_scale_armor_b']/@id">
    <xsl:attribute name="id">Item.Andvil_armor</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_horseman' or @id='karakhuzaits_tier_2' or @id='khuzait_horsewoman' or @id='female_karakhuzaits_tier_2' or @id='ftr_conspiracy_horse_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.belted_leather_cuirass']/@id">
    <xsl:attribute name="id">Item.ao_khuzait_leather_vest</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_levy_crossbowman' or @id='vlandian_levy_crossbowwoman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.cloth_tunic']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_i</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_champion' or @id='vlandian_female_champion' or @id='vlandian_female_banner_knight']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.coat_of_plates_over_mail']/@id">
    <xsl:attribute name="id">Item.TV_vlandia_armor_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_khuzait_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.crude_leather_armor']/@id">
    <xsl:attribute name="id">Item.TV_khuzait_armor_i</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_forest_people_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.crude_leather_armor']/@id">
    <xsl:attribute name="id">Item.ao_sturgian_leather_over_cloth</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='female_lakepike_tier_3' or @id='ftr_caravan_guard_sturgia']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.decorated_nordic_hauberk']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_armor_e</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_veteran_infantry' or @id='aserai_female_veteran_infantry']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.desert_lamellar']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_x</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_oasis_recruit_m' or @id='fc_district_oasis_thug_1_m' or @id='fc_district_oasis_recruit_f' or @id='fc_district_oasis_thug_1_f' or @id='fc_district_amberroad_recruit_m' or @id='fc_district_amberroad_thug_1_m' or @id='fc_district_amberroad_recruit_f' or @id='fc_district_amberroad_thug_1_f' or @id='aserai_tribeswoman' or @id='aserai_footwoman' or @id='female_beni_zilal_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.desert_padded_cloth']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_s</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_shoal_recruit_f' or @id='fc_district_shoal_thug_1_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.desert_padded_cloth']/@id">
    <xsl:attribute name="id">Item.AR_empire_armor_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_askar_pathwatch_recruit_female']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.desert_robe']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_n</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_female_mameluke_guard']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.desert_robe_over_mail']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ghilman_tier_3' or @id='mamluke_female_palace_guard' or @id='ghilwoman_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.desert_scale_armor']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_frost_watch_m' or @id='fc_district_frost_house_m' or @id='fc_district_frost_guard_m' or @id='fc_district_frost_a_3_m' or @id='fc_district_frost_b_3_m' or @id='fc_district_frost_escort_m' or @id='fc_district_frost_outlaw_2_m' or @id='fc_district_frost_outlaw_3_m' or @id='fc_district_frost_thug_2_m' or @id='fc_district_frost_thug_3_m' or @id='fc_district_frost_watch_f' or @id='fc_district_frost_house_f' or @id='fc_district_frost_guard_f' or @id='fc_district_frost_a_3_f' or @id='fc_district_frost_b_3_f' or @id='fc_district_frost_escort_f' or @id='fc_district_frost_outlaw_2_f' or @id='fc_district_frost_outlaw_3_f' or @id='fc_district_frost_thug_2_f' or @id='fc_district_frost_thug_3_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.double_belted_leather_armor']/@id">
    <xsl:attribute name="id">Item.ao_sturgian_leather_over_cloth</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_female_lancer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.eastern_lamellar_armor']/@id">
    <xsl:attribute name="id">Item.TV_khuzait_armor_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_veteran_caravan_guard_khuzait']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.eastern_plated_leather']/@id">
    <xsl:attribute name="id">Item.TV_khuzait_armor_u</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_aserai_youth' or @id='ftr_ghilman_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.eastern_silk_clothing']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_zc</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_conspiracy_trained_bowman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.eastern_stitched_leather_coat']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_female_spear_infantry']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.eastern_stitched_leather_coat']/@id">
    <xsl:attribute name="id">Item.TV_khuzait_armor_r</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='empire_marine_t4' or @id='imperial_female_equite' or @id='imperial_veteran_archeress' or @id='female_legion_of_the_betrayed_tier_2' or @id='ftr_conspiracy_noble_horseman' or @id='ftr_conspiracy_mounted_fighter']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.eastern_studded_leather']/@id">
    <xsl:attribute name="id">Item.AR_empire_scout_armor_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_heavy_horsewoman' or @id='ftr_caravan_guard_empire']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.empire_horseman_armor']/@id">
    <xsl:attribute name="id">Item.TV_empire_armor_p</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_infantrywoman' or @id='ftr_imperial_militia_veteran_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.empire_warrior_padded_armor_a']/@id">
    <xsl:attribute name="id">Item.AR_empire_scout_armor_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_infantrywoman' or @id='ftr_legion_of_the_betrayed_tier_1' or @id='ftr_imperial_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.empire_warrior_padded_armor_b']/@id">
    <xsl:attribute name="id">Item.AR_empire_armor_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_trained_infantrywoman' or @id='ftr_imperial_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.empire_warrior_padded_armor_c']/@id">
    <xsl:attribute name="id">Item.AR_empire_armor_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_imperial_vigla_recruit' or @id='ftr_legion_of_the_betrayed_tier_1' or @id='ftr_imperial_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.empire_warrior_padded_armor_d']/@id">
    <xsl:attribute name="id">Item.AR_empire_armor_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_imperial_militia_veteran_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.empire_warrior_padded_armor_e']/@id">
    <xsl:attribute name="id">Item.AR_empire_armor_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_legion_of_the_betrayed_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.empire_warrior_padded_armor_f']/@id">
    <xsl:attribute name="id">Item.AR_aserai_leather_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='empire_marine_t3' or @id='imperial_trained_infantrywoman' or @id='ftr_legion_of_the_betrayed_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.empire_warrior_padded_armor_g']/@id">
    <xsl:attribute name="id">Item.AR_aserai_leather_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_recruit' or @id='ftr_imperial_recruit' or @id='ftr_armed_trader_empire']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.footmans_tunic']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_female_skirmisher']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.fur_armor']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_r</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_highborn_warrior' or @id='fc_battania_elf_vale_pikeman' or @id='fc_battania_elf_grove_bow' or @id='battanian_female_highborn_warrior']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.fur_armor_with_strap']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_r</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_armed_trader_vlandia']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.gambeson_b']/@id">
    <xsl:attribute name="id">Item.mercenary_gambeson</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_knight' or @id='vlandian_female_knight']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.hauberk']/@id">
    <xsl:attribute name="id">Item.TV_vlandia_armor_h2</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_nightcourt_watch_f' or @id='fc_district_nightcourt_house_f' or @id='fc_district_nightcourt_guard_f' or @id='fc_district_nightcourt_a_3_f' or @id='fc_district_nightcourt_b_3_f' or @id='fc_district_nightcourt_escort_f' or @id='fc_district_nightcourt_outlaw_2_f' or @id='fc_district_nightcourt_outlaw_3_f' or @id='fc_district_nightcourt_thug_2_f' or @id='fc_district_nightcourt_thug_3_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.heavy_gambeson_armor_plain']/@id">
    <xsl:attribute name="id">Item.AR_empire_armor_o</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_ivory_watch_m' or @id='fc_district_ivory_house_m' or @id='fc_district_ivory_guard_m' or @id='fc_district_ivory_a_3_m' or @id='fc_district_ivory_b_3_m' or @id='fc_district_ivory_escort_m' or @id='fc_district_ivory_outlaw_2_m' or @id='fc_district_ivory_outlaw_3_m' or @id='fc_district_ivory_thug_2_m' or @id='fc_district_ivory_thug_3_m' or @id='fc_district_ivory_watch_f' or @id='fc_district_ivory_house_f' or @id='fc_district_ivory_guard_f' or @id='fc_district_ivory_a_3_f' or @id='fc_district_ivory_b_3_f' or @id='fc_district_ivory_escort_f' or @id='fc_district_ivory_outlaw_2_f' or @id='fc_district_ivory_outlaw_3_f' or @id='fc_district_ivory_thug_2_f' or @id='fc_district_ivory_thug_3_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.heavy_gambeson_armor_plain']/@id">
    <xsl:attribute name="id">Item.TV_vlandia_armor_v</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_woodswoman' or @id='ftr_sturgian_militia_veteran_archer' or @id='ftr_armed_trader_sturgia']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.heavy_nordic_tunic']/@id">
    <xsl:attribute name="id">Item.kaftan</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_militia_archer' or @id='ftr_imperial_militia_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.hemp_tunic']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_highborn_youth' or @id='fc_battania_elf_vale_huntress' or @id='fc_battania_elf_trail_sentry' or @id='ftr_battanian_highborn_youth']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.highland_cloth']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_k</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_female_legionary']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.imperial_lamellar']/@id">
    <xsl:attribute name="id">Item.ao_imperial_southern_scale_armor_over_mail</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_elite_menavliaton' or @id='imperial_female_elite_menavliaton' or @id='female_legion_of_the_betrayed_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.imperial_lamellar_over_leather']/@id">
    <xsl:attribute name="id">Item.tv_empire_armor_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_ivory_a_5_m' or @id='fc_district_ivory_house_a_5_m' or @id='fc_district_ivory_house_a_6_m' or @id='fc_district_ivory_house_b_6_m' or @id='fc_district_ivory_oath_guard_m' or @id='fc_district_ivory_oath_keeper_m' or @id='fc_district_ivory_a_5_f' or @id='fc_district_ivory_house_a_5_f' or @id='fc_district_ivory_house_a_6_f' or @id='fc_district_ivory_house_b_6_f' or @id='fc_district_ivory_oath_guard_f' or @id='fc_district_ivory_oath_keeper_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.imperial_mail_over_leather']/@id">
    <xsl:attribute name="id">Item.AP_leather_tabard_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_foundry_a_4_f' or @id='fc_district_foundry_a_5_f' or @id='fc_district_foundry_b_4_f' or @id='fc_district_foundry_house_a_4_f' or @id='fc_district_foundry_house_a_5_f' or @id='fc_district_foundry_house_b_4_f' or @id='fc_district_foundry_escort_veteran_f' or @id='fc_district_foundry_outlaw_4_f' or @id='fc_district_eastlight_a_4_f' or @id='fc_district_eastlight_a_5_f' or @id='fc_district_eastlight_b_4_f' or @id='fc_district_eastlight_house_a_4_f' or @id='fc_district_eastlight_house_a_5_f' or @id='fc_district_eastlight_house_b_4_f' or @id='fc_district_eastlight_escort_veteran_f' or @id='fc_district_eastlight_outlaw_4_f' or @id='fc_district_nightcourt_a_4_f' or @id='fc_district_nightcourt_a_5_f' or @id='fc_district_nightcourt_b_4_f' or @id='fc_district_nightcourt_b_5_f' or @id='fc_district_nightcourt_house_a_4_f' or @id='fc_district_nightcourt_house_a_5_f' or @id='fc_district_nightcourt_house_b_4_f' or @id='fc_district_nightcourt_house_b_5_f' or @id='fc_district_nightcourt_oath_f' or @id='fc_district_nightcourt_escort_veteran_f' or @id='fc_district_nightcourt_outlaw_4_f' or @id='imperial_veteran_infantrywoman' or @id='imperial_female_menavliaton' or @id='female_hidden_hand_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.imperial_mail_over_leather']/@id">
    <xsl:attribute name="id">Item.AR_empire_horseman_armor_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_legion_a_4_f' or @id='fc_district_legion_a_5_f' or @id='fc_district_legion_b_4_f' or @id='fc_district_legion_house_a_4_f' or @id='fc_district_legion_house_a_5_f' or @id='fc_district_legion_house_b_4_f' or @id='fc_district_legion_escort_veteran_f' or @id='fc_district_legion_outlaw_4_f' or @id='fc_district_nightcourt_house_a_6_f' or @id='fc_district_nightcourt_house_b_6_f' or @id='fc_district_nightcourt_oath_guard_f' or @id='fc_district_nightcourt_oath_keeper_f' or @id='ftr_conspiracy_fighter']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.imperial_mail_over_stripped_leather']/@id">
    <xsl:attribute name="id">Item.AR_empire_horseman_armor_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_foundry_watch_f' or @id='fc_district_foundry_house_f' or @id='fc_district_foundry_guard_f' or @id='fc_district_foundry_a_3_f' or @id='fc_district_foundry_b_3_f' or @id='fc_district_foundry_escort_f' or @id='fc_district_foundry_outlaw_2_f' or @id='fc_district_foundry_outlaw_3_f' or @id='fc_district_foundry_thug_2_f' or @id='fc_district_foundry_thug_3_f' or @id='fc_district_legion_watch_f' or @id='fc_district_legion_house_f' or @id='fc_district_legion_guard_f' or @id='fc_district_legion_a_3_f' or @id='fc_district_legion_b_3_f' or @id='fc_district_legion_escort_f' or @id='fc_district_legion_outlaw_2_f' or @id='fc_district_legion_outlaw_3_f' or @id='fc_district_legion_thug_2_f' or @id='fc_district_legion_thug_3_f' or @id='fc_district_eastlight_watch_f' or @id='fc_district_eastlight_house_f' or @id='fc_district_eastlight_guard_f' or @id='fc_district_eastlight_a_3_f' or @id='fc_district_eastlight_b_3_f' or @id='fc_district_eastlight_escort_f' or @id='fc_district_eastlight_outlaw_2_f' or @id='fc_district_eastlight_outlaw_3_f' or @id='fc_district_eastlight_thug_2_f' or @id='fc_district_eastlight_thug_3_f' or @id='female_bucellarii' or @id='imperial_crossbowwoman' or @id='imperial_sergeant_crossbowwoman' or @id='female_hidden_hand_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.imperial_mail_vest']/@id">
    <xsl:attribute name="id">Item.TV_empire_armor_p</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_trained_archeress']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.imperial_padded_cloth']/@id">
    <xsl:attribute name="id">Item.AR_empire_armor_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_foundry_recruit_m' or @id='fc_district_foundry_thug_1_m' or @id='fc_district_foundry_recruit_f' or @id='fc_district_foundry_thug_1_f' or @id='fc_district_legion_recruit_m' or @id='fc_district_legion_thug_1_m' or @id='fc_district_legion_recruit_f' or @id='fc_district_legion_thug_1_f' or @id='fc_district_eastlight_recruit_m' or @id='fc_district_eastlight_thug_1_m' or @id='fc_district_eastlight_recruit_f' or @id='fc_district_eastlight_thug_1_f' or @id='fc_district_nightcourt_recruit_m' or @id='fc_district_nightcourt_thug_1_m' or @id='fc_district_nightcourt_recruit_f' or @id='fc_district_nightcourt_thug_1_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.imperial_robes']/@id">
    <xsl:attribute name="id">Item.AR_empire_armor_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_foundry_b_5_f' or @id='fc_district_foundry_house_a_6_f' or @id='fc_district_foundry_house_b_5_f' or @id='fc_district_foundry_house_b_6_f' or @id='fc_district_foundry_oath_f' or @id='fc_district_foundry_oath_guard_f' or @id='fc_district_foundry_oath_keeper_f' or @id='fc_district_legion_b_5_f' or @id='fc_district_legion_house_a_6_f' or @id='fc_district_legion_house_b_5_f' or @id='fc_district_legion_house_b_6_f' or @id='fc_district_legion_oath_f' or @id='fc_district_legion_oath_guard_f' or @id='fc_district_legion_oath_keeper_f' or @id='fc_district_eastlight_b_5_f' or @id='fc_district_eastlight_house_a_6_f' or @id='fc_district_eastlight_house_b_5_f' or @id='fc_district_eastlight_house_b_6_f' or @id='fc_district_eastlight_oath_f' or @id='fc_district_eastlight_oath_guard_f' or @id='fc_district_eastlight_oath_keeper_f' or @id='imperial_female_elite_cataphract' or @id='imperial_female_legionary']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.imperial_scale_armor']/@id">
    <xsl:attribute name="id">Item.ao_imperial_cataphracts_lamellar</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_aserai_youth']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.khuzait_belt_leather']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_zc</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_footman' or @id='khuzait_noble_son' or @id='khuzait_footwoman' or @id='khuzait_noble_daughter' or @id='ftr_armed_trader_khuzait']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.khuzait_belt_leather']/@id">
    <xsl:attribute name="id">Item.DZ_khuzait_armor_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_noble_son' or @id='fc_district_steppe_recruit_m' or @id='fc_district_steppe_thug_1_m' or @id='fc_district_steppe_recruit_f' or @id='fc_district_steppe_thug_1_f' or @id='khuzait_noble_daughter']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.khuzait_civil_coat']/@id">
    <xsl:attribute name="id">Item.DZ_khuzait_armor_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_nomad' or @id='khuzait_noble_son' or @id='khuzait_militia_archer' or @id='khuzait_militia_spearman' or @id='fc_district_steppe_watch_m' or @id='fc_district_steppe_house_m' or @id='fc_district_steppe_guard_m' or @id='fc_district_steppe_a_3_m' or @id='fc_district_steppe_b_3_m' or @id='fc_district_steppe_escort_m' or @id='fc_district_steppe_outlaw_2_m' or @id='fc_district_steppe_outlaw_3_m' or @id='fc_district_steppe_thug_2_m' or @id='fc_district_steppe_thug_3_m' or @id='fc_district_steppe_watch_f' or @id='fc_district_steppe_house_f' or @id='fc_district_steppe_guard_f' or @id='fc_district_steppe_a_3_f' or @id='fc_district_steppe_b_3_f' or @id='fc_district_steppe_escort_f' or @id='fc_district_steppe_outlaw_2_f' or @id='fc_district_steppe_outlaw_3_f' or @id='fc_district_steppe_thug_2_f' or @id='fc_district_steppe_thug_3_f' or @id='khuzait_female_tribal_warrior' or @id='khuzait_noble_daughter' or @id='ftr_khuzait_nomad' or @id='ftr_khuzait_militia_archer' or @id='ftr_khuzait_militia_spearman' or @id='ftr_armed_trader_khuzait']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.khuzait_civil_coat_b']/@id">
    <xsl:attribute name="id">Item.DZ_khuzait_armor_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_female_tribal_warrior' or @id='khuzait_spearwoman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.khuzait_fortified_armor']/@id">
    <xsl:attribute name="id">Item.ao_durkhan_chestplate</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_kheshig' or @id='khuzait_female_kheshig']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.khuzait_lamellar_strapped']/@id">
    <xsl:attribute name="id">Item.TV_khuzait_armor_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_steppe_a_4_f' or @id='fc_district_steppe_a_5_f' or @id='fc_district_steppe_b_4_f' or @id='fc_district_steppe_house_a_4_f' or @id='fc_district_steppe_house_a_5_f' or @id='fc_district_steppe_house_b_4_f' or @id='fc_district_steppe_escort_veteran_f' or @id='fc_district_steppe_outlaw_4_f' or @id='khuzait_hunteress' or @id='khuzait_female_raider' or @id='khuzait_female_qanqli' or @id='ftr_khuzait_militia_veteran_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.khuzait_sturdy_armor']/@id">
    <xsl:attribute name="id">Item.ao_durkhan_chestplate</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_conspiracy_knight']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.lamellar_with_scale_skirt']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_scale_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_female_cataphract' or @id='imperial_female_legionary']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.lamellar_with_scale_skirt']/@id">
    <xsl:attribute name="id">Item.TV_empire_armor_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_company_of_the_boar_tier_1' or @id='ftr_armed_trader_vlandia']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.layered_leather_tunic']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_m</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='jawwal_tier_3' or @id='female_jawwal_tier_3' or @id='ftr_aserai_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.layered_robe']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_n</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_tyal_forge_skirmisher' or @id='fc_district_forge_a_4_f' or @id='fc_district_forge_a_5_f' or @id='fc_district_forge_b_4_f' or @id='fc_district_forge_house_a_4_f' or @id='fc_district_forge_house_a_5_f' or @id='fc_district_forge_house_b_4_f' or @id='fc_district_forge_escort_veteran_f' or @id='fc_district_forge_outlaw_4_f' or @id='sturgian_female_soldier']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.leather_and_iron_plate_armor']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_armor_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='female_brotherhood_of_woods_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.leather_and_iron_plate_armor']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_q2</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_crossbowwoman' or @id='ftr_vlandian_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.leather_coat']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_m</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='brotherhood_of_woods_tier_1' or @id='ftr_brotherhood_of_woods_tier_1' or @id='ftr_vlandian_militia_veteran_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.leather_coat_over_cloth']/@id">
    <xsl:attribute name="id">Item.DZ_vlandia_armor_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_spear_infantry' or @id='khuzait_torguud' or @id='khuzait_marksman' or @id='khuzait_archeress' or @id='khuzait_horse_archeress' or @id='khuzait_female_torguud']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.leather_lamellar_armor']/@id">
    <xsl:attribute name="id">Item.TV_khuzait_armor_t</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_hardened_crossbowman' or @id='vlandian_hardened_crossbowwoman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.leather_scale_armor']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_leather_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='female_forest_people_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.leather_scale_armor']/@id">
    <xsl:attribute name="id">Item.ao_sturgian_leather_over_cloth</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_askar_sand_runner' or @id='fc_district_oasis_watch_m' or @id='fc_district_oasis_house_m' or @id='fc_district_oasis_guard_m' or @id='fc_district_oasis_a_3_m' or @id='fc_district_oasis_b_3_m' or @id='fc_district_oasis_escort_m' or @id='fc_district_oasis_outlaw_2_m' or @id='fc_district_oasis_outlaw_3_m' or @id='fc_district_oasis_thug_2_m' or @id='fc_district_oasis_thug_3_m' or @id='fc_district_oasis_watch_f' or @id='fc_district_oasis_house_f' or @id='fc_district_oasis_guard_f' or @id='fc_district_oasis_a_3_f' or @id='fc_district_oasis_b_3_f' or @id='fc_district_oasis_escort_f' or @id='fc_district_oasis_outlaw_2_f' or @id='fc_district_oasis_outlaw_3_f' or @id='fc_district_oasis_thug_2_f' or @id='fc_district_oasis_thug_3_f' or @id='fc_district_amberroad_watch_m' or @id='fc_district_amberroad_house_m' or @id='fc_district_amberroad_guard_m' or @id='fc_district_amberroad_a_3_m' or @id='fc_district_amberroad_b_3_m' or @id='fc_district_amberroad_escort_m' or @id='fc_district_amberroad_outlaw_2_m' or @id='fc_district_amberroad_outlaw_3_m' or @id='fc_district_amberroad_thug_2_m' or @id='fc_district_amberroad_thug_3_m' or @id='fc_district_amberroad_watch_f' or @id='fc_district_amberroad_house_f' or @id='fc_district_amberroad_guard_f' or @id='fc_district_amberroad_a_3_f' or @id='fc_district_amberroad_b_3_f' or @id='fc_district_amberroad_escort_f' or @id='fc_district_amberroad_outlaw_2_f' or @id='fc_district_amberroad_outlaw_3_f' or @id='fc_district_amberroad_thug_2_f' or @id='fc_district_amberroad_thug_3_f' or @id='aserai_female_infantry' or @id='aserai_female_faris' or @id='ftr_caravan_guard_aserai']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.leather_strips_over_padded_robe']/@id">
    <xsl:attribute name="id">Item.AR_aserai_scale_armor_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_shoal_watch_f' or @id='fc_district_shoal_house_f' or @id='fc_district_shoal_guard_f' or @id='fc_district_shoal_a_3_f' or @id='fc_district_shoal_b_3_f' or @id='fc_district_shoal_escort_f' or @id='fc_district_shoal_outlaw_2_f' or @id='fc_district_shoal_outlaw_3_f' or @id='fc_district_shoal_thug_2_f' or @id='fc_district_shoal_thug_3_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.leather_strips_over_padded_robe']/@id">
    <xsl:attribute name="id">Item.TV_empire_armor_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_ivory_recruit_m' or @id='fc_district_ivory_thug_1_m' or @id='fc_district_ivory_recruit_f' or @id='fc_district_ivory_thug_1_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.leather_tunic']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_k</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_palatine_guard' or @id='imperial_female_palatine_guard' or @id='female_legion_of_the_betrayed_tier_3' or @id='ftr_conspiracy_veteran_fighter' or @id='ftr_veteran_caravan_guard_empire']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.legionary_mail']/@id">
    <xsl:attribute name="id">Item.AR_empire_armor_j</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_militia_veteran_archer' or @id='ftr_battanian_militia_veteran_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.long_fur_coat']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_r</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_levy_crossbowwoman' or @id='ftr_vlandian_militia_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.long_hemp_tunic']/@id">
    <xsl:attribute name="id">Item.AR_monk_robe_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_new_race_beastman_trial' or @id='fc_askar_well_path_archer' or @id='aserai_female_skirmisher' or @id='female_beni_zilal_tier_2' or @id='ftr_aserai_militia_veteran_archer' or @id='ftr_aserai_militia_veteran_spearman' or @id='ftr_caravan_guard_aserai']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.long_padded_robe']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_militia_spearman' or @id='ftr_vlandian_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.long_woolen_tunic']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_i</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_sharpshooter' or @id='vlandian_gallant' or @id='vlandian_swordswoman' or @id='vlandian_female_sharpshooter' or @id='vlandian_female_gallant' or @id='ftr_caravan_guard_vlandia']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.mail_shirt']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_swordsman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.mail_shirt']/@id">
    <xsl:attribute name="id">Item.cts_heamund_soldier_armor</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='embers_of_flame_tier_3' or @id='female_embers_of_flame_tier_2' or @id='female_embers_of_flame_tier_3' or @id='ftr_embers_of_flame_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.monk_robe']/@id">
    <xsl:attribute name="id">Item.AO_imperial_scouts_tunic</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_huscarl']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.nord_king_armor_b']/@id">
    <xsl:attribute name="id">Item.cts_bjorn_armor</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_frost_b_5_f' or @id='fc_district_frost_house_a_6_f' or @id='fc_district_frost_house_b_5_f' or @id='fc_district_frost_house_b_6_f' or @id='fc_district_frost_oath_f' or @id='fc_district_frost_oath_guard_f' or @id='fc_district_frost_oath_keeper_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.nord_king_armor_c']/@id">
    <xsl:attribute name="id">Item.ao_sturgian_lamellar_vest</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_boandi']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.nordic_chainmail_c']/@id">
    <xsl:attribute name="id">Item.cts_beserker_armor_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='female_lakepike_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.nordic_hauberk']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_armor_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_sturgian_militia_veteran_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.nordic_padded_cloth']/@id">
    <xsl:attribute name="id">Item.kaftan</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_billman' or @id='vlandian_billwoman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.nordic_sloven_over_mail']/@id">
    <xsl:attribute name="id">Item.AP_leather_tabard_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_conspiracy_warmonger']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.nordic_sloven_over_mail']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_veteran_bowwoman' or @id='female_lakepike_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.nordic_sloven_over_mail']/@id">
    <xsl:attribute name="id">Item.ao_sturgian_leather_over_mail</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_conspiracy_longbowman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.northern_brass_lamellar_over_mail']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='female_druzhinnik']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.northern_coat_of_plates']/@id">
    <xsl:attribute name="id">Item.TV_sturgia_armor_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgia_marine_t4']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.northern_leather_tabard']/@id">
    <xsl:attribute name="id">Item.ao_sturgian_leather_over_cloth</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_warrior_daughter' or @id='sturgian_hunteress' or @id='sturgian_female_brigand']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.northern_padded_cloth']/@id">
    <xsl:attribute name="id">Item.ao_sturgian_leather_over_cloth</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='female_eleftheroi_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.northern_padded_gambeson']/@id">
    <xsl:attribute name="id">Item.AR_empire_scout_armor_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_sturgian_militia_archer' or @id='ftr_sturgian_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.northern_tunic']/@id">
    <xsl:attribute name="id">Item.kaftan</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_skjaldbrestir']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.northman_raider_armor']/@id">
    <xsl:attribute name="id">Item.cts_ubbe_armor</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_trained_infantrywoman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.padded_cloth_with_strips']/@id">
    <xsl:attribute name="id">Item.AR_empire_scout_armor_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_vlandian_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.padded_coat']/@id">
    <xsl:attribute name="id">Item.mercenary_gambeson</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_vlandian_militia_veteran_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.padded_leather_shirt']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_leather_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_militia_veteran_spearman' or @id='vlandian_spearwoman' or @id='vlandian_female_infantry' or @id='ftr_vlandian_militia_veteran_spearman' or @id='ftr_caravan_guard_vlandia']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.padded_short_coat']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_l</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_human_road_bandit_3_female' or @id='fc_battania_elf_road_bandit_3_female']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.patched_gambeson']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='mountain_bandits_bandit' or @id='ftr_mountain_bandits_bandit']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.patched_gambeson']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_k</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_militia_archer' or @id='ftr_imperial_militia_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.peasant_costume']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_lithrig_sword' or @id='fc_battania_elf_tywal_skirmisher' or @id='fc_battania_elf_glanys_bowwoman' or @id='fc_battania_elf_grove_duelist' or @id='fc_battania_elf_silverleaf_scout' or @id='fc_battania_elf_caravan_rider' or @id='fc_amber_road_warden' or @id='fc_amber_road_master' or @id='fc_battania_elf_forest_bandit_4_female' or @id='battanian_female_veteran_skirmisher']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.ranger_mail']/@id">
    <xsl:attribute name="id">Item.AR_battania_armor_p</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_caravan_guard']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.ranger_mail']/@id">
    <xsl:attribute name="id">Item.adr_merc_armor</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_grove_blade_apprentice']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.ranger_mail']/@id">
    <xsl:attribute name="id">Item.ao_battanian_mail_shirt_with_kilt</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_vanguard' or @id='vlandian_female_vanguard']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.red_coat_over_mail']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_caravan_guard_khuzait']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.reinforced_suede_armor']/@id">
    <xsl:attribute name="id">Item.ao_durkhan_chestplate</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_mameluke_axewoman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.ringed_desert_armor']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_sturgian_militia_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.roughcloth_shortcoat']/@id">
    <xsl:attribute name="id">Item.kaftan</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_vlandian_recruit']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.sackcloth_tunic']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_i</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_falxman' or @id='battanian_falxwoman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.scale_armor']/@id">
    <xsl:attribute name="id">Item.tv_battania_armor_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='female_beni_zilal_tier_2' or @id='ftr_aserai_militia_veteran_archer' or @id='ftr_aserai_militia_veteran_spearman' or @id='ftr_armed_trader_aserai' or @id='ftr_caravan_guard_aserai']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.short_padded_robe']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_female_light_cavalry' or @id='female_company_of_the_boar_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.sleeveless_padded_coat']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_k</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_spearwoman' or @id='vlandian_female_infantry']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.sleeveless_padded_short_coat']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_k</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_khuzait_nomad' or @id='ftr_khuzait_militia_veteran_archer' or @id='ftr_khuzait_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.steppe_armor']/@id">
    <xsl:attribute name="id">Item.DZ_khuzait_armor_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='jawwal_tier_2' or @id='female_jawwal_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.steppe_robe']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_n</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_khuzait_militia_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.steppe_robe']/@id">
    <xsl:attribute name="id">Item.ao_durkhan_tunic</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='female_karakhuzaits_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.stitched_leather_over_mail']/@id">
    <xsl:attribute name="id">Item.TV_khuzait_armor_u</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_female_mameluke_heavy_cavalry' or @id='aserai_female_vanguard_faris' or @id='female_beni_zilal_tier_3' or @id='ftr_veteran_caravan_guard_aserai']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.stitched_leather_over_mail']/@id">
    <xsl:attribute name="id">Item.mirror_armor</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='female_brotherhood_of_woods_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.stitched_leather_vest']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_m</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_female_mameluke_soldier' or @id='aserai_female_mameluke_regular']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.studded_leather_coat']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_o</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_karakhuzaits_tier_1' or @id='ftr_khuzait_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.studded_steppe_leather']/@id">
    <xsl:attribute name="id">Item.TV_khuzait_armor_i</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='varyag' or @id='sturgian_spearman' or @id='fc_tyal_gate_shield' or @id='fc_tyal_gate_wall' or @id='fc_tyal_pass_thrower' or @id='fc_tyal_pass_veteran' or @id='fc_tyal_forge_slinger' or @id='fc_tyal_forge_markswoman' or @id='fc_tyal_house_axe' or @id='fc_tyal_house_sentinel' or @id='fc_tyal_house_bastion' or @id='fc_tyal_house_hammer' or @id='fc_tyal_house_anvil' or @id='fc_tyal_oath_candidate' or @id='fc_tyal_oath_guard' or @id='fc_tyal_oath_master' or @id='fc_tyal_escort' or @id='fc_district_forge_watch_m' or @id='fc_district_forge_house_m' or @id='fc_district_forge_guard_m' or @id='fc_district_forge_a_3_m' or @id='fc_district_forge_a_5_m' or @id='fc_district_forge_b_3_m' or @id='fc_district_forge_b_5_m' or @id='fc_district_forge_house_a_5_m' or @id='fc_district_forge_house_a_6_m' or @id='fc_district_forge_house_b_5_m' or @id='fc_district_forge_house_b_6_m' or @id='fc_district_forge_oath_m' or @id='fc_district_forge_oath_guard_m' or @id='fc_district_forge_oath_keeper_m' or @id='fc_district_forge_escort_m' or @id='fc_district_forge_outlaw_2_m' or @id='fc_district_forge_outlaw_3_m' or @id='fc_district_forge_thug_2_m' or @id='fc_district_forge_thug_3_m' or @id='fc_district_forge_watch_f' or @id='fc_district_forge_house_f' or @id='fc_district_forge_guard_f' or @id='fc_district_forge_a_3_f' or @id='fc_district_forge_b_3_f' or @id='fc_district_forge_b_5_f' or @id='fc_district_forge_house_a_6_f' or @id='fc_district_forge_house_b_5_f' or @id='fc_district_forge_house_b_6_f' or @id='fc_district_forge_oath_f' or @id='fc_district_forge_oath_guard_f' or @id='fc_district_forge_oath_keeper_f' or @id='fc_district_forge_escort_f' or @id='fc_district_forge_outlaw_2_f' or @id='fc_district_forge_outlaw_3_f' or @id='fc_district_forge_thug_2_f' or @id='fc_district_forge_thug_3_f' or @id='sturgian_spearwoman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.sturgian_chainmale_shortsleeve']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_armor_e</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_veteran_warrior' or @id='sturgian_female_veteran_warrior']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.sturgian_lamellar_base']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_armor_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_shock_troop']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.sturgian_lamellar_fortified']/@id">
    <xsl:attribute name="id">Item.TV_sturgia_armor_e</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='female_jawwal_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.tassled_southern_robes']/@id">
    <xsl:attribute name="id">Item.AR_aserai_armor_n</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_recruit' or @id='imperial_militia_archer' or @id='ftr_imperial_recruit' or @id='ftr_imperial_militia_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.tied_cloth_tunic']/@id">
    <xsl:attribute name="id">Item.AO_imperial_scouts_tunic</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_recruit' or @id='fc_tyal_forge_hand' or @id='ftr_sturgian_recruit' or @id='ftr_sturgian_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.tundra_tunic']/@id">
    <xsl:attribute name="id">Item.kaftan</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_trained_archer' or @id='imperial_trained_archeress']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.tunic_with_rolled_cloth']/@id">
    <xsl:attribute name="id">Item.AR_empire_armor_k</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_recruit' or @id='imperial_militia_spearman' or @id='ftr_imperial_recruit' or @id='ftr_imperial_militia_spearman' or @id='ftr_armed_trader_empire']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.tunic_with_shoulder_pads']/@id">
    <xsl:attribute name="id">Item.AO_imperial_scouts_tunic</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ftr_beni_zilal_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.vlandia_bandit_a']/@id">
    <xsl:attribute name="id">Item.ao_mabili_hide_armor_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_ivory_a_4_m' or @id='fc_district_ivory_b_4_m' or @id='fc_district_ivory_b_5_m' or @id='fc_district_ivory_house_a_4_m' or @id='fc_district_ivory_house_b_4_m' or @id='fc_district_ivory_house_b_5_m' or @id='fc_district_ivory_oath_m' or @id='fc_district_ivory_escort_veteran_m' or @id='fc_district_ivory_outlaw_4_m' or @id='fc_district_ivory_a_4_f' or @id='fc_district_ivory_b_4_f' or @id='fc_district_ivory_b_5_f' or @id='fc_district_ivory_house_a_4_f' or @id='fc_district_ivory_house_b_4_f' or @id='fc_district_ivory_house_b_5_f' or @id='fc_district_ivory_oath_f' or @id='fc_district_ivory_escort_veteran_f' or @id='fc_district_ivory_outlaw_4_f' or @id='vlandian_pikewoman' or @id='vlandian_female_knight']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.vlandia_chainmail']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_lamellar_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_female_mounted_skirmisher']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.western_scale_mail']/@id">
    <xsl:attribute name="id">Item.tv_battania_warlord_armor_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_voulgier' or @id='vlandian_female_voulgier' or @id='vlandian_female_sergeant']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.white_coat_over_mail']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_armor_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_sergeant']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Body' and @id='Item.white_coat_over_mail']/@id">
    <xsl:attribute name="id">Item.cts_wessex_armor_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_mameluke_heavy_cavalry']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.a_aserai_scale_b_shoulder_b']/@id">
    <xsl:attribute name="id">Item.AR_aserai_shoulder_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_mameluke_cavalry']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.a_aserai_scale_b_shoulder_d']/@id">
    <xsl:attribute name="id">Item.AR_aserai_shoulder_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.a_khuzait_leather_shoulder_b_b']/@id">
    <xsl:attribute name="id">Item.DZ_khuzait_shoulder_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_fian']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.armored_bearskin']/@id">
    <xsl:attribute name="id">Item.AR_battanian_shoulder_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_vanguard_faris']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.aserai_scale_shoulder_b']/@id">
    <xsl:attribute name="id">Item.AR_aserai_scale_cape_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_hirdmann']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.bandit_hybrid_armor_shoulder_b']/@id">
    <xsl:attribute name="id">Item.AR_wolf_shoulder_j</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_drengr']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battania_civil_cape']/@id">
    <xsl:attribute name="id">Item.AR_nord_shoulder_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_tywal_pathfinder']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battania_civil_cape']/@id">
    <xsl:attribute name="id">Item.TV_battania_cloak_l3</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_raider' or @id='battanian_militia_archer' or @id='battanian_militia_spearman' or @id='fc_battania_elf_hunter' or @id='fc_battania_elf_tywal_tracker' or @id='fc_battania_elf_glanys_swordsman' or @id='fc_battania_elf_silverleaf_candidate' or @id='fc_battania_elf_forest_bandit_3' or @id='fc_battania_elf_forest_bandit_4' or @id='forest_bandits_raider' or @id='ftr_forest_bandits_raider' or @id='forest_bandits_chief' or @id='ftr_forest_bandits_chief']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battania_civil_cape']/@id">
    <xsl:attribute name="id">Item.TV_wolf_pelt_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_volunteer' or @id='battanian_clanwarrior' or @id='fc_battania_elf_volunteer' or @id='fc_battania_elf_oath_candidate']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battania_civil_cloak']/@id">
    <xsl:attribute name="id">Item.TV_battania_cloak_l</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_volunteer' or @id='battanian_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battania_cloak']/@id">
    <xsl:attribute name="id">Item.ao_generic_short_cape</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_marine_t5']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battania_cloak_b']/@id">
    <xsl:attribute name="id">Item.TV_battania_cloak_l</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_skirmisher']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battania_cloak_furr']/@id">
    <xsl:attribute name="id">Item.TV_wolf_pelt_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_canopy_watch']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battania_shoulder_furr']/@id">
    <xsl:attribute name="id">Item.TV_battania_cloak_q</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_trained_warrior' or @id='fc_battania_elf_stone_path_guard' or @id='fc_battania_elf_alder_veteran' or @id='fc_battania_elf_pendraic_reaver']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battania_shoulder_furr']/@id">
    <xsl:attribute name="id">Item.TV_wolf_pelt_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_glanys_large_shield']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battania_shoulder_strap_cloak']/@id">
    <xsl:attribute name="id">Item.AR_battanian_shoulder_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_silverleaf_blade_master']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battania_shoulder_strap_cloak']/@id">
    <xsl:attribute name="id">Item.Andvil_armor_shoulders</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_grove_blade_dancer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battania_shoulder_strap_cloak']/@id">
    <xsl:attribute name="id">Item.Sirion_shoulders4</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='company_of_the_boar_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battania_woodland_cloak']/@id">
    <xsl:attribute name="id">Item.TV_vlandia_shoulders_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_silverleaf_champion']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battanian_chainmail_shoulder_b']/@id">
    <xsl:attribute name="id">Item.Tyria_shoulders2</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_pendraic_shield']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.battanian_chainmail_shoulder_b']/@id">
    <xsl:attribute name="id">Item.tv_battania_cloak_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='eleftheroi_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.bearskin']/@id">
    <xsl:attribute name="id">Item.AR_imperial_shoulders_m</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.bearskin']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_shoulders_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.bolted_leather_strips']/@id">
    <xsl:attribute name="id">Item.DZ_khuzait_shoulder_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_askar_well_warden']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.desert_leather_shoulderpad']/@id">
    <xsl:attribute name="id">Item.AR_aserai_shoulder_k</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='hidden_hand_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.empire_cape_a']/@id">
    <xsl:attribute name="id">Item.TV_battania_cloak_m</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_banner_knight']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.empire_cape_a']/@id">
    <xsl:attribute name="id">Item.TV_vlandia_shoulders_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_trained_infantryman' or @id='imperial_menavliaton' or @id='empire_marine_t5']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.empire_warrior_padded_armor_shoulder']/@id">
    <xsl:attribute name="id">Item.AR_imperial_shoulders_p</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='brotherhood_of_woods_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.green_hood']/@id">
    <xsl:attribute name="id">Item.TV_vlandia_shoulders_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_spear' or @id='fc_battania_elf_vale_retainer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.hood']/@id">
    <xsl:attribute name="id">Item.TV_battania_cloak_l</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_recruit' or @id='vlandian_billman' or @id='vlandian_levy_crossbowman' or @id='vlandian_crossbowman' or @id='vlandian_militia_archer' or @id='vlandian_militia_spearman' or @id='vlandian_marine_t5']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.hood']/@id">
    <xsl:attribute name="id">Item.TV_vlandia_shoulders_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='jawwal_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.leopard_pelt']/@id">
    <xsl:attribute name="id">Item.AR_aserai_shoulder_i</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='lakepike_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.mail_shoulders']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_shoulders_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='skolderbrotva_tier_1' or @id='nord_huntsman' or @id='nord_militia_archer' or @id='nord_militia_veteran_archer' or @id='nord_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.nord_casual_cloak']/@id">
    <xsl:attribute name="id">Item.AR_nord_shoulder_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_hafsvar_ship_watch' or @id='fc_hafsvar_ship_veteran' or @id='fc_hafsvar_ship_anchor' or @id='fc_hafsvar_shore_thrower' or @id='fc_hafsvar_shore_warden' or @id='fc_hafsvar_shore_veteran' or @id='fc_hafsvar_shore_runner' or @id='fc_hafsvar_shore_spear' or @id='fc_hafsvar_shore_bow' or @id='fc_hafsvar_fjord_bow' or @id='fc_hafsvar_fjord_eye' or @id='fc_hafsvar_house_pledge' or @id='fc_hafsvar_house_axe' or @id='fc_hafsvar_house_shield' or @id='fc_hafsvar_house_warden' or @id='fc_hafsvar_house_wall' or @id='fc_hafsvar_house_boarder' or @id='fc_hafsvar_house_breaker' or @id='fc_hafsvar_house_vanguard' or @id='fc_hafsvar_storm_candidate' or @id='fc_hafsvar_storm_guard' or @id='fc_hafsvar_storm_master' or @id='fc_hafsvar_escort' or @id='fc_hafsvar_escort_veteran']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.nord_fur_shoulder']/@id">
    <xsl:attribute name="id">Item.AR_fur_cape_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_hew-bearer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.nord_shoulder_b']/@id">
    <xsl:attribute name="id">Item.AR_nord_shoulder_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='skolderbrotva_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.northman_raider_shoulder']/@id">
    <xsl:attribute name="id">Item.AR_wolf_shoulder_j</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.padded_leather_shoulders']/@id">
    <xsl:attribute name="id">Item.AR_nord_shoulder_e</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='mountain_bandits_boss' or @id='ftr_mountain_bandits_boss']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.rough_bearskin']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_shoulders_e</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_veteran_skirmisher' or @id='fc_battania_elf_thorn_raider' or @id='fc_battania_elf_thorn_boss' or @id='forest_bandits_boss' or @id='ftr_forest_bandits_boss']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.rough_bearskin']/@id">
    <xsl:attribute name="id">Item.TV_wolf_pelt_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='skolderbrotva_tier_2' or @id='nord_youngling' or @id='nord_axe_warrior' or @id='nord_spear_warrior' or @id='nord_ungmann' or @id='nord_thegn' or @id='nord_jarlsmann' or @id='nord_freeman_archer' or @id='nord_marksman' or @id='nord_vargr' or @id='nord_militia_veteran_archer' or @id='fc_hafsvar_deckhand' or @id='sea_raiders_raider' or @id='ftr_sea_raiders_raider']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.scarf']/@id">
    <xsl:attribute name="id">Item.AR_nord_shoulder_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_infantryman' or @id='imperial_vigla_recruit' or @id='imperial_trained_infantryman' or @id='imperial_crossbowman' or @id='imperial_militia_veteran_archer' or @id='deserter']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.scarf']/@id">
    <xsl:attribute name="id">Item.TV_battania_cloak_o</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_recruit' or @id='vlandian_infantry' or @id='mountain_bandits_chief' or @id='ftr_mountain_bandits_chief']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.scarf']/@id">
    <xsl:attribute name="id">Item.TV_vlandia_shoulders_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_marine_t4' or @id='battanian_marine_t5' or @id='fc_battania_human_road_bandit_2' or @id='fc_battania_human_road_bandit_3' or @id='fc_battania_elf_road_bandit_2' or @id='fc_battania_elf_road_bandit_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.scarf']/@id">
    <xsl:attribute name="id">Item.ao_generic_short_cape</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_ungmann']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.southern_shawl']/@id">
    <xsl:attribute name="id">Item.AR_nord_shoulder_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_menavliaton']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.varangian_bra_padded']/@id">
    <xsl:attribute name="id">Item.AR_imperial_shoulders_zg</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sea_raiders_bandit' or @id='ftr_sea_raiders_bandit' or @id='sea_raiders_chief' or @id='ftr_sea_raiders_chief' or @id='sea_raiders_boss' or @id='ftr_sea_raiders_boss']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.wolf_shoulder']/@id">
    <xsl:attribute name="id">Item.AR_nord_shoulder_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='wolfskins_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.wolf_shoulder']/@id">
    <xsl:attribute name="id">Item.TV_wolf_pelt_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_tribesman' or @id='aserai_footman' or @id='aserai_archer' or @id='aserai_mameluke_regular' or @id='aserai_mameluke_axeman' or @id='aserai_youth' or @id='aserai_faris' or @id='beni_zilal_tier_3' or @id='aserai_militia_veteran_archer' or @id='fc_askar_well_pikeman' or @id='fc_askar_cistern_guard' or @id='fc_askar_dune_blade' or @id='fc_askar_dune_veteran' or @id='fc_askar_salt_gate' or @id='fc_askar_house_pledge' or @id='fc_askar_house_spear' or @id='fc_askar_house_shield' or @id='fc_askar_house_wall' or @id='fc_askar_house_pillar' or @id='fc_askar_house_vanguard' or @id='fc_askar_house_blade' or @id='fc_askar_house_banner' or @id='fc_askar_escort' or @id='fc_askar_escort_veteran' or @id='fc_askar_pathwatch_recruit' or @id='fc_new_race_beastman_spear_trial' or @id='desert_bandits_bandit' or @id='ftr_desert_bandits_bandit' or @id='desert_bandits_raider' or @id='ftr_desert_bandits_raider' or @id='desert_bandits_chief' or @id='ftr_desert_bandits_chief' or @id='desert_bandits_boss' or @id='ftr_desert_bandits_boss' or @id='southern_pirates_raider' or @id='southern_pirates_chief']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.wrapped_scarf']/@id">
    <xsl:attribute name="id">Item.AR_aserai_scarf_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='hidden_hand_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.wrapped_scarf']/@id">
    <xsl:attribute name="id">Item.TV_battania_cloak_o</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_lizard_tide_watch' or @id='fc_lizard_tide_spear']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.wrapped_scarf']/@id">
    <xsl:attribute name="id">Item.TV_vlandia_shoulders_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_hunter' or @id='khuzait_raider']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.wrapped_scarf']/@id">
    <xsl:attribute name="id">Item.ao_durkhan_tassled_necklace</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_marine_t5']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Cape' and @id='Item.wrapped_scarf']/@id">
    <xsl:attribute name="id">Item.ao_generic_short_cape</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_silverleaf_blade_master']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Gloves' and @id='Item.battania_noble_bracers']/@id">
    <xsl:attribute name="id">Item.Andvil_armor_greaves</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_grove_blade_dancer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Gloves' and @id='Item.battania_noble_bracers']/@id">
    <xsl:attribute name="id">Item.Sirion_gauntlets4</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_silverleaf_blade_dancer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Gloves' and @id='Item.battania_noble_bracers']/@id">
    <xsl:attribute name="id">Item.TV_battania_gloves_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_elite_cataphract']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Gloves' and @id='Item.decorated_imperial_gauntlets']/@id">
    <xsl:attribute name="id">Item.AO_durkhan_gauntlets_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_marine_t4']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Gloves' and @id='Item.eastern_plated_leather_vambraces']/@id">
    <xsl:attribute name="id">Item.TV_battania_warlord_bracers_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_mameluke_regular' or @id='beni_zilal_tier_2' or @id='beni_zilal_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Gloves' and @id='Item.guarded_padded_vambrace']/@id">
    <xsl:attribute name="id">Item.TV_aserai_gloves_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_silverleaf_champion']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Gloves' and @id='Item.highland_gloves']/@id">
    <xsl:attribute name="id">Item.Tyria_gauntlets2</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_light_cavalry' or @id='vlandian_crossbowman' or @id='vlandian_militia_veteran_archer' or @id='vlandian_militia_spearman' or @id='vlandian_militia_veteran_spearman' or @id='fc_new_race_lizard_trial']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Gloves' and @id='Item.leather_gloves']/@id">
    <xsl:attribute name="id">Item.TV_vlandia_gloves_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='varyag' or @id='sturgian_veteran_bowman' or @id='sturgian_berzerker']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Gloves' and @id='Item.northern_brass_bracers']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_gloves_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_vigla_recruit']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Gloves' and @id='Item.padded_mitten']/@id">
    <xsl:attribute name="id">Item.AR_empire_gloves_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='company_of_the_boar_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Gloves' and @id='Item.reinforced_leather_vambraces']/@id">
    <xsl:attribute name="id">Item.TV_vlandia_gloves_i</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_footman' or @id='aserai_skirmisher' or @id='aserai_mameluke_guard']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Gloves' and @id='Item.rough_tied_bracers']/@id">
    <xsl:attribute name="id">Item.TV_aserai_gloves_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.aserai_civil_hscarf_b']/@id">
    <xsl:attribute name="id">Item.AR_hat_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='brotherhood_of_woods_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.battania_civil_hood']/@id">
    <xsl:attribute name="id">Item.AR_hat_j</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_highborn_youth' or @id='battanian_militia_archer' or @id='battanian_militia_veteran_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.battania_civil_hood']/@id">
    <xsl:attribute name="id">Item.AR_phrygian_cap_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_trained_warrior']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.battania_fur_helmet']/@id">
    <xsl:attribute name="id">Item.battania_fur_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_fian_champion']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.battanian_crowned_helmet']/@id">
    <xsl:attribute name="id">Item.AR_battania_helmet_i</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='forest_people_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.bearhead']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_helmet_k</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_berserkr']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.berserker_helmet']/@id">
    <xsl:attribute name="id">Item.TV_nord_helmet_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_berserkr']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.berserker_helmet_reinforced']/@id">
    <xsl:attribute name="id">Item.TV_nord_helmet_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='mamluke_palace_guard']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.brass_aserai_helmet_closed']/@id">
    <xsl:attribute name="id">Item.AR_aserai_archer_helmet_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_infantry']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.cervelliere_over_arming_coif']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_helmet_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='jawwal_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.closed_desert_helmet']/@id">
    <xsl:attribute name="id">Item.TV_aserai_helmet_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_militia_veteran_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.closed_head_scarf']/@id">
    <xsl:attribute name="id">Item.AR_hat_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='ghilman_tier_1' or @id='ghilman_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.desert_headdress']/@id">
    <xsl:attribute name="id">Item.AR_hat_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_skirmisher']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.desert_helmet']/@id">
    <xsl:attribute name="id">Item.AR_aserai_helmet_s</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_hunter' or @id='khuzait_raider']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.eastern_cap']/@id">
    <xsl:attribute name="id">Item.ON_cone_hat_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_heavy_horseman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.feathered_spangenhelm_over_imperial_coif']/@id">
    <xsl:attribute name="id">Item.AR_empire_helmet_n</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_drengr' or @id='nord_ungmann']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.fur_hat']/@id">
    <xsl:attribute name="id">Item.AR_nord_helmet_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_qanqli']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.fur_hood']/@id">
    <xsl:attribute name="id">Item.AR_khuzait_hood_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgia_marine_t4']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.goggled_helmet_over_leather']/@id">
    <xsl:attribute name="id">Item.DZ_sturgia_helmet_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_veteran_infantryman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.heavy_nasalhelm_over_imperial_padding']/@id">
    <xsl:attribute name="id">Item.AR_Imperial_Crowned_Helmet_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_veteran_infantryman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.heavy_nasalhelm_over_laced_cloth']/@id">
    <xsl:attribute name="id">Item.DZ_empire_helmet_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='bucellarii']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.helmet_with_faceguard']/@id">
    <xsl:attribute name="id">Item.AR_empire_archer_helmet_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_scout']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.helmet_with_faceguard']/@id">
    <xsl:attribute name="id">Item.ao_eorling_riveted_nasal_helmet</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_menavliaton']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.imperial_nasal_helm']/@id">
    <xsl:attribute name="id">Item.AR_empire_crested_helm_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='legion_of_the_betrayed_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.ironlame_feathered_spangenhelm']/@id">
    <xsl:attribute name="id">Item.ao_imperial_pointed_helmet_with_mail_coif</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_veteran_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.ironlame_roundkettle_over_imperial_leather']/@id">
    <xsl:attribute name="id">Item.AR_empire_archer_helmet_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_sergeant_crossbowman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.ironlame_roundkettle_over_imperial_mail']/@id">
    <xsl:attribute name="id">Item.AR_empire_crested_helm_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_marine_t4']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.kettle_helmet_over_arming_coif']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_helmet_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_marine_t5']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.kettle_helmet_over_padded_coif']/@id">
    <xsl:attribute name="id">Item.TV_vlandia_helmet_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.laced_cloth_coif']/@id">
    <xsl:attribute name="id">Item.AR_hat_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_heavy_horseman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.leatherlame_feathered_spangenhelm_over_leather']/@id">
    <xsl:attribute name="id">Item.AR_gladiator_helmet_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_heavy_horseman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.leatherlame_feathered_spangenhelm_over_mail']/@id">
    <xsl:attribute name="id">Item.AR_empire_helmet_n</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_veteran_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.leatherlame_roundkettle_over_imperial_leather']/@id">
    <xsl:attribute name="id">Item.AR_empire_archer_helmet_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_sergeant_crossbowman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.leatherlame_roundkettle_over_imperial_mail']/@id">
    <xsl:attribute name="id">Item.AR_empire_helmet_n</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='druzhinnik']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.lendman_helmet_over_full_mail']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_helmet_r</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_marine_t4']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.loose_wrapped_desert_helmet']/@id">
    <xsl:attribute name="id">Item.TV_aserai_helmet_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_marine_t5']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.nasal_helmet_over_padded_cloth']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_helmet_za</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.nasal_helmet_with_mail']/@id">
    <xsl:attribute name="id">Item.DZ_sturgia_helmet_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='varyag' or @id='sturgian_brigand' or @id='sturgian_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.nasalhelm_over_leather']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_helmet_k</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_jarlsmann' or @id='nord_skathi']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.nord_helmet_a']/@id">
    <xsl:attribute name="id">Item.TV_nord_helmet_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_hew-bearer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.nord_helmet_b']/@id">
    <xsl:attribute name="id">Item.battanian_decorated_spangenhelm</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='skolderbrotva_tier_3' or @id='nord_hew-bearer' or @id='nord_vargr']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.nord_helmet_c']/@id">
    <xsl:attribute name="id">Item.TV_nord_helmet_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='skolderbrotva_tier_3' or @id='nord_marksman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.nord_helmet_d']/@id">
    <xsl:attribute name="id">Item.TV_nord_helmet_q</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_freeman_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.nord_helmet_e']/@id">
    <xsl:attribute name="id">Item.TV_nord_helmet_j</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='skolderbrotva_tier_2' or @id='nord_spear_warrior' or @id='nord_thegn' or @id='nord_freeman_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.nord_helmet_ea']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_helmet_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_spear_warrior' or @id='nord_thegn' or @id='nord_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.nord_helmet_f']/@id">
    <xsl:attribute name="id">Item.AR_nord_helmet_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='skolderbrotva_tier_2' or @id='nord_axe_warrior' or @id='nord_militia_veteran_archer' or @id='nord_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.nord_helmet_fa']/@id">
    <xsl:attribute name="id">Item.AR_nord_helmet_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_militia_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.nordic_civilian_hat_fur_brim']/@id">
    <xsl:attribute name="id">Item.AR_nord_helmet_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_woodsman' or @id='sturgian_militia_archer' or @id='sturgian_militia_veteran_archer' or @id='sturgian_militia_spearman' or @id='sturgia_marine_t3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.nordic_fur_cap']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_womens_hat_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_warrior_son' or @id='sturgian_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.nordic_leather_cap']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_womens_hat_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_militia_veteran_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.northern_fur_cap']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_womens_hat_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='varyag_veteran']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.northern_warlord_helmet']/@id">
    <xsl:attribute name="id">Item.TV_sturgia_lord_helmet_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_mameluke_soldier' or @id='aserai_marine_t4' or @id='aserai_marine_t5']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.open_desert_helmet']/@id">
    <xsl:attribute name="id">Item.AR_aserai_crown_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.open_head_scarf']/@id">
    <xsl:attribute name="id">Item.AR_hat_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_hunter' or @id='khuzait_raider' or @id='khuzait_qanqli']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.peaked_fur_hood']/@id">
    <xsl:attribute name="id">Item.AR_khuzait_hood_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.peaked_helmet_over_laced_coif']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_helmet_z</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='brotherhood_of_woods_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.pilgrim_hood']/@id">
    <xsl:attribute name="id">Item.AR_hat_j</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='bucellarii']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.plumed_helmet']/@id">
    <xsl:attribute name="id">Item.TV_empire_lord_helmet_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_picked_warrior']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.plumed_helmet']/@id">
    <xsl:attribute name="id">Item.ao_eorling_guardian_helmet</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_heavy_horse_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.plumed_lamellar_helmet']/@id">
    <xsl:attribute name="id">Item.AR_goth_helmet_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_horse_archer' or @id='steppe_bandits_chief' or @id='ftr_steppe_bandits_chief' or @id='steppe_bandits_boss' or @id='ftr_steppe_bandits_boss']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.plumed_nomad_helmet']/@id">
    <xsl:attribute name="id">Item.AR_empire_helmet_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_marine_t5']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.pointed_skullcap_over_laced_coif']/@id">
    <xsl:attribute name="id">Item.AR_aserai_helmet_i</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_master_archer' or @id='aserai_marine_t5']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.pointed_skullcap_over_mail']/@id">
    <xsl:attribute name="id">Item.AR_aserai_helmet_i</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_infantry']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.pointed_skullcap_with_mail']/@id">
    <xsl:attribute name="id">Item.AR_aserai_helmet_l</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_mounted_skirmisher' or @id='battanian_veteran_skirmisher' or @id='battanian_veteran_falxman' or @id='battanian_hero']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.ridged_northernhelm']/@id">
    <xsl:attribute name="id">Item.AR_battania_helmet_zd</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_woodsman' or @id='sturgian_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.roughhide_cap']/@id">
    <xsl:attribute name="id">Item.sloven_hat</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_marine_t4']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.roughscale_helmet']/@id">
    <xsl:attribute name="id">Item.AR_battania_helmet_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_equite']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.roundkettle_over_imperial_cloth']/@id">
    <xsl:attribute name="id">Item.TV_empire_helmet_g</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_veteran_archer' or @id='imperial_crossbowman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.roundkettle_over_imperial_leather']/@id">
    <xsl:attribute name="id">Item.AR_empire_desert_helmet_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_sergeant_crossbowman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.roundkettle_over_imperial_mail']/@id">
    <xsl:attribute name="id">Item.AR_empire_archer_helmet_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='southern_pirates_bandit']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.southern_pirate_head']/@id">
    <xsl:attribute name="id">Item.AR_hat_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_warrior' or @id='lakepike_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.spangenhelm_with_padded_cloth']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_helmet_f</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_lancer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.spiked_helmet']/@id">
    <xsl:attribute name="id">Item.AR_goth_helmet_k</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_darkhan']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.spiked_helmet_with_facemask']/@id">
    <xsl:attribute name="id">Item.AR_khuzait_lord_helmet_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_horse_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.steppe_helmet']/@id">
    <xsl:attribute name="id">Item.AR_khuzait_helmet_c3</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_hardened_brigand']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.sturgia_heavy_cavalary_helmet']/@id">
    <xsl:attribute name="id">Item.AR_goth_helmet_q</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='druzhinnik_champion']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.sturgian_helmet_b_close']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_helmet_r</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_soldier' or @id='lakepike_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.sturgian_helmet_base']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_helmet_m</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_ulfhednar']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.sturgian_helmet_closed']/@id">
    <xsl:attribute name="id">Item.TV_sturgia_helmet_d</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_horse_raider' or @id='sturgian_berzerker' or @id='lakepike_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.sturgian_helmet_open']/@id">
    <xsl:attribute name="id">Item.TV_sturgia_helmet_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_archer' or @id='sturgia_marine_t5']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.sturgian_lord_helmet_b']/@id">
    <xsl:attribute name="id">Item.AR_vaegir_helmet_e</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_trained_warrior' or @id='battanian_picked_warrior' or @id='battanian_raider']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.tall_helmet']/@id">
    <xsl:attribute name="id">Item.AR_battania_helmet_b2</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='bucellarii']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.tall_helmet']/@id">
    <xsl:attribute name="id">Item.AR_empire_helmet_m</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='forest_people_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.thinhide_coif']/@id">
    <xsl:attribute name="id">Item.AR_sturgia_womens_hat_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_militia_veteran_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.tight_head_scarf']/@id">
    <xsl:attribute name="id">Item.AR_hat_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_mameluke_axeman' or @id='aserai_tribal_horseman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.trailed_desert_helmet']/@id">
    <xsl:attribute name="id">Item.AR_aserai_archer_helmet_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='beni_zilal_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.tuareg']/@id">
    <xsl:attribute name="id">Item.AR_hat_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='forest_people_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.vlandia_bandit_cape_b']/@id">
    <xsl:attribute name="id">Item.sloven_hat</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='wolfskins_tier_1' or @id='wolfskins_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.wolfhead']/@id">
    <xsl:attribute name="id">Item.TV_wolf_pelt_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_ulfhednar']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.wolfhead_ulfhedinn']/@id">
    <xsl:attribute name="id">Item.TV_nord_helmet_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='aserai_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.woven_turban']/@id">
    <xsl:attribute name="id">Item.AR_hat_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='mountain_bandits_raider' or @id='ftr_mountain_bandits_raider']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Head' and @id='Item.wrapped_headcloth']/@id">
    <xsl:attribute name="id">Item.AR_hat_j</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_pendraic_falx' or @id='fc_battania_elf_pendraic_reaver']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item0' and @id='Item.battania_2hsword_4_t4']/@id">
    <xsl:attribute name="id">Item.AR_battania_2hsword_4_t4</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_pendraic_bladeguard']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item0' and @id='Item.battania_2hsword_5_t4']/@id">
    <xsl:attribute name="id">Item.AR_battania_2hsword_5_t5</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_vale_retainer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item0' and @id='Item.battania_sword_1_t2']/@id">
    <xsl:attribute name="id">Item.AR_battania_sword_1_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_glanys_large_shield' or @id='fc_battania_elf_grove_blade_apprentice' or @id='fc_battania_elf_silverleaf_candidate' or @id='fc_battania_elf_caravan_guard']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item0' and @id='Item.battania_sword_4_t4']/@id">
    <xsl:attribute name="id">Item.AR_battania_sword_4_t4</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_alder_veteran' or @id='fc_battania_elf_lithrig_blade' or @id='fc_battania_elf_road_veteran']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item0' and @id='Item.battania_sword_5_t5']/@id">
    <xsl:attribute name="id">Item.AR_battania_sword_4_t4</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_grove_blade_dancer' or @id='fc_battania_elf_silverleaf_blade_dancer' or @id='fc_battania_elf_silverleaf_blade_master']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item0' and @id='Item.battania_sword_5_t5']/@id">
    <xsl:attribute name="id">Item.fc_battania_oakleaf_sword</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_vale_pikeman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item0' and @id='Item.highland_spear_3_t3']/@id">
    <xsl:attribute name="id">Item.AR_battania_polearm_2_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_caravan_rider']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item0' and @id='Item.highland_spear_3_t3']/@id">
    <xsl:attribute name="id">Item.AR_battania_spear_4_t4</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_pendraic_keeper' or @id='fc_battania_elf_caravan_rider_veteran']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item0' and @id='Item.highland_spear_4_t4']/@id">
    <xsl:attribute name="id">Item.AR_battania_spear_5_t4</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_grove_blade_apprentice' or @id='fc_battania_elf_silverleaf_candidate']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item1' and @id='Item.battania_sword_2_t3']/@id">
    <xsl:attribute name="id">Item.fc_battania_emerald_sword</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_grove_blade_dancer' or @id='fc_battania_elf_silverleaf_blade_dancer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item1' and @id='Item.battania_sword_4_t4']/@id">
    <xsl:attribute name="id">Item.fc_battania_emerald_sword</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_silverleaf_blade_master']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item1' and @id='Item.battania_sword_5_t5']/@id">
    <xsl:attribute name="id">Item.fc_battania_emerald_sword</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_swordsman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item1' and @id='Item.bracketed_heater_shield']/@id">
    <xsl:attribute name="id">Item.cts_viking_saxon_shield2</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_swordsman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item1' and @id='Item.flat_heater_shield']/@id">
    <xsl:attribute name="id">Item.cts_viking_saxon_shield2</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_sergeant']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item1' and @id='Item.heavy_heater_shield']/@id">
    <xsl:attribute name="id">Item.cts_heamund_soldier_shield</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_sergeant']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item1' and @id='Item.tall_heater_shield']/@id">
    <xsl:attribute name="id">Item.cts_heamund_soldier_shield</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_grove_bow_master' or @id='fc_battania_elf_silverleaf_champion']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Item2' and @id='Item.battania_2hsword_5_t4']/@id">
    <xsl:attribute name="id">Item.AR_battania_2hsword_4_t4</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_militia_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.battania_leather_boots']/@id">
    <xsl:attribute name="id">Item.TV_aserai_boots_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_militia_veteran_spearman' or @id='fc_battania_elf_glanys_marksman' or @id='fc_battania_elf_grove_spear' or @id='fc_battania_elf_road_veteran']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.battania_leather_boots']/@id">
    <xsl:attribute name="id">Item.TV_battania_boots_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_silverleaf_blade_master']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.battania_warlord_boots']/@id">
    <xsl:attribute name="id">Item.Andvil_armor_boots</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_silverleaf_champion']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.battania_warlord_boots']/@id">
    <xsl:attribute name="id">Item.Tyria_boots2</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_oathsworn' or @id='battanian_horseman' or @id='battanian_wildling' or @id='fc_battania_elf_grove_sharpshot' or @id='fc_battania_elf_oath_guard' or @id='fc_battania_elf_pendraic_keeper' or @id='fc_battania_elf_pendraic_bladeguard']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.battania_warlord_boots']/@id">
    <xsl:attribute name="id">Item.tv_battania_warlord_boots</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_grove_blade_dancer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.battania_woodland_boots']/@id">
    <xsl:attribute name="id">Item.Sirion_boots4</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_pendraic_falx']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.battania_woodland_boots']/@id">
    <xsl:attribute name="id">Item.TV_battania_boots_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='lakepike_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.belted_leather_boots']/@id">
    <xsl:attribute name="id">Item.TV_aserai_boots_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_district_shoal_recruit_m' or @id='fc_district_shoal_watch_m' or @id='fc_district_shoal_house_m' or @id='fc_district_shoal_guard_m' or @id='fc_district_shoal_a_3_m' or @id='fc_district_shoal_a_5_m' or @id='fc_district_shoal_b_3_m' or @id='fc_district_shoal_house_a_5_m' or @id='fc_district_shoal_house_a_6_m' or @id='fc_district_shoal_house_b_6_m' or @id='fc_district_shoal_oath_guard_m' or @id='fc_district_shoal_oath_keeper_m' or @id='fc_district_shoal_escort_m' or @id='fc_district_shoal_outlaw_2_m' or @id='fc_district_shoal_outlaw_3_m' or @id='fc_district_shoal_thug_1_m' or @id='fc_district_shoal_thug_2_m' or @id='fc_district_shoal_thug_3_m']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.eastern_leather_boots']/@id">
    <xsl:attribute name="id">Item.DZ_empire_boots_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_nomad']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.eastern_leather_boots']/@id">
    <xsl:attribute name="id">Item.TV_khuzait_boots_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_infantryman' or @id='imperial_militia_veteran_archer' or @id='imperial_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.empire_horseman_boots']/@id">
    <xsl:attribute name="id">Item.DZ_empire_boots_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgia_marine_t3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.fine_town_boots']/@id">
    <xsl:attribute name="id">Item.TV_aserai_boots_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='sturgian_warrior_son' or @id='sturgian_hunter' or @id='sturgian_brigand' or @id='fc_tyal_gate_senior' or @id='fc_tyal_pass_guard' or @id='fc_tyal_forge_runner' or @id='fc_tyal_forge_watch' or @id='fc_tyal_house_pledge' or @id='fc_tyal_house_shield' or @id='fc_tyal_house_breaker' or @id='fc_tyal_escort_veteran' or @id='fc_district_forge_recruit_m' or @id='fc_district_forge_a_4_m' or @id='fc_district_forge_b_4_m' or @id='fc_district_forge_house_a_4_m' or @id='fc_district_forge_house_b_4_m' or @id='fc_district_forge_escort_veteran_m' or @id='fc_district_forge_outlaw_4_m' or @id='fc_district_forge_thug_1_m' or @id='fc_district_forge_recruit_f' or @id='fc_district_forge_thug_1_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.highland_boots']/@id">
    <xsl:attribute name="id">Item.TV_aserai_boots_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='skolderbrotva_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.highland_leg_wrappings']/@id">
    <xsl:attribute name="id">Item.TV_aserai_boots_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_militia_veteran_spearman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.highland_leg_wrappings']/@id">
    <xsl:attribute name="id">Item.TV_battania_boots_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_tribal_warrior' or @id='khuzait_heavy_lancer' or @id='khuzait_khans_guard' or @id='karakhuzaits_tier_3' or @id='khuzait_militia_archer' or @id='khuzait_militia_veteran_archer' or @id='khuzait_militia_spearman' or @id='khuzait_militia_veteran_spearman' or @id='fc_district_steppe_a_4_m' or @id='fc_district_steppe_a_5_m' or @id='fc_district_steppe_b_4_m' or @id='fc_district_steppe_b_5_m' or @id='fc_district_steppe_house_a_4_m' or @id='fc_district_steppe_house_a_5_m' or @id='fc_district_steppe_house_a_6_m' or @id='fc_district_steppe_house_b_4_m' or @id='fc_district_steppe_house_b_5_m' or @id='fc_district_steppe_house_b_6_m' or @id='fc_district_steppe_oath_m' or @id='fc_district_steppe_oath_guard_m' or @id='fc_district_steppe_oath_keeper_m' or @id='fc_district_steppe_escort_veteran_m' or @id='fc_district_steppe_outlaw_4_m' or @id='fc_district_steppe_b_5_f' or @id='fc_district_steppe_house_a_6_f' or @id='fc_district_steppe_house_b_5_f' or @id='fc_district_steppe_house_b_6_f' or @id='fc_district_steppe_oath_f' or @id='fc_district_steppe_oath_guard_f' or @id='fc_district_steppe_oath_keeper_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.khuzait_curved_boots']/@id">
    <xsl:attribute name="id">Item.TV_khuzait_boots_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_cataphract' or @id='legion_of_the_betrayed_tier_3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.lamellar_plate_boots']/@id">
    <xsl:attribute name="id">Item.AR_empire_boots_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='eleftheroi_tier_1' or @id='eleftheroi_tier_3' or @id='fc_district_foundry_watch_m' or @id='fc_district_foundry_house_m' or @id='fc_district_foundry_guard_m' or @id='fc_district_foundry_a_3_m' or @id='fc_district_foundry_a_4_m' or @id='fc_district_foundry_a_5_m' or @id='fc_district_foundry_b_3_m' or @id='fc_district_foundry_b_4_m' or @id='fc_district_foundry_b_5_m' or @id='fc_district_foundry_house_a_4_m' or @id='fc_district_foundry_house_a_5_m' or @id='fc_district_foundry_house_a_6_m' or @id='fc_district_foundry_house_b_4_m' or @id='fc_district_foundry_house_b_5_m' or @id='fc_district_foundry_house_b_6_m' or @id='fc_district_foundry_oath_m' or @id='fc_district_foundry_oath_guard_m' or @id='fc_district_foundry_oath_keeper_m' or @id='fc_district_foundry_escort_m' or @id='fc_district_foundry_escort_veteran_m' or @id='fc_district_foundry_outlaw_2_m' or @id='fc_district_foundry_outlaw_3_m' or @id='fc_district_foundry_outlaw_4_m' or @id='fc_district_foundry_thug_2_m' or @id='fc_district_foundry_thug_3_m' or @id='fc_district_legion_watch_m' or @id='fc_district_legion_house_m' or @id='fc_district_legion_guard_m' or @id='fc_district_legion_a_3_m' or @id='fc_district_legion_a_4_m' or @id='fc_district_legion_a_5_m' or @id='fc_district_legion_b_3_m' or @id='fc_district_legion_b_4_m' or @id='fc_district_legion_b_5_m' or @id='fc_district_legion_house_a_4_m' or @id='fc_district_legion_house_a_5_m' or @id='fc_district_legion_house_a_6_m' or @id='fc_district_legion_house_b_4_m' or @id='fc_district_legion_house_b_5_m' or @id='fc_district_legion_house_b_6_m' or @id='fc_district_legion_oath_m' or @id='fc_district_legion_oath_guard_m' or @id='fc_district_legion_oath_keeper_m' or @id='fc_district_legion_escort_m' or @id='fc_district_legion_escort_veteran_m' or @id='fc_district_legion_outlaw_2_m' or @id='fc_district_legion_outlaw_3_m' or @id='fc_district_legion_outlaw_4_m' or @id='fc_district_legion_thug_2_m' or @id='fc_district_legion_thug_3_m' or @id='fc_district_eastlight_watch_m' or @id='fc_district_eastlight_house_m' or @id='fc_district_eastlight_guard_m' or @id='fc_district_eastlight_a_3_m' or @id='fc_district_eastlight_a_4_m' or @id='fc_district_eastlight_a_5_m' or @id='fc_district_eastlight_b_3_m' or @id='fc_district_eastlight_b_4_m' or @id='fc_district_eastlight_b_5_m' or @id='fc_district_eastlight_house_a_4_m' or @id='fc_district_eastlight_house_a_5_m' or @id='fc_district_eastlight_house_a_6_m' or @id='fc_district_eastlight_house_b_4_m' or @id='fc_district_eastlight_house_b_5_m' or @id='fc_district_eastlight_house_b_6_m' or @id='fc_district_eastlight_oath_m' or @id='fc_district_eastlight_oath_guard_m' or @id='fc_district_eastlight_oath_keeper_m' or @id='fc_district_eastlight_escort_m' or @id='fc_district_eastlight_escort_veteran_m' or @id='fc_district_eastlight_outlaw_2_m' or @id='fc_district_eastlight_outlaw_3_m' or @id='fc_district_eastlight_outlaw_4_m' or @id='fc_district_eastlight_thug_2_m' or @id='fc_district_eastlight_thug_3_m' or @id='fc_district_nightcourt_watch_m' or @id='fc_district_nightcourt_house_m' or @id='fc_district_nightcourt_guard_m' or @id='fc_district_nightcourt_a_3_m' or @id='fc_district_nightcourt_a_4_m' or @id='fc_district_nightcourt_a_5_m' or @id='fc_district_nightcourt_b_3_m' or @id='fc_district_nightcourt_b_4_m' or @id='fc_district_nightcourt_b_5_m' or @id='fc_district_nightcourt_house_a_4_m' or @id='fc_district_nightcourt_house_a_5_m' or @id='fc_district_nightcourt_house_a_6_m' or @id='fc_district_nightcourt_house_b_4_m' or @id='fc_district_nightcourt_house_b_5_m' or @id='fc_district_nightcourt_house_b_6_m' or @id='fc_district_nightcourt_oath_m' or @id='fc_district_nightcourt_oath_guard_m' or @id='fc_district_nightcourt_oath_keeper_m' or @id='fc_district_nightcourt_escort_m' or @id='fc_district_nightcourt_escort_veteran_m' or @id='fc_district_nightcourt_outlaw_2_m' or @id='fc_district_nightcourt_outlaw_3_m' or @id='fc_district_nightcourt_outlaw_4_m' or @id='fc_district_nightcourt_thug_2_m' or @id='fc_district_nightcourt_thug_3_m']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.leather_boots']/@id">
    <xsl:attribute name="id">Item.DZ_empire_boots_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='karakhuzaits_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.leather_boots']/@id">
    <xsl:attribute name="id">Item.TV_khuzait_boots_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='legion_of_the_betrayed_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.leather_cavalier_boots']/@id">
    <xsl:attribute name="id">Item.DZ_empire_boots_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_trained_archer' or @id='hidden_hand_tier_1' or @id='embers_of_flame_tier_1' or @id='embers_of_flame_tier_2']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.leather_shoes']/@id">
    <xsl:attribute name="id">Item.DZ_empire_boots_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_youngling']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.nord_casual_boots']/@id">
    <xsl:attribute name="id">Item.TV_aserai_boots_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_hafsvar_oar_guard' or @id='fc_district_frost_recruit_m' or @id='fc_district_frost_a_4_m' or @id='fc_district_frost_a_5_m' or @id='fc_district_frost_b_4_m' or @id='fc_district_frost_b_5_m' or @id='fc_district_frost_house_a_4_m' or @id='fc_district_frost_house_a_5_m' or @id='fc_district_frost_house_a_6_m' or @id='fc_district_frost_house_b_4_m' or @id='fc_district_frost_house_b_5_m' or @id='fc_district_frost_house_b_6_m' or @id='fc_district_frost_oath_m' or @id='fc_district_frost_oath_guard_m' or @id='fc_district_frost_oath_keeper_m' or @id='fc_district_frost_escort_veteran_m' or @id='fc_district_frost_outlaw_4_m' or @id='fc_district_frost_thug_1_m' or @id='fc_district_frost_recruit_f' or @id='fc_district_frost_a_4_f' or @id='fc_district_frost_a_5_f' or @id='fc_district_frost_b_4_f' or @id='fc_district_frost_house_a_4_f' or @id='fc_district_frost_house_a_5_f' or @id='fc_district_frost_house_b_4_f' or @id='fc_district_frost_escort_veteran_f' or @id='fc_district_frost_outlaw_4_f' or @id='fc_district_frost_thug_1_f']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.northman_raider_boot']/@id">
    <xsl:attribute name="id">Item.TV_aserai_boots_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='vlandian_pikeman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.plated_strip_boots']/@id">
    <xsl:attribute name="id">Item.AR_vlandia_boots_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_legionary' or @id='empire_marine_t5']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.plated_strip_boots']/@id">
    <xsl:attribute name="id">Item.tv_empire_plate_c</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='poacher' or @id='ftr_poacher']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.ragged_boots']/@id">
    <xsl:attribute name="id">Item.DZ_empire_boots_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='nord_huntsman']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.ragged_boots']/@id">
    <xsl:attribute name="id">Item.TV_aserai_boots_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_clanwarrior' or @id='fc_battania_elf_thorn_cutthroat' or @id='fc_battania_elf_forest_bandit_2' or @id='forest_bandits_bandit' or @id='ftr_forest_bandits_bandit']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.ragged_boots']/@id">
    <xsl:attribute name="id">Item.TV_battania_boots_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='mounted_pillager' or @id='ftr_mounted_pillager' or @id='mounted_ransacker' or @id='ftr_mounted_ransacker']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.rough_tied_boots']/@id">
    <xsl:attribute name="id">Item.DZ_empire_boots_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='battanian_woodrunner']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.rough_tied_boots']/@id">
    <xsl:attribute name="id">Item.TV_battania_boots_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='khuzait_horse_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.steppe_leather_boots']/@id">
    <xsl:attribute name="id">Item.TV_khuzait_boots_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='imperial_archer']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.strapped_leather_boots']/@id">
    <xsl:attribute name="id">Item.DZ_empire_boots_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='forest_people_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.strapped_leather_boots']/@id">
    <xsl:attribute name="id">Item.TV_aserai_boots_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='steppe_bandits_raider' or @id='ftr_steppe_bandits_raider']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.strapped_leather_boots']/@id">
    <xsl:attribute name="id">Item.TV_khuzait_boots_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='lakepike_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.strapped_shoes']/@id">
    <xsl:attribute name="id">Item.TV_aserai_boots_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='wolfskins_tier_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.strapped_shoes']/@id">
    <xsl:attribute name="id">Item.TV_battania_boots_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_tyal_hammer_guard']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.turndown_leather_boots']/@id">
    <xsl:attribute name="id">Item.TV_aserai_boots_h</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='empire_marine_t3']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.wrapped_leather_boots']/@id">
    <xsl:attribute name="id">Item.DZ_empire_boots_b</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='fc_battania_elf_road_bandit_1']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.wrapped_shoes']/@id">
    <xsl:attribute name="id">Item.TV_battania_boots_a</xsl:attribute>
  </xsl:template>
  <xsl:template match="/NPCCharacters/NPCCharacter[@id='steppe_bandits_bandit' or @id='ftr_steppe_bandits_bandit']/Equipments/EquipmentRoster[not(@civilian='true')]/equipment[@slot='Leg' and @id='Item.wrapped_shoes']/@id">
    <xsl:attribute name="id">Item.TV_khuzait_boots_b</xsl:attribute>
  </xsl:template>
</xsl:stylesheet>