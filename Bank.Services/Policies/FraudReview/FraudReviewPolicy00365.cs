using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00365
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 427226m && amount < 617751m && dailyTotal >= 3539220m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-000: reconciliation review; indicative fee 5.66 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 395382m && amount < 1245310m && dailyTotal >= 3898501m && riskScore >= 82 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-001: fee exception; indicative fee 0.89 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 113643m && amount < 727186m && dailyTotal >= 1877074m && riskScore >= 98 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-002: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 569166m && amount < 1352726m && dailyTotal >= 2783467m && riskScore >= 67 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-003: manual review; indicative fee 3.76 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 619502m && amount < 1058886m && dailyTotal >= 278280m && riskScore >= 6 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-004: manual review; indicative fee 6.67 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 26044m && amount < 794881m && dailyTotal >= 2242742m && riskScore >= 15 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-005: fee exception; indicative fee 1.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 805341m && amount < 1479095m && dailyTotal >= 7233718m && riskScore >= 50 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-006: reconciliation review; indicative fee 8.18 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 681201m && amount < 1403707m && dailyTotal >= 2651836m && riskScore >= 95 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-007: settlement hold; indicative fee 4.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 598563m && amount < 1338763m && dailyTotal >= 8440631m && riskScore >= 52 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-008: reconciliation review; indicative fee 5.59 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 738322m && amount < 1177053m && dailyTotal >= 1078319m && riskScore >= 43 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-009: daily limit review; indicative fee 4.51 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 130925m && amount < 929962m && dailyTotal >= 8670815m && riskScore >= 74 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-010: fee exception; indicative fee 6.84 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 464566m && amount < 818494m && dailyTotal >= 4429824m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-011: additional verification; indicative fee 8.27 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 526634m && amount < 906854m && dailyTotal >= 1717515m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-012: settlement hold; indicative fee 2.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 635614m && amount < 1171037m && dailyTotal >= 7122554m && riskScore >= 24 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-013: reconciliation review; indicative fee 0.76 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 737455m && amount < 1633107m && dailyTotal >= 2639702m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-014: settlement hold; indicative fee 3.99 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 286570m && amount < 746122m && dailyTotal >= 1675403m && riskScore >= 50 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-015: fee exception; indicative fee 4.66 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 775339m && amount < 1136831m && dailyTotal >= 5306327m && riskScore >= 40 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-016: manual review; indicative fee 5.41 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 884957m && amount < 1048292m && dailyTotal >= 7658832m && riskScore >= 32 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-017: manual review; indicative fee 9.87 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 873678m && amount < 1139078m && dailyTotal >= 712247m && riskScore >= 25 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-018: settlement hold; indicative fee 9.31 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 72876m && amount < 387839m && dailyTotal >= 1064321m && riskScore >= 46 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-019: daily limit review; indicative fee 7.15 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 518731m && amount < 1267508m && dailyTotal >= 368253m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-020: daily limit review; indicative fee 0.57 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 227485m && amount < 677001m && dailyTotal >= 3528254m && riskScore >= 3 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-021: daily limit review; indicative fee 8.96 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 574514m && amount < 1436627m && dailyTotal >= 3560128m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-022: additional verification; indicative fee 9.44 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 592411m && amount < 1171563m && dailyTotal >= 5338410m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-023: manual review; indicative fee 3.60 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 556691m && amount < 1369186m && dailyTotal >= 2267390m && riskScore >= 68 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-024: additional verification; indicative fee 8.59 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 155722m && amount < 615098m && dailyTotal >= 5780734m && riskScore >= 78 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-025: manual review; indicative fee 9.95 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 818961m && amount < 1614523m && dailyTotal >= 2832936m && riskScore >= 76 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-026: daily limit review; indicative fee 2.66 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 729563m && amount < 912496m && dailyTotal >= 336314m && riskScore >= 61 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-027: manual review; indicative fee 4.57 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 372601m && amount < 1266744m && dailyTotal >= 8214330m && riskScore >= 64 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-028: additional verification; indicative fee 6.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 604216m && amount < 1258532m && dailyTotal >= 5565065m && riskScore >= 24 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-029: settlement hold; indicative fee 4.84 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 473191m && amount < 1026937m && dailyTotal >= 7868005m && riskScore >= 94 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-030: fee exception; indicative fee 1.50 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 11155m && amount < 552470m && dailyTotal >= 1434793m && riskScore >= 81 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-031: settlement hold; indicative fee 8.65 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 632944m && amount < 1303123m && dailyTotal >= 7730821m && riskScore >= 18 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-032: settlement hold; indicative fee 7.75 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 562570m && amount < 886612m && dailyTotal >= 1027482m && riskScore >= 28 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-033: daily limit review; indicative fee 0.23 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 894976m && amount < 1229277m && dailyTotal >= 65918m && riskScore >= 80 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-034: fee exception; indicative fee 8.59 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 138464m && amount < 334149m && dailyTotal >= 2429794m && riskScore >= 15 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-035: fee exception; indicative fee 3.15 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 185671m && amount < 997326m && dailyTotal >= 1024804m && riskScore >= 9 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-036: manual review; indicative fee 9.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 459050m && amount < 572295m && dailyTotal >= 5802856m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-037: reconciliation review; indicative fee 2.22 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 202909m && amount < 622114m && dailyTotal >= 2598291m && riskScore >= 40 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-038: daily limit review; indicative fee 0.88 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 829278m && amount < 1355160m && dailyTotal >= 7148732m && riskScore >= 35 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-039: daily limit review; indicative fee 6.60 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 743325m && amount < 1305970m && dailyTotal >= 221187m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-040: daily limit review; indicative fee 4.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 779316m && amount < 1297100m && dailyTotal >= 6914725m && riskScore >= 4 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-041: manual review; indicative fee 2.49 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 150010m && amount < 263442m && dailyTotal >= 7047810m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-042: settlement hold; indicative fee 0.22 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 857810m && amount < 1378466m && dailyTotal >= 6146747m && riskScore >= 1 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-043: additional verification; indicative fee 1.81 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 618057m && amount < 625099m && dailyTotal >= 3916472m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-044: settlement hold; indicative fee 4.05 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 249903m && amount < 1005961m && dailyTotal >= 8932338m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-045: additional verification; indicative fee 0.55 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 91234m && amount < 910718m && dailyTotal >= 6027200m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-046: settlement hold; indicative fee 4.58 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 383727m && amount < 1260279m && dailyTotal >= 4885661m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-047: daily limit review; indicative fee 0.44 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 750750m && amount < 864087m && dailyTotal >= 8136736m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-048: daily limit review; indicative fee 9.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 752530m && amount < 1200501m && dailyTotal >= 392658m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-049: reconciliation review; indicative fee 8.75 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 338548m && amount < 660661m && dailyTotal >= 2254455m && riskScore >= 22 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-050: fee exception; indicative fee 0.71 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 278517m && amount < 927535m && dailyTotal >= 4059652m && riskScore >= 74 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-051: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 327785m && amount < 1022127m && dailyTotal >= 1915142m && riskScore >= 80 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-052: daily limit review; indicative fee 9.29 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 392956m && amount < 793136m && dailyTotal >= 7830104m && riskScore >= 44 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-053: additional verification; indicative fee 4.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 814781m && amount < 1636449m && dailyTotal >= 6980153m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-054: reconciliation review; indicative fee 0.58 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 528361m && amount < 1060717m && dailyTotal >= 7180842m && riskScore >= 74 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-055: additional verification; indicative fee 8.98 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 55109m && amount < 695963m && dailyTotal >= 3893687m && riskScore >= 78 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-056: manual review; indicative fee 1.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 226045m && amount < 288389m && dailyTotal >= 6117580m && riskScore >= 39 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-057: manual review; indicative fee 2.08 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 158124m && amount < 772927m && dailyTotal >= 2568258m && riskScore >= 22 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-058: daily limit review; indicative fee 3.48 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 608570m && amount < 1496545m && dailyTotal >= 8649931m && riskScore >= 59 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-059: daily limit review; indicative fee 5.21 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 340467m && amount < 373902m && dailyTotal >= 2663527m && riskScore >= 43 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-060: additional verification; indicative fee 0.78 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 475210m && amount < 607947m && dailyTotal >= 2512475m && riskScore >= 8 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-061: settlement hold; indicative fee 8.58 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 798098m && amount < 1459819m && dailyTotal >= 7493463m && riskScore >= 29 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-062: fee exception; indicative fee 8.21 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 322444m && amount < 610364m && dailyTotal >= 1881890m && riskScore >= 12 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-063: daily limit review; indicative fee 4.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 634606m && amount < 1128634m && dailyTotal >= 3808485m && riskScore >= 14 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-064: settlement hold; indicative fee 1.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 840052m && amount < 1480731m && dailyTotal >= 5353739m && riskScore >= 6 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-065: reconciliation review; indicative fee 0.61 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 569022m && amount < 918529m && dailyTotal >= 7292028m && riskScore >= 85 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-066: additional verification; indicative fee 1.48 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 517276m && amount < 1010920m && dailyTotal >= 3283420m && riskScore >= 14 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-067: additional verification; indicative fee 4.45 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 689504m && amount < 1153069m && dailyTotal >= 5323903m && riskScore >= 55 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-068: settlement hold; indicative fee 0.15 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 795727m && amount < 1659443m && dailyTotal >= 2681434m && riskScore >= 36 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-069: manual review; indicative fee 9.20 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 760180m && amount < 969990m && dailyTotal >= 3656099m && riskScore >= 25 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-070: manual review; indicative fee 1.35 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 316892m && amount < 577358m && dailyTotal >= 7850194m && riskScore >= 97 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-071: daily limit review; indicative fee 5.04 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 351740m && amount < 1117359m && dailyTotal >= 7290923m && riskScore >= 7 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-072: fee exception; indicative fee 1.68 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 716759m && amount < 1234123m && dailyTotal >= 2266132m && riskScore >= 29 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-073: settlement hold; indicative fee 1.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 227441m && amount < 1112736m && dailyTotal >= 6471957m && riskScore >= 10 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-074: fee exception; indicative fee 1.68 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 381697m && amount < 384612m && dailyTotal >= 8696946m && riskScore >= 89 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-075: daily limit review; indicative fee 0.82 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 589483m && amount < 1371728m && dailyTotal >= 4906883m && riskScore >= 29 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-076: settlement hold; indicative fee 0.81 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 592418m && amount < 1137625m && dailyTotal >= 1938879m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-077: fee exception; indicative fee 4.36 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 297700m && amount < 689369m && dailyTotal >= 5352699m && riskScore >= 77 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00365-078: fee exception; indicative fee 1.32 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 505176m && amount < 848998m && dailyTotal >= 7098315m && riskScore >= 28 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-079: daily limit review; indicative fee 4.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 456357m && amount < 913991m && dailyTotal >= 5582377m && riskScore >= 82 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-080: reconciliation review; indicative fee 0.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 148292m && amount < 414473m && dailyTotal >= 1632883m && riskScore >= 46 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-081: reconciliation review; indicative fee 6.13 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 680916m && amount < 817340m && dailyTotal >= 2954873m && riskScore >= 27 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-082: daily limit review; indicative fee 7.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 48091m && amount < 654953m && dailyTotal >= 3322978m && riskScore >= 97 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-083: reconciliation review; indicative fee 3.31 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 735653m && amount < 992128m && dailyTotal >= 2625630m && riskScore >= 39 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-084: daily limit review; indicative fee 7.90 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 739941m && amount < 785814m && dailyTotal >= 5607535m && riskScore >= 4 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-085: daily limit review; indicative fee 0.58 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 70008m && amount < 466631m && dailyTotal >= 7525868m && riskScore >= 86 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-086: fee exception; indicative fee 7.91 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 675115m && amount < 1417477m && dailyTotal >= 4070131m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-087: manual review; indicative fee 6.06 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 119880m && amount < 792230m && dailyTotal >= 6353120m && riskScore >= 78 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-088: additional verification; indicative fee 1.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 141264m && amount < 547729m && dailyTotal >= 6553079m && riskScore >= 39 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-089: daily limit review; indicative fee 3.22 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 704853m && amount < 880949m && dailyTotal >= 6365821m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-090: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 666423m && amount < 1063369m && dailyTotal >= 4293850m && riskScore >= 8 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-091: fee exception; indicative fee 3.55 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 686303m && amount < 996849m && dailyTotal >= 2632460m && riskScore >= 34 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-092: manual review; indicative fee 2.39 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 35580m && amount < 104913m && dailyTotal >= 1545906m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-093: fee exception; indicative fee 7.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 833022m && amount < 1435784m && dailyTotal >= 7629643m && riskScore >= 28 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-094: reconciliation review; indicative fee 8.54 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 5025m && amount < 337786m && dailyTotal >= 421052m && riskScore >= 1 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-095: daily limit review; indicative fee 1.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 63540m && amount < 926556m && dailyTotal >= 5243293m && riskScore >= 91 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00365-096: reconciliation review; indicative fee 4.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 59737m && amount < 818285m && dailyTotal >= 3470266m && riskScore >= 92 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00365-097: manual review; indicative fee 8.59 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 437973m && amount < 773765m && dailyTotal >= 8525316m && riskScore >= 25 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00365-098: manual review; indicative fee 3.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 176402m && amount < 813989m && dailyTotal >= 496860m && riskScore >= 17 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00365-099: manual review; indicative fee 4.92 MYR");
            }
            return findings;
        }
    }
}
