# Megatec. Реестр связей партнёров

Приложение к [разбору механизма](MEGATEC-PARTNERS.md). Срез схемы локальной MT15_westTG и репозитория Megatec 7f89dfe451. Имена объектов приведены для воспроизведения проверки. Данных карточек здесь нет.

## Структура dbo.tbl_Partners

По sys.columns и sys.types. Ни одна колонка не является IDENTITY. Прочерк в последней колонке означает отсутствие DEFAULT. Для строк указан размер объявления. timestamp — двоичная версия строки SQL Server.

| Столбец | Тип | NULL допустим | DEFAULT |
| --- | --- | --- | --- |
| PR_KEY | int | нет | — |
| PR_FULLNAME | varchar(160) | нет | — |
| PR_NAME | varchar(140) | нет | — |
| PR_NAMEENG | varchar(80) | да | — |
| PR_BOSSNAME | varchar(40) | да | — |
| PR_BOSS | varchar(50) | да | — |
| PR_MALE | smallint | да | — |
| PR_MAINMEN | varchar(45) | да | — |
| PR_MAINMENPHONE | varchar(50) | да | — |
| PR_DISCOUNT | float | да | — |
| PR_ACCOUNT | varchar(200) | да | — |
| PR_ADRESS | varchar(330) | да | — |
| PR_PHONES | varchar(254) | да | — |
| PR_FAX | varchar(120) | да | — |
| PR_EMAIL | varchar(50) | да | — |
| PR_CTKEY | int | да | — |
| PR_CREATOR | int | нет | — |
| PR_AGENTDOGOVOR | varchar(12) | да | — |
| PR_TYPE | bigint | да | — |
| PR_CITY | varchar(50) | да | — |
| PR_WEBAGENT | int | да | — |
| PR_AGENTDATE | datetime | да | — |
| PR_AGENTDOGOVOR2 | varchar(12) | да | — |
| PR_AGENTDATE2 | datetime | да | — |
| PR_FAX1 | varchar(20) | да | — |
| PR_REMARK | varchar(254) | да | — |
| PR_CREATEDATE | datetime | да | — |
| PR_UPDATEDATE | datetime | да | — |
| PR_ART | int | да | — |
| PR_USERLAST | int | да | — |
| PR_COD | varchar(6) | да | — |
| ROWID | timestamp | нет | — |
| PR_Filial | int | нет | ((0)) |
| PR_DateLastContact | datetime | да | — |
| PR_ExchangePwd | varchar(20) | да | — |
| PR_GUID | varchar(40) | да | — |
| PR_ExchangeData | binary(50) | да | — |
| PR_DOGOVORTYPE | smallint | нет | ((0)) |
| PR_ICQ | varchar(50) | да | — |
| PR_GDS_PREFIX | varchar(50) | да | — |
| PR_GDS_SUFFIX | varchar(50) | да | — |
| PR_OWNER | int | да | — |
| PR_IPAddress | varchar(80) | да | — |
| PR_Deleted | smallint | нет | ((0)) |
| PR_LICENSENUMBER | varchar(50) | да | (NULL) |
| PR_ADDITIONALINFO | varchar(50) | да | (NULL) |
| PR_LEGALADDRESS | varchar(350) | да | (NULL) |
| PR_INN | varchar(30) | да | (NULL) |
| PR_FOREIGNACCINFO | varchar(30) | да | (NULL) |
| PR_KPP | varchar(30) | да | (NULL) |
| PR_CODEOKONH | varchar(30) | да | (NULL) |
| PR_CODEOKPO | varchar(30) | да | (NULL) |
| PR_HOMEPAGE | varchar(100) | да | (NULL) |
| PR_PGKEY | int | нет | ((0)) |
| PR_BLOCKEDFORANNUL | smallint | нет | ((0)) |
| PR_POSTINDEX | varchar(6) | да | (NULL) |
| PR_LEGALPOSTINDEX | varchar(6) | да | (NULL) |
| PR_RegisterSeries | varchar(10) | да | — |
| PR_RegisterNumber | varchar(50) | да | — |
| PR_WebServiceUrl | varchar(150) | да | — |
| PR_PrivatePerson | bit | нет | ((0)) |
| pr_sortOrder | int | нет | ((0)) |
| PK_RLID | int | да | — |
| PR_EMPHONE | varchar(254) | да | — |
| PR_OGRN | varchar(30) | да | — |
| PR_ACTBASED | varchar(max) | да | — |
| PR_TAXATIONSYSTEM | bit | да | — |
| PR_COMMENT | nvarchar(max) | да | — |
| PR_OKVED | varchar(10) | да | — |
| PR_EFRTA | varchar(12) | да | — |
| PR_NETNAME | nvarchar(30) | да | — |
| PR_RESERVATIONBRANCH | int | да | — |

### Индексы

| Индекс | Тип | Уникальный | Столбец |
| --- | --- | --- | --- |
| PK__PARTNERS__2645B050 | CLUSTERED PK | да | PR_KEY |
| X_PARTNERS | NONCLUSTERED | да | PR_KEY |
| X_PARTNERSCITY | NONCLUSTERED | нет | PR_CTKEY |
| X_PARTNERSTYPE | NONCLUSTERED | нет | PR_TYPE |
| IX_tbl_Partners_EMAIL | NONCLUSTERED | нет | PR_EMAIL |
| IX_PR_FILIAL | NONCLUSTERED | нет | PR_Filial |

## Все прямые внешние ключи

По sys.foreign_key_columns и sys.foreign_keys. Направление от ссылающегося столбца к целевому. Все 128 ограничений включены. «Доверен» означает is_not_trusted = 0. Отсутствие доверия означает, что SQL Server не подтверждает проверку всех ранее внесённых данных. Само по себе это не доказывает наличие нарушения.

### Исходящие (3)

