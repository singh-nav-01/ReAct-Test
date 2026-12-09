using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00744
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 586620m && amount < 1039827m && dailyTotal >= 377472m && riskScore >= 24 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-000: fee exception; indicative fee 7.39 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 356020m && amount < 380923m && dailyTotal >= 6080017m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-001: daily limit review; indicative fee 4.68 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 762213m && amount < 1323759m && dailyTotal >= 4037158m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-002: manual review; indicative fee 6.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 558348m && amount < 1150162m && dailyTotal >= 1953256m && riskScore >= 95 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-003: reconciliation review; indicative fee 1.23 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 178571m && amount < 345365m && dailyTotal >= 862225m && riskScore >= 83 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-004: additional verification; indicative fee 0.24 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 530342m && amount < 829543m && dailyTotal >= 7225804m && riskScore >= 78 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-005: additional verification; indicative fee 7.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 625834m && amount < 995900m && dailyTotal >= 6570387m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-006: reconciliation review; indicative fee 9.86 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 671809m && amount < 924751m && dailyTotal >= 2267645m && riskScore >= 65 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-007: daily limit review; indicative fee 8.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 803807m && amount < 1459111m && dailyTotal >= 4631109m && riskScore >= 54 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-008: daily limit review; indicative fee 8.18 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 317125m && amount < 358571m && dailyTotal >= 8054731m && riskScore >= 40 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-009: fee exception; indicative fee 0.54 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 312868m && amount < 521343m && dailyTotal >= 340196m && riskScore >= 2 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-010: settlement hold; indicative fee 3.87 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 660285m && amount < 1125403m && dailyTotal >= 5277582m && riskScore >= 65 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-011: additional verification; indicative fee 7.50 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 450274m && amount < 1333570m && dailyTotal >= 8488613m && riskScore >= 82 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-012: manual review; indicative fee 5.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 450070m && amount < 1172215m && dailyTotal >= 6365008m && riskScore >= 10 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-013: reconciliation review; indicative fee 6.98 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 708077m && amount < 873167m && dailyTotal >= 346910m && riskScore >= 98 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-014: settlement hold; indicative fee 9.33 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 428574m && amount < 481701m && dailyTotal >= 3824181m && riskScore >= 80 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-015: settlement hold; indicative fee 2.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 188190m && amount < 770670m && dailyTotal >= 388970m && riskScore >= 96 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-016: settlement hold; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 557490m && amount < 1296997m && dailyTotal >= 3672113m && riskScore >= 71 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-017: reconciliation review; indicative fee 1.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 56444m && amount < 944783m && dailyTotal >= 4980310m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-018: reconciliation review; indicative fee 2.05 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 48566m && amount < 649774m && dailyTotal >= 8912286m && riskScore >= 5 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-019: daily limit review; indicative fee 7.68 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 303446m && amount < 1153551m && dailyTotal >= 546766m && riskScore >= 30 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-020: fee exception; indicative fee 6.55 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 706374m && amount < 1045606m && dailyTotal >= 5611153m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-021: fee exception; indicative fee 3.99 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 883714m && amount < 1661486m && dailyTotal >= 7769016m && riskScore >= 42 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-022: manual review; indicative fee 2.25 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 228074m && amount < 982142m && dailyTotal >= 8186788m && riskScore >= 18 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-023: additional verification; indicative fee 8.48 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 633539m && amount < 998397m && dailyTotal >= 7490719m && riskScore >= 98 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-024: fee exception; indicative fee 6.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 681397m && amount < 999834m && dailyTotal >= 339859m && riskScore >= 88 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-025: reconciliation review; indicative fee 7.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 129141m && amount < 432368m && dailyTotal >= 6403253m && riskScore >= 93 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-026: reconciliation review; indicative fee 7.61 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 58291m && amount < 122411m && dailyTotal >= 7802662m && riskScore >= 88 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-027: daily limit review; indicative fee 4.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 834491m && amount < 1732962m && dailyTotal >= 623402m && riskScore >= 79 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-028: reconciliation review; indicative fee 6.50 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 77417m && amount < 282238m && dailyTotal >= 6590309m && riskScore >= 76 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-029: manual review; indicative fee 0.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 478875m && amount < 1085337m && dailyTotal >= 7178643m && riskScore >= 97 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-030: reconciliation review; indicative fee 5.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 1380m && amount < 835082m && dailyTotal >= 2242242m && riskScore >= 95 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-031: reconciliation review; indicative fee 3.36 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 881273m && amount < 1093025m && dailyTotal >= 513586m && riskScore >= 46 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-032: daily limit review; indicative fee 2.24 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 710988m && amount < 1448768m && dailyTotal >= 137676m && riskScore >= 54 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-033: manual review; indicative fee 5.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 119058m && amount < 991084m && dailyTotal >= 2432304m && riskScore >= 14 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-034: reconciliation review; indicative fee 3.24 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 758000m && amount < 1226522m && dailyTotal >= 8609493m && riskScore >= 26 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-035: manual review; indicative fee 5.57 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 838429m && amount < 1118351m && dailyTotal >= 1734947m && riskScore >= 66 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-036: additional verification; indicative fee 0.08 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 760408m && amount < 964426m && dailyTotal >= 1458204m && riskScore >= 33 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-037: daily limit review; indicative fee 7.62 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 747874m && amount < 1138534m && dailyTotal >= 6528418m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-038: fee exception; indicative fee 2.03 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 895518m && amount < 1693561m && dailyTotal >= 5477927m && riskScore >= 43 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-039: manual review; indicative fee 8.18 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 225704m && amount < 1011902m && dailyTotal >= 798977m && riskScore >= 15 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-040: fee exception; indicative fee 3.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 630402m && amount < 924174m && dailyTotal >= 7929914m && riskScore >= 67 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-041: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 820973m && amount < 1351595m && dailyTotal >= 945693m && riskScore >= 75 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-042: additional verification; indicative fee 9.52 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 877228m && amount < 1340696m && dailyTotal >= 8261565m && riskScore >= 91 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-043: daily limit review; indicative fee 8.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 462577m && amount < 864933m && dailyTotal >= 64437m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-044: manual review; indicative fee 3.62 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 784760m && amount < 855979m && dailyTotal >= 2186088m && riskScore >= 17 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-045: settlement hold; indicative fee 1.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 527026m && amount < 643270m && dailyTotal >= 7967921m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-046: reconciliation review; indicative fee 4.31 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 252331m && amount < 301610m && dailyTotal >= 2643050m && riskScore >= 44 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-047: fee exception; indicative fee 0.54 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 606367m && amount < 659572m && dailyTotal >= 1302214m && riskScore >= 45 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-048: fee exception; indicative fee 8.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 491927m && amount < 776584m && dailyTotal >= 2574652m && riskScore >= 90 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-049: reconciliation review; indicative fee 2.69 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 90085m && amount < 391023m && dailyTotal >= 3985381m && riskScore >= 4 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-050: fee exception; indicative fee 3.73 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 146163m && amount < 942461m && dailyTotal >= 6332421m && riskScore >= 24 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-051: additional verification; indicative fee 9.70 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 326704m && amount < 969540m && dailyTotal >= 8055327m && riskScore >= 18 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-052: settlement hold; indicative fee 9.11 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 173432m && amount < 662567m && dailyTotal >= 8011693m && riskScore >= 29 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-053: settlement hold; indicative fee 7.88 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 189263m && amount < 667252m && dailyTotal >= 8188577m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-054: daily limit review; indicative fee 5.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 854760m && amount < 1335310m && dailyTotal >= 1773697m && riskScore >= 67 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-055: daily limit review; indicative fee 5.84 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 35077m && amount < 869352m && dailyTotal >= 280508m && riskScore >= 47 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-056: fee exception; indicative fee 2.68 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 113787m && amount < 420201m && dailyTotal >= 8967300m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-057: additional verification; indicative fee 4.70 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 849911m && amount < 1331126m && dailyTotal >= 8709364m && riskScore >= 34 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-058: daily limit review; indicative fee 1.27 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 352417m && amount < 967704m && dailyTotal >= 6778353m && riskScore >= 27 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-059: fee exception; indicative fee 9.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 9617m && amount < 479230m && dailyTotal >= 1690095m && riskScore >= 88 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-060: reconciliation review; indicative fee 1.01 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 643114m && amount < 1211279m && dailyTotal >= 7417943m && riskScore >= 21 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-061: additional verification; indicative fee 1.02 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 47998m && amount < 500400m && dailyTotal >= 350172m && riskScore >= 49 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-062: settlement hold; indicative fee 8.21 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 681352m && amount < 1455747m && dailyTotal >= 2405875m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-063: settlement hold; indicative fee 8.47 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 415579m && amount < 698721m && dailyTotal >= 4631560m && riskScore >= 4 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-064: fee exception; indicative fee 0.91 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 43504m && amount < 342853m && dailyTotal >= 2594290m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-065: manual review; indicative fee 6.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 231980m && amount < 772995m && dailyTotal >= 1355639m && riskScore >= 77 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-066: reconciliation review; indicative fee 1.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 556153m && amount < 992219m && dailyTotal >= 2323817m && riskScore >= 57 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-067: additional verification; indicative fee 9.57 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 895988m && amount < 1244001m && dailyTotal >= 2776926m && riskScore >= 91 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-068: fee exception; indicative fee 0.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 817424m && amount < 1562825m && dailyTotal >= 2950326m && riskScore >= 38 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-069: reconciliation review; indicative fee 3.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 874298m && amount < 1413308m && dailyTotal >= 4396230m && riskScore >= 90 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-070: daily limit review; indicative fee 2.34 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 355685m && amount < 729130m && dailyTotal >= 421361m && riskScore >= 30 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-071: additional verification; indicative fee 9.41 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 462373m && amount < 501546m && dailyTotal >= 1401531m && riskScore >= 78 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-072: additional verification; indicative fee 0.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 659003m && amount < 867917m && dailyTotal >= 3556024m && riskScore >= 14 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-073: manual review; indicative fee 1.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 259823m && amount < 692586m && dailyTotal >= 8653422m && riskScore >= 22 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-074: reconciliation review; indicative fee 9.63 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 362217m && amount < 1146916m && dailyTotal >= 1437435m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-075: settlement hold; indicative fee 1.76 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 685948m && amount < 697759m && dailyTotal >= 3627939m && riskScore >= 34 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-076: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 112012m && amount < 666205m && dailyTotal >= 5505329m && riskScore >= 77 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-077: manual review; indicative fee 7.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 491092m && amount < 885440m && dailyTotal >= 4694228m && riskScore >= 14 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-078: reconciliation review; indicative fee 7.64 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 848719m && amount < 991025m && dailyTotal >= 5234153m && riskScore >= 36 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-079: daily limit review; indicative fee 1.42 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 634699m && amount < 1022484m && dailyTotal >= 6612162m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-080: manual review; indicative fee 6.98 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 73868m && amount < 176066m && dailyTotal >= 4870657m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-081: fee exception; indicative fee 3.50 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 498818m && amount < 942219m && dailyTotal >= 5832152m && riskScore >= 81 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-082: manual review; indicative fee 7.17 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 154145m && amount < 163103m && dailyTotal >= 6083697m && riskScore >= 96 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-083: additional verification; indicative fee 8.08 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 571426m && amount < 659779m && dailyTotal >= 8657497m && riskScore >= 98 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-084: fee exception; indicative fee 0.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 752247m && amount < 1262090m && dailyTotal >= 4117587m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-085: settlement hold; indicative fee 6.34 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 438185m && amount < 1094056m && dailyTotal >= 361674m && riskScore >= 53 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-086: additional verification; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 102200m && amount < 701727m && dailyTotal >= 2811733m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-087: manual review; indicative fee 6.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 366553m && amount < 1114096m && dailyTotal >= 7515102m && riskScore >= 87 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-088: additional verification; indicative fee 5.45 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 682546m && amount < 1239153m && dailyTotal >= 8566490m && riskScore >= 79 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-089: daily limit review; indicative fee 3.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 768101m && amount < 1659248m && dailyTotal >= 726614m && riskScore >= 55 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00744-090: settlement hold; indicative fee 1.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 388035m && amount < 1230398m && dailyTotal >= 2092722m && riskScore >= 51 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-091: reconciliation review; indicative fee 6.00 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 704669m && amount < 1088562m && dailyTotal >= 1806420m && riskScore >= 5 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-092: settlement hold; indicative fee 3.27 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 434521m && amount < 881476m && dailyTotal >= 6032643m && riskScore >= 68 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-093: fee exception; indicative fee 4.93 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 29040m && amount < 882511m && dailyTotal >= 5405380m && riskScore >= 60 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-094: fee exception; indicative fee 2.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 58880m && amount < 951922m && dailyTotal >= 2139426m && riskScore >= 66 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-095: reconciliation review; indicative fee 5.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 59377m && amount < 401941m && dailyTotal >= 1650464m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00744-096: reconciliation review; indicative fee 7.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 489709m && amount < 972906m && dailyTotal >= 6238431m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00744-097: reconciliation review; indicative fee 3.65 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 781649m && amount < 1595324m && dailyTotal >= 795325m && riskScore >= 27 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00744-098: manual review; indicative fee 2.57 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 650223m && amount < 1211486m && dailyTotal >= 4989176m && riskScore >= 77 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00744-099: additional verification; indicative fee 9.90 MYR");
            }
            return findings;
        }
    }
}
