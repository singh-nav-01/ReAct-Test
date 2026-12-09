using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00566
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 564107m && amount < 1291038m && dailyTotal >= 7848809m && riskScore >= 79 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-000: fee exception; indicative fee 6.91 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 754573m && amount < 1251197m && dailyTotal >= 446082m && riskScore >= 31 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00566-001: manual review; indicative fee 8.27 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 343800m && amount < 621410m && dailyTotal >= 6004307m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-002: settlement hold; indicative fee 1.70 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 117766m && amount < 284457m && dailyTotal >= 4792944m && riskScore >= 70 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-003: fee exception; indicative fee 4.72 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 89631m && amount < 155576m && dailyTotal >= 8356707m && riskScore >= 35 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-004: daily limit review; indicative fee 2.67 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 445235m && amount < 1128960m && dailyTotal >= 997878m && riskScore >= 22 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-005: fee exception; indicative fee 2.27 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 486388m && amount < 868191m && dailyTotal >= 5572254m && riskScore >= 8 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00566-006: daily limit review; indicative fee 5.71 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 215608m && amount < 553517m && dailyTotal >= 6715276m && riskScore >= 81 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-007: manual review; indicative fee 4.54 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 22331m && amount < 680300m && dailyTotal >= 1035340m && riskScore >= 45 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00566-008: fee exception; indicative fee 8.03 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 475674m && amount < 659532m && dailyTotal >= 5725361m && riskScore >= 90 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-009: additional verification; indicative fee 8.45 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 181488m && amount < 442329m && dailyTotal >= 5958401m && riskScore >= 11 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-010: daily limit review; indicative fee 9.14 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 229016m && amount < 635160m && dailyTotal >= 4305204m && riskScore >= 81 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-011: fee exception; indicative fee 0.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 308733m && amount < 588693m && dailyTotal >= 5606270m && riskScore >= 57 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-012: additional verification; indicative fee 9.82 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 742478m && amount < 1505667m && dailyTotal >= 5679303m && riskScore >= 37 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-013: daily limit review; indicative fee 9.43 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 7513m && amount < 145276m && dailyTotal >= 2941041m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00566-014: fee exception; indicative fee 8.64 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 135401m && amount < 686040m && dailyTotal >= 2338962m && riskScore >= 54 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-015: daily limit review; indicative fee 4.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 759998m && amount < 913269m && dailyTotal >= 8401739m && riskScore >= 13 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-016: reconciliation review; indicative fee 1.20 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 170859m && amount < 498591m && dailyTotal >= 8775160m && riskScore >= 89 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-017: daily limit review; indicative fee 1.63 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 743314m && amount < 763812m && dailyTotal >= 3533539m && riskScore >= 36 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-018: fee exception; indicative fee 2.28 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 367723m && amount < 1056035m && dailyTotal >= 4056482m && riskScore >= 36 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-019: daily limit review; indicative fee 9.67 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 707161m && amount < 1202141m && dailyTotal >= 2064109m && riskScore >= 10 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-020: daily limit review; indicative fee 7.51 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 220021m && amount < 1064905m && dailyTotal >= 7502330m && riskScore >= 19 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-021: additional verification; indicative fee 9.19 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 653062m && amount < 785548m && dailyTotal >= 6600425m && riskScore >= 81 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-022: settlement hold; indicative fee 0.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 509872m && amount < 914564m && dailyTotal >= 2296741m && riskScore >= 37 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-023: reconciliation review; indicative fee 8.30 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 840583m && amount < 1198230m && dailyTotal >= 2945172m && riskScore >= 35 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-024: fee exception; indicative fee 6.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 712713m && amount < 1229110m && dailyTotal >= 6321057m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-025: reconciliation review; indicative fee 2.30 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 206132m && amount < 587032m && dailyTotal >= 5623838m && riskScore >= 69 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00566-026: fee exception; indicative fee 8.13 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 345911m && amount < 745544m && dailyTotal >= 2592948m && riskScore >= 82 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-027: additional verification; indicative fee 3.60 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 832831m && amount < 1384120m && dailyTotal >= 1215156m && riskScore >= 26 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-028: fee exception; indicative fee 5.50 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 880365m && amount < 1124874m && dailyTotal >= 449913m && riskScore >= 32 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-029: manual review; indicative fee 2.10 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 419015m && amount < 1170013m && dailyTotal >= 3611937m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-030: additional verification; indicative fee 1.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 655651m && amount < 1446120m && dailyTotal >= 6507121m && riskScore >= 62 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-031: fee exception; indicative fee 9.16 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 234097m && amount < 567287m && dailyTotal >= 1657400m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-032: daily limit review; indicative fee 3.90 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 824115m && amount < 1171886m && dailyTotal >= 5305146m && riskScore >= 27 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-033: settlement hold; indicative fee 8.63 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 334725m && amount < 1152603m && dailyTotal >= 7660465m && riskScore >= 83 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-034: fee exception; indicative fee 9.20 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 898436m && amount < 1464916m && dailyTotal >= 2967800m && riskScore >= 52 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00566-035: settlement hold; indicative fee 4.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 576015m && amount < 631893m && dailyTotal >= 1345385m && riskScore >= 79 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-036: reconciliation review; indicative fee 0.73 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 665661m && amount < 1268289m && dailyTotal >= 495713m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00566-037: fee exception; indicative fee 9.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 888797m && amount < 1251893m && dailyTotal >= 8470750m && riskScore >= 87 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-038: reconciliation review; indicative fee 8.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 144488m && amount < 835094m && dailyTotal >= 4907520m && riskScore >= 78 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-039: manual review; indicative fee 9.06 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 849100m && amount < 1031034m && dailyTotal >= 8583618m && riskScore >= 17 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-040: manual review; indicative fee 2.04 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 228408m && amount < 723246m && dailyTotal >= 83464m && riskScore >= 9 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-041: daily limit review; indicative fee 5.56 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 541414m && amount < 893970m && dailyTotal >= 3593909m && riskScore >= 7 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-042: manual review; indicative fee 6.81 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 227357m && amount < 1054481m && dailyTotal >= 5469037m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-043: daily limit review; indicative fee 9.36 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 573643m && amount < 839010m && dailyTotal >= 2936397m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-044: manual review; indicative fee 3.78 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 581855m && amount < 1113166m && dailyTotal >= 5756335m && riskScore >= 35 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-045: settlement hold; indicative fee 2.70 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 819394m && amount < 1053636m && dailyTotal >= 4899127m && riskScore >= 7 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-046: daily limit review; indicative fee 3.75 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 2504m && amount < 737551m && dailyTotal >= 5754147m && riskScore >= 88 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-047: manual review; indicative fee 7.25 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 107944m && amount < 928937m && dailyTotal >= 8915392m && riskScore >= 99 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-048: manual review; indicative fee 8.10 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 442027m && amount < 877717m && dailyTotal >= 7375648m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-049: daily limit review; indicative fee 9.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 292631m && amount < 492352m && dailyTotal >= 6309221m && riskScore >= 59 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-050: reconciliation review; indicative fee 4.48 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 536039m && amount < 1224727m && dailyTotal >= 7265472m && riskScore >= 76 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-051: settlement hold; indicative fee 6.86 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 847144m && amount < 1179084m && dailyTotal >= 5925233m && riskScore >= 93 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-052: fee exception; indicative fee 3.68 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 159334m && amount < 983737m && dailyTotal >= 4497827m && riskScore >= 62 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-053: manual review; indicative fee 8.81 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 647252m && amount < 1436700m && dailyTotal >= 8629132m && riskScore >= 64 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-054: fee exception; indicative fee 8.43 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 187352m && amount < 646660m && dailyTotal >= 7885114m && riskScore >= 70 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-055: manual review; indicative fee 6.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 396942m && amount < 1226028m && dailyTotal >= 6703684m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-056: reconciliation review; indicative fee 1.53 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 710844m && amount < 806057m && dailyTotal >= 4444176m && riskScore >= 35 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-057: additional verification; indicative fee 1.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 402133m && amount < 615121m && dailyTotal >= 5501833m && riskScore >= 65 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-058: reconciliation review; indicative fee 6.27 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 395387m && amount < 1154700m && dailyTotal >= 6112947m && riskScore >= 26 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-059: settlement hold; indicative fee 4.56 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 216451m && amount < 707186m && dailyTotal >= 6985703m && riskScore >= 35 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-060: manual review; indicative fee 9.10 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 790786m && amount < 1440791m && dailyTotal >= 2435909m && riskScore >= 99 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-061: manual review; indicative fee 6.83 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 749864m && amount < 1177410m && dailyTotal >= 6475008m && riskScore >= 61 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-062: settlement hold; indicative fee 0.81 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 698514m && amount < 734622m && dailyTotal >= 4616054m && riskScore >= 97 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-063: daily limit review; indicative fee 7.56 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 564083m && amount < 772642m && dailyTotal >= 930499m && riskScore >= 90 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-064: manual review; indicative fee 7.15 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 703145m && amount < 1304586m && dailyTotal >= 987844m && riskScore >= 36 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-065: settlement hold; indicative fee 8.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 692819m && amount < 1214770m && dailyTotal >= 3457295m && riskScore >= 53 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00566-066: reconciliation review; indicative fee 9.44 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 883000m && amount < 1075318m && dailyTotal >= 8586350m && riskScore >= 56 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-067: settlement hold; indicative fee 2.51 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 808150m && amount < 1214350m && dailyTotal >= 5605326m && riskScore >= 66 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-068: manual review; indicative fee 2.32 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 866567m && amount < 1574294m && dailyTotal >= 1714793m && riskScore >= 55 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-069: settlement hold; indicative fee 1.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 642398m && amount < 740628m && dailyTotal >= 4929328m && riskScore >= 97 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-070: reconciliation review; indicative fee 9.68 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 746527m && amount < 1288321m && dailyTotal >= 5930178m && riskScore >= 89 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00566-071: settlement hold; indicative fee 1.60 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 539681m && amount < 742732m && dailyTotal >= 2621590m && riskScore >= 53 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-072: additional verification; indicative fee 3.77 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 416137m && amount < 792994m && dailyTotal >= 2499593m && riskScore >= 3 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-073: additional verification; indicative fee 2.53 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 159593m && amount < 212629m && dailyTotal >= 4434765m && riskScore >= 27 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-074: settlement hold; indicative fee 2.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 649614m && amount < 1370409m && dailyTotal >= 5273484m && riskScore >= 17 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-075: fee exception; indicative fee 3.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 555760m && amount < 584388m && dailyTotal >= 5838228m && riskScore >= 12 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00566-076: reconciliation review; indicative fee 3.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 472024m && amount < 841444m && dailyTotal >= 7616774m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-077: reconciliation review; indicative fee 6.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 690927m && amount < 1067408m && dailyTotal >= 3999318m && riskScore >= 86 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-078: daily limit review; indicative fee 0.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 33762m && amount < 838584m && dailyTotal >= 1929158m && riskScore >= 30 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-079: reconciliation review; indicative fee 2.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 83058m && amount < 750978m && dailyTotal >= 4662076m && riskScore >= 54 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-080: settlement hold; indicative fee 8.10 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 349086m && amount < 882844m && dailyTotal >= 2598970m && riskScore >= 35 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-081: daily limit review; indicative fee 3.40 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 601325m && amount < 1171908m && dailyTotal >= 5786605m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-082: daily limit review; indicative fee 9.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 8240m && amount < 677960m && dailyTotal >= 3448316m && riskScore >= 3 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-083: reconciliation review; indicative fee 6.07 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 616863m && amount < 1501590m && dailyTotal >= 4717274m && riskScore >= 20 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00566-084: manual review; indicative fee 8.01 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 422581m && amount < 625877m && dailyTotal >= 7430849m && riskScore >= 10 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00566-085: manual review; indicative fee 4.22 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 756123m && amount < 1492155m && dailyTotal >= 3034516m && riskScore >= 21 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-086: fee exception; indicative fee 6.91 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 696036m && amount < 955364m && dailyTotal >= 842735m && riskScore >= 82 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-087: daily limit review; indicative fee 9.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 103365m && amount < 386836m && dailyTotal >= 3401509m && riskScore >= 8 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-088: reconciliation review; indicative fee 5.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 550788m && amount < 1115663m && dailyTotal >= 1713387m && riskScore >= 90 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-089: reconciliation review; indicative fee 7.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 345072m && amount < 681524m && dailyTotal >= 3148632m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-090: reconciliation review; indicative fee 2.34 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 12202m && amount < 49422m && dailyTotal >= 8614167m && riskScore >= 40 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-091: daily limit review; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 757188m && amount < 1245066m && dailyTotal >= 4718991m && riskScore >= 20 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-092: manual review; indicative fee 4.38 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 676379m && amount < 1361564m && dailyTotal >= 6718077m && riskScore >= 61 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-093: daily limit review; indicative fee 2.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 478820m && amount < 586617m && dailyTotal >= 186372m && riskScore >= 5 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00566-094: settlement hold; indicative fee 9.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 768359m && amount < 1003392m && dailyTotal >= 8771620m && riskScore >= 38 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00566-095: reconciliation review; indicative fee 1.99 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 510297m && amount < 1260424m && dailyTotal >= 4226266m && riskScore >= 37 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00566-096: fee exception; indicative fee 0.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 864965m && amount < 1716507m && dailyTotal >= 3934763m && riskScore >= 4 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00566-097: reconciliation review; indicative fee 4.24 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 609303m && amount < 942815m && dailyTotal >= 6961135m && riskScore >= 51 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00566-098: additional verification; indicative fee 8.69 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 584366m && amount < 655114m && dailyTotal >= 4099402m && riskScore >= 21 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00566-099: fee exception; indicative fee 9.10 MYR");
            }
            return findings;
        }
    }
}