| Источник | Цель | Ограничение | NULL | DELETE | UPDATE | Доверен |
| --- | --- | --- | --- | --- | --- | --- |
| dbo.tbl_Partners.PK_RLID | dbo.Role.RL_ID | FK_tbl_Partners_Role | да | NO_ACTION | NO_ACTION | нет |
| dbo.tbl_Partners.PR_CTKEY | dbo.CityDictionary.CT_KEY | FK_tbl_Partners_CityDictionary | да | NO_ACTION | NO_ACTION | нет |
| dbo.tbl_Partners.PR_PGKEY | dbo.PrtGroups.PG_Key | PR_PGKey | нет | NO_ACTION | NO_ACTION | нет |

### Входящие (125)

| Источник | Цель | Ограничение | NULL | DELETE | UPDATE | Доверен |
| --- | --- | --- | --- | --- | --- | --- |
| dbo.BlankRanges.BR_PRKEY | dbo.tbl_Partners.PR_KEY | FK_BlankRanges_tbl_Partners | да | NO_ACTION | NO_ACTION | да |
| dbo.Calls.CS_PrKey | dbo.tbl_Partners.PR_KEY | FK_Call_Statistic_tbl_Partners | нет | CASCADE | NO_ACTION | нет |
| dbo.CostOffers.CO_PartnerKey | dbo.tbl_Partners.PR_KEY | FK_CostOffers_Partners | нет | NO_ACTION | NO_ACTION | да |
| dbo.Discounts.DS_PRKEY | dbo.tbl_Partners.PR_KEY | DS_PRKEY | нет | CASCADE | NO_ACTION | да |
| dbo.Documents.DC_PartnerKey | dbo.tbl_Partners.PR_KEY | FK_Documents_tbl_Partners | да | NO_ACTION | NO_ACTION | да |
| dbo.DUP_USER.US_PRKEY | dbo.tbl_Partners.PR_KEY | FK_Dup_User_tbl_Partners | да | NO_ACTION | NO_ACTION | да |
| dbo.ExternalSystems.ES_PRKey | dbo.tbl_Partners.PR_KEY | FK_ExternalSystems_tbl_Partners | да | CASCADE | NO_ACTION | да |
| dbo.FIN_ADVREPORT.AR_FRKEY | dbo.tbl_Partners.PR_KEY | FK_AR_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_ADVREPORT.AR_PRKEY | dbo.tbl_Partners.PR_KEY | FK_AR_PRKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_ADVREPORT_LINES.ARL_PRKEY | dbo.tbl_Partners.PR_KEY | FK__ARL_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_BANKEXTRACT.BE_FRKEY | dbo.tbl_Partners.PR_KEY | FK_BE_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_BANKS.BN_FRKEY | dbo.tbl_Partners.PR_KEY | FK_BN_FRKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_BANKS.BN_PRKEY | dbo.tbl_Partners.PR_KEY | FK__BN_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_BILL.BI_FRKEY | dbo.tbl_Partners.PR_KEY | FK_BI_FRKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_BILL.BI_PARTNERKEY | dbo.tbl_Partners.PR_KEY | FK_BI_PARTNERKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_BILL_OUT.BI_PARTNERKEY | dbo.tbl_Partners.PR_KEY | FK__BI_PARTNERKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_BillRepayment.BR_FRKey | dbo.tbl_Partners.PR_KEY | Repey_Partner | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_BINPMENT.BP_PRKEY | dbo.tbl_Partners.PR_KEY | FK_BP_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_BOUTPMENT.BP_PRKEY | dbo.tbl_Partners.PR_KEY | FK_BOP_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_CASHDESKS.CD_FRKEY | dbo.tbl_Partners.PR_KEY | FK_CD_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_CHARGE.FC_FRKEY | dbo.tbl_Partners.PR_KEY | FK_FC_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_CompanyBank.CB_CompanyKey | dbo.tbl_Partners.PR_KEY | FK__FIN_Compa__CB_Co__48A6A1B1 | да | NO_ACTION | NO_ACTION | да |
| dbo.FIN_CompanyBank.CB_FilialKey | dbo.tbl_Partners.PR_KEY | FK__FIN_Compa__CB_Fi__499AC5EA | нет | CASCADE | NO_ACTION | да |
| dbo.FIN_CompanyCashDesk.CCD_CompanyChargesKey | dbo.tbl_Partners.PR_KEY | FK__FIN_Compa__CCD_C__170F461D | нет | NO_ACTION | NO_ACTION | да |
| dbo.FIN_CompanyCashDesk.CCD_CompanyRequirementsKey | dbo.tbl_Partners.PR_KEY | FK__FIN_Compa__CCD_C__18036A56 | нет | NO_ACTION | NO_ACTION | да |
| dbo.FIN_COMREP.CR_PARTNERKEY | dbo.tbl_Partners.PR_KEY | FK_CR_PARTNERKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_COMREPLINE.CRL_CUSTOMER | dbo.tbl_Partners.PR_KEY | FK_CRL_CUSTOMER | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_CRNOTE.CN_FRKEY | dbo.tbl_Partners.PR_KEY | FK_CN_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_CRNOTE.CN_PARTNER | dbo.tbl_Partners.PR_KEY | FK_CN_PARTNER | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_DOCUMENTS.DC_FRKEY | dbo.tbl_Partners.PR_KEY | FK_DC_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_DOCUMENTS.DC_PARTNERKEY | dbo.tbl_Partners.PR_KEY | FK_DC_PARTNERKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_EmpJob.EJ_PRKEY | dbo.tbl_Partners.PR_KEY | EmpJob_FK_PRKey | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_INCORDERS.IO_PARTNERKEY | dbo.tbl_Partners.PR_KEY | FK_IO_PARTNERKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_INCPAYMENTS.IN_FRKEY | dbo.tbl_Partners.PR_KEY | FK_IN_FRKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_INCPAYMENTS.IN_PARTNERKEY | dbo.tbl_Partners.PR_KEY | FK_IN_PARTNERKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_INT_APPLICATION.IAP_FIRM | dbo.tbl_Partners.PR_KEY | FK__IAP_FRIM | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_INT_APPLICATION.IAP_PARTNER | dbo.tbl_Partners.PR_KEY | FK__IAP_PARTNER | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_MATSUPPLY.MS_FRKEY | dbo.tbl_Partners.PR_KEY | FK_MS_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_MATSUPPLY.MS_PRKEY | dbo.tbl_Partners.PR_KEY | FK__MA_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_MATUSING.MU_FRKEY | dbo.tbl_Partners.PR_KEY | FK_MU_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_MONEYTRANS.MT_FRKEY | dbo.tbl_Partners.PR_KEY | FK_MT_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_MUTUALSETTLEMENT.MS_CR_FRKEY | dbo.tbl_Partners.PR_KEY | FK_FIN_MUTUALSETTLEMENT_tbl_Partners_MS_CR_FRKEY | нет | NO_ACTION | NO_ACTION | да |
| dbo.FIN_MUTUALSETTLEMENT.MS_CR_PRKEYCR | dbo.tbl_Partners.PR_KEY | FK_FIN_MUTUALSETTLEMENT_tbl_Partners_MS_CR_PRKEYCR | нет | NO_ACTION | NO_ACTION | да |
| dbo.FIN_MUTUALSETTLEMENT.MS_CR_PRKEYDT | dbo.tbl_Partners.PR_KEY | FK_FIN_MUTUALSETTLEMENT_tbl_Partners_MS_CR_PRKEYDT | нет | NO_ACTION | NO_ACTION | да |
| dbo.FIN_MUTUALSETTLEMENT.MS_DT_FRKEY | dbo.tbl_Partners.PR_KEY | FK_FIN_MUTUALSETTLEMENT_tbl_Partners_MS_DT_FRKEY | нет | NO_ACTION | NO_ACTION | да |
| dbo.FIN_MUTUALSETTLEMENT.MS_DT_PRKEYCR | dbo.tbl_Partners.PR_KEY | FK_FIN_MUTUALSETTLEMENT_tbl_Partners_MS_DT_PRKEYCR | нет | NO_ACTION | NO_ACTION | да |
| dbo.FIN_MUTUALSETTLEMENT.MS_DT_PRKEYDT | dbo.tbl_Partners.PR_KEY | FK_FIN_MUTUALSETTLEMENT_tbl_Partners_MS_DT_PRKEYDT | нет | NO_ACTION | NO_ACTION | да |
| dbo.FIN_OFFICES.OF_FRKEY | dbo.tbl_Partners.PR_KEY | FK_OF_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_OPERATIONLINES.OPL_CR_PRKEY | dbo.tbl_Partners.PR_KEY | FK__OPL_CR_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_OPERATIONLINES.OPL_DT_PRKEY | dbo.tbl_Partners.PR_KEY | FK__OPL_DT_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_OPERATIONLINES.OPL_FRKEY | dbo.tbl_Partners.PR_KEY | FK__OPL_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_OPERATIONS.OP_FRKEY | dbo.tbl_Partners.PR_KEY | FK_OP_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_OUTAGENTREP.AR_FRKEY | dbo.tbl_Partners.PR_KEY | FK_FIN_OUTAGENTREP_tbl_Partners_TP_FRKEY | нет | NO_ACTION | NO_ACTION | да |
| dbo.FIN_OUTAGENTREP.AR_PRKEY | dbo.tbl_Partners.PR_KEY | FK_FIN_OUTAGENTREP_tbl_Partners_TP_PRKEY | нет | NO_ACTION | NO_ACTION | да |
| dbo.FIN_OUTORDERS.OO_FRKEY | dbo.tbl_Partners.PR_KEY | FK_OO_FRKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_OUTPAYMENTS.OU_PARTNERKEY | dbo.tbl_Partners.PR_KEY | FK_OU_PARTNERKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_PARTNER_RATES.PT_PRKEY | dbo.tbl_Partners.PR_KEY | FK_PT_PRKEY | нет | CASCADE | NO_ACTION | нет |
| dbo.FIN_PARTNERINFO.PI_FRKEY | dbo.tbl_Partners.PR_KEY | FK_PI_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_PARTNERINFO.PI_PRKEY | dbo.tbl_Partners.PR_KEY | FK_PI_PRKEY | нет | CASCADE | NO_ACTION | нет |
| dbo.FIN_PAYMENT.FP_FRKEY | dbo.tbl_Partners.PR_KEY | FK_FP_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_PAYMENT_SM.FPS_FRKEY | dbo.tbl_Partners.PR_KEY | FK__FPS_FRKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_PAYMENTPLAN.PP_FIRM | dbo.tbl_Partners.PR_KEY | FK_PP_FIRM | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_PAYMENTPLAN.PP_PARTNER | dbo.tbl_Partners.PR_KEY | FK_PP_PARTNER | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_PERMASS_IN_DTL.PAID_PRKEY | dbo.tbl_Partners.PR_KEY | FK__PAID_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_PERMASSET_IN.PAI_FRKEY | dbo.tbl_Partners.PR_KEY | FK__PAI_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_PERMASSET_IN.PAI_PRKEY | dbo.tbl_Partners.PR_KEY | FK__PAI_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_PERMASSETS.PA_FIRM | dbo.tbl_Partners.PR_KEY | FK__PA_FIRM | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_PR_ACCOUNTS.PA_PRKEY | dbo.tbl_Partners.PR_KEY | FK_PA_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_PROCESSING.PRC_FRKEY | dbo.tbl_Partners.PR_KEY | FK_PRC_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_PROVIDER_CASHE.PC_FRKEY | dbo.tbl_Partners.PR_KEY | FK__PC_FRKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_PROVIDER_CASHE.PC_PRKEY | dbo.tbl_Partners.PR_KEY | FK__PC_PRKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_REQUIREMENTS.FR_FRKEY | dbo.tbl_Partners.PR_KEY | FK_FR_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_SALDO.SD_FRKEY | dbo.tbl_Partners.PR_KEY | FK_SD_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_SALDO.SD_PRKEY | dbo.tbl_Partners.PR_KEY | FK_SD_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_SALDOSET.SS_FIRM | dbo.tbl_Partners.PR_KEY | FK__SS_FIRM | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_SERVICEACT.SA_FRKEY | dbo.tbl_Partners.PR_KEY | FK_SA_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_SERVICEACT.SA_PRKEY | dbo.tbl_Partners.PR_KEY | FK_SA_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_SMPAYMENTS.SP_FRKEY | dbo.tbl_Partners.PR_KEY | FK_SP_FRKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_Staff.ST_PRKey | dbo.tbl_Partners.PR_KEY | FIN_Staff_Company | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_SUBMANS.SM_FRKEY | dbo.tbl_Partners.PR_KEY | FK_SM_FRKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_TDCLOSE.TD_FRKEY | dbo.tbl_Partners.PR_KEY | FK_TD_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_TOURCALC.TC_FRKEY | dbo.tbl_Partners.PR_KEY | FK_TC_FRKEY | да | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_TRANLIST.TL_FRKEY | dbo.tbl_Partners.PR_KEY | FK_TL_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_TRANLIST.TL_PARTNERKEY | dbo.tbl_Partners.PR_KEY | FK_TL_PARTNERKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_TRANLIST_ED.TLE_PRKEY | dbo.tbl_Partners.PR_KEY | FK_FIN_TRANLIST_ED_tbl_Partners | да | NO_ACTION | NO_ACTION | да |
| dbo.FIN_TRANLIST_OPER.TLO_FRKEY | dbo.tbl_Partners.PR_KEY | FK_TLO_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_TRANSACTIONS.TR_CR_PRKEY | dbo.tbl_Partners.PR_KEY | FK_TR_CR_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_TRANSACTIONS.TR_DT_PRKEY | dbo.tbl_Partners.PR_KEY | FK_TR_DT_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_TRANSACTIONS.TR_FRKEY | dbo.tbl_Partners.PR_KEY | FK_TR_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_TRANSFERPAYMENT.TP_FRKEY | dbo.tbl_Partners.PR_KEY | FK_FIN_TRANSFERPAYMENT_tbl_Partners_TP_FRKEY | нет | NO_ACTION | NO_ACTION | да |
| dbo.FIN_TRANSFERPAYMENT.TP_PRKEY | dbo.tbl_Partners.PR_KEY | FK_FIN_TRANSFERPAYMENT_tbl_Partners_TP_PRKEY | нет | NO_ACTION | NO_ACTION | да |
| dbo.FIN_WAYBILL.WB_FRKEY | dbo.tbl_Partners.PR_KEY | FK_WB_FRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.FIN_WAYBILL.WB_PARTNERKEY | dbo.tbl_Partners.PR_KEY | FK__WB_PARTNERKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.HOTELACCFORM.HF_PRKey | dbo.tbl_Partners.PR_KEY | AX_HF_PRKEY | нет | CASCADE | NO_ACTION | нет |
| dbo.IL_IncPartners.ILIP_PRKey | dbo.tbl_Partners.PR_KEY | FK__IL_IncPar__ILIP___6013F5E0 | нет | CASCADE | NO_ACTION | нет |
| dbo.InsAgents.IAG_AGENTKEY | dbo.tbl_Partners.PR_KEY | FK_InsAgents_tbl_Partners1 | да | NO_ACTION | NO_ACTION | да |
| dbo.InsAgents.IAG_PRKEY | dbo.tbl_Partners.PR_KEY | FK_InsAgents_tbl_Partners | нет | NO_ACTION | NO_ACTION | да |
| dbo.InsBordero.IBR_PRKEY | dbo.tbl_Partners.PR_KEY | FK_InsBordero_tbl_Partners | нет | NO_ACTION | NO_ACTION | да |
| dbo.InsFinReport.IFR_PRKEY | dbo.tbl_Partners.PR_KEY | FK__InsFinRep__IFR_P__10030024 | нет | NO_ACTION | NO_ACTION | да |
| dbo.InsuranceSystems.ISY_PRKey | dbo.tbl_Partners.PR_KEY | FK_InsuranceSystems_tbl_Partners | нет | NO_ACTION | CASCADE | нет |
| dbo.Mappings_Old.MP_PRKey | dbo.tbl_Partners.PR_KEY | FK_MP_PRKey | нет | CASCADE | NO_ACTION | нет |
| dbo.PartnerCalendarLinkers.PCL_PartnerKey | dbo.tbl_Partners.PR_KEY | FK_PartnerCalendarLinkers_tbl_Partners | нет | CASCADE | NO_ACTION | да |
| dbo.PartnerContactLinks.PCL_PartnerKey | dbo.tbl_Partners.PR_KEY | FK_PartnerContactLinks_tbl_Partners | нет | CASCADE | NO_ACTION | да |
| dbo.PartnerEvents.PE_PARTNERID | dbo.tbl_Partners.PR_KEY | FK_PartnerEvents_tbl_Partners | нет | NO_ACTION | NO_ACTION | да |
| dbo.PRConsolidation.PRC_PRKey | dbo.tbl_Partners.PR_KEY | FK__PRConsoli__PRC_P__5E2BAD6E | нет | NO_ACTION | NO_ACTION | нет |
| dbo.PRConsolidation.PRC_PRKeyMain | dbo.tbl_Partners.PR_KEY | FK__PRConsoli__PRC_P__5D378935 | нет | NO_ACTION | NO_ACTION | нет |
| dbo.PrintDocumentsRules.PDR_AgentKey | dbo.tbl_Partners.PR_KEY | FK_PrintDocumentsRules_tbl_Partners_Agent | да | NO_ACTION | NO_ACTION | да |
| dbo.PrintDocumentsRules.PDR_FilialKey | dbo.tbl_Partners.PR_KEY | FK_PrintDocumentsRules_tbl_Partners_Filial | да | CASCADE | NO_ACTION | да |
| dbo.Profiles.PF_PRKEY | dbo.tbl_Partners.PR_KEY | FK_Profiles_tbl_Partners | нет | CASCADE | CASCADE | нет |
| dbo.ProTourQuotes.PTQ_PartnerKey | dbo.tbl_Partners.PR_KEY | FK_ProTourQuotes_Partners | нет | CASCADE | NO_ACTION | нет |
| dbo.PrtBonuses.PB_PRKey | dbo.tbl_Partners.PR_KEY | FK_PrtBonus_tbl_Partners | да | NO_ACTION | NO_ACTION | да |
| dbo.PrtDeps.PDP_PRKey | dbo.tbl_Partners.PR_KEY | PDP_PRKey | нет | CASCADE | NO_ACTION | нет |
| dbo.PrtDogs.PD_PRKey | dbo.tbl_Partners.PR_KEY | PD_PRKey | нет | CASCADE | NO_ACTION | нет |
| dbo.PrtTypesToPartners.PTP_PRKey | dbo.tbl_Partners.PR_KEY | FK_PrtTypesToPartners_tbl_Partners | нет | CASCADE | CASCADE | нет |
| dbo.PrtWarns.PW_PRKey | dbo.tbl_Partners.PR_KEY | PW_PRKey | нет | CASCADE | NO_ACTION | нет |
| dbo.ReportSettingsByWeb.RSW_PRKEY | dbo.tbl_Partners.PR_KEY | FK_ReportSettingsByWeb_tbl_Partners | да | NO_ACTION | NO_ACTION | да |
| dbo.Role.RL_PRKEY | dbo.tbl_Partners.PR_KEY | FK_Role_tbl_Partners | да | NO_ACTION | NO_ACTION | да |
| dbo.SendMail.SM_PRKEY | dbo.tbl_Partners.PR_KEY | FK_SendMail_tbl_Partners | да | NO_ACTION | NO_ACTION | нет |
| dbo.ServiceLink.LS_PRKE2 | dbo.tbl_Partners.PR_KEY | LS_PRKE2 | да | NO_ACTION | NO_ACTION | нет |
| dbo.tbl_Costs.CS_PRKEY | dbo.tbl_Partners.PR_KEY | CS_PRKEY | нет | NO_ACTION | NO_ACTION | нет |
| dbo.tbl_Dogovor.DG_FilialKey | dbo.tbl_Partners.PR_KEY | AX_DG_FilialKey | нет | NO_ACTION | NO_ACTION | нет |
| dbo.tbl_Dogovor.DG_PARTNERKEY | dbo.tbl_Partners.PR_KEY | FK_tbl_Dogovor_tbl_Partner | да | NO_ACTION | NO_ACTION | да |
| dbo.TourFilial.TF_PRKEY | dbo.tbl_Partners.PR_KEY | FK_TourFilial_tbl_Partners | нет | NO_ACTION | NO_ACTION | да |
| dbo.TourServiceList.TO_PrKey | dbo.tbl_Partners.PR_KEY | FK_TourServiceList_tbl_Partners | нет | CASCADE | NO_ACTION | нет |
| dbo.Users.US_PRKey | dbo.tbl_Partners.PR_KEY | FK_Users_tbl_Partners | нет | NO_ACTION | NO_ACTION | да |

