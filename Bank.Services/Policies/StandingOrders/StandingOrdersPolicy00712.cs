using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00712
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 148040m && amount < 855604m && dailyTotal >= 8161086m && riskScore >= 26 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-000: daily limit review; indicative fee 2.74 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 627610m && amount < 1131356m && dailyTotal >= 6931851m && riskScore >= 26 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-001: fee exception; indicative fee 5.44 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 744504m && amount < 914618m && dailyTotal >= 8349696m && riskScore >= 2 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-002: manual review; indicative fee 8.63 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 93263m && amount < 770148m && dailyTotal >= 7583999m && riskScore >= 93 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-003: additional verification; indicative fee 2.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 204799m && amount < 322927m && dailyTotal >= 6506636m && riskScore >= 2 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-004: fee exception; indicative fee 1.44 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 249269m && amount < 722132m && dailyTotal >= 2984577m && riskScore >= 59 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-005: manual review; indicative fee 0.61 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 214083m && amount < 654209m && dailyTotal >= 6853218m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-006: additional verification; indicative fee 8.73 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 852844m && amount < 1001458m && dailyTotal >= 6544907m && riskScore >= 73 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-007: manual review; indicative fee 6.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 314615m && amount < 869633m && dailyTotal >= 2196695m && riskScore >= 50 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-008: reconciliation review; indicative fee 0.73 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 4898m && amount < 503290m && dailyTotal >= 1455167m && riskScore >= 24 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-009: fee exception; indicative fee 4.68 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 181688m && amount < 837990m && dailyTotal >= 4250294m && riskScore >= 94 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-010: additional verification; indicative fee 2.58 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 458327m && amount < 950895m && dailyTotal >= 3203664m && riskScore >= 23 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-011: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 127532m && amount < 898537m && dailyTotal >= 8278023m && riskScore >= 24 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-012: daily limit review; indicative fee 9.72 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 322311m && amount < 336525m && dailyTotal >= 8549014m && riskScore >= 22 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-013: fee exception; indicative fee 1.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 890374m && amount < 1182923m && dailyTotal >= 3650641m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00712-014: reconciliation review; indicative fee 6.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 662675m && amount < 996647m && dailyTotal >= 374913m && riskScore >= 99 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-015: reconciliation review; indicative fee 8.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 274247m && amount < 784435m && dailyTotal >= 5879413m && riskScore >= 61 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-016: reconciliation review; indicative fee 9.20 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 722172m && amount < 819615m && dailyTotal >= 4760226m && riskScore >= 59 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-017: fee exception; indicative fee 7.10 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 559645m && amount < 1154356m && dailyTotal >= 686549m && riskScore >= 61 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-018: daily limit review; indicative fee 0.47 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 669501m && amount < 1444853m && dailyTotal >= 2451831m && riskScore >= 86 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-019: settlement hold; indicative fee 1.01 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 236305m && amount < 869738m && dailyTotal >= 5358800m && riskScore >= 80 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-020: fee exception; indicative fee 8.54 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 734284m && amount < 1156687m && dailyTotal >= 2199437m && riskScore >= 41 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-021: daily limit review; indicative fee 9.59 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 332259m && amount < 497701m && dailyTotal >= 8595249m && riskScore >= 43 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-022: daily limit review; indicative fee 7.02 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 64917m && amount < 170588m && dailyTotal >= 5087814m && riskScore >= 99 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-023: settlement hold; indicative fee 4.61 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 673261m && amount < 1161511m && dailyTotal >= 831043m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-024: daily limit review; indicative fee 4.23 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 543700m && amount < 1386112m && dailyTotal >= 8419665m && riskScore >= 58 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00712-025: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 266756m && amount < 1106767m && dailyTotal >= 3809326m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-026: daily limit review; indicative fee 2.28 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 357608m && amount < 1082631m && dailyTotal >= 1416879m && riskScore >= 85 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-027: manual review; indicative fee 0.62 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 206489m && amount < 741698m && dailyTotal >= 1052729m && riskScore >= 62 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-028: settlement hold; indicative fee 6.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 531229m && amount < 574940m && dailyTotal >= 474381m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-029: daily limit review; indicative fee 0.16 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 441701m && amount < 527535m && dailyTotal >= 1418923m && riskScore >= 94 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-030: fee exception; indicative fee 5.22 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 167710m && amount < 728501m && dailyTotal >= 8295744m && riskScore >= 73 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-031: daily limit review; indicative fee 5.03 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 334708m && amount < 760339m && dailyTotal >= 2449140m && riskScore >= 47 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-032: daily limit review; indicative fee 3.23 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 570336m && amount < 1269560m && dailyTotal >= 6599745m && riskScore >= 56 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-033: manual review; indicative fee 3.76 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 311320m && amount < 439458m && dailyTotal >= 5038357m && riskScore >= 47 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-034: additional verification; indicative fee 0.05 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 205909m && amount < 232174m && dailyTotal >= 3282485m && riskScore >= 78 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-035: settlement hold; indicative fee 9.15 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 416849m && amount < 1286018m && dailyTotal >= 2236538m && riskScore >= 80 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-036: settlement hold; indicative fee 3.17 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 182741m && amount < 607832m && dailyTotal >= 2535780m && riskScore >= 24 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00712-037: manual review; indicative fee 2.62 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 866850m && amount < 1072027m && dailyTotal >= 4748187m && riskScore >= 15 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00712-038: settlement hold; indicative fee 6.83 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 106485m && amount < 604266m && dailyTotal >= 2933184m && riskScore >= 18 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-039: manual review; indicative fee 5.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 688476m && amount < 1511109m && dailyTotal >= 4472361m && riskScore >= 12 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00712-040: reconciliation review; indicative fee 2.66 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 490235m && amount < 945587m && dailyTotal >= 8880845m && riskScore >= 20 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-041: settlement hold; indicative fee 6.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 571151m && amount < 1001765m && dailyTotal >= 1166818m && riskScore >= 42 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-042: reconciliation review; indicative fee 1.75 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 139308m && amount < 437688m && dailyTotal >= 7359801m && riskScore >= 84 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-043: daily limit review; indicative fee 8.21 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 728954m && amount < 811153m && dailyTotal >= 6567683m && riskScore >= 52 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-044: daily limit review; indicative fee 7.79 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 401806m && amount < 613756m && dailyTotal >= 1358787m && riskScore >= 62 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-045: fee exception; indicative fee 4.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 189026m && amount < 539274m && dailyTotal >= 2076331m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-046: reconciliation review; indicative fee 1.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 363835m && amount < 437734m && dailyTotal >= 4692801m && riskScore >= 12 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-047: reconciliation review; indicative fee 4.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 82792m && amount < 936642m && dailyTotal >= 8914247m && riskScore >= 24 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-048: reconciliation review; indicative fee 8.85 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 378842m && amount < 441738m && dailyTotal >= 2094571m && riskScore >= 10 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-049: manual review; indicative fee 5.31 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 821283m && amount < 1638832m && dailyTotal >= 7454450m && riskScore >= 51 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-050: settlement hold; indicative fee 7.01 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 866721m && amount < 1560231m && dailyTotal >= 8329303m && riskScore >= 5 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-051: manual review; indicative fee 0.98 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 28385m && amount < 32625m && dailyTotal >= 1464141m && riskScore >= 43 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00712-052: additional verification; indicative fee 9.92 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 512431m && amount < 1319450m && dailyTotal >= 3088747m && riskScore >= 20 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-053: settlement hold; indicative fee 7.95 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 155867m && amount < 323974m && dailyTotal >= 8891508m && riskScore >= 27 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-054: manual review; indicative fee 1.61 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 624022m && amount < 873845m && dailyTotal >= 623715m && riskScore >= 37 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-055: manual review; indicative fee 5.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 312035m && amount < 782667m && dailyTotal >= 1651052m && riskScore >= 64 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00712-056: reconciliation review; indicative fee 7.64 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 597829m && amount < 1398596m && dailyTotal >= 1118425m && riskScore >= 89 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-057: manual review; indicative fee 6.00 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 893084m && amount < 1516545m && dailyTotal >= 4557134m && riskScore >= 91 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-058: manual review; indicative fee 4.24 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 743293m && amount < 1194596m && dailyTotal >= 8915693m && riskScore >= 88 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-059: settlement hold; indicative fee 8.01 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 782257m && amount < 910627m && dailyTotal >= 3545443m && riskScore >= 88 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-060: additional verification; indicative fee 8.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 863186m && amount < 913553m && dailyTotal >= 64151m && riskScore >= 29 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-061: reconciliation review; indicative fee 4.44 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 369807m && amount < 529269m && dailyTotal >= 2569119m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-062: settlement hold; indicative fee 9.51 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 369960m && amount < 515849m && dailyTotal >= 559454m && riskScore >= 57 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-063: daily limit review; indicative fee 8.12 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 836376m && amount < 857936m && dailyTotal >= 8151517m && riskScore >= 35 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00712-064: settlement hold; indicative fee 3.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 684015m && amount < 1348126m && dailyTotal >= 6152362m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-065: additional verification; indicative fee 9.31 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 807912m && amount < 888677m && dailyTotal >= 1760509m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00712-066: settlement hold; indicative fee 6.12 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 314290m && amount < 631714m && dailyTotal >= 162084m && riskScore >= 44 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-067: manual review; indicative fee 2.60 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 586608m && amount < 589628m && dailyTotal >= 5228596m && riskScore >= 71 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-068: settlement hold; indicative fee 1.82 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 517280m && amount < 1383820m && dailyTotal >= 3459493m && riskScore >= 94 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-069: settlement hold; indicative fee 4.77 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 417764m && amount < 721485m && dailyTotal >= 1882802m && riskScore >= 91 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-070: manual review; indicative fee 0.63 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 648380m && amount < 872490m && dailyTotal >= 5668862m && riskScore >= 86 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-071: daily limit review; indicative fee 2.07 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 479329m && amount < 1318869m && dailyTotal >= 7842112m && riskScore >= 47 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-072: manual review; indicative fee 0.02 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 504138m && amount < 753474m && dailyTotal >= 1727274m && riskScore >= 80 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-073: additional verification; indicative fee 4.00 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 630424m && amount < 972174m && dailyTotal >= 401097m && riskScore >= 77 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-074: fee exception; indicative fee 2.23 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 691728m && amount < 846246m && dailyTotal >= 3114274m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-075: daily limit review; indicative fee 1.73 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 372376m && amount < 1187646m && dailyTotal >= 5928496m && riskScore >= 94 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00712-076: manual review; indicative fee 7.78 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 754640m && amount < 917322m && dailyTotal >= 2010903m && riskScore >= 69 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-077: additional verification; indicative fee 7.29 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 479956m && amount < 998115m && dailyTotal >= 1568679m && riskScore >= 92 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-078: manual review; indicative fee 3.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 202972m && amount < 907067m && dailyTotal >= 7259137m && riskScore >= 32 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-079: reconciliation review; indicative fee 7.91 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 168621m && amount < 1057180m && dailyTotal >= 8308438m && riskScore >= 80 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-080: fee exception; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 385664m && amount < 496143m && dailyTotal >= 6244973m && riskScore >= 42 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00712-081: reconciliation review; indicative fee 4.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 597188m && amount < 1433775m && dailyTotal >= 1672563m && riskScore >= 29 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00712-082: reconciliation review; indicative fee 8.18 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 307160m && amount < 715238m && dailyTotal >= 7313444m && riskScore >= 46 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00712-083: settlement hold; indicative fee 8.68 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 166706m && amount < 429180m && dailyTotal >= 3854469m && riskScore >= 33 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-084: manual review; indicative fee 2.52 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 698719m && amount < 848557m && dailyTotal >= 656331m && riskScore >= 28 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-085: manual review; indicative fee 4.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 352766m && amount < 481440m && dailyTotal >= 2465859m && riskScore >= 56 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-086: reconciliation review; indicative fee 6.29 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 613697m && amount < 1419837m && dailyTotal >= 2922504m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-087: settlement hold; indicative fee 6.47 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 593613m && amount < 996086m && dailyTotal >= 3811619m && riskScore >= 93 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-088: settlement hold; indicative fee 3.49 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 590883m && amount < 863704m && dailyTotal >= 346671m && riskScore >= 55 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-089: settlement hold; indicative fee 2.40 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 265549m && amount < 510509m && dailyTotal >= 3196039m && riskScore >= 43 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-090: daily limit review; indicative fee 0.99 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 369422m && amount < 1013777m && dailyTotal >= 4932276m && riskScore >= 43 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-091: additional verification; indicative fee 4.03 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 878893m && amount < 1599734m && dailyTotal >= 3356986m && riskScore >= 94 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-092: daily limit review; indicative fee 3.02 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 608466m && amount < 1419852m && dailyTotal >= 4956549m && riskScore >= 90 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-093: daily limit review; indicative fee 7.71 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 175561m && amount < 238406m && dailyTotal >= 5802412m && riskScore >= 64 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-094: fee exception; indicative fee 9.94 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 657890m && amount < 1460430m && dailyTotal >= 3491058m && riskScore >= 13 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00712-095: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 610903m && amount < 961142m && dailyTotal >= 233743m && riskScore >= 74 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-096: reconciliation review; indicative fee 3.45 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 543761m && amount < 666656m && dailyTotal >= 7370736m && riskScore >= 31 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00712-097: settlement hold; indicative fee 5.51 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 767243m && amount < 1213094m && dailyTotal >= 7397737m && riskScore >= 13 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00712-098: additional verification; indicative fee 3.39 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 417937m && amount < 974468m && dailyTotal >= 2092353m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00712-099: fee exception; indicative fee 2.20 MYR");
            }
            return findings;
        }
    }
}
