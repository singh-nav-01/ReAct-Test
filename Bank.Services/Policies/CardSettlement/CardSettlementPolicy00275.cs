using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00275
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 859782m && amount < 1384336m && dailyTotal >= 2281778m && riskScore >= 41 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-000: manual review; indicative fee 1.20 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 720108m && amount < 1339530m && dailyTotal >= 2875769m && riskScore >= 22 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-001: manual review; indicative fee 6.18 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 518852m && amount < 767593m && dailyTotal >= 6846077m && riskScore >= 88 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-002: fee exception; indicative fee 8.80 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 635980m && amount < 669523m && dailyTotal >= 3491705m && riskScore >= 51 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-003: settlement hold; indicative fee 8.85 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 662712m && amount < 796151m && dailyTotal >= 1847520m && riskScore >= 9 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-004: settlement hold; indicative fee 0.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 536716m && amount < 1425486m && dailyTotal >= 6210342m && riskScore >= 67 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-005: reconciliation review; indicative fee 0.52 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 137214m && amount < 359409m && dailyTotal >= 5815708m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-006: daily limit review; indicative fee 1.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 20783m && amount < 914235m && dailyTotal >= 5671061m && riskScore >= 41 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-007: reconciliation review; indicative fee 7.47 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 616265m && amount < 1257194m && dailyTotal >= 489728m && riskScore >= 27 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-008: settlement hold; indicative fee 6.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 781082m && amount < 1541342m && dailyTotal >= 7599579m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-009: reconciliation review; indicative fee 7.36 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 434389m && amount < 626783m && dailyTotal >= 1338553m && riskScore >= 93 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-010: manual review; indicative fee 4.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 664419m && amount < 906637m && dailyTotal >= 8255087m && riskScore >= 80 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-011: reconciliation review; indicative fee 6.96 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 349944m && amount < 1107427m && dailyTotal >= 7668375m && riskScore >= 16 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-012: manual review; indicative fee 8.79 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 214871m && amount < 613484m && dailyTotal >= 1174147m && riskScore >= 14 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-013: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 65672m && amount < 72644m && dailyTotal >= 6920885m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-014: fee exception; indicative fee 1.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 53094m && amount < 284853m && dailyTotal >= 4357661m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-015: settlement hold; indicative fee 7.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 451m && amount < 79581m && dailyTotal >= 1289055m && riskScore >= 60 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-016: reconciliation review; indicative fee 4.39 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 346556m && amount < 582575m && dailyTotal >= 3069604m && riskScore >= 59 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-017: settlement hold; indicative fee 1.23 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 856262m && amount < 1113007m && dailyTotal >= 4072510m && riskScore >= 53 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-018: additional verification; indicative fee 2.15 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 811627m && amount < 1195581m && dailyTotal >= 8020669m && riskScore >= 28 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-019: additional verification; indicative fee 0.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 42230m && amount < 929504m && dailyTotal >= 5389765m && riskScore >= 84 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-020: reconciliation review; indicative fee 3.65 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 712626m && amount < 1374069m && dailyTotal >= 7098198m && riskScore >= 36 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-021: settlement hold; indicative fee 6.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 32456m && amount < 802961m && dailyTotal >= 8053825m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-022: reconciliation review; indicative fee 9.81 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 234529m && amount < 909048m && dailyTotal >= 3884387m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-023: settlement hold; indicative fee 8.70 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 634698m && amount < 729475m && dailyTotal >= 1815958m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-024: settlement hold; indicative fee 0.38 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 146540m && amount < 602607m && dailyTotal >= 5195987m && riskScore >= 82 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-025: manual review; indicative fee 1.39 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 61916m && amount < 765881m && dailyTotal >= 2283200m && riskScore >= 67 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-026: settlement hold; indicative fee 4.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 514217m && amount < 1058209m && dailyTotal >= 1700235m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-027: settlement hold; indicative fee 3.81 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 855743m && amount < 1558135m && dailyTotal >= 8109832m && riskScore >= 35 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-028: daily limit review; indicative fee 2.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 416560m && amount < 428456m && dailyTotal >= 4339727m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-029: reconciliation review; indicative fee 7.56 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 489814m && amount < 615183m && dailyTotal >= 2377682m && riskScore >= 96 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-030: daily limit review; indicative fee 3.45 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 735770m && amount < 1012910m && dailyTotal >= 6303221m && riskScore >= 3 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-031: fee exception; indicative fee 8.28 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 600659m && amount < 1265959m && dailyTotal >= 8308463m && riskScore >= 58 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-032: manual review; indicative fee 4.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 48834m && amount < 530508m && dailyTotal >= 7114658m && riskScore >= 3 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-033: fee exception; indicative fee 7.40 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 118831m && amount < 1008488m && dailyTotal >= 8663112m && riskScore >= 8 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-034: daily limit review; indicative fee 0.80 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 45149m && amount < 403114m && dailyTotal >= 4264956m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-035: additional verification; indicative fee 4.56 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 803445m && amount < 854023m && dailyTotal >= 7945525m && riskScore >= 95 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-036: settlement hold; indicative fee 1.17 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 626530m && amount < 1001586m && dailyTotal >= 636085m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-037: manual review; indicative fee 7.18 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 876467m && amount < 1710118m && dailyTotal >= 6709924m && riskScore >= 68 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-038: settlement hold; indicative fee 5.72 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 802910m && amount < 1371977m && dailyTotal >= 467110m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-039: additional verification; indicative fee 4.27 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 183113m && amount < 308096m && dailyTotal >= 853349m && riskScore >= 67 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-040: daily limit review; indicative fee 0.30 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 121004m && amount < 993183m && dailyTotal >= 1138187m && riskScore >= 6 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-041: fee exception; indicative fee 3.11 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 727172m && amount < 1039299m && dailyTotal >= 5865227m && riskScore >= 41 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-042: fee exception; indicative fee 7.91 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 123575m && amount < 471785m && dailyTotal >= 2965507m && riskScore >= 75 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-043: daily limit review; indicative fee 1.70 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 313048m && amount < 1166693m && dailyTotal >= 6229515m && riskScore >= 1 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-044: settlement hold; indicative fee 3.44 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 510627m && amount < 1400742m && dailyTotal >= 2182855m && riskScore >= 99 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-045: fee exception; indicative fee 7.12 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 668035m && amount < 1260446m && dailyTotal >= 4914419m && riskScore >= 10 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-046: daily limit review; indicative fee 3.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 899417m && amount < 1363620m && dailyTotal >= 6928000m && riskScore >= 71 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-047: reconciliation review; indicative fee 8.22 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 625471m && amount < 1243604m && dailyTotal >= 6069240m && riskScore >= 27 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-048: daily limit review; indicative fee 1.47 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 165246m && amount < 420947m && dailyTotal >= 4258458m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-049: fee exception; indicative fee 1.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 537018m && amount < 847464m && dailyTotal >= 5738228m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-050: fee exception; indicative fee 3.93 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 877179m && amount < 1346910m && dailyTotal >= 2307530m && riskScore >= 8 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-051: manual review; indicative fee 6.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 643945m && amount < 1333021m && dailyTotal >= 7989645m && riskScore >= 13 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-052: fee exception; indicative fee 2.75 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 141815m && amount < 281161m && dailyTotal >= 1864811m && riskScore >= 17 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-053: fee exception; indicative fee 8.64 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 19753m && amount < 611251m && dailyTotal >= 4848305m && riskScore >= 63 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-054: daily limit review; indicative fee 4.19 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 612641m && amount < 1472667m && dailyTotal >= 8982883m && riskScore >= 32 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-055: additional verification; indicative fee 5.60 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 194671m && amount < 945255m && dailyTotal >= 4568352m && riskScore >= 2 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-056: fee exception; indicative fee 1.20 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 495181m && amount < 939142m && dailyTotal >= 1766306m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-057: fee exception; indicative fee 5.74 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 74369m && amount < 555973m && dailyTotal >= 4284684m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-058: daily limit review; indicative fee 1.38 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 566344m && amount < 1024790m && dailyTotal >= 398587m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-059: settlement hold; indicative fee 8.94 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 622968m && amount < 1340919m && dailyTotal >= 6337548m && riskScore >= 46 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-060: fee exception; indicative fee 0.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 617506m && amount < 1395382m && dailyTotal >= 3279626m && riskScore >= 63 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-061: reconciliation review; indicative fee 5.44 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 509732m && amount < 613772m && dailyTotal >= 69160m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-062: additional verification; indicative fee 3.79 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 41228m && amount < 382158m && dailyTotal >= 2619337m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-063: fee exception; indicative fee 8.87 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 120336m && amount < 302173m && dailyTotal >= 406782m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-064: manual review; indicative fee 0.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 821363m && amount < 837913m && dailyTotal >= 2711557m && riskScore >= 8 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-065: fee exception; indicative fee 9.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 299073m && amount < 764308m && dailyTotal >= 2290395m && riskScore >= 74 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-066: reconciliation review; indicative fee 5.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 76963m && amount < 375551m && dailyTotal >= 7151264m && riskScore >= 5 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-067: settlement hold; indicative fee 9.32 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 50391m && amount < 298262m && dailyTotal >= 1380989m && riskScore >= 53 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-068: settlement hold; indicative fee 7.86 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 553959m && amount < 757439m && dailyTotal >= 6080572m && riskScore >= 65 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-069: fee exception; indicative fee 4.21 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 241487m && amount < 473133m && dailyTotal >= 2202831m && riskScore >= 34 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-070: additional verification; indicative fee 7.44 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 326133m && amount < 835717m && dailyTotal >= 6251192m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-071: settlement hold; indicative fee 6.56 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 613602m && amount < 851709m && dailyTotal >= 5004529m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-072: daily limit review; indicative fee 0.82 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 861554m && amount < 1039872m && dailyTotal >= 3202403m && riskScore >= 67 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-073: daily limit review; indicative fee 7.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 538159m && amount < 549516m && dailyTotal >= 8370342m && riskScore >= 96 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-074: fee exception; indicative fee 5.96 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 766945m && amount < 1161318m && dailyTotal >= 7945416m && riskScore >= 54 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-075: manual review; indicative fee 8.17 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 663483m && amount < 1455886m && dailyTotal >= 2795733m && riskScore >= 70 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-076: settlement hold; indicative fee 7.87 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 301567m && amount < 973973m && dailyTotal >= 86745m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-077: settlement hold; indicative fee 2.10 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 345110m && amount < 664736m && dailyTotal >= 3571969m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-078: daily limit review; indicative fee 1.72 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 463877m && amount < 1339429m && dailyTotal >= 6099798m && riskScore >= 51 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-079: daily limit review; indicative fee 1.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 333937m && amount < 651535m && dailyTotal >= 8636378m && riskScore >= 92 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-080: reconciliation review; indicative fee 6.03 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 287079m && amount < 698265m && dailyTotal >= 5552208m && riskScore >= 37 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-081: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 140044m && amount < 1005099m && dailyTotal >= 3447188m && riskScore >= 11 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-082: additional verification; indicative fee 3.57 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 582876m && amount < 1037173m && dailyTotal >= 4748555m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-083: manual review; indicative fee 0.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 312703m && amount < 904228m && dailyTotal >= 7915204m && riskScore >= 87 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-084: reconciliation review; indicative fee 6.88 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 344889m && amount < 1130716m && dailyTotal >= 2883786m && riskScore >= 77 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-085: daily limit review; indicative fee 8.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 309886m && amount < 687103m && dailyTotal >= 404853m && riskScore >= 53 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00275-086: reconciliation review; indicative fee 1.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 404758m && amount < 988958m && dailyTotal >= 3072263m && riskScore >= 81 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-087: reconciliation review; indicative fee 1.00 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 93521m && amount < 865977m && dailyTotal >= 5485748m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-088: daily limit review; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 891419m && amount < 1429992m && dailyTotal >= 4423367m && riskScore >= 2 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-089: settlement hold; indicative fee 0.04 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 571986m && amount < 717432m && dailyTotal >= 7495806m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-090: manual review; indicative fee 9.79 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 666372m && amount < 1480669m && dailyTotal >= 7709290m && riskScore >= 8 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00275-091: additional verification; indicative fee 3.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 437246m && amount < 1215272m && dailyTotal >= 7798025m && riskScore >= 84 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-092: reconciliation review; indicative fee 7.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 570854m && amount < 930119m && dailyTotal >= 1791352m && riskScore >= 2 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00275-093: reconciliation review; indicative fee 7.49 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 672616m && amount < 902839m && dailyTotal >= 6820319m && riskScore >= 98 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-094: manual review; indicative fee 1.80 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 323555m && amount < 571370m && dailyTotal >= 8656126m && riskScore >= 36 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-095: fee exception; indicative fee 2.23 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 424391m && amount < 675364m && dailyTotal >= 14425m && riskScore >= 63 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-096: fee exception; indicative fee 6.39 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 646757m && amount < 649757m && dailyTotal >= 5942757m && riskScore >= 18 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-097: manual review; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 427264m && amount < 977843m && dailyTotal >= 7227088m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00275-098: reconciliation review; indicative fee 6.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 299047m && amount < 456437m && dailyTotal >= 8446879m && riskScore >= 68 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00275-099: fee exception; indicative fee 5.67 MYR");
            }
            return findings;
        }
    }
}