## Программная карта замены

Все 65 активных регистраций из `Source/MasterTourService/MasterTourService.Service/InjectModules/RelationHelper/Entity/Partners.cs`. Здесь имена свойств модели, они могут отличаться от имён SQL. В строках 67 и 94 регистрации закомментированы. Для цен действует регистрация на строках 69–72. Эта карта пересекается с FK и не суммируется с ними.

| Строка | Модель и свойство | Особенность |
| --- | --- | --- |
| 25 | Calls.PrKey | — |
| 26 | Documents.PartnerKey | — |
| 27 | DogovorMessages.PRKEY | — |
| 28 | Events.PRKEY | — |
| 29 | ExternalSystems.PRKey | — |
| 30 | FlightBalance.PRKey | — |
| 31 | HOTELACCFORM.PRKey | — |
| 32 | InsAgents.PRKEY | — |
| 33 | InsBlanks.PRKey | — |
| 34 | InsBordero.PRKEY | — |
| 35 | InsCosts.PRKey | — |
| 36 | InsFinReport.PRKEY | — |
| 37 | InsKoef.PRKey | — |
| 38 | InsPolicy.PRKey | — |
| 39 | InsRates.PRKey | — |
| 40 | InsRegions.PRKey | — |
| 41 | InsSettings.PRKey | — |
| 42 | InsTariffPlan.PRKEY | — |
| 43 | InsVariants.PRKey | — |
| 44 | LimitDescriptions.PRKey | — |
| 45 | PartnerCalendarLinkers.PartnerKey | — |
| 46 | PartnerContactLinks.PartnerKey | — |
| 47 | PriceList.CHBackPRKey | — |
| 48 | PriceList.CHPRKey | — |
| 49 | PriceServiceLink.RPPRKEY | — |
| 50 | PrintDocuments.PRKEY | — |
| 51 | Profiles.PRKEY | — |
| 52 | QuotaPriorities.PRKey | — |
| 53 | ReportSettingsByWeb.PRKEY | — |
| 54 | SendMail.PRKEY | — |
| 55 | TourFilial.PRKEY | — |
| 56 | TourServiceList.PrKey | — |
| 57 | Users.PRKey | — |
| 58 | Visitors.PrKey | — |
| 59 | ServiceLink.PRKE2 | — |
| 60 | ReportTemplates.PRKey | — |
| 61 | MIS_Quotas.PartnerKey | — |
| 62 | MappingCosts.PRKey | — |
| 63 | Communication.PRKey | — |
| 64 | Bill.PrKey | — |
| 65 | TurService.PartnerKey | — |
| 71 | tbl_Costs.PRKey | CustomHasChilds через co_partnerkey |
| 87 | StopSales.PRKey | — |
| 88 | Quotas.PRKey | — |
| 89 | PrtTypesToPartners.PRKey | — |
| 90 | PrtDeps.PRKey | — |
| 91 | PrtBonus.PRKey | — |
| 92 | Payments.PM_PRKey | — |
| 93 | Mappings.PRKey | — |
| 95 | CostOffers.PartnerKey | — |
| 96 | ObjectGroupLinks.ObjID | Только MainPartner |
| 97 | tbl_DogovorList.PartnerKey | — |
| 98 | BlankRange.PRKey | — |
| 99 | Discount.PRKey | — |
| 103 | tbl_Dogovor.PartnerKey | ForceHardReplace |
| 108 | tbl_Dogovor.FilialKey | — |
| 110 | DUP_USER.PRKey | — |
| 111 | PrtAccounts.PRKey | — |
| 112 | PartnerWarnings.PW_PRKey | — |
| 113 | UserList.PRKey | — |
| 114 | AddCosts.PartnerKey | — |
| 115 | PartnerDogovor.PD_PRKey | — |
| 116 | tbl_TurList.PRKey | — |
| 117 | CashbackResults.PrtKey | — |
| 118 | SpecialsRelation.EntityKey | Только SpecialRelationsType.Partner |

