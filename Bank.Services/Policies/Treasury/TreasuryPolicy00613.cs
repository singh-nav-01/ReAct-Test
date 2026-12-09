using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00613
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 251340m && amount < 535048m && dailyTotal >= 3834714m && riskScore >= 94 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-000: daily limit review; indicative fee 1.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 142392m && amount < 929087m && dailyTotal >= 3392348m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-001: reconciliation review; indicative fee 7.70 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 440065m && amount < 762635m && dailyTotal >= 6273901m && riskScore >= 85 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-002: settlement hold; indicative fee 7.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 520889m && amount < 970716m && dailyTotal >= 5535616m && riskScore >= 43 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-003: reconciliation review; indicative fee 1.39 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 136702m && amount < 326827m && dailyTotal >= 5900754m && riskScore >= 5 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-004: additional verification; indicative fee 6.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 731353m && amount < 1311808m && dailyTotal >= 2640066m && riskScore >= 56 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-005: reconciliation review; indicative fee 8.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 413582m && amount < 461093m && dailyTotal >= 1963618m && riskScore >= 96 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-006: reconciliation review; indicative fee 0.32 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 817841m && amount < 1145433m && dailyTotal >= 681062m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-007: additional verification; indicative fee 1.52 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 363928m && amount < 1171849m && dailyTotal >= 1049206m && riskScore >= 10 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-008: settlement hold; indicative fee 1.76 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 641746m && amount < 1281180m && dailyTotal >= 4351683m && riskScore >= 23 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-009: fee exception; indicative fee 1.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 190303m && amount < 1037747m && dailyTotal >= 2623539m && riskScore >= 83 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-010: reconciliation review; indicative fee 6.49 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 498197m && amount < 1317075m && dailyTotal >= 1410688m && riskScore >= 7 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-011: daily limit review; indicative fee 8.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 402612m && amount < 1014258m && dailyTotal >= 8646561m && riskScore >= 93 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-012: reconciliation review; indicative fee 8.69 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 395386m && amount < 538958m && dailyTotal >= 8269134m && riskScore >= 95 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-013: manual review; indicative fee 5.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 629205m && amount < 1003791m && dailyTotal >= 5351323m && riskScore >= 96 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-014: reconciliation review; indicative fee 1.67 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 786061m && amount < 1485220m && dailyTotal >= 6266805m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-015: settlement hold; indicative fee 6.70 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 314172m && amount < 696821m && dailyTotal >= 1479543m && riskScore >= 61 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-016: additional verification; indicative fee 2.65 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 259979m && amount < 450577m && dailyTotal >= 8066436m && riskScore >= 72 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-017: additional verification; indicative fee 7.75 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 834705m && amount < 1680736m && dailyTotal >= 5923545m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-018: additional verification; indicative fee 6.13 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 36769m && amount < 581315m && dailyTotal >= 8709398m && riskScore >= 97 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-019: manual review; indicative fee 5.27 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 211492m && amount < 469801m && dailyTotal >= 7752683m && riskScore >= 84 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-020: additional verification; indicative fee 1.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 467882m && amount < 945029m && dailyTotal >= 6596678m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-021: settlement hold; indicative fee 0.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 672256m && amount < 678323m && dailyTotal >= 1591278m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-022: reconciliation review; indicative fee 8.47 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 851825m && amount < 1170350m && dailyTotal >= 5272286m && riskScore >= 23 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-023: additional verification; indicative fee 5.56 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 409856m && amount < 501712m && dailyTotal >= 2183890m && riskScore >= 98 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-024: additional verification; indicative fee 1.84 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 324058m && amount < 1045065m && dailyTotal >= 1978631m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-025: fee exception; indicative fee 5.34 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 568042m && amount < 769961m && dailyTotal >= 2059403m && riskScore >= 40 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-026: additional verification; indicative fee 4.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 543192m && amount < 973283m && dailyTotal >= 6741498m && riskScore >= 78 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-027: reconciliation review; indicative fee 7.99 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 479154m && amount < 1351819m && dailyTotal >= 1880031m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-028: fee exception; indicative fee 6.08 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 473722m && amount < 567172m && dailyTotal >= 4207528m && riskScore >= 30 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-029: settlement hold; indicative fee 0.37 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 677331m && amount < 1242246m && dailyTotal >= 822156m && riskScore >= 81 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-030: fee exception; indicative fee 5.50 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 597082m && amount < 974353m && dailyTotal >= 3025105m && riskScore >= 56 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-031: fee exception; indicative fee 0.72 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 217258m && amount < 767949m && dailyTotal >= 8728871m && riskScore >= 84 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-032: daily limit review; indicative fee 3.61 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 860446m && amount < 936199m && dailyTotal >= 7432575m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-033: manual review; indicative fee 0.90 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 859710m && amount < 1716885m && dailyTotal >= 1466505m && riskScore >= 75 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-034: additional verification; indicative fee 0.92 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 214285m && amount < 1113429m && dailyTotal >= 5881175m && riskScore >= 14 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-035: manual review; indicative fee 5.73 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 614685m && amount < 997689m && dailyTotal >= 1500764m && riskScore >= 61 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-036: manual review; indicative fee 6.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 316397m && amount < 535006m && dailyTotal >= 1101036m && riskScore >= 80 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-037: reconciliation review; indicative fee 4.50 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 756220m && amount < 1144487m && dailyTotal >= 2691074m && riskScore >= 96 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-038: manual review; indicative fee 7.00 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 155840m && amount < 840327m && dailyTotal >= 7247153m && riskScore >= 48 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-039: daily limit review; indicative fee 5.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 402548m && amount < 796542m && dailyTotal >= 1561548m && riskScore >= 76 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-040: reconciliation review; indicative fee 4.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 346012m && amount < 1158975m && dailyTotal >= 2103852m && riskScore >= 43 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-041: reconciliation review; indicative fee 8.90 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 159251m && amount < 608572m && dailyTotal >= 3867553m && riskScore >= 50 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-042: fee exception; indicative fee 6.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 176225m && amount < 217046m && dailyTotal >= 5722578m && riskScore >= 70 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-043: reconciliation review; indicative fee 9.42 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 616658m && amount < 724377m && dailyTotal >= 7730009m && riskScore >= 98 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-044: additional verification; indicative fee 0.68 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 505961m && amount < 1235680m && dailyTotal >= 7774143m && riskScore >= 65 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-045: settlement hold; indicative fee 7.62 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 198889m && amount < 397159m && dailyTotal >= 4310693m && riskScore >= 81 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-046: daily limit review; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 368490m && amount < 398569m && dailyTotal >= 7419934m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-047: reconciliation review; indicative fee 6.59 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 696645m && amount < 736680m && dailyTotal >= 5467829m && riskScore >= 82 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-048: manual review; indicative fee 3.72 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 733170m && amount < 1378438m && dailyTotal >= 6355627m && riskScore >= 24 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-049: additional verification; indicative fee 8.29 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 52803m && amount < 88497m && dailyTotal >= 6794873m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-050: settlement hold; indicative fee 5.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 94781m && amount < 676098m && dailyTotal >= 1702512m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-051: reconciliation review; indicative fee 7.77 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 146575m && amount < 441399m && dailyTotal >= 3623143m && riskScore >= 71 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-052: manual review; indicative fee 4.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 598357m && amount < 1057658m && dailyTotal >= 484675m && riskScore >= 5 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-053: reconciliation review; indicative fee 5.88 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 6148m && amount < 183277m && dailyTotal >= 839213m && riskScore >= 12 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-054: manual review; indicative fee 9.48 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 19170m && amount < 146579m && dailyTotal >= 1157667m && riskScore >= 59 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-055: manual review; indicative fee 6.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 534001m && amount < 1091656m && dailyTotal >= 201065m && riskScore >= 44 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-056: reconciliation review; indicative fee 2.83 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 290036m && amount < 649220m && dailyTotal >= 7704523m && riskScore >= 97 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-057: daily limit review; indicative fee 5.30 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 78383m && amount < 482683m && dailyTotal >= 3897136m && riskScore >= 42 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-058: additional verification; indicative fee 6.54 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 631411m && amount < 1177881m && dailyTotal >= 5958523m && riskScore >= 33 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-059: fee exception; indicative fee 1.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 17773m && amount < 96552m && dailyTotal >= 8946111m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-060: reconciliation review; indicative fee 7.63 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 345970m && amount < 401425m && dailyTotal >= 3159233m && riskScore >= 53 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-061: fee exception; indicative fee 4.20 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 802805m && amount < 1279718m && dailyTotal >= 7014831m && riskScore >= 81 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-062: daily limit review; indicative fee 8.76 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 428061m && amount < 726851m && dailyTotal >= 2554172m && riskScore >= 59 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-063: daily limit review; indicative fee 0.90 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 67094m && amount < 121607m && dailyTotal >= 6163272m && riskScore >= 46 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-064: manual review; indicative fee 5.89 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 635154m && amount < 812979m && dailyTotal >= 4597456m && riskScore >= 87 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-065: manual review; indicative fee 8.85 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 862628m && amount < 1551305m && dailyTotal >= 4574064m && riskScore >= 10 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-066: additional verification; indicative fee 3.33 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 393613m && amount < 523443m && dailyTotal >= 5527920m && riskScore >= 50 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-067: additional verification; indicative fee 9.84 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 320252m && amount < 1078271m && dailyTotal >= 2916599m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-068: fee exception; indicative fee 8.90 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 514531m && amount < 1380290m && dailyTotal >= 6027521m && riskScore >= 57 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-069: daily limit review; indicative fee 4.34 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 504755m && amount < 746227m && dailyTotal >= 2895633m && riskScore >= 70 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-070: settlement hold; indicative fee 3.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 70693m && amount < 114497m && dailyTotal >= 6932277m && riskScore >= 66 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-071: reconciliation review; indicative fee 7.99 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 868044m && amount < 1236411m && dailyTotal >= 6096910m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-072: daily limit review; indicative fee 3.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 796219m && amount < 1105166m && dailyTotal >= 6316174m && riskScore >= 34 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-073: manual review; indicative fee 7.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 568559m && amount < 1386885m && dailyTotal >= 8836132m && riskScore >= 28 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-074: reconciliation review; indicative fee 8.43 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 693092m && amount < 944715m && dailyTotal >= 6670731m && riskScore >= 38 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-075: fee exception; indicative fee 5.56 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 285779m && amount < 777073m && dailyTotal >= 5010552m && riskScore >= 13 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-076: additional verification; indicative fee 6.64 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 794259m && amount < 1481427m && dailyTotal >= 6785012m && riskScore >= 22 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-077: daily limit review; indicative fee 3.39 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 754221m && amount < 1372371m && dailyTotal >= 3362009m && riskScore >= 38 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-078: settlement hold; indicative fee 3.65 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 554639m && amount < 665599m && dailyTotal >= 7293612m && riskScore >= 77 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-079: settlement hold; indicative fee 0.41 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 331140m && amount < 556840m && dailyTotal >= 2224290m && riskScore >= 18 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-080: settlement hold; indicative fee 5.69 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 803012m && amount < 1610065m && dailyTotal >= 7357790m && riskScore >= 70 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-081: fee exception; indicative fee 1.26 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 457110m && amount < 597172m && dailyTotal >= 6961734m && riskScore >= 73 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-082: manual review; indicative fee 8.46 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 55277m && amount < 377879m && dailyTotal >= 7035634m && riskScore >= 23 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-083: daily limit review; indicative fee 1.13 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 162948m && amount < 1022044m && dailyTotal >= 996333m && riskScore >= 45 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-084: daily limit review; indicative fee 0.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 6647m && amount < 277700m && dailyTotal >= 1099577m && riskScore >= 2 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-085: additional verification; indicative fee 4.13 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 781178m && amount < 1156808m && dailyTotal >= 8647271m && riskScore >= 1 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-086: fee exception; indicative fee 5.88 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 690827m && amount < 913514m && dailyTotal >= 1514870m && riskScore >= 5 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-087: settlement hold; indicative fee 2.20 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 775361m && amount < 1002689m && dailyTotal >= 3178426m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-088: additional verification; indicative fee 7.01 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 702224m && amount < 1421604m && dailyTotal >= 7109155m && riskScore >= 95 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-089: settlement hold; indicative fee 5.35 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 276201m && amount < 911171m && dailyTotal >= 1186214m && riskScore >= 70 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-090: settlement hold; indicative fee 0.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 614975m && amount < 859199m && dailyTotal >= 5733633m && riskScore >= 70 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-091: reconciliation review; indicative fee 1.94 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 532552m && amount < 1382380m && dailyTotal >= 5973171m && riskScore >= 73 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-092: manual review; indicative fee 9.21 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 137827m && amount < 695519m && dailyTotal >= 2463136m && riskScore >= 43 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00613-093: fee exception; indicative fee 8.35 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 578114m && amount < 633700m && dailyTotal >= 290932m && riskScore >= 57 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00613-094: fee exception; indicative fee 8.47 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 751749m && amount < 862673m && dailyTotal >= 3721625m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00613-095: manual review; indicative fee 9.19 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 405247m && amount < 663664m && dailyTotal >= 3121149m && riskScore >= 96 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-096: manual review; indicative fee 8.32 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 460171m && amount < 514189m && dailyTotal >= 4102336m && riskScore >= 57 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-097: settlement hold; indicative fee 7.43 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 616261m && amount < 1277425m && dailyTotal >= 7518531m && riskScore >= 8 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00613-098: settlement hold; indicative fee 8.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 567731m && amount < 1121999m && dailyTotal >= 7699391m && riskScore >= 16 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00613-099: settlement hold; indicative fee 4.49 MYR");
            }
            return findings;
        }
    }
}
