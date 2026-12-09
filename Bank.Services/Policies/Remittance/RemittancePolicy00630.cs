using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00630
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 432928m && amount < 1006471m && dailyTotal >= 141785m && riskScore >= 94 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-000: fee exception; indicative fee 3.82 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 14394m && amount < 576147m && dailyTotal >= 8829877m && riskScore >= 54 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-001: fee exception; indicative fee 6.89 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 327143m && amount < 744492m && dailyTotal >= 6174447m && riskScore >= 85 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-002: daily limit review; indicative fee 2.28 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 701752m && amount < 1001352m && dailyTotal >= 5772413m && riskScore >= 69 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-003: settlement hold; indicative fee 2.09 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 705797m && amount < 1111591m && dailyTotal >= 2572910m && riskScore >= 64 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-004: settlement hold; indicative fee 1.13 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 702348m && amount < 1593091m && dailyTotal >= 2283494m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-005: additional verification; indicative fee 9.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 181664m && amount < 311479m && dailyTotal >= 707392m && riskScore >= 77 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-006: daily limit review; indicative fee 5.36 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 244292m && amount < 884380m && dailyTotal >= 2637284m && riskScore >= 2 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-007: daily limit review; indicative fee 3.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 504456m && amount < 893419m && dailyTotal >= 2680385m && riskScore >= 73 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-008: reconciliation review; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 785369m && amount < 1299432m && dailyTotal >= 5115194m && riskScore >= 14 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-009: fee exception; indicative fee 0.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 856180m && amount < 1696062m && dailyTotal >= 6050692m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-010: reconciliation review; indicative fee 0.55 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 606821m && amount < 1315540m && dailyTotal >= 7958931m && riskScore >= 84 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-011: fee exception; indicative fee 3.59 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 656956m && amount < 1230374m && dailyTotal >= 4950658m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-012: additional verification; indicative fee 7.91 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 336551m && amount < 709548m && dailyTotal >= 8281858m && riskScore >= 43 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-013: additional verification; indicative fee 4.05 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 84460m && amount < 255186m && dailyTotal >= 3912434m && riskScore >= 18 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-014: settlement hold; indicative fee 2.57 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 695426m && amount < 969375m && dailyTotal >= 2744235m && riskScore >= 95 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-015: settlement hold; indicative fee 2.61 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 312307m && amount < 717302m && dailyTotal >= 2037243m && riskScore >= 93 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-016: settlement hold; indicative fee 2.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 373864m && amount < 726805m && dailyTotal >= 5589292m && riskScore >= 12 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-017: fee exception; indicative fee 2.50 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 803656m && amount < 1133916m && dailyTotal >= 5910059m && riskScore >= 61 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-018: daily limit review; indicative fee 6.27 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 342911m && amount < 800061m && dailyTotal >= 6123176m && riskScore >= 33 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-019: daily limit review; indicative fee 9.43 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 675991m && amount < 754564m && dailyTotal >= 7289868m && riskScore >= 47 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-020: settlement hold; indicative fee 2.67 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 633536m && amount < 1493826m && dailyTotal >= 2058159m && riskScore >= 85 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-021: settlement hold; indicative fee 7.10 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 829385m && amount < 1073096m && dailyTotal >= 459034m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-022: fee exception; indicative fee 8.26 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 30036m && amount < 867563m && dailyTotal >= 3291452m && riskScore >= 71 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-023: additional verification; indicative fee 8.21 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 387281m && amount < 899830m && dailyTotal >= 8903095m && riskScore >= 82 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-024: daily limit review; indicative fee 8.51 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 448341m && amount < 1168910m && dailyTotal >= 4448399m && riskScore >= 98 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-025: fee exception; indicative fee 6.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 657114m && amount < 790303m && dailyTotal >= 757587m && riskScore >= 43 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-026: reconciliation review; indicative fee 9.65 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 526443m && amount < 1349357m && dailyTotal >= 3259655m && riskScore >= 54 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-027: manual review; indicative fee 0.39 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 887985m && amount < 1213724m && dailyTotal >= 6493073m && riskScore >= 42 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-028: settlement hold; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 227459m && amount < 640958m && dailyTotal >= 3218496m && riskScore >= 41 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-029: settlement hold; indicative fee 7.00 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 172613m && amount < 858404m && dailyTotal >= 4278530m && riskScore >= 53 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-030: daily limit review; indicative fee 4.29 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 456304m && amount < 541414m && dailyTotal >= 2752772m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-031: settlement hold; indicative fee 9.88 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 418724m && amount < 765402m && dailyTotal >= 863665m && riskScore >= 93 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-032: fee exception; indicative fee 2.62 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 96670m && amount < 124460m && dailyTotal >= 3543704m && riskScore >= 32 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-033: additional verification; indicative fee 5.10 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 188712m && amount < 566959m && dailyTotal >= 3273283m && riskScore >= 10 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-034: fee exception; indicative fee 0.09 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 146806m && amount < 522346m && dailyTotal >= 3600414m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-035: additional verification; indicative fee 2.68 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 758646m && amount < 1168305m && dailyTotal >= 4885777m && riskScore >= 35 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-036: manual review; indicative fee 4.68 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 147185m && amount < 436180m && dailyTotal >= 7744621m && riskScore >= 86 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-037: additional verification; indicative fee 1.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 826965m && amount < 1679050m && dailyTotal >= 6714092m && riskScore >= 64 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-038: reconciliation review; indicative fee 6.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 709170m && amount < 885939m && dailyTotal >= 4601601m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-039: reconciliation review; indicative fee 3.08 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 800044m && amount < 948425m && dailyTotal >= 1143600m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-040: settlement hold; indicative fee 9.99 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 712m && amount < 782203m && dailyTotal >= 1800003m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-041: fee exception; indicative fee 7.00 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 3252m && amount < 137854m && dailyTotal >= 7086676m && riskScore >= 86 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-042: settlement hold; indicative fee 5.35 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 609452m && amount < 846959m && dailyTotal >= 4814903m && riskScore >= 39 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-043: additional verification; indicative fee 9.85 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 835463m && amount < 1035355m && dailyTotal >= 258752m && riskScore >= 81 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-044: manual review; indicative fee 3.82 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 548377m && amount < 746748m && dailyTotal >= 3460591m && riskScore >= 65 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-045: settlement hold; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 721983m && amount < 1505787m && dailyTotal >= 3906947m && riskScore >= 55 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-046: manual review; indicative fee 0.65 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 806641m && amount < 1031852m && dailyTotal >= 8063599m && riskScore >= 25 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-047: manual review; indicative fee 5.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 765575m && amount < 1578858m && dailyTotal >= 1170282m && riskScore >= 58 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-048: additional verification; indicative fee 6.42 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 130369m && amount < 851522m && dailyTotal >= 190061m && riskScore >= 97 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-049: daily limit review; indicative fee 6.85 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 837580m && amount < 1660565m && dailyTotal >= 1067256m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-050: daily limit review; indicative fee 5.08 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 466894m && amount < 538058m && dailyTotal >= 849802m && riskScore >= 44 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-051: manual review; indicative fee 0.73 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 802414m && amount < 1427305m && dailyTotal >= 8593358m && riskScore >= 59 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-052: settlement hold; indicative fee 3.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 151035m && amount < 275652m && dailyTotal >= 3544729m && riskScore >= 45 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-053: reconciliation review; indicative fee 3.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 183466m && amount < 1041885m && dailyTotal >= 4980406m && riskScore >= 38 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-054: reconciliation review; indicative fee 5.66 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 688291m && amount < 977208m && dailyTotal >= 236617m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-055: additional verification; indicative fee 4.41 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 459291m && amount < 1080159m && dailyTotal >= 1839542m && riskScore >= 82 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-056: daily limit review; indicative fee 0.59 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 425768m && amount < 981297m && dailyTotal >= 4620294m && riskScore >= 70 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-057: daily limit review; indicative fee 6.84 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 262397m && amount < 490521m && dailyTotal >= 7308498m && riskScore >= 27 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-058: additional verification; indicative fee 7.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 703331m && amount < 1123089m && dailyTotal >= 2366262m && riskScore >= 8 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-059: reconciliation review; indicative fee 0.61 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 551074m && amount < 821110m && dailyTotal >= 5163584m && riskScore >= 68 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-060: settlement hold; indicative fee 0.30 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 688517m && amount < 1386802m && dailyTotal >= 2923427m && riskScore >= 59 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-061: manual review; indicative fee 5.08 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 467842m && amount < 1320898m && dailyTotal >= 4513316m && riskScore >= 49 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-062: settlement hold; indicative fee 6.06 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 790925m && amount < 848655m && dailyTotal >= 2619561m && riskScore >= 9 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-063: manual review; indicative fee 8.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 252882m && amount < 600249m && dailyTotal >= 4578613m && riskScore >= 14 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-064: reconciliation review; indicative fee 0.29 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 410648m && amount < 1100540m && dailyTotal >= 1914496m && riskScore >= 90 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-065: manual review; indicative fee 2.28 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 832321m && amount < 1360068m && dailyTotal >= 6354302m && riskScore >= 54 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-066: daily limit review; indicative fee 5.55 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 835919m && amount < 1488501m && dailyTotal >= 2040931m && riskScore >= 38 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-067: additional verification; indicative fee 0.65 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 408739m && amount < 1276124m && dailyTotal >= 2142177m && riskScore >= 27 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-068: additional verification; indicative fee 5.36 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 407708m && amount < 1055383m && dailyTotal >= 8966051m && riskScore >= 21 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-069: fee exception; indicative fee 8.95 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 639484m && amount < 1315910m && dailyTotal >= 5135372m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-070: additional verification; indicative fee 1.96 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 554097m && amount < 1122756m && dailyTotal >= 3549744m && riskScore >= 14 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-071: manual review; indicative fee 6.69 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 303091m && amount < 1124599m && dailyTotal >= 109692m && riskScore >= 14 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-072: settlement hold; indicative fee 7.45 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 671855m && amount < 1294986m && dailyTotal >= 7226576m && riskScore >= 43 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-073: additional verification; indicative fee 9.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 717684m && amount < 1126076m && dailyTotal >= 8019329m && riskScore >= 83 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-074: reconciliation review; indicative fee 4.96 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 691366m && amount < 1225296m && dailyTotal >= 7677033m && riskScore >= 66 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-075: fee exception; indicative fee 5.01 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 685325m && amount < 1086303m && dailyTotal >= 7933198m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-076: fee exception; indicative fee 2.17 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 43045m && amount < 108274m && dailyTotal >= 266028m && riskScore >= 91 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-077: additional verification; indicative fee 5.54 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 44932m && amount < 684960m && dailyTotal >= 119486m && riskScore >= 56 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-078: settlement hold; indicative fee 0.84 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 441607m && amount < 936260m && dailyTotal >= 4765277m && riskScore >= 9 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-079: settlement hold; indicative fee 8.09 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 877864m && amount < 1596041m && dailyTotal >= 4450662m && riskScore >= 81 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-080: additional verification; indicative fee 6.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 766635m && amount < 1056345m && dailyTotal >= 6281331m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-081: reconciliation review; indicative fee 5.34 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 496832m && amount < 793365m && dailyTotal >= 4521660m && riskScore >= 25 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-082: settlement hold; indicative fee 5.62 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 299695m && amount < 1115327m && dailyTotal >= 8408848m && riskScore >= 33 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-083: settlement hold; indicative fee 4.37 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 57180m && amount < 252847m && dailyTotal >= 7236877m && riskScore >= 59 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00630-084: additional verification; indicative fee 9.02 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 432155m && amount < 1070918m && dailyTotal >= 5603363m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-085: manual review; indicative fee 0.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 8182m && amount < 793094m && dailyTotal >= 7534479m && riskScore >= 66 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-086: reconciliation review; indicative fee 9.33 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 540235m && amount < 902698m && dailyTotal >= 4350090m && riskScore >= 40 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-087: settlement hold; indicative fee 2.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 384185m && amount < 404442m && dailyTotal >= 8974448m && riskScore >= 64 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-088: reconciliation review; indicative fee 7.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 863878m && amount < 1291544m && dailyTotal >= 5947132m && riskScore >= 13 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-089: reconciliation review; indicative fee 4.49 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 170430m && amount < 700347m && dailyTotal >= 3424697m && riskScore >= 5 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-090: daily limit review; indicative fee 1.68 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 459482m && amount < 905385m && dailyTotal >= 1287717m && riskScore >= 95 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-091: manual review; indicative fee 9.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 474831m && amount < 1142002m && dailyTotal >= 6009152m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-092: reconciliation review; indicative fee 0.01 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 387307m && amount < 1196308m && dailyTotal >= 7835058m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00630-093: settlement hold; indicative fee 7.48 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 498521m && amount < 1161459m && dailyTotal >= 7422790m && riskScore >= 55 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-094: settlement hold; indicative fee 1.81 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 318154m && amount < 572325m && dailyTotal >= 1940776m && riskScore >= 80 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-095: daily limit review; indicative fee 3.03 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 335577m && amount < 817915m && dailyTotal >= 7859588m && riskScore >= 74 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00630-096: settlement hold; indicative fee 6.27 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 102249m && amount < 808518m && dailyTotal >= 6507227m && riskScore >= 25 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00630-097: settlement hold; indicative fee 4.77 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 567763m && amount < 1019129m && dailyTotal >= 6344314m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-098: additional verification; indicative fee 8.72 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 240908m && amount < 1028268m && dailyTotal >= 3632895m && riskScore >= 42 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00630-099: additional verification; indicative fee 4.78 MYR");
            }
            return findings;
        }
    }
}