## Поля без внешнего ключа для дальнейшей сверки

По sys.tables и sys.columns, кроме самой tbl_Partners. Включены столбцы без исходящего FK, отобранные по подстрокам PRKEY, PARTNER, FILIAL, SUPPLIER, PROVIDER, AGENTKEY, PR_KEY или PRKE1/2. Это поисковая выборка, включая заведомые ложные совпадения (например, флаги, текст, идентификаторы внешних систем). Связи с нейтральными именами вроде EntityKey ищутся отдельно в программной карте.

Для 55 полей типа int выполнен дополнительный LEFT JOIN к полной tbl_Partners по PR_KEY на TOP (10000) непустых значений без сортировки. Это диагностический срез, а не случайная выборка. Числа могут меняться между запусками. «Скрыты» входит в «Совпали». Нули учтены как значения. Прочерк означает отсутствие проверки. Совпадение чисел не доказывает семантику поля.

| Поле | Тип | Проверено | Совпали | Скрыты | ≤ 0 |
| --- | --- | --- | --- | --- | --- |
| dbo.AccmdmentypeGDS.ACG_PROVIDERACCMDMENTYPEID | nvarchar | — | — | — | — |
| dbo.AddCosts.ADC_PartnerKey | int | 320 | 320 | 11 | 132 |
| dbo.AddCostsNewYearDinner.AC_PrKey | int | 0 | 0 | 0 | 0 |
| dbo.Bills.BL_PRKEY | int | 105 | 105 | 9 | 0 |
| dbo.Calls.CS_PRKEYTRANSFER | int | 0 | 0 | 0 | 0 |
| dbo.CategoriesOfHotelGDS.COHG_ProviderHotelCategoryID | nvarchar | — | — | — | — |
| dbo.Communications.CM_PRKey | int | 1294 | 1294 | 0 | 133 |
| dbo.Communications.CM_SumNettoProvider | money | — | — | — | — |
| dbo.CostOfferCrossSaleDate.CSD_PRKey | int | 0 | 0 | 0 | 0 |
| dbo.CostOffersPublications.COP_PRKEY | int | 0 | 0 | 0 | 0 |
| dbo.CostsInsertNumber.CIN_FilialKey | int | 0 | 0 | 0 | 0 |
| dbo.CostsInsertNumber.CIN_SupplierKey | int | 0 | 0 | 0 | 0 |
| dbo.CURR_ACCOUNTS.ac_prkey | int | 0 | 0 | 0 | 0 |
| dbo.Discounts.DS_FILIAL | int | — | — | — | — |
| dbo.DogovorMessages.DM_PRKEY | int | 458 | 458 | 0 | 0 |
| dbo.DUP_USER.US_FilialKey | int | 0 | 0 | 0 | 0 |
| dbo.Events.EV_PRKEY | int | 0 | 0 | 0 | 0 |
| dbo.ExchangeActions.EA_PRKey | int | 0 | 0 | 0 | 0 |
| dbo.ExchangeFilial.EF_IsFilial | bit | — | — | — | — |
| dbo.ExchangeQuotaStops.EQS_PartnerKey | int | 2132 | 2132 | 0 | 2132 |
| dbo.ExchangeWebService.EWS_IsAutoTransferNettoProvider | bit | — | — | — | — |
| dbo.ExchangeWebService.EWS_IsAutoTransferQuotaInMainProvider | bit | — | — | — | — |
| dbo.FIN_ACCOUNTS.FA_PARTNER | smallint | — | — | — | — |
| dbo.FIN_AGENCYBALANCE.Partner | int | — | — | — | — |
| dbo.FIN_AGENCYBALANCE.PartnerName | varchar | — | — | — | — |
| dbo.FIN_COMREP.CR_PROVIDERKEY | int | — | — | — | — |
| dbo.FIN_OPER_TYPES.ot_showinproviders | int | — | — | — | — |
| dbo.FIN_OUTAGENTREP.AR_RECEIVEDBYPARTNER | smallint | — | — | — | — |
| dbo.FIN_OUTAGENTREP.AR_RECEIVEDBYPARTNER_DATE | datetime | — | — | — | — |
| dbo.FIN_OUTAGENTREP.AR_RECEIVEDBYPARTNER_USKEY | int | — | — | — | — |
| dbo.FIN_OUTAGENTREP.AR_SENDTOPARTNER | smallint | — | — | — | — |
| dbo.FIN_OUTAGENTREP.AR_SENDTOPARTNER_DATE | datetime | — | — | — | — |
| dbo.FIN_OUTAGENTREP.AR_SENDTOPARTNER_USKEY | int | — | — | — | — |
| dbo.FIN_OUTORDERS.OO_PARTNERKEY | int | — | — | — | — |
| dbo.FIN_PARTNERINFO.PI_PARTNERSIDENAME | varchar | — | — | — | — |
| dbo.FIN_REQUIREMENTS.FR_PRKEY | int | — | — | — | — |
| dbo.FlightBalance.FB_PRKey | int | 0 | 0 | 0 | 0 |
| dbo.GDSMappings.GM_PROVIDERDICTIONARYITEMID | varchar | — | — | — | — |
| dbo.History.HI_PRKEY | int | 2482 | 2482 | 1 | 157 |
| dbo.HistoryCost.HC_PRKEY | int | 10000 | 10000 | 0 | 0 |
| dbo.HistoryPartner.HP_PRKey | int | 0 | 0 | 0 | 0 |
| dbo.HistoryQuote.HQ_PARTNER | int | — | — | — | — |
| dbo.HotelDictionaryGDS.HDG_ProviderHotelId | nvarchar | — | — | — | — |
| dbo.InsBlanks.IB_PRKey | int | 0 | 0 | 0 | 0 |
| dbo.InsCosts.ICS_PRKey | int | 522 | 522 | 0 | 0 |
| dbo.InsKoef.IK_PRKey | int | 0 | 0 | 0 | 0 |
| dbo.InsPolicy.IP_PRKey | int | 327 | 327 | 0 | 0 |
| dbo.InsRates.IRT_PRKey | int | 0 | 0 | 0 | 0 |
| dbo.InsRegions.IRG_PRKey | int | 1 | 1 | 0 | 0 |
| dbo.InsSettings.IS_PRKey | int | 0 | 0 | 0 | 0 |
| dbo.InsTariffPlan.ITP_PRKEY | int | 1 | 1 | 0 | 0 |
| dbo.InsurancePolicyRisk.IPR_Key | int | — | — | — | — |
| dbo.InsVariants.IV_PRKey | int | 0 | 0 | 0 | 0 |
| dbo.LimitDescriptions.LD_PRKey | int | 18 | 18 | 0 | 0 |
| dbo.MaintenanceDataService.history_crpartner | int | — | — | — | — |
| dbo.MappingCosts.MC_PRKey | int | 0 | 0 | 0 | 0 |
| dbo.Mappings.MP_PRKey | int | 10000 | 10000 | 0 | 9950 |
| dbo.Megatec_StateDataPaging.SDP_AgentKey | int | 0 | 0 | 0 | 0 |
| dbo.Megatec_StateDataPaging.SDP_CheckAllPartnersQuota | smallint | — | — | — | — |
| dbo.MIS_Quotas.MQ_PartnerKey | int | 0 | 0 | 0 | 0 |
| dbo.OldBonus_NotUsed.BN_PRKEY | float | — | — | — | — |
| dbo.OrderHistory_Old.OH_AgentKey | int | — | — | — | — |
| dbo.OrderHistory_Old.OH_PRKey | int | — | — | — | — |
| dbo.Orders_Old.OR_AgentKey | int | — | — | — | — |
| dbo.Orders_Old.OR_PRKEY | int | — | — | — | — |
| dbo.PansionGDS.PNG_ProviderDictionaryItemCode | nvarchar | — | — | — | — |
| dbo.PansionGDS.PNG_ProviderDictionaryItemId | nvarchar | — | — | — | — |
| dbo.PansionGDS.PNG_ProviderDictionaryItemName | nvarchar | — | — | — | — |
| dbo.Payments.PM_FilialKey | int | 2029 | 2029 | 19 | 29 |
| dbo.Payments.PM_PRKey | int | 2029 | 2004 | 9 | 340 |
| dbo.Places.PL_PRKEY | int | 40 | 13 | 0 | 13 |
| dbo.PriceList.PL_CHBackPRKey | int | 0 | 0 | 0 | 0 |
| dbo.PriceList.PL_CHPRKey | int | 0 | 0 | 0 | 0 |
| dbo.PriceServiceLink.PS_RPPRKEY | int | 10000 | 10000 | 0 | 0 |
| dbo.PrintDocuments.DC_PRKEY | int | 0 | 0 | 0 | 0 |
| dbo.PrtAccounts.PA_PRKey | int | 1013 | 1006 | 11 | 3 |
| dbo.QuotaParts.QP_AgentKey | int | 61 | 60 | 0 | 0 |
| dbo.QuotaParts.QP_FilialKey | int | 0 | 0 | 0 | 0 |
| dbo.QuotaPriorities.QPR_PRKey | int | 2 | 2 | 0 | 2 |
| dbo.Quotas.QT_PRKey | int | 987 | 987 | 61 | 466 |
| dbo.ReportTemplates.RT_PRKEY | int | 563 | 1 | 0 | 1 |
| dbo.ResortsGDS.RSG_PROVIDERRESORTID | nvarchar | — | — | — | — |
| dbo.RIV_DG_PROVIDERS.DGP_PROVIDER | int | — | — | — | — |
| dbo.RoomsCategoryGDS.RMG_ProviderRoomCategoryId | nvarchar | — | — | — | — |
| dbo.RoomsCategoryGDS.RMG_ProviderRoomCategoryName | nvarchar | — | — | — | — |
| dbo.RoomsGDS.RMG_ProviderRoomId | nvarchar | — | — | — | — |
| dbo.RoomsGDS.RMG_ProviderRoomName | nvarchar | — | — | — | — |
| dbo.Service.SV_ISPARTNERBASEDON | smallint | — | — | — | — |
| dbo.ServiceLink.LS_PRKEY | int | 38 | 38 | 0 | 0 |
| dbo.ServicePrices.SP_PRKey | int | 0 | 0 | 0 | 0 |
| dbo.SpecialsRelations.SPR_Key | int | — | — | — | — |
| dbo.StopSales.SS_PRKey | int | 10000 | 9809 | 423 | 1285 |
| dbo.TariffGDS.TFG_ProviderCode | varchar | — | — | — | — |
| dbo.TariffGDS.TFG_ProviderHotelCode | varchar | — | — | — | — |
| dbo.tbl_costsshipOld.CS_PRKEY | int | — | — | — | — |
| dbo.tbl_Dogovor.DG_CodePartner | varchar | — | — | — | — |
| dbo.tbl_DogovorList.DL_DOGCODEPARTNER | nvarchar | — | — | — | — |
| dbo.tbl_DogovorList.DL_ISSENDPARTNER | bit | — | — | — | — |
| dbo.tbl_DogovorList.DL_PARTNERKEY | int | 10000 | 10000 | 0 | 35 |
| dbo.tbl_Quotes_Old.QT_PRKEY | int | — | — | — | — |
| dbo.tbl_TurList.TL_PRKey | int | 0 | 0 | 0 | 0 |
| dbo.TestCalculationServiceLists.TS_OpPartnerKey | int | 0 | 0 | 0 | 0 |
| dbo.TourDataIntegration.PartnersId | nvarchar | — | — | — | — |
| dbo.TurService.TS_PARTNERKEY | int | 2287 | 2281 | 0 | 0 |
| dbo.UserList.US_PRKEY | int | 118 | 118 | 0 | 11 |
| dbo.Visitors.VS_PrKey | int | 0 | 0 | 0 | 0 |

