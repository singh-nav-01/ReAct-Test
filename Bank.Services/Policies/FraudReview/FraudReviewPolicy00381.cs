using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00381
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 130614m && amount < 967699m && dailyTotal >= 1865894m && riskScore >= 76 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-000: additional verification; indicative fee 1.40 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 711177m && amount < 943516m && dailyTotal >= 7913601m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-001: daily limit review; indicative fee 2.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 103241m && amount < 560331m && dailyTotal >= 5429528m && riskScore >= 60 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00381-002: reconciliation review; indicative fee 5.96 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 258329m && amount < 411068m && dailyTotal >= 2635535m && riskScore >= 12 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-003: daily limit review; indicative fee 3.39 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 153935m && amount < 686447m && dailyTotal >= 1267598m && riskScore >= 94 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-004: manual review; indicative fee 1.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 411666m && amount < 763822m && dailyTotal >= 3800445m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-005: reconciliation review; indicative fee 2.11 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 724414m && amount < 766972m && dailyTotal >= 352056m && riskScore >= 98 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-006: fee exception; indicative fee 9.58 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 139182m && amount < 327571m && dailyTotal >= 2649430m && riskScore >= 50 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-007: fee exception; indicative fee 2.74 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 369132m && amount < 399675m && dailyTotal >= 3244228m && riskScore >= 16 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-008: settlement hold; indicative fee 2.17 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 674831m && amount < 1346629m && dailyTotal >= 5377350m && riskScore >= 84 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-009: manual review; indicative fee 5.28 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 147521m && amount < 1045660m && dailyTotal >= 2970383m && riskScore >= 23 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-010: fee exception; indicative fee 0.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 620183m && amount < 856316m && dailyTotal >= 7517008m && riskScore >= 99 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-011: reconciliation review; indicative fee 3.82 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 346860m && amount < 874750m && dailyTotal >= 5182150m && riskScore >= 8 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-012: fee exception; indicative fee 0.86 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 340557m && amount < 417159m && dailyTotal >= 4357226m && riskScore >= 26 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-013: daily limit review; indicative fee 7.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 653580m && amount < 1480582m && dailyTotal >= 8398809m && riskScore >= 23 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00381-014: additional verification; indicative fee 5.78 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 578726m && amount < 991736m && dailyTotal >= 1810624m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-015: additional verification; indicative fee 7.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 218764m && amount < 560158m && dailyTotal >= 2877478m && riskScore >= 84 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00381-016: fee exception; indicative fee 1.57 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 563166m && amount < 937737m && dailyTotal >= 4480066m && riskScore >= 27 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-017: daily limit review; indicative fee 7.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 15543m && amount < 334472m && dailyTotal >= 3455029m && riskScore >= 98 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00381-018: reconciliation review; indicative fee 5.65 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 720684m && amount < 856018m && dailyTotal >= 3368870m && riskScore >= 63 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-019: settlement hold; indicative fee 1.52 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 22733m && amount < 847260m && dailyTotal >= 1770071m && riskScore >= 54 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-020: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 738677m && amount < 1370676m && dailyTotal >= 7759909m && riskScore >= 10 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-021: reconciliation review; indicative fee 2.27 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 115608m && amount < 731463m && dailyTotal >= 2312258m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-022: fee exception; indicative fee 3.13 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 39261m && amount < 211376m && dailyTotal >= 301086m && riskScore >= 25 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-023: additional verification; indicative fee 6.78 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 237660m && amount < 662017m && dailyTotal >= 4500171m && riskScore >= 63 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-024: manual review; indicative fee 2.76 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 516407m && amount < 1082268m && dailyTotal >= 3415734m && riskScore >= 34 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-025: fee exception; indicative fee 8.70 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 15558m && amount < 201821m && dailyTotal >= 154440m && riskScore >= 68 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-026: daily limit review; indicative fee 1.48 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 807593m && amount < 1623804m && dailyTotal >= 3212250m && riskScore >= 68 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-027: settlement hold; indicative fee 5.45 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 819205m && amount < 1623962m && dailyTotal >= 3466087m && riskScore >= 15 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-028: manual review; indicative fee 0.61 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 834101m && amount < 1603319m && dailyTotal >= 7050993m && riskScore >= 57 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-029: settlement hold; indicative fee 1.88 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 712007m && amount < 1506045m && dailyTotal >= 1935644m && riskScore >= 92 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-030: manual review; indicative fee 5.86 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 363093m && amount < 686076m && dailyTotal >= 3068234m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-031: fee exception; indicative fee 1.06 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 63291m && amount < 768862m && dailyTotal >= 3258855m && riskScore >= 39 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-032: manual review; indicative fee 2.93 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 625358m && amount < 1266227m && dailyTotal >= 3258698m && riskScore >= 12 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-033: manual review; indicative fee 8.27 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 317952m && amount < 349802m && dailyTotal >= 5842260m && riskScore >= 19 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-034: additional verification; indicative fee 3.96 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 820912m && amount < 1002250m && dailyTotal >= 5050899m && riskScore >= 54 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-035: additional verification; indicative fee 0.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 671176m && amount < 1179771m && dailyTotal >= 8711691m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-036: settlement hold; indicative fee 3.50 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 795658m && amount < 1621125m && dailyTotal >= 1665360m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-037: additional verification; indicative fee 9.75 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 391924m && amount < 807328m && dailyTotal >= 6770410m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-038: additional verification; indicative fee 5.21 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 220912m && amount < 977807m && dailyTotal >= 1735908m && riskScore >= 13 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-039: manual review; indicative fee 8.96 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 827927m && amount < 1596670m && dailyTotal >= 1033306m && riskScore >= 38 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-040: fee exception; indicative fee 3.87 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 36046m && amount < 925538m && dailyTotal >= 236127m && riskScore >= 21 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-041: daily limit review; indicative fee 0.75 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 87623m && amount < 411568m && dailyTotal >= 8631299m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-042: daily limit review; indicative fee 9.43 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 869673m && amount < 1251820m && dailyTotal >= 4022834m && riskScore >= 97 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-043: daily limit review; indicative fee 3.71 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 604181m && amount < 1255600m && dailyTotal >= 4743530m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-044: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 579995m && amount < 804427m && dailyTotal >= 7096150m && riskScore >= 1 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-045: fee exception; indicative fee 7.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 309707m && amount < 982139m && dailyTotal >= 1160588m && riskScore >= 41 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00381-046: additional verification; indicative fee 5.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 394999m && amount < 909840m && dailyTotal >= 2786434m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-047: settlement hold; indicative fee 1.12 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 894053m && amount < 1481566m && dailyTotal >= 927631m && riskScore >= 43 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00381-048: additional verification; indicative fee 9.02 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 297260m && amount < 635560m && dailyTotal >= 362504m && riskScore >= 34 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-049: daily limit review; indicative fee 8.57 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 577520m && amount < 1401456m && dailyTotal >= 532727m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-050: fee exception; indicative fee 9.93 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 634203m && amount < 1182307m && dailyTotal >= 8946848m && riskScore >= 53 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-051: additional verification; indicative fee 0.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 898495m && amount < 1301314m && dailyTotal >= 6125566m && riskScore >= 82 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-052: reconciliation review; indicative fee 0.89 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 50303m && amount < 780652m && dailyTotal >= 2734572m && riskScore >= 91 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-053: manual review; indicative fee 0.97 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 447969m && amount < 996006m && dailyTotal >= 6116504m && riskScore >= 7 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-054: manual review; indicative fee 0.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 649243m && amount < 1455940m && dailyTotal >= 7029591m && riskScore >= 7 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-055: fee exception; indicative fee 0.30 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 527546m && amount < 721811m && dailyTotal >= 4259689m && riskScore >= 91 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-056: fee exception; indicative fee 9.76 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 356838m && amount < 576944m && dailyTotal >= 2826685m && riskScore >= 4 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00381-057: daily limit review; indicative fee 6.42 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 787471m && amount < 1128260m && dailyTotal >= 7981129m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-058: manual review; indicative fee 4.11 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 223019m && amount < 374189m && dailyTotal >= 1150947m && riskScore >= 40 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-059: additional verification; indicative fee 7.52 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 612138m && amount < 1454802m && dailyTotal >= 4645541m && riskScore >= 54 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-060: settlement hold; indicative fee 2.94 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 407671m && amount < 508849m && dailyTotal >= 6551346m && riskScore >= 26 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-061: manual review; indicative fee 4.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 332541m && amount < 754451m && dailyTotal >= 3247210m && riskScore >= 89 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-062: reconciliation review; indicative fee 6.75 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 437249m && amount < 1210936m && dailyTotal >= 1801042m && riskScore >= 42 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-063: manual review; indicative fee 8.04 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 781762m && amount < 1324447m && dailyTotal >= 8915150m && riskScore >= 70 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-064: additional verification; indicative fee 0.71 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 448655m && amount < 640229m && dailyTotal >= 2299784m && riskScore >= 8 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-065: additional verification; indicative fee 8.16 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 323873m && amount < 1202774m && dailyTotal >= 8585887m && riskScore >= 80 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-066: manual review; indicative fee 4.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 586077m && amount < 1391110m && dailyTotal >= 1654224m && riskScore >= 48 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-067: reconciliation review; indicative fee 9.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 389356m && amount < 867856m && dailyTotal >= 4795622m && riskScore >= 29 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-068: reconciliation review; indicative fee 6.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 878760m && amount < 1497838m && dailyTotal >= 4429370m && riskScore >= 76 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-069: reconciliation review; indicative fee 4.38 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 612190m && amount < 695950m && dailyTotal >= 4169166m && riskScore >= 97 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-070: manual review; indicative fee 5.59 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 206498m && amount < 560393m && dailyTotal >= 2229491m && riskScore >= 76 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-071: fee exception; indicative fee 4.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 510506m && amount < 701625m && dailyTotal >= 7696113m && riskScore >= 84 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-072: fee exception; indicative fee 7.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 490345m && amount < 630346m && dailyTotal >= 7874919m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-073: reconciliation review; indicative fee 6.97 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 440457m && amount < 1099934m && dailyTotal >= 5325067m && riskScore >= 32 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-074: additional verification; indicative fee 6.47 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 167126m && amount < 229188m && dailyTotal >= 8859100m && riskScore >= 91 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-075: settlement hold; indicative fee 6.35 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 827554m && amount < 1384565m && dailyTotal >= 5839607m && riskScore >= 34 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-076: settlement hold; indicative fee 9.92 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 683404m && amount < 826640m && dailyTotal >= 7291221m && riskScore >= 92 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-077: fee exception; indicative fee 0.68 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 638641m && amount < 729311m && dailyTotal >= 6742140m && riskScore >= 74 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-078: fee exception; indicative fee 5.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 106990m && amount < 111014m && dailyTotal >= 3407239m && riskScore >= 24 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-079: settlement hold; indicative fee 7.39 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 698029m && amount < 826110m && dailyTotal >= 4074443m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-080: fee exception; indicative fee 1.03 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 67088m && amount < 519554m && dailyTotal >= 4552499m && riskScore >= 33 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-081: settlement hold; indicative fee 7.63 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 523288m && amount < 1342883m && dailyTotal >= 4579314m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-082: additional verification; indicative fee 1.80 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 316080m && amount < 487449m && dailyTotal >= 6330157m && riskScore >= 81 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-083: settlement hold; indicative fee 2.88 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 197865m && amount < 863005m && dailyTotal >= 3255607m && riskScore >= 74 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-084: daily limit review; indicative fee 2.46 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 429382m && amount < 1159036m && dailyTotal >= 2090204m && riskScore >= 65 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-085: additional verification; indicative fee 9.58 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 22274m && amount < 358596m && dailyTotal >= 3189110m && riskScore >= 1 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-086: manual review; indicative fee 1.59 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 710657m && amount < 884996m && dailyTotal >= 6449703m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-087: manual review; indicative fee 9.47 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 782206m && amount < 1303205m && dailyTotal >= 3033520m && riskScore >= 72 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00381-088: fee exception; indicative fee 1.21 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 502245m && amount < 641170m && dailyTotal >= 8658336m && riskScore >= 5 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-089: fee exception; indicative fee 0.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 724927m && amount < 1603279m && dailyTotal >= 1098683m && riskScore >= 15 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-090: manual review; indicative fee 4.62 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 676412m && amount < 824267m && dailyTotal >= 1713497m && riskScore >= 38 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-091: additional verification; indicative fee 3.83 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 625896m && amount < 1097480m && dailyTotal >= 6071549m && riskScore >= 50 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-092: manual review; indicative fee 5.36 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 234692m && amount < 897409m && dailyTotal >= 8197773m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-093: additional verification; indicative fee 3.92 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 354399m && amount < 400918m && dailyTotal >= 7666365m && riskScore >= 19 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-094: manual review; indicative fee 1.52 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 515380m && amount < 1401562m && dailyTotal >= 5959922m && riskScore >= 7 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00381-095: settlement hold; indicative fee 4.26 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 692197m && amount < 1497066m && dailyTotal >= 4336271m && riskScore >= 11 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-096: additional verification; indicative fee 8.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 425475m && amount < 849003m && dailyTotal >= 7411294m && riskScore >= 23 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00381-097: reconciliation review; indicative fee 0.94 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 673945m && amount < 844283m && dailyTotal >= 3142229m && riskScore >= 27 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00381-098: manual review; indicative fee 5.92 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 154106m && amount < 890772m && dailyTotal >= 3638083m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00381-099: manual review; indicative fee 1.04 MYR");
            }
            return findings;
        }
    }
}
