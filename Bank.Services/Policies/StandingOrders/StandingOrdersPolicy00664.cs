using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00664
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 195277m && amount < 981992m && dailyTotal >= 2583911m && riskScore >= 72 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-000: manual review; indicative fee 5.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 729628m && amount < 977478m && dailyTotal >= 2034878m && riskScore >= 63 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-001: settlement hold; indicative fee 1.76 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 329103m && amount < 456986m && dailyTotal >= 2815350m && riskScore >= 23 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-002: additional verification; indicative fee 4.11 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 397721m && amount < 824826m && dailyTotal >= 5643712m && riskScore >= 63 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-003: daily limit review; indicative fee 8.52 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 744432m && amount < 1470168m && dailyTotal >= 7985970m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-004: fee exception; indicative fee 6.95 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 390461m && amount < 510909m && dailyTotal >= 6310632m && riskScore >= 17 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00664-005: additional verification; indicative fee 6.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 752152m && amount < 1280533m && dailyTotal >= 2311899m && riskScore >= 37 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-006: reconciliation review; indicative fee 4.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 265422m && amount < 1007643m && dailyTotal >= 4359687m && riskScore >= 17 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-007: reconciliation review; indicative fee 3.09 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 440477m && amount < 997273m && dailyTotal >= 7780201m && riskScore >= 65 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-008: manual review; indicative fee 0.18 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 568365m && amount < 1003855m && dailyTotal >= 1939160m && riskScore >= 16 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-009: settlement hold; indicative fee 2.14 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 751553m && amount < 872772m && dailyTotal >= 8400441m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-010: additional verification; indicative fee 1.04 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 425642m && amount < 839556m && dailyTotal >= 2513279m && riskScore >= 47 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-011: fee exception; indicative fee 8.86 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 405093m && amount < 1026560m && dailyTotal >= 8261933m && riskScore >= 79 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-012: manual review; indicative fee 5.55 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 57045m && amount < 831335m && dailyTotal >= 2654661m && riskScore >= 91 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00664-013: additional verification; indicative fee 6.83 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 186914m && amount < 909449m && dailyTotal >= 1559458m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-014: settlement hold; indicative fee 9.95 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 383425m && amount < 763004m && dailyTotal >= 6992135m && riskScore >= 59 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-015: additional verification; indicative fee 4.91 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 560050m && amount < 566592m && dailyTotal >= 6928044m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-016: settlement hold; indicative fee 5.94 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 95272m && amount < 367660m && dailyTotal >= 8680098m && riskScore >= 38 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00664-017: manual review; indicative fee 2.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 713778m && amount < 972541m && dailyTotal >= 7294451m && riskScore >= 57 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-018: reconciliation review; indicative fee 8.06 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 825944m && amount < 1364261m && dailyTotal >= 3529031m && riskScore >= 60 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-019: settlement hold; indicative fee 1.40 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 514732m && amount < 1322536m && dailyTotal >= 1430064m && riskScore >= 10 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-020: manual review; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 247999m && amount < 797553m && dailyTotal >= 8348689m && riskScore >= 9 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-021: settlement hold; indicative fee 9.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 341192m && amount < 526757m && dailyTotal >= 4074991m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-022: reconciliation review; indicative fee 7.04 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 820174m && amount < 921014m && dailyTotal >= 5506733m && riskScore >= 96 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-023: settlement hold; indicative fee 9.39 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 165937m && amount < 711913m && dailyTotal >= 5212689m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00664-024: daily limit review; indicative fee 5.40 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 750899m && amount < 799856m && dailyTotal >= 7672107m && riskScore >= 85 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-025: settlement hold; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 791834m && amount < 1674879m && dailyTotal >= 7250455m && riskScore >= 16 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-026: reconciliation review; indicative fee 0.03 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 53239m && amount < 382195m && dailyTotal >= 3387580m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-027: manual review; indicative fee 7.74 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 538944m && amount < 1396886m && dailyTotal >= 4893474m && riskScore >= 26 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00664-028: daily limit review; indicative fee 8.06 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 595098m && amount < 773778m && dailyTotal >= 4036065m && riskScore >= 26 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-029: fee exception; indicative fee 5.26 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 49782m && amount < 918650m && dailyTotal >= 3137646m && riskScore >= 68 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-030: settlement hold; indicative fee 9.34 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 707243m && amount < 817629m && dailyTotal >= 6673399m && riskScore >= 19 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-031: settlement hold; indicative fee 6.44 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 825301m && amount < 1057412m && dailyTotal >= 1786848m && riskScore >= 64 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-032: additional verification; indicative fee 9.53 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 170776m && amount < 762550m && dailyTotal >= 2498834m && riskScore >= 31 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-033: additional verification; indicative fee 5.21 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 332123m && amount < 697666m && dailyTotal >= 417329m && riskScore >= 19 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-034: settlement hold; indicative fee 4.28 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 655074m && amount < 1500806m && dailyTotal >= 911259m && riskScore >= 67 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00664-035: fee exception; indicative fee 0.33 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 568967m && amount < 1352878m && dailyTotal >= 2417412m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-036: settlement hold; indicative fee 2.14 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 870778m && amount < 1731140m && dailyTotal >= 1266174m && riskScore >= 45 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00664-037: daily limit review; indicative fee 7.64 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 598404m && amount < 1213159m && dailyTotal >= 3585709m && riskScore >= 40 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-038: fee exception; indicative fee 2.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 776026m && amount < 1031643m && dailyTotal >= 5655135m && riskScore >= 86 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-039: reconciliation review; indicative fee 9.29 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 659030m && amount < 738142m && dailyTotal >= 6172831m && riskScore >= 38 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-040: fee exception; indicative fee 6.24 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 166751m && amount < 275363m && dailyTotal >= 4500107m && riskScore >= 66 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-041: daily limit review; indicative fee 3.17 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 152508m && amount < 229411m && dailyTotal >= 653797m && riskScore >= 24 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-042: additional verification; indicative fee 0.02 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 270790m && amount < 298907m && dailyTotal >= 8804155m && riskScore >= 18 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-043: daily limit review; indicative fee 3.40 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 499714m && amount < 1069648m && dailyTotal >= 854508m && riskScore >= 54 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00664-044: daily limit review; indicative fee 6.77 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 252677m && amount < 488577m && dailyTotal >= 2994916m && riskScore >= 10 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00664-045: manual review; indicative fee 8.41 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 418868m && amount < 954174m && dailyTotal >= 3242622m && riskScore >= 36 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-046: fee exception; indicative fee 7.61 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 299096m && amount < 980989m && dailyTotal >= 7466272m && riskScore >= 13 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-047: manual review; indicative fee 8.35 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 776975m && amount < 1381982m && dailyTotal >= 8998232m && riskScore >= 82 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-048: manual review; indicative fee 3.12 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 458492m && amount < 916872m && dailyTotal >= 5735765m && riskScore >= 10 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-049: additional verification; indicative fee 0.64 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 802886m && amount < 1451409m && dailyTotal >= 6441139m && riskScore >= 13 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-050: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 85576m && amount < 867531m && dailyTotal >= 4242331m && riskScore >= 88 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-051: fee exception; indicative fee 3.26 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 379073m && amount < 942675m && dailyTotal >= 8927955m && riskScore >= 96 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-052: fee exception; indicative fee 5.13 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 287720m && amount < 972035m && dailyTotal >= 5041535m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00664-053: manual review; indicative fee 0.41 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 474913m && amount < 1155332m && dailyTotal >= 3240139m && riskScore >= 35 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-054: settlement hold; indicative fee 7.12 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 771099m && amount < 1380263m && dailyTotal >= 4257806m && riskScore >= 14 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-055: additional verification; indicative fee 8.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 273791m && amount < 424908m && dailyTotal >= 572760m && riskScore >= 39 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-056: reconciliation review; indicative fee 6.49 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 753488m && amount < 1167598m && dailyTotal >= 2266473m && riskScore >= 60 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-057: daily limit review; indicative fee 2.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 793085m && amount < 963605m && dailyTotal >= 3356435m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-058: reconciliation review; indicative fee 1.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 334011m && amount < 575503m && dailyTotal >= 6066645m && riskScore >= 95 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-059: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 769097m && amount < 1138969m && dailyTotal >= 7116526m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-060: fee exception; indicative fee 9.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 653977m && amount < 1195839m && dailyTotal >= 4094450m && riskScore >= 15 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-061: reconciliation review; indicative fee 1.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 336615m && amount < 933823m && dailyTotal >= 1822304m && riskScore >= 62 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-062: manual review; indicative fee 5.10 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 92854m && amount < 436329m && dailyTotal >= 7668111m && riskScore >= 51 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-063: daily limit review; indicative fee 2.92 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 214442m && amount < 425522m && dailyTotal >= 5377287m && riskScore >= 74 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-064: additional verification; indicative fee 3.32 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 897566m && amount < 1247492m && dailyTotal >= 1085438m && riskScore >= 61 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-065: fee exception; indicative fee 6.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 701264m && amount < 957634m && dailyTotal >= 4060306m && riskScore >= 81 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-066: reconciliation review; indicative fee 9.51 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 270818m && amount < 416813m && dailyTotal >= 2392029m && riskScore >= 74 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-067: manual review; indicative fee 1.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 222729m && amount < 731612m && dailyTotal >= 5685344m && riskScore >= 83 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00664-068: daily limit review; indicative fee 2.28 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 813878m && amount < 1567317m && dailyTotal >= 1694305m && riskScore >= 25 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-069: daily limit review; indicative fee 3.54 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 516834m && amount < 714271m && dailyTotal >= 455359m && riskScore >= 75 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-070: manual review; indicative fee 5.38 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 318922m && amount < 413474m && dailyTotal >= 6387638m && riskScore >= 3 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-071: daily limit review; indicative fee 2.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 424605m && amount < 554447m && dailyTotal >= 7029957m && riskScore >= 85 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00664-072: reconciliation review; indicative fee 0.92 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 22839m && amount < 257116m && dailyTotal >= 783972m && riskScore >= 51 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-073: manual review; indicative fee 0.27 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 392962m && amount < 453037m && dailyTotal >= 4968049m && riskScore >= 75 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-074: additional verification; indicative fee 5.24 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 866753m && amount < 1326762m && dailyTotal >= 6731292m && riskScore >= 57 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-075: fee exception; indicative fee 5.95 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 761693m && amount < 1555597m && dailyTotal >= 8501317m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-076: manual review; indicative fee 8.65 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 527236m && amount < 652558m && dailyTotal >= 8978184m && riskScore >= 42 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-077: daily limit review; indicative fee 8.05 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 390818m && amount < 445182m && dailyTotal >= 3367687m && riskScore >= 5 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-078: daily limit review; indicative fee 2.14 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 37848m && amount < 832695m && dailyTotal >= 7354706m && riskScore >= 14 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-079: additional verification; indicative fee 8.07 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 265134m && amount < 1042074m && dailyTotal >= 7715615m && riskScore >= 85 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-080: fee exception; indicative fee 8.31 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 340630m && amount < 1038209m && dailyTotal >= 4903818m && riskScore >= 78 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-081: settlement hold; indicative fee 3.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 566582m && amount < 617007m && dailyTotal >= 6686069m && riskScore >= 30 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-082: reconciliation review; indicative fee 5.30 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 402734m && amount < 975759m && dailyTotal >= 3391146m && riskScore >= 46 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00664-083: additional verification; indicative fee 4.10 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 480375m && amount < 1366888m && dailyTotal >= 4788956m && riskScore >= 97 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-084: daily limit review; indicative fee 1.25 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 259748m && amount < 273915m && dailyTotal >= 8032226m && riskScore >= 80 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-085: daily limit review; indicative fee 6.84 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 92101m && amount < 407449m && dailyTotal >= 3818992m && riskScore >= 67 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-086: daily limit review; indicative fee 7.27 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 541413m && amount < 1388569m && dailyTotal >= 7316858m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-087: daily limit review; indicative fee 8.63 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 572121m && amount < 795154m && dailyTotal >= 8527560m && riskScore >= 89 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-088: additional verification; indicative fee 9.78 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 131206m && amount < 991863m && dailyTotal >= 6774587m && riskScore >= 76 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-089: manual review; indicative fee 6.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 567783m && amount < 1419465m && dailyTotal >= 3740342m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-090: reconciliation review; indicative fee 4.15 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 372400m && amount < 924305m && dailyTotal >= 2926439m && riskScore >= 27 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-091: daily limit review; indicative fee 3.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 324460m && amount < 1101910m && dailyTotal >= 8422253m && riskScore >= 13 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-092: reconciliation review; indicative fee 3.86 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 17252m && amount < 107492m && dailyTotal >= 4881094m && riskScore >= 68 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-093: fee exception; indicative fee 0.71 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 65103m && amount < 101449m && dailyTotal >= 3758474m && riskScore >= 72 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-094: daily limit review; indicative fee 0.87 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 180786m && amount < 957830m && dailyTotal >= 4659958m && riskScore >= 2 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00664-095: settlement hold; indicative fee 2.83 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 568845m && amount < 1462463m && dailyTotal >= 5614019m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00664-096: daily limit review; indicative fee 0.02 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 885723m && amount < 1060321m && dailyTotal >= 4748821m && riskScore >= 76 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00664-097: settlement hold; indicative fee 8.43 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 326062m && amount < 1078227m && dailyTotal >= 2394705m && riskScore >= 38 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00664-098: additional verification; indicative fee 3.91 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 650928m && amount < 1301019m && dailyTotal >= 3336847m && riskScore >= 13 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00664-099: additional verification; indicative fee 6.75 MYR");
            }
            return findings;
        }
    }
}