## SQL-объекты с прямой зависимостью

По sys.sql_expression_dependencies для referenced_id в паре dbo.tbl_Partners и dbo.Partners. В dbo найдено 48 объектов, один ссылается на оба источника. Ещё 111 объектов в других схемах — представления с именем Partners. Они сгруппированы, чтобы не публиковать имена пользовательских схем. Динамический SQL и зависимости через промежуточные представления могут отсутствовать.

| Объект dbo | Тип | Ссылается на |
| --- | --- | --- |
| FIN_DOGOVOR_SV_PROVIDER_NAME | SQL_SCALAR_FUNCTION | Partners |
| FIN_GetDogovorNettoPT | SQL_SCALAR_FUNCTION | Partners |
| FIN_GetDogovorProvidersNames | SQL_SCALAR_FUNCTION | Partners |
| FIN_GetDogProvidersPaidStr | SQL_SCALAR_FUNCTION | Partners |
| FIN_GetDogType | SQL_SCALAR_FUNCTION | Partners |
| RIV_GETCUSTOMERTYPE | SQL_SCALAR_FUNCTION | Partners |
| RIV_GETDG_SALEOFFICE | SQL_SCALAR_FUNCTION | Partners |
| CheckPrivatePerson | SQL_STORED_PROCEDURE | tbl_Partners |
| FIN_DOCHISTORY_PRC | SQL_STORED_PROCEDURE | Partners |
| FIN_GetDogovorCFO | SQL_STORED_PROCEDURE | Partners |
| FIN_S7_AgencyBalance | SQL_STORED_PROCEDURE | Partners |
| GetPartnerCommission | SQL_STORED_PROCEDURE | Partners |
| GetQuotaLoadListData | SQL_STORED_PROCEDURE | Partners |
| GetQuotaLoadListData_N | SQL_STORED_PROCEDURE | Partners |
| GetServiceList | SQL_STORED_PROCEDURE | Partners |
| GetStopSaleListData | SQL_STORED_PROCEDURE | Partners |
| InsDogovor | SQL_STORED_PROCEDURE | Partners |
| INSUPDPARTNER | SQL_STORED_PROCEDURE | Partners |
| LoadProtourQuotes | SQL_STORED_PROCEDURE | Partners |
| Maintenance_CleanCosts_Run | SQL_STORED_PROCEDURE | tbl_Partners |
| Maintenance_CleanCostsGDS_Run | SQL_STORED_PROCEDURE | tbl_Partners |
| Maintenance_CleanCostsOffers_Run | SQL_STORED_PROCEDURE | tbl_Partners |
| Maintenance_CleanSpecials_Run | SQL_STORED_PROCEDURE | tbl_Partners |
| MakePutName | SQL_STORED_PROCEDURE | Partners |
| mwGetUsers | SQL_STORED_PROCEDURE | tbl_Partners |
| U_HistoryDogovor | SQL_STORED_PROCEDURE | Partners |
| T_CalendarDeadlinesChange | SQL_TRIGGER | Partners |
| T_CalendarExclusionsEventChange | SQL_TRIGGER | Partners |
| T_CalendarRegionChange | SQL_TRIGGER | Partners |
| T_DogovorListUpdate | SQL_TRIGGER | Partners |
| T_DogovorUpdate | SQL_TRIGGER | Partners |
| T_DogovorUpdate | SQL_TRIGGER | tbl_Partners |
| T_DUP_USER_INSERT | SQL_TRIGGER | tbl_Partners |
| T_PartnerCalendarLinkerChange | SQL_TRIGGER | Partners |
| T_PaymentsChange | SQL_TRIGGER | Partners |
| T_QuotaDetailsChange | SQL_TRIGGER | Partners |
| T_QuotaObjectsChange | SQL_TRIGGER | Partners |
| T_QuotaPartsChange | SQL_TRIGGER | Partners |
| T_SchedulesChange | SQL_TRIGGER | Partners |
| T_StopSalesChange | SQL_TRIGGER | Partners |
| TR_FIN_PARTNERINFO_INS | SQL_TRIGGER | Partners |
| TR_FIN_PARTNERINFO_UPD | SQL_TRIGGER | Partners |
| FIN_TransactionsOrder | VIEW | Partners |
| FIN_VW_KASSA | VIEW | Partners |
| HomeCity | VIEW | Partners |
| InsBorderoInfo | VIEW | Partners |
| InsFinReportInfo | VIEW | Partners |
| InsPolicyInfo | VIEW | Partners |
| Partners | VIEW | tbl_Partners |

У самой таблицы два включённых триггера по sys.triggers — AX_PARTNERS_CHANGE и T_PartnerUpdate. Привязка триггера к родителю учитывается отдельно.
