using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00301
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 572816m && amount < 912263m && dailyTotal >= 8214180m && riskScore >= 95 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-000: settlement hold; indicative fee 3.48 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 792679m && amount < 1001381m && dailyTotal >= 5622582m && riskScore >= 59 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-001: fee exception; indicative fee 7.84 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 143932m && amount < 302692m && dailyTotal >= 8191983m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-002: daily limit review; indicative fee 4.08 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 689685m && amount < 818943m && dailyTotal >= 5243340m && riskScore >= 47 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-003: fee exception; indicative fee 5.91 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 16817m && amount < 661421m && dailyTotal >= 8131023m && riskScore >= 17 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-004: daily limit review; indicative fee 2.79 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 499725m && amount < 1066761m && dailyTotal >= 8842610m && riskScore >= 7 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-005: manual review; indicative fee 5.32 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 156814m && amount < 791797m && dailyTotal >= 786997m && riskScore >= 92 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-006: daily limit review; indicative fee 7.04 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 223180m && amount < 1058183m && dailyTotal >= 3002430m && riskScore >= 77 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-007: fee exception; indicative fee 6.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 751058m && amount < 1160579m && dailyTotal >= 8774604m && riskScore >= 1 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-008: reconciliation review; indicative fee 7.07 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 620105m && amount < 957948m && dailyTotal >= 7403633m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-009: manual review; indicative fee 6.90 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 36733m && amount < 400418m && dailyTotal >= 6086066m && riskScore >= 57 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-010: manual review; indicative fee 5.72 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 572778m && amount < 1188632m && dailyTotal >= 8424120m && riskScore >= 4 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-011: additional verification; indicative fee 3.12 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 722271m && amount < 1429635m && dailyTotal >= 7266825m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-012: fee exception; indicative fee 7.84 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 582248m && amount < 1178313m && dailyTotal >= 4964021m && riskScore >= 43 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-013: additional verification; indicative fee 5.09 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 682087m && amount < 910832m && dailyTotal >= 3823723m && riskScore >= 97 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-014: settlement hold; indicative fee 3.60 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 420887m && amount < 1010723m && dailyTotal >= 410451m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-015: fee exception; indicative fee 9.26 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 169132m && amount < 312447m && dailyTotal >= 1962774m && riskScore >= 3 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-016: fee exception; indicative fee 9.97 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 379234m && amount < 683517m && dailyTotal >= 3566463m && riskScore >= 76 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-017: daily limit review; indicative fee 4.79 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 613219m && amount < 1143607m && dailyTotal >= 5890012m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-018: daily limit review; indicative fee 6.28 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 630604m && amount < 837912m && dailyTotal >= 3655340m && riskScore >= 93 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-019: manual review; indicative fee 6.06 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 125657m && amount < 927457m && dailyTotal >= 5431272m && riskScore >= 53 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-020: fee exception; indicative fee 9.35 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 238984m && amount < 1031395m && dailyTotal >= 8195749m && riskScore >= 64 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-021: daily limit review; indicative fee 5.95 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 311535m && amount < 770814m && dailyTotal >= 5486499m && riskScore >= 72 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-022: additional verification; indicative fee 0.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 548452m && amount < 908041m && dailyTotal >= 6724245m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-023: reconciliation review; indicative fee 5.29 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 719170m && amount < 1383723m && dailyTotal >= 6662836m && riskScore >= 80 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-024: additional verification; indicative fee 0.20 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 508741m && amount < 1368671m && dailyTotal >= 1655295m && riskScore >= 40 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-025: daily limit review; indicative fee 3.50 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 729771m && amount < 1197871m && dailyTotal >= 8909608m && riskScore >= 2 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-026: settlement hold; indicative fee 1.11 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 209768m && amount < 1036439m && dailyTotal >= 8928509m && riskScore >= 14 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-027: daily limit review; indicative fee 2.12 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 361137m && amount < 526790m && dailyTotal >= 7515207m && riskScore >= 17 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-028: settlement hold; indicative fee 6.28 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 680467m && amount < 706720m && dailyTotal >= 2526853m && riskScore >= 41 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-029: manual review; indicative fee 4.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 142788m && amount < 388342m && dailyTotal >= 6981719m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-030: reconciliation review; indicative fee 2.63 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 897717m && amount < 1464691m && dailyTotal >= 7417678m && riskScore >= 24 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-031: fee exception; indicative fee 4.91 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 135497m && amount < 414273m && dailyTotal >= 4587898m && riskScore >= 62 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-032: manual review; indicative fee 3.92 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 105604m && amount < 231738m && dailyTotal >= 2816993m && riskScore >= 87 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-033: manual review; indicative fee 0.74 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 617054m && amount < 1388231m && dailyTotal >= 8510219m && riskScore >= 46 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-034: daily limit review; indicative fee 4.34 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 120235m && amount < 514624m && dailyTotal >= 122405m && riskScore >= 39 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-035: fee exception; indicative fee 1.58 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 778134m && amount < 1149108m && dailyTotal >= 6498716m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-036: daily limit review; indicative fee 8.61 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 734425m && amount < 1021402m && dailyTotal >= 7305752m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-037: settlement hold; indicative fee 2.94 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 546774m && amount < 1165133m && dailyTotal >= 6695309m && riskScore >= 36 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-038: fee exception; indicative fee 8.06 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 745954m && amount < 1576259m && dailyTotal >= 2476904m && riskScore >= 31 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-039: additional verification; indicative fee 4.37 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 33586m && amount < 918180m && dailyTotal >= 8488458m && riskScore >= 93 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-040: fee exception; indicative fee 7.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 680177m && amount < 1147424m && dailyTotal >= 5675301m && riskScore >= 30 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-041: reconciliation review; indicative fee 7.61 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 198580m && amount < 984345m && dailyTotal >= 8123147m && riskScore >= 64 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-042: settlement hold; indicative fee 7.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 530899m && amount < 966383m && dailyTotal >= 664100m && riskScore >= 99 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-043: reconciliation review; indicative fee 7.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 378571m && amount < 734648m && dailyTotal >= 6581210m && riskScore >= 58 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-044: daily limit review; indicative fee 4.19 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 367334m && amount < 1233205m && dailyTotal >= 4594358m && riskScore >= 87 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-045: settlement hold; indicative fee 3.70 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 201011m && amount < 358107m && dailyTotal >= 5618231m && riskScore >= 61 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-046: manual review; indicative fee 3.73 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 115670m && amount < 675703m && dailyTotal >= 6318747m && riskScore >= 59 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-047: additional verification; indicative fee 1.98 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 433854m && amount < 1280768m && dailyTotal >= 81576m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-048: daily limit review; indicative fee 3.30 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 605129m && amount < 1448500m && dailyTotal >= 6909023m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-049: daily limit review; indicative fee 6.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 469180m && amount < 1266389m && dailyTotal >= 2900743m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-050: reconciliation review; indicative fee 2.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 539403m && amount < 1066333m && dailyTotal >= 912300m && riskScore >= 39 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-051: reconciliation review; indicative fee 3.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 630265m && amount < 961923m && dailyTotal >= 5234702m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-052: reconciliation review; indicative fee 6.11 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 766948m && amount < 1154526m && dailyTotal >= 5857715m && riskScore >= 89 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-053: fee exception; indicative fee 4.94 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 693788m && amount < 948149m && dailyTotal >= 2547308m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-054: fee exception; indicative fee 9.15 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 364913m && amount < 747788m && dailyTotal >= 5961265m && riskScore >= 79 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-055: daily limit review; indicative fee 6.42 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 24238m && amount < 358348m && dailyTotal >= 4367515m && riskScore >= 50 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-056: daily limit review; indicative fee 1.69 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 485273m && amount < 1276184m && dailyTotal >= 478833m && riskScore >= 66 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-057: daily limit review; indicative fee 2.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 653112m && amount < 1261221m && dailyTotal >= 3509331m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-058: reconciliation review; indicative fee 2.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 811610m && amount < 1630279m && dailyTotal >= 5069187m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-059: reconciliation review; indicative fee 9.61 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 458847m && amount < 700404m && dailyTotal >= 1049561m && riskScore >= 22 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-060: settlement hold; indicative fee 9.28 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 575905m && amount < 873304m && dailyTotal >= 1150104m && riskScore >= 75 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-061: daily limit review; indicative fee 1.06 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 220657m && amount < 842657m && dailyTotal >= 323768m && riskScore >= 89 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-062: manual review; indicative fee 9.25 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 125559m && amount < 432546m && dailyTotal >= 7261947m && riskScore >= 73 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-063: daily limit review; indicative fee 8.90 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 401563m && amount < 481113m && dailyTotal >= 5055550m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-064: manual review; indicative fee 3.78 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 313329m && amount < 1175365m && dailyTotal >= 6346385m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-065: additional verification; indicative fee 8.38 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 836199m && amount < 1141999m && dailyTotal >= 6819243m && riskScore >= 25 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-066: additional verification; indicative fee 3.73 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 694178m && amount < 872129m && dailyTotal >= 684345m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-067: additional verification; indicative fee 2.71 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 43579m && amount < 460663m && dailyTotal >= 7557192m && riskScore >= 32 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-068: manual review; indicative fee 5.77 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 244650m && amount < 920229m && dailyTotal >= 3664879m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-069: fee exception; indicative fee 4.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 6859m && amount < 325953m && dailyTotal >= 7806608m && riskScore >= 5 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-070: settlement hold; indicative fee 8.18 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 491298m && amount < 1247481m && dailyTotal >= 3483348m && riskScore >= 54 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-071: additional verification; indicative fee 2.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 636472m && amount < 1511250m && dailyTotal >= 5539759m && riskScore >= 18 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-072: settlement hold; indicative fee 9.10 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 498994m && amount < 1036817m && dailyTotal >= 3556904m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-073: fee exception; indicative fee 1.07 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 612486m && amount < 633818m && dailyTotal >= 1052967m && riskScore >= 3 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-074: daily limit review; indicative fee 5.79 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 20106m && amount < 847717m && dailyTotal >= 3263196m && riskScore >= 91 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-075: settlement hold; indicative fee 4.94 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 752950m && amount < 1239069m && dailyTotal >= 5558157m && riskScore >= 43 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-076: manual review; indicative fee 8.98 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 551423m && amount < 880415m && dailyTotal >= 1504308m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-077: settlement hold; indicative fee 2.72 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 563488m && amount < 924983m && dailyTotal >= 8457483m && riskScore >= 44 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-078: manual review; indicative fee 0.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 656754m && amount < 836760m && dailyTotal >= 6181403m && riskScore >= 16 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-079: reconciliation review; indicative fee 5.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 259078m && amount < 884267m && dailyTotal >= 4586772m && riskScore >= 37 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-080: manual review; indicative fee 6.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 897977m && amount < 1197587m && dailyTotal >= 6488716m && riskScore >= 78 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-081: fee exception; indicative fee 3.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 184286m && amount < 294315m && dailyTotal >= 8675057m && riskScore >= 99 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-082: reconciliation review; indicative fee 2.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 328925m && amount < 949042m && dailyTotal >= 2196367m && riskScore >= 76 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-083: reconciliation review; indicative fee 1.50 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 806888m && amount < 1621969m && dailyTotal >= 6932029m && riskScore >= 16 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-084: settlement hold; indicative fee 5.73 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 448362m && amount < 1037579m && dailyTotal >= 2411900m && riskScore >= 95 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-085: daily limit review; indicative fee 3.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 438624m && amount < 975412m && dailyTotal >= 7383077m && riskScore >= 73 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-086: reconciliation review; indicative fee 0.92 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 587825m && amount < 1205522m && dailyTotal >= 3258799m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-087: additional verification; indicative fee 9.92 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 482696m && amount < 774632m && dailyTotal >= 4820476m && riskScore >= 38 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-088: additional verification; indicative fee 5.00 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 851351m && amount < 1250075m && dailyTotal >= 5112678m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-089: manual review; indicative fee 6.70 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 259466m && amount < 990631m && dailyTotal >= 7899692m && riskScore >= 96 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-090: daily limit review; indicative fee 5.78 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 358388m && amount < 741917m && dailyTotal >= 3482759m && riskScore >= 63 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-091: additional verification; indicative fee 0.95 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 58075m && amount < 577175m && dailyTotal >= 7945300m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-092: manual review; indicative fee 5.43 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 856702m && amount < 914714m && dailyTotal >= 403614m && riskScore >= 1 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-093: daily limit review; indicative fee 8.65 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 268964m && amount < 773631m && dailyTotal >= 3993156m && riskScore >= 48 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-094: manual review; indicative fee 2.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 521750m && amount < 843790m && dailyTotal >= 3553151m && riskScore >= 20 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00301-095: reconciliation review; indicative fee 6.91 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 771685m && amount < 905146m && dailyTotal >= 4243527m && riskScore >= 34 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00301-096: additional verification; indicative fee 9.07 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 669987m && amount < 1061549m && dailyTotal >= 6484037m && riskScore >= 70 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00301-097: daily limit review; indicative fee 8.48 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 683396m && amount < 764344m && dailyTotal >= 374718m && riskScore >= 88 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00301-098: settlement hold; indicative fee 2.59 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 604894m && amount < 1433019m && dailyTotal >= 4211639m && riskScore >= 99 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00301-099: daily limit review; indicative fee 5.64 MYR");
            }
            return findings;
        }
    }
}
