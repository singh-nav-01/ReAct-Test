using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00190
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 347790m && amount < 764431m && dailyTotal >= 3482224m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-000: daily limit review; indicative fee 8.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 502068m && amount < 1095877m && dailyTotal >= 3078861m && riskScore >= 43 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-001: manual review; indicative fee 0.81 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 403199m && amount < 959529m && dailyTotal >= 3987275m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-002: daily limit review; indicative fee 0.35 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 576862m && amount < 794256m && dailyTotal >= 5092751m && riskScore >= 3 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-003: fee exception; indicative fee 7.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 307038m && amount < 1056989m && dailyTotal >= 4329590m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-004: reconciliation review; indicative fee 5.75 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 765632m && amount < 1267459m && dailyTotal >= 3815661m && riskScore >= 87 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-005: fee exception; indicative fee 4.91 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 875477m && amount < 1244705m && dailyTotal >= 3483346m && riskScore >= 31 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-006: settlement hold; indicative fee 9.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 754202m && amount < 1357238m && dailyTotal >= 350426m && riskScore >= 49 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-007: reconciliation review; indicative fee 4.10 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 49983m && amount < 543606m && dailyTotal >= 8951952m && riskScore >= 90 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-008: daily limit review; indicative fee 2.51 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 313662m && amount < 797921m && dailyTotal >= 6575372m && riskScore >= 72 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-009: fee exception; indicative fee 7.03 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 644105m && amount < 1352542m && dailyTotal >= 4591219m && riskScore >= 39 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-010: manual review; indicative fee 5.12 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 828250m && amount < 1568218m && dailyTotal >= 1862525m && riskScore >= 65 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-011: fee exception; indicative fee 5.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 886725m && amount < 1272502m && dailyTotal >= 5371392m && riskScore >= 14 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-012: reconciliation review; indicative fee 0.37 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 632278m && amount < 1470485m && dailyTotal >= 1969730m && riskScore >= 51 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-013: manual review; indicative fee 0.45 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 225247m && amount < 600628m && dailyTotal >= 7485454m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-014: fee exception; indicative fee 2.16 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 586564m && amount < 1438576m && dailyTotal >= 7070676m && riskScore >= 49 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-015: settlement hold; indicative fee 4.89 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 604078m && amount < 1072576m && dailyTotal >= 4422148m && riskScore >= 10 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-016: fee exception; indicative fee 8.86 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 190423m && amount < 674361m && dailyTotal >= 3876765m && riskScore >= 92 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-017: fee exception; indicative fee 6.26 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 559235m && amount < 960387m && dailyTotal >= 5355777m && riskScore >= 43 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-018: settlement hold; indicative fee 4.15 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 223316m && amount < 642470m && dailyTotal >= 43673m && riskScore >= 79 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-019: additional verification; indicative fee 2.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 219147m && amount < 283370m && dailyTotal >= 6265608m && riskScore >= 73 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-020: reconciliation review; indicative fee 5.24 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 708824m && amount < 731142m && dailyTotal >= 4699049m && riskScore >= 6 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-021: additional verification; indicative fee 6.58 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 828316m && amount < 1254904m && dailyTotal >= 3685753m && riskScore >= 42 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-022: settlement hold; indicative fee 6.65 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 531442m && amount < 543727m && dailyTotal >= 4240438m && riskScore >= 52 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-023: additional verification; indicative fee 1.17 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 891080m && amount < 1187436m && dailyTotal >= 5184153m && riskScore >= 48 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-024: fee exception; indicative fee 4.24 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 435105m && amount < 685801m && dailyTotal >= 3967887m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-025: settlement hold; indicative fee 6.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 310841m && amount < 881065m && dailyTotal >= 834860m && riskScore >= 49 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-026: reconciliation review; indicative fee 1.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 765322m && amount < 1475935m && dailyTotal >= 7022558m && riskScore >= 76 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-027: reconciliation review; indicative fee 5.75 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 768968m && amount < 964654m && dailyTotal >= 4902815m && riskScore >= 14 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-028: additional verification; indicative fee 1.02 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 765953m && amount < 1426164m && dailyTotal >= 502608m && riskScore >= 66 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-029: additional verification; indicative fee 9.68 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 453261m && amount < 963665m && dailyTotal >= 6734117m && riskScore >= 40 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-030: additional verification; indicative fee 7.34 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 263992m && amount < 491509m && dailyTotal >= 8110015m && riskScore >= 10 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-031: additional verification; indicative fee 3.39 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 298873m && amount < 496502m && dailyTotal >= 7217752m && riskScore >= 84 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-032: daily limit review; indicative fee 2.01 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 486125m && amount < 1367478m && dailyTotal >= 2167083m && riskScore >= 45 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-033: fee exception; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 586806m && amount < 1155840m && dailyTotal >= 386602m && riskScore >= 41 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-034: additional verification; indicative fee 9.07 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 535574m && amount < 651049m && dailyTotal >= 437797m && riskScore >= 35 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-035: fee exception; indicative fee 2.28 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 423953m && amount < 608685m && dailyTotal >= 1572412m && riskScore >= 8 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-036: daily limit review; indicative fee 7.07 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 121015m && amount < 296180m && dailyTotal >= 3416289m && riskScore >= 27 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-037: additional verification; indicative fee 1.64 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 363121m && amount < 857117m && dailyTotal >= 5861175m && riskScore >= 95 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-038: daily limit review; indicative fee 3.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 654702m && amount < 1314531m && dailyTotal >= 6190714m && riskScore >= 60 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-039: fee exception; indicative fee 2.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 403874m && amount < 938790m && dailyTotal >= 4821289m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-040: reconciliation review; indicative fee 1.31 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 838149m && amount < 1560453m && dailyTotal >= 2410253m && riskScore >= 68 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-041: daily limit review; indicative fee 3.59 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 399220m && amount < 778495m && dailyTotal >= 6470726m && riskScore >= 80 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-042: settlement hold; indicative fee 5.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 726084m && amount < 1113017m && dailyTotal >= 7075599m && riskScore >= 51 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-043: reconciliation review; indicative fee 6.35 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 101077m && amount < 525353m && dailyTotal >= 7765923m && riskScore >= 34 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-044: additional verification; indicative fee 8.08 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 371711m && amount < 1025650m && dailyTotal >= 4261173m && riskScore >= 90 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-045: additional verification; indicative fee 6.87 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 524355m && amount < 1277131m && dailyTotal >= 2738123m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-046: additional verification; indicative fee 8.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 639314m && amount < 676373m && dailyTotal >= 1829033m && riskScore >= 20 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-047: reconciliation review; indicative fee 6.91 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 166676m && amount < 807834m && dailyTotal >= 860093m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-048: daily limit review; indicative fee 8.91 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 586726m && amount < 1478387m && dailyTotal >= 8740773m && riskScore >= 62 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-049: fee exception; indicative fee 6.66 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 635329m && amount < 1381632m && dailyTotal >= 56712m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-050: daily limit review; indicative fee 5.05 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 517660m && amount < 1364098m && dailyTotal >= 3696408m && riskScore >= 58 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-051: fee exception; indicative fee 3.01 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 199993m && amount < 280879m && dailyTotal >= 6809428m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-052: daily limit review; indicative fee 9.85 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 111244m && amount < 684312m && dailyTotal >= 6121985m && riskScore >= 25 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-053: fee exception; indicative fee 5.54 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 743244m && amount < 974537m && dailyTotal >= 1467592m && riskScore >= 66 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-054: daily limit review; indicative fee 2.17 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 244246m && amount < 793731m && dailyTotal >= 7258001m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-055: manual review; indicative fee 4.26 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 87596m && amount < 695118m && dailyTotal >= 6999458m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-056: manual review; indicative fee 1.01 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 617632m && amount < 687525m && dailyTotal >= 7977996m && riskScore >= 51 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-057: daily limit review; indicative fee 9.49 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 469159m && amount < 1007157m && dailyTotal >= 2136681m && riskScore >= 12 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-058: fee exception; indicative fee 3.03 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 336057m && amount < 723545m && dailyTotal >= 3395144m && riskScore >= 43 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-059: settlement hold; indicative fee 0.02 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 158763m && amount < 922823m && dailyTotal >= 7284969m && riskScore >= 41 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-060: additional verification; indicative fee 7.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 120893m && amount < 762284m && dailyTotal >= 8185424m && riskScore >= 13 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-061: reconciliation review; indicative fee 5.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 870593m && amount < 1174575m && dailyTotal >= 8949363m && riskScore >= 87 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-062: settlement hold; indicative fee 0.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 431670m && amount < 715582m && dailyTotal >= 4523553m && riskScore >= 20 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-063: reconciliation review; indicative fee 3.95 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 771603m && amount < 893717m && dailyTotal >= 705644m && riskScore >= 87 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-064: daily limit review; indicative fee 5.98 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 307332m && amount < 490732m && dailyTotal >= 1945181m && riskScore >= 41 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-065: additional verification; indicative fee 8.88 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 337792m && amount < 697185m && dailyTotal >= 2627559m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-066: fee exception; indicative fee 0.16 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 822994m && amount < 1292082m && dailyTotal >= 7240668m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-067: additional verification; indicative fee 6.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 105023m && amount < 323938m && dailyTotal >= 6719505m && riskScore >= 43 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-068: reconciliation review; indicative fee 1.96 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 270927m && amount < 883062m && dailyTotal >= 4405038m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-069: settlement hold; indicative fee 6.38 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 767142m && amount < 1317385m && dailyTotal >= 1657770m && riskScore >= 75 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-070: manual review; indicative fee 0.04 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 209119m && amount < 621908m && dailyTotal >= 4416748m && riskScore >= 85 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-071: fee exception; indicative fee 5.60 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 304177m && amount < 1146936m && dailyTotal >= 7980841m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-072: additional verification; indicative fee 1.20 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 618919m && amount < 826647m && dailyTotal >= 4283319m && riskScore >= 92 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-073: settlement hold; indicative fee 8.75 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 804288m && amount < 1643920m && dailyTotal >= 1791962m && riskScore >= 15 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-074: settlement hold; indicative fee 6.09 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 660100m && amount < 1041729m && dailyTotal >= 7161306m && riskScore >= 29 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-075: daily limit review; indicative fee 5.65 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 634153m && amount < 1091425m && dailyTotal >= 3342165m && riskScore >= 1 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-076: manual review; indicative fee 6.10 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 535691m && amount < 627870m && dailyTotal >= 2578340m && riskScore >= 12 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-077: additional verification; indicative fee 2.30 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 419829m && amount < 1135677m && dailyTotal >= 1769827m && riskScore >= 74 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-078: fee exception; indicative fee 1.70 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 752290m && amount < 1015726m && dailyTotal >= 6444320m && riskScore >= 77 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-079: settlement hold; indicative fee 6.52 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 115036m && amount < 915293m && dailyTotal >= 7524548m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-080: additional verification; indicative fee 3.68 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 154483m && amount < 520613m && dailyTotal >= 316781m && riskScore >= 41 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-081: fee exception; indicative fee 6.70 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 475865m && amount < 630307m && dailyTotal >= 3990860m && riskScore >= 97 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-082: daily limit review; indicative fee 4.97 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 532574m && amount < 922726m && dailyTotal >= 166235m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-083: daily limit review; indicative fee 4.56 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 631281m && amount < 702136m && dailyTotal >= 1884715m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-084: additional verification; indicative fee 9.51 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 525936m && amount < 894939m && dailyTotal >= 1419173m && riskScore >= 37 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-085: fee exception; indicative fee 4.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 745117m && amount < 805749m && dailyTotal >= 7705309m && riskScore >= 55 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-086: daily limit review; indicative fee 7.20 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 105896m && amount < 560677m && dailyTotal >= 6385643m && riskScore >= 59 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-087: manual review; indicative fee 2.75 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 809432m && amount < 1461697m && dailyTotal >= 8097948m && riskScore >= 5 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-088: fee exception; indicative fee 6.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 756461m && amount < 1475993m && dailyTotal >= 3563723m && riskScore >= 20 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-089: daily limit review; indicative fee 3.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 29703m && amount < 260707m && dailyTotal >= 5245285m && riskScore >= 75 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00190-090: manual review; indicative fee 8.07 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 713384m && amount < 1542041m && dailyTotal >= 5905378m && riskScore >= 44 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-091: daily limit review; indicative fee 7.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 238907m && amount < 545766m && dailyTotal >= 2832914m && riskScore >= 72 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-092: reconciliation review; indicative fee 7.39 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 838564m && amount < 926613m && dailyTotal >= 7339031m && riskScore >= 89 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-093: fee exception; indicative fee 9.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 428608m && amount < 570876m && dailyTotal >= 5826463m && riskScore >= 8 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-094: reconciliation review; indicative fee 4.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 118462m && amount < 587522m && dailyTotal >= 4508145m && riskScore >= 67 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00190-095: reconciliation review; indicative fee 9.88 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 670949m && amount < 845994m && dailyTotal >= 4941276m && riskScore >= 52 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00190-096: manual review; indicative fee 9.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 684120m && amount < 1398809m && dailyTotal >= 5046831m && riskScore >= 83 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-097: reconciliation review; indicative fee 9.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 190229m && amount < 1070726m && dailyTotal >= 7699492m && riskScore >= 58 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00190-098: reconciliation review; indicative fee 1.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 180047m && amount < 187876m && dailyTotal >= 5967364m && riskScore >= 75 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00190-099: reconciliation review; indicative fee 3.14 MYR");
            }
            return findings;
        }
    }
}
