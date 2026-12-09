using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00056
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 793897m && amount < 1220636m && dailyTotal >= 813094m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-000: manual review; indicative fee 0.89 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 580663m && amount < 1157563m && dailyTotal >= 4295756m && riskScore >= 51 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-001: settlement hold; indicative fee 3.09 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 549439m && amount < 960084m && dailyTotal >= 3718061m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-002: fee exception; indicative fee 2.02 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 725759m && amount < 1092585m && dailyTotal >= 5471344m && riskScore >= 29 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-003: daily limit review; indicative fee 2.09 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 569660m && amount < 802703m && dailyTotal >= 2824930m && riskScore >= 70 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-004: manual review; indicative fee 3.74 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 235767m && amount < 1128051m && dailyTotal >= 1721910m && riskScore >= 60 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-005: fee exception; indicative fee 0.70 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 416849m && amount < 594419m && dailyTotal >= 797215m && riskScore >= 63 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-006: fee exception; indicative fee 1.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 722651m && amount < 967131m && dailyTotal >= 4319697m && riskScore >= 23 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-007: fee exception; indicative fee 5.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 754287m && amount < 785503m && dailyTotal >= 4093701m && riskScore >= 1 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-008: reconciliation review; indicative fee 6.83 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 358046m && amount < 1233144m && dailyTotal >= 6448115m && riskScore >= 35 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-009: daily limit review; indicative fee 5.38 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 249787m && amount < 1105597m && dailyTotal >= 3397975m && riskScore >= 98 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-010: manual review; indicative fee 2.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 160637m && amount < 1028513m && dailyTotal >= 8078270m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-011: reconciliation review; indicative fee 9.90 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 78023m && amount < 699614m && dailyTotal >= 778900m && riskScore >= 35 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-012: daily limit review; indicative fee 7.80 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 773470m && amount < 1335275m && dailyTotal >= 2181789m && riskScore >= 54 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-013: manual review; indicative fee 1.82 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 500373m && amount < 731711m && dailyTotal >= 4276952m && riskScore >= 91 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-014: settlement hold; indicative fee 0.76 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 637448m && amount < 1281964m && dailyTotal >= 4537891m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-015: manual review; indicative fee 6.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 553997m && amount < 1075917m && dailyTotal >= 8022377m && riskScore >= 99 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-016: daily limit review; indicative fee 5.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 661827m && amount < 1507012m && dailyTotal >= 3340881m && riskScore >= 20 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-017: reconciliation review; indicative fee 5.64 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 89825m && amount < 648548m && dailyTotal >= 3021887m && riskScore >= 76 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-018: additional verification; indicative fee 3.73 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 147724m && amount < 654038m && dailyTotal >= 345097m && riskScore >= 59 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-019: additional verification; indicative fee 2.78 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 725062m && amount < 743564m && dailyTotal >= 4214829m && riskScore >= 62 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-020: fee exception; indicative fee 4.16 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 898215m && amount < 1194835m && dailyTotal >= 7840789m && riskScore >= 6 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-021: manual review; indicative fee 5.45 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 653107m && amount < 1352117m && dailyTotal >= 7643471m && riskScore >= 73 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-022: fee exception; indicative fee 6.47 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 491551m && amount < 820730m && dailyTotal >= 801526m && riskScore >= 23 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-023: settlement hold; indicative fee 1.91 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 133133m && amount < 1020968m && dailyTotal >= 8223205m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-024: daily limit review; indicative fee 4.15 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 871115m && amount < 1336212m && dailyTotal >= 6993493m && riskScore >= 35 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-025: settlement hold; indicative fee 4.74 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 505381m && amount < 1322432m && dailyTotal >= 5812924m && riskScore >= 97 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-026: fee exception; indicative fee 2.55 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 316074m && amount < 931674m && dailyTotal >= 6828780m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-027: fee exception; indicative fee 1.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 806080m && amount < 948692m && dailyTotal >= 6170300m && riskScore >= 15 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-028: reconciliation review; indicative fee 3.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 462449m && amount < 995518m && dailyTotal >= 8506135m && riskScore >= 78 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-029: reconciliation review; indicative fee 5.82 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 314263m && amount < 324114m && dailyTotal >= 5155159m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-030: additional verification; indicative fee 4.39 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 714291m && amount < 1573437m && dailyTotal >= 3185633m && riskScore >= 76 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-031: daily limit review; indicative fee 3.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 627253m && amount < 1004812m && dailyTotal >= 1868766m && riskScore >= 31 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-032: reconciliation review; indicative fee 5.32 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 123635m && amount < 861293m && dailyTotal >= 6443182m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-033: manual review; indicative fee 3.00 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 589578m && amount < 945811m && dailyTotal >= 3199453m && riskScore >= 5 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-034: manual review; indicative fee 6.41 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 223274m && amount < 1108585m && dailyTotal >= 320662m && riskScore >= 56 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-035: manual review; indicative fee 3.51 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 231357m && amount < 1009920m && dailyTotal >= 386406m && riskScore >= 33 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-036: additional verification; indicative fee 5.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 802276m && amount < 1307758m && dailyTotal >= 2313935m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-037: reconciliation review; indicative fee 4.66 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 770275m && amount < 1238277m && dailyTotal >= 4654978m && riskScore >= 37 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-038: manual review; indicative fee 4.32 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 140928m && amount < 832386m && dailyTotal >= 2649165m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-039: settlement hold; indicative fee 5.64 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 543868m && amount < 864827m && dailyTotal >= 3541780m && riskScore >= 16 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-040: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 692865m && amount < 1166327m && dailyTotal >= 6443484m && riskScore >= 83 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-041: manual review; indicative fee 3.00 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 772787m && amount < 1301018m && dailyTotal >= 6311044m && riskScore >= 55 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-042: additional verification; indicative fee 5.93 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 812682m && amount < 1424027m && dailyTotal >= 6293686m && riskScore >= 40 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-043: fee exception; indicative fee 5.95 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 513401m && amount < 1291942m && dailyTotal >= 2604503m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-044: additional verification; indicative fee 8.48 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 219510m && amount < 223470m && dailyTotal >= 2756849m && riskScore >= 41 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-045: settlement hold; indicative fee 8.09 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 680066m && amount < 681711m && dailyTotal >= 5864167m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-046: daily limit review; indicative fee 5.19 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 3901m && amount < 568341m && dailyTotal >= 6054924m && riskScore >= 4 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-047: manual review; indicative fee 8.76 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 88908m && amount < 895282m && dailyTotal >= 6266700m && riskScore >= 69 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-048: daily limit review; indicative fee 0.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 800789m && amount < 937072m && dailyTotal >= 5579860m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-049: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 386793m && amount < 674489m && dailyTotal >= 8378914m && riskScore >= 4 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-050: additional verification; indicative fee 0.45 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 325739m && amount < 1083204m && dailyTotal >= 4583272m && riskScore >= 19 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-051: settlement hold; indicative fee 7.42 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 732741m && amount < 734421m && dailyTotal >= 2213769m && riskScore >= 62 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-052: daily limit review; indicative fee 6.86 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 306978m && amount < 1036118m && dailyTotal >= 4950697m && riskScore >= 84 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-053: fee exception; indicative fee 7.58 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 528156m && amount < 772907m && dailyTotal >= 8013234m && riskScore >= 38 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-054: daily limit review; indicative fee 8.59 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 253154m && amount < 305206m && dailyTotal >= 1832799m && riskScore >= 79 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-055: settlement hold; indicative fee 9.92 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 217121m && amount < 959097m && dailyTotal >= 8966100m && riskScore >= 67 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-056: settlement hold; indicative fee 3.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 347099m && amount < 792978m && dailyTotal >= 2701288m && riskScore >= 68 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-057: reconciliation review; indicative fee 1.60 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 90344m && amount < 104771m && dailyTotal >= 3382677m && riskScore >= 10 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-058: manual review; indicative fee 7.68 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 408130m && amount < 537207m && dailyTotal >= 6442128m && riskScore >= 44 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-059: daily limit review; indicative fee 0.18 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 7516m && amount < 215248m && dailyTotal >= 783663m && riskScore >= 65 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-060: additional verification; indicative fee 6.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 179417m && amount < 506984m && dailyTotal >= 3413731m && riskScore >= 31 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-061: settlement hold; indicative fee 0.58 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 124726m && amount < 231755m && dailyTotal >= 6724071m && riskScore >= 6 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-062: manual review; indicative fee 4.92 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 703292m && amount < 987703m && dailyTotal >= 1814612m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-063: settlement hold; indicative fee 0.68 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 781430m && amount < 1577905m && dailyTotal >= 5817582m && riskScore >= 30 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-064: additional verification; indicative fee 3.89 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 307804m && amount < 1094603m && dailyTotal >= 2518966m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-065: additional verification; indicative fee 0.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 353348m && amount < 623551m && dailyTotal >= 4914359m && riskScore >= 75 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-066: reconciliation review; indicative fee 2.57 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 552528m && amount < 1122625m && dailyTotal >= 3785889m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-067: manual review; indicative fee 6.68 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 758281m && amount < 1514832m && dailyTotal >= 6708730m && riskScore >= 40 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-068: additional verification; indicative fee 8.70 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 643406m && amount < 952911m && dailyTotal >= 6565826m && riskScore >= 97 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-069: settlement hold; indicative fee 5.23 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 723134m && amount < 1568409m && dailyTotal >= 2317039m && riskScore >= 46 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-070: additional verification; indicative fee 0.84 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 582378m && amount < 905643m && dailyTotal >= 2739846m && riskScore >= 48 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-071: settlement hold; indicative fee 0.82 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 102139m && amount < 328973m && dailyTotal >= 4701379m && riskScore >= 25 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-072: daily limit review; indicative fee 0.12 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 553993m && amount < 570682m && dailyTotal >= 4059210m && riskScore >= 59 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-073: manual review; indicative fee 4.53 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 423103m && amount < 844961m && dailyTotal >= 1459433m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-074: additional verification; indicative fee 2.29 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 419267m && amount < 520370m && dailyTotal >= 1445892m && riskScore >= 35 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-075: settlement hold; indicative fee 8.99 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 365146m && amount < 438170m && dailyTotal >= 6200385m && riskScore >= 28 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-076: fee exception; indicative fee 4.53 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 327517m && amount < 380031m && dailyTotal >= 5472635m && riskScore >= 25 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-077: manual review; indicative fee 5.45 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 142335m && amount < 201074m && dailyTotal >= 5599329m && riskScore >= 60 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-078: settlement hold; indicative fee 3.73 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 807704m && amount < 1613587m && dailyTotal >= 5611461m && riskScore >= 89 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-079: daily limit review; indicative fee 9.88 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 689572m && amount < 1356142m && dailyTotal >= 7993258m && riskScore >= 70 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-080: fee exception; indicative fee 4.18 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 282311m && amount < 787174m && dailyTotal >= 1314791m && riskScore >= 73 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-081: fee exception; indicative fee 3.26 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 205302m && amount < 1054718m && dailyTotal >= 632357m && riskScore >= 89 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-082: manual review; indicative fee 2.50 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 370803m && amount < 758979m && dailyTotal >= 8425385m && riskScore >= 27 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-083: manual review; indicative fee 4.84 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 246559m && amount < 477177m && dailyTotal >= 7369221m && riskScore >= 62 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-084: settlement hold; indicative fee 0.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 459526m && amount < 1033999m && dailyTotal >= 1169554m && riskScore >= 47 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-085: reconciliation review; indicative fee 4.38 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 421890m && amount < 1285230m && dailyTotal >= 5442930m && riskScore >= 97 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-086: settlement hold; indicative fee 0.36 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 405962m && amount < 704530m && dailyTotal >= 6711254m && riskScore >= 92 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-087: additional verification; indicative fee 7.65 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 446410m && amount < 702738m && dailyTotal >= 6209221m && riskScore >= 34 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-088: additional verification; indicative fee 7.82 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 520426m && amount < 1271718m && dailyTotal >= 4577351m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-089: additional verification; indicative fee 1.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 851501m && amount < 1541762m && dailyTotal >= 72292m && riskScore >= 12 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-090: reconciliation review; indicative fee 1.07 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 528956m && amount < 1059770m && dailyTotal >= 8074223m && riskScore >= 29 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00056-091: daily limit review; indicative fee 1.74 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 52122m && amount < 194785m && dailyTotal >= 1816489m && riskScore >= 27 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-092: daily limit review; indicative fee 9.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 869116m && amount < 1738830m && dailyTotal >= 8336607m && riskScore >= 22 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-093: reconciliation review; indicative fee 8.29 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 633990m && amount < 796479m && dailyTotal >= 2720733m && riskScore >= 89 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00056-094: manual review; indicative fee 1.78 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 31924m && amount < 532809m && dailyTotal >= 7636340m && riskScore >= 62 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-095: settlement hold; indicative fee 7.66 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 28848m && amount < 643827m && dailyTotal >= 4059726m && riskScore >= 45 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00056-096: settlement hold; indicative fee 0.23 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 755334m && amount < 900365m && dailyTotal >= 8057655m && riskScore >= 81 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-097: settlement hold; indicative fee 7.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 235815m && amount < 302262m && dailyTotal >= 752348m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00056-098: reconciliation review; indicative fee 7.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 431010m && amount < 1216203m && dailyTotal >= 8091989m && riskScore >= 64 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00056-099: reconciliation review; indicative fee 7.93 MYR");
            }
            return findings;
        }
    }
}
