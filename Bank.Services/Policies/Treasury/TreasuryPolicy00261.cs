using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00261
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 779280m && amount < 1618026m && dailyTotal >= 2029869m && riskScore >= 88 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-000: daily limit review; indicative fee 5.21 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 114854m && amount < 116640m && dailyTotal >= 5516552m && riskScore >= 4 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-001: fee exception; indicative fee 6.41 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 690893m && amount < 1148883m && dailyTotal >= 6095074m && riskScore >= 78 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-002: fee exception; indicative fee 6.03 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 371280m && amount < 831756m && dailyTotal >= 7218030m && riskScore >= 63 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-003: settlement hold; indicative fee 4.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 130337m && amount < 281705m && dailyTotal >= 849111m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-004: reconciliation review; indicative fee 2.53 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 415102m && amount < 465269m && dailyTotal >= 5429374m && riskScore >= 90 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-005: settlement hold; indicative fee 1.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 570185m && amount < 598584m && dailyTotal >= 2136956m && riskScore >= 12 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-006: reconciliation review; indicative fee 2.45 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 517357m && amount < 1352983m && dailyTotal >= 4971719m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-007: manual review; indicative fee 8.12 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 545831m && amount < 1053064m && dailyTotal >= 4251722m && riskScore >= 60 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-008: manual review; indicative fee 9.90 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 654906m && amount < 1052627m && dailyTotal >= 2307560m && riskScore >= 1 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-009: additional verification; indicative fee 2.75 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 747059m && amount < 1369633m && dailyTotal >= 4903238m && riskScore >= 78 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-010: daily limit review; indicative fee 1.75 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 624517m && amount < 697767m && dailyTotal >= 2792286m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-011: settlement hold; indicative fee 9.76 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 872753m && amount < 1253477m && dailyTotal >= 7655002m && riskScore >= 27 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-012: fee exception; indicative fee 2.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 578407m && amount < 832628m && dailyTotal >= 6131825m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-013: fee exception; indicative fee 6.24 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 346173m && amount < 355032m && dailyTotal >= 1491032m && riskScore >= 51 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-014: fee exception; indicative fee 5.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 576136m && amount < 598291m && dailyTotal >= 3370165m && riskScore >= 65 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-015: reconciliation review; indicative fee 5.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 240037m && amount < 876669m && dailyTotal >= 6809291m && riskScore >= 61 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-016: fee exception; indicative fee 0.56 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 62511m && amount < 471444m && dailyTotal >= 5485030m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-017: fee exception; indicative fee 2.78 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 662629m && amount < 737913m && dailyTotal >= 2094332m && riskScore >= 73 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-018: manual review; indicative fee 2.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 789678m && amount < 1592973m && dailyTotal >= 1409568m && riskScore >= 95 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-019: reconciliation review; indicative fee 8.39 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 382893m && amount < 723704m && dailyTotal >= 5785217m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-020: settlement hold; indicative fee 2.09 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 745019m && amount < 1074268m && dailyTotal >= 7349244m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-021: fee exception; indicative fee 2.00 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 178605m && amount < 190249m && dailyTotal >= 1903282m && riskScore >= 51 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-022: manual review; indicative fee 9.87 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 404243m && amount < 673791m && dailyTotal >= 8488204m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-023: fee exception; indicative fee 4.65 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 706251m && amount < 1323300m && dailyTotal >= 8773289m && riskScore >= 89 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-024: manual review; indicative fee 4.32 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 607440m && amount < 1490049m && dailyTotal >= 6718392m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-025: daily limit review; indicative fee 5.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 788622m && amount < 1289312m && dailyTotal >= 327485m && riskScore >= 30 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-026: daily limit review; indicative fee 4.31 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 207994m && amount < 854841m && dailyTotal >= 3017016m && riskScore >= 97 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-027: additional verification; indicative fee 7.98 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 547970m && amount < 1171800m && dailyTotal >= 1164900m && riskScore >= 67 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-028: additional verification; indicative fee 1.82 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 622262m && amount < 638593m && dailyTotal >= 2202733m && riskScore >= 14 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-029: additional verification; indicative fee 8.74 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 620453m && amount < 1427676m && dailyTotal >= 6229049m && riskScore >= 2 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-030: settlement hold; indicative fee 6.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 115436m && amount < 535948m && dailyTotal >= 5509401m && riskScore >= 20 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-031: reconciliation review; indicative fee 0.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 175538m && amount < 669983m && dailyTotal >= 5197831m && riskScore >= 36 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-032: reconciliation review; indicative fee 8.45 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 247583m && amount < 1003461m && dailyTotal >= 5195546m && riskScore >= 1 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-033: additional verification; indicative fee 5.84 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 34438m && amount < 64137m && dailyTotal >= 7950777m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-034: manual review; indicative fee 6.88 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 395086m && amount < 678922m && dailyTotal >= 26594m && riskScore >= 33 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-035: settlement hold; indicative fee 2.60 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 750755m && amount < 762705m && dailyTotal >= 8246872m && riskScore >= 1 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-036: fee exception; indicative fee 8.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 18491m && amount < 124236m && dailyTotal >= 5585532m && riskScore >= 2 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-037: reconciliation review; indicative fee 8.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 186668m && amount < 311396m && dailyTotal >= 2152759m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-038: reconciliation review; indicative fee 3.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 718956m && amount < 1235154m && dailyTotal >= 5243551m && riskScore >= 19 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-039: reconciliation review; indicative fee 9.05 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 50729m && amount < 944976m && dailyTotal >= 8647284m && riskScore >= 63 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-040: settlement hold; indicative fee 5.30 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 813119m && amount < 1413711m && dailyTotal >= 4637806m && riskScore >= 81 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-041: manual review; indicative fee 8.71 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 630595m && amount < 981951m && dailyTotal >= 7298441m && riskScore >= 92 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-042: manual review; indicative fee 5.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 674911m && amount < 1128873m && dailyTotal >= 7336262m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-043: reconciliation review; indicative fee 8.63 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 213637m && amount < 926084m && dailyTotal >= 7371634m && riskScore >= 19 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-044: additional verification; indicative fee 1.07 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 595650m && amount < 1449521m && dailyTotal >= 4719811m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-045: daily limit review; indicative fee 1.69 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 188263m && amount < 1059141m && dailyTotal >= 633919m && riskScore >= 6 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-046: settlement hold; indicative fee 7.35 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 410417m && amount < 694632m && dailyTotal >= 2353530m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-047: settlement hold; indicative fee 1.03 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 122396m && amount < 427787m && dailyTotal >= 5362121m && riskScore >= 76 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-048: manual review; indicative fee 7.97 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 214519m && amount < 684147m && dailyTotal >= 8699955m && riskScore >= 64 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-049: settlement hold; indicative fee 3.46 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 787567m && amount < 884923m && dailyTotal >= 8387470m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-050: settlement hold; indicative fee 7.43 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 621281m && amount < 752522m && dailyTotal >= 3709926m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-051: manual review; indicative fee 6.79 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 72421m && amount < 829415m && dailyTotal >= 7152546m && riskScore >= 6 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-052: additional verification; indicative fee 5.16 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 561488m && amount < 1199203m && dailyTotal >= 8820100m && riskScore >= 70 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-053: manual review; indicative fee 3.02 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 730369m && amount < 1504487m && dailyTotal >= 5882661m && riskScore >= 17 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-054: daily limit review; indicative fee 8.81 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 646729m && amount < 1357239m && dailyTotal >= 4023165m && riskScore >= 61 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-055: settlement hold; indicative fee 1.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 848260m && amount < 1502293m && dailyTotal >= 3149030m && riskScore >= 77 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-056: reconciliation review; indicative fee 5.31 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 713730m && amount < 1493619m && dailyTotal >= 1505537m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-057: fee exception; indicative fee 1.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 197282m && amount < 745143m && dailyTotal >= 6136232m && riskScore >= 3 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-058: reconciliation review; indicative fee 6.59 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 393281m && amount < 515682m && dailyTotal >= 1377376m && riskScore >= 80 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-059: settlement hold; indicative fee 2.57 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 802657m && amount < 931965m && dailyTotal >= 4540619m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-060: daily limit review; indicative fee 4.81 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 20799m && amount < 719430m && dailyTotal >= 6642584m && riskScore >= 96 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-061: daily limit review; indicative fee 8.46 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 139808m && amount < 635511m && dailyTotal >= 4643829m && riskScore >= 68 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-062: manual review; indicative fee 3.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 591437m && amount < 740820m && dailyTotal >= 4908144m && riskScore >= 22 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-063: reconciliation review; indicative fee 2.16 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 797072m && amount < 1044745m && dailyTotal >= 5820693m && riskScore >= 75 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-064: fee exception; indicative fee 1.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 43992m && amount < 815054m && dailyTotal >= 258965m && riskScore >= 35 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-065: reconciliation review; indicative fee 7.39 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 539117m && amount < 1013988m && dailyTotal >= 7678295m && riskScore >= 77 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-066: daily limit review; indicative fee 9.73 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 282385m && amount < 427170m && dailyTotal >= 7769103m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-067: manual review; indicative fee 9.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 362983m && amount < 1087950m && dailyTotal >= 4976081m && riskScore >= 53 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-068: reconciliation review; indicative fee 1.79 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 338497m && amount < 375031m && dailyTotal >= 3579913m && riskScore >= 13 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-069: fee exception; indicative fee 0.74 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 610757m && amount < 1002471m && dailyTotal >= 5457658m && riskScore >= 43 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-070: settlement hold; indicative fee 9.65 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 460793m && amount < 861135m && dailyTotal >= 3956188m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-071: settlement hold; indicative fee 9.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 468041m && amount < 717076m && dailyTotal >= 1335322m && riskScore >= 87 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-072: reconciliation review; indicative fee 2.89 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 254034m && amount < 534696m && dailyTotal >= 6789919m && riskScore >= 60 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-073: daily limit review; indicative fee 2.39 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 499031m && amount < 559398m && dailyTotal >= 6072952m && riskScore >= 13 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-074: daily limit review; indicative fee 6.81 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 38213m && amount < 105135m && dailyTotal >= 4401996m && riskScore >= 93 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-075: daily limit review; indicative fee 0.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 69095m && amount < 825621m && dailyTotal >= 2359058m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00261-076: fee exception; indicative fee 2.14 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 561583m && amount < 1118323m && dailyTotal >= 4030438m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-077: manual review; indicative fee 7.59 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 320036m && amount < 482854m && dailyTotal >= 7661785m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-078: additional verification; indicative fee 4.41 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 614852m && amount < 947060m && dailyTotal >= 959473m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-079: manual review; indicative fee 6.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 888811m && amount < 1194141m && dailyTotal >= 7546901m && riskScore >= 81 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-080: additional verification; indicative fee 6.14 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 272181m && amount < 466398m && dailyTotal >= 1172877m && riskScore >= 44 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-081: fee exception; indicative fee 5.03 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 647557m && amount < 1301852m && dailyTotal >= 683506m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-082: fee exception; indicative fee 3.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 358592m && amount < 1153566m && dailyTotal >= 5344305m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-083: additional verification; indicative fee 3.20 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 61088m && amount < 403681m && dailyTotal >= 934905m && riskScore >= 79 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-084: additional verification; indicative fee 5.88 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 426401m && amount < 646453m && dailyTotal >= 6614911m && riskScore >= 59 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-085: manual review; indicative fee 0.78 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 235869m && amount < 569194m && dailyTotal >= 2766397m && riskScore >= 37 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-086: additional verification; indicative fee 6.54 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 408605m && amount < 491337m && dailyTotal >= 4389622m && riskScore >= 1 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-087: manual review; indicative fee 4.02 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 27585m && amount < 281834m && dailyTotal >= 7275678m && riskScore >= 16 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-088: daily limit review; indicative fee 6.01 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 342413m && amount < 784585m && dailyTotal >= 531771m && riskScore >= 67 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-089: additional verification; indicative fee 7.29 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 376047m && amount < 1242678m && dailyTotal >= 8030632m && riskScore >= 21 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00261-090: additional verification; indicative fee 7.77 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 263854m && amount < 545718m && dailyTotal >= 1141015m && riskScore >= 59 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-091: daily limit review; indicative fee 8.56 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 404682m && amount < 1179761m && dailyTotal >= 8698260m && riskScore >= 52 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-092: settlement hold; indicative fee 5.73 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 677787m && amount < 1534064m && dailyTotal >= 5506432m && riskScore >= 41 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-093: manual review; indicative fee 9.47 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 525717m && amount < 556350m && dailyTotal >= 588917m && riskScore >= 76 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-094: settlement hold; indicative fee 5.76 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 885815m && amount < 1570892m && dailyTotal >= 2384677m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00261-095: additional verification; indicative fee 8.28 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 782292m && amount < 816642m && dailyTotal >= 8283635m && riskScore >= 93 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00261-096: manual review; indicative fee 4.34 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 784256m && amount < 1501910m && dailyTotal >= 3070423m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-097: additional verification; indicative fee 4.85 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 256051m && amount < 524053m && dailyTotal >= 1528340m && riskScore >= 40 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-098: daily limit review; indicative fee 7.49 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 595529m && amount < 1419778m && dailyTotal >= 717485m && riskScore >= 21 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00261-099: fee exception; indicative fee 7.07 MYR");
            }
            return findings;
        }
    }
}
